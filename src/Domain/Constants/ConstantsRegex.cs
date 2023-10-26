// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace NetCa.Domain.Constants;
public abstract class ConstantsRegex
{
    /// <summary>
    /// RegexPattern
    /// </summary>
    public const string RegexPattern = @"^[{pattern}]+$";

    /// <summary>
    /// RegexChar
    /// </summary>
    public const string RegexChar = "a-zA-Z";

    /// <summary>
    /// RegexNumeric
    /// </summary>
    public const string RegexNumeric = "0-9";

    /// <summary>
    /// RegexSymbol
    /// </summary>
    public const string RegexSymbol = @"\&()@_:;/.-";

}
