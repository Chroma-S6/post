using MediatR;

namespace Post.UseCases.Features.DeletePost;

public record DeletePostRequest(Guid Id) : IRequest<DeletePostResponse>;