using System.Collections.Concurrent;
using System.Data.Common;
using System.Text.RegularExpressions;
using Dapper;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    private static readonly ConcurrentDictionary<string, RoutineSignature> _existingRoutineSignatures =
        new(StringComparer.OrdinalIgnoreCase);

    [GeneratedRegex(@"(_Save|_Insert|_Update|_Delete|_Guardar|_Eliminar|_Upsert|_Remove|_SetStatus|_Cancel|_Cancelar)$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex MutatingProcedureRegex();

    private static bool IsMutatingProcedureName(string bareProc) =>
        !string.IsNullOrWhiteSpace(bareProc) && MutatingProcedureRegex().IsMatch(bareProc);

    private static async Task LoadRoutineSignaturesAsync(DbConnection connection, CancellationToken ct)
    {
        const string routineSql = """
            SELECT r.routine_schema AS Schema,
                   r.routine_name   AS Name,
                   r.routine_type   AS RoutineType
            FROM information_schema.routines r
            WHERE r.routine_schema NOT IN ('pg_catalog', 'information_schema')
              AND r.routine_name IS NOT NULL
            """;

        var routines = (await connection.QueryAsync<(string Schema, string Name, string RoutineType)>(
            new CommandDefinition(routineSql, cancellationToken: ct))).ToList();

        const string paramSql = """
            SELECT p.specific_schema AS Schema,
                   r.routine_name    AS Name,
                   p.parameter_name  AS ParamName,
                   p.data_type       AS DataType,
                   p.ordinal_position AS Ordinal
            FROM information_schema.parameters p
            JOIN information_schema.routines r
              ON r.specific_schema = p.specific_schema
             AND r.specific_name   = p.specific_name
            WHERE r.routine_schema NOT IN ('pg_catalog', 'information_schema')
              AND p.parameter_name IS NOT NULL
              AND p.parameter_mode IN ('IN', 'INOUT')
            ORDER BY r.routine_schema, r.routine_name, p.ordinal_position
            """;

        var paramRows = (await connection.QueryAsync<(string Schema, string Name, string ParamName, string DataType, int Ordinal)>(
            new CommandDefinition(paramSql, cancellationToken: ct))).ToList();

        var paramsByRoutine = paramRows
            .GroupBy(p => $"{p.Schema}.{p.Name}", StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => new RoutineParamInfo(x.ParamName, x.DataType)).ToList(),
                StringComparer.OrdinalIgnoreCase);

        foreach (var (schema, name, routineType) in routines)
        {
            if (string.IsNullOrWhiteSpace(name))
                continue;

            paramsByRoutine.TryGetValue($"{schema}.{name}", out var pList);
            var sig = new RoutineSignature(
                schema,
                name,
                routineType ?? "FUNCTION",
                pList ?? (IReadOnlyList<RoutineParamInfo>)Array.Empty<RoutineParamInfo>());

            _existingRoutines[name] = true;
            _existingRoutineSignatures[name] = sig;
            _existingRoutineSignatures[$"{schema}.{name}"] = sig;
        }
    }

    private static bool TryBindPostgreSqlRoutine(
        string procedureName,
        string bareProc,
        object? parameters,
        out string sql,
        out DynamicParameters boundParams)
    {
        sql = string.Empty;
        boundParams = new DynamicParameters();

        if (!_existingRoutineSignatures.TryGetValue(bareProc, out var sig) &&
            !_existingRoutineSignatures.TryGetValue(procedureName, out sig))
        {
            return false;
        }

        var supplied = ExtractParameterDictionary(parameters);
        var namedArgs = new List<string>();
        int idx = 0;

        foreach (var param in sig.Parameters)
        {
            if (!TryFindMatchingValue(supplied, param.Name, out var rawVal))
                continue;

            var placeholder = $"p_{idx++}";
            object? coerced = CoerceParameterValue(rawVal, param.DataType);
            boundParams.Add(placeholder, coerced);
            namedArgs.Add($"\"{param.Name}\" => @{placeholder}");
        }

        var argList = string.Join(", ", namedArgs);
        sql = string.Equals(sig.RoutineType, "PROCEDURE", StringComparison.OrdinalIgnoreCase)
            ? $"CALL \"{sig.Schema}\".\"{sig.Name}\"({argList})"
            : $"SELECT * FROM \"{sig.Schema}\".\"{sig.Name}\"({argList})";

        return true;
    }

    private static Dictionary<string, object?> ExtractParameterDictionary(object? parameters)
    {
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        if (parameters == null)
            return result;

        if (parameters is DynamicParameters dp)
        {
            foreach (var name in dp.ParameterNames)
            {
                result[name] = dp.Get<object?>(name);
            }
            return result;
        }

        if (parameters is IDictionary<string, object?> dict)
        {
            foreach (var (k, v) in dict)
            {
                result[k.TrimStart('@')] = v == DBNull.Value ? null : v;
            }
            return result;
        }

        foreach (var prop in parameters.GetType().GetProperties())
        {
            var val = prop.GetValue(parameters);
            result[prop.Name] = val == DBNull.Value ? null : val;
        }

        return result;
    }

    private static bool TryFindMatchingValue(Dictionary<string, object?> supplied, string declaredName, out object? value)
    {
        var stripped = declaredName.StartsWith("p_", StringComparison.OrdinalIgnoreCase)
            ? declaredName[2..]
            : declaredName;

        string[] candidates =
        [
            declaredName,
            stripped,
            $"@{declaredName}",
            $"@{stripped}"
        ];

        foreach (var candidate in candidates)
        {
            if (supplied.TryGetValue(candidate, out value))
                return true;
        }

        // Common bilingual parameter aliases
        string[][] aliasGroups =
        [
            ["p_company_id", "company_id", "CompanyId", "idEmpresa", "IdEmpresa"],
            ["p_filter", "filter", "filtro", "Filter", "search"],
            ["p_limit", "limit", "Limit", "pageSize", "PageSize"],
            ["p_id", "id", "ID", "Id"],
            ["p_user", "user", "User", "currentUser", "updatedBy"],
            ["p_status", "status", "estatus", "Status", "Estatus"],
            ["p_nombre", "nombre", "Nombre", "name", "Name"],
            ["p_descripcion", "descripcion", "Descripcion", "description", "Description"],
            ["p_orden", "orden", "Orden", "sortOrder"],
            ["p_es_para_ventas", "es_para_ventas", "EsParaVentas", "isForSales"],
            ["p_tipo_activo", "tipo_activo", "TipoActivo", "assetType"]
        ];

        foreach (var group in aliasGroups)
        {
            if (!group.Contains(declaredName, StringComparer.OrdinalIgnoreCase) &&
                !group.Contains(stripped, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (var alias in group)
            {
                if (supplied.TryGetValue(alias, out value))
                    return true;
            }
        }

        value = null;
        return false;
    }

    private static object? CoerceParameterValue(object? rawVal, string dataType)
    {
        if (rawVal == null || rawVal == DBNull.Value)
            return null;

        var dt = dataType.ToLowerInvariant();
        if (dt.Contains("int") && rawVal is not (int or long or short))
        {
            return int.TryParse(rawVal.ToString(), out var i) ? i : null;
        }
        if (dt.Contains("bool") && rawVal is not bool)
        {
            return bool.TryParse(rawVal.ToString(), out var b) ? b : null;
        }
        if ((dt.Contains("char") || dt == "text") && rawVal is not string)
        {
            return rawVal.ToString();
        }

        return rawVal;
    }

    public static void ResetPostgreSqlMetadataCache()
    {
        _existingRoutines.Clear();
        _existingRoutineSignatures.Clear();
        _metadataLoaded = false;
    }

    private sealed record RoutineParamInfo(string Name, string DataType);

    private sealed record RoutineSignature(
        string Schema,
        string Name,
        string RoutineType,
        IReadOnlyList<RoutineParamInfo> Parameters);
}
