using MediatR;

namespace Post.UseCases.Features.UpdatePost;

public record UpdatePostRequest(
    Guid Id,
    string TextContent) : IRequest<UpdatePostResponse>;