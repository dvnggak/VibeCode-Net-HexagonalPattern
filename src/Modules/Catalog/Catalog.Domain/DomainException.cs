// -----------------------------------------------------------------------------------
// Filename: DomainException.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Catalog.Domain;

/// <summary>
/// Exception type for Catalog domain errors.
/// Inherits from the base DomainException in Base.Domain.
/// </summary>
public class DomainException : Base.Domain.Common.DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    /// <param name="message">The business error message.</param>
    public DomainException(string message)
        : base(message)
    {
    }
}
