using System.Reflection;
using Common.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Post.UseCases.Common;
using Post.UseCases.Features.GetPostById;

namespace Post.UseCases.Extensions;

public static class IServiceCollectionExtension
{
    public static IServiceCollection AddLogic(this IServiceCollection collection)
    {
        collection.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssemblyContaining<GetPostByIdHandler>();
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        collection.AddValidatorsFromAssemblyContaining<GetPostResponse>();
        return collection;
    }
}