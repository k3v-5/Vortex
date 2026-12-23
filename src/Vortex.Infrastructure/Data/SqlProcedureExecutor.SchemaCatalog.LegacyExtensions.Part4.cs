using System.Collections.Concurrent;
using System.Text.Json;

namespace Vortex.Infrastructure.Data;

public partial class SqlProcedureExecutor
{
    private static readonly (string EntityName, string Schema, string Table)[] _legacyExtensionPart4EntityTables =
    [
        ("CompanyTaxProfile", "public", "CompanyTaxProfiles"),
        ("CompanyDigitalCertificate", "public", "CompanyDigitalCertificates"),
        ("CompanyBillingConfig", "public", "CompanyBillingConfigs"),
        ("UnitSpecification", "public", "UnitSpecifications"),
        ("UnitInsurance", "public", "UnitInsurances"),
        ("UnitSctInspection", "public", "UnitSctInspections"),
        ("UnitTelemetry", "public", "UnitTelemetries"),
        ("EquipmentAssignmentConfiguration", "public", "EquipmentAssignmentConfigurations"),
        ("UnionDeathBenefitSupportRecord", "public", "UnionDeathBenefitSupportRecords"),
        ("WorkshopTechnicianHelperAssignment", "public", "WorkshopTechnicianHelperAssignments"),
        ("ServiceDeskTicket", "Master", "ServiceDeskTickets"),
        ("ServiceDeskTask", "Master", "ServiceDeskTasks"),
        ("ServiceDeskAttachment", "Master", "ServiceDeskAttachments"),
        ("ServiceDeskKnowledgeArticle", "Master", "ServiceDeskKnowledgeArticles"),
        ("ServiceDeskModuleClassification", "Master", "ServiceDeskModuleClassifications"),
        ("ServiceDeskPreventiveTask", "Master", "ServiceDeskPreventiveTasks"),
        ("KnowledgeChunk", "Control", "KnowledgeChunks"),
        ("McpToolInvocationAudit", "Control", "McpToolInvocationAudits"),
        ("ScreenActionSpec", "Control", "ScreenActionSpecs"),
        ("ScreenBusinessRuleBinding", "Control", "ScreenBusinessRuleBindings"),
        ("ScreenFieldSpec", "Control", "ScreenFieldSpecs"),
        ("ScreenManifest", "Control", "ScreenManifests"),
        ("ScreenVisualGuide", "Control", "ScreenVisualGuides"),
        ("ScreenVisualGuideStep", "Control", "ScreenVisualGuideSteps"),
        ("TenantCopilotQuota", "Control", "TenantCopilotQuotas"),
        ("TenantFeatureFlag", "Control", "TenantFeatureFlags"),
        ("AreaTrabajo", "Fleet", "WorkAreas"),
        ("WorkArea", "Fleet", "WorkAreas"),
        ("TowingEquipment", "Maintenance", "TowingEquipments"),
        ("DollyCouplingAssignment", "Maintenance", "DollyCouplingAssignments"),
        ("EquipmentInspectionRecord", "Maintenance", "EquipmentInspectionRecords"),
        ("BeneficiaryMaster", "AccountsPayable", "BeneficiaryMasters"),
        ("CartaPorteComprobante", "CartaPorte31", "CartaPorteComprobantes"),
        ("AccountingAccount", "Accounting", "AccountingAccounts"),
        ("WarehouseMaster", "WarehouseInventory", "WarehouseMasters"),
        ("PartnerSettlementMaster", "Settlements", "PartnerSettlementMasters"),
        ("TripCashAdvanceDisbursement", "TripAdvances", "TripCashAdvanceDisbursements"),
        ("TravelExpenseAdvance", "TravelExpense", "TravelExpenseAdvances"),
        ("BeneficiaryDistributorRelation", "AccountsPayable", "BeneficiaryDistributorRelations"),
        ("MaintenanceWorkshop", "PredictiveMaintenance", "MaintenanceWorkshops")
    ];

    private static readonly Lazy<SpMappingsCatalog> _spCatalog = new(LoadSpMappingsCatalog);

    private static SpMappingsCatalog LoadSpMappingsCatalog()
    {
        var path = ResolveSpMappingsPath();
        if (path == null || !File.Exists(path))
        {
            return SpMappingsCatalog.Empty;
        }

        try
        {
            using var stream = File.OpenRead(path);
            var doc = JsonSerializer.Deserialize<SpMappingsDocument>(
                stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (doc == null)
            {
                return SpMappingsCatalog.Empty;
            }

            return new SpMappingsCatalog(
                BuildMappingDict(doc.TableOverrides),
                BuildMappingDict(doc.Synonyms),
                BuildMappingDict(doc.SpToTable));
        }
        catch (JsonException)
        {
            return SpMappingsCatalog.Empty;
        }
    }

    private static ConcurrentDictionary<string, (string Schema, string Table)> BuildMappingDict(
        Dictionary<string, string>? source)
    {
        var dict = new ConcurrentDictionary<string, (string Schema, string Table)>(StringComparer.OrdinalIgnoreCase);
        if (source == null)
        {
            return dict;
        }

        foreach (var (key, value) in source)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            var dotIdx = value.IndexOf('.');
            if (dotIdx > 0 && dotIdx < value.Length - 1)
            {
                var schema = value[..dotIdx].Trim();
                var table = value[(dotIdx + 1)..].Trim();
                dict[key.Trim()] = (schema, table);
            }
        }

        return dict;
    }

    private static string? ResolveSpMappingsPath()
    {
        var directCandidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "SpCatalog", "sp_mappings.json"),
            Path.Combine(AppContext.BaseDirectory, "Data", "SpCatalog", "sp_mappings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "SpCatalog", "sp_mappings.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "Vortex.Infrastructure", "Data", "SpCatalog", "sp_mappings.json")
        };

        foreach (var candidate in directCandidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        var roots = new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
        foreach (var root in roots)
        {
            if (string.IsNullOrWhiteSpace(root)) continue;
            var dir = new DirectoryInfo(root);
            for (int depth = 0; depth < 8 && dir != null; depth++)
            {
                var probe = Path.Combine(dir.FullName, "src", "Vortex.Infrastructure", "Data", "SpCatalog", "sp_mappings.json");
                if (File.Exists(probe))
                {
                    return probe;
                }
                dir = dir.Parent;
            }
        }

        return null;
    }

    private static (string Schema, string Table) ApplyTableOverride(string schema, string table)
    {
        if (_spCatalog.Value.TableOverrides.TryGetValue($"{schema}.{table}", out var overridden))
        {
            return overridden;
        }

        return (schema, table);
    }

    private static bool TryResolveFromSpCatalog(string bareProc, string bareNormalized, out (string Schema, string Table) mapping)
    {
        var catalog = _spCatalog.Value;
        if (catalog.SpToTable.TryGetValue(bareProc, out mapping) ||
            catalog.SpToTable.TryGetValue(bareNormalized, out mapping))
        {
            mapping = ApplyTableOverride(mapping.Schema, mapping.Table);
            return true;
        }

        mapping = default;
        return false;
    }

    private sealed class SpMappingsDocument
    {
        public Dictionary<string, string>? TableOverrides { get; set; }
        public Dictionary<string, string>? Synonyms { get; set; }
        public Dictionary<string, string>? SpToTable { get; set; }
    }

    private sealed class SpMappingsCatalog
    {
        public static readonly SpMappingsCatalog Empty = new(
            new ConcurrentDictionary<string, (string Schema, string Table)>(StringComparer.OrdinalIgnoreCase),
            new ConcurrentDictionary<string, (string Schema, string Table)>(StringComparer.OrdinalIgnoreCase),
            new ConcurrentDictionary<string, (string Schema, string Table)>(StringComparer.OrdinalIgnoreCase));

        public ConcurrentDictionary<string, (string Schema, string Table)> TableOverrides { get; }
        public ConcurrentDictionary<string, (string Schema, string Table)> Synonyms { get; }
        public ConcurrentDictionary<string, (string Schema, string Table)> SpToTable { get; }

        public SpMappingsCatalog(
            ConcurrentDictionary<string, (string Schema, string Table)> tableOverrides,
            ConcurrentDictionary<string, (string Schema, string Table)> synonyms,
            ConcurrentDictionary<string, (string Schema, string Table)> spToTable)
        {
            TableOverrides = tableOverrides;
            Synonyms = synonyms;
            SpToTable = spToTable;
        }
    }
}
