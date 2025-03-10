using MediatR;
using Post.UseCases.Features.GetPostById;

namespace Post.UseCases.Features.GetPosts;

public record GetPostsRequest(Guid Id): IRequest<GetPostByIdResponse>;