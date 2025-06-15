using AutoMapper;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostByIds;

public class GetProjectsByIdsHandler(IPostQueryRepository postQueryRepository, IMapper mapper)
    : IRequestHandler<GetPostsByIdsRequest, GetPostsByIdsResponse>
{
    public async Task<GetPostsByIdsResponse> Handle(GetPostsByIdsRequest request,
        CancellationToken cancellationToken)
    {
        var entities = await postQueryRepository.GetPostsByIds(request.Ids);

        var response = entities.Select(e => mapper.Map<GetPostResponse>(e));

        return new GetPostsByIdsResponse(response);
    }
}