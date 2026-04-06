// -----------------------------------------------------------------------------------
// Filename: ICurrentUser.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Identity;

/// <summary>
/// Abstraction of current request user context (framework-agnostic).
/// </summary>
public interface ICurrentUser
{
    /// <summary>
    /// Gets current user id (null when unauthenticated).
    /// </summary>
    string? UserId { get; }

    /// <summary>
    /// Gets current user name.
    /// </summary>
    string? UserName { get; }

    /// <summary>
    /// Gets current user email.
    /// </summary>
    string? Email { get; }

    /// <summary>
    /// Gets current user roles.
    /// </summary>
    IReadOnlyCollection<string> Roles { get; }

    /// <summary>
    /// Gets claims as key-value pairs (type → value).
    /// </summary>
    IReadOnlyDictionary<string, string> Claims { get; }

    /// <summary>
    /// Checks whether the current user has specific claim.
    /// </summary>
    /// <param name="type"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    bool HasClaim(string type, string value);
}
