// -----------------------------------------------------------------------------------
// Filename: EndpointExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using NetCa.Web.Models;

namespace NetCa.Web.Infrastructure.Extensions;

/// <summary>
/// EndpointExtensions
/// </summary>
public static class EndpointExtensions
{
    /// <summary>
    /// GetEndpointList
    /// </summary>
    /// <param name="dataSources">ASP.NET Core endpoint data sources.</param>
    /// <returns>List of endpoint metadata.</returns>
    public static List<EndpointListDto> GetEndpointList(IEnumerable<EndpointDataSource> dataSources)
    {
        var endpointList = dataSources
            .SelectMany(ds => ds.Endpoints)
            .Select(ep => ep.Metadata.GetMetadata<EndpointDefinition>())
            .Where(ep => ep is not null)
            .Where(ep =>
            {
                var namespaceName = ep!.EndpointType.Namespace ?? string.Empty;
                return !namespaceName.Contains("Development", StringComparison.OrdinalIgnoreCase);
            })
            .Select(ep =>
            {
                var type = ep!.EndpointType;
                var namespaceParts = type.Namespace?.Split('.');
                var controller = namespaceParts?.LastOrDefault() ?? "Unknown";
                var action = type.Name;
                if (action.EndsWith("Endpoint", StringComparison.OrdinalIgnoreCase))
                {
                    action = action[..^"Endpoint".Length];
                }

                var groups = new List<string>();
                var groupAttr = type.GetCustomAttribute<ApiAuthorizeGroupAttribute>();
                if (groupAttr?.Group != null)
                {
                    groups = [.. groupAttr.Group];
                }

                var roleLevel = type.GetCustomAttribute<ApiAuthorizeRoleLevelAttribute>()?.Level ?? [];

                var routes = ep.Routes;
                var url = routes.Length > 0 ? routes[0] : string.Empty;
                var method = ep.Verbs.Length > 0 ? ep.Verbs[0].ToUpperInvariant() : string.Empty;

                var data = new EndpointListDto
                {
                    Id = Guid.NewGuid(),
                    Controller = controller,
                    Action = action,
                    Url = url,
                    Method = method,
                    Groups = groups,
                    RoleLevel = [.. roleLevel],
                };

                var byt = Encoding.UTF8.GetBytes(
                    $"{data.Controller}_{data.Method}_{data.Action}"
                );
                var hash = MD5.HashData(byt);
                data.Id = new Guid(hash);

                return data;
            })
            .OrderBy(x => x.Controller)
            .ThenBy(x => x.Action)
            .ToList();

        return endpointList;
    }
}
