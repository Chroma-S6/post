using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.UseCases.Features.RequestUploadPost;

public class RequestUploadPostHandler(
    IPostQueryRepository postQueryRepository,
    IFileQueryRepository fileQueryRepository,
    IAuthenticationUtility authenticationUtility)
    : IRequestHandler<RequestUploadPostRequest, RequestUploadPostResponse>
{
    public async Task<RequestUploadPostResponse> Handle(RequestUploadPostRequest request,
        CancellationToken cancellationToken)
    {
        // Authenticate user
        if (!authenticationUtility.TryGetUserId(out var userId))
            return new RequestUploadPostResponse(FailureType.User, "User not found or unauthorized.");

        // Retrieve the post from the database
        var post = await postQueryRepository.GetPostById(request.Id);
        if (post == null || post.OwnerUserId != userId)
            return new RequestUploadPostResponse(FailureType.User, "Post not found.");

        var uploadUrls = await fileQueryRepository.GetPrivateFileUploadUrls(request.Id, request.Filenames);

        return new RequestUploadPostResponse(uploadUrls);
    }
}