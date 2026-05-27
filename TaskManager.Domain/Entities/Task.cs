using TaskManager.Domain.DTO.Requests;

namespace TaskManager.Domain.Entities
{
    public class Task
    {
        public Guid Id { get; init; }
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }

        public static Task Create(TaskRequest taskRequest)
        {
            return new Task
            {
                Id = Guid.NewGuid(),
                UserId = taskRequest.UserId,
                Title = taskRequest.Title,
                Description = taskRequest.Description,
                DueDate = taskRequest.DueDate
            };
        }
    }
}
