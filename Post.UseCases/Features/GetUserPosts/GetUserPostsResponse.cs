using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetUserPosts;

public record GetUserPostsResponse(
    IEnumerable<GetPostResponse>? Entities,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public GetUserPostsResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }
}