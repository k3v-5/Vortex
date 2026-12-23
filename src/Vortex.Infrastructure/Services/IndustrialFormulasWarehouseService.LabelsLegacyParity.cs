using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService
{
    public async Task<Result<LabelTemplateLegacyDto>> GetLabelTemplateLegacyByIdAsync(
        int companyId,
        int templateId,
        CancellationToken ct = default)
    {
        var template = await _dbContext.LabelThermalTemplates
            .Include(t => t.Fields)
            .FirstOrDefaultAsync(t => t.Id == templateId && !t.IsDeleted && (companyId <= 0 || t.CompanyId == companyId), ct);
        if (template is null)
            return Result<LabelTemplateLegacyDto>.Failure("Formato de etiqueta no encontrado.");

        var dto = await BuildLabelTemplateLegacyDtoAsync(template, "OK", ct);
        return Result<LabelTemplateLegacyDto>.Success(dto);
    }

    public async Task<Result<LabelTemplateLegacyDto>> SaveLabelTemplateLegacyAsync(
        SaveLabelTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PrinterName))
            return Result<LabelTemplateLegacyDto>.Failure("El nombre de impresora es requerido.");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var printerName = request.PrinterName.Trim();
        var status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();

        if (request.IsDefault)
        {
            var previousDefaults = await _dbContext.LabelThermalTemplates
                .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.IsDefault && t.Id != request.Id)
                .ToListAsync(ct);

            foreach (var prev in previousDefaults)
            {
                prev.IsDefault = false;
                prev.UpdatedAtUtc = DateTime.UtcNow;
                prev.UpdatedBy = actor;
            }
        }

        LabelThermalTemplate? template;
        if (request.Id > 0)
        {
            template = await _dbContext.LabelThermalTemplates
                .Include(t => t.Fields)
                .FirstOrDefaultAsync(t => t.Id == request.Id && !t.IsDeleted && (request.CompanyId <= 0 || t.CompanyId == companyId), ct);
            if (template is null)
                return Result<LabelTemplateLegacyDto>.Failure("Formato de etiqueta no encontrado.");

            template.TemplateName = printerName;
            template.Status = status;
            template.IsDefault = request.IsDefault;
            template.UpdatedAtUtc = DateTime.UtcNow;
            template.UpdatedBy = actor;
        }
        else
        {
            template = new LabelThermalTemplate
            {
                CompanyId = companyId,
                TemplateName = printerName,
                LabelType = "ZPL",
                Status = status,
                IsDefault = request.IsDefault,
                CreatedBy = actor
            };
            _dbContext.LabelThermalTemplates.Add(template);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = await BuildLabelTemplateLegacyDtoAsync(template, "Formato de etiqueta guardado correctamente.", ct);
        return Result<LabelTemplateLegacyDto>.Success(dto);
    }

    public async Task<Result<LabelTemplateLegacyDto>> SaveLabelTemplateFieldsBatchLegacyAsync(
        int templateId,
        SaveLabelTemplateFieldsBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.Fields is null || request.Fields.Count == 0)
            return Result<LabelTemplateLegacyDto>.Failure("Ocurrio un problema al guardar, contacte a soporte");

        var companyId = request.CompanyId > 0 ? request.CompanyId : 1;
        var template = await _dbContext.LabelThermalTemplates
            .Include(t => t.Fields)
            .FirstOrDefaultAsync(t => t.Id == templateId && !t.IsDeleted && (request.CompanyId <= 0 || t.CompanyId == companyId), ct);
        if (template is null)
            return Result<LabelTemplateLegacyDto>.Failure("Ocurrio un problema al guardar, contacte a soporte");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var pendingExtensions = new List<(LabelThermalField Field, decimal Indentation)>();
        var updatedCount = 0;

        foreach (var item in request.Fields)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                continue;

            var field = item.Id > 0
                ? template.Fields.FirstOrDefault(f => f.Id == item.Id && f.Status != "ELIMINADO")
                : null;

            if (field is null)
            {
                field = new LabelThermalField
                {
                    CompanyId = template.CompanyId,
                    TemplateId = template.Id,
                    DatabaseFieldMapping = item.Name.Trim(),
                    Status = "ACTIVO",
                    CreatedBy = actor
                };
                template.Fields.Add(field);
            }

            field.FieldName = item.Name.Trim();
            field.PositionLeft = item.Left;
            field.PositionTop = item.Top;
            field.MeasurementUnit = string.IsNullOrWhiteSpace(item.Unit) ? "MM" : item.Unit.Trim().ToUpperInvariant();
            field.Width = item.Width;
            field.Height = item.Height;
            field.TextAlignment = string.IsNullOrWhiteSpace(item.Align) ? "LEFT" : item.Align.Trim().ToUpperInvariant();
            field.IsVisible = item.Show;
            field.LineSpacing = item.LineSpacing;
            field.FontSize = item.FontSize;

            pendingExtensions.Add((field, item.Indentation));
            updatedCount++;
        }

        if (updatedCount == 0)
            return Result<LabelTemplateLegacyDto>.Failure("Ocurrio un problema al guardar, contacte a soporte");

        await _dbContext.SaveChangesAsync(ct);

        var fieldIds = pendingExtensions.Select(x => x.Field.Id).Distinct().ToList();
        var existingExts = await _dbContext.LabelThermalFieldLegacyExtensions
            .Where(x => fieldIds.Contains(x.LabelThermalFieldId) && !x.IsDeleted)
            .ToDictionaryAsync(x => x.LabelThermalFieldId, ct);

        foreach (var (field, indentation) in pendingExtensions)
        {
            if (existingExts.TryGetValue(field.Id, out var ext))
            {
                ext.Indentation = indentation;
                ext.UpdatedAtUtc = DateTime.UtcNow;
                ext.UpdatedBy = actor;
            }
            else
            {
                _dbContext.LabelThermalFieldLegacyExtensions.Add(new LabelThermalFieldLegacyExtension
                {
                    CompanyId = template.CompanyId,
                    LabelThermalFieldId = field.Id,
                    Indentation = indentation,
                    CreatedBy = actor
                });
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = await BuildLabelTemplateLegacyDtoAsync(template, $"Se actualizaron {updatedCount} registros.", ct);
        return Result<LabelTemplateLegacyDto>.Success(dto);
    }

    private async Task<LabelTemplateLegacyDto> BuildLabelTemplateLegacyDtoAsync(
        LabelThermalTemplate template,
        string message,
        CancellationToken ct)
    {
        var activeFields = template.Fields
            .Where(f => f.Status != "ELIMINADO")
            .OrderBy(f => f.Id)
            .ToList();

        var fieldIds = activeFields.Select(f => f.Id).ToList();
        var indentations = fieldIds.Count > 0
            ? await _dbContext.LabelThermalFieldLegacyExtensions
                .Where(x => fieldIds.Contains(x.LabelThermalFieldId) && !x.IsDeleted)
                .ToDictionaryAsync(x => x.LabelThermalFieldId, x => x.Indentation, ct)
            : new Dictionary<int, decimal>();

        var mappedFields = activeFields.Select(f => new LabelTemplateFieldLegacyDto(
            f.Id,
            f.FieldName,
            f.PositionLeft,
            f.PositionTop,
            f.MeasurementUnit,
            f.Width,
            f.Height,
            f.TextAlignment,
            f.IsVisible,
            indentations.TryGetValue(f.Id, out var ind) ? ind : 0m,
            f.LineSpacing,
            f.FontSize)).ToList();

        return new LabelTemplateLegacyDto(
            template.Id,
            template.CompanyId,
            template.TemplateName,
            template.Status,
            template.IsDefault,
            mappedFields,
            message);
    }
}
