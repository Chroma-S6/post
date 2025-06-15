using AutoMapper;
using Common;
using MediatR;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Common;

namespace Post.UseCases.Features.GetPostById;

public class GetPostByIdHandler(
    IPostQueryRepository postQueryRepository,
    IMapper mapper)
    : IRequestHandler<GetPostByIdRequest, GetPostByIdResponse>
{
    public async Task<GetPostByIdResponse> Handle(GetPostByIdRequest request, CancellationToken cancellationToken)
    {
        var response = await postQueryRepository.GetPostById(request.Id);

        if (response == null) return new GetPostByIdResponse(FailureType.NotFound, "Post not found");

        return new GetPostByIdResponse(mapper.Map<GetPostResponse>(response));
    }
}