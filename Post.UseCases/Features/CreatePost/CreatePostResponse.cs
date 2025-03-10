using Common;

namespace Post.UseCases.Features.CreatePost;

public record CreatePostResponse(
    Guid? Id,
    FailureType? FailureType = null,
    string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason)
{
    public CreatePostResponse(FailureType? FailureType = null, string? FailureReason = null) : this(null, FailureType,
        FailureReason)
    {
    }
}