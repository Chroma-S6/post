using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Minio;
using Minio.DataModel.Args;

namespace Post.AzureFunctions;


public class MoveFilesToPublic
{
    private readonly ILogger<MoveFilesToPublic> _logger;
    private readonly IMinioClient _minioClient;
    private readonly string _publicBucket = "chroma-azure-post-public";
    private readonly string _privateBucket = "chroma-azure-post";
    private const string PostFilesLocation = "posts";

    public MoveFilesToPublic(ILogger<MoveFilesToPublic> logger, IMinioClient minioClient)
    {
        _logger = logger;
        _minioClient = minioClient;
    }

    [Function("MoveFilesToPublic")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Admin, "get", "post")] HttpRequest req)
    {
        if (!req.Query.TryGetValue("postId", out var postIdValues) || postIdValues.Count == 0)
        {
            return new BadRequestResult();
        }

        Guid postId;

        try
        {
            postId = new Guid(postIdValues.First()!);
        }
        catch (FormatException e)
        {
            return new BadRequestResult();
        }

        if (!await PublishFiles(postId))
        {
            return new NotFoundResult();
        }
        
        return new OkObjectResult("Publishing files success.");
    }

    private async Task<bool> PublishFiles(Guid postId)
    {
        var files = await _minioClient.ListObjectsEnumAsync(new ListObjectsArgs()
            .WithBucket(_privateBucket)
            .WithPrefix(Path.Join(PostFilesLocation, postId.ToString()).Replace(@"\", "/"))
            .WithRecursive(true)
        ).Where(x => !x.IsDir).ToArrayAsync();

        var partiallyFailed = false;

        foreach (var file in files)
        {
            try
            {
                await _minioClient.CopyObjectAsync(new CopyObjectArgs()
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
                await _minioClient.RemoveObjectAsync(new RemoveObjectArgs()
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
}