using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.RequestUploadPost;

public record RequestUploadPostRequest(Guid Id, IEnumerable<string> Filenames) : IRequest<RequestUploadPostResponse>;

public class RequestUploadPostRequestValidator : AbstractValidator<RequestUploadPostRequest>
{
    public RequestUploadPostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be an empty Guid");
        RuleFor(p => p.Filenames).NotEmpty().WithMessage("Filenames cannot be empty");
    }
}