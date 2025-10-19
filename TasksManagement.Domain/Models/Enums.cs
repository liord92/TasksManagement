namespace TasksManagement.Domain.Models;

//TODO: Implement enums

public enum ManagedTaskStatus
{
    Pending,
    InProgress,
    completed,
    canceled

}
public enum Priority 
{
    Low,
    Medium,
    High,
    Critical

}
public enum ErrorCode
{
    Success,
    NotFound = 1
}