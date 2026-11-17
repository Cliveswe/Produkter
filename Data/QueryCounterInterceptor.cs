
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Produkter.Data;

/// <summary>
/// Counts database commands intercepted by Entity Framework Core.
/// Rather than counting console log lines, we'll use an EF Core command interceptor.
///This counts actual database commands, independently of how many times EF Core logs them.
/// </summary>
/// <remarks>Counts reader, non-query, and scalar commands when execution begins. The count can be
/// reset.</remarks>
public class QueryCounterInterceptor : DbCommandInterceptor
{
    public int CommandCount { get; private set; }

    public void Reset()
    {
        CommandCount = 0;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        CommandCount++;
        return base.ReaderExecutingAsync(
            command, eventData, result, cancellationToken);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        CommandCount++;
        return base.NonQueryExecutingAsync(
            command, eventData, result, cancellationToken);
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        CommandCount++;
        return base.ScalarExecutingAsync(
            command, eventData, result, cancellationToken);
    }
}
