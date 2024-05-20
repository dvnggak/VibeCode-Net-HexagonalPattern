// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;

namespace NetCa.Domain.Constants;

/// <summary>
/// RegexConstants
/// </summary>
public abstract partial class RegexConstants
{
    /// <summary>
    /// RegexPattern
    /// </summary>
    public const string Pattern = @"^[{pattern}]+$";

    /// <summary>
    /// RegexChar
    /// </summary>
    public const string Char = "A-Za-z";

    /// <summary>
    /// RegexNumeric
    /// </summary>
    public const string Numeric = "0-9";

    /// <summary>
    /// RegexSymbol
    /// </summary>
    public const string Symbol = @"\&()@_:;/.-";

    /// <summary>
    /// Match a character in the set [^0-9A-Za-z].
    /// </summary>
    [GeneratedRegex(@"[^0-9A-Za-z]")]
    public static partial Regex CharNumeric();

    /// <summary>
    /// Match a character in the set [^0-9a-z].
    /// </summary>
    [GeneratedRegex(@"[^0-9a-z]")]
    public static partial Regex LowerCharNumeric();

    /// <summary>
    /// Match a character in the set [^ -0-9A-Za-z].
    /// </summary>
    [GeneratedRegex(@"[^0-9A-Za-z -]")]
    public static partial Regex CharNumericHyphenSpace();
}
