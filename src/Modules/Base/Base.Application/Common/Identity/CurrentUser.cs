// -----------------------------------------------------------------------------------
// Filename: CurrentUser.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Identity;

/// <summary>
/// Default framework-agnostic current user implementation used when no adapter is registered.
/// Returns null/empty values and enables Application to run without a web framework.
/// </summary>
internal sealed class CurrentUser : ICurrentUser
{
    /// <summary>
    /// Gets userId
    /// </summary>
    public string? UserId => null;

    /// <summary>
    /// Gets userName
    /// </summary>
    public string? UserName => null;

    /// <summary>
    /// Gets email
    /// </summary>
    public string? Email => null;

    /// <summary>
    /// Gets roles
    /// </summary>
    public IReadOnlyCollection<string> Roles => Array.Empty<string>();

    /// <summary>
    /// Gets claims
    /// </summary>
    public IReadOnlyDictionary<string, string> Claims => new Dictionary<string, string>();

    /// <summary>
    ///  Gets HasClaim
    /// </summary>
    /// <param name="type"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool HasClaim(string type, string value) => false;
}
