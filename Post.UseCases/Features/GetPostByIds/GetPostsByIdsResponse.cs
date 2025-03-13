using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostByIds;

public record GetPostsByIdsResponse(
    IEnumerable<GetPostResponse> Entities,
    FailureType? FailureType = null,
    string? FailureReason = null) : BaseResponse(FailureType, FailureReason);