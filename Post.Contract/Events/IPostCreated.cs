namespace Post.Contract.Events;

public record PostCreated(Guid Id, Guid OwnerUserId, DateTime Created, string TextContent, bool IsPublished);

public record PostUpdated(Guid Id, string TextContent, bool IsPublished);

public record PostDeleted(Guid Id);