using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.DeleteUploadedFile;

public record DeleteUploadedFileRequest(Guid Id, string Filename) : IRequest<DeleteUploadedFileResponse>;

public class DeleteUploadedFileRequestValidator : AbstractValidator<DeleteUploadedFileRequest>
{
    public DeleteUploadedFileRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be an empty Guid");
        RuleFor(p => p.Filename).NotEmpty();
    }
}