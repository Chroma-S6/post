using Common;
using FluentValidation;
using MediatR;
using Post.UseCases.Features.SavePost;

namespace Post.UseCases.Features.PublishPost;

public record PublishPostRequest(Guid Id, bool Publish = true) : IRequest<PublishPostResponse>;

public class PublishPostRequestValidator : AbstractValidator<PublishPostRequest>
{
    public PublishPostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be an empty Guid");
    }
}