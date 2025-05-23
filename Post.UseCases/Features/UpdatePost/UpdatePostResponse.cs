using Common;

namespace Post.UseCases.Features.UpdatePost;

public record UpdatePostResponse(
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public UpdatePostResponse(FailureType? failureType, string? failureReason) : this(failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}