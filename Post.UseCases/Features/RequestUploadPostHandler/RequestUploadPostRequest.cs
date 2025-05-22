using MediatR;

namespace Post.UseCases.Features.RequestUploadPostHandler;

public record RequestUploadPostRequest(Guid Id, IEnumerable<string> Filenames) : IRequest<RequestUploadPostResponse>;