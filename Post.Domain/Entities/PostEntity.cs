using System.Runtime.InteropServices.JavaScript;

namespace Post.Domain.Entities;

public class PostEntity
{
    public Guid Id { get; set; }
    public string? TextContent { get; set; }
    public IEnumerable<Uri> MediaContent { get; set; } = [];
    public string OwnerUserId { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public bool IsPublished { get; set; }
}