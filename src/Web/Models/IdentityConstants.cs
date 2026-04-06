// -----------------------------------------------------------------------------------
// Copyright DAD RnD 2024. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------
using OpenIddict.Abstractions;

namespace NetCa.Web.Models;

/// <summary>
/// IdentityConstants
/// </summary>
public readonly record struct IdentityConstants
{
    /// <summary>
    /// ApplicationTypes
    /// </summary>
    public readonly record struct ApplicationTypes
    {
        /// <summary>
        /// Native
        /// </summary>
        public const string Native = OpenIddictConstants.ApplicationTypes.Native;

        /// <summary>
        /// Web
        /// </summary>
        public const string Web = OpenIddictConstants.ApplicationTypes.Web;

        /// <summary>
        /// Service
        /// </summary>
        public const string Service = "service";

        /// <summary>
        /// Service
        /// </summary>
        public const string All = "all";
    }

    /// <summary>
    /// GrantTypes
    /// </summary>
    public readonly record struct GrantTypes
    {
        /// <summary>
        /// UserManagedAccess
        /// </summary>
        public const string AuthorizationCode = OpenIddictConstants.GrantTypes.AuthorizationCode;

        /// <summary>
        /// UserManagedAccess
        /// </summary>
        public const string ClientCredentials = OpenIddictConstants.GrantTypes.ClientCredentials;

        /// <summary>
        /// UserManagedAccess
        /// </summary>
        public const string Implicit = OpenIddictConstants.GrantTypes.Implicit;

        /// <summary>
        /// UserManagedAccess
        /// </summary>
        public const string Password = OpenIddictConstants.GrantTypes.Password;

        /// <summary>
        /// UserManagedAccess
        /// </summary>
        public const string RefreshToken = OpenIddictConstants.GrantTypes.RefreshToken;

        /// <summary>
        /// UserManagedAccess
        /// </summary>
        public const string UserManagedAccess = "urn:ietf:params:oauth:grant-type:uma-ticket";
    }

    /// <summary>
    /// Scopes
    /// </summary>
    public readonly record struct Scopes
    {
        /// <summary>
        /// OpenId
        /// </summary>
        public const string OpenId = "openid";

        /// <summary>
        /// OfflineAccess
        /// </summary>
        public const string OfflineAccess = "offline_access";
    }

    /// <summary>
    ///  Type
    /// </summary>
    public readonly record struct ApplicationPermissionDefaultType
    {
        /// <summary>
        /// Scope
        /// </summary>
        public const string Scope = "scope";

        /// <summary>
        /// Endpoint
        /// </summary>
        public const string Endpoint = "endpoint";

        /// <summary>
        /// grant_type
        /// </summary>
        public const string GrantType = "grant_type";

        /// <summary>
        /// response_type
        /// </summary>
        public const string ResponseType = "response_type";
    }

    /// <summary>
    /// Consent
    /// </summary>
    public readonly record struct Consent
    {
        /// <summary>
        /// ConsentNaming
        /// </summary>
        public const string ConsentNaming = "consent";

        /// <summary>
        /// GrantAccessValue
        /// </summary>
        public const string GrantAccessValue = "Grant";

        /// <summary>
        /// DenyAccessValue
        /// </summary>
        public const string DenyAccessValue = "Deny";
    }

    /// <summary>
    /// Defines constants for the well-known claim types that can be assigned to a subject.
    ///     This class cannot be inherited.
    /// </summary>
    public static class CustomClaims
    {
        /// <summary>
        /// Name
        /// </summary>
        public const string Name = "name";

        /// <summary>
        /// GivenName
        /// </summary>
        public const string GivenName = "given_name";

        /// <summary>
        /// FamilyName
        /// </summary>
        public const string FamilyName = "family_name";

        /// <summary>
        /// FirstName
        /// </summary>
        public const string FirstName = "first_name";

        /// <summary>
        /// LastName
        /// </summary>
        public const string LastName = "last_name";

        /// <summary>
        /// RoleLevel
        /// </summary>
        public const string RoleLevel = "role_level";

        /// <summary>
        /// Role
        /// </summary>
        public const string Role = "role";

        /// <summary>
        /// ClientId
        /// </summary>
        public const string ClientId = "client_id";

        /// <summary>
        /// ServiceAccount
        /// </summary>
        public const string ServiceAccount = "service_account";

        /// <summary>
        /// ServiceAccount
        /// </summary>
        public const string UserType = "user_type";
    }

    /// <summary>
    /// UserTokenProviders
    /// </summary>
    public static class UserTokenProviders
    {
        /// <summary>
        /// Email
        /// </summary>
        public const string Email = "EmailTokenProvider";
    }
}
