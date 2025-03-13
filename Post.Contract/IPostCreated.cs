namespace Post.Contract;

public interface IPostCreated
{
    public interface IPostCreated
    {
        Guid Id { get; }
        Guid OwnerUserId { get;}
        DateTime Created { get;}
        string? TextContent { get;}
        IEnumerable<Uri> MediaContent { get;}
        ICollection<string>? Tags { get; }
    }
}