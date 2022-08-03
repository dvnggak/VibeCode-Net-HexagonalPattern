using System;
using System.Collections.Generic;

namespace MsCbm.Application.Dtos;

#pragma warning disable
public record ResponsePermissionGroupDto
{
    public string request { get; set; }

    public string Status { get; set; }
}

public record ResponsePermissionGroupVM
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<ResponsePermissionGroup> ResponsePermissionGroups { get; set; }
}

public record ResponsePermissionGroup
{
    public ResponsePermissionGroupDto ResponsePermissionDtos { get; set; }
    public string GroupName { get; set; }
    public List<string> Controllerlist { get; set; }
}