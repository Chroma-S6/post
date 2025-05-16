using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.CreatePost;

public class CreatePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<CreatePostRequest, CreatePostResponse>
{
    public async Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken cancellationToken)
    {
        if (!authenticationUtility.TryGetUserId(out var userId))
            return new CreatePostResponse(FailureType.User, ["No user found."]);

        var post = mapper.Map<PostEntity>(request);

        post.OwnerUserId = userId!;
        post.Created = DateTime.UtcNow;

        if (!await postRepository.CreatePost(post))
            return new CreatePostResponse(FailureType.Server, ["Database failure"]);

        await publishEndpoint.Publish(mapper.Map<PostCreated>(post), cancellationToken);
        return new CreatePostResponse();
    }
}