using AutoMapper;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostByIds;

public class GetProjectsByIdsHandler(IPostRepository postRepository, IMapper mapper)
    : IRequestHandler<GetPostsByIdsRequest, GetPostsByIdsResponse>
{
    public async Task<GetPostsByIdsResponse> Handle(GetPostsByIdsRequest request,
        CancellationToken cancellationToken)
    {
        var entities = await postRepository.GetPostsByIds(request.Ids);

        var response = entities.Select(e => mapper.Map<GetPostResponse>(e));

        return new GetPostsByIdsResponse(response);
    }
}