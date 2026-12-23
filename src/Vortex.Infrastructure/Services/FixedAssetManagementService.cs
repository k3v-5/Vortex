using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetManagementService : IFixedAssetManagementService
{
    private readonly VortexDbContext _context;
    private readonly ILogger<FixedAssetManagementService> _logger;

    public FixedAssetManagementService(
        VortexDbContext context,
        ILogger<FixedAssetManagementService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private IFixedAssetManagementPolicy GetPolicy(int companyId)
    {
        var rule = _context.TenantBusinessRules
            .AsNoTracking()
            .FirstOrDefault(r => r.CompanyId == companyId &&
                                 (r.RuleKey == "Assets.Policy" || r.RuleKey == "Tenant.OperationalProfile") &&
                                 r.IsActive && !r.IsDeleted);

        if (rule?.RuleValue?.Contains("SPECIALIZED", StringComparison.OrdinalIgnoreCase) == true ||
            rule?.RuleValue?.Contains("STRICT", StringComparison.OrdinalIgnoreCase) == true)
        {
            return new StrictProfileFixedAssetPolicy();
        }

        return new DefaultFixedAssetPolicy();
    }


    public async Task<Result<IReadOnlyList<FixedAssetTypeDto>>> GetFixedAssetTypesAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.FixedAssetTypeClassifications
            .Where(t => t.CompanyId == companyId)
            .OrderBy(t => t.AssetTypeCode)
            .Select(t => new FixedAssetTypeDto(
                t.Id,
                t.CompanyId,
                t.AssetTypeCode,
                t.Name,
                t.NameEnglish,
                t.Status,
                t.ShowOnMap,
                t.MaintenancePayableAccountId,
                t.AnnualDepreciationPercentage,
                t.UsefulLifeMonths
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FixedAssetTypeDto>>.Success(list);
    }

    public async Task<Result<FixedAssetTypeDto>> CreateFixedAssetTypeAsync(int companyId, CreateFixedAssetTypeRequest request, string user, CancellationToken ct = default)
    {
        var code = request.AssetTypeCode.Trim().ToUpperInvariant();

        if (await _context.FixedAssetTypeClassifications.AnyAsync(t => t.CompanyId == companyId && t.AssetTypeCode == code, ct))
        {
            return Result<FixedAssetTypeDto>.Failure($"Ya existe un tipo de activo con el código '{code}'.");
        }

        var entity = new FixedAssetTypeClassification
        {
            CompanyId = companyId,
            AssetTypeCode = code,
            Name = request.Name.Trim(),
            NameEnglish = request.NameEnglish?.Trim() ?? string.Empty,
            ShowOnMap = request.ShowOnMap,
            MaintenancePayableAccountId = request.MaintenancePayableAccountId,
            AnnualDepreciationPercentage = request.AnnualDepreciationPercentage,
            UsefulLifeMonths = request.UsefulLifeMonths,
            Status = "ACTIVO",
            CreatedBy = user
        };

        _context.FixedAssetTypeClassifications.Add(entity);
        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            ActionType = "CREATE_TYPE",
            Details = $"Creación de tipo de activo {code} - {entity.Name}",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"CREATE_TYPE-{companyId}-{code}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<FixedAssetTypeDto>.Success(new FixedAssetTypeDto(
            entity.Id,
            entity.CompanyId,
            entity.AssetTypeCode,
            entity.Name,
            entity.NameEnglish,
            entity.Status,
            entity.ShowOnMap,
            entity.MaintenancePayableAccountId,
            entity.AnnualDepreciationPercentage,
            entity.UsefulLifeMonths
        ));
    }

    public async Task<Result<IReadOnlyList<FixedAssetInvoiceConceptDto>>> GetFixedAssetInvoiceConceptsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.FixedAssetInvoiceConcepts
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.Code)
            .Select(c => new FixedAssetInvoiceConceptDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Name,
                c.DebitAccountId,
                c.CreditAccountId,
                c.AccountingAccountId,
                c.CountsForSales,
                c.IsAutomaticMaintenanceService,
                c.Status
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FixedAssetInvoiceConceptDto>>.Success(list);
    }

    public async Task<Result<FixedAssetInvoiceConceptDto>> CreateFixedAssetInvoiceConceptAsync(int companyId, CreateFixedAssetInvoiceConceptRequest request, string user, CancellationToken ct = default)
    {
        var code = request.Code.Trim().ToUpperInvariant();

        if (await _context.FixedAssetInvoiceConcepts.AnyAsync(c => c.CompanyId == companyId && c.Code == code, ct))
        {
            return Result<FixedAssetInvoiceConceptDto>.Failure($"Ya existe un concepto de activo con la clave '{code}'.");
        }

        var entity = new FixedAssetInvoiceConcept
        {
            CompanyId = companyId,
            Code = code,
            Name = request.Name.Trim(),
            DebitAccountId = request.DebitAccountId,
            CreditAccountId = request.CreditAccountId,
            AccountingAccountId = request.AccountingAccountId,
            CountsForSales = request.CountsForSales,
            IsAutomaticMaintenanceService = request.IsAutomaticMaintenanceService,
            Status = "ACTIVO",
            CreatedBy = user
        };

        _context.FixedAssetInvoiceConcepts.Add(entity);
        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            ActionType = "CREATE_CONCEPT",
            Details = $"Creación de concepto de activo {code} - {entity.Name}",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"CREATE_CONCEPT-{companyId}-{code}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<FixedAssetInvoiceConceptDto>.Success(new FixedAssetInvoiceConceptDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.DebitAccountId,
            entity.CreditAccountId,
            entity.AccountingAccountId,
            entity.CountsForSales,
            entity.IsAutomaticMaintenanceService,
            entity.Status
        ));
    }

    public async Task<Result<FixedAssetKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {

        var totalAssets = await _context.MobileAssetTelemetryPositions.CountAsync(a => a.CompanyId == companyId, ct);
        var operational = await _context.MobileAssetTelemetryPositions.CountAsync(a => a.CompanyId == companyId && (a.OperationalStatus == "EN_TRANSITO" || a.OperationalStatus == "EN_PATIO"), ct);
        var idle = await _context.AssetIdleUnitMonitoringRecords.CountAsync(m => m.CompanyId == companyId && !m.IsAuthorizedToDispatch, ct);

        var depRecords = await _context.FixedAssetDepreciationLedgerRecords
            .Where(d => d.CompanyId == companyId && d.PolicyStatus != "CANCELADA")
            .ToListAsync(ct);

        decimal totalMoi = depRecords.GroupBy(d => d.AssetId).Sum(g => g.First().AcquisitionCostMoi);
        decimal totalAccum = depRecords.GroupBy(d => d.AssetId).Sum(g => g.OrderByDescending(x => x.FiscalYear).ThenByDescending(x => x.FiscalPeriodMonth).First().NewAccumulatedDepreciation);
        decimal currentMonthExp = depRecords.Where(d => d.FiscalYear == 2026 && d.FiscalPeriodMonth == 10).Sum(d => d.MonthlyDepreciationAmount);

        var disposals = await _context.FixedAssetDisposalInvoiceRecords
            .Where(i => i.CompanyId == companyId && i.Status == "TIMBRADA")
            .ToListAsync(ct);

        int totalDisposalCount = disposals.Count;
        decimal totalDisposalSales = disposals.Sum(d => d.Total);
        decimal totalGainLoss = disposals.Sum(d => d.AccountingGainLoss);

        var kpi = new FixedAssetKpiSummaryDto(
            totalAssets,
            operational,
            idle,
            totalMoi,
            totalAccum,
            currentMonthExp,
            totalDisposalCount,
            totalDisposalSales,
            totalGainLoss
        );

        return Result<FixedAssetKpiSummaryDto>.Success(kpi);
    }

    private static string ComputeHash(string input) => Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input);
}
