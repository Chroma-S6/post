using MediatR;

namespace Post.UseCases.Features.UpdatePost;

public record UpdatePostRequest(
    Guid Id,
    string TextContent,
    IEnumerable<Stream> AddedMedia,
    IEnumerable<Guid> RemovedMedia) : IRequest<UpdatePostResponse>;