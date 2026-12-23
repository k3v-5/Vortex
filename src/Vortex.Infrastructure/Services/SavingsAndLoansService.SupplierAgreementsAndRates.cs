using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    #region Convenios de Proveedores

    public async Task<Result<List<SupplierCommercialAgreementDto>>> GetSupplierAgreementsAsync(
        int companyId,
        string? category = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SupplierCommercialAgreements
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(category) && category != "ALL")
                query = query.Where(a => a.Category == category.Trim().ToUpperInvariant());

            var list = await query
                .OrderBy(a => a.SupplierName)
                .Select(a => new SupplierCommercialAgreementDto(
                    a.Id,
                    a.CompanyId,
                    a.AgreementCode,
                    a.SupplierId,
                    a.SupplierName,
                    a.StartDate,
                    a.EndDate,
                    a.Currency,
                    a.ExchangeRate,
                    a.DiscountPercent,
                    a.CreditDays,
                    a.Category,
                    a.Status,
                    a.Notes))
                .ToListAsync(ct);

            return Result<List<SupplierCommercialAgreementDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios de proveedores en empresa {CompanyId}", companyId);
            return Result<List<SupplierCommercialAgreementDto>>.Failure($"Error al consultar convenios de proveedores: {ex.Message}");
        }
    }

    public async Task<Result<SupplierCommercialAgreementDto>> CreateOrUpdateSupplierAgreementAsync(
        CreateOrUpdateSupplierAgreementRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            SupplierCommercialAgreement? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.SupplierCommercialAgreements
                    .FirstOrDefaultAsync(a => a.Id == request.Id.Value && a.CompanyId == companyId && !a.IsDeleted, ct);

                if (entity == null)
                    return Result<SupplierCommercialAgreementDto>.Failure("El convenio especificado no existe.");

                entity.AgreementCode = request.AgreementCode.Trim().ToUpperInvariant();
                entity.SupplierId = request.SupplierId;
                entity.SupplierName = request.SupplierName.Trim();
                entity.StartDate = request.StartDate;
                entity.EndDate = request.EndDate;
                entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
                entity.ExchangeRate = request.ExchangeRate <= 0m ? 1.0m : request.ExchangeRate;
                entity.DiscountPercent = request.DiscountPercent;
                entity.CreditDays = request.CreditDays;
                entity.Category = request.Category.Trim().ToUpperInvariant();
                entity.Status = request.Status.Trim().ToUpperInvariant();
                entity.Notes = request.Notes?.Trim();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new SupplierCommercialAgreement
                {
                    CompanyId = companyId,
                    AgreementCode = request.AgreementCode.Trim().ToUpperInvariant(),
                    SupplierId = request.SupplierId,
                    SupplierName = request.SupplierName.Trim(),
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                    ExchangeRate = request.ExchangeRate <= 0m ? 1.0m : request.ExchangeRate,
                    DiscountPercent = request.DiscountPercent,
                    CreditDays = request.CreditDays,
                    Category = request.Category.Trim().ToUpperInvariant(),
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                    Notes = request.Notes?.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.SupplierCommercialAgreements.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplierCommercialAgreementDto(
                entity.Id,
                entity.CompanyId,
                entity.AgreementCode,
                entity.SupplierId,
                entity.SupplierName,
                entity.StartDate,
                entity.EndDate,
                entity.Currency,
                entity.ExchangeRate,
                entity.DiscountPercent,
                entity.CreditDays,
                entity.Category,
                entity.Status,
                entity.Notes);

            return Result<SupplierCommercialAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar convenio con proveedor en empresa {CompanyId}", companyId);
            return Result<SupplierCommercialAgreementDto>.Failure($"Error al guardar convenio: {ex.Message}");
        }
    }

    #endregion

    #region Tarifas por Categoría Vehicular

    public async Task<Result<List<AgreementVehicleRateDto>>> GetVehicleRatesAsync(
        int companyId,
        int agreementId,
        CancellationToken ct = default)
    {
        try
        {
            var rates = await _dbContext.AgreementVehicleRates
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && r.AgreementId == agreementId && !r.IsDeleted)
                .OrderBy(r => r.VehicleCategoryName)
                .Select(r => new AgreementVehicleRateDto(
                    r.Id,
                    r.CompanyId,
                    r.AgreementId,
                    r.VehicleCategoryCode,
                    r.VehicleCategoryName,
                    r.AgreedRate,
                    r.OvertimeRatePerHour,
                    r.ManeuverCost,
                    r.Status))
                .ToListAsync(ct);

            return Result<List<AgreementVehicleRateDto>>.Success(rates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tarifas por categoría vehicular en empresa {CompanyId}", companyId);
            return Result<List<AgreementVehicleRateDto>>.Failure($"Error al consultar tarifas vehiculares: {ex.Message}");
        }
    }

    public async Task<Result<AgreementVehicleRateDto>> UpdateVehicleRateAsync(
        CreateOrUpdateVehicleRateRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            AgreementVehicleRate? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.AgreementVehicleRates
                    .FirstOrDefaultAsync(r => r.Id == request.Id.Value && r.CompanyId == companyId && !r.IsDeleted, ct);

                if (entity == null)
                    return Result<AgreementVehicleRateDto>.Failure("La tarifa especificada no existe.");

                entity.VehicleCategoryCode = request.VehicleCategoryCode.Trim().ToUpperInvariant();
                entity.VehicleCategoryName = request.VehicleCategoryName.Trim();
                entity.AgreedRate = request.AgreedRate;
                entity.OvertimeRatePerHour = request.OvertimeRatePerHour;
                entity.ManeuverCost = request.ManeuverCost;
                entity.Status = request.Status.Trim().ToUpperInvariant();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new AgreementVehicleRate
                {
                    CompanyId = companyId,
                    AgreementId = request.AgreementId,
                    VehicleCategoryCode = request.VehicleCategoryCode.Trim().ToUpperInvariant(),
                    VehicleCategoryName = request.VehicleCategoryName.Trim(),
                    AgreedRate = request.AgreedRate,
                    OvertimeRatePerHour = request.OvertimeRatePerHour,
                    ManeuverCost = request.ManeuverCost,
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.AgreementVehicleRates.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new AgreementVehicleRateDto(
                entity.Id,
                entity.CompanyId,
                entity.AgreementId,
                entity.VehicleCategoryCode,
                entity.VehicleCategoryName,
                entity.AgreedRate,
                entity.OvertimeRatePerHour,
                entity.ManeuverCost,
                entity.Status);

            return Result<AgreementVehicleRateDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar tarifa vehicular de convenio en empresa {CompanyId}", companyId);
            return Result<AgreementVehicleRateDto>.Failure($"Error al guardar tarifa vehicular: {ex.Message}");
        }
    }

    #endregion
}
