using Common;

namespace Post.UseCases.Features.CreatePost;

public record CreatePostResponse(
    Guid? Id,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public CreatePostResponse(FailureType? FailureType = null, IEnumerable<string>? FailureReasons = null) : this(null,
        FailureType,
        FailureReasons)
    {
    }

    public CreatePostResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}