using Common;

namespace Post.UseCases.Features.GetPostUploads;

public record GetPostUploadsResponse(
    IDictionary<string, Uri>? Uris,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public GetPostUploadsResponse(FailureType? failureType, string? failureReason) : this(null, failureType,
        [failureReason ?? throw new InvalidOperationException("")])
    {
    }

    public GetPostUploadsResponse() : this(null, null, null)
    {

    }
}