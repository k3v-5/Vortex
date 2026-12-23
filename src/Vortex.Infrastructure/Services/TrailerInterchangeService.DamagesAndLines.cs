using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrailerInterchangeService
{
    public async Task<Result<TrailerDamageRecordDto>> CreateDamageAsync(AddTrailerDamageDto dto, CancellationToken ct = default)
    {
        var valResult = await _addDamageValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
            return Result<TrailerDamageRecordDto>.Failure(string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage)));

        var interchange = await _context.TrailerInterchangeRecords
            .Include(i => i.Damages)
            .FirstOrDefaultAsync(i => i.Id == dto.TrailerInterchangeRecordId && i.CompanyId == dto.CompanyId && !i.IsDeleted, ct);

        if (interchange == null)
            return Result<TrailerDamageRecordDto>.Failure("Intercambio EIR no encontrado.");

        var damage = new TrailerDamageRecord
        {
            CompanyId = dto.CompanyId,
            TrailerInterchangeRecordId = dto.TrailerInterchangeRecordId,
            DamageClassificationId = dto.DamageClassificationId,
            DamageSeverity = dto.DamageSeverity,
            DamageLocation = dto.DamageLocation,
            SpecificComponent = dto.SpecificComponent.Trim(),
            ResponsibleParty = dto.ResponsibleParty,
            EstimatedRepairCostUsd = dto.EstimatedRepairCostUsd,
            RequiresImmediateRepair = dto.RequiresImmediateRepair,
            HasPhotographicEvidence = dto.HasPhotographicEvidence,
            PhotographicEvidenceUrl = dto.PhotographicEvidenceUrl,
            InspectorComments = dto.InspectorComments,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Inspector EIR"
        };

        _context.TrailerDamageRecords.Add(damage);

        interchange.HasPreExistingDamage = true;
        interchange.TotalDamagesCount += 1;
        interchange.TotalEstimatedRepairCostUsd += dto.EstimatedRepairCostUsd;
        interchange.UpdatedAtUtc = DateTime.UtcNow;

        _context.TrailerInterchangeAuditLogs.Add(new TrailerInterchangeAuditLog
        {
            CompanyId = dto.CompanyId,
            InterchangeFolio = interchange.InterchangeFolio,
            Action = "ADD_DAMAGE",
            PerformedBy = "Inspector EIR",
            Details = $"Daño {dto.DamageSeverity} en {dto.DamageLocation} ({dto.SpecificComponent}). Costo est: ${dto.EstimatedRepairCostUsd} USD",
            ChecksumSha256 = interchange.EirDigitalSignatureSha256,
            TimestampUtc = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return Result<TrailerDamageRecordDto>.Success(new TrailerDamageRecordDto(
            damage.Id,
            damage.CompanyId,
            damage.TrailerInterchangeRecordId,
            damage.DamageClassificationId,
            null,
            damage.DamageSeverity,
            damage.DamageLocation,
            damage.SpecificComponent,
            damage.ResponsibleParty,
            damage.EstimatedRepairCostUsd,
            damage.RequiresImmediateRepair,
            damage.HasPhotographicEvidence,
            damage.PhotographicEvidenceUrl,
            damage.InspectorComments,
            damage.CreatedAtUtc
        ));
    }

    public async Task<PagedResult<TrailerDamageRecordDto>> GetDamagesAsync(
        int companyId, int page, int pageSize, int? interchangeId = null, CancellationToken ct = default)
    {
        var query = _context.TrailerDamageRecords
            .Include(d => d.DamageClassification)
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .AsNoTracking();

        if (interchangeId.HasValue && interchangeId.Value > 0)
        {
            query = query.Where(d => d.TrailerInterchangeRecordId == interchangeId.Value);
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(d => d.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new TrailerDamageRecordDto(
                d.Id,
                d.CompanyId,
                d.TrailerInterchangeRecordId,
                d.DamageClassificationId,
                d.DamageClassification != null ? d.DamageClassification.ClassificationName : null,
                d.DamageSeverity,
                d.DamageLocation,
                d.SpecificComponent,
                d.ResponsibleParty,
                d.EstimatedRepairCostUsd,
                d.RequiresImmediateRepair,
                d.HasPhotographicEvidence,
                d.PhotographicEvidenceUrl,
                d.InspectorComments,
                d.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<TrailerDamageRecordDto>.Create(items, page, pageSize, total);
    }

    public async Task<PagedResult<TrailerLineOwnerDto>> GetTrailerLinesAsync(
        int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.TrailerLineOwners
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .AsNoTracking();

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(l => l.LineName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new TrailerLineOwnerDto(
                l.Id,
                l.CompanyId,
                l.LineCode,
                l.LineName,
                l.ScacCode,
                l.Country,
                l.ContactEmail,
                l.ContactPhone,
                l.FreeDaysAllowed,
                l.DefaultDailyPerDiemUsd,
                l.IsActive,
                l.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<TrailerLineOwnerDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<TrailerLineOwnerDto>> CreateTrailerLineAsync(CreateTrailerLineOwnerDto dto, CancellationToken ct = default)
    {
        var valResult = await _createLineValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
            return Result<TrailerLineOwnerDto>.Failure(string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage)));

        var exists = await _context.TrailerLineOwners
            .AnyAsync(l => l.CompanyId == dto.CompanyId && l.LineCode == dto.LineCode.Trim().ToUpperInvariant() && !l.IsDeleted, ct);

        if (exists)
            return Result<TrailerLineOwnerDto>.Failure($"Ya existe una línea con el código '{dto.LineCode}'.");

        var line = new TrailerLineOwner
        {
            CompanyId = dto.CompanyId,
            LineCode = dto.LineCode.Trim().ToUpperInvariant(),
            LineName = dto.LineName.Trim(),
            ScacCode = dto.ScacCode.Trim().ToUpperInvariant(),
            Country = dto.Country.Trim().ToUpperInvariant(),
            ContactEmail = dto.ContactEmail?.Trim(),
            ContactPhone = dto.ContactPhone?.Trim(),
            FreeDaysAllowed = dto.FreeDaysAllowed,
            DefaultDailyPerDiemUsd = dto.DefaultDailyPerDiemUsd,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "Admin Líneas"
        };

        _context.TrailerLineOwners.Add(line);
        await _context.SaveChangesAsync(ct);

        return Result<TrailerLineOwnerDto>.Success(new TrailerLineOwnerDto(
            line.Id,
            line.CompanyId,
            line.LineCode,
            line.LineName,
            line.ScacCode,
            line.Country,
            line.ContactEmail,
            line.ContactPhone,
            line.FreeDaysAllowed,
            line.DefaultDailyPerDiemUsd,
            line.IsActive,
            line.CreatedAtUtc
        ));
    }
}
