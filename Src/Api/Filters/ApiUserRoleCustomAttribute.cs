// ------------------------------------------------------------------------------------
// ApiDevelopmentFilterAttribute.cs  2022
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------


using System;

namespace MsCbm.Api.Filters;

/// <summary>
/// ApiUserGroupCustomAttribute
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public abstract class ApiUserRoleCustomAttribute : Attribute  
{
    /// <summary>
    /// Gets or sets role
    /// </summary>
    public string[] Role { get; set; }
}