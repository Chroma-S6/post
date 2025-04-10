namespace Post.Contract.Events;

public record PostUpdated(Guid Id, string Caption, bool IsPublished);