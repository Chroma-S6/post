namespace Post.Domain.Entities.Write;

public class PostWriteEntity
{
    public Guid Id { get; set; }
    public string? Caption { get; set; }
    public IEnumerable<Uri> MediaContent { get; set; } = [];
    public string OwnerUserId { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public bool IsPublished { get; set; }
}