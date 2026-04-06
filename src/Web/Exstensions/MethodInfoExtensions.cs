// -----------------------------------------------------------------------------------
// Filename: MethodInfoExtensions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

using System.Reflection;

namespace NetCa.Web.Exstensions;

/// <summary>
/// Extension methods for <see cref="MethodInfo"/>.
/// </summary>
public static class MethodInfoExtensions
{
    /// <summary>
    /// Determines whether the method is anonymous.
    /// </summary>
    /// <param name="method"></param>
    /// <returns></returns>
    public static bool IsAnonymous(this MethodInfo method)
    {
        var invalidChars = new[] { '<', '>' };
        return method.Name.Any(invalidChars.Contains);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if the method is anonymous.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    public static void AnonymousMethod(this IGuardClause guardClause, Delegate input)
    {
        if (input.Method.IsAnonymous())
        {
            throw new ArgumentException("The endpoint name must be specified when using anonymous handlers.");
        }
    }
}
