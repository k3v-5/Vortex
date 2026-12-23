using System.Data;
using System.Data.Common;
using Vortex.Common.Results;
using Dapper;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    public async Task<Result<IReadOnlyList<T>>> QueryAsync<T>(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default)
    {
        var effectiveName = commandType == CommandType.StoredProcedure
            ? NormalizeProcedureName(procedureName)
            : procedureName;

        var validation = ValidateProcedureName(effectiveName, commandType);
        if (validation.IsFailure)
            return Result<IReadOnlyList<T>>.Failure(validation.Error, validation.ErrorCode);

        try
        {
            await using var connection = CreateConnection();

            if (IsPostgreSql && commandType == CommandType.StoredProcedure)
            {
                await EnsurePostgreSqlMetadataLoadedAsync(connection, cancellationToken);
                var bareProc = CanonicalScreenRegistry.ExtractBareProcedureName(procedureName);

                if (TryBindPostgreSqlRoutine(procedureName, bareProc, parameters, out var routineSql, out var routineParams))
                {
                    var routineItems = (await connection.QueryAsync<T>(
                        new CommandDefinition(routineSql, routineParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken))).ToList();
                    return Result<IReadOnlyList<T>>.Success(routineItems);
                }

                var resolvedTable = ResolvePostgreSqlTable(procedureName);
                if (resolvedTable.HasValue)
                {
                    var (querySql, queryParams) = BuildPostgreSqlTableQuery(resolvedTable.Value.Schema, resolvedTable.Value.Table, parameters);
                    var items = (await connection.QueryAsync<T>(
                        new CommandDefinition(querySql, queryParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken))).ToList();
                    return Result<IReadOnlyList<T>>.Success(items);
                }
            }

            var commandDef = new CommandDefinition(
                commandText: effectiveName,
                parameters: parameters,
                commandType: commandType,
                commandTimeout: _options.CommandTimeoutSeconds,
                cancellationToken: cancellationToken);

            var list = (await connection.QueryAsync<T>(commandDef)).ToList();
            return Result<IReadOnlyList<T>>.Success(list);
        }
        catch (DbException ex)
        {
            return Result<IReadOnlyList<T>>.Failure($"Error de base de datos ejecutando '{procedureName}': {ex.Message}", "DB_SQL_ERROR");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<T>>.Failure($"Error inesperado ejecutando '{procedureName}': {ex.Message}", "DB_UNEXPECTED_ERROR");
        }
    }

    public async Task<Result<T?>> QuerySingleOrDefaultAsync<T>(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default)
    {
        var effectiveName = commandType == CommandType.StoredProcedure
            ? NormalizeProcedureName(procedureName)
            : procedureName;

        var validation = ValidateProcedureName(effectiveName, commandType);
        if (validation.IsFailure)
            return Result<T?>.Failure(validation.Error, validation.ErrorCode);

        try
        {
            await using var connection = CreateConnection();

            if (IsPostgreSql && commandType == CommandType.StoredProcedure)
            {
                await EnsurePostgreSqlMetadataLoadedAsync(connection, cancellationToken);
                var bareProc = CanonicalScreenRegistry.ExtractBareProcedureName(procedureName);

                if (TryBindPostgreSqlRoutine(procedureName, bareProc, parameters, out var routineSql, out var routineParams))
                {
                    var routineItem = await connection.QuerySingleOrDefaultAsync<T>(
                        new CommandDefinition(routineSql, routineParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken));
                    return Result<T?>.Success(routineItem);
                }

                var resolvedTable = ResolvePostgreSqlTable(procedureName);
                if (resolvedTable.HasValue)
                {
                    var (querySql, queryParams) = BuildPostgreSqlTableQuery(resolvedTable.Value.Schema, resolvedTable.Value.Table, parameters);
                    var item = await connection.QuerySingleOrDefaultAsync<T>(
                        new CommandDefinition(querySql, queryParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken));
                    return Result<T?>.Success(item);
                }
            }

            var commandDef = new CommandDefinition(
                commandText: effectiveName,
                parameters: parameters,
                commandType: commandType,
                commandTimeout: _options.CommandTimeoutSeconds,
                cancellationToken: cancellationToken);

            var res = await connection.QuerySingleOrDefaultAsync<T>(commandDef);
            return Result<T?>.Success(res);
        }
        catch (DbException ex)
        {
            return Result<T?>.Failure($"Error de base de datos ejecutando '{procedureName}': {ex.Message}", "DB_SQL_ERROR");
        }
        catch (Exception ex)
        {
            return Result<T?>.Failure($"Error inesperado ejecutando '{procedureName}': {ex.Message}", "DB_UNEXPECTED_ERROR");
        }
    }

    public async Task<Result<T>> ExecuteScalarAsync<T>(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default)
    {
        var effectiveName = commandType == CommandType.StoredProcedure
            ? NormalizeProcedureName(procedureName)
            : procedureName;

        var validation = ValidateProcedureName(effectiveName, commandType);
        if (validation.IsFailure)
            return Result<T>.Failure(validation.Error, validation.ErrorCode);

        try
        {
            await using var connection = CreateConnection();

            if (IsPostgreSql && commandType == CommandType.StoredProcedure)
            {
                await EnsurePostgreSqlMetadataLoadedAsync(connection, cancellationToken);
                var bareProc = CanonicalScreenRegistry.ExtractBareProcedureName(procedureName);

                if (TryBindPostgreSqlRoutine(procedureName, bareProc, parameters, out var routineSql, out var routineParams))
                {
                    var routineScalar = await connection.ExecuteScalarAsync<T>(
                        new CommandDefinition(routineSql, routineParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken));
                    return Result<T>.Success(routineScalar!);
                }

                if (IsMutatingProcedureName(bareProc))
                {
                    return Result<T>.Failure($"La rutina mutante '{procedureName}' no existe en PostgreSQL; se bloqueó el fallback de conteo.", "DB_ROUTINE_MISSING");
                }

                var resolvedTable = ResolvePostgreSqlTable(procedureName);
                if (resolvedTable.HasValue)
                {
                    var (countSql, queryParams) = BuildPostgreSqlTableQuery(resolvedTable.Value.Schema, resolvedTable.Value.Table, parameters, isCountOnly: true);
                    var scalarResult = await connection.ExecuteScalarAsync<T>(
                        new CommandDefinition(countSql, queryParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken));
                    return Result<T>.Success(scalarResult!);
                }
            }

            var commandDef = new CommandDefinition(
                commandText: effectiveName,
                parameters: parameters,
                commandType: commandType,
                commandTimeout: _options.CommandTimeoutSeconds,
                cancellationToken: cancellationToken);

            var result = await connection.ExecuteScalarAsync<T>(commandDef);
            return Result<T>.Success(result!);
        }
        catch (DbException ex)
        {
            return Result<T>.Failure($"Error de base de datos ejecutando '{procedureName}': {ex.Message}", "DB_SQL_ERROR");
        }
        catch (Exception ex)
        {
            return Result<T>.Failure($"Error inesperado ejecutando '{procedureName}': {ex.Message}", "DB_UNEXPECTED_ERROR");
        }
    }

    public async Task<Result<IReadOnlyList<IDictionary<string, object?>>>> QueryDynamicListAsync(
        string procedureName,
        object? parameters = null,
        CommandType commandType = CommandType.StoredProcedure,
        CancellationToken cancellationToken = default)
    {
        var effectiveName = commandType == CommandType.StoredProcedure
            ? NormalizeProcedureName(procedureName)
            : procedureName;

        var validation = ValidateProcedureName(effectiveName, commandType);
        if (validation.IsFailure)
            return Result<IReadOnlyList<IDictionary<string, object?>>>.Failure(validation.Error, validation.ErrorCode);

        if (commandType == CommandType.StoredProcedure &&
            TryExecuteInMemoryDynamicList(procedureName, parameters, out var inMemoryResult))
        {
            return inMemoryResult;
        }

        try
        {
            await using var connection = CreateConnection();

            if (IsPostgreSql && commandType == CommandType.StoredProcedure)
            {
                await EnsurePostgreSqlMetadataLoadedAsync(connection, cancellationToken);
                var bareProc = CanonicalScreenRegistry.ExtractBareProcedureName(procedureName);

                if (TryBindPostgreSqlRoutine(procedureName, bareProc, parameters, out var routineSql, out var routineParams))
                {
                    var rRows = await connection.QueryAsync(
                        new CommandDefinition(routineSql, routineParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken));
                    var rList = new List<IDictionary<string, object?>>();
                    foreach (var row in rRows)
                    {
                        if (row is IDictionary<string, object> dict)
                        {
                            var copy = new Dictionary<string, object?>(dict!);
                            ProjectDynamicRowAliases(copy);
                            rList.Add(copy);
                        }
                    }
                    return Result<IReadOnlyList<IDictionary<string, object?>>>.Success(rList);
                }

                var resolvedTable = ResolvePostgreSqlTable(procedureName);
                if (resolvedTable.HasValue)
                {
                    var (querySql, queryParams) = BuildPostgreSqlTableQuery(resolvedTable.Value.Schema, resolvedTable.Value.Table, parameters);
                    var dbRows = await connection.QueryAsync(
                        new CommandDefinition(querySql, queryParams, commandType: CommandType.Text, commandTimeout: _options.CommandTimeoutSeconds, cancellationToken: cancellationToken));
                    var list = new List<IDictionary<string, object?>>();
                    foreach (var row in dbRows)
                    {
                        if (row is IDictionary<string, object> dict)
                        {
                            var copy = new Dictionary<string, object?>(dict!);
                            ProjectDynamicRowAliases(copy);
                            list.Add(copy);
                        }
                    }
                    return Result<IReadOnlyList<IDictionary<string, object?>>>.Success(list);
                }
            }

            var commandDef = new CommandDefinition(
                commandText: effectiveName,
                parameters: parameters,
                commandType: commandType,
                commandTimeout: _options.CommandTimeoutSeconds,
                cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync(commandDef);
            var resultList = new List<IDictionary<string, object?>>();

            foreach (var row in rows)
            {
                if (row is IDictionary<string, object> dict)
                {
                    resultList.Add(new Dictionary<string, object?>(dict!));
                }
            }

            return Result<IReadOnlyList<IDictionary<string, object?>>>.Success(resultList);
        }
        catch (DbException ex)
        {
            return Result<IReadOnlyList<IDictionary<string, object?>>>.Failure($"Error de base de datos ejecutando '{procedureName}': {ex.Message}", "DB_SQL_ERROR");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<IDictionary<string, object?>>>.Failure($"Error inesperado ejecutando '{procedureName}': {ex.Message}", "DB_UNEXPECTED_ERROR");
        }
    }
}
