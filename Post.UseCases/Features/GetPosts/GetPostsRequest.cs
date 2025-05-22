using FluentValidation;
using MediatR;

namespace Post.UseCases.Features.GetPosts;

public record GetPostsRequest(int Limit, int Offset) : IRequest<GetPostsResponse>;

public class GetPostsRequestValidator : AbstractValidator<GetPostsRequest>
{
    public GetPostsRequestValidator()
    {
        RuleFor(p => p.Limit).GreaterThan(0);
        RuleFor(p => p.Offset).GreaterThanOrEqualTo(0);
    }
}