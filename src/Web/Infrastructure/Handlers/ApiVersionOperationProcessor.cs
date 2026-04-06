// -----------------------------------------------------------------------------------
// Filename: ApiVersionOperationProcessor.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NJsonSchema;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace NetCa.Web.Infrastructure.Handlers;

/// <summary>
/// Globally adds the api-version query parameter to all Swagger endpoints.
/// </summary>
public sealed class ApiVersionOperationProcessor : IOperationProcessor
{
    private readonly string _defaultVersion;

    public ApiVersionOperationProcessor(string defaultVersion = "1.0")
    {
        _defaultVersion = defaultVersion;
    }

    /// <summary>
    /// Processes the operation to append api-version parameter.
    /// </summary>
    public bool Process(OperationProcessorContext context)
    {
        var hasApiVersion = context.OperationDescription.Operation.Parameters.Any(p => p.Name == "api-version");
        if (!hasApiVersion)
        {
            context.OperationDescription.Operation.Parameters.Add(new OpenApiParameter
            {
                Name = "api-version",
                Kind = OpenApiParameterKind.Query,
                Schema = new JsonSchema { Type = JsonObjectType.String, Default = _defaultVersion },
                IsRequired = false, // Must be false because query versions shouldn't strictly break Swagger calls if fallback works, or true depending on requirements.
                Description = "The API version (e.g., 1.0 or 2.0)"
            });
        }
        
        return true;
    }
}
