using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;

namespace Post.UseCases.Features.GetPostUploads;

public class GetPostUploadsHandler(
    IPostQueryRepository postQueryRepository,
    IFileQueryRepository fileQueryStorageRepository,
    IAuthenticationUtility authenticationUtility)
    : IRequestHandler<GetPostUploadsRequest, GetPostUploadsResponse>
{
    public async Task<GetPostUploadsResponse> Handle(GetPostUploadsRequest getPostUploadsRequest,
        CancellationToken cancellationToken)
    {
        // Authenticate user
        if (!authenticationUtility.TryGetUserId(out var userId))
            return new GetPostUploadsResponse(FailureType.User, "User not found or unauthorized.");

        // Retrieve the post from the database
        var post = await postQueryRepository.GetPostById(getPostUploadsRequest.Id);
        if (post == null || post.OwnerUserId != userId)
            return new GetPostUploadsResponse(FailureType.User, "Post not found.");

        var uploadUrls = await fileQueryStorageRepository.GetPrivateFileUrls(getPostUploadsRequest.Id);

        return new GetPostUploadsResponse(uploadUrls);
    }
}