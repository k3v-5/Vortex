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
    public async Task<PagedResult<DieselFuelVoucherDto>> GetVouchersAsync(
        string? search,
        string? status,
        string? voucherType,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.ElectronicDieselVouchers
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(v => v.Folio.ToLower().Contains(s) ||
                                     v.OperatorName.ToLower().Contains(s) ||
                                     v.TractorUnitCode.ToLower().Contains(s) ||
                                     (v.WaybillNumber != null && v.WaybillNumber.ToLower().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(v => v.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(voucherType))
        {
            query = query.Where(v => v.VoucherType == voucherType);
        }

        int totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(v => v.VoucherDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => MapVoucherToDto(v))
            .ToListAsync(cancellationToken);

        return new PagedResult<DieselFuelVoucherDto>(items, totalCount, page, pageSize);
    }

    public async Task<Result<DieselFuelVoucherDto>> GetVoucherByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var voucher = await _dbContext.ElectronicDieselVouchers
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (voucher == null)
            return Result<DieselFuelVoucherDto>.Failure("Vale de combustible no encontrado.");

        return Result<DieselFuelVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<DieselFuelVoucherDto>> CreateVoucherAsync(CreateDieselFuelVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createVoucherValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<DieselFuelVoucherDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var policy = _tenantPolicyProvider.GetPolicy<IFuelCardAndDieselVoucherPolicy>(companyId);

        bool hasDiscrepancies = false;
        if (policy.BlockNewVouchersIfUnresolvedDiscrepanciesExist)
        {
            hasDiscrepancies = await _dbContext.FuelDispensationReconciliations
                .AsNoTracking()
                .AnyAsync(r => r.CompanyId == companyId &&
                               (r.ReconciliationStatus == "DISCREPANCIA_VOLUMEN" || r.ReconciliationStatus == "DISCREPANCIA_PRECIO") &&
                               !r.IsDeleted, cancellationToken);
        }

        var folio = $"VDI-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        decimal totalAmount = Math.Round(request.AuthorizedLiters * request.PricePerLiter, 2);

        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = companyId,
            Folio = folio,
            VoucherType = request.VoucherType.Trim().ToUpper(),
            VoucherDateUtc = DateTime.UtcNow,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber?.Trim(),
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName.Trim(),
            TractorUnitCode = request.TractorUnitCode.Trim().ToUpper(),
            ReeferUnitCode = request.ReeferUnitCode?.Trim().ToUpper(),
            FuelType = request.FuelType.Trim().ToUpper(),
            AuthorizedLiters = request.AuthorizedLiters,
            DispatchedLiters = 0m,
            PricePerLiter = request.PricePerLiter,
            TotalAmount = totalAmount,
            CurrentOdometerKm = request.CurrentOdometerKm,
            PreviousOdometerKm = request.PreviousOdometerKm,
            FuelAgreementId = request.FuelAgreementId,
            StationOrVendorName = request.StationOrVendorName?.Trim(),
            StationLocation = request.StationLocation?.Trim(),
            Status = string.IsNullOrWhiteSpace(request.AuthorizationToken) ? "SOLICITADO" : "AUTORIZADO",
            AuthorizationToken = request.AuthorizationToken?.Trim(),
            AuthorizedBy = string.IsNullOrWhiteSpace(request.AuthorizationToken) ? null : "DIRECTOR_OPERACIONES",
            AuthorizedAtUtc = string.IsNullOrWhiteSpace(request.AuthorizationToken) ? null : DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA"
        };

        var policyResult = policy.ValidateFuelVoucher(voucher, hasDiscrepancies);
        if (!policyResult.IsAllowed)
            return Result<DieselFuelVoucherDto>.Failure(policyResult.Message);

        voucher.EstimatedYieldKmPerLiter = policyResult.EstimatedYieldKmPerLiter;
        voucher.SecurityVerificationDigest = policyResult.SecurityDigest;

        _dbContext.ElectronicDieselVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("DIESEL_VOUCHER", voucher.Id, voucher.Folio, "CREADO",
            JsonSerializer.Serialize(new { voucher.OperatorName, voucher.TractorUnitCode, voucher.AuthorizedLiters, voucher.EstimatedYieldKmPerLiter }),
            voucher.SecurityVerificationDigest, cancellationToken);

        return Result<DieselFuelVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<DieselFuelVoucherDto>> AuthorizeVoucherAsync(int id, AuthorizeDieselFuelVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var voucher = await _dbContext.ElectronicDieselVouchers
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (voucher == null)
            return Result<DieselFuelVoucherDto>.Failure("Vale de combustible no encontrado.");

        if (voucher.Status != "SOLICITADO")
            return Result<DieselFuelVoucherDto>.Failure($"No se puede autorizar un vale en estatus {voucher.Status}.");

        voucher.Status = "AUTORIZADO";
        voucher.AuthorizationToken = string.IsNullOrWhiteSpace(request.AuthorizationToken)
            ? $"AUTH-{Guid.NewGuid().ToString("N")[..8].ToUpper()}"
            : request.AuthorizationToken.Trim();
        voucher.AuthorizedBy = "COORDINADOR_COMBUSTIBLE";
        voucher.AuthorizedAtUtc = DateTime.UtcNow;
        voucher.UpdatedAtUtc = DateTime.UtcNow;
        voucher.UpdatedBy = "SISTEMA";

        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("DIESEL_VOUCHER", voucher.Id, voucher.Folio, "AUTORIZADO",
            JsonSerializer.Serialize(new { voucher.AuthorizationToken, request.Notes }),
            voucher.SecurityVerificationDigest, cancellationToken);

        return Result<DieselFuelVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<DieselFuelVoucherDto>> DispatchVoucherAsync(int id, DispatchDieselFuelVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var voucher = await _dbContext.ElectronicDieselVouchers
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (voucher == null)
            return Result<DieselFuelVoucherDto>.Failure("Vale de combustible no encontrado.");

        if (voucher.Status != "AUTORIZADO" && voucher.Status != "SOLICITADO")
            return Result<DieselFuelVoucherDto>.Failure($"El vale no se encuentra en condiciones de despacho (Estatus actual: {voucher.Status}).");

        voucher.DispatchedLiters = request.DispatchedLiters > 0 ? request.DispatchedLiters : voucher.AuthorizedLiters;
        if (request.PricePerLiter > 0)
            voucher.PricePerLiter = request.PricePerLiter;

        voucher.TotalAmount = Math.Round(voucher.DispatchedLiters * voucher.PricePerLiter, 2);
        voucher.DispatchedAtUtc = DateTime.UtcNow;
        voucher.DispatchedBy = "DESPACHADOR_PATIO";
        voucher.Status = "DESPACHADO";
        if (!string.IsNullOrWhiteSpace(request.StationOrVendorName))
            voucher.StationOrVendorName = request.StationOrVendorName.Trim();
        if (!string.IsNullOrWhiteSpace(request.StationLocation))
            voucher.StationLocation = request.StationLocation.Trim();

        voucher.UpdatedAtUtc = DateTime.UtcNow;
        voucher.UpdatedBy = "SISTEMA";

        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("DIESEL_VOUCHER", voucher.Id, voucher.Folio, "DESPACHADO",
            JsonSerializer.Serialize(new { voucher.DispatchedLiters, voucher.PricePerLiter, voucher.TotalAmount, voucher.StationOrVendorName }),
            voucher.SecurityVerificationDigest, cancellationToken);

        return Result<DieselFuelVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<DieselFuelVoucherDto>> VoidVoucherAsync(int id, VoidDieselFuelVoucherRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var voucher = await _dbContext.ElectronicDieselVouchers
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (voucher == null)
            return Result<DieselFuelVoucherDto>.Failure("Vale de combustible no encontrado.");

        if (voucher.Status == "CONCILIADO")
            return Result<DieselFuelVoucherDto>.Failure("No se puede cancelar un vale que ya ha sido conciliado contablemente.");

        voucher.Status = "CANCELADO";
        voucher.VoidReason = request.VoidReason.Trim();
        voucher.UpdatedAtUtc = DateTime.UtcNow;
        voucher.UpdatedBy = "SISTEMA";

        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("DIESEL_VOUCHER", voucher.Id, voucher.Folio, "CANCELADO",
            JsonSerializer.Serialize(new { request.VoidReason }),
            voucher.SecurityVerificationDigest, cancellationToken);

        return Result<DieselFuelVoucherDto>.Success(MapVoucherToDto(voucher));
    }
}
