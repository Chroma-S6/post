using AutoMapper;
using Post.Domain.Entities;
using Post.UseCases.Common;
using Post.UseCases.Features.GetPostById;
using Post.UseCases.Features.SavePost;

namespace Post.UseCases.Mappings;

public class PostMapping : Profile
{
    public PostMapping()
    {
        CreateMap<PostEntity, GetPostByIdResponse>();
        CreateMap<PostEntity, GetPostResponse>();
        CreateMap<SavePostRequest, PostEntity>();
    }
}