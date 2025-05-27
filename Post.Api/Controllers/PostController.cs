using Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Post.UseCases.Features.DeletePost;
using Post.UseCases.Features.DeleteUploadedFile;
using Post.UseCases.Features.GetPostById;
using Post.UseCases.Features.GetPosts;
using Post.UseCases.Features.GetPostUploads;
using Post.UseCases.Features.GetUserPosts;
using Post.UseCases.Features.PublishPost;
using Post.UseCases.Features.RequestUploadPost;
using Post.UseCases.Features.SavePost;

namespace Post.Api.Controllers;

[ApiController]
[Route("/api/post")]
public class PostController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetPostByIdResponse>> GetPostById([FromRoute] Guid id)
    {
        var response = await mediator.Send(new GetPostByIdRequest(id));
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpGet]
    public async Task<ActionResult<GetPostsResponse>> GetPosts([FromQuery] int limit, [FromQuery] int? offset)
    {
        var response = await mediator.Send(new GetPostsRequest(limit, offset ?? 0));
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpGet("user")]
    public async Task<ActionResult<GetPostsResponse>> GetUserPosts([FromQuery] int limit, [FromQuery] int? offset, [FromQuery] bool? unpublishedOnly)
    {
        var response = await mediator.Send(new GetUserPostsRequest(limit, offset ?? 0, unpublishedOnly ?? false));
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpPost]
    public async Task<ActionResult<SavePostResponse>> SavePost([FromBody] SavePostRequest request)
    {
        var response = await mediator.Send(request with { Id = null });
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SavePostResponse>> SavePost([FromRoute] Guid id, [FromBody] SavePostRequest request)
    {
        var response = await mediator.Send(request with { Id = id });
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult<PublishPostResponse>> PublishPost([FromRoute] Guid id, [FromBody] PublishPostRequest request)
    {
        var response = await mediator.Send(request with { Id = id });
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpPost("{id:guid}/request-upload")]
    public async Task<ActionResult<RequestUploadPostResponse>> RequestUpload([FromRoute] Guid id,
        [FromBody] RequestUploadPostRequest request)
    {
        var response = await mediator.Send(request with { Id = id });
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpGet("{id:guid}/uploads")]
    public async Task<ActionResult<GetPostUploadsResponse>> GetPostUploads([FromRoute] Guid id)
    {
        var response = await mediator.Send(new GetPostUploadsRequest(id));
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeletePostResponse>> DeletePost([FromRoute] Guid id)
    {
        var response = await mediator.Send(new DeletePostRequest(id));
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }

    [HttpDelete("{id:guid}/{filename}")]
    public async Task<ActionResult<DeleteUploadedFileResponse>> DeletePostFile([FromRoute] Guid id, [FromRoute] string filename)
    {
        var response = await mediator.Send(new DeleteUploadedFileRequest(id, filename));
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.NotFound => NotFound(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }
}