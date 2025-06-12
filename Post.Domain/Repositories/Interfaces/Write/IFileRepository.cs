namespace Post.Domain.Repositories.Interfaces.Write;

public interface IFileRepository
{
    Task<bool> PublishFiles(Guid postId);
    Task<bool> PrivatiseFiles(Guid postId);
    Task<bool> DeleteFile(Guid postId, string filename);
    Task<bool> DeleteAllFiles(Guid postId);
}