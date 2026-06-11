using System.Net;
using System.Text.Json;
using CleanArchitecture.Application.Abstractions.Services;
using CleanArchitecture.Application.Common.Constants;
using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Results;

namespace CleanArchitecture.Api.Middlewares;

public sealed class CustomExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _environment;
    private readonly ILocalizationService _localizer;

    public CustomExceptionHandlerMiddleware(
        RequestDelegate next,
        IWebHostEnvironment environment,
        ILocalizationService localizer)
    {
        _next = next;
        _environment = environment;
        _localizer = localizer;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = exception switch
        {
            ValidationException validationException =>
                ErrorResponse.BadRequest(validationException.Failures),

            UnauthorizedAccessException =>
                ErrorResponse.Unauthorized(_localizer[ResponseMessages.General.Unauthorized]),

            _ => ErrorResponse.ServerError(GetServerErrorMessage(exception))
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var result = JsonSerializer.Serialize(response, jsonOptions);

        await context.Response.WriteAsync(result);
    }

    private string GetServerErrorMessage(Exception exception)
    {
        if (_environment.IsDevelopment())
            return exception.ToString();

        return _localizer[ResponseMessages.General.InternalServerError];
    }
}