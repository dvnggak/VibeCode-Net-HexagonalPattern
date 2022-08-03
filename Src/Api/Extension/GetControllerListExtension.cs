// ------------------------------------------------------------------------------------
// AuthHandlerMiddleware.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using MsCbm.Api.Filters;
using MsCbm.Application.Dtos;
using NSwag.Annotations;

namespace MsCbm.Api.Extension;

/// <summary>
/// GetControllerListExtension
/// </summary>
public static class GetControllerListExtension
{
    /// <summary>
    /// GetControllerList
    /// </summary>
    /// <returns></returns>
    public static List<ControllerListDto> GetControllerList()
    {
        var controllerActionList = Assembly.GetAssembly(typeof(Startup)).GetTypes()
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type) &&
                type.GetCustomAttributes<ServiceFilterAttribute>().Any(x => x.ServiceType.Equals(typeof(ApiAuthorizeFilterAttribute))) &&
                !type.GetCustomAttributes<ServiceFilterAttribute>().Any(x => x.ServiceType.Equals(typeof(ApiDevelopmentFilterAttribute))))
            .SelectMany(type => type
                .GetMethods(BindingFlags.Instance | BindingFlags.DeclaredOnly | BindingFlags.Public)
                .Where(x => !x.GetCustomAttributes<CompilerGeneratedAttribute>().Any() &&
                    x.GetCustomAttributes<SwaggerResponseAttribute>().Any())
                .Select(x =>
                {
                    var apiVersion = type.GetCustomAttribute<ApiVersionAttribute>().Versions[0]
                        .ToString()
                        .Replace(".0", string.Empty);
                    var urlTemplate = type.GetCustomAttribute<RouteAttribute>().Template;

                    var method = string.Empty;
                    var urlExt = string.Empty;
                    List<string> group = new List<string>();
                    List<string> role = new List<string>();

                    if (x.GetCustomAttribute<HttpGetAttribute>() is var httpAttr && httpAttr != null)
                    {
                        method = "GET";
                        urlExt = httpAttr.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPostAttribute>() is var httpAttr1 && httpAttr1 != null)
                    {
                        method = "POST";
                        urlExt = httpAttr1.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPutAttribute>() is var httpAttr2 && httpAttr2 != null)
                    {
                        method = "PUT";
                        urlExt = httpAttr2.Template;
                    }
                    else if (x.GetCustomAttribute<HttpDeleteAttribute>() is var httpAttr3 && httpAttr3 != null)
                    {
                        method = "DELETE";
                        urlExt = httpAttr3.Template;
                    }
                    else if (x.GetCustomAttribute<HttpPatchAttribute>() is var httpAttr4 && httpAttr4 != null)
                    {
                        method = "PATCH";
                        urlExt = httpAttr4.Template;
                    }
                    
                    if (x.GetCustomAttribute<ApiUserGroupCustomAttribute>() is var groupAttr && groupAttr != null)
                    {
                        group = groupAttr.Group.ToList();
                    }
                    
                    if (x.GetCustomAttribute<ApiUserRoleCustomAttribute>() is var roleAttr && roleAttr != null)
                    {
                        role = roleAttr.Role.ToList();
                    }

                    urlExt = string.IsNullOrEmpty(urlExt) ? string.Empty : $"/{urlExt}";

                    return new ControllerListDto
                    {
                        Controller = type.Name.Replace("Controller", string.Empty).ToLower(),
                        Action = x.Name.ToLower(),
                        Url = $"/{urlTemplate.Replace("{version:apiVersion}", apiVersion)}{urlExt}",
                        Method = method,
                        Group = group,
                        Role = role
                    };
                }))
            .OrderBy(x => x.Controller)
            .ThenBy(x => x.Action)
            .ToList();
        
        return controllerActionList;
    }
}