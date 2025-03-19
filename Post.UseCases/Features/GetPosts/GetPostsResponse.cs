using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPosts;

public record GetPostsResponse(
    IEnumerable<GetPostResponse> Entities,
    FailureType? FailureType = null,
    string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason)
{
    // public GetPostsResponse(FailureType? FailureType = null, string? FailureReason = null) : this(null, FailureType,
    //     FailureReason)
    // {
    // }
}