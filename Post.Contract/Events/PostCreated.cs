namespace Post.Contract.Events;

public record PostCreated(Guid Id, string OwnerUserId, DateTime Created, string Caption, bool IsPublished);