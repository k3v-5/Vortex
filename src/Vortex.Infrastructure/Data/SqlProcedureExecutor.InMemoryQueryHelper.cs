using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    private static readonly MethodInfo _queryInMemoryGenericMethod =
        typeof(SqlProcedureExecutor).GetMethod(nameof(QueryInMemoryEntity), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private bool TryExecuteInMemoryDynamicList(
        string procedureName,
        object? parameters,
        out Result<IReadOnlyList<IDictionary<string, object?>>> result)
    {
        result = default!;
        if (_dbContext is null || _dbContext.Database.IsRelational())
            return false;

        var resolved = ResolvePostgreSqlTable(procedureName);
        if (!resolved.HasValue)
            return false;

        var (schema, table) = resolved.Value;
        IEntityType? entityType = _dbContext.Model.GetEntityTypes()
            .FirstOrDefault(e =>
                string.Equals(e.GetSchema(), schema, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.GetTableName(), table, StringComparison.OrdinalIgnoreCase));

        entityType ??= _dbContext.Model.GetEntityTypes()
            .FirstOrDefault(e => string.Equals(e.GetTableName(), table, StringComparison.OrdinalIgnoreCase));

        if (entityType is null)
            return false;

        var companyId = ExtractCompanyId(parameters);
        var limit = ExtractLimit(parameters) ?? 500;
        var textFilter = ExtractTextFilter(parameters);

        var method = _queryInMemoryGenericMethod.MakeGenericMethod(entityType.ClrType);
        var rows = (IReadOnlyList<IDictionary<string, object?>>)method.Invoke(this, [companyId, textFilter, limit])!;
        result = Result<IReadOnlyList<IDictionary<string, object?>>>.Success(rows);
        return true;
    }

    private IReadOnlyList<IDictionary<string, object?>> QueryInMemoryEntity<TEntity>(
        int? companyId,
        string? textFilter,
        int limit) where TEntity : class
    {
        var props = typeof(TEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && IsScalarType(p.PropertyType))
            .ToArray();

        var isDeletedProp = props.FirstOrDefault(p => string.Equals(p.Name, "IsDeleted", StringComparison.OrdinalIgnoreCase));
        var companyProp = props.FirstOrDefault(p =>
            string.Equals(p.Name, "CompanyId", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Name, "IdEmpresa", StringComparison.OrdinalIgnoreCase));
        var idProp = props.FirstOrDefault(p => string.Equals(p.Name, "Id", StringComparison.OrdinalIgnoreCase));
        var stringProps = props.Where(p => p.PropertyType == typeof(string)).ToArray();

        var entities = _dbContext!.Set<TEntity>().AsNoTracking().AsEnumerable();

        if (isDeletedProp is not null)
        {
            entities = entities.Where(e => isDeletedProp.GetValue(e) is not true);
        }

        if (companyProp is not null && companyId.HasValue && companyId.Value > 0)
        {
            entities = entities.Where(e =>
            {
                var raw = companyProp.GetValue(e);
                return raw is not null && long.TryParse(raw.ToString(), out var val) && val == companyId.Value;
            });
        }

        if (!string.IsNullOrWhiteSpace(textFilter) &&
            !string.Equals(textFilter, "TODOS", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(textFilter, "TODAS", StringComparison.OrdinalIgnoreCase))
        {
            entities = entities.Where(e => stringProps.Any(sp =>
            {
                var s = sp.GetValue(e) as string;
                return !string.IsNullOrEmpty(s) && s.Contains(textFilter, StringComparison.OrdinalIgnoreCase);
            }));
        }

        if (idProp is not null)
        {
            entities = entities.OrderByDescending(e => idProp.GetValue(e));
        }

        var maxRows = Math.Clamp(limit, 1, 500);
        var list = new List<IDictionary<string, object?>>();
        foreach (var entity in entities.Take(maxRows))
        {
            var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in props)
                dict[p.Name] = p.GetValue(entity);
            list.Add(dict);
        }

        return list;
    }

    private static string? ExtractTextFilter(object? parameters)
    {
        if (parameters is IDictionary<string, object?> dict)
        {
            if (dict.TryGetValue("filtro", out var f1) && f1 is not null && f1 != DBNull.Value)
                return f1.ToString()?.Trim();
            if (dict.TryGetValue("Filter", out var f2) && f2 is not null && f2 != DBNull.Value)
                return f2.ToString()?.Trim();
        }
        return null;
    }

    private static bool IsScalarType(Type type)
    {
        var t = Nullable.GetUnderlyingType(type) ?? type;
        return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) ||
               t == typeof(DateTime) || t == typeof(DateTimeOffset) || t == typeof(DateOnly) ||
               t == typeof(TimeOnly) || t == typeof(TimeSpan) || t == typeof(Guid);
    }
}
