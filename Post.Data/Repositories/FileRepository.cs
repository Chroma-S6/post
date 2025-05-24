using System.Collections;
using System.Net;
using Common.Storage;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Repositories;

public class FileRepository(
    IMinioClient minioClient,
    IOptions<StorageOptions> storageOptionsOptions,
    IHostEnvironment env) : IFileRepository
{
    private static bool _bucketExists;
    private readonly StorageOptions _storageOptions = storageOptionsOptions!.Value;
    private readonly string _publicBucket = storageOptionsOptions!.Value.BucketPrefix + "post-public";
    private readonly string _privateBucket = storageOptionsOptions!.Value.BucketPrefix + "post";
    private const string _postFilesLocation = "posts";

    public async Task<IEnumerable<Uri>> GetPrivateFileUrls(Guid postId)
    {
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_privateBucket)
            .WithPrefix(Path.Join(_postFilesLocation, postId.ToString()))
            .WithRecursive(false)
        );

        var urls = new List<Uri>();

        await foreach (var file in files)
        {
            if (file.IsDir || !file.IsLatest) continue;

            var url = await minioClient.PresignedGetObjectAsync(new PresignedGetObjectArgs()
                .WithBucket(_privateBucket)
                .WithObject(file.Key)
                .WithExpiry(60 * 60 * 24));

            urls.Add(new Uri(url));
        }

        return urls;
    }

    public async Task<IEnumerable<Uri>> GetPublicFileUrls(Guid postId)
    {
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_publicBucket)
            .WithPrefix(Path.Join(_postFilesLocation, postId.ToString()))
            .WithRecursive(false)
        );

        var urls = new List<Uri>();

        var baseUri = new Uri((env.IsDevelopment() ? "http" : "https") + "://" + _storageOptions.Endpoint + ":" + _storageOptions.Port);
        baseUri = new Uri(baseUri, _publicBucket);

        await foreach (var file in files)
        {
            urls.Add(new Uri(baseUri, file.Key));
        }

        return urls;
    }

    public async Task<IDictionary<string, Uri>?> GetPrivateFileUploadUrls(Guid postId, IEnumerable<string> filenames)
    {
        var urls = new Dictionary<string, Uri>();
        foreach (var filename in filenames)
        {
            var url = await minioClient.PresignedPutObjectAsync(new PresignedPutObjectArgs()
                .WithBucket(_privateBucket)
                .WithObject(Path.Join(_postFilesLocation, postId.ToString(), filename))
                .WithExpiry(60 * 60));

            if (url == null)
            {
                return null;
            }

            urls.Add(filename, new Uri(url));
        }

        return urls;
    }

    public async Task<bool> MoveFilesToPublic(Guid postId)
    {
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_privateBucket)
            .WithPrefix(Path.Join(_postFilesLocation, postId.ToString()))
            .WithRecursive(false)
        );

        await foreach (var file in files)
        {
            try
            {
                await minioClient.CopyObjectAsync(new CopyObjectArgs()
                    .WithBucket(_publicBucket)
                    .WithObject(file.Key)
                    .WithCopyObjectSource(new CopySourceObjectArgs()
                        .WithBucket(_privateBucket)
                        .WithObject(file.Key))
                );
                await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
                    .WithBucket(_privateBucket)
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

    public async Task<bool> MoveFilesToPrivate(Guid postId)
    {
        var files = minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_publicBucket)
            .WithPrefix(Path.Join(_postFilesLocation, postId.ToString()))
            .WithRecursive(false)
        );

        await foreach (var file in files)
        {
            try
            {
                await minioClient.CopyObjectAsync(new CopyObjectArgs()
                    .WithBucket(_privateBucket)
                    .WithObject(file.Key)
                    .WithCopyObjectSource(new CopySourceObjectArgs()
                        .WithBucket(_publicBucket)
                        .WithObject(file.Key))
                );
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

    public async Task DeleteFile(Guid postId, string filename)
    {
        await VerifyBucketsExist();

        await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
            .WithBucket(_privateBucket)
            .WithObject(Path.Join(_postFilesLocation, postId.ToString(), filename)));
        await minioClient.RemoveObjectAsync(new RemoveObjectArgs()
            .WithBucket(_publicBucket)
            .WithObject(Path.Join(_postFilesLocation, postId.ToString(), filename)));
    }

    private async Task VerifyBucketsExist()
    {
        if (_bucketExists) return;
        var listBucketsResponse = await minioClient.ListBucketsAsync();

        var buckets = listBucketsResponse.Buckets.ToArray();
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