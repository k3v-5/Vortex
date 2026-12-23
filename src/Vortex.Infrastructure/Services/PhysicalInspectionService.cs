using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class PhysicalInspectionService : IPhysicalInspectionService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreatePhysicalInspectionFormatCommand> _formatValidator;
    private readonly IValidator<CreatePhysicalMechanicalInspectionCommand> _inspectionValidator;
    private readonly IValidator<CreatePreTripInspectionRecordCommand> _preTripValidator;
    private readonly IValidator<CreateInspectionDamageEvidenceCommand> _evidenceValidator;
    private readonly IValidator<VerifyTirePressureCommand> _tireValidator;
    private readonly ILogger<PhysicalInspectionService> _logger;

    public PhysicalInspectionService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreatePhysicalInspectionFormatCommand> formatValidator,
        IValidator<CreatePhysicalMechanicalInspectionCommand> inspectionValidator,
        IValidator<CreatePreTripInspectionRecordCommand> preTripValidator,
        IValidator<CreateInspectionDamageEvidenceCommand> evidenceValidator,
        IValidator<VerifyTirePressureCommand> tireValidator,
        ILogger<PhysicalInspectionService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _formatValidator = formatValidator;
        _inspectionValidator = inspectionValidator;
        _preTripValidator = preTripValidator;
        _evidenceValidator = evidenceValidator;
        _tireValidator = tireValidator;
        _logger = logger;
    }

    public async Task<Result<List<PhysicalInspectionFormatDto>>> GetFormatsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var formats = await _dbContext.PhysicalInspectionFormats
                .Where(f => !f.IsDeleted && (f.CompanyId == companyId || f.CompanyId == 0))
                .OrderBy(f => f.FormatCode)
                .ToListAsync(ct);

            if (formats.Count == 0)
            {
                var defaultFormat = new PhysicalInspectionFormat
                {
                    CompanyId = companyId,
                    FormatCode = "FMT-NOM068-REV3",
                    FormatName = "Inspección Físico-Mecánica-SCT-2014 (54 Puntos Críticos)",
                    TargetVehicleType = "Tractocamión / Articulado",
                    TotalChecklistPoints = 54,
                    IsSctOfficialNom068 = true,
                    IsActive = true,
                    Description = "Formato pericial unificado para dictámenes de condiciones físico-mecánicas conforme a la norma federal Físico-Mecánica-SCT."
                };

                _dbContext.PhysicalInspectionFormats.Add(defaultFormat);
                await _dbContext.SaveChangesAsync(ct);
                formats.Add(defaultFormat);
            }

            var dtos = formats.Select(MapToDto).ToList();
            return Result<List<PhysicalInspectionFormatDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar formatos de inspección para la empresa {CompanyId}", companyId);
            return Result<List<PhysicalInspectionFormatDto>>.Failure("No fue posible obtener los formatos de inspección.");
        }
    }

    public async Task<Result<PhysicalInspectionFormatDto>> CreateFormatAsync(int companyId, CreatePhysicalInspectionFormatCommand command, CancellationToken ct = default)
    {
        var validation = await _formatValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
        {
            return Result<PhysicalInspectionFormatDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var format = new PhysicalInspectionFormat
            {
                CompanyId = companyId,
                FormatCode = command.FormatCode.Trim().ToUpperInvariant(),
                FormatName = command.FormatName.Trim(),
                TargetVehicleType = command.TargetVehicleType?.Trim() ?? "General",
                TotalChecklistPoints = command.TotalChecklistPoints,
                IsSctOfficialNom068 = command.IsSctOfficialNom068,
                IsActive = true,
                Description = command.Description?.Trim() ?? string.Empty
            };

            _dbContext.PhysicalInspectionFormats.Add(format);
            await _dbContext.SaveChangesAsync(ct);

            return Result<PhysicalInspectionFormatDto>.Success(MapToDto(format));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar formato de inspección {FormatCode}", command.FormatCode);
            return Result<PhysicalInspectionFormatDto>.Failure("Error al registrar el formato de inspección.");
        }
    }

    public async Task<Result<PagedResult<PhysicalMechanicalInspectionDto>>> GetInspectionsPagedAsync(
        int companyId, int page, int pageSize, string? searchTerm = null, CancellationToken ct = default)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _dbContext.Nom068PhysicalMechanicalInspections
                .Where(i => !i.IsDeleted && (companyId == 0 || i.CompanyId == companyId));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLowerInvariant();
                query = query.Where(i => i.InspectionFolio.ToLower().Contains(term) ||
                                         i.UnitEconomicNumber.ToLower().Contains(term) ||
                                         i.InspectorName.ToLower().Contains(term) ||
                                         i.CertificateNumber.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync(ct);

            var inspections = await query
                .OrderByDescending(i => i.InspectionDateUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var inspectionIds = inspections.Select(i => i.Id).ToList();

            var items = await _dbContext.PhysicalInspectionChecklistItems
                .Where(x => !x.IsDeleted && inspectionIds.Contains(x.PhysicalMechanicalInspectionId))
                .ToListAsync(ct);

            var evidences = await _dbContext.InspectionDamageEvidences
                .Where(x => !x.IsDeleted && inspectionIds.Contains(x.PhysicalMechanicalInspectionId))
                .ToListAsync(ct);

            var dtos = inspections.Select(i =>
            {
                var relatedItems = items.Where(x => x.PhysicalMechanicalInspectionId == i.Id).Select(MapChecklistItemToDto).ToList();
                var relatedEvidences = evidences.Where(x => x.PhysicalMechanicalInspectionId == i.Id).Select(MapEvidenceToDto).ToList();
                return MapInspectionToDto(i, relatedItems, relatedEvidences);
            }).ToList();

            var pagedResult = new PagedResult<PhysicalMechanicalInspectionDto>(dtos, totalCount, page, pageSize);
            return Result<PagedResult<PhysicalMechanicalInspectionDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar inspecciones paginadas para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<PhysicalMechanicalInspectionDto>>.Failure("No fue posible cargar las inspecciones físico-mecánicas.");
        }
    }

    public async Task<Result<PhysicalMechanicalInspectionDto>> GetInspectionByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var inspection = await _dbContext.Nom068PhysicalMechanicalInspections
                .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted && (companyId == 0 || i.CompanyId == companyId), ct);

            if (inspection == null)
            {
                return Result<PhysicalMechanicalInspectionDto>.Failure($"Inspección físico-mecánica con ID {id} no encontrada.");
            }

            var items = await _dbContext.PhysicalInspectionChecklistItems
                .Where(x => x.PhysicalMechanicalInspectionId == id && !x.IsDeleted)
                .OrderBy(x => x.ItemNumber)
                .ToListAsync(ct);

            var evidences = await _dbContext.InspectionDamageEvidences
                .Where(x => x.PhysicalMechanicalInspectionId == id && !x.IsDeleted)
                .OrderBy(x => x.PositionNumber)
                .ToListAsync(ct);

            var dto = MapInspectionToDto(
                inspection,
                items.Select(MapChecklistItemToDto).ToList(),
                evidences.Select(MapEvidenceToDto).ToList()
            );

            return Result<PhysicalMechanicalInspectionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar inspección ID {InspectionId}", id);
            return Result<PhysicalMechanicalInspectionDto>.Failure("Error al consultar la inspección físico-mecánica.");
        }
    }

    public async Task<Result<PhysicalMechanicalInspectionDto>> CreateInspectionAsync(
        int companyId, CreatePhysicalMechanicalInspectionCommand command, CancellationToken ct = default)
    {
        var validation = await _inspectionValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
        {
            return Result<PhysicalMechanicalInspectionDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var policy = _policyProvider.GetPolicy<IPhysicalInspectionPolicy>(companyId);

            int criticalDefects = 0;
            int minorDefects = 0;

            if (command.Items != null && command.Items.Count > 0)
            {
                criticalDefects = command.Items.Count(i => i.DefectSeverity == InspectionDefectSeverity.CriticalTypeA || !i.IsCompliant && i.DefectSeverity == InspectionDefectSeverity.CriticalTypeA);
                minorDefects = command.Items.Count(i => i.DefectSeverity == InspectionDefectSeverity.MinorTypeB);
            }

            var eval = policy.EvaluateNom068Inspection(criticalDefects, minorDefects);

            var now = DateTime.UtcNow;
            var folio = $"IFM-{now:yyyy}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            var expiration = command.InspectionDateUtc.AddMonths(policy.SctNom068ValidityMonths);

            var rawSignatureData = $"{companyId}|{folio}|{command.UnitEconomicNumber}|{command.InspectorName}|{command.InspectionDateUtc:yyyyMMddHHmm}|{eval.OverallResult}|{policy.PolicyName}";
            var signatureSha256 = ComputeSha256(rawSignatureData);

            var inspection = new Nom068PhysicalMechanicalInspection
            {
                CompanyId = companyId,
                InspectionFormatId = command.InspectionFormatId,
                InspectionFolio = folio,
                UnitId = command.UnitId,
                UnitEconomicNumber = command.UnitEconomicNumber.Trim(),
                LicensePlate = command.LicensePlate?.Trim() ?? string.Empty,
                Trailer1Id = command.Trailer1Id,
                Trailer1Number = command.Trailer1Number?.Trim(),
                Trailer2Id = command.Trailer2Id,
                Trailer2Number = command.Trailer2Number?.Trim(),
                DollyId = command.DollyId,
                DollyNumber = command.DollyNumber?.Trim(),
                InspectorUserId = command.InspectorUserId,
                InspectorName = command.InspectorName.Trim(),
                SctVerificationCenterNumber = command.SctVerificationCenterNumber?.Trim() ?? "UV-NOM068-FEDERAL",
                CertificateNumber = string.IsNullOrWhiteSpace(command.CertificateNumber) ? $"SCT-{now:yyyyMMdd}-{command.UnitEconomicNumber}" : command.CertificateNumber.Trim(),
                InspectionDateUtc = command.InspectionDateUtc,
                OdometerKm = command.OdometerKm,
                OverallResult = eval.OverallResult,
                CriticalDefectsCount = criticalDefects,
                MinorDefectsCount = minorDefects,
                CanCirculate = eval.CanCirculate,
                ExpirationDateUtc = expiration,
                SctStickerNumber = string.IsNullOrWhiteSpace(command.SctStickerNumber) ? $"HOL-{now:yyyy}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}" : command.SctStickerNumber.Trim(),
                InspectionSignatureSha256 = signatureSha256,
                Observations = string.IsNullOrWhiteSpace(command.Observations) ? eval.StatusDescription : $"{command.Observations.Trim()} | {eval.StatusDescription}"
            };

            _dbContext.Nom068PhysicalMechanicalInspections.Add(inspection);
            await _dbContext.SaveChangesAsync(ct);

            var checklistItemDtos = new List<PhysicalInspectionChecklistItemDto>();
            if (command.Items != null && command.Items.Count > 0)
            {
                int randomWoSeed = 10000;
                foreach (var itemCmd in command.Items)
                {
                    int? woId = null;
                    if (itemCmd.DefectSeverity != InspectionDefectSeverity.None && policy.RequireImmediateWorkOrderOnDefect)
                    {
                        woId = randomWoSeed + inspection.Id;
                    }

                    var item = new PhysicalInspectionChecklistItem
                    {
                        CompanyId = companyId,
                        PhysicalMechanicalInspectionId = inspection.Id,
                        Category = itemCmd.Category,
                        ItemNumber = itemCmd.ItemNumber,
                        ItemName = itemCmd.ItemName.Trim(),
                        StandardSpecification = itemCmd.StandardSpecification?.Trim() ?? string.Empty,
                        IsCompliant = itemCmd.IsCompliant,
                        DefectSeverity = itemCmd.DefectSeverity,
                        DefectDescription = itemCmd.DefectDescription?.Trim() ?? string.Empty,
                        CorrectiveActionTaken = itemCmd.CorrectiveActionTaken?.Trim() ?? string.Empty,
                        GeneratedWorkOrderId = woId
                    };
                    _dbContext.PhysicalInspectionChecklistItems.Add(item);
                    checklistItemDtos.Add(MapChecklistItemToDto(item));
                }
                await _dbContext.SaveChangesAsync(ct);
            }

            var evidenceDtos = new List<InspectionDamageEvidenceDto>();
            if (command.Evidences != null && command.Evidences.Count > 0)
            {
                foreach (var evCmd in command.Evidences)
                {
                    var evidence = new InspectionDamageEvidence
                    {
                        CompanyId = companyId,
                        PhysicalMechanicalInspectionId = inspection.Id,
                        ComponentReference = evCmd.ComponentReference.Trim(),
                        PositionNumber = evCmd.PositionNumber,
                        DamageType = evCmd.DamageType?.Trim() ?? "Defecto",
                        PhotoEvidenceUrl = evCmd.PhotoEvidenceUrl.Trim(),
                        Observations = evCmd.Observations?.Trim() ?? string.Empty,
                        IsCriticalEvidence = evCmd.IsCriticalEvidence
                    };
                    _dbContext.InspectionDamageEvidences.Add(evidence);
                    evidenceDtos.Add(MapEvidenceToDto(evidence));
                }
                await _dbContext.SaveChangesAsync(ct);
            }

            var resultDto = MapInspectionToDto(inspection, checklistItemDtos, evidenceDtos);
            return Result<PhysicalMechanicalInspectionDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar inspección físico-mecánica para unidad {Unit}", command.UnitEconomicNumber);
            return Result<PhysicalMechanicalInspectionDto>.Failure("No fue posible registrar el dictamen de inspección Físico-Mecánica.");
        }
    }
}
