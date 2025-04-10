using Common;
using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.UpdatePost;

public record UpdatePostRequest(
    Guid Id,
    string Caption) : IRequest<UpdatePostResponse>;

public class UpdatePostRequestValidator : AbstractValidator<UpdatePostRequest>
{
    public UpdatePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
        RuleFor(p => p.Caption).NotEmpty().MaximumLength(ChromaConstants.MaximumMessageLength);
    }
}