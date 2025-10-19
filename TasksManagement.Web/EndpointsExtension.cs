using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TasksManagement.Domain.Models;
using TasksManagement.Domain.Services;

namespace TasksManagement.Web;

public static class EndpointsExtension
{
    public static void MapEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("api/v1");


        group.MapGet("/tasks",  (ITasksService service, ManagedTaskStatus? status) =>
        {
            var result = service.Get(status ?? default);
            return result.Result.Data;
        })
            .WithName("GetTasks")
             .AddEndpointFilter<LoggingFilter>()
             .WithOpenApi();

        group.MapGet("/tasks/{id}",(ITasksService service, int id ) =>
        {
            var res = service.GetById(id).ContinueWith(t => t.Result.Data);
            return res;
        })
            .WithName("GetTaskById")
             .AddEndpointFilter<LoggingFilter>()
             .WithOpenApi();

        group.MapPost("/tasks", (ITasksService service, ManagedTask task) =>
        {
            var res = service.Create(task).ContinueWith(t => t.Result.Data);
            return res;
        })
            .WithName("CreateTask")
             .AddEndpointFilter<LoggingFilter>()
             .WithOpenApi();
    }

    //TODO: You can implement and use this method for mapping Result to Api IResult
    //public static IResult GetHttpResult<T>(this Result<T> result)
    //{
    //}
}