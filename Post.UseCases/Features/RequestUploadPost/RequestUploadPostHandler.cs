using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.RequestUploadPost;

public class RequestUploadPostHandler(
    IPostRepository postRepository,
    IFileRepository fileStorageRepository,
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
        var post = await postRepository.GetPostById(request.Id);
        if (post == null || post.OwnerUserId != userId)
            return new RequestUploadPostResponse(FailureType.User, "Post not found.");

        var uploadUrls = await fileStorageRepository.GetPrivateFileUploadUrls(request.Id, request.Filenames);

        return new RequestUploadPostResponse(uploadUrls);
    }
}