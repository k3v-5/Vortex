using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

public sealed partial class OperationalRecordLookupService : IOperationalRecordLookupService
{
    private static readonly Dictionary<string, (string CanonicalDomain, string ScreenKey)> DomainMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["assignment_orders"] = ("assignment_orders", "Fleet.AssignmentOrderBrowser"),
            ["assignmentorders"] = ("assignment_orders", "Fleet.AssignmentOrderBrowser"),
            ["units"] = ("units", "Fleet.UnitBrowser"),
            ["work_orders"] = ("work_orders", "Workshop.WorkOrderBrowser"),
            ["workorders"] = ("work_orders", "Workshop.WorkOrderBrowser"),
            ["invoices"] = ("invoices", "Billing.CfdiInvoiceBrowser"),
            ["trip_settlements"] = ("trip_settlements", "Payroll.TripSettlementBrowser"),
            ["tripsettlements"] = ("trip_settlements", "Payroll.TripSettlementBrowser"),
            ["employees"] = ("employees", "Payroll.EmployeeBrowser"),
            ["fuel_tanks"] = ("fuel_tanks", "Fuel.BulkStorageTankBrowser"),
            ["fueltanks"] = ("fuel_tanks", "Fuel.BulkStorageTankBrowser"),
            ["customers"] = ("customers", "Commercial.CustomerBrowser"),
            ["trip_logs"] = ("trip_logs", "Fleet.TripLogisticsBrowser"),
            ["triplogs"] = ("trip_logs", "Fleet.TripLogisticsBrowser"),
            ["trip_tracking"] = ("trip_tracking", "Fleet.TripTrackingManagement"),
            ["triptracking"] = ("trip_tracking", "Fleet.TripTrackingManagement"),
            ["purchase_orders"] = ("purchase_orders", "Workshop.PurchaseOrderBrowser"),
            ["purchaseorders"] = ("purchase_orders", "Workshop.PurchaseOrderBrowser"),
            ["tires"] = ("tires", "Workshop.TireAssetBrowser"),
            ["bank_movements"] = ("bank_movements", "Treasury.BankAccountBrowser"),
            ["bankmovements"] = ("bank_movements", "Treasury.BankAccountBrowser")
        };

    private readonly VortexDbContext _db;
    private readonly IScreenControlService _screenControlService;
    private readonly IPermissionService _permissionService;
    private readonly IPiiRedactionGuard _piiGuard;
    private readonly ITenantCopilotQuotaService? _quotaService;

    public OperationalRecordLookupService(
        VortexDbContext db,
        IScreenControlService screenControlService,
        IPermissionService permissionService,
        IPiiRedactionGuard piiGuard,
        ITenantCopilotQuotaService? quotaService = null)
    {
        _db = db;
        _screenControlService = screenControlService;
        _permissionService = permissionService;
        _piiGuard = piiGuard;
        _quotaService = quotaService;
    }

    public async Task<Result<OperationalRecordLookupResultDto>> QueryRecordsAsync(
        int userId,
        int companyId,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        OperationalRecordLookupRequest request,
        CancellationToken ct = default,
        bool recordAuditAndQuota = true)
    {
        var sw = Stopwatch.StartNew();
        if (request == null || string.IsNullOrWhiteSpace(request.Domain) ||
            !DomainMap.TryGetValue(request.Domain.Trim(), out var target))
        {
            return Result<OperationalRecordLookupResultDto>.Failure(
                $"Dominio operativo no soportado: '{request?.Domain}'.",
                "INVALID_DOMAIN");
        }

        string domain = target.CanonicalDomain;
        string screenKey = target.ScreenKey;
        string callerSensitivity = ScreenSensitivityResolver.ResolveMaxSensitivity(
            isSuperAdmin, roles, canExecute: false, canUpdate: isSuperAdmin);

        var flagsRes = await _screenControlService.GetEffectiveFlagsAsync(companyId, ct);
        var flags = flagsRes.IsSuccess ? flagsRes.Value : null;
        if (flags == null || !flags.AllowRecordLevelLookup)
        {
            if (recordAuditAndQuota)
                await TryRecordAuditAsync(companyId, userId, screenKey, callerSensitivity, false, "FEATURE_DISABLED", 0, 0, (int)sw.ElapsedMilliseconds, ct);
            return Result<OperationalRecordLookupResultDto>.Failure(
                "La consulta operativa a nivel de registro está deshabilitada por política de la empresa.",
                "FEATURE_DISABLED");
        }

        var manifest = await _db.ScreenManifests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.ScreenKey == screenKey, ct);

        PermissionMatrixDto? permMatrix = null;
        if (!isSuperAdmin)
        {
            var viewPerm = await _permissionService.HasPermissionAsync(userId, companyId, screenKey, "view", ct);
            var permMatrixRes = await _permissionService.GetUserPermissionsAsync(userId, companyId, ct);
            permMatrix = permMatrixRes.IsSuccess ? permMatrixRes.Value : null;

            bool hasDirectView = (viewPerm.IsSuccess && viewPerm.Value)
                || (permMatrix?.HasPermission(screenKey, "view") ?? false);
            bool hasNodeView = manifest?.MenuNodeId is int nodeId
                && (permMatrix?.HasNodePermission(nodeId, "view") ?? false);

            if (!hasDirectView && !hasNodeView)
            {
                if (recordAuditAndQuota)
                    await TryRecordAuditAsync(companyId, userId, screenKey, callerSensitivity, false, "AUTH-403", 0, 0, (int)sw.ElapsedMilliseconds, ct);
                return Result<OperationalRecordLookupResultDto>.Failure(
                    $"Acceso denegado a registros operativos de '{screenKey}'.",
                    "AUTH-403");
            }
        }

        bool canUpdate = isSuperAdmin || HasScreenOrNodePermission(permMatrix, screenKey, manifest?.MenuNodeId, "update");
        bool canExecute = isSuperAdmin || HasScreenOrNodePermission(permMatrix, screenKey, manifest?.MenuNodeId, "execute");
        callerSensitivity = ScreenSensitivityResolver.ResolveMaxSensitivity(isSuperAdmin, roles, canExecute, canUpdate);
        int callerRank = ScreenSensitivityLevels.GetRank(callerSensitivity);
        int floorRank = manifest != null ? ScreenSensitivityLevels.GetRank(manifest.MinSensitivityLevel) : 1;

        if (!isSuperAdmin && callerRank < floorRank)
        {
            if (recordAuditAndQuota)
                await TryRecordAuditAsync(companyId, userId, screenKey, callerSensitivity, false, "SENSITIVITY_DENIED", 0, 0, (int)sw.ElapsedMilliseconds, ct);
            return Result<OperationalRecordLookupResultDto>.Failure(
                $"Nivel de sensibilidad insuficiente ({callerSensitivity}) para consultar '{screenKey}'.",
                "SENSITIVITY_DENIED");
        }

        if (recordAuditAndQuota && _quotaService != null)
        {
            var quotaRes = await _quotaService.ConsumeUsageAsync(companyId, 140, enforceLimit: true, ct);
            if (!quotaRes.IsSuccess)
            {
                await TryRecordAuditAsync(companyId, userId, screenKey, callerSensitivity, false, quotaRes.ErrorCode, 0, 0, (int)sw.ElapsedMilliseconds, ct);
                return Result<OperationalRecordLookupResultDto>.Failure(quotaRes.Error, quotaRes.ErrorCode);
            }
        }

        int maxRows = Math.Clamp(request.MaxRows <= 0 ? 10 : request.MaxRows, 1, 10);
        string? search = string.IsNullOrWhiteSpace(request.SearchTerm) ? null : request.SearchTerm.Trim().ToLowerInvariant();
        string? status = string.IsNullOrWhiteSpace(request.StatusFilter) ? null : request.StatusFilter.Trim().ToUpperInvariant();

        var rawItems = await QueryDomainRowsAsync(domain, companyId, search, status, maxRows, callerRank, ct);
        int redactionCount = 0;
        var projected = rawItems
            .Select(item => SanitizeItem(item, flags.PiiMaskingRequired, ref redactionCount))
            .ToList();

        sw.Stop();
        if (recordAuditAndQuota)
            await TryRecordAuditAsync(companyId, userId, screenKey, callerSensitivity, true, null, 140 + (projected.Count * 20), redactionCount, (int)sw.ElapsedMilliseconds, ct);

        return Result<OperationalRecordLookupResultDto>.Success(new OperationalRecordLookupResultDto(
            domain, screenKey, callerSensitivity, projected.Count, redactionCount, projected));
    }

    private async Task<List<OperationalRecordItemDto>> QueryDomainRowsAsync(
        string domain, int companyId, string? search, string? status, int maxRows, int callerRank, CancellationToken ct)
    {
        bool allowPii = callerRank >= ScreenSensitivityLevels.GetRank(ScreenSensitivityLevels.Pii);
        bool allowRestricted = callerRank >= ScreenSensitivityLevels.GetRank(ScreenSensitivityLevels.Restricted);

        return domain switch
        {
            "assignment_orders" => await QueryAssignmentOrdersAsync(companyId, search, status, maxRows, ct),
            "units" => await QueryUnitsAsync(companyId, search, status, maxRows, allowPii, ct),
            "work_orders" => await QueryWorkOrdersAsync(companyId, search, status, maxRows, allowRestricted, ct),
            "invoices" => await QueryInvoicesAsync(companyId, search, status, maxRows, allowPii, allowRestricted, ct),
            "trip_settlements" => await QueryTripSettlementsAsync(companyId, search, status, maxRows, allowRestricted, ct),
            "employees" => await QueryEmployeesAsync(companyId, search, status, maxRows, allowPii, allowRestricted, ct),
            "fuel_tanks" => await QueryFuelTanksAsync(companyId, search, status, maxRows, ct),
            "customers" => await QueryCustomersAsync(companyId, search, status, maxRows, allowPii, allowRestricted, ct),
            "trip_logs" => await QueryTripLogsAsync(companyId, search, status, maxRows, ct),
            "trip_tracking" => await QueryTripTrackingAsync(companyId, search, status, maxRows, ct),
            "purchase_orders" => await QueryPurchaseOrdersAsync(companyId, search, status, maxRows, allowRestricted, ct),
            "tires" => await QueryTiresAsync(companyId, search, status, maxRows, allowRestricted, ct),
            "bank_movements" => await QueryBankMovementsAsync(companyId, search, status, maxRows, allowPii, allowRestricted, ct),
            _ => new List<OperationalRecordItemDto>()
        };
    }

    private async Task<List<OperationalRecordItemDto>> QueryAssignmentOrdersAsync(int companyId, string? search, string? status, int maxRows, CancellationToken ct)
    {
        var q = _db.AssignmentOrders.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.Folio.ToLower().Contains(search) || (x.Origin ?? "").ToLower().Contains(search) || (x.Destination ?? "").ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x => new OperationalRecordItemDto("assignment_orders", $"{x.Serie}-{x.Folio}", $"{x.Origin} -> {x.Destination}", x.Status,
            new Dictionary<string, string?> { ["TripType"] = x.TripType, ["Origin"] = x.Origin, ["Destination"] = x.Destination })).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryUnitsAsync(int companyId, string? search, string? status, int maxRows, bool allowPii, CancellationToken ct)
    {
        var q = _db.Units.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.EconomicNumber.ToLower().Contains(search) || x.Plate.ToLower().Contains(search) || x.Brand.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x => new OperationalRecordItemDto("units", x.EconomicNumber, $"{x.Brand} {x.ModelYear} ({x.Plate})", x.Status,
            new Dictionary<string, string?> { ["UnitType"] = x.UnitType, ["Plate"] = x.Plate, ["Vin"] = allowPii ? x.Vin : "[MASKED]" })).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryWorkOrdersAsync(int companyId, string? search, string? status, int maxRows, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.WorkOrders.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.Folio.ToLower().Contains(search) || x.UnitEconomicNumber.ToLower().Contains(search) || x.WorkshopName.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?> { ["OrderType"] = x.OrderType, ["Unit"] = x.UnitEconomicNumber, ["Workshop"] = x.WorkshopName };
            if (allowRestricted && x.Costs != null) fields["TotalCost"] = x.Costs.TotalCost.ToString("F2", CultureInfo.InvariantCulture);
            return new OperationalRecordItemDto("work_orders", x.Folio, $"{x.UnitEconomicNumber} - {x.OrderType}", x.Status, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryInvoicesAsync(int companyId, string? search, string? status, int maxRows, bool allowPii, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.Invoices.AsNoTracking().Include(x => x.Totals).Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.Folio.ToLower().Contains(search) || x.ClientBusinessName.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?> { ["InvoiceType"] = x.InvoiceType, ["Currency"] = x.Currency, ["Client"] = x.ClientBusinessName };
            if (allowPii) fields["ClientRfc"] = x.ClientRfc;
            if (allowRestricted && x.Totals != null) fields["Total"] = x.Totals.Total.ToString("F2", CultureInfo.InvariantCulture);
            return new OperationalRecordItemDto("invoices", $"{x.Serie}-{x.Folio}", x.ClientBusinessName, x.Status, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryTripSettlementsAsync(int companyId, string? search, string? status, int maxRows, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.TripSettlements.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.Folio.ToLower().Contains(search) || x.OperatorName.ToLower().Contains(search) || x.UnitEconomicNumber.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?> { ["AssignmentOrderFolio"] = x.AssignmentOrderFolio, ["Operator"] = x.OperatorName, ["Unit"] = x.UnitEconomicNumber };
            if (allowRestricted) fields["NetAmountToPay"] = x.NetAmountToPay.ToString("F2", CultureInfo.InvariantCulture);
            return new OperationalRecordItemDto("trip_settlements", x.Folio, $"{x.OperatorName} ({x.UnitEconomicNumber})", x.Status, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryEmployeesAsync(int companyId, string? search, string? status, int maxRows, bool allowPii, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.Employees.AsNoTracking().Include(x => x.Employment).Include(x => x.SocialSecurity).Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.EmployeeNumber.ToLower().Contains(search) || x.FullName.ToLower().Contains(search) || x.JobTitle.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?> { ["JobTitle"] = x.JobTitle };
            if (allowPii)
            {
                fields["Rfc"] = x.Rfc;
                fields["Curp"] = x.Curp;
                fields["Nss"] = x.SocialSecurity?.Nss;
                fields["Phone"] = x.Phone;
            }
            if (allowRestricted && x.Employment != null)
            {
                fields["DailySalary"] = x.Employment.DailySalary.ToString("F2", CultureInfo.InvariantCulture);
                fields["Clabe"] = x.Employment.Clabe;
            }
            return new OperationalRecordItemDto("employees", x.EmployeeNumber, x.FullName, x.Status, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryFuelTanksAsync(int companyId, string? search, string? status, int maxRows, CancellationToken ct)
    {
        var q = _db.FuelStorageTanks.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null) q = q.Where(x => x.TankCode.ToLower().Contains(search) || x.TankName.ToLower().Contains(search) || x.YardLocationName.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x => new OperationalRecordItemDto("fuel_tanks", x.TankCode, $"{x.TankName} ({x.YardLocationName})", x.Status,
            new Dictionary<string, string?>
            {
                ["FuelType"] = x.FuelType,
                ["CurrentVolumeLiters"] = x.CurrentVolumeLiters.ToString("F2", CultureInfo.InvariantCulture),
                ["TotalCapacityLiters"] = x.TotalCapacityLiters.ToString("F2", CultureInfo.InvariantCulture)
            })).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryCustomersAsync(int companyId, string? search, string? status, int maxRows, bool allowPii, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.Customers.AsNoTracking().Include(x => x.TaxProfile).Include(x => x.CreditProfile).Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null)
        {
            bool active = status is "ACTIVE" or "ACTIVO" or "TRUE";
            q = q.Where(x => x.IsActive == active);
        }
        if (search != null) q = q.Where(x => x.CustomerCode.ToLower().Contains(search) || x.LegalName.ToLower().Contains(search) || x.TradeName.ToLower().Contains(search));
        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?> { ["LegalName"] = x.LegalName, ["CustomerType"] = x.CustomerType };
            if (allowPii)
            {
                fields["Rfc"] = x.TaxProfile?.Rfc;
                fields["ContactPhone"] = x.ContactPhone;
                fields["ContactEmail"] = x.ContactEmail;
            }
            if (allowRestricted && x.CreditProfile != null)
            {
                fields["CreditLimit"] = x.CreditProfile.CreditLimit.ToString("F2", CultureInfo.InvariantCulture);
                fields["CurrentBalance"] = x.CreditProfile.CurrentBalance.ToString("F2", CultureInfo.InvariantCulture);
            }
            return new OperationalRecordItemDto("customers", x.CustomerCode, x.TradeName.Length > 0 ? x.TradeName : x.LegalName, x.IsActive ? "ACTIVO" : "INACTIVO", fields);
        }).ToList();
    }

    private OperationalRecordItemDto SanitizeItem(OperationalRecordItemDto item, bool redactPii, ref int redactionCount)
    {
        if (!redactPii) return item;
        var cleanFields = new Dictionary<string, string?>(item.Fields.Count, StringComparer.Ordinal);
        foreach (var kv in item.Fields)
        {
            if (string.IsNullOrWhiteSpace(kv.Value)) { cleanFields[kv.Key] = kv.Value; continue; }
            var r = _piiGuard.Redact(kv.Value);
            string? structuredMask = kv.Key switch
            {
                "Phone" or "ContactPhone" or "Mobile" => "[TELEFONO_REDACTADO]",
                "Nss" => "[NSS_REDACTADO]",
                "Clabe" => "[CLABE_REDACTADA]",
                "Rfc" or "ClientRfc" => "[RFC_REDACTADO]",
                "Curp" => "[CURP_REDACTADA]",
                "ContactEmail" or "Email" => "[CORREO_REDACTADO]",
                _ => null
            };
            if (structuredMask != null)
            {
                redactionCount += Math.Max(1, r.RedactionCount);
                cleanFields[kv.Key] = structuredMask;
            }
            else
            {
                redactionCount += r.RedactionCount;
                cleanFields[kv.Key] = r.RedactedText;
            }
        }
        var labelRes = _piiGuard.Redact(item.PrimaryLabel);
        var idRes = _piiGuard.Redact(item.Identifier);
        redactionCount += labelRes.RedactionCount + idRes.RedactionCount;
        return item with { Identifier = idRes.RedactedText, PrimaryLabel = labelRes.RedactedText, Fields = cleanFields };
    }

    private async Task TryRecordAuditAsync(
        int companyId, int userId, string screenKey, string sensitivityLevel,
        bool succeeded, string? errorCode, int estimatedTokens, int redactionCount, int latencyMs, CancellationToken ct)
    {
        await _db.McpToolInvocationAudits.AddAsync(new McpToolInvocationAudit
        {
            CompanyId = companyId,
            UserId = userId,
            Username = $"USER_{userId}",
            ToolName = "vortex_query_operational_records",
            ScreenKey = screenKey,
            CallerSensitivityLevel = sensitivityLevel,
            Succeeded = succeeded,
            ErrorCode = errorCode,
            EstimatedTokens = estimatedTokens,
            RedactionCount = redactionCount,
            LatencyMs = latencyMs,
            InvokedAtUtc = DateTime.UtcNow,
            CreatedBy = $"USER_{userId}"
        }, ct);
        await _db.SaveChangesAsync(ct);
    }

    private static bool HasScreenOrNodePermission(PermissionMatrixDto? matrix, string screenKey, int? menuNodeId, string permission) =>
        (matrix?.HasPermission(screenKey, permission) ?? false)
        || (menuNodeId.HasValue && (matrix?.HasNodePermission(menuNodeId.Value, permission) ?? false));
}
