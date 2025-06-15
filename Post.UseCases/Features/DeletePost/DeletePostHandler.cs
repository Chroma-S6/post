using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.UseCases.Features.DeletePost;

public class DeletePostHandler(
    IPostCommandRepository postCommandRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<DeletePostRequest, DeletePostResponse>
{
    public async Task<DeletePostResponse> Handle(DeletePostRequest request, CancellationToken cancellationToken)
    {
        var post = await postCommandRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId) || post?.OwnerUserId != userId!)
            return new DeletePostResponse(FailureType.NotFound, "Post not found");

        if (!await postCommandRepository.DeletePost(request.Id))
            return new DeletePostResponse(FailureType.Server, "Database failure");

        await publishEndpoint.Publish(new PostDeleted(request.Id), cancellationToken);

        return new DeletePostResponse();
    }
}