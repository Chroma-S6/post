namespace Post.Domain.Repositories.Interfaces;

public interface IFileRepository
{
    Task<IDictionary<string, Uri>> GetPrivateFileUrls(Guid postId);
    Task<IEnumerable<Uri>> GetPublicFileUrls(Guid postId);
    Task<IDictionary<string, Uri>?> GetPrivateFileUploadUrls(Guid postId, IEnumerable<string> filenames);
    Task<bool> MoveFilesToPublic(Guid postId);
    Task<bool> MoveFilesToPrivate(Guid postId);
    Task DeleteFile(Guid postId, string filename);
    Task<bool> DeleteAllFiles(Guid postId);
}