using AutoMapper;
using Post.Domain.Entities;
using Post.Domain.Entities.Write;
using Post.UseCases.Common;
using Post.UseCases.Features.GetPostById;
using Post.UseCases.Features.SavePost;

namespace Post.UseCases.Mappings;

public class PostMapping : Profile
{
    public PostMapping()
    {
        CreateMap<PostWriteEntity, GetPostByIdResponse>();
        CreateMap<PostWriteEntity, GetPostResponse>();
        CreateMap<SavePostRequest, PostWriteEntity>();
    }
}