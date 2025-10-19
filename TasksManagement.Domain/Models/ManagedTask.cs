namespace TasksManagement.Domain.Models;

public class ManagedTask
{
    public int id { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public ManagedTaskStatus Status  { get; set; }
    public Priority priority { get; set; }
    public string CreatedAt { get; set; }
    public string CompletedAt { get; set; }
}
