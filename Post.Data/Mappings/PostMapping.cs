using AM = AutoMapper;
using Post.Contract.Events;
using Post.Data.Dbo;
using Post.Domain.Entities;
using Post.Domain.Entities.Write;

namespace Post.Data.Mappings;

public class PostMapping : AM.Profile
{
    public PostMapping()
    {
        CreateMap<PostDbo, PostWriteEntity>();
        CreateMap<PostWriteEntity, PostDbo>();
        CreateMap<PostWriteEntity, PostCreated>();
        CreateMap<PostWriteEntity, PostUpdated>();
    }
}