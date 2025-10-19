using TasksManagement.Domain.Interfaces;
using TasksManagement.Domain.Models;

namespace TasksManagement.Data;

public class TaskRepository : ITaskRepository
{
    private static readonly List<ManagedTask> _tasks = new List<ManagedTask>();
    //TODO: Implement the repository as In-Memory data layer
    public Task<Result<ManagedTask>> Create(ManagedTask task)
    {
        _tasks.Add(task);
        return Task.FromResult(new Result<ManagedTask>
        {
            Data = task,
            ErrorCode = ErrorCode.Success,
            ErrorDescription = ""
        });
    }

    public Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus? status)
    {
        List<ManagedTask> result;

        if (status.HasValue)
        {
            result = _tasks.Where(t => t.Status == status.Value).ToList();
        }
        else
        {
            result = _tasks.ToList();
        }
        if (!result.Any())
        {
            return Task.FromResult(new Result<List<ManagedTask>>
            {
                Data = new List<ManagedTask>(),
                ErrorCode = ErrorCode.NotFound,
                ErrorDescription = "No tasks found matching the criteria."
            });
        }
        return Task.FromResult(new Result<List<ManagedTask>>
        {
            Data = result,
            ErrorCode = ErrorCode.Success,
            ErrorDescription = ""
        });
    }

    public Task<Result<ManagedTask>> GetById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.id == id);

        if (task == null)
        {
            return Task.FromResult(new Result<ManagedTask>
            {
                Data = null,
                ErrorCode = ErrorCode.NotFound,
                ErrorDescription = $"Task with id {id} was not found."
            });
        }


        return Task.FromResult(new Result<ManagedTask>
        {
            Data = task,
            ErrorCode = ErrorCode.Success,
            ErrorDescription = ""
        });
    }
}
