using TaskManager.Domain.DTO.Requests;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<Guid> CreateAsync(TaskRequest task)
        {
            var newTask = await _taskRepository.CreateAsync(Domain.Entities.Task.Create(task));

            return newTask.Id;
        }

        public async Task<bool> DeleteAsync(Guid id) => await _taskRepository.DeleteAsync(id);



        public async Task<Domain.Entities.Task?> GetByIdAsync(Guid id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            return task;
        }

        public async Task<List<Domain.Entities.Task>> GetByUserIdAsync(Guid userId)
        {
            var tasks = await _taskRepository.GetByUserIdAsync(userId);

            return tasks;
        }

        public async Task<bool> UpdateAsync(TaskRequest task)
        {
            var taskToUpdate = await _taskRepository.GetByIdAsync(task.Id);
            if (taskToUpdate == null)
                return false;

            taskToUpdate!.DueDate = task.DueDate;
            taskToUpdate!.Description = task.Description;
            taskToUpdate!.Title = task.Title;
            
            await _taskRepository.UpdateAsync(taskToUpdate);

            return true;
        }
    }
}
