using System.Net;
using Common.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using Post.Domain.Repositories.Interfaces;

namespace Post.Data.Repositories;

public class FileRepository(IMinioClient minioClient, IOptions<StorageOptions> storageOptionsOptions) : IFileRepository
{
    private readonly StorageOptions _storageOptions = storageOptionsOptions!.Value;
    private static bool _bucketExists;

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
        {
            await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName));
        }
    }

    public async Task<string?> UploadFileAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await VerifyBucketsExist();
        if (file.Length <= 0) return null;

        // Generate a unique filename
        var key = $"posts/{Guid.NewGuid()}_{file.FileName}";
        // $"posts/{postId}/{filename}"

        using var stream = file.OpenReadStream();

        var args = new PutObjectArgs()
            .WithBucket(_storageOptions.BucketPrefix);

        var response = await minioClient.PutObjectAsync(args, cancellationToken);

        if (response.ResponseStatusCode != HttpStatusCode.OK) return null;

        return "";
    }
}