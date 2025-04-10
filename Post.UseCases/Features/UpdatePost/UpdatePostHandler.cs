using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.UpdatePost;

public class UpdatePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<UpdatePostRequest, UpdatePostResponse>
{
    public async Task<UpdatePostResponse> Handle(UpdatePostRequest request, CancellationToken cancellationToken)
    {
        var oldPost = await postRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId) || oldPost?.OwnerUserId != userId)
            return new UpdatePostResponse(FailureType.User, "No user found.");

        var post = mapper.Map<PostEntity>(request);

        post.OwnerUserId = userId!;

        if (!await postRepository.UpdatePost(post))
            return new UpdatePostResponse(FailureType.Server,
                "Database failure");

        await publishEndpoint.Publish(mapper.Map<PostUpdated>(post), cancellationToken);

        return new UpdatePostResponse();
    }
}