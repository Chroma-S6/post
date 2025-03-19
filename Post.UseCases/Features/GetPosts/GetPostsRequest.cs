using MediatR;

namespace Post.UseCases.Features.GetPosts;

public record GetPostsRequest(int Limit, int Offset) : IRequest<GetPostsResponse>;