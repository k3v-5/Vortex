using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TrailerInterchangeService : ITrailerInterchangeService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateTrailerInterchangeDto> _createInterchangeValidator;
    private readonly IValidator<AddTrailerDamageDto> _addDamageValidator;
    private readonly IValidator<CreateTrailerLineOwnerDto> _createLineValidator;
    private readonly IValidator<RegisterYardMovementDto> _registerMovementValidator;
    private readonly IValidator<RegisterAuthorizedTractorDto> _registerTractorValidator;

    public TrailerInterchangeService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateTrailerInterchangeDto> createInterchangeValidator,
        IValidator<AddTrailerDamageDto> addDamageValidator,
        IValidator<CreateTrailerLineOwnerDto> createLineValidator,
        IValidator<RegisterYardMovementDto> registerMovementValidator,
        IValidator<RegisterAuthorizedTractorDto> registerTractorValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createInterchangeValidator = createInterchangeValidator;
        _addDamageValidator = addDamageValidator;
        _createLineValidator = createLineValidator;
        _registerMovementValidator = registerMovementValidator;
        _registerTractorValidator = registerTractorValidator;
    }

    public async Task<Result<TrailerInterchangeSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        var totalInYard = await _context.ForeignTrailerYardMovements
            .CountAsync(m => m.CompanyId == companyId && !m.IsDeleted && m.ExitDateUtc == null, ct);

        var interchangesToday = await _context.TrailerInterchangeRecords
            .CountAsync(i => i.CompanyId == companyId && !i.IsDeleted && i.InterchangeDateUtc >= today && i.InterchangeDateUtc < tomorrow, ct);

        var pendingDamages = await _context.TrailerDamageRecords
            .CountAsync(d => d.CompanyId == companyId && !d.IsDeleted && (d.RequiresImmediateRepair || d.DamageSeverity == "ESTRUCTURAL" || d.DamageSeverity == "CRITICO"), ct);

        var trailersInDemurrage = await _context.ForeignTrailerYardMovements
            .CountAsync(m => m.CompanyId == companyId && !m.IsDeleted && m.DemurrageDays > 0, ct);

        var totalDemurrage = await _context.ForeignTrailerYardMovements
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .SumAsync(m => (decimal?)m.TotalDemurrageAmountUsd, ct) ?? 0m;

        var activeLines = await _context.TrailerLineOwners
            .CountAsync(l => l.CompanyId == companyId && !l.IsDeleted && l.IsActive, ct);

        return Result<TrailerInterchangeSummaryDto>.Success(new TrailerInterchangeSummaryDto(
            totalInYard,
            interchangesToday,
            pendingDamages,
            trailersInDemurrage,
            totalDemurrage,
            activeLines
        ));
    }

    public async Task<PagedResult<TrailerInterchangeRecordDto>> GetInterchangesAsync(
        int companyId, int page, int pageSize, string? searchTerm = null, string? typeFilter = null, CancellationToken ct = default)
    {
        var query = _context.TrailerInterchangeRecords
            .Include(i => i.TrailerLineOwner)
            .Include(i => i.Damages)
            .Where(i => i.CompanyId == companyId && !i.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(i =>
                i.InterchangeFolio.ToLower().Contains(term) ||
                i.TrailerNumber.ToLower().Contains(term) ||
                i.PlateNumber.ToLower().Contains(term) ||
                i.DriverFullName.ToLower().Contains(term) ||
                i.TractorEconomicNumber.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(typeFilter))
        {
            query = query.Where(i => i.InterchangeType == typeFilter);
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(i => i.InterchangeDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new TrailerInterchangeRecordDto(
                i.Id,
                i.CompanyId,
                i.InterchangeFolio,
                i.InterchangeType,
                i.InterchangeDateUtc,
                i.TrailerNumber,
                i.TrailerLineOwnerId,
                i.TrailerLineOwner != null ? i.TrailerLineOwner.LineName : string.Empty,
                i.TrailerLineOwner != null ? i.TrailerLineOwner.ScacCode : string.Empty,
                i.PlateNumber,
                i.PlateState,
                i.TrailerType,
                i.TractorId,
                i.TractorEconomicNumber,
                i.DriverId,
                i.DriverFullName,
                i.TransferCarrierName,
                i.YardLocationCode,
                i.InspectionBay,
                i.SealNumber1,
                i.SealNumber2,
                i.SealStatus,
                i.HasPreExistingDamage,
                i.TotalDamagesCount,
                i.TotalEstimatedRepairCostUsd,
                i.DriverSignatureToken,
                i.InspectorName,
                i.InspectorSignatureToken,
                i.EirDigitalSignatureSha256,
                i.Status,
                i.Notes,
                i.CreatedAtUtc,
                i.Damages.Where(d => !d.IsDeleted).Select(d => new TrailerDamageRecordDto(
                    d.Id,
                    d.CompanyId,
                    d.TrailerInterchangeRecordId,
                    d.DamageClassificationId,
                    null,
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
                )).ToList()
            ))
            .ToListAsync(ct);

        return PagedResult<TrailerInterchangeRecordDto>.Create(items, page, pageSize, totalCount);
    }

    public async Task<Result<TrailerInterchangeRecordDto>> GetInterchangeByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var record = await _context.TrailerInterchangeRecords
            .Include(i => i.TrailerLineOwner)
            .Include(i => i.Damages)
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == companyId && !i.IsDeleted, ct);

        if (record == null)
            return Result<TrailerInterchangeRecordDto>.Failure("Registro de intercambio EIR no encontrado.");

        return Result<TrailerInterchangeRecordDto>.Success(new TrailerInterchangeRecordDto(
            record.Id,
            record.CompanyId,
            record.InterchangeFolio,
            record.InterchangeType,
            record.InterchangeDateUtc,
            record.TrailerNumber,
            record.TrailerLineOwnerId,
            record.TrailerLineOwner?.LineName ?? string.Empty,
            record.TrailerLineOwner?.ScacCode ?? string.Empty,
            record.PlateNumber,
            record.PlateState,
            record.TrailerType,
            record.TractorId,
            record.TractorEconomicNumber,
            record.DriverId,
            record.DriverFullName,
            record.TransferCarrierName,
            record.YardLocationCode,
            record.InspectionBay,
            record.SealNumber1,
            record.SealNumber2,
            record.SealStatus,
            record.HasPreExistingDamage,
            record.TotalDamagesCount,
            record.TotalEstimatedRepairCostUsd,
            record.DriverSignatureToken,
            record.InspectorName,
            record.InspectorSignatureToken,
            record.EirDigitalSignatureSha256,
            record.Status,
            record.Notes,
            record.CreatedAtUtc,
            record.Damages.Where(d => !d.IsDeleted).Select(d => new TrailerDamageRecordDto(
                d.Id,
                d.CompanyId,
                d.TrailerInterchangeRecordId,
                d.DamageClassificationId,
                null,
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
            )).ToList()
        ));
    }

    public async Task<Result<TrailerInterchangeRecordDto>> CreateInterchangeAsync(CreateTrailerInterchangeDto dto, CancellationToken ct = default)
    {
        var valResult = await _createInterchangeValidator.ValidateAsync(dto, ct);
        if (!valResult.IsValid)
            return Result<TrailerInterchangeRecordDto>.Failure(string.Join(", ", valResult.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ITrailerInterchangePolicy>(dto.CompanyId);

        var line = await _context.TrailerLineOwners
            .FirstOrDefaultAsync(l => l.Id == dto.TrailerLineOwnerId && l.CompanyId == dto.CompanyId && !l.IsDeleted, ct);

        if (line == null)
            return Result<TrailerInterchangeRecordDto>.Failure("Línea de remolque no encontrada.");

        var count = await _context.TrailerInterchangeRecords.CountAsync(i => i.CompanyId == dto.CompanyId, ct);
        var folio = $"EIR-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var signatureHash = policy.GenerateEirDigitalSignature(
            folio, dto.TrailerNumber, dto.DriverSignatureToken, dto.InspectorSignatureToken);

        var record = new TrailerInterchangeRecord
        {
            CompanyId = dto.CompanyId,
            InterchangeFolio = folio,
            InterchangeType = dto.InterchangeType,
            InterchangeDateUtc = DateTime.UtcNow,
            TrailerNumber = dto.TrailerNumber.Trim().ToUpperInvariant(),
            TrailerLineOwnerId = dto.TrailerLineOwnerId,
            PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant(),
            PlateState = dto.PlateState.Trim().ToUpperInvariant(),
            TrailerType = dto.TrailerType,
            TractorId = dto.TractorId,
            TractorEconomicNumber = dto.TractorEconomicNumber.Trim().ToUpperInvariant(),
            DriverId = dto.DriverId,
            DriverFullName = dto.DriverFullName.Trim(),
            TransferCarrierName = dto.TransferCarrierName.Trim(),
            YardLocationCode = dto.YardLocationCode,
            InspectionBay = dto.InspectionBay,
            SealNumber1 = dto.SealNumber1.Trim().ToUpperInvariant(),
            SealNumber2 = dto.SealNumber2?.Trim().ToUpperInvariant(),
            SealStatus = dto.SealStatus,
            InspectorName = dto.InspectorName.Trim(),
            DriverSignatureToken = dto.DriverSignatureToken,
            InspectorSignatureToken = dto.InspectorSignatureToken,
            EirDigitalSignatureSha256 = signatureHash,
            Status = "ACTIVO",
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = dto.InspectorName
        };

        if (dto.InitialDamages != null && dto.InitialDamages.Any())
        {
            record.HasPreExistingDamage = true;
            record.TotalDamagesCount = dto.InitialDamages.Count;
            record.TotalEstimatedRepairCostUsd = dto.InitialDamages.Sum(d => d.EstimatedRepairCostUsd);

            foreach (var d in dto.InitialDamages)
            {
                record.Damages.Add(new TrailerDamageRecord
                {
                    CompanyId = dto.CompanyId,
                    DamageClassificationId = d.DamageClassificationId,
                    DamageSeverity = d.DamageSeverity,
                    DamageLocation = d.DamageLocation,
                    SpecificComponent = d.SpecificComponent,
                    ResponsibleParty = d.ResponsibleParty,
                    EstimatedRepairCostUsd = d.EstimatedRepairCostUsd,
                    RequiresImmediateRepair = d.RequiresImmediateRepair,
                    HasPhotographicEvidence = d.HasPhotographicEvidence,
                    PhotographicEvidenceUrl = d.PhotographicEvidenceUrl,
                    InspectorComments = d.InspectorComments,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = dto.InspectorName
                });
            }
        }

        _context.TrailerInterchangeRecords.Add(record);

        if (dto.InterchangeType == "ENTRADA_PATIO")
        {
            var movCount = await _context.ForeignTrailerYardMovements.CountAsync(m => m.CompanyId == dto.CompanyId, ct);
            var movementFolio = $"MOV-TR-{DateTime.UtcNow:yyyy}-{(movCount + 1):D5}";

            _context.ForeignTrailerYardMovements.Add(new ForeignTrailerYardMovement
            {
                CompanyId = dto.CompanyId,
                MovementFolio = movementFolio,
                TrailerNumber = record.TrailerNumber,
                TrailerLineOwnerId = line.Id,
                MovementType = "INGRESO_PATIO",
                MovementDateUtc = DateTime.UtcNow,
                SourceYardLocation = "ACCESO_PRINCIPAL",
                DestinationYardLocation = record.YardLocationCode,
                DestinationBayNumber = record.InspectionBay,
                TractorEconomicNumber = record.TractorEconomicNumber,
                DriverFullName = record.DriverFullName,
                EntryDateUtc = DateTime.UtcNow,
                FreeDaysGranted = line.FreeDaysAllowed,
                PerDiemRateUsd = line.DefaultDailyPerDiemUsd,
                DemurrageStatus = "DENTRO_DE_TIEMPO_LIBRE",
                Observations = $"Ingreso por intercambio {folio}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.InspectorName
            });
        }

        _context.TrailerInterchangeAuditLogs.Add(new TrailerInterchangeAuditLog
        {
            CompanyId = dto.CompanyId,
            InterchangeFolio = folio,
            Action = "REGISTER_EIR",
            PerformedBy = dto.InspectorName,
            Details = $"Intercambio registrado para remolque {record.TrailerNumber} ({line.LineName}) tipo {record.InterchangeType}",
            ChecksumSha256 = signatureHash,
            TimestampUtc = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return await GetInterchangeByIdAsync(record.Id, dto.CompanyId, ct);
    }

    public async Task<Result<TrailerInterchangeRecordDto>> CloseInterchangeAsync(CloseTrailerInterchangeDto dto, CancellationToken ct = default)
    {
        var record = await _context.TrailerInterchangeRecords
            .Include(i => i.TrailerLineOwner)
            .Include(i => i.Damages)
            .FirstOrDefaultAsync(i => i.Id == dto.InterchangeId && i.CompanyId == dto.CompanyId && !i.IsDeleted, ct);

        if (record == null)
            return Result<TrailerInterchangeRecordDto>.Failure("Intercambio EIR no encontrado.");

        record.Status = "CERRADO";
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = dto.ClosedBy;
        if (!string.IsNullOrWhiteSpace(dto.FinalNotes))
        {
            record.Notes = string.IsNullOrWhiteSpace(record.Notes)
                ? $"Cierre: {dto.FinalNotes}"
                : $"{record.Notes} | Cierre: {dto.FinalNotes}";
        }

        _context.TrailerInterchangeAuditLogs.Add(new TrailerInterchangeAuditLog
        {
            CompanyId = dto.CompanyId,
            InterchangeFolio = record.InterchangeFolio,
            Action = "CLOSE_EIR",
            PerformedBy = dto.ClosedBy,
            Details = $"Intercambio {record.InterchangeFolio} cerrado formalmente. Notas: {dto.FinalNotes}",
            ChecksumSha256 = record.EirDigitalSignatureSha256,
            TimestampUtc = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return await GetInterchangeByIdAsync(record.Id, dto.CompanyId, ct);
    }
}
