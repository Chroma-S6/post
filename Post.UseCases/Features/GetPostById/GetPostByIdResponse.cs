using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostById;

public record GetPostByIdResponse(
    GetPostResponse? Entity,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public GetPostByIdResponse(FailureType? FailureType = null, string? failureReason = null)
        : this(null, FailureType, [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}