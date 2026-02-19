namespace TaskManager.API.DTOs
{
    public class TaskByUserDTO
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? TaskName { get; set; }
        public int CompleteCount { get; set; }

        public int TotalTasks { get; set; }
    }
}
