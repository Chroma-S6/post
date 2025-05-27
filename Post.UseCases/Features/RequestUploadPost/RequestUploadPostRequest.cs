using System.Runtime.InteropServices.JavaScript;
using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.RequestUploadPost;

public record RequestUploadPostRequest(Guid Id, IEnumerable<string> Filenames) : IRequest<RequestUploadPostResponse>;


public class RequestUploadPostRequestValidator : AbstractValidator<RequestUploadPostRequest>
{
    private static readonly List<string> AllowedUploadExtensions = [".jpg", ".jpeg", ".png"];
    public RequestUploadPostRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be an empty Guid");
        RuleFor(p => p.Filenames).NotEmpty().WithMessage("Filenames cannot be empty");
        RuleForEach(p => p.Filenames).NotEmpty();
        RuleForEach(p => p.Filenames).Must(fn => AllowedUploadExtensions.Any(fn.EndsWith));
    }
}