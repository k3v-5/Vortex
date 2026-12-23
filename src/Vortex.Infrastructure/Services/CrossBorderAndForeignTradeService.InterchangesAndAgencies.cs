using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using Vortex.Application.Features.CrossBorderAndForeignTrade.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CrossBorderAndForeignTradeService
{
    public async Task<Result<CrossBorderCarrierInterchangeDto>> CreateCarrierInterchangeAsync(CreateCarrierInterchangeRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(request.CompanyId);
            var validation = policy.ValidateCarrierInterchange(request.EquipmentNumber, request.EquipmentType, request.EquipmentOwnerCarrier, request.CompanyId);
            if (!validation.IsValid)
            {
                return Result<CrossBorderCarrierInterchangeDto>.Failure(validation.Reason);
            }

            var entity = new CrossBorderCarrierInterchange
            {
                CompanyId = request.CompanyId,
                InterchangeFolio = request.InterchangeFolio.Trim(),
                EquipmentNumber = request.EquipmentNumber.Trim(),
                EquipmentType = request.EquipmentType.Trim().ToUpperInvariant(),
                EquipmentOwnerCarrier = request.EquipmentOwnerCarrier.Trim(),
                UsCarrierDot = request.UsCarrierDot?.Trim() ?? string.Empty,
                UsCarrierMc = request.UsCarrierMc?.Trim() ?? string.Empty,
                UsCarrierScac = request.UsCarrierScac?.Trim() ?? string.Empty,
                InterchangeType = request.InterchangeType.Trim().ToUpperInvariant(),
                BridgePortOfEntry = request.BridgePortOfEntry.Trim(),
                InspectionDateTimeUtc = DateTime.UtcNow,
                CtpatInspectionPassed = request.CtpatInspectionPassed,
                DamageCount = 0,
                DamageDescription = string.Empty,
                SecuritySeal1 = request.SecuritySeal1?.Trim() ?? string.Empty,
                SecuritySeal2 = request.SecuritySeal2?.Trim() ?? string.Empty,
                Status = "OPEN",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            _dbContext.CrossBorderCarrierInterchanges.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CrossBorderCarrierInterchangeDto>.Success(MapInterchangeToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar boleta de intercambio de equipo");
            return Result<CrossBorderCarrierInterchangeDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<CrossBorderCarrierInterchangeDto>> CreateInterchangeDamageAsync(RecordInterchangeDamageRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.CrossBorderCarrierInterchanges
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId, ct);

            if (entity == null)
            {
                return Result<CrossBorderCarrierInterchangeDto>.Failure("Boleta de intercambio no encontrada.");
            }

            entity.DamageCount = request.DamageCount;
            entity.DamageDescription = request.DamageDescription?.Trim() ?? string.Empty;
            entity.Status = request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<CrossBorderCarrierInterchangeDto>.Success(MapInterchangeToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar daños de intercambio");
            return Result<CrossBorderCarrierInterchangeDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CrossBorderCarrierInterchangeDto>>> GetCarrierInterchangesAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.CrossBorderCarrierInterchanges
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string term = filter.Trim().ToLowerInvariant();
                query = query.Where(c => c.InterchangeFolio.ToLower().Contains(term)
                    || c.EquipmentNumber.ToLower().Contains(term)
                    || c.EquipmentOwnerCarrier.ToLower().Contains(term)
                    || c.BridgePortOfEntry.ToLower().Contains(term));
            }

            var list = await query.OrderByDescending(c => c.InspectionDateTimeUtc).ToListAsync(ct);
            return Result<IReadOnlyList<CrossBorderCarrierInterchangeDto>>.Success(list.Select(MapInterchangeToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar boletas de intercambio");
            return Result<IReadOnlyList<CrossBorderCarrierInterchangeDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<CustomsBrokerAgencyRecordDto>> CreateCustomsBrokerAgencyAsync(CreateCustomsBrokerAgencyRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = new CustomsBrokerAgencyRecord
            {
                CompanyId = request.CompanyId,
                AgencyCode = request.AgencyCode.Trim().ToUpperInvariant(),
                AgencyTradeName = request.AgencyTradeName.Trim(),
                LegalName = request.LegalName.Trim(),
                TaxId = request.TaxId.Trim().ToUpperInvariant(),
                PatentNumber = request.PatentNumber.Trim(),
                PrincipalBrokerName = request.PrincipalBrokerName.Trim(),
                BorderCrossingPort = request.BorderCrossingPort.Trim(),
                ContactEmail = request.ContactEmail?.Trim() ?? string.Empty,
                ContactPhone = request.ContactPhone?.Trim() ?? string.Empty,
                CreditDays = request.CreditDays > 0 ? request.CreditDays : 30,
                CreditLimitUsd = request.CreditLimitUsd,
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            _dbContext.CustomsBrokerAgencyRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CustomsBrokerAgencyRecordDto>.Success(MapAgencyToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar agencia aduanal");
            return Result<CustomsBrokerAgencyRecordDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CustomsBrokerAgencyRecordDto>>> GetCustomsBrokerAgenciesAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.CustomsBrokerAgencyRecords
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string term = filter.Trim().ToLowerInvariant();
                query = query.Where(c => c.AgencyCode.ToLower().Contains(term)
                    || c.AgencyTradeName.ToLower().Contains(term)
                    || c.PatentNumber.ToLower().Contains(term)
                    || c.PrincipalBrokerName.ToLower().Contains(term));
            }

            var list = await query.OrderBy(c => c.AgencyTradeName).ToListAsync(ct);
            return Result<IReadOnlyList<CustomsBrokerAgencyRecordDto>>.Success(list.Select(MapAgencyToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar agencias aduanales");
            return Result<IReadOnlyList<CustomsBrokerAgencyRecordDto>>.Failure($"Error: {ex.Message}");
        }
    }

    private static CrossBorderCarrierInterchangeDto MapInterchangeToDto(CrossBorderCarrierInterchange e) => new(
        e.Id, e.CompanyId, e.InterchangeFolio, e.EquipmentNumber, e.EquipmentType,
        e.EquipmentOwnerCarrier, e.UsCarrierDot, e.UsCarrierMc, e.UsCarrierScac,
        e.InterchangeType, e.BridgePortOfEntry, e.InspectionDateTimeUtc, e.CtpatInspectionPassed,
        e.DamageCount, e.DamageDescription, e.SecuritySeal1, e.SecuritySeal2, e.Status, e.CreatedAtUtc
    );

    private static CustomsBrokerAgencyRecordDto MapAgencyToDto(CustomsBrokerAgencyRecord e) => new(
        e.Id, e.CompanyId, e.AgencyCode, e.AgencyTradeName, e.LegalName, e.TaxId,
        e.PatentNumber, e.PrincipalBrokerName, e.BorderCrossingPort, e.ContactEmail,
        e.ContactPhone, e.CreditDays, e.CreditLimitUsd, e.Status, e.CreatedAtUtc
    );
}
