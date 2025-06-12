using AutoMapper;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPosts;

public class GetPostsHandler(
    IPostCommandRepository postCommandRepository,
    IMapper mapper)
    : IRequestHandler<GetPostsRequest, GetPostsResponse>
{
    public async Task<GetPostsResponse> Handle(GetPostsRequest request, CancellationToken cancellationToken)
    {
        var entities = await postCommandRepository.GetPosts(request.Limit, request.Offset);

        var response = mapper.Map<IEnumerable<GetPostResponse>>(entities);

        return new GetPostsResponse(response);
    }
}