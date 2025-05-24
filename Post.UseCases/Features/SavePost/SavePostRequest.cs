using Common;
using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.SavePost;

public record SavePostRequest(Guid? Id, string Caption) : IRequest<SavePostResponse>;

public class SavePostRequestValidator : AbstractValidator<SavePostRequest>
{
    public SavePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be an empty Guid");
        RuleFor(p => p.Caption).MaximumLength(ChromaConstants.MaximumMessageLength);
    }
}