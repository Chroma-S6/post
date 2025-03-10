using Common;

namespace Post.UseCases.Features.DeletePost;

public record DeletePostResponse(FailureType? FailureType = null, string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason);