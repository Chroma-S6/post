using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.GetPostUploads;

public record GetPostUploadsRequest(Guid Id) : IRequest<GetPostUploadsResponse>;

public class RequestUploadPostRequestValidator : AbstractValidator<GetPostUploadsRequest>
{
    public RequestUploadPostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be an empty Guid");
    }
}