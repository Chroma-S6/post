using AutoMapper;
using Post.Domain.Entities;
using Post.UseCases.Common;
using Post.UseCases.Features.CreatePost;
using Post.UseCases.Features.GetPostById;
using Post.UseCases.Features.UpdatePost;

namespace Post.UseCases.Mappings;

public class PostMapping : Profile
{
    public PostMapping()
    {
        CreateMap<PostEntity, GetPostByIdResponse>();
        CreateMap<PostEntity, GetPostResponse>();
        CreateMap<CreatePostRequest, PostEntity>();
        CreateMap<UpdatePostRequest, PostEntity>();
    }
}