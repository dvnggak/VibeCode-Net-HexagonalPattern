// -----------------------------------------------------------------------------------
// Filename: IdempotencyOperationProcessor.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace NetCa.Web.Infrastructure.Handlers;

/// <summary>
/// NSwag operation processor that adds the 'Idempotency-Key' header parameter
/// to all state-altering HTTP operations (POST, PUT, PATCH, DELETE).
/// </summary>
public class IdempotencyOperationProcessor : IOperationProcessor
{
    /// <summary>
    /// Processes the operation to add the idempotency header if applicable.
    /// </summary>
    /// <param name="context">The operation processor context.</param>
    /// <returns>True if the operation should be included in the document.</returns>
    public bool Process(OperationProcessorContext context)
    {
        var method = context.OperationDescription.Method.ToUpperInvariant();

        if (method is "POST" or "PUT" or "PATCH" or "DELETE")
        {
            context.OperationDescription.Operation.Parameters.Add(new OpenApiParameter
            {
                Name = "Idempotency-Key",
                Kind = OpenApiParameterKind.Header,
                Type = NJsonSchema.JsonObjectType.String,
                IsRequired = false,
                Description = "A unique identifier for the request to ensure idempotency. If the same key is sent within 24 hours, the server returns the cached response.",
                Default = string.Empty
            });
        }

        return true;
    }
}
