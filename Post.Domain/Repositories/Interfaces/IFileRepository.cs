using Microsoft.AspNetCore.Http;

namespace Post.Domain.Repositories.Interfaces;

public interface IFileRepository
{
    Task<string?> UploadFile(Guid postId, Stream fileStream, string fileContentType, CancellationToken cancellationToken);
    Task<IEnumerable<Guid>> GetFiles(Guid postId);
    Task<bool> DeleteFile(Guid postId, Guid fileId);
}