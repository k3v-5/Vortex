using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CustomerAgreementService
{
    public async Task<Result<List<AgreementRouteTariffDto>>> GetRouteTariffsAsync(int? agreementId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.AgreementRouteTariffs
                .Where(t => t.CompanyId == CurrentCompanyId && !t.IsDeleted);

            if (agreementId.HasValue && agreementId.Value > 0)
            {
                query = query.Where(t => t.AgreementId == agreementId.Value);
            }

            var list = await query.OrderBy(t => t.RouteCode).ToListAsync(ct);
            var dtos = list.Select(t =>
            {
                var profit = t.BaseFreightRate - t.DirectOperatingCostMxn;
                var margin = t.BaseFreightRate > 0 ? Math.Round((profit / t.BaseFreightRate) * 100m, 2) : 0m;

                return new AgreementRouteTariffDto(
                    Id: t.Id,
                    CompanyId: t.CompanyId,
                    AgreementId: t.AgreementId,
                    RouteCode: t.RouteCode,
                    OriginName: t.OriginName,
                    DestinationName: t.DestinationName,
                    DistanceKm: t.DistanceKm,
                    BaseFreightRate: t.BaseFreightRate,
                    FuelSurchargePercentage: t.FuelSurchargePercentage,
                    EmptyReturnPercentage: t.EmptyReturnPercentage,
                    TollIncludedAmount: t.TollIncludedAmount,
                    ManiobrasAmount: t.ManiobrasAmount,
                    DirectOperatingCostMxn: t.DirectOperatingCostMxn,
                    EquipmentCategory: t.EquipmentCategory,
                    Currency: t.Currency,
                    Status: t.Status,
                    CalculatedProfitMxn: profit,
                    CalculatedMarginPercent: margin,
                    CreatedAtUtc: t.CreatedAtUtc
                );
            }).ToList();

            return Result<List<AgreementRouteTariffDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar tarifas de ruta");
            return Result<List<AgreementRouteTariffDto>>.Failure($"Error al consultar tarifas de ruta: {ex.Message}");
        }
    }

    public async Task<Result<AgreementRouteTariffDto>> CreateRouteTariffAsync(CreateAgreementRouteTariffDto dto, string username, CancellationToken ct = default)
    {
        var valResult = await _createRouteTariffValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<AgreementRouteTariffDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var agreement = await _context.CustomerCommercialAgreements
                .FirstOrDefaultAsync(a => a.CompanyId == CurrentCompanyId && a.Id == dto.AgreementId && !a.IsDeleted, ct);

            if (agreement == null)
                return Result<AgreementRouteTariffDto>.Failure($"Convenio comercial {dto.AgreementId} no existe.");

            var (isValid, margin, msg) = Policy.ValidateTariffMargin(dto.BaseFreightRate, dto.DirectOperatingCostMxn);
            if (!isValid)
            {
                return Result<AgreementRouteTariffDto>.Failure($"Rechazo por Política Comercial: {msg}");
            }

            var entity = new AgreementRouteTariff
            {
                CompanyId = CurrentCompanyId,
                AgreementId = dto.AgreementId,
                RouteCode = dto.RouteCode.Trim().ToUpperInvariant(),
                OriginName = dto.OriginName.Trim(),
                DestinationName = dto.DestinationName.Trim(),
                DistanceKm = dto.DistanceKm,
                BaseFreightRate = dto.BaseFreightRate,
                FuelSurchargePercentage = dto.FuelSurchargePercentage,
                EmptyReturnPercentage = dto.EmptyReturnPercentage,
                TollIncludedAmount = dto.TollIncludedAmount,
                ManiobrasAmount = dto.ManiobrasAmount,
                DirectOperatingCostMxn = dto.DirectOperatingCostMxn,
                EquipmentCategory = dto.EquipmentCategory,
                Currency = dto.Currency,
                Status = "VIGENTE",
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.AgreementRouteTariffs.Add(entity);
            await _context.SaveChangesAsync(ct);

            var profit = entity.BaseFreightRate - entity.DirectOperatingCostMxn;
            var resultDto = new AgreementRouteTariffDto(
                Id: entity.Id,
                CompanyId: entity.CompanyId,
                AgreementId: entity.AgreementId,
                RouteCode: entity.RouteCode,
                OriginName: entity.OriginName,
                DestinationName: entity.DestinationName,
                DistanceKm: entity.DistanceKm,
                BaseFreightRate: entity.BaseFreightRate,
                FuelSurchargePercentage: entity.FuelSurchargePercentage,
                EmptyReturnPercentage: entity.EmptyReturnPercentage,
                TollIncludedAmount: entity.TollIncludedAmount,
                ManiobrasAmount: entity.ManiobrasAmount,
                DirectOperatingCostMxn: entity.DirectOperatingCostMxn,
                EquipmentCategory: entity.EquipmentCategory,
                Currency: entity.Currency,
                Status: entity.Status,
                CalculatedProfitMxn: profit,
                CalculatedMarginPercent: margin,
                CreatedAtUtc: entity.CreatedAtUtc
            );

            return Result<AgreementRouteTariffDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear tarifa de ruta para convenio {AgreementId}", dto.AgreementId);
            return Result<AgreementRouteTariffDto>.Failure($"Error al agregar tarifa de ruta: {ex.Message}");
        }
    }

    public async Task<Result<List<DifferentialRateTariffDto>>> GetDifferentialRateTariffsAsync(int? agreementId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _context.DifferentialRateTariffs
                .Where(d => d.CompanyId == CurrentCompanyId && !d.IsDeleted);

            if (agreementId.HasValue && agreementId.Value > 0)
            {
                query = query.Where(d => d.AgreementId == agreementId.Value);
            }

            var list = await query.OrderBy(d => d.MinWeightTons).ToListAsync(ct);
            var dtos = list.Select(d => new DifferentialRateTariffDto(
                Id: d.Id,
                CompanyId: d.CompanyId,
                AgreementId: d.AgreementId,
                RouteTariffId: d.RouteTariffId,
                MinWeightTons: d.MinWeightTons,
                MaxWeightTons: d.MaxWeightTons,
                DifferentialRatePerKm: d.DifferentialRatePerKm,
                BaseFeeMxn: d.BaseFeeMxn,
                Currency: d.Currency,
                ActiveFromDate: d.ActiveFromDate,
                ActiveToDate: d.ActiveToDate,
                IsActive: d.IsActive,
                CreatedAtUtc: d.CreatedAtUtc
            )).ToList();

            return Result<List<DifferentialRateTariffDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar tarifas diferenciales");
            return Result<List<DifferentialRateTariffDto>>.Failure($"Error al consultar diferenciales: {ex.Message}");
        }
    }

    public async Task<Result<DifferentialRateTariffDto>> CreateDifferentialRateTariffAsync(CreateDifferentialRateTariffDto dto, string username, CancellationToken ct = default)
    {
        var valResult = await _createDifferentialValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
        {
            return Result<DifferentialRateTariffDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var entity = new DifferentialRateTariff
            {
                CompanyId = CurrentCompanyId,
                AgreementId = dto.AgreementId,
                RouteTariffId = dto.RouteTariffId,
                MinWeightTons = dto.MinWeightTons,
                MaxWeightTons = dto.MaxWeightTons,
                DifferentialRatePerKm = dto.DifferentialRatePerKm,
                BaseFeeMxn = dto.BaseFeeMxn,
                Currency = dto.Currency,
                ActiveFromDate = dto.ActiveFromDate,
                ActiveToDate = dto.ActiveToDate,
                IsActive = true,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.DifferentialRateTariffs.Add(entity);
            await _context.SaveChangesAsync(ct);

            var resultDto = new DifferentialRateTariffDto(
                Id: entity.Id,
                CompanyId: entity.CompanyId,
                AgreementId: entity.AgreementId,
                RouteTariffId: entity.RouteTariffId,
                MinWeightTons: entity.MinWeightTons,
                MaxWeightTons: entity.MaxWeightTons,
                DifferentialRatePerKm: entity.DifferentialRatePerKm,
                BaseFeeMxn: entity.BaseFeeMxn,
                Currency: entity.Currency,
                ActiveFromDate: entity.ActiveFromDate,
                ActiveToDate: entity.ActiveToDate,
                IsActive: entity.IsActive,
                CreatedAtUtc: entity.CreatedAtUtc
            );

            return Result<DifferentialRateTariffDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear tarifa diferencial");
            return Result<DifferentialRateTariffDto>.Failure($"Error al crear tarifa diferencial: {ex.Message}");
        }
    }
}
