using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Contracts;

public interface ISqlProcedureExecutor
{
    Task<Result<IReadOnlyList<T>>> QueryAsync<T>(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default);

    Task<Result<T?>> QuerySingleOrDefaultAsync<T>(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default);

    Task<Result<T>> ExecuteScalarAsync<T>(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<IDictionary<string, object?>>>> QueryDynamicListAsync(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default);
}
