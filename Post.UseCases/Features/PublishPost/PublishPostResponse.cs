using Common;

namespace Post.UseCases.Features.PublishPost;

public record PublishPostResponse(
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public PublishPostResponse(FailureType? failureType, string? failureReason) : this(failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}