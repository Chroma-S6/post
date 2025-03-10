using MediatR;
using Post.UseCases.Features.DeletePost;

namespace Post.UseCases.Features.CreatePost;

public record CreatePostRequest(Guid Id): IRequest<CreatePostResponse>;