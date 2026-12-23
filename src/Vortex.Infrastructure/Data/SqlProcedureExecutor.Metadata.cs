using System.Collections.Concurrent;
using System.Data.Common;
using System.Reflection;
using System.Text.RegularExpressions;
using Dapper;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    private static readonly ConcurrentDictionary<string, (string Schema, string Table)> _postgreSqlTableMap = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, HashSet<string>> _tableColumnsMap = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, bool> _existingRoutines = new(StringComparer.OrdinalIgnoreCase);
    private static bool _metadataLoaded = false;
    private static readonly SemaphoreSlim _metadataLock = new(1, 1);

    static SqlProcedureExecutor()
    {
        PreseedCanonicalMetadata();
        PreseedOperationalViewMetadata();
    }

    private static void RegisterTableInMap(string schema, string table)
    {
        if (string.IsNullOrWhiteSpace(schema) || string.IsNullOrWhiteSpace(table)) return;

        _postgreSqlTableMap[$"{schema}.{table}"] = (schema, table);
        _postgreSqlTableMap[table] = (schema, table);

        if (table.EndsWith("ies", StringComparison.OrdinalIgnoreCase))
        {
            var sing = table[..^3] + "y";
            _postgreSqlTableMap[$"{schema}.{sing}"] = (schema, table);
            _postgreSqlTableMap[sing] = (schema, table);
        }
        else if (table.EndsWith("es", StringComparison.OrdinalIgnoreCase))
        {
            var sing1 = table[..^1];
            _postgreSqlTableMap[$"{schema}.{sing1}"] = (schema, table);
            _postgreSqlTableMap[sing1] = (schema, table);

            if (!table.EndsWith("ses", StringComparison.OrdinalIgnoreCase))
            {
                var sing2 = table[..^2];
                _postgreSqlTableMap[$"{schema}.{sing2}"] = (schema, table);
                _postgreSqlTableMap[sing2] = (schema, table);
            }
        }
        else if (table.EndsWith("s", StringComparison.OrdinalIgnoreCase) && !table.EndsWith("ss", StringComparison.OrdinalIgnoreCase))
        {
            var sing = table[..^1];
            _postgreSqlTableMap[$"{schema}.{sing}"] = (schema, table);
            _postgreSqlTableMap[sing] = (schema, table);
        }
    }

    private static void PreseedCanonicalMetadata()
    {
        var domainTypes = typeof(OutboxMessage).Assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract)
            .GroupBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        foreach (var (entityName, schema, table) in _canonicalEntityTables
            .Concat(_legacyExtensionEntityTables)
            .Concat(_legacyExtensionPart2EntityTables)
            .Concat(_legacyExtensionPart3EntityTables)
            .Concat(_legacyExtensionPart4EntityTables))
        {
            RegisterTableInMap(schema, table);
            _postgreSqlTableMap[$"{schema}.{entityName}"] = (schema, table);
            _postgreSqlTableMap[entityName] = (schema, table);

            if (entityName.StartsWith("Canonical", StringComparison.OrdinalIgnoreCase) && entityName.Length > 9)
            {
                var stripped = entityName[9..];
                _postgreSqlTableMap[$"{schema}.{stripped}"] = (schema, table);
                _postgreSqlTableMap[stripped] = (schema, table);
            }

            if (domainTypes.TryGetValue(entityName, out var entityType))
            {
                var colSet = _tableColumnsMap.GetOrAdd(
                    $"{schema}.{table}",
                    _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase));

                foreach (var prop in entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    var pt = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    if (pt.IsPrimitive || pt.IsEnum || pt == typeof(string) || pt == typeof(decimal) ||
                        pt == typeof(DateTime) || pt == typeof(DateTimeOffset) || pt == typeof(DateOnly) ||
                        pt == typeof(TimeOnly) || pt == typeof(TimeSpan) || pt == typeof(Guid) || pt == typeof(byte[]))
                    {
                        colSet.Add(prop.Name);
                    }
                }
            }
        }
    }

    private static async Task EnsurePostgreSqlMetadataLoadedAsync(DbConnection connection, CancellationToken ct)
    {
        if (_metadataLoaded) return;

        await _metadataLock.WaitAsync(ct);
        try
        {
            if (_metadataLoaded) return;

            // 1. Existing routines and parameter signatures in PostgreSQL
            await LoadRoutineSignaturesAsync(connection, ct);

            // 2. Existing tables in PostgreSQL
            var tables = await connection.QueryAsync<(string Schema, string Table)>(
                new CommandDefinition(
                    "SELECT table_schema AS Schema, table_name AS Table FROM information_schema.tables WHERE table_schema NOT IN ('pg_catalog', 'information_schema')",
                    cancellationToken: ct));

            foreach (var (schema, table) in tables)
            {
                RegisterTableInMap(schema, table);
            }

            // 3. Table columns for smart query generation
            var columns = await connection.QueryAsync<(string Schema, string Table, string Column)>(
                new CommandDefinition(
                    "SELECT table_schema AS Schema, table_name AS Table, column_name AS Column FROM information_schema.columns WHERE table_schema NOT IN ('pg_catalog', 'information_schema')",
                    cancellationToken: ct));

            foreach (var (schema, table, column) in columns)
            {
                var key = $"{schema}.{table}";
                var colSet = _tableColumnsMap.GetOrAdd(key, _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                colSet.Add(column);
            }

            _metadataLoaded = true;
        }
        finally
        {
            _metadataLock.Release();
        }
    }

    private static readonly Dictionary<string, (string Schema, string Table)> _canonicalSynonyms = new(StringComparer.OrdinalIgnoreCase)
    {
        ["operator"] = ("Payroll", "Employees"),
        ["driver"] = ("Payroll", "Employees"),
        ["operador"] = ("Payroll", "Employees"),
        ["operadores"] = ("Payroll", "Employees"),
        ["trabajador"] = ("Payroll", "Employees"),
        ["trabajadores"] = ("Payroll", "Employees"),
        ["unit"] = ("Fleet", "Units"),
        ["unidades"] = ("Fleet", "Units"),
        ["unidad"] = ("Fleet", "Units"),
        ["vehiculo"] = ("Fleet", "Units"),
        ["vehiculos"] = ("Fleet", "Units"),
        ["vehicle"] = ("Fleet", "Units"),
        ["tracto"] = ("Fleet", "Units"),
        ["assignmentorder"] = ("Fleet", "AssignmentOrders"),
        ["ordenasignacion"] = ("Fleet", "AssignmentOrders"),
        ["route"] = ("Fleet", "MasterRoutes"),
        ["ruta"] = ("Fleet", "MasterRoutes"),
        ["rutas"] = ("Fleet", "MasterRoutes"),
        ["locality"] = ("Logistics", "GeographicLocalities"),
        ["localidad"] = ("Logistics", "GeographicLocalities"),
        ["localidades"] = ("Logistics", "GeographicLocalities"),
        ["trailer"] = ("Fleet", "Units"),
        ["remolque"] = ("Fleet", "Units"),
        ["remolques"] = ("Fleet", "Units"),
        ["customer"] = ("Commercial", "Customers"),
        ["cliente"] = ("Commercial", "Customers"),
        ["clientes"] = ("Commercial", "Customers"),
        ["beneficiary"] = ("Billing", "BeneficiaryMasters"),
        ["beneficiario"] = ("Billing", "BeneficiaryMasters"),
        ["vendor"] = ("Billing", "BeneficiaryMasters"),
        ["proveedor"] = ("Billing", "BeneficiaryMasters"),
        ["proveedores"] = ("Billing", "BeneficiaryMasters"),
        ["facturacion"] = ("Billing", "CustomerInvoices"),
        ["factura"] = ("Billing", "CustomerInvoices"),
        ["invoice"] = ("Billing", "CustomerInvoices"),
        ["invoices"] = ("Billing", "CustomerInvoices"),
        ["cartaporte"] = ("Billing", "CartaPorteComprobantes"),
        ["carta_porte"] = ("Billing", "CartaPorteComprobantes"),
        ["purchaseorder"] = ("Billing", "PurchaseOrders"),
        ["ordencompra"] = ("Billing", "PurchaseOrders"),
        ["ordenescompra"] = ("Billing", "PurchaseOrders"),
        ["partnersettlement"] = ("Billing", "PartnerSettlements"),
        ["liquidacionsocios"] = ("Billing", "PartnerSettlements"),
        ["workorder"] = ("Workshop", "WorkOrders"),
        ["ordentrabajo"] = ("Workshop", "WorkOrders"),
        ["ordenservicio"] = ("Workshop", "WorkOrders"),
        ["mantenimiento"] = ("Workshop", "WorkOrders"),
        ["warehouse"] = ("Workshop", "WarehouseMasters"),
        ["almacen"] = ("Workshop", "WarehouseMasters"),
        ["salidaalmacen"] = ("Workshop", "WarehouseDispatches"),
        ["tire"] = ("Workshop", "TireAssets"),
        ["llanta"] = ("Workshop", "TireAssets"),
        ["llantas"] = ("Workshop", "TireAssets"),
        ["refaccion"] = ("Workshop", "PartRequisitions"),
        ["account"] = ("Treasury", "AccountingAccounts"),
        ["cuentacontable"] = ("Treasury", "AccountingAccounts"),
        ["cuentascontables"] = ("Treasury", "AccountingAccounts"),
        ["cuenta"] = ("Treasury", "AccountingAccounts"),
        ["banco"] = ("Treasury", "BankAccounts"),
        ["bankaccount"] = ("Treasury", "BankAccounts"),
        ["tripsettlement"] = ("Billing", "TripSettlements"),
        ["liquidacion"] = ("Billing", "TripSettlements"),
        ["anticipo"] = ("Treasury", "TripCashAdvances"),
        ["gastosviaje"] = ("Treasury", "TravelExpenses"),
        ["distributor"] = ("Commercial", "Distributors"),
        ["distribuidores"] = ("Commercial", "Distributors"),
        ["distribuidor"] = ("Commercial", "Distributors"),
        ["company"] = ("Master", "Companies"),
        ["empresa"] = ("Master", "Companies"),
        ["areatrabajo"] = ("Master", "WorkAreas"),
        ["areasdetrabajo"] = ("Master", "WorkAreas"),
        ["sublinea"] = ("Master", "BusinessSubLines"),
        ["linea"] = ("Master", "BusinessLines"),
        ["fuelload"] = ("Fuel", "FuelLoads"),
        ["combustible"] = ("Fuel", "FuelLoads"),
        ["cargacombustible"] = ("Fuel", "FuelLoads")
    };

    public (string Schema, string Table)? ResolveTableMapping(string procedureName) =>
        ResolvePostgreSqlTable(procedureName);

    private (string Schema, string Table)? ResolvePostgreSqlTable(string procedureName)
    {
        if (string.IsNullOrWhiteSpace(procedureName))
            return null;

        var bare = CanonicalScreenRegistry.ExtractBareProcedureName(procedureName);
        var normalized = NormalizeProcedureName(procedureName);
        var bareNormalized = CanonicalScreenRegistry.ExtractBareProcedureName(normalized);

        // 1. Definition lookup in CanonicalScreenRegistry
        if (CanonicalScreenRegistry.Default.TryGetDefinition(bare, out var def) ||
            CanonicalScreenRegistry.Default.TryGetDefinition(bareNormalized, out def))
        {
            if (def != null)
            {
                if (!string.IsNullOrWhiteSpace(def.ModernEntity))
                {
                if (_postgreSqlTableMap.TryGetValue($"{def.Domain}.{def.ModernEntity}", out var tm1))
                    return ApplyTableOverride(tm1.Schema, tm1.Table);
                if (_postgreSqlTableMap.TryGetValue(def.ModernEntity, out tm1))
                    return ApplyTableOverride(tm1.Schema, tm1.Table);
                }

                var std = def.StandardName;
                if (!string.IsNullOrWhiteSpace(std))
                {
                    var parts = std.Split('.');
                    var ent = parts.Length > 1 ? parts[1] : parts[0];
                    ent = Regex.Replace(ent, @"(Browser|Lookup|Report|Form|Picker|Grid)$", "", RegexOptions.IgnoreCase);
                    if (_postgreSqlTableMap.TryGetValue($"{def.Domain}.{ent}", out var tm2))
                        return tm2;
                    if (_postgreSqlTableMap.TryGetValue(ent, out tm2))
                        return tm2;
                }
            }
        }

        // 2. Canonical pattern matching usp_{Schema}_{Entity}_{Action}
        foreach (var candidate in new[] { bareNormalized, bare })
        {
            var match = Regex.Match(candidate, @"^usp_([a-zA-Z0-9]+)_([a-zA-Z0-9]+)_(.+)$", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                var schema = match.Groups[1].Value;
                var entity = match.Groups[2].Value;

                if (_postgreSqlTableMap.TryGetValue($"{schema}.{entity}", out var tm3))
                    return ApplyTableOverride(tm3.Schema, tm3.Table);
                if (_postgreSqlTableMap.TryGetValue(entity, out tm3))
                    return ApplyTableOverride(tm3.Schema, tm3.Table);
            }
        }

        // 2.5 Explicit SP catalog mapping (sp_mappings.json)
        if (TryResolveFromSpCatalog(bare, bareNormalized, out var catalogMatch))
        {
            return catalogMatch;
        }

        // 3. Direct lookup in table map
        if (_postgreSqlTableMap.TryGetValue(bare, out var directMatch) ||
            _postgreSqlTableMap.TryGetValue(bareNormalized, out directMatch))
        {
            return ApplyTableOverride(directMatch.Schema, directMatch.Table);
        }

        // 4. Stored procedure stem extraction for legacy/custom SP names
        foreach (var candidate in new[] { bareNormalized, bare })
        {
            var stem = Regex.Replace(candidate, @"^(stp_|stpListado|stpConsulta|stp_sel_|stp_get_|sp_|usp_)", "", RegexOptions.IgnoreCase);
            stem = Regex.Replace(stem, @"(_v\d+|_List|_Pick|_Get|_Sel|_Browser|_Grid|_All)$", "", RegexOptions.IgnoreCase);
            stem = stem.Trim('_', ' ');

            if (string.IsNullOrWhiteSpace(stem)) continue;

            if (_canonicalSynonyms.TryGetValue(stem, out var syn))
                return syn;

            if (_postgreSqlTableMap.TryGetValue(stem, out var stemMatch))
                return stemMatch;

            var underscoreIdx = stem.IndexOf('_');
            if (underscoreIdx > 0 && underscoreIdx < stem.Length - 1)
            {
                var subStem = stem[(underscoreIdx + 1)..];
                if (_canonicalSynonyms.TryGetValue(subStem, out var subSyn))
                    return subSyn;
                if (_postgreSqlTableMap.TryGetValue(subStem, out var subMatch))
                    return subMatch;
            }
        }

        return null;
    }
}
