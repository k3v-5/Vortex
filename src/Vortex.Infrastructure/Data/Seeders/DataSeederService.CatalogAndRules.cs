using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    public async Task SeedStatusCatalogAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.StatusCatalog.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var entries = new List<StatusCatalogEntry>
        {
            new StatusCatalogEntry((int)CanonicalStatus.Active, "ACTIVE", "Global", "Activo", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Deleted, "DELETED", "Global", "Eliminado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Cancelled, "CANCELLED", "Global", "Cancelado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Completed, "COMPLETED", "Global", "Completado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Pending, "PENDING", "Global", "Pendiente", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.InProcess, "IN_PROCESS", "Global", "En Proceso", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Closed, "CLOSED", "Global", "Cerrado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Open, "OPEN", "Global", "Abierto", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Authorized, "AUTHORIZED", "Global", "Autorizado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Rejected, "REJECTED", "Global", "Rechazado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Inactive, "INACTIVE", "Global", "Inactivo", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Applied, "APPLIED", "Accounting", "Aplicada", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Generated, "GENERATED", "Billing", "Generada", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Assigned, "ASSIGNED", "Fleet", "Asignada", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Invoiced, "INVOICED", "Billing", "Facturado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Paid, "PAID", "Treasury", "Pagado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Valid, "VALID", "Billing", "Válido", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Blocked, "BLOCKED", "Commercial", "Bloqueado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Error, "ERROR", "Master", "Error", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Available, "AVAILABLE", "Fleet", "Disponible", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Recovered, "RECOVERED", "Billing", "Recuperada", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Reforwarded, "REFORWARDED", "Master", "Reenviado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Resolved, "RESOLVED", "Commercial", "Resuelto", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Downloading, "DOWNLOADING", "Master", "Descargando", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Duplicate, "DUPLICATE", "Billing", "Duplicado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Modified, "MODIFIED", "Master", "Modificado", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.PendingDelete, "PENDING_DELETE", "Master", "Pendiente de Eliminar", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Cancelling, "CANCELLING", "Accounting", "En Cancelación", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.ZeroBalance, "ZERO_BALANCE", "Accounting", "Póliza Cero", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Production, "PRODUCTION", "Master", "Producción", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.Test, "TEST", "Master", "Pruebas", "DATA_SEEDER"),
            new StatusCatalogEntry((int)CanonicalStatus.All, "ALL", "FilterSentinel", "Todas", "DATA_SEEDER")
        };

        _context.StatusCatalog.AddRange(entries);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Catálogo canónico de estados sembrado con éxito (31 estados + 1 centinela).");
    }

    public async Task SeedTenantBusinessRulesAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.TenantBusinessRules.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var rules = new List<TenantBusinessRule>
        {
            // Tenant Operational Profiles
            new TenantBusinessRule(1, "Tenant.OperationalProfile", "STANDARD", true, "DATA_SEEDER"),
            new TenantBusinessRule(2, "Tenant.OperationalProfile", "SPECIALIZED", true, "DATA_SEEDER"),
            new TenantBusinessRule(3, "Tenant.OperationalProfile", "STANDARD", true, "DATA_SEEDER"),

            // Company 2: Specialized Accounting Voucher Difference Adjustment
            new TenantBusinessRule(2, "Accounting.InvoiceVoucher.AllowCentDifferenceAdjustment", "true", true, "DATA_SEEDER"),
            new TenantBusinessRule(2, "Accounting.InvoiceVoucher.MaxDifferenceTolerance", "1.00", true, "DATA_SEEDER"),
            new TenantBusinessRule(2, "Accounting.InvoiceVoucher.DifferencePositiveAccountId", "661", true, "DATA_SEEDER"),
            new TenantBusinessRule(2, "Accounting.InvoiceVoucher.DifferenceNegativeAccountId", "662", true, "DATA_SEEDER"),
            new TenantBusinessRule(2, "Policy.Specialized.ITripValidationPolicy", "true", true, "DATA_SEEDER"),

            // Global / Missing company validation
            new TenantBusinessRule(0, "Treasury.GpsApp.RequireRegisteredCompany", "true", true, "DATA_SEEDER")
        };

        bool isDemoSeedingEnabled =
            _configuration.GetValue<bool?>("Database:SeedDemoData") == true
            || _configuration.GetValue<bool?>("SeedDemoData") == true;

        if (isDemoSeedingEnabled)
        {
            var demoRules = LoadDemoTenantRulesFromJson();
            var existingKeys = rules
                .Select(r => (r.CompanyId, r.RuleKey.ToUpperInvariant()))
                .ToHashSet();

            foreach (var demoRule in demoRules)
            {
                if (existingKeys.Add((demoRule.CompanyId, demoRule.RuleKey.ToUpperInvariant())))
                {
                    rules.Add(demoRule);
                }
            }
        }

        _context.TenantBusinessRules.AddRange(rules);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Reglas de negocio tenant base sembradas con éxito (Total={Count}, DemoEnabled={Demo}).", rules.Count, isDemoSeedingEnabled);
    }

    private List<TenantBusinessRule> LoadDemoTenantRulesFromJson()
    {
        var path = ResolveDemoTenantRulesPath();
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            _logger.LogWarning("SeedDemoData habilitado pero no se encontró demo_tenant_rules.json.");
            return new List<TenantBusinessRule>();
        }

        try
        {
            var json = File.ReadAllText(path);
            var entries = JsonSerializer.Deserialize<List<DemoTenantRuleSeedEntry>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (entries == null || entries.Count == 0)
            {
                return new List<TenantBusinessRule>();
            }

            return entries
                .Where(e => !string.IsNullOrWhiteSpace(e.RuleKey))
                .Select(e => new TenantBusinessRule(e.CompanyId, e.RuleKey.Trim(), e.RuleValue, e.IsActive, "DATA_SEEDER_DEMO"))
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            _logger.LogWarning(ex, "No se pudo leer demo_tenant_rules.json en {Path}.", path);
            return new List<TenantBusinessRule>();
        }
    }

    private string? ResolveDemoTenantRulesPath()
    {
        var configuredPath = _configuration["Database:DemoTenantRulesPath"];
        if (!string.IsNullOrWhiteSpace(configuredPath) && File.Exists(configuredPath))
        {
            return configuredPath;
        }

        string[] directProbes =
        {
            Path.Combine(AppContext.BaseDirectory, "Data", "Seeders", "demo_tenant_rules.json"),
            Path.Combine(AppContext.BaseDirectory, "Seeders", "demo_tenant_rules.json"),
            Path.Combine(AppContext.BaseDirectory, "demo_tenant_rules.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "Vortex.Infrastructure", "Data", "Seeders", "demo_tenant_rules.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "Data", "Seeders", "demo_tenant_rules.json")
        };

        foreach (var probe in directProbes)
        {
            if (File.Exists(probe))
            {
                return probe;
            }
        }

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int depth = 0; depth < 8 && dir != null; depth++, dir = dir.Parent)
        {
            var probe = Path.Combine(dir.FullName, "src", "Vortex.Infrastructure", "Data", "Seeders", "demo_tenant_rules.json");
            if (File.Exists(probe))
            {
                return probe;
            }
        }

        return null;
    }

    private sealed record DemoTenantRuleSeedEntry(int CompanyId, string RuleKey, string? RuleValue, bool IsActive = true);

    public async Task SeedSupportCopilotSettingsAsync(CancellationToken cancellationToken = default)
    {
        const string defaultEndpointUrl = "http://127.0.0.1:11434/v1/chat/completions";
        const string defaultPromptTemplate =
            "You are the Vortex ERP Context-Aware Operational Copilot. Guide the user accurately in their working language.";

        var activeCompanyIds = await _context.Companies
            .IgnoreQueryFilters()
            .Where(c => !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Id)
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);

        var existingSettings = await _context.TenantCopilotSettings
            .IgnoreQueryFilters()
            .Where(s => !s.IsDeleted)
            .ToListAsync(cancellationToken);

        bool settingsChanged = false;
        foreach (var existing in existingSettings)
        {
            if (string.Equals(existing.ActiveProvider, "LOCAL_RULE_ENGINE", StringComparison.OrdinalIgnoreCase)
                && string.Equals(existing.ModelName, "vortex-rule-copilot-v1", StringComparison.OrdinalIgnoreCase))
            {
                existing.ActiveProvider = "OPENAI_COMPATIBLE";
                existing.ModelName = "qwen2.5:3b";
                if (string.IsNullOrWhiteSpace(existing.EndpointUrl))
                {
                    existing.EndpointUrl = defaultEndpointUrl;
                }
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = "DATA_SEEDER";
                settingsChanged = true;
            }
        }

        var existingCompanySet = existingSettings.Select(s => s.CompanyId).ToHashSet();
        var targetCompanyIds = activeCompanyIds.Count > 0
            ? activeCompanyIds
            : (existingSettings.Count == 0 ? new List<int> { 0 } : new List<int>());

        var newSettings = targetCompanyIds
            .Where(companyId => !existingCompanySet.Contains(companyId))
            .Select(companyId => new TenantCopilotSettings
            {
                CompanyId = companyId,
                ActiveProvider = "OPENAI_COMPATIBLE",
                ModelName = "qwen2.5:3b",
                EndpointUrl = defaultEndpointUrl,
                ConfidenceThreshold = 0.70m,
                MaxAiTurnsBeforeEscalation = 4,
                AutoEscalateOnNegativeFeedback = true,
                AutoEscalateOnProviderOffline = true,
                SystemPromptTemplate = defaultPromptTemplate,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            })
            .ToList();

        if (newSettings.Count > 0)
        {
            await _context.TenantCopilotSettings.AddRangeAsync(newSettings, cancellationToken);
            settingsChanged = true;
        }

        if (settingsChanged)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        await SeedBilingualScreenKnowledgeEntriesAsync(cancellationToken);
    }

    private async Task SeedBilingualScreenKnowledgeEntriesAsync(CancellationToken cancellationToken)
    {
        var desiredEntries = BuildDefaultScreenKnowledgeEntries();
        var desiredTopics = desiredEntries.Select(e => e.TopicCode).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existingEntries = await _context.ScreenKnowledgeEntries
            .IgnoreQueryFilters()
            .Where(k => k.CompanyId == 0 && !k.IsDeleted && desiredTopics.Contains(k.TopicCode))
            .ToListAsync(cancellationToken);

        var existingByTopic = existingEntries.ToDictionary(k => k.TopicCode, StringComparer.OrdinalIgnoreCase);
        bool changed = false;

        foreach (var target in desiredEntries)
        {
            if (existingByTopic.TryGetValue(target.TopicCode, out var existing))
            {
                bool isLegacySeederRow = string.Equals(existing.CreatedBy, "DATA_SEEDER", StringComparison.OrdinalIgnoreCase)
                    && (string.IsNullOrWhiteSpace(existing.OfficialGuidanceEs)
                        || string.Equals(existing.OfficialGuidanceEn, target.OfficialGuidanceEs, StringComparison.Ordinal));
                if (isLegacySeederRow)
                {
                    existing.OfficialGuidanceEs = target.OfficialGuidanceEs;
                    existing.OfficialGuidanceEn = target.OfficialGuidanceEn;
                    existing.UpdatedAtUtc = DateTime.UtcNow;
                    existing.UpdatedBy = "DATA_SEEDER";
                    changed = true;
                }
            }
            else
            {
                await _context.ScreenKnowledgeEntries.AddAsync(target, cancellationToken);
                changed = true;
            }
        }

        if (changed)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private static List<ScreenKnowledgeEntry> BuildDefaultScreenKnowledgeEntries() =>
    [
        new ScreenKnowledgeEntry
        {
            CompanyId = 0,
            ScreenKey = "Fleet.UnitsManagement",
            Domain = "Fleet",
            TopicCode = "FLEET_UNIT_REGISTRATION",
            QuestionPattern = "Como registro una unidad tractocamion o remolque y que campos son obligatorios",
            OfficialGuidanceEs = "Para dar de alta una unidad captura Número Económico único, Placas, Serie/VIN (17 caracteres alfanuméricos sin I, O, Q), Tipo de Unidad (TRACTO o REMOLQUE), Año Modelo y verifica vigencia de inspección SCT y póliza de seguro antes de despacharla.",
            OfficialGuidanceEn = "To register a fleet unit, enter a unique Unit Number, License Plates, 17-character alphanumeric VIN (excluding I, O, and Q), Unit Type (TRACTOR or TRAILER), and Model Year, and verify active SCT inspection and insurance policy validity before dispatch.",
            RequiredFieldsChecklistJson = "[\"unitNumber\", \"plates\", \"vin\", \"unitType\", \"modelYear\"]",
            CommonValidationFixesJson = "[\"El VIN debe tener exactamente 17 caracteres alfanuméricos sin I, O ni Q\", \"El número económico debe ser único dentro de la empresa\"]",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DATA_SEEDER"
        },
        new ScreenKnowledgeEntry
        {
            CompanyId = 0,
            ScreenKey = "Workshop.WorkOrdersManagement",
            Domain = "Workshop",
            TopicCode = "WORK_ORDER_CREATION",
            QuestionPattern = "Que se necesita para abrir y autorizar una orden de trabajo de mantenimiento",
            OfficialGuidanceEs = "Para abrir una Orden de Trabajo se requiere unidad activa válida, kilometraje u odómetro actual, taller/mecánico asignado y al menos una tarea o servicio de mantenimiento.",
            OfficialGuidanceEn = "Opening a Work Order requires a valid active unit, current odometer mileage reading, assigned workshop or mechanic, and at least one maintenance task or service line.",
            RequiredFieldsChecklistJson = "[\"unitNumber\", \"currentMileage\", \"serviceType\", \"priority\"]",
            CommonValidationFixesJson = "[\"El odómetro capturado no puede ser menor al último registro histórico de la unidad\"]",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DATA_SEEDER"
        },
        new ScreenKnowledgeEntry
        {
            CompanyId = 0,
            ScreenKey = "Billing.InvoiceManagement",
            Domain = "Billing",
            TopicCode = "CFDI_BILLING_REQUIREMENTS",
            QuestionPattern = "Por que falla el timbrado CFDI o que requiere una factura de flete con Carta Porte",
            OfficialGuidanceEs = "El timbrado CFDI 4.0 requiere RFC válido del receptor, clave de Régimen Fiscal del SAT, Código Postal fiscal de 5 dígitos y complemento Carta Porte 3.1 completo cuando exista traslado de mercancías en vías federales.",
            OfficialGuidanceEn = "CFDI 4.0 stamping requires a valid recipient RFC, SAT Tax Regime code, 5-digit fiscal Postal Code, and a complete Carta Porte 3.1 supplement whenever freight moves on federal highways.",
            RequiredFieldsChecklistJson = "[\"customerRfc\", \"fiscalRegime\", \"postalCode\", \"cfdiUse\"]",
            CommonValidationFixesJson = "[\"El código postal fiscal del cliente debe coincidir exactamente con su Constancia ante el SAT\", \"Verifica que el RFC tenga 12 o 13 caracteres sin espacios\"]",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DATA_SEEDER"
        }
    ];
}
