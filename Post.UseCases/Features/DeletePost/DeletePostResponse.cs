using Common;

namespace Post.UseCases.Features.DeletePost;

public record DeletePostResponse(
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public DeletePostResponse(FailureType? failureType, string? failureReason) : this(failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}