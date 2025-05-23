using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostByIds;

public record GetPostsByIdsResponse(
    IEnumerable<GetPostResponse>? Entities,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public GetPostsByIdsResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}