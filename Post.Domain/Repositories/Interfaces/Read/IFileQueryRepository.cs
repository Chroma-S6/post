namespace Post.Domain.Repositories.Interfaces.Read;

public interface IFileQueryRepository
{
    Task<IDictionary<string, Uri>> GetPrivateFileUrls(Guid postId);
    Task<IDictionary<string, Uri>?> GetPrivateFileUploadUrls(Guid postId, IEnumerable<string> filenames);
}