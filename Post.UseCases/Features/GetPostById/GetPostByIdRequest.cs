using MediatR;

namespace Post.UseCases.Features.GetPostById;

public record GetPostByIdRequest(Guid Id) : IRequest<GetPostByIdResponse>;