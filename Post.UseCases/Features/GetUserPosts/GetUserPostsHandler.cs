using AutoMapper;
using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetUserPosts;

public class GetUserPostsHandler(
    IPostQueryRepository postQueryRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility)
    : IRequestHandler<GetUserPostsRequest, GetUserPostsResponse>
{
    public async Task<GetUserPostsResponse> Handle(GetUserPostsRequest request, CancellationToken cancellationToken)
    {
        // Authenticate user
        if (!authenticationUtility.TryGetUserId(out var userId))
            return new GetUserPostsResponse(FailureType.User, "User not found or unauthorized.");

        var entities = await postQueryRepository.GetUserPosts(userId!, request.Limit, request.Offset, request.UnpublishedOnly);

        var response = mapper.Map<IEnumerable<GetPostResponse>>(entities);

        return new GetUserPostsResponse(response);
    }
}