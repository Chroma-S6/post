using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.DeletePost;

public class DeletePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<DeletePostRequest, DeletePostResponse>
{
    public async Task<DeletePostResponse> Handle(DeletePostRequest request, CancellationToken cancellationToken)
    {
        var post = await postRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId) || post?.OwnerUserId != userId!)
            return new DeletePostResponse(FailureType.NotFound, "Post not found");

        if (!await postRepository.DeletePost(request.Id))
            return new DeletePostResponse(FailureType.Server, "Database failure");

        await publishEndpoint.Publish(new PostDeleted(request.Id), cancellationToken);

        return new DeletePostResponse();
    }
}