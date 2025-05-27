namespace Post.Domain.Repositories.Interfaces;

public interface IFileRepository
{
    Task<IDictionary<string, Uri>> GetPrivateFileUrls(Guid postId);
    Task<IEnumerable<Uri>> GetPublicFileUrls(Guid postId);
    Task<IDictionary<string, Uri>?> GetPrivateFileUploadUrls(Guid postId, IEnumerable<string> filenames);
    Task<bool> PublishFiles(Guid postId);
    Task<bool> PrivatiseFiles(Guid postId);
    Task<bool> DeleteFile(Guid postId, string filename);
    Task<bool> DeleteAllFiles(Guid postId);
}