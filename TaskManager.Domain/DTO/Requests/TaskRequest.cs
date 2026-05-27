namespace TaskManager.Domain.DTO.Requests
{
    public class TaskRequest
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }

    }
}
