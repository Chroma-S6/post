using FluentValidation;
using MediatR;
using Post.UseCases.Features.DeletePost;

namespace Post.UseCases.Features.CreatePost;

public record CreatePostRequest(Guid Id, string TextContent): IRequest<CreatePostResponse>;

//TODO: Implement the other validators based on this template
public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
        RuleFor(p => p.TextContent).NotEmpty().MaximumLength(2200);
    }
}