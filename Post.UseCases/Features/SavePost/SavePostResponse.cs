using Common;

namespace Post.UseCases.Features.SavePost;

public record SavePostResponse(
    Guid? Id,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public SavePostResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}