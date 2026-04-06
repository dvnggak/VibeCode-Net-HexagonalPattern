// -----------------------------------------------------------------------------------
// Filename: EndpointListDto.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Infrastructure.Extensions;

/// <summary>
/// EndpointListDto
/// </summary>
#pragma warning disable
public record EndpointListDto
{
    public Guid? Id { get; set; }
    public string Controller { get; set; }
    public string Action { get; set; }
    public string Url { get; set; }
    public string Method { get; set; }
    public List<string> Groups { get; set; }
    public List<int> RoleLevel { get; set; }
}
