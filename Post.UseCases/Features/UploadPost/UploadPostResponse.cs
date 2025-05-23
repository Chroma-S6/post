using Common;

namespace Post.UseCases.Features.UploadPost;

public record UploadPostResponse(
    Guid? Id = null,
    string? MediaUrl = null,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public UploadPostResponse(string mediaUrl) : this(null, mediaUrl)
    {
    }

    public UploadPostResponse(FailureType? failureType, string? failureReason) : this(null, null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}