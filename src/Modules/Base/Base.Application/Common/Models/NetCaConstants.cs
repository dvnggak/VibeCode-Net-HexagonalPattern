// -----------------------------------------------------------------------------------
// Filename: NetCaConstants.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Application.Common.Models;

/// <summary>
/// Application-wide constants for authorization roles and groups.
/// </summary>
public readonly record struct NetCaConstants
{
    /// <summary>
    ///     Group
    /// </summary>
    public readonly record struct Group
    {
        /// <summary>
        ///     ManageAdmin
        /// </summary>
        public const string ManageAdmin = "Manage Admin";

        /// <summary>
        ///     ManageCustomerAdmin
        /// </summary>
        public const string ManageCustomerAdmin = "Manage Customer Admin";

        /// <summary>
        ///     ManageApplicationAdmin
        /// </summary>
        public const string ManageApplicationAdmin = "Manage Application Admin";

        /// <summary>
        ///     ManageRoleLevel
        /// </summary>
        public const string ManageRoleLevel = "Manage Role Level";
    }

    /// <summary>
    /// Role level byte values matching the identity server role hierarchy.
    /// </summary>
    public readonly record struct RoleLevel
    {
        /// <summary>SuperAdmin</summary>
        public const byte SuperAdmin = 1;

        /// <summary>BasisAdmin</summary>
        public const byte BasisAdmin = 2;

        /// <summary>ItAdmin</summary>
        public const byte ItAdmin = 3;

        /// <summary>ApplicationAdmin</summary>
        public const byte ApplicationAdmin = 4;

        /// <summary>CustomerAdmin</summary>
        public const byte CustomerAdmin = 5;

        /// <summary>User</summary>
        public const byte User = 6;

        /// <summary>All</summary>
        public const byte All = 255;
    }
}
