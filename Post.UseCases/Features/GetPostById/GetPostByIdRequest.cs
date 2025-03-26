using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.GetPostById;

public record GetPostByIdRequest(Guid Id) : IRequest<GetPostByIdResponse>;

public class CreatePostRequestValidator : AbstractValidator<GetPostByIdRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
    }
}