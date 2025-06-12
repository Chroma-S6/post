using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Entities;
using Post.Domain.Entities.Write;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.SavePost;

public class SavePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<SavePostRequest, SavePostResponse>
{
    public async Task<SavePostResponse> Handle(SavePostRequest request, CancellationToken cancellationToken)
    {
        var oldPost = request.Id != null ? await postRepository.GetPostById(request.Id.Value) : null;

        if (!authenticationUtility.TryGetUserId(out var userId))
            return new SavePostResponse(FailureType.User, "No user found.");

        if (oldPost != null && oldPost.OwnerUserId != userId)
        {
            return new SavePostResponse(FailureType.User, "Post not found.");
        }

        Guid id;

        if (oldPost == null)
        {
            var post = mapper.Map<PostWriteEntity>(request);

            post.OwnerUserId = userId!;
            post.Created = DateTime.UtcNow;

            var postId = await postRepository.CreatePost(post);

            if (postId == null)
                return new SavePostResponse(FailureType.Server,
                    "Database failure");

            id = postId.Value;
            await publishEndpoint.Publish(mapper.Map<PostCreated>(post) with {Id = postId.Value}, cancellationToken);
        }
        else
        {
            if (!await postRepository.UpdatePostCaption(request.Id!.Value, request.Caption))
                return new SavePostResponse(FailureType.Server,
                    "Database failure");

            id = request.Id.Value;
            await publishEndpoint.Publish(mapper.Map<PostUpdated>(oldPost) with { Caption = request.Caption },
                cancellationToken);
        }

        return new SavePostResponse(id);
    }
}