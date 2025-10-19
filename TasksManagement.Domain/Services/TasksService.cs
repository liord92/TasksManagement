using System.Threading.Tasks;
using TasksManagement.Domain.Interfaces;
using TasksManagement.Domain.Models;

namespace TasksManagement.Domain.Services;

public class TasksService : ITasksService
{
    //TODO: implement TasksService
    private readonly ITaskRepository _taskRepository;
    private List<ManagedTask> result;
    private ManagedTask task;

    public TasksService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }
    public Task<Result<ManagedTask>> Create(ManagedTask task)
    {
        var Newtask = new ManagedTask
        {
            id = task.id,
            title = task.title,
            description = task.description,
            Status = task.Status,
            priority = task.priority,
            CreatedAt = task.CreatedAt,
            CompletedAt = task.CompletedAt
        };

        _taskRepository.Create(Newtask);
        return Task.FromResult(new Result<ManagedTask>
        {
            Data = task,
            ErrorCode = ErrorCode.Success,
            ErrorDescription = ""
        });
    }

    public Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus status)
    {
        var res = _taskRepository.Get(status);
        return Task.FromResult(new Result<List<ManagedTask>>
        {
            Data = res.Result.Data,
            ErrorCode = ErrorCode.Success,
            ErrorDescription = ""
        });
    }

    public Task<Result<ManagedTask>> GetById(int id)
    {
        var res = _taskRepository.GetById(id);

        return Task.FromResult(new Result<ManagedTask>
        {
            Data = res.Result.Data,
            ErrorCode = ErrorCode.Success,
            ErrorDescription = ""
        });

    }
}
