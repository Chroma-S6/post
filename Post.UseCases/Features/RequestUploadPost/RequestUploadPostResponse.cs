using Common;

namespace Post.UseCases.Features.RequestUploadPost;

public record RequestUploadPostResponse(
    IDictionary<string, Uri>? Uris,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public RequestUploadPostResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }

    public RequestUploadPostResponse() : this(null, null, null)
    {

    }
}