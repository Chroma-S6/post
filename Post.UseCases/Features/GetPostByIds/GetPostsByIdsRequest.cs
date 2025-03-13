using MediatR;

namespace Post.UseCases.Features.GetPostByIds;

public record GetPostsByIdsRequest(IEnumerable<Guid> Ids) : IRequest<GetPostsByIdsResponse>;