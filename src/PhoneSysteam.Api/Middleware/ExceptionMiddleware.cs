using PhoneSysteam.Application.Exceptions;
using Serilog;
using System.Net;
using System.Text.Json;

namespace PhoneSysteam.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        Log.Error(ex, "Error occurred");

        HttpStatusCode statusCode = HttpStatusCode.InternalServerError;

        if (ex is NotFoundException)
            statusCode = HttpStatusCode.NotFound;
        else if (ex is ValidationException)
            statusCode = HttpStatusCode.BadRequest;
        else if (ex is UnauthorizedException)
            statusCode = HttpStatusCode.Unauthorized;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = ex.Message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}