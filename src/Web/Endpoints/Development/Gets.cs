// -----------------------------------------------------------------------------------
// Filename: Gets.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using NetCa.Web.Infrastructure.Extensions;
using NetCa.Web.Models;

namespace NetCa.Web.Endpoints.Development;

/// <summary>
/// Endpoint to get the list of registered endpoints with their metadata.
/// </summary>
public sealed class Gets : EndpointWithoutRequest
{
    /// <summary>
    /// Configures the endpoint.
    /// </summary>
    public override void Configure()
    {
        Get("endpoint");
        Group<DevelopmentGroup>();
        Description(
            b => b
            .Produces<JsonApiDocument<List<EndpointListDto>>>(contentType: JsonApiMapper.ContentType),
            clearDefaults: true);
        Summary(s =>
        {
            s.Summary = "Get endpoint list";
            s.Description = "Returns a list of all registered endpoints with their group and role level metadata.";
        });
    }

    /// <summary>
    /// Executes the endpoint.
    /// </summary>
    /// <param name="ct"></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public override async Task HandleAsync(CancellationToken ct)
    {
        var dataSources = HttpContext.RequestServices
            .GetRequiredService<IEnumerable<EndpointDataSource>>();
        var endpointList = EndpointExtensions.GetEndpointList(dataSources);

        var document = new JsonApiDocument<List<EndpointListDto>>(endpointList)
        {
            Links = JsonApiMapper.CreateSelfLink(HttpContext.Request),
        };

        await Send.ResultAsync(JsonApiMapper.Ok(document)).ConfigureAwait(false);
    }
}
