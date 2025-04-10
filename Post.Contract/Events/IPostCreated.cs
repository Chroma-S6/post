namespace Post.Contract.Events;

public record PostCreated(Guid Id, string OwnerUserId, DateTime Created, string Caption, bool IsPublished);

public record PostUpdated(Guid Id, string Caption, bool IsPublished);

public record PostDeleted(Guid Id);