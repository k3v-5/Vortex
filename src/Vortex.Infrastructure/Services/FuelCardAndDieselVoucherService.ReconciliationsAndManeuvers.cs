using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelCardAndDieselVoucherService
{
    public async Task<PagedResult<FuelDispensationReconciliationDto>> GetReconciliationsAsync(
        string? search,
        string? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.FuelDispensationReconciliations
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(r => r.Folio.ToLower().Contains(s) ||
                                     r.VoucherFolio.ToLower().Contains(s) ||
                                     r.FuelInvoiceUuid.ToLower().Contains(s) ||
                                     r.VendorName.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.ReconciliationStatus == status);
        }

        int totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => MapReconciliationToDto(r))
            .ToListAsync(cancellationToken);

        return new PagedResult<FuelDispensationReconciliationDto>(items, totalCount, page, pageSize);
    }

    public async Task<Result<FuelDispensationReconciliationDto>> CreateReconciliationAsync(CreateFuelDispensationReconciliationRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _reconciliationValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<FuelDispensationReconciliationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var policy = _tenantPolicyProvider.GetPolicy<IFuelCardAndDieselVoucherPolicy>(companyId);

        var voucher = await _dbContext.ElectronicDieselVouchers
            .FirstOrDefaultAsync(v => v.Id == request.DieselFuelVoucherId && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (voucher == null)
            return Result<FuelDispensationReconciliationDto>.Failure("El vale de combustible especificado no existe.");

        var reconEval = policy.EvaluateDispensationReconciliation(voucher, request.InvoicedLiters, request.InvoicedTotalAmount);

        var reconciliation = new FuelDispensationReconciliation
        {
            CompanyId = companyId,
            Folio = $"REC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
            DieselFuelVoucherId = voucher.Id,
            VoucherFolio = voucher.Folio,
            FuelInvoiceUuid = request.FuelInvoiceUuid.Trim(),
            InvoiceSeriesAndFolio = request.InvoiceSeriesAndFolio?.Trim() ?? string.Empty,
            InvoiceDateUtc = request.InvoiceDateUtc,
            VendorName = request.VendorName.Trim(),
            VendorRfc = request.VendorRfc.Trim().ToUpper(),
            InvoicedLiters = request.InvoicedLiters,
            InvoicedUnitPrice = request.InvoicedUnitPrice,
            InvoicedTotalAmount = request.InvoicedTotalAmount,
            VolumeVarianceLiters = request.InvoicedLiters - voucher.DispatchedLiters,
            AmountVariance = reconEval.AmountVariance,
            ReconciliationStatus = reconEval.ReconciliationStatus,
            DiscrepancyReason = reconEval.DiscrepancyReason,
            ReconciledBy = "AUDITOR_COMBUSTIBLE",
            ReconciledAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA"
        };

        if (reconEval.CanAutoReconcile)
        {
            voucher.Status = "CONCILIADO";
            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = "SISTEMA";
        }

        _dbContext.FuelDispensationReconciliations.Add(reconciliation);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("RECONCILIATION", reconciliation.Id, reconciliation.Folio, "CONCILIADO",
            JsonSerializer.Serialize(new { reconciliation.VoucherFolio, reconciliation.ReconciliationStatus, reconciliation.VolumeVarianceLiters, reconciliation.AmountVariance }),
            voucher.SecurityVerificationDigest, cancellationToken);

        return Result<FuelDispensationReconciliationDto>.Success(MapReconciliationToDto(reconciliation));
    }

    public async Task<PagedResult<ManeuverYardVoucherDto>> GetManeuverVouchersAsync(
        string? search,
        string? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.ManeuverYardVouchers
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(m => m.Folio.ToLower().Contains(s) ||
                                     m.CrewLeaderName.ToLower().Contains(s) ||
                                     m.YardOrStationLocation.ToLower().Contains(s) ||
                                     (m.OperatorName != null && m.OperatorName.ToLower().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(m => m.Status == status);
        }

        int totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.VoucherDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => MapManeuverToDto(m))
            .ToListAsync(cancellationToken);

        return new PagedResult<ManeuverYardVoucherDto>(items, totalCount, page, pageSize);
    }

    public async Task<Result<ManeuverYardVoucherDto>> CreateManeuverVoucherAsync(CreateManeuverYardVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _maneuverValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<ManeuverYardVoucherDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        decimal totalPayable = request.RateAmount + request.TaxAmount;

        var maneuver = new ManeuverYardVoucher
        {
            CompanyId = companyId,
            Folio = $"VMN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
            VoucherDateUtc = DateTime.UtcNow,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber?.Trim(),
            YardOrStationLocation = request.YardOrStationLocation.Trim(),
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName?.Trim(),
            CrewLeaderName = request.CrewLeaderName.Trim(),
            ManeuverCategory = request.ManeuverCategory.Trim().ToUpper(),
            Description = request.Description.Trim(),
            RateAmount = request.RateAmount,
            TaxAmount = request.TaxAmount,
            TotalPayable = totalPayable,
            Status = "EMITIDO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA"
        };

        _dbContext.ManeuverYardVouchers.Add(maneuver);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("MANEUVER_VOUCHER", maneuver.Id, maneuver.Folio, "CREADO",
            JsonSerializer.Serialize(new { maneuver.CrewLeaderName, maneuver.ManeuverCategory, maneuver.TotalPayable }),
            "SEAL-MANEUVER-VALIDATED", cancellationToken);

        return Result<ManeuverYardVoucherDto>.Success(MapManeuverToDto(maneuver));
    }

    public async Task<Result<ManeuverYardVoucherDto>> AuthorizeManeuverVoucherAsync(int id, AuthorizeManeuverVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var maneuver = await _dbContext.ManeuverYardVouchers
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, cancellationToken);

        if (maneuver == null)
            return Result<ManeuverYardVoucherDto>.Failure("Vale de maniobra no encontrado.");

        maneuver.Status = "AUTORIZADO";
        maneuver.AuthorizedBy = "SUPERVISOR_PATIO";
        maneuver.AuthorizedAtUtc = DateTime.UtcNow;
        maneuver.UpdatedAtUtc = DateTime.UtcNow;
        maneuver.UpdatedBy = "SISTEMA";

        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("MANEUVER_VOUCHER", maneuver.Id, maneuver.Folio, "AUTORIZADO",
            JsonSerializer.Serialize(new { maneuver.Status, request.Notes }),
            "SEAL-MANEUVER-AUTHORIZED", cancellationToken);

        return Result<ManeuverYardVoucherDto>.Success(MapManeuverToDto(maneuver));
    }

    public async Task<PagedResult<FuelCardVoucherAuditLogDto>> GetAuditLogsAsync(
        string? entityType,
        int? entityId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.FuelCardVoucherAuditLogs
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(entityType))
        {
            query = query.Where(a => a.EntityType == entityType);
        }

        if (entityId.HasValue && entityId.Value > 0)
        {
            query = query.Where(a => a.EntityId == entityId.Value);
        }

        int totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.EventTimestampUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => MapAuditToDto(a))
            .ToListAsync(cancellationToken);

        return new PagedResult<FuelCardVoucherAuditLogDto>(items, totalCount, page, pageSize);
    }
}
