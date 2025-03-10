using Common;

namespace Post.UseCases.Features.UpdatePost;

public record UpdatePostResponse(FailureType? FailureType = null, string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason);