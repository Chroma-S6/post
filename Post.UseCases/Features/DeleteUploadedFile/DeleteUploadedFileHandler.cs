using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Post.Contract.Events;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.DeleteUploadedFile;

public class DeleteUploadedFileHandler(
    IPostRepository postRepository,
    IFileRepository fileRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<DeleteUploadedFileRequest, DeleteUploadedFileResponse>
{
    public async Task<DeleteUploadedFileResponse> Handle(DeleteUploadedFileRequest request, CancellationToken cancellationToken)
    {
        var post = await postRepository.GetPostById(request.Id);

        if (!authenticationUtility.TryGetUserId(out var userId))
            return new DeleteUploadedFileResponse(FailureType.User, "No user found.");

        if (post == null || post.OwnerUserId != userId)
        {
            return new DeleteUploadedFileResponse(FailureType.User, "Post not found.");
        }

        if (!await fileRepository.DeleteFile(request.Id, request.Filename))
        {
            return new DeleteUploadedFileResponse(FailureType.User, "File storage error");
        }

        return new DeleteUploadedFileResponse();
    }
}