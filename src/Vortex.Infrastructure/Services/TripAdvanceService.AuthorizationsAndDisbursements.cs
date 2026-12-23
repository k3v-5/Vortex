using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<TripAdvanceRequestDto>> AuthorizeAdvanceRequestAsync(
        int id, int companyId, AuthorizeTripAdvanceRequestDto dto, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripAdvanceRequests
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (entity == null)
                return Result<TripAdvanceRequestDto>.Failure($"No se encontró la solicitud de anticipo con ID {id}.");

            if (entity.Status != "SOLICITADO" && entity.Status != "AUTORIZACION_PARCIAL")
                return Result<TripAdvanceRequestDto>.Failure($"La solicitud {entity.AdvanceFolio} no puede ser autorizada en estatus '{entity.Status}'.");

            if (entity.RequiresDualAuthorization)
            {
                if (string.IsNullOrEmpty(entity.FirstAuthorizedBy))
                {
                    entity.FirstAuthorizedBy = dto.AuthorizedBy;
                    entity.FirstAuthorizedAtUtc = DateTime.UtcNow;
                    entity.Status = "AUTORIZACION_PARCIAL";
                }
                else
                {
                    entity.SecondAuthorizedBy = dto.AuthorizedBy;
                    entity.SecondAuthorizedAtUtc = DateTime.UtcNow;
                    entity.TotalAuthorizedAmount = dto.AuthorizedAmount > 0 ? dto.AuthorizedAmount : entity.TotalRequestedAmount;
                    entity.Status = "AUTORIZADO";
                }
            }
            else
            {
                entity.FirstAuthorizedBy = dto.AuthorizedBy;
                entity.FirstAuthorizedAtUtc = DateTime.UtcNow;
                entity.TotalAuthorizedAmount = dto.AuthorizedAmount > 0 ? dto.AuthorizedAmount : entity.TotalRequestedAmount;
                entity.Status = "AUTORIZADO";
            }

            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = dto.AuthorizedBy;
            if (!string.IsNullOrWhiteSpace(dto.Comments))
            {
                entity.Observations = string.IsNullOrEmpty(entity.Observations)
                    ? dto.Comments
                    : $"{entity.Observations} | Auth: {dto.Comments}";
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<TripAdvanceRequestDto>.Success(MapToRequestDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar anticipo {Id}", id);
            return Result<TripAdvanceRequestDto>.Failure($"Error al autorizar anticipo: {ex.Message}");
        }
    }

    public async Task<Result<ElectronicDisbursementDto>> DisburseAdvanceAsync(
        int companyId, RegisterElectronicDisbursementDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITripAdvancePolicy>(companyId);

            if (dto.DisbursementMethod.Equals("EFECTIVO_CAJA", StringComparison.OrdinalIgnoreCase) && !policy.AllowCashDisbursement)
            {
                return Result<ElectronicDisbursementDto>.Failure("La política multi-tenant prohíbe desembolsos en efectivo. Debe utilizarse monedero electrónico o transferencia bancaria SPEI.");
            }

            var advance = await _dbContext.TripAdvanceRequests
                .FirstOrDefaultAsync(a => a.Id == dto.TripAdvanceRequestId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (advance == null)
                return Result<ElectronicDisbursementDto>.Failure($"No se encontró el anticipo con ID {dto.TripAdvanceRequestId}.");

            if (advance.Status != "AUTORIZADO" && advance.Status != "DISPERSADO_PAGADO")
                return Result<ElectronicDisbursementDto>.Failure($"El anticipo {advance.AdvanceFolio} debe estar en estatus 'AUTORIZADO' para dispersar fondos.");

            var count = await _dbContext.ElectronicDisbursements.CountAsync(d => d.CompanyId == companyId, ct);
            var folio = $"DISP-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            var disbursement = new ElectronicDisbursementRecord
            {
                CompanyId = companyId,
                TripAdvanceRequestId = dto.TripAdvanceRequestId,
                DisbursementFolio = folio,
                DisbursementMethod = dto.DisbursementMethod,
                ProviderOrBankName = dto.ProviderOrBankName,
                RecipientClabeOrCard = dto.RecipientClabeOrCard,
                DisbursedAmount = dto.DisbursedAmount,
                Currency = dto.Currency,
                TransactionTrackingFolio = dto.TransactionTrackingFolio ?? $"SPEI-{Guid.NewGuid().ToString("N")[..12].ToUpper()}",
                DisbursedAtUtc = DateTime.UtcNow,
                DisbursedBy = dto.DisbursedBy,
                DisbursementStatus = "APLICADO_EXITOSO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.DisbursedBy
            };

            _dbContext.ElectronicDisbursements.Add(disbursement);

            advance.TotalDisbursedAmount += dto.DisbursedAmount;
            advance.BalanceDifferenceAmount = advance.TotalDisbursedAmount - advance.TotalVouchedAmount;
            advance.Status = "DISPERSADO_PAGADO";
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = dto.DisbursedBy;

            await _dbContext.SaveChangesAsync(ct);

            var resultDto = new ElectronicDisbursementDto(
                disbursement.Id,
                disbursement.CompanyId,
                disbursement.TripAdvanceRequestId,
                disbursement.DisbursementFolio,
                disbursement.DisbursementMethod,
                disbursement.ProviderOrBankName,
                disbursement.RecipientClabeOrCard,
                disbursement.DisbursedAmount,
                disbursement.Currency,
                disbursement.TransactionTrackingFolio,
                disbursement.DisbursedAtUtc,
                disbursement.DisbursedBy,
                disbursement.DisbursementStatus
            );

            return Result<ElectronicDisbursementDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dispersar anticipo {TripAdvanceRequestId}", dto.TripAdvanceRequestId);
            return Result<ElectronicDisbursementDto>.Failure($"Error al dispersar anticipo: {ex.Message}");
        }
    }

    public async Task<Result<PagedResult<TripAdvancePresetRateDto>>> GetPresetRatesAsync(
        int companyId, string? vehicleConfig, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TripAdvancePresetRates
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(vehicleConfig))
            {
                query = query.Where(r => r.VehicleConfiguration == vehicleConfig);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderBy(r => r.PresetCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => MapToPresetRateDto(r))
                .ToListAsync(ct);

            return Result<PagedResult<TripAdvancePresetRateDto>>.Success(
                new PagedResult<TripAdvancePresetRateDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tarifas sugeridas para empresa {CompanyId}", companyId);
            return Result<PagedResult<TripAdvancePresetRateDto>>.Failure($"Error al consultar tarifas: {ex.Message}");
        }
    }

    public async Task<Result<TripAdvancePresetRateDto>> CreatePresetRateAsync(
        int companyId, CreateTripAdvancePresetRateDto dto, string createdBy, CancellationToken ct = default)
    {
        try
        {
            var totalSuggested = dto.SuggestedTollsCash + dto.SuggestedEmergencyFuel + dto.SuggestedMealsAndLodging +
                                 dto.SuggestedManeuversAndScale + dto.SuggestedMiscellaneous;

            var entity = new TripAdvancePresetRate
            {
                CompanyId = companyId,
                PresetCode = dto.PresetCode,
                RouteOrigin = dto.RouteOrigin,
                RouteDestination = dto.RouteDestination,
                VehicleConfiguration = dto.VehicleConfiguration,
                IsLoadedTrip = dto.IsLoadedTrip,
                SuggestedTollsCash = dto.SuggestedTollsCash,
                SuggestedEmergencyFuel = dto.SuggestedEmergencyFuel,
                SuggestedMealsAndLodging = dto.SuggestedMealsAndLodging,
                SuggestedManeuversAndScale = dto.SuggestedManeuversAndScale,
                SuggestedMiscellaneous = dto.SuggestedMiscellaneous,
                TotalSuggestedAmount = totalSuggested,
                Status = "ACTIVO",
                Notes = dto.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            _dbContext.TripAdvancePresetRates.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TripAdvancePresetRateDto>.Success(MapToPresetRateDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar tarifa prestablecida {PresetCode}", dto.PresetCode);
            return Result<TripAdvancePresetRateDto>.Failure($"Error al registrar tarifa: {ex.Message}");
        }
    }
}
