using Common;

namespace Post.UseCases.Features.DeleteUploadedFile;

public record DeleteUploadedFileResponse(
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public DeleteUploadedFileResponse(FailureType? failureType, string? failureReason) : this(failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}