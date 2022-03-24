// ------------------------------------------------------------------------------------
// DataStatus.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

namespace MsCbm.Domain.Enums;

/// <summary>
/// DataStatus
/// </summary>
public enum DataStatus
{
    /// <summary>
    /// Blank
    /// </summary>
    Blank,

    /// <summary>
    /// Need_Approval
    /// </summary>
    Need_Approval,

    /// <summary>
    /// Approved
    /// </summary>
    Approved,

    /// <summary>
    /// Cancelled
    /// </summary>
    Cancelled,

    /// <summary>
    /// Rejected
    /// </summary>
    Rejected,

    /// <summary>
    /// Request_Edit
    /// </summary>
    Request_Edit
}