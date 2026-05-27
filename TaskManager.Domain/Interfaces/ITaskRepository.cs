namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<Domain.Entities.Task> CreateAsync(Domain.Entities.Task task);
        Task<Domain.Entities.Task?> GetByIdAsync(Guid id);
        Task<List<Domain.Entities.Task>> GetByUserIdAsync(Guid userId);
        Task<bool> UpdateAsync(Domain.Entities.Task task);
        Task<bool> DeleteAsync(Guid id);
    }
}
