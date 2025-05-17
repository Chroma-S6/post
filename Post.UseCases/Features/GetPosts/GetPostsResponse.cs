using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPosts;

public record GetPostsResponse(
    IEnumerable<GetPostResponse>? Entities,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public GetPostsResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}