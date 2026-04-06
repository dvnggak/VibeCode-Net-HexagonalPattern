// -----------------------------------------------------------------------------------
// Filename: {filename}
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Domain.Constants;

/// <summary>
/// ConstantsValidation
/// </summary>
public abstract class ConstantsValidation
{
    /// <summary>
    /// Maximum Body Size in byte
    /// </summary>
    public const int MaximumBodySize = 10240 * 1024;

    /// <summary>
    /// Maximum Length Base64 in byte
    /// </summary>
    public const int MaximumLengthBase64 = 512 * 1024;

    /// <summary>
    /// Maximum File Size in byte
    /// </summary>
    public const int MaximumFileSize = 3072 * 1024;
}
