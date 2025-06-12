using AutoMapper;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostByIds;

public class GetProjectsByIdsHandler(IPostCommandRepository postCommandRepository, IMapper mapper)
    : IRequestHandler<GetPostsByIdsRequest, GetPostsByIdsResponse>
{
    public async Task<GetPostsByIdsResponse> Handle(GetPostsByIdsRequest request,
        CancellationToken cancellationToken)
    {
        var entities = await postCommandRepository.GetPostsByIds(request.Ids);

        var response = entities.Select(e => mapper.Map<GetPostResponse>(e));

        return new GetPostsByIdsResponse(response);
    }
}