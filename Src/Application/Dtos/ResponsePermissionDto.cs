using System;
using System.Collections.Generic;

namespace MsCbm.Application.Dtos;

#pragma warning disable
public record ResponsePermissionDto
{
    public string PermissionName { get; set; }
    public string Status { get; set; }
}

public record ResponsePermissionVm
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<ResponsePermissionDto> ResponsePermissionDtos { get; set; }
}