using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<ReeferThermographInventorySummaryLegacyDto>> QueryReeferThermographInventoryLegacyAsync(
        int companyId,
        string? brand = null,
        string? operationalStatus = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReeferThermographInventorySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ReeferThermographInventoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(brand) && !string.Equals(brand, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Brand == brand.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(operationalStatus) && !string.Equals(operationalStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.OperationalStatus == operationalStatus.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.EquipmentCode.Contains(term) ||
                x.SerialNumber.Contains(term) ||
                x.AssignedTrailerEconomicNumber.Contains(term));
        }

        var rows = await query.OrderBy(x => x.EquipmentCode).ToListAsync(ct);
        var items = rows.Select(MapReeferDto).ToList();

        return Result<ReeferThermographInventorySummaryLegacyDto>.Success(new ReeferThermographInventorySummaryLegacyDto(
            items.Count,
            items.Count(i => i.OperationalStatus == "OPERATIVO"),
            items.Count(i => !string.IsNullOrWhiteSpace(i.AssignedTrailerEconomicNumber)),
            items.Sum(i => i.EngineHoursAccumulated),
            items));
    }

    public async Task<Result<ReeferThermographInventoryLegacyDto>> UpsertReeferThermographInventoryLegacyAsync(
        UpsertReeferThermographInventoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertReeferThermographInventoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ReeferThermographInventoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        ReeferThermographInventoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ReeferThermographInventoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<ReeferThermographInventoryLegacyDto>.Failure($"Termógrafo #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new ReeferThermographInventoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.ReeferThermographInventoryRecords.Add(entity);
        }

        entity.EquipmentCode = request.EquipmentCode.Trim().ToUpperInvariant();
        entity.SerialNumber = request.SerialNumber.Trim().ToUpperInvariant();
        entity.Brand = request.Brand.Trim().ToUpperInvariant();
        entity.Model = request.Model.Trim();
        entity.AssignedTrailerEconomicNumber = request.AssignedTrailerEconomicNumber.Trim().ToUpperInvariant();
        entity.SupportedZonesCount = request.SupportedZonesCount;
        entity.EngineHoursAccumulated = request.EngineHoursAccumulated;
        entity.AuxiliaryTankCapacityLiters = request.AuxiliaryTankCapacityLiters;
        entity.OperationalStatus = string.IsNullOrWhiteSpace(request.OperationalStatus) ? "OPERATIVO" : request.OperationalStatus.Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<ReeferThermographInventoryLegacyDto>.Success(MapReeferDto(entity));
    }

    private static ReeferThermographInventoryLegacyDto MapReeferDto(ReeferThermographInventoryRecord x) => new(
        x.Id, x.CompanyId, x.EquipmentCode, x.SerialNumber, x.Brand, x.Model,
        x.AssignedTrailerEconomicNumber, x.SupportedZonesCount, x.EngineHoursAccumulated,
        x.AuxiliaryTankCapacityLiters, x.OperationalStatus);
}
