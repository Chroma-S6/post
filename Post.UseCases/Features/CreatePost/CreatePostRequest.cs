using Common;
using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.CreatePost;

public record CreatePostRequest(Guid Id, string TextContent): IRequest<CreatePostResponse>;

public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
        RuleFor(p => p.TextContent).NotEmpty().MaximumLength(ChromaConstants.MaximumMessageLength);
    }
}