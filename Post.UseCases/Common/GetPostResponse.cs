namespace Post.UseCases.Common;

public record GetPostResponse(
    Guid Id,
    string? TextContent,
    IEnumerable<Uri> MediaContent,
    string OwnerUserId,
    DateTime Created,
    bool IsPublished);