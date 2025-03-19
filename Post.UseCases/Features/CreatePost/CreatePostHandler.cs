using AutoMapper;
using Common;
using Common.Authentication;
using FluentValidation;
using MediatR;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;

namespace Post.UseCases.Features.CreatePost;

public class CreatePostHandler(
    IPostRepository postRepository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IValidator<CreatePostRequest> validator)
    : IRequestHandler<CreatePostRequest, CreatePostResponse>
{
    public async Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken cancellationToken)
    {
        var validationResponse = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResponse.IsValid)
        {
            return new CreatePostResponse(FailureType.User, validationResponse.Errors.Select(e => e.ErrorMessage));
        }

        if (!authenticationUtility.TryGetUserId(out var userId))
            return new CreatePostResponse(FailureType.User, ["No user found."]);

        var post = mapper.Map<PostEntity>(request);

        post.OwnerUserId = userId!;

        var postId = await postRepository.CreatePost(post);

        if (!postId.HasValue)
            return new CreatePostResponse(FailureType.Server, ["Database failure"]);

        return new CreatePostResponse();
    }
}