using System.Data;
using System.Data.Common;
using System.Text;
using System.Text.RegularExpressions;
using Vortex.Application.Contracts;
using Vortex.Common.Results;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor : ISqlProcedureExecutor
{
    private readonly DatabaseOptions _options;
    private readonly ISqlProcedureResolver? _procedureResolver;
    private readonly VortexDbContext? _dbContext;

    [GeneratedRegex(@"^(?:\[?[a-zA-Z0-9_]+\]?\.)?\[?[a-zA-Z0-9_]+\]?$", RegexOptions.Compiled)]
    private static partial Regex ValidProcedureNameRegex();

    public SqlProcedureExecutor(DatabaseOptions options)
        : this(options, CanonicalScreenRegistry.Default)
    {
    }

    public SqlProcedureExecutor(DatabaseOptions options, ISqlProcedureResolver? procedureResolver)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _procedureResolver = procedureResolver ?? CanonicalScreenRegistry.Default;
    }

    [ActivatorUtilitiesConstructor]
    public SqlProcedureExecutor(DatabaseOptions options, ISqlProcedureResolver? procedureResolver, VortexDbContext dbContext)
        : this(options, procedureResolver)
    {
        _dbContext = dbContext;
    }

    public string NormalizeProcedureName(string procedureName)
    {
        if (string.IsNullOrWhiteSpace(procedureName))
            return string.Empty;

        return _procedureResolver?.Normalize(procedureName) ?? CanonicalScreenRegistry.Default.Normalize(procedureName);
    }

    private bool IsPostgreSql =>
        !_options.UseInMemoryDatabase &&
        !string.Equals(_options.Provider, "InMemory", StringComparison.OrdinalIgnoreCase) &&
        (string.Equals(_options.Provider, "PostgreSQL", StringComparison.OrdinalIgnoreCase) ||
         _options.ConnectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
         _options.ConnectionString.Contains("Port=", StringComparison.OrdinalIgnoreCase));

    private DbConnection CreateConnection()
    {
        if (IsPostgreSql)
        {
            return new NpgsqlConnection(_options.ConnectionString);
        }

        return new SqlConnection(_options.ConnectionString);
    }

    private static int? ExtractCompanyId(object? parameters)
    {
        if (parameters == null) return null;

        if (parameters is IDictionary<string, object?> dict)
        {
            foreach (var key in new[] { "CompanyId", "idEmpresa", "companyId" })
            {
                if (dict.TryGetValue(key, out var val) && val != null && val != DBNull.Value)
                {
                    if (int.TryParse(val.ToString(), out var cid) && cid > 0)
                        return cid;
                }
            }
            return null;
        }

        var prop = parameters.GetType().GetProperty("CompanyId") ?? parameters.GetType().GetProperty("idEmpresa");
        if (prop != null)
        {
            var val = prop.GetValue(parameters);
            if (val != null && int.TryParse(val.ToString(), out var cid) && cid > 0)
                return cid;
        }

        return null;
    }

    private static int? ExtractLimit(object? parameters)
    {
        if (parameters == null) return null;

        if (parameters is IDictionary<string, object?> dict)
        {
            foreach (var key in new[] { "Limit", "limit", "pageSize", "PageSize" })
            {
                if (dict.TryGetValue(key, out var val) && val != null && val != DBNull.Value)
                {
                    if (int.TryParse(val.ToString(), out var lim) && lim > 0)
                        return lim;
                }
            }
            return null;
        }

        var prop = parameters.GetType().GetProperty("Limit") ?? parameters.GetType().GetProperty("PageSize");
        if (prop != null)
        {
            var val = prop.GetValue(parameters);
            if (val != null && int.TryParse(val.ToString(), out var lim) && lim > 0)
                return lim;
        }

        return null;
    }

    private static void ApplyParameterFilters(
        StringBuilder sql,
        DynamicParameters queryParams,
        object parameters,
        HashSet<string> columns)
    {
        var paramDict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        if (parameters is IDictionary<string, object?> dict)
        {
            foreach (var (k, v) in dict) paramDict[k] = v;
        }
        else
        {
            foreach (var prop in parameters.GetType().GetProperties())
            {
                paramDict[prop.Name] = prop.GetValue(parameters);
            }
        }

        int paramIndex = 0;
        foreach (var (k, v) in paramDict)
        {
            if (string.Equals(k, "CompanyId", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "idEmpresa", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "Limit", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "pageSize", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "pageIndex", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "browserKey", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "lookupKey", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "filtro", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(k, "Filter", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (v == null || v == DBNull.Value) continue;
            var strVal = v.ToString()?.Trim();
            if (string.IsNullOrEmpty(strVal) ||
                string.Equals(strVal, "TODOS", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(strVal, "TODAS", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var colMatch = ResolveFilterColumn(k, columns);
            if (colMatch != null)
            {
                var pName = $"p_filt_{paramIndex++}";
                if (v is int or long or decimal or short or bool)
                {
                    sql.Append($" AND \"{colMatch}\" = @{pName}");
                    queryParams.Add(pName, v);
                }
                else
                {
                    sql.Append($" AND \"{colMatch}\" ILIKE @{pName}");
                    queryParams.Add(pName, $"%{strVal}%");
                }
            }
        }

        string? textFilter = null;
        if (paramDict.TryGetValue("filtro", out var fVal) && fVal != null && fVal != DBNull.Value)
            textFilter = fVal.ToString()?.Trim();
        else if (paramDict.TryGetValue("Filter", out var fVal2) && fVal2 != null && fVal2 != DBNull.Value)
            textFilter = fVal2.ToString()?.Trim();

        if (!string.IsNullOrWhiteSpace(textFilter) &&
            !string.Equals(textFilter, "TODOS", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(textFilter, "TODAS", StringComparison.OrdinalIgnoreCase) &&
            columns.Count > 0)
        {
            var searchCandidates = columns
                .Where(c => !string.Equals(c, "CompanyId", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "idEmpresa", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "IsDeleted", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "CreatedAtUtc", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "UpdatedAtUtc", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "DeletedAtUtc", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "CreatedBy", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "UpdatedBy", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(c, "DeletedBy", StringComparison.OrdinalIgnoreCase) &&
                            (c.Contains("Name", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Desc", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Code", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Folio", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Rfc", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Number", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Alias", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Title", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Status", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Origin", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Dest", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Plate", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Brand", StringComparison.OrdinalIgnoreCase) ||
                             c.Contains("Model", StringComparison.OrdinalIgnoreCase)))
                .Take(6)
                .ToList();

            if (searchCandidates.Count == 0)
            {
                searchCandidates = columns
                    .Where(c => !c.EndsWith("Utc", StringComparison.OrdinalIgnoreCase) &&
                                !c.EndsWith("Id", StringComparison.OrdinalIgnoreCase) &&
                                !c.Equals("IsDeleted", StringComparison.OrdinalIgnoreCase))
                    .Take(4)
                    .ToList();
            }

            if (searchCandidates.Count > 0)
            {
                var orClauses = searchCandidates.Select(c => $"\"{c}\"::text ILIKE @p_text_search");
                sql.Append($" AND ({string.Join(" OR ", orClauses)})");
                queryParams.Add("p_text_search", $"%{textFilter}%");
            }
        }
    }

    public (string Sql, DynamicParameters QueryParams) BuildTableQuery(
        string schema,
        string table,
        object? parameters = null,
        bool isCountOnly = false) =>
        BuildPostgreSqlTableQuery(schema, table, parameters, isCountOnly);

    private (string Sql, DynamicParameters QueryParams) BuildPostgreSqlTableQuery(
        string schema,
        string table,
        object? parameters,
        bool isCountOnly = false)
    {
        string targetSchema = schema;
        string targetTable = table;
        if (!isCountOnly && TryResolveOperationalBrowserView(schema, table, out var viewSchema, out var viewTable))
        {
            targetSchema = viewSchema;
            targetTable = viewTable;
        }

        var tableKey = $"{targetSchema}.{targetTable}";
        var hasColumns = _tableColumnsMap.TryGetValue(tableKey, out var columns);

        var sql = new StringBuilder();
        var queryParams = new DynamicParameters();

        if (isCountOnly)
        {
            sql.Append($"SELECT COUNT(*) FROM \"{targetSchema}\".\"{targetTable}\" WHERE 1=1");
        }
        else
        {
            var projection = hasColumns && columns!.Count > 0
                ? string.Join(", ", columns.Select(c => $"\"{c}\""))
                : "\"Id\"";
            sql.Append($"SELECT {projection} FROM \"{targetSchema}\".\"{targetTable}\" WHERE 1=1");
        }

        if (hasColumns && columns!.Contains("IsDeleted", StringComparer.OrdinalIgnoreCase))
        {
            sql.Append(" AND (\"IsDeleted\" = false OR \"IsDeleted\" IS NULL)");
        }

        if (hasColumns && (columns!.Contains("CompanyId", StringComparer.OrdinalIgnoreCase) || columns!.Contains("idEmpresa", StringComparer.OrdinalIgnoreCase)))
        {
            var companyCol = columns!.Contains("CompanyId", StringComparer.OrdinalIgnoreCase) ? "\"CompanyId\"" : "\"idEmpresa\"";
            int? companyId = ExtractCompanyId(parameters);
            if (companyId.HasValue && companyId.Value > 0)
            {
                sql.Append($" AND {companyCol} = @ResolvedCompanyId");
                queryParams.Add("ResolvedCompanyId", companyId.Value);
            }
            else if (IsSharedGlobalCatalogTable(targetSchema, targetTable))
            {
                sql.Append($" AND {companyCol} = 0");
            }
            else
            {
                sql.Append(" AND 1 = 0");
            }
        }

        if (parameters != null && hasColumns)
        {
            ApplyParameterFilters(sql, queryParams, parameters, columns!);
        }

        if (!isCountOnly)
        {
            if (hasColumns && columns!.Contains("Id", StringComparer.OrdinalIgnoreCase))
            {
                sql.Append(" ORDER BY \"Id\" DESC");
            }
            else if (hasColumns && columns!.Contains("CreatedAtUtc", StringComparer.OrdinalIgnoreCase))
            {
                sql.Append(" ORDER BY \"CreatedAtUtc\" DESC");
            }

            int limit = ExtractLimit(parameters) ?? 500;
            sql.Append($" LIMIT {limit}");
        }

        return (sql.ToString(), queryParams);
    }

    private static bool IsSharedGlobalCatalogTable(string schema, string table) =>
        string.Equals(schema, "Master", StringComparison.OrdinalIgnoreCase) &&
        (string.Equals(table, "StatusCatalog", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(table, "TenantFeatureFlags", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(table, "ScreenBusinessRuleBindings", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(table, "ScreenVisualGuides", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(table, "KnowledgeChunks", StringComparison.OrdinalIgnoreCase));

    private static Result ValidateProcedureName(string procedureName, CommandType commandType)
    {
        if (string.IsNullOrWhiteSpace(procedureName))
            return Result.Failure("El nombre del Stored Procedure no puede estar vacío.", "DB_EMPTY_NAME");

        var cleanName = procedureName.Trim();

        if (commandType == CommandType.StoredProcedure)
        {
            if (!ValidProcedureNameRegex().IsMatch(cleanName))
                return Result.Failure($"Nombre de Stored Procedure inválido o potencialmente peligroso: '{procedureName}'.", "DB_INVALID_SP_NAME");
        }
        else
        {
            var upper = cleanName.ToUpperInvariant();
            if (upper.Contains("ALTER ") || upper.Contains("DROP ") || upper.Contains("TRUNCATE ") ||
                upper.Contains("DELETE ") || upper.Contains("UPDATE ") || upper.Contains("INSERT ") ||
                Regex.IsMatch(cleanName, @"\b(ALTER|DROP|TRUNCATE|DELETE|UPDATE|INSERT)\b", RegexOptions.IgnoreCase))
            {
                return Result.Failure("Violación de política GEMINI.md: Sentencias directas de modificación no están permitidas sin autorización explícita.", "DB_MODIFICATION_BLOCKED");
            }
        }

        return Result.Success();
    }
}
