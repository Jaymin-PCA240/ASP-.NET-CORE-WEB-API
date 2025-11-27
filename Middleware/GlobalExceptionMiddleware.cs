using System.Net;
using System.Text.Json;
using MyWebApi.Models;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex);
        }
    }

    private Task HandleException(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var error = new ApiResponse<string>
        {
            Success = false,
            Message = ex.Message,
            Errors = new List<string> { ex.InnerException?.Message ?? "No inner exception"  }
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(error));
    }
}
