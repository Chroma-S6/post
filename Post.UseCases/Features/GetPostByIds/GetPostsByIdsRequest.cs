using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.GetPostByIds;

public record GetPostsByIdsRequest(IEnumerable<Guid> Ids) : IRequest<GetPostsByIdsResponse>;

public class GetPostsByIdsRequestValidator : AbstractValidator<GetPostsByIdsRequest>
{
    public GetPostsByIdsRequestValidator()
    {
        RuleFor(p => p.Ids).NotEmpty();
    }
}