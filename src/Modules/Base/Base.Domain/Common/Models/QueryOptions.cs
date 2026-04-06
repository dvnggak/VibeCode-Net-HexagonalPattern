// -----------------------------------------------------------------------------------
// Filename: QueryOptions.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Modules.Base.Domain.Common.Models;

/// <summary>
/// Represents query options for paging, sorting, and searching.
/// </summary>
public sealed record QueryOptions
{
    /// <summary>
    /// Gets the global search keyword (optional).
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Gets the sorting expression, e.g., "name,-price" ('-' indicates descending).
    /// </summary>
    public string? Sorts { get; init; }

    /// <summary>
    /// Gets the page number. Default is 1.
    /// </summary>
    public int PageNumber { get; init; } = 1;

    /// <summary>
    /// Gets the page size. Default is 10.
    /// </summary>
    public int PageSize { get; init; } = 10;

    /// <summary>
    /// Gets a value indicating whether to include soft-deleted data. Default is false.
    /// </summary>
    public bool IncludeDeleted { get; init; }

    /// <summary>
    /// Gets a value indicating whether to filter by active status. Null means no filter.
    /// </summary>
    public bool? IsActive { get; init; }
}

/// <summary>
/// Extension methods to apply query options for paging, sorting, and searching.
/// </summary>
public static class QueryablePagingSortingExtensions
{
    /// <summary>
    /// Applies query options for paging, sorting, and searching to the query.
    /// </summary>
    /// <typeparam name="T">The type of the entities in the query.</typeparam>
    /// <param name="query">The query to apply options to.</param>
    /// <param name="options">The query options.</param>
    /// <returns>The query with applied options.</returns>
    public static IQueryable<T> ApplyQueryOptions<T>(this IQueryable<T> query, QueryOptions options)
    {
        var sorted = query.ApplySorting(options.Sorts);
        var paged = sorted.ApplyPaging(options.PageNumber, options.PageSize);
        return paged;
    }

    /// <summary>
    /// Applies paging to the query.
    /// </summary>
    /// <typeparam name="T">The type of the entities in the query.</typeparam>
    /// <param name="query">The query to apply paging to.</param>
    /// <param name="pageNumber">The page number.</param>
    /// <param name="pageSize">The page size.</param>
    /// <returns>The query with applied paging.</returns>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, int pageNumber, int pageSize)
    {
        var size = Math.Max(1, pageSize);
        var page = Math.Max(1, pageNumber);
        var skip = (page - 1) * size;
        return query.Skip(skip).Take(size);
    }

    /// <summary>
    /// Applies sorting to the query.
    /// </summary>
    /// <typeparam name="T">The type of the entities in the query.</typeparam>
    /// <param name="query">The query to apply sorting to.</param>
    /// <param name="sorts">The sorting expression, e.g., "name,-price" ('-' indicates descending).</param>
    /// <returns>The query with applied sorting.</returns>
    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string? sorts)
    {
        if (string.IsNullOrWhiteSpace(sorts))
        {
            return ApplyDefaultSorting(query);
        }

        IOrderedQueryable<T>? ordered = null;

        foreach (var raw in sorts.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var desc = raw.StartsWith("-", StringComparison.Ordinal);
            var key = desc ? raw[1..] : raw;

            ordered = OrderByProperty(ordered, query, key, desc);
        }

        if (ordered is not null && HasProperty<T>("Id"))
        {
            ordered = OrderByProperty(ordered, ordered, "Id", desc: false);
        }

        return ordered ?? ApplyDefaultSorting(query);
    }

    private static IOrderedQueryable<T> OrderByProperty<T>(
        IOrderedQueryable<T>? ordered,
        IQueryable<T> source,
        string propertyName,
        bool desc)
    {
        var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T), "x");
        var property = ResolvePropertyExpression(parameter, propertyName);
        if (property is null)
        {
            return ordered ?? source.OrderBy(_ => 0);
        }

        var propertyType = property.Type;
        var lambdaType = typeof(Func<,>).MakeGenericType(typeof(T), propertyType);
        var lambda = System.Linq.Expressions.Expression.Lambda(lambdaType, property, parameter);

        string methodName;

        if (ordered is null)
        {
            methodName = desc ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);
        }
        else
        {
            methodName = desc ? nameof(Queryable.ThenByDescending) : nameof(Queryable.ThenBy);
        }

        var method = typeof(Queryable)
            .GetMethods()
            .First(m => m.Name == methodName && m.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(T), propertyType);

        var result = (IOrderedQueryable<T>)method.Invoke(null, ordered is null ? [source, lambda] : [ordered, lambda])!;
        return result;
    }

    private static System.Linq.Expressions.Expression? ResolvePropertyExpression(
        System.Linq.Expressions.Expression parameter,
        string propertyPath)
    {
        var current = (System.Linq.Expressions.Expression?)parameter;
        foreach (var segment in propertyPath.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var prop = current!.Type
                .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
                .FirstOrDefault(p => string.Equals(p.Name, segment, StringComparison.OrdinalIgnoreCase));
            if (prop is null)
            {
                return null;
            }

            current = System.Linq.Expressions.Expression.Property(current, prop);
        }

        return current;
    }

    private static bool HasProperty<T>(string name)
    {
        return typeof(T)
            .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private static IQueryable<T> ApplyDefaultSorting<T>(IQueryable<T> source)
    {
        IOrderedQueryable<T>? ordered = null;

        if (HasProperty<T>("Name"))
        {
            ordered = OrderByProperty(ordered, source, "Name", desc: false);
        }

        if (HasProperty<T>("Id"))
        {
            ordered = OrderByProperty(ordered, ordered ?? source, "Id", desc: false);
        }

        return ordered ?? source;
    }
}
