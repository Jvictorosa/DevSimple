using DevSimple.Entities;

namespace DevSimple.Repositories
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(int userId);
        Task<Project?> GetProjectWithDetailsAsync(int id);
    }
}