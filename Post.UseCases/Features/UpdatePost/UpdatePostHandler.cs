using AutoMapper;
using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.UpdatePost;

public class UpdatePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility)
    : IRequestHandler<UpdatePostRequest, UpdatePostResponse>
{
    public async Task<UpdatePostResponse> Handle(UpdatePostRequest request, CancellationToken cancellationToken)
    {
        var oldPost = await postRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId) || oldPost?.OwnerUserId != userId)
            return new UpdatePostResponse(FailureType.User, "No user found.");

        var post = mapper.Map<PostEntity>(request);

        post = post with
        {
            OwnerUserId = userId!.Value,
        };

        if (!await postRepository.UpdatePost(post))
            return new UpdatePostResponse(FailureType.Server,
                "Database failure");

        return new UpdatePostResponse();
    }
}