// ------------------------------------------------------------------------------------
// ExcelExtensions.cs  2021
// Copyright Ahmad Ilman Fadilah. All rights reserved.
// ahmadilmanfadilah@gmail.com,ahmadilmanfadilah@outlook.com
// -----------------------------------------------------------------------------------

using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;

namespace MsCbm.Application.Common.Extensions;

/// <summary>
/// Excel Extension
/// </summary>
public static class ExcelExtensions
{
    /// <summary>
    /// Read Xlsx
    /// </summary>
    /// <param name="file"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static async Task<DataTable> FromXlsx(this IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = new MemoryStream();
        await file.CopyToAsync(stream, cancellationToken);

        using var wb = new XLWorkbook(stream);

        var dataTable = new DataTable();
        var firstRow = true;

        foreach (var row in wb.Worksheet(1).Rows())
        {
            if (row.IsEmpty())
                row.Cells().Clear();

            if (!row.Cells().Any())
                break;

            if (firstRow)
            {
                foreach (var cell in row.Cells())
                {
                    dataTable.Columns.Add(cell.Value.ToString());
                }

                firstRow = false;
            }
            else
            {
                dataTable.Rows.Add();
                var i = 0;

                foreach (var cell in row.Cells(
                             row.FirstCellUsed().Address.ColumnNumber,
                             row.LastCellUsed().Address.ColumnNumber))
                {
                    dataTable.Rows[^1][i] = cell.Value.ToString() ?? string.Empty;
                    i++;
                }
            }
        }

        stream.Close();

        return dataTable;
    }
}