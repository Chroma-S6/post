using Common.Storage;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.Data.Repositories.Write;

public class FileCommandRepository(
    IMinioClient minioClient,
    IOptions<StorageOptions> storageOptionsOptions,
    IHostEnvironment env) : IFileCommandRepository
{
    private static bool _bucketExists;
    private readonly StorageOptions _storageOptions = storageOptionsOptions!.Value;
    private readonly string _publicBucket = storageOptionsOptions!.Value.BucketPrefix + "post-public";
    private readonly string _privateBucket = storageOptionsOptions!.Value.BucketPrefix + "post";
    private const string PostFilesLocation = "posts";

    public async Task<IDictionary<string, Uri>> GetPrivateFileUrls(Guid postId)
    {
        await VerifyBucketsExist();
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_privateBucket)
            .WithPrefix(Path.Join(PostFilesLocation, postId.ToString()))
            .WithRecursive(true)
        );

        return await files
            .Where(x => !x.IsDir)
            .SelectAwait(async x => new
            {
                Item = x,
                PresignedUrl = await minioClient.PresignedGetObjectAsync(new PresignedGetObjectArgs()
                    .WithBucket(_privateBucket)
                    .WithObject(x.Key)
                    .WithExpiry(60 * 60 * 24)
                )
            }).ToDictionaryAsync(x => x.Item.Key.Split("/")[^1], x => new Uri(x.PresignedUrl));
    }

    public async Task<IEnumerable<Uri>> GetPublicFileUrls(Guid postId)
    {
        await VerifyBucketsExist();
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_publicBucket)
            .WithPrefix(Path.Join(PostFilesLocation, postId.ToString()))
            .WithRecursive(true)
        );

        var baseUri = new UriBuilder
        {
            Scheme = env.IsDevelopment() ? "http" : "https",
            Host = _storageOptions.Endpoint,
            Port = _storageOptions.Port
        }.Uri;

        return await files.Where(x => !x.IsDir).Select(file => new Uri(baseUri, Path.Join(_publicBucket, file.Key)))
            .ToListAsync();
    }

    public async Task<IDictionary<string, Uri>?> GetPrivateFileUploadUrls(Guid postId, IEnumerable<string> filenames)
    {
        await VerifyBucketsExist();
        var urls = new Dictionary<string, Uri>();
        foreach (var filename in filenames)
        {
            var url = await minioClient.PresignedPutObjectAsync(new PresignedPutObjectArgs()
                .WithBucket(_privateBucket)
                .WithObject(Path.Join(PostFilesLocation, postId.ToString(), filename))
                .WithExpiry(60 * 60));

            if (url == null)
            {
                return null;
            }

            urls.Add(filename, new Uri(url));
        }

        return urls;
    }

    public async Task<bool> PublishFiles(Guid postId)
    {
        await VerifyBucketsExist();
        var files = await minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_privateBucket)
            .WithPrefix(Path.Join(PostFilesLocation, postId.ToString()))
            .WithRecursive(true)
        ).Where(x => !x.IsDir).ToArrayAsync();

        var partiallyFailed = false;

        foreach (var file in files)
        {
            Console.WriteLine(file.ToString());
            try
            {
                await minioClient.CopyObjectAsync(new CopyObjectArgs()
                    .WithBucket(_publicBucket)
                    .WithObject(file.Key)
                    .WithCopyObjectSource(new CopySourceObjectArgs()
                        .WithBucket(_privateBucket)
                        .WithObject(file.Key))
                );
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                partiallyFailed = true;
            }
        }

        if (!partiallyFailed) return true;

        foreach (var file in files)
        {
            try
            {
                await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
                    .WithBucket(_publicBucket)
                    .WithObject(file.Key)
                );
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        return false;
    }

    public async Task<bool> PrivatiseFiles(Guid postId)
    {
        await VerifyBucketsExist();
        var files = await minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_privateBucket)
            .WithPrefix(Path.Join(PostFilesLocation, postId.ToString()))
            .WithRecursive(true)
        ).Where(x => !x.IsDir).ToArrayAsync();

        foreach (var file in files)
        {
            try
            {
                await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
                    .WithBucket(_publicBucket)
                    .WithObject(file.Key)
                );
            }
            catch (Exception)
            {
                return false;
            }
        }

        return true;
    }

    private async Task<bool> DeleteAllFilesOfPostInBucket(Guid postId, string bucketName)
    {
        await VerifyBucketsExist();
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(bucketName)
            .WithPrefix(Path.Join(PostFilesLocation, postId.ToString()))
            .WithRecursive(true)
        ).Where(x => !x.IsDir);

        var objects = await files.Select(x => x.Key).ToListAsync();

        if (objects.Count == 0) return true;

        var errors = await minioClient.RemoveObjectsAsync(new RemoveObjectsArgs()
            .WithBucket(bucketName)
            .WithObjects(objects));

        return errors.Count == 0;
    }

    public async Task<bool> DeleteAllFiles(Guid postId)
    {
        await VerifyBucketsExist();

        var result = await Task.WhenAll([
            DeleteAllFilesOfPostInBucket(postId, _privateBucket),
            DeleteAllFilesOfPostInBucket(postId, _publicBucket)
        ]);

        return result.All(x => x);
    }

    public async Task<bool> DeleteFile(Guid postId, string filename)
    {
        await VerifyBucketsExist();

        try
        {
            await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
                .WithBucket(_privateBucket)
                .WithObject(Path.Join(PostFilesLocation, postId.ToString(), filename)));
            await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
                .WithBucket(_publicBucket)
                .WithObject(Path.Join(PostFilesLocation, postId.ToString(), filename)));
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private async Task VerifyBucketsExist()
    {
        if (_bucketExists) return;
        var listBucketsResponse = await minioClient.ListBucketsAsync();

        var buckets = listBucketsResponse?.Buckets?.ToArray() ?? [];
        await CreateBucketIfNotExists(buckets, _storageOptions.BucketPrefix + "post");
        await CreateBucketIfNotExists(buckets, _storageOptions.BucketPrefix + "post-public");
        _bucketExists = true;
    }

    private async Task CreateBucketIfNotExists(Bucket[] buckets, string bucketName)
    {
        if (buckets.All(x => x.Name != bucketName))
            await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName));
    }
}