using AutoMapper;
using Common;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostById;

public class GetPostByIdHandler(
    IPostRepository postRepository,
    IMapper mapper)
    : IRequestHandler<GetPostByIdRequest, GetPostByIdResponse>
{
    public async Task<GetPostByIdResponse> Handle(GetPostByIdRequest request, CancellationToken cancellationToken)
    {
        var response = await postRepository.GetPostById(request.Id);

        if (response == null)
        {
            return new GetPostByIdResponse(FailureType.NotFound, "Post not found");
        }

        return new GetPostByIdResponse(mapper.Map<GetPostResponse>(response));
    }
}