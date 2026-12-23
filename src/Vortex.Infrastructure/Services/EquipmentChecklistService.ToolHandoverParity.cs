using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EquipmentChecklistService
{
    private static readonly HashSet<string> AllowedHandoverImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png"
    };

    public async Task<Result<List<EquipmentToolHandoverLegacyDto>>> GetToolHandoversLegacyAsync(
        int companyId,
        int? unitId = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<EquipmentToolHandoverLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.EquipmentToolHandovers
            .AsNoTracking()
            .Include(h => h.Details.Where(d => !d.IsDeleted))
            .Include(h => h.Tires.Where(t => !t.IsDeleted))
            .Include(h => h.Attachments.Where(a => !a.IsDeleted))
            .Where(h => h.CompanyId == companyId && !h.IsDeleted);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(h => h.UnitId == unitId.Value);

        var items = await query
            .OrderByDescending(h => h.HandoverDateUtc)
            .ThenByDescending(h => h.Id)
            .ToListAsync(cancellationToken);

        return Result<List<EquipmentToolHandoverLegacyDto>>.Success(items.Select(MapToolHandoverToDto).ToList());
    }

    public async Task<Result<EquipmentToolHandoverLegacyDto>> GetToolHandoverByIdLegacyAsync(
        int companyId,
        int idEntrega,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<EquipmentToolHandoverLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.EquipmentToolHandovers
            .AsNoTracking()
            .Include(h => h.Details.Where(d => !d.IsDeleted))
            .Include(h => h.Tires.Where(t => !t.IsDeleted))
            .Include(h => h.Attachments.Where(a => !a.IsDeleted))
            .FirstOrDefaultAsync(h => h.Id == idEntrega && h.CompanyId == companyId && !h.IsDeleted, cancellationToken);

        if (entity == null)
        {
            return Result<EquipmentToolHandoverLegacyDto>.Failure(
                "Se detecto un error al recuperar datos de la cabecera.");
        }

        return Result<EquipmentToolHandoverLegacyDto>.Success(MapToolHandoverToDto(entity));
    }

    public async Task<Result<EquipmentToolHandoverLegacyDto>> SaveToolHandoverLegacyAsync(
        int companyId,
        SaveEquipmentToolHandoverLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<EquipmentToolHandoverLegacyDto>.Failure("Empresa requerida.");

        if (request.IdUnidad <= 0 || string.IsNullOrWhiteSpace(request.NoEconomico))
            return Result<EquipmentToolHandoverLegacyDto>.Failure("La unidad es obligatoria.");

        if (request.IdOperador <= 0 || string.IsNullOrWhiteSpace(request.NombreOperador))
            return Result<EquipmentToolHandoverLegacyDto>.Failure("El operador es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var operatorType = request.TipoOperador is 1 or 2 ? request.TipoOperador : 1;

        EquipmentToolHandover? handover = null;
        if (request.IdEntrega > 0)
        {
            handover = await _dbContext.EquipmentToolHandovers
                .Include(h => h.Details.Where(d => !d.IsDeleted))
                .Include(h => h.Tires.Where(t => !t.IsDeleted))
                .Include(h => h.Attachments.Where(a => !a.IsDeleted))
                .FirstOrDefaultAsync(h => h.Id == request.IdEntrega && h.CompanyId == companyId && !h.IsDeleted, cancellationToken);
        }

        if (handover == null)
        {
            handover = new EquipmentToolHandover
            {
                CompanyId = companyId,
                InspectionFormatId = 1,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.EquipmentToolHandovers.Add(handover);
        }

        handover.UnitId = request.IdUnidad;
        handover.UnitEconomicNumber = request.NoEconomico.Trim();
        handover.FrontPlateNumber = request.PlacaDelantera?.Trim() ?? string.Empty;
        handover.Trailer1Id = request.IdRemolque1;
        handover.Trailer1Number = request.NoRemolque1?.Trim();
        handover.Trailer2Id = request.IdRemolque2;
        handover.Trailer2Number = request.NoRemolque2?.Trim();
        handover.OperatorId = request.IdOperador;
        handover.OperatorName = request.NombreOperador.Trim();
        handover.OperatorType = operatorType;
        handover.OperatingBaseId = request.IdBase;
        handover.OperatingBaseName = request.BaseNombre?.Trim() ?? string.Empty;
        handover.AdministratorId = request.IdAdministrador;
        handover.AdministratorName = request.NombreAdministrativo?.Trim() ?? string.Empty;
        handover.HandoverDateUtc = request.FechaEntrega == default ? DateTime.UtcNow : request.FechaEntrega.ToUniversalTime();
        handover.OdometerKm = request.Odometro;
        handover.FuelLevelPercentage = request.Combustible;
        handover.ExteriorObservations = request.ObservacionesExterior?.Trim() ?? string.Empty;
        handover.InteriorObservations = request.ObservacionesInterior?.Trim() ?? string.Empty;
        handover.EngineToolObservations = request.ObservacionesMotorHerramienta?.Trim() ?? string.Empty;
        handover.UpdatedBy = actor;
        handover.UpdatedAtUtc = DateTime.UtcNow;

        ReplaceHandoverDetails(handover, companyId, request.Details, actor);
        ReplaceHandoverTires(handover, companyId, request.TractorTires, 1, request.IdUnidad, actor);
        if (request.IdRemolque1.HasValue && request.IdRemolque1.Value > 0)
            ReplaceHandoverTires(handover, companyId, request.Trailer1Tires, 2, request.IdRemolque1.Value, actor);
        if (request.IdRemolque2.HasValue && request.IdRemolque2.Value > 0)
            ReplaceHandoverTires(handover, companyId, request.Trailer2Tires, 3, request.IdRemolque2.Value, actor);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EquipmentToolHandoverLegacyDto>.Success(MapToolHandoverToDto(handover));
    }

    public async Task<Result<EquipmentToolHandoverAttachmentDto>> AttachHandoverPhotoLegacyAsync(
        int companyId,
        UploadEquipmentHandoverAttachmentLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<EquipmentToolHandoverAttachmentDto>.Failure("Empresa requerida.");

        if (request.IdEntrega <= 0)
        {
            return Result<EquipmentToolHandoverAttachmentDto>.Failure(
                "Primero debe guardar la entrega para poder adjuntar archivos");
        }

        var handover = await _dbContext.EquipmentToolHandovers
            .FirstOrDefaultAsync(h => h.Id == request.IdEntrega && h.CompanyId == companyId && !h.IsDeleted, cancellationToken);

        if (handover == null)
        {
            return Result<EquipmentToolHandoverAttachmentDto>.Failure(
                "Primero debe guardar la entrega para poder adjuntar archivos");
        }

        if (string.IsNullOrWhiteSpace(request.NombreArchivo) || string.IsNullOrWhiteSpace(request.Base64Content))
            return Result<EquipmentToolHandoverAttachmentDto>.Failure("No se agrego ningún adjunto ");

        var extension = Path.GetExtension(request.NombreArchivo).ToLowerInvariant();
        if (!AllowedHandoverImageExtensions.Contains(extension))
            return Result<EquipmentToolHandoverAttachmentDto>.Failure("Solo se permite adjuntar imagenes");

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(request.Base64Content);
        }
        catch (FormatException)
        {
            return Result<EquipmentToolHandoverAttachmentDto>.Failure("El archivo adjunto no tiene formato base64 válido.");
        }

        if (bytes.Length <= 2)
            return Result<EquipmentToolHandoverAttachmentDto>.Failure("No se agrego ningún adjunto ");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);

        var attachment = new EquipmentToolHandoverAttachment
        {
            CompanyId = companyId,
            EquipmentToolHandoverId = handover.Id,
            InspectionItemId = request.IdInspeccion,
            ContentType = string.IsNullOrWhiteSpace(request.TipoArchivo) ? "image/jpeg" : request.TipoArchivo.Trim(),
            FileName = Path.GetFileName(request.NombreArchivo.Trim()),
            FileSizeBytes = bytes.LongLength,
            ContentHashSha256 = hash,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.EquipmentToolHandoverAttachments.Add(attachment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EquipmentToolHandoverAttachmentDto>.Success(new EquipmentToolHandoverAttachmentDto(
            attachment.Id,
            attachment.InspectionItemId,
            attachment.ContentType,
            attachment.FileName,
            attachment.FileSizeBytes,
            attachment.ContentHashSha256,
            attachment.CreatedAtUtc));
    }

    private static void ReplaceHandoverDetails(
        EquipmentToolHandover handover,
        int companyId,
        List<SaveEquipmentToolHandoverDetailInput>? inputs,
        string actor)
    {
        if (inputs == null) return;

        foreach (var existing in handover.Details.Where(d => !d.IsDeleted))
        {
            existing.IsDeleted = true;
            existing.DeletedBy = actor;
            existing.DeletedAtUtc = DateTime.UtcNow;
        }

        foreach (var item in inputs)
        {
            if (!item.Buena && string.IsNullOrEmpty(item.Observaciones))
                continue;

            handover.Details.Add(new EquipmentToolHandoverDetail
            {
                CompanyId = companyId,
                InspectionFormatId = handover.InspectionFormatId,
                ToolItemId = item.IdHerramienta,
                ToolName = string.IsNullOrWhiteSpace(item.ToolName) ? $"Herramienta #{item.IdHerramienta}" : item.ToolName.Trim(),
                SectionNumber = item.SectionNumber > 0 ? item.SectionNumber : 1,
                IsGoodCondition = item.Buena,
                IsBadCondition = item.Mala,
                Observations = item.Observaciones?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }

    private static void ReplaceHandoverTires(
        EquipmentToolHandover handover,
        int companyId,
        List<SaveEquipmentToolHandoverTireInput>? inputs,
        int unitRole,
        int unitId,
        string actor)
    {
        if (inputs == null) return;

        foreach (var existing in handover.Tires.Where(t => !t.IsDeleted && t.UnitRole == unitRole))
        {
            existing.IsDeleted = true;
            existing.DeletedBy = actor;
            existing.DeletedAtUtc = DateTime.UtcNow;
        }

        foreach (var item in inputs)
        {
            if (string.IsNullOrWhiteSpace(item.Marca)
                && string.IsNullOrWhiteSpace(item.Economico)
                && string.IsNullOrWhiteSpace(item.Original)
                && string.IsNullOrWhiteSpace(item.Renovada)
                && string.IsNullOrWhiteSpace(item.Vida))
            {
                continue;
            }

            handover.Tires.Add(new EquipmentToolHandoverTire
            {
                CompanyId = companyId,
                UnitId = item.IdUnidad > 0 ? item.IdUnidad : unitId,
                UnitRole = unitRole,
                Position = item.Posicion,
                Brand = item.Marca?.Trim() ?? string.Empty,
                EconomicCode = item.Economico?.Trim() ?? string.Empty,
                OriginalDepth = item.Original?.Trim() ?? string.Empty,
                RetreadedDepth = item.Renovada?.Trim() ?? string.Empty,
                LifeCode = item.Vida?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }

    private static EquipmentToolHandoverLegacyDto MapToolHandoverToDto(EquipmentToolHandover entity) => new(
        entity.Id,
        entity.CompanyId,
        entity.InspectionFormatId,
        entity.UnitId,
        entity.UnitEconomicNumber,
        entity.FrontPlateNumber,
        entity.Trailer1Id,
        entity.Trailer1Number,
        entity.Trailer2Id,
        entity.Trailer2Number,
        entity.OperatorId,
        entity.OperatorName,
        entity.OperatorType,
        entity.OperatingBaseId,
        entity.OperatingBaseName,
        entity.AdministratorId,
        entity.AdministratorName,
        entity.HandoverDateUtc,
        entity.OdometerKm,
        entity.FuelLevelPercentage,
        entity.ExteriorObservations,
        entity.InteriorObservations,
        entity.EngineToolObservations,
        entity.Status,
        entity.Details.Where(d => !d.IsDeleted).OrderBy(d => d.SectionNumber).ThenBy(d => d.ToolItemId)
            .Select(d => new EquipmentToolHandoverDetailItemDto(d.Id, d.ToolItemId, d.ToolName, d.SectionNumber, d.IsGoodCondition, d.IsBadCondition, d.Observations))
            .ToList(),
        entity.Tires.Where(t => !t.IsDeleted).OrderBy(t => t.UnitRole).ThenBy(t => t.Position)
            .Select(t => new EquipmentToolHandoverTireItemDto(t.Id, t.UnitId, t.UnitRole, t.Position, t.Brand, t.EconomicCode, t.OriginalDepth, t.RetreadedDepth, t.LifeCode))
            .ToList(),
        entity.Attachments.Where(a => !a.IsDeleted).OrderBy(a => a.Id)
            .Select(a => new EquipmentToolHandoverAttachmentDto(a.Id, a.InspectionItemId, a.ContentType, a.FileName, a.FileSizeBytes, a.ContentHashSha256, a.CreatedAtUtc))
            .ToList());
}
