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
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class ApiUserGroupCustomAttribute : Attribute  
{
    /// <summary>
    /// Gets or sets role
    /// </summary>
    public string[] Group { get; set; }
}