namespace Post.UseCases.Common;

public record GetPostResponse(
    Guid Id,
    string Caption,
    IEnumerable<Uri> MediaContent,
    string OwnerUserId,
    DateTime Created,
    bool IsPublished);