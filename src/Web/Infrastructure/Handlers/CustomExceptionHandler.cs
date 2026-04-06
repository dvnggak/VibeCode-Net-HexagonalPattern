// -----------------------------------------------------------------------------------
// Filename: CustomExceptionHandler.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Modules.Base.Application.Common.Exceptions;
using NetCa.Web.Models;
using ValidationException = NetCa.Modules.Base.Application.Common.Exceptions.ValidationException;

namespace NetCa.Web.Infrastructure.Handlers;

internal sealed class CustomExceptionHandler(IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .SelectMany(kvp => kvp.Value.Select(msg => new JsonApiError("400", kvp.Key, msg)))
                .ToArray();

            var validationDocument = new JsonApiErrorsDocument(errors.Length == 0
                ? [new JsonApiError("400", validationException.Message)]
                : errors);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            httpContext.Response.ContentType = JsonApiMapper.ContentType;
            var meta = JsonApiMapper.CreateErrorMeta(httpContext, StatusCodes.Status400BadRequest);
            validationDocument = validationDocument with { Meta = meta };
            await httpContext.Response.WriteAsJsonAsync(validationDocument, cancellationToken).ConfigureAwait(false);
            return true;
        }

        var (statusCode, title) = MapException(exception);
        var detail = environment.IsDevelopment() ? exception.ToString() : null;

        var document = statusCode switch
        {
            StatusCodes.Status400BadRequest => JsonApiMapper.BadRequest(title, detail),
            StatusCodes.Status403Forbidden => JsonApiMapper.Forbidden(title, detail),
            StatusCodes.Status404NotFound => JsonApiMapper.NotFound(title, detail),
            StatusCodes.Status401Unauthorized => JsonApiMapper.Unauthorized(title, detail),
            _ => JsonApiMapper.InternalServerError(detail)
        };

        var errorMeta = JsonApiMapper.CreateErrorMeta(httpContext, statusCode);
        document = document with { Meta = errorMeta };

        var result = Results.Json(
            document,
            contentType: JsonApiMapper.ContentType,
            statusCode: statusCode);
        await result.ExecuteAsync(httpContext).ConfigureAwait(false);
        return true;
    }

    private static (int StatusCode, string Title) MapException(Exception exception)
    {
        return exception switch
        {
            NotFoundException anfe =>
                (StatusCodes.Status404NotFound, anfe.Message),

            UnauthorizedAccessException uae =>
                (StatusCodes.Status401Unauthorized, string.IsNullOrWhiteSpace(uae.Message) ? "Unauthorized" : uae.Message),

            ForbiddenAccessException fae =>
                (StatusCodes.Status403Forbidden, fae.Message),

            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}
