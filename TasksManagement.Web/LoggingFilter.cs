namespace TasksManagement.Web;


public class LoggingFilter : IEndpointFilter
{
    private readonly ILogger<LoggingFilter> _logger;

    public LoggingFilter(ILogger<LoggingFilter> logger)
    {
        _logger = logger;
    }
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        //TODO: Implement logging filter
        var httpContext = context.HttpContext;
        var method = httpContext.Request.Method;
        var path = httpContext.Request.Path;
        _logger.LogInformation("Request started: {Method} {Path}", method, path);

        var startTime = DateTime.UtcNow;

        var response = await next(context);

        var duration = DateTime.UtcNow - startTime;

        _logger.LogInformation("Request finished: {Method} {Path} in {Duration} ms", method, path, duration.TotalMilliseconds);

        return response;
    }
}
