using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Features.SavePost;

namespace Post.UseCases.Features.PublishPost;

public class SavePostHandler(
    IPostRepository postRepository,
    IFileRepository fileRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<PublishPostRequest, PublishPostResponse>
{
    public async Task<PublishPostResponse> Handle(PublishPostRequest request, CancellationToken cancellationToken)
    {
        var post = await postRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId))
            return new PublishPostResponse(FailureType.User, "No user found.");

        if (post == null || post.OwnerUserId != userId)
        {
            return new PublishPostResponse(FailureType.User, "Post not found.");
        }

        if (!await fileRepository.MoveFilesToPublic(request.Id))
        {
            await fileRepository.MoveFilesToPrivate(request.Id);
            return new PublishPostResponse(FailureType.Server, "Failed to publish media");
        }

        post.IsPublished = true;
        post.MediaContent = await fileRepository.GetPublicFileUrls(request.Id);

        if (!await postRepository.UpdatePost(post))
        {
            await fileRepository.MoveFilesToPrivate(request.Id);
            return new PublishPostResponse(FailureType.Server,
                "Database failure");
        }

        await publishEndpoint.Publish(mapper.Map<PostUpdated>(post), cancellationToken);

        return new PublishPostResponse();
    }
}