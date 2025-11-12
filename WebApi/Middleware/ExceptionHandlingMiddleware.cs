using System.Net;
using System.Text.Json;
using FluentValidation;
using Application.Common.Exceptions;

namespace WebApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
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

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An unhandled exception occurred");

        var response = context.Response;
        response.ContentType = "application/json";

        object errorResponse;
        switch (exception)
        {
            case Application.Common.Exceptions.ValidationException validationEx:
                errorResponse = new
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Validation failed",
                    Errors = validationEx.Errors
                };
                break;

            case FluentValidation.ValidationException fluentValidationEx:
                errorResponse = new
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Validation failed",
                    Errors = fluentValidationEx.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Message = e.ErrorMessage
                    })
                };
                break;

            case NotFoundException notFoundEx:
                errorResponse = new
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Message = notFoundEx.Message,
                    Errors = (object?)null
                };
                break;

            case ForbiddenAccessException forbiddenEx:
                errorResponse = new
                {
                    StatusCode = (int)HttpStatusCode.Forbidden,
                    Message = forbiddenEx.Message,
                    Errors = (object?)null
                };
                break;

            default:
                errorResponse = new
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = "An internal server error occurred",
                    Errors = (object?)null
                };
                break;
        }

        response.StatusCode = (int)errorResponse.GetType().GetProperty("StatusCode")!.GetValue(errorResponse)!;

        var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await response.WriteAsync(jsonResponse);
    }
}
