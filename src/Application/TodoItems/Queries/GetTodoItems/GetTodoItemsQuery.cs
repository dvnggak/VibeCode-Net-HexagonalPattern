// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;
using System.Dynamic;
using System.Threading;
using System.Threading.Tasks;
using NetCa.Application.Common.Extensions;
using NetCa.Application.Common.Interfaces;
using NetCa.Application.Common.Models;
using NetCa.Application.Common.Vms;
using NetCa.Domain.Constants;

namespace NetCa.Application.TodoItems.Queries.GetTodoItems;

/// <summary>
/// GetTodoItemsQuery
/// </summary>
public class GetTodoItemsQuery : QueryModel, IRequest<DocumentRootJson<List<TodoItemVm>>>
{
}

/// <summary>
/// GetTodoItemsQueryHandler
/// </summary>
public class GetTodoItemsQueryHandler : IRequestHandler<GetTodoItemsQuery, DocumentRootJson<List<TodoItemVm>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetTodoItemsQueryHandler"/> class.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    public GetTodoItemsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    /// <summary>
    /// Handle
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<DocumentRootJson<List<TodoItemVm>>> Handle(GetTodoItemsQuery request, CancellationToken cancellationToken)
    {
        request.Sorts ??= "-updatedate";

        dynamic meta = new ExpandoObject();

        var countTodoItems = await _context.TodoItems
            .ProjectTo<TodoItemVm>(_mapper.ConfigurationProvider)
            .QueryWithoutLimit(request)
            .CountAsync(cancellationToken)
            .ConfigureAwait(false);

        var todoItems = await _context.TodoItems
            .ProjectTo<TodoItemVm>(_mapper.ConfigurationProvider)
            .Query(request)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return JsonApiExtensions.ToJsonApiPaginated(
            todoItems,
            meta,
            countTodoItems,
            request.PageNumber ?? ConstantsPagination.DefaultPageNumber,
            request.PageSize ?? ConstantsPagination.DefaultPageSize);
    }
}
