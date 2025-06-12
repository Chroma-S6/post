using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Features.SavePost;

namespace Post.UseCases.Features.PublishPost;

public class SavePostHandler(
    IPostCommandRepository postCommandRepository,
    IFileRepository fileRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<PublishPostRequest, PublishPostResponse>
{
    public async Task<PublishPostResponse> Handle(PublishPostRequest request, CancellationToken cancellationToken)
    {
        var post = await postCommandRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId))
            return new PublishPostResponse(FailureType.User, "No user found.");

        if (post == null || post.OwnerUserId != userId)
        {
            return new PublishPostResponse(FailureType.User, "Post not found.");
        }

        post.IsPublished = request.Publish;

        if (request.Publish)
        {
            if (!await fileRepository.PublishFiles(request.Id))
            {
                return new PublishPostResponse(FailureType.User, "Object Storage failure");
            }
            post.MediaContent = await fileRepository.GetPublicFileUrls(request.Id);
        }
        else
        {
            if (!await fileRepository.PrivatiseFiles(request.Id))
            {
                return new PublishPostResponse(FailureType.User, "Object Storage failure");
            }
            post.MediaContent = [];
        }

        if (!await postCommandRepository.UpdatePost(post))
        {
            List<string> failureReasons = ["Database failure"];
            if (request.Publish)
            {
                if(!await fileRepository.PrivatiseFiles(request.Id))
                    failureReasons.Add("Rollback of publishing failed");
            }
            else
            {
                if(!await fileRepository.PublishFiles(request.Id))
                    failureReasons.Add("Rollback of privatisation failed");
            }

            return new PublishPostResponse(FailureType.Server,
                failureReasons);
        }

        await publishEndpoint.Publish(mapper.Map<PostUpdated>(post), cancellationToken);

        return new PublishPostResponse();
    }
}