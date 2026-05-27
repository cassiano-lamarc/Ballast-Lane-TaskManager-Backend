using TaskManager.Domain.DTO;
using TaskManager.Domain.DTO.Requests;

namespace TaskManager.Domain.Interfaces;

public interface ITaskService
{
    Task<Guid> CreateAsync(TaskRequest task);
    Task<Domain.Entities.Task?> GetByIdAsync(Guid id);
    Task<List<Domain.Entities.Task>> GetByUserIdAsync(Guid userId);
    Task<bool> UpdateAsync(TaskRequest task);
    Task<bool> DeleteAsync(Guid id);
}
