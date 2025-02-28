namespace Post.Data.Dbo;

public class PostDbo
{
    public Guid Id { get; set; }
    public string? TextContent { get; set; }
    public IEnumerable<Uri> MediaContent { get; set; }
    public PostDbo? OwnerUserId { get; set; }
    public DateTime Created { get; set; }
    public ICollection<string>? Tags {get; set;}
}