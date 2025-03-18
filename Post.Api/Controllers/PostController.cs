using Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Post.UseCases.Features.CreatePost;
using Post.UseCases.Features.DeletePost;
using Post.UseCases.Features.GetPostById;
using Post.UseCases.Features.GetPostByIds;
using Post.UseCases.Features.GetPosts;
using Post.UseCases.Features.UpdatePost;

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
            FailureType.NotFound => NotFound(response.FailureReason ?? "Post not found."),
            FailureType.User => BadRequest(response.FailureReason ?? "Bad request."),
            _ => StatusCode(500, response.FailureReason ?? "Internal server error.")
        };
    }

    [HttpGet]
    public async Task<ActionResult<GetPostByIdResponse>> GetPosts([FromQuery] int? limit, [FromQuery] int? offset)
    {
        var response = await mediator.Send(new GetPostsRequest(limit ?? 10, offset ?? 0));
        return response.FailureType switch
        {
            null => Ok(response),
            _ => StatusCode(500, response.FailureReason ?? response.FailureType.ToString())
        };
    }

    [HttpPost]
    public async Task<ActionResult<GetPostsResponse>> CreatePost([FromBody] CreatePostRequest request)
    {
        var response = await mediator.Send(request);
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.User => BadRequest(response.FailureReason ?? "Bad request."),
            _ => StatusCode(500, response)
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdatePostResponse>> UpdatePost([FromRoute] Guid id,
        [FromBody] UpdatePostRequest request)
    {
        var response = await mediator.Send(request with {Id = id});
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.User => BadRequest(response.FailureReason ?? "Bad request."),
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
            _ => StatusCode(500, response)
        };
    }

    [HttpGet("by-ids")]
    public async Task<ActionResult<GetPostByIdResponse>> GetProjectsByIds(IEnumerable<Guid> ids)
    {
        var response = await mediator.Send(new GetPostsByIdsRequest(ids));
        return response.FailureType switch
        {
            null => Ok(response),
            _ => StatusCode(500, response.FailureReason ?? response.FailureType.ToString())
        };
    }
}