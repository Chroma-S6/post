using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.GetUserPosts;

public record GetUserPostsRequest(int Limit, int Offset, bool UnpublishedOnly) : IRequest<GetUserPostsResponse>;

public class GetUnpublishedPostsRequestValidator : AbstractValidator<GetUserPostsRequest>
{
    public GetUnpublishedPostsRequestValidator()
    {
        RuleFor(p => p.Limit).GreaterThan(0);
        RuleFor(p => p.Offset).GreaterThanOrEqualTo(0);
    }
}