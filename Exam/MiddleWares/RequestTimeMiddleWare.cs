using System.Net;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Npgsql;
public class RequestTimeMiddleware(RequestDelegate del, ILogger<RequestTimeMiddleware> logger)
{
    private readonly RequestDelegate _del = del;
    private readonly ILogger<RequestTimeMiddleware> _logger = logger;
    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation(
            "Incoming request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path
        );
        var ss = DateTime.Now;
        try
        {
            await _del(context);
        }
        catch
        {
            _logger.LogError("The request was not successful");
        }
        var ee = DateTime.Now;
        _logger.LogInformation("The request was finished!");
        Console.WriteLine($"Request took {(ee - ss).Milliseconds} ms");
    }
}