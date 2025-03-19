using AutoMapper;
using Post.Data.Dbo;
using Post.Domain.Entities;

namespace Post.Data.Mappings;

public class PostMapping: Profile
{
    public PostMapping()
    {
        CreateMap<PostDbo, PostEntity>();
        CreateMap<PostEntity, PostDbo>();
    }
}