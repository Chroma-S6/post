using System.Runtime.InteropServices.JavaScript;

namespace Post.Domain.Entities;

public record PostEntity(
    Guid Id,
    string? TextContent,
    IEnumerable<Uri> MediaContent,
    Guid OwnerUserId,
    DateTime Created,
    bool IsPublished
);