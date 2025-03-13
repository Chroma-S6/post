using AutoMapper;
using Post.Domain.Entities;
using Post.UseCases.Common;
using Post.UseCases.Features.CreatePost;
using Post.UseCases.Features.GetPostById;

namespace Post.UseCases.Mappings;

public class PostMappings : Profile
{
    public PostMappings()
    {
        CreateMap<PostEntity, GetPostByIdResponse>();
        CreateMap<PostEntity, GetPostResponse>();
        CreateMap<CreatePostRequest, PostEntity>();
    }
}