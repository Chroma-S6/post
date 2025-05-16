using Common;
using Common.Authentication;
using MediatR;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.UploadPost;

public class UploadPostHandler(
    IPostRepository postRepository,
    IFileRepository fileStorageRepository,
    IAuthenticationUtility authenticationUtility)
    : IRequestHandler<UploadPostRequest, UploadPostResponse>
{
    public async Task<UploadPostResponse> Handle(UploadPostRequest request, CancellationToken cancellationToken)
    {
        // Authenticate user
        if (!authenticationUtility.TryGetUserId(out var userId))
        {
            return new UploadPostResponse(FailureType.User, "User not found or unauthorized.");
        }

        // Retrieve the post from the database
        var post = await postRepository.GetPostById(request.Id);
        if (post == null || post.OwnerUserId != userId)
        {
            return new UploadPostResponse(FailureType.User, "Post not found.");
        }

        // Upload file to S3 storage

        var mediaUrl = await fileStorageRepository.UploadFile(request.Id, request.File.OpenReadStream(),
            request.File.ContentType, cancellationToken);
        if (string.IsNullOrEmpty(mediaUrl))
        {
            return new UploadPostResponse(FailureType.Server, "File upload failed.");
        }

        // Update the post’s media content list
        var updatedMediaContent = post.MediaContent.Append(new Uri(mediaUrl)).ToList();
        post.MediaContent = updatedMediaContent;


        var updateSuccess = await postRepository.UpdatePost(post);
        if (!updateSuccess)
        {
            return new UploadPostResponse(FailureType.Server, "Failed to update post with media URL.");
        }

        return new UploadPostResponse { MediaUrl = mediaUrl };
    }
}