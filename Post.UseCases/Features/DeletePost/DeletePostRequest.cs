using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.DeletePost;

public record DeletePostRequest(Guid Id) : IRequest<DeletePostResponse>;

public class DeletePostRequestValidator : AbstractValidator<DeletePostRequest>
{
    public DeletePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
    }
}