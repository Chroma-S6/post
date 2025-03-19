using Common;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostById;

public record GetPostByIdResponse(
    GetPostResponse? Entity,
    FailureType? FailureType = null,
    string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason)
{
    public GetPostByIdResponse(FailureType? FailureType = null, string? FailureReason = null)
        : this(null, FailureType, FailureReason)
    {
    }
}