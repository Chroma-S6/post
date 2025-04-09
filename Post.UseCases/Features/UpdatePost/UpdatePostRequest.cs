using Common;
using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.UpdatePost;

public record UpdatePostRequest(
    Guid Id,
    string TextContent) : IRequest<UpdatePostResponse>;

public class UpdatePostRequestValidator : AbstractValidator<UpdatePostRequest>
{
    public UpdatePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
        RuleFor(p => p.TextContent).NotEmpty().MaximumLength(ChromaConstants.MaximumMessageLength);
    }
}