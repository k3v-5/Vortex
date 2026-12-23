using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselAuditService : IFuelDieselAuditService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateFuelVoucherRequest> _createVoucherValidator;
    private readonly IValidator<RegisterFuelDispensationRequest> _dispensationValidator;
    private readonly IValidator<AuditEcmPerformanceRequest> _ecmAuditValidator;
    private readonly IValidator<InvestigateFuelAnomalyRequest> _anomalyValidator;
    private readonly IValidator<ReconcileFuelWithVendorInvoiceRequest> _reconcileValidator;
    private readonly IValidator<ImportExternalCardBatchRequest> _externalCardValidator;
    private readonly IValidator<UpsertFuelPricingRequest> _upsertPricingValidator;

    public FuelDieselAuditService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext,
        IValidator<CreateFuelVoucherRequest> createVoucherValidator,
        IValidator<RegisterFuelDispensationRequest> dispensationValidator,
        IValidator<AuditEcmPerformanceRequest> ecmAuditValidator,
        IValidator<InvestigateFuelAnomalyRequest> anomalyValidator,
        IValidator<ReconcileFuelWithVendorInvoiceRequest> reconcileValidator,
        IValidator<ImportExternalCardBatchRequest> externalCardValidator,
        IValidator<UpsertFuelPricingRequest> upsertPricingValidator)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _tenantContext = tenantContext;
        _createVoucherValidator = createVoucherValidator;
        _dispensationValidator = dispensationValidator;
        _ecmAuditValidator = ecmAuditValidator;
        _anomalyValidator = anomalyValidator;
        _reconcileValidator = reconcileValidator;
        _externalCardValidator = externalCardValidator;
        _upsertPricingValidator = upsertPricingValidator;
    }

    public async Task<Result<FuelDieselDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var vouchers = await _dbContext.FuelVouchers
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted)
            .ToListAsync(ct);

        var dispensations = await _dbContext.FuelDispensations
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .ToListAsync(ct);

        var ecmAudits = await _dbContext.FuelEcmPerformanceAudits
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .ToListAsync(ct);

        var activePricings = await _dbContext.FuelTerminalPricings
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.IsCurrentActivePrice && !p.IsDeleted)
            .ToListAsync(ct);

        var totalActiveVouchers = vouchers.Count(v => v.Status != "CANCELADO" && v.Status != "VENCIDO");
        var totalAuthLiters = vouchers.Where(v => v.Status != "CANCELADO").Sum(v => v.AuthorizedLiters);
        var totalDispLiters = dispensations.Sum(d => d.DispensedLiters);
        var totalExpMxn = dispensations.Sum(d => d.TotalAmountMxn);

        var validKmPerLiters = dispensations.Where(d => d.CalculatedKmPerLiter > 0).Select(d => d.CalculatedKmPerLiter).ToList();
        var avgKml = validKmPerLiters.Count > 0 ? Math.Round(validKmPerLiters.Average(), 2) : 2.65m;

        var pendingDual = vouchers.Count(v => v.RequiresDualApproval && !v.DualApprovalGranted && v.Status == "PENDIENTE_AUTORIZACION");
        var criticalAnomalies = ecmAudits.Count(a => a.AnomalyDetected && a.AnomalyClassification == "ALERTA_CRITICA_ORDENA");
        var unreconciledDispensations = dispensations.Count(d => !d.IsReconciledWithVendorInvoice && d.Status == "SURTIDO");
        var avgPricePerLiter = activePricings.Count > 0
            ? Math.Round(activePricings.Average(p => p.FinalPumpPriceWithTax), 2)
            : (dispensations.Count > 0 ? Math.Round(dispensations.Average(d => d.PricePerLiter), 2) : 24.50m);

        var summary = new FuelDieselDashboardSummaryDto(
            TotalActiveVouchersCount: totalActiveVouchers,
            TotalAuthorizedLiters: totalAuthLiters,
            TotalDispensedLiters: totalDispLiters,
            TotalFuelExpenditureMxn: totalExpMxn,
            AverageKmPerLiter: avgKml,
            PendingDualApprovalVouchersCount: pendingDual,
            CriticalTheftAnomaliesCount: criticalAnomalies,
            UnreconciledDispensationsWithCxpCount: unreconciledDispensations,
            CurrentAveragePricePerLiter: avgPricePerLiter
        );

        return Result<FuelDieselDashboardSummaryDto>.Success(summary);
    }

    public async Task<Result<List<FuelVoucherSummaryDto>>> GetFuelVouchersAsync(int companyId, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.FuelVouchers
            .AsNoTracking()
            .Include(v => v.Dispensation)
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(v => v.Status == status);
        }

        var entities = await query.OrderByDescending(v => v.CreatedAtUtc).ToListAsync(ct);
        var dtos = entities.Select(MapVoucherToDto).ToList();

        return Result<List<FuelVoucherSummaryDto>>.Success(dtos);
    }

    public async Task<Result<FuelVoucherSummaryDto>> GetFuelVoucherByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.FuelVouchers
            .AsNoTracking()
            .Include(v => v.Dispensation)
            .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);

        if (entity == null)
        {
            return Result<FuelVoucherSummaryDto>.Failure("El vale de combustible solicitado no existe.");
        }

        return Result<FuelVoucherSummaryDto>.Success(MapVoucherToDto(entity));
    }

    public async Task<Result<FuelVoucherSummaryDto>> CreateFuelVoucherAsync(CreateFuelVoucherRequest request, CancellationToken ct = default)
    {
        var val = await _createVoucherValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<FuelVoucherSummaryDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IFuelDieselAuditPolicy>(request.CompanyId);
        var requiresDual = request.AuthorizedLiters > policy.MaxLitersWithoutDualApproval;

        var approvalCheck = policy.ValidateVoucherApproval(request.AuthorizedLiters, request.DualApprovalGranted);
        if (!approvalCheck.IsSuccess)
        {
            return Result<FuelVoucherSummaryDto>.Failure(approvalCheck.Error);
        }

        var count = await _dbContext.FuelVouchers.CountAsync(v => v.CompanyId == request.CompanyId, ct);
        var folio = $"VAL-COMB-{DateTime.UtcNow:yyyyMM}-{(count + 1):D5}";
        var user = request.AuthorizedByUsername ?? _tenantContext.CurrentUser ?? "SYSTEM";

        var status = (requiresDual && !request.DualApprovalGranted) ? "PENDIENTE_AUTORIZACION" : "EMITIDO";
        var maxAmount = Math.Round(request.AuthorizedLiters * request.EstimatedPricePerLiter, 2);
        var qrPayload = $"VOUCHER:{folio}|PLATE:{request.TractorPlate}|DRV:{request.DriverLicenseNumber}|LIT:{request.AuthorizedLiters}|HASH:{SecurityHelper.ComputeSha256Hash($"{folio}|{request.TractorPlate}|{request.AuthorizedLiters}")}";

        var voucher = new FuelVoucher
        {
            CompanyId = request.CompanyId,
            VoucherFolio = folio,
            UnitTractorId = request.UnitTractorId,
            TractorEconomicNumber = request.TractorEconomicNumber,
            TractorPlate = request.TractorPlate,
            DriverEmployeeId = request.DriverEmployeeId,
            DriverFullName = request.DriverFullName,
            DriverLicenseNumber = request.DriverLicenseNumber,
            AssignmentOrderId = request.AssignmentOrderId,
            AssignmentOrderFolio = request.AssignmentOrderFolio,
            RouteName = request.RouteName,
            FuelStationId = request.FuelStationId,
            FuelStationName = request.FuelStationName,
            StationType = request.StationType,
            FuelType = request.FuelType,
            AuthorizedLiters = request.AuthorizedLiters,
            MaxAllowedAmountMxn = maxAmount,
            EstimatedPricePerLiter = request.EstimatedPricePerLiter,
            PreviousOdometerKm = request.PreviousOdometerKm,
            EstimatedTargetOdometerKm = request.EstimatedTargetOdometerKm,
            ExpectedKmPerLiter = request.ExpectedKmPerLiter,
            Status = status,
            RequiresDualApproval = requiresDual,
            DualApprovalGranted = requiresDual ? request.DualApprovalGranted : true,
            AuthorizedByUsername = (requiresDual && !request.DualApprovalGranted) ? null : user,
            AuthorizedAtUtc = (requiresDual && !request.DualApprovalGranted) ? null : DateTime.UtcNow,
            QrCodeVerificationPayload = qrPayload,
            ExpiryDateUtc = DateTime.UtcNow.AddHours(request.ValidityHours > 0 ? request.ValidityHours : 48),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        var auditLog = new FuelVoucherAuditLog
        {
            CompanyId = request.CompanyId,
            FuelVoucherId = voucher.Id,
            VoucherFolio = folio,
            EventType = "EMISION",
            PreviousStateJson = "{}",
            NewStateJson = $"{{\"Folio\":\"{folio}\",\"Liters\":{request.AuthorizedLiters},\"Status\":\"{status}\"}}",
            ReasonOrNotes = $"Emisión de vale de diésel para ruta {request.RouteName}",
            PerformedByUsername = user,
            PerformedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.FuelVouchers.Add(voucher);
        _dbContext.FuelVoucherAuditLogs.Add(auditLog);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FuelVoucherSummaryDto>.Success(MapVoucherToDto(voucher));
    }
}
