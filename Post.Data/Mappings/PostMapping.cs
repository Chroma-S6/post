using AM = AutoMapper;
using Post.Contract.Events;
using Post.Data.Dbo;
using Post.Domain.Entities;

namespace Post.Data.Mappings;

public class PostMapping : AM.Profile
{
    public PostMapping()
    {
        CreateMap<PostDbo, PostEntity>();
        CreateMap<PostEntity, PostDbo>();
        CreateMap<PostEntity, PostCreated>();
        CreateMap<PostEntity, PostUpdated>();
    }
}