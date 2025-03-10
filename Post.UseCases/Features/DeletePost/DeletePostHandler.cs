using AutoMapper;
using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.DeletePost;

public class DeletePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility)
    : IRequestHandler<DeletePostRequest, DeletePostResponse>
{
    public async Task<DeletePostResponse> Handle(DeletePostRequest request, CancellationToken cancellationToken)
    {
        var post = await postRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId) || post?.OwnerUserId != userId!.Value)
            return new DeletePostResponse(FailureType.User, "No user found.");

        if (!await postRepository.DeletePost(request.Id))
            return new DeletePostResponse(FailureType.Server, "Database failure");
        return new DeletePostResponse();
    }
}