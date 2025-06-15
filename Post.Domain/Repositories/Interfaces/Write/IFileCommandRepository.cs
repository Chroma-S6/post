namespace Post.Domain.Repositories.Interfaces.Write;

public interface IFileCommandRepository
{
    Task<bool> PublishFiles(Guid postId);
    Task<IEnumerable<Uri>> GetPublicFileUrls(Guid postId);
    Task<bool> PrivatiseFiles(Guid postId);
    Task<bool> DeleteFile(Guid postId, string filename);
    Task<bool> DeleteAllFiles(Guid postId);
}