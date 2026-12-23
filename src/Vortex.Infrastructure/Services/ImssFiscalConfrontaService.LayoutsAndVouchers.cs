using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService
{
    public async Task<Result<List<GenericLayoutMasterDto>>> GetLayoutMastersAsync(int companyId)
    {

        var items = await _context.GenericLayoutMasters
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.LayoutCode)
            .Select(x => new GenericLayoutMasterDto(
                x.Id,
                x.CompanyId,
                x.LayoutCode,
                x.Name,
                x.Category,
                x.TargetEntity,
                x.FileFormat,
                x.Delimiter,
                x.HasHeaderRow,
                x.TotalFieldsConfigured,
                x.IsActive,
                x.Description))
            .ToListAsync();

        return Result<List<GenericLayoutMasterDto>>.Success(items);
    }

    public async Task<Result<GenericLayoutMasterDto>> CreateLayoutMasterAsync(CreateGenericLayoutMasterRequest request, int companyId)
    {
        var existing = await _context.GenericLayoutMasters
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.LayoutCode == request.LayoutCode && !x.IsDeleted);

        if (existing != null)
        {
            if (!request.OverwriteIfExists)
            {
                return Result<GenericLayoutMasterDto>.Failure("El Layout ya fue registrado. Si desea reemplazarlo active la casilla de \"reemplazar layout si existe\".", "DUPLICATE_CODE");
            }

            existing.Name = request.Name;
            existing.Category = request.Category;
            existing.TargetEntity = request.TargetEntity;
            existing.FileFormat = request.FileFormat;
            existing.Delimiter = request.Delimiter;
            existing.HasHeaderRow = request.HasHeaderRow;
            existing.Description = request.Description;
            existing.UpdatedAtUtc = System.DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Result<GenericLayoutMasterDto>.Success(new GenericLayoutMasterDto(
                existing.Id,
                existing.CompanyId,
                existing.LayoutCode,
                existing.Name,
                existing.Category,
                existing.TargetEntity,
                existing.FileFormat,
                existing.Delimiter,
                existing.HasHeaderRow,
                existing.TotalFieldsConfigured,
                existing.IsActive,
                existing.Description));
        }

        var layout = new GenericLayoutMaster
        {
            CompanyId = companyId,
            LayoutCode = request.LayoutCode,
            Name = request.Name,
            Category = request.Category,
            TargetEntity = request.TargetEntity,
            FileFormat = request.FileFormat,
            Delimiter = request.Delimiter,
            HasHeaderRow = request.HasHeaderRow,
            TotalFieldsConfigured = 0,
            IsActive = true,
            Description = request.Description,
            CreatedAtUtc = System.DateTime.UtcNow
        };

        _context.GenericLayoutMasters.Add(layout);
        await _context.SaveChangesAsync();

        return Result<GenericLayoutMasterDto>.Success(new GenericLayoutMasterDto(
            layout.Id,
            layout.CompanyId,
            layout.LayoutCode,
            layout.Name,
            layout.Category,
            layout.TargetEntity,
            layout.FileFormat,
            layout.Delimiter,
            layout.HasHeaderRow,
            layout.TotalFieldsConfigured,
            layout.IsActive,
            layout.Description));
    }

    public async Task<Result<List<GenericLayoutFieldMappingDto>>> GetLayoutFieldMappingsAsync(int companyId, int layoutMasterId)
    {

        var items = await _context.GenericLayoutFieldMappings
            .Where(x => x.CompanyId == companyId && x.LayoutMasterId == layoutMasterId)
            .OrderBy(x => x.ColumnIndex)
            .Select(x => new GenericLayoutFieldMappingDto(
                x.Id,
                x.CompanyId,
                x.LayoutMasterId,
                x.FieldName,
                x.TargetColumnName,
                x.ColumnIndex,
                x.DataType,
                x.IsRequired,
                x.DefaultValue ?? string.Empty,
                x.ValidationRegex ?? string.Empty,
                x.TransformationRule ?? string.Empty))
            .ToListAsync();

        return Result<List<GenericLayoutFieldMappingDto>>.Success(items);
    }

    public async Task<Result<GenericLayoutFieldMappingDto>> CreateLayoutFieldMappingAsync(CreateGenericLayoutFieldMappingRequest request, int companyId)
    {
        var policy = _policyProvider.GetPolicy<IImssFiscalAuditPolicy>(companyId);

        var currentColumns = await _context.GenericLayoutFieldMappings
            .CountAsync(x => x.CompanyId == companyId && x.LayoutMasterId == request.LayoutMasterId);

        if (currentColumns >= policy.MaximumAllowedLayoutColumns)
        {
            return Result<GenericLayoutFieldMappingDto>.Failure("LAYOUT_COLUMNS_EXCEEDED", $"El layout excede el límite permitido de {policy.MaximumAllowedLayoutColumns} columnas.");
        }

        var mapping = new GenericLayoutFieldMapping
        {
            CompanyId = companyId,
            LayoutMasterId = request.LayoutMasterId,
            FieldName = request.FieldName,
            TargetColumnName = request.TargetColumnName,
            ColumnIndex = request.ColumnIndex,
            DataType = request.DataType,
            IsRequired = request.IsRequired,
            DefaultValue = request.DefaultValue,
            ValidationRegex = request.ValidationRegex,
            TransformationRule = request.TransformationRule
        };

        _context.GenericLayoutFieldMappings.Add(mapping);

        var parent = await _context.GenericLayoutMasters.FirstOrDefaultAsync(x => x.Id == request.LayoutMasterId && x.CompanyId == companyId);
        if (parent != null)
        {
            parent.TotalFieldsConfigured++;
        }

        await _context.SaveChangesAsync();

        return Result<GenericLayoutFieldMappingDto>.Success(new GenericLayoutFieldMappingDto(
            mapping.Id,
            mapping.CompanyId,
            mapping.LayoutMasterId,
            mapping.FieldName,
            mapping.TargetColumnName,
            mapping.ColumnIndex,
            mapping.DataType,
            mapping.IsRequired,
            mapping.DefaultValue ?? string.Empty,
            mapping.ValidationRegex ?? string.Empty,
            mapping.TransformationRule ?? string.Empty));
    }

    public async Task<Result<List<FiscalVoucherConceptDto>>> GetVoucherConceptsAsync(int companyId)
    {

        var items = await _context.FiscalVoucherConcepts
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.ConceptCode)
            .Select(x => new FiscalVoucherConceptDto(
                x.Id,
                x.CompanyId,
                x.ConceptCode,
                x.SatClaveProdServ,
                x.SatClaveUnidad,
                x.Name,
                x.Description,
                x.DefaultUnitPriceMxn,
                x.DefaultVatRate,
                x.DefaultRetentionVatRate,
                x.DefaultRetentionIsrRate,
                x.AppliesToFreight,
                x.IsActive))
            .ToListAsync();

        return Result<List<FiscalVoucherConceptDto>>.Success(items);
    }

    public async Task<Result<FiscalVoucherConceptDto>> CreateVoucherConceptAsync(CreateFiscalVoucherConceptRequest request, int companyId)
    {
        var exists = await _context.FiscalVoucherConcepts.AnyAsync(x => x.CompanyId == companyId && x.ConceptCode == request.ConceptCode);
        if (exists)
            return Result<FiscalVoucherConceptDto>.Failure("DUPLICATE_CODE", $"Ya existe un concepto con código '{request.ConceptCode}'.");

        var concept = new FiscalVoucherConcept
        {
            CompanyId = companyId,
            ConceptCode = request.ConceptCode,
            SatClaveProdServ = request.SatClaveProdServ,
            SatClaveUnidad = request.SatClaveUnidad,
            Name = request.Name,
            Description = request.Description,
            DefaultUnitPriceMxn = request.DefaultUnitPriceMxn,
            DefaultVatRate = request.DefaultVatRate,
            DefaultRetentionVatRate = request.DefaultRetentionVatRate,
            DefaultRetentionIsrRate = request.DefaultRetentionIsrRate,
            AppliesToFreight = request.AppliesToFreight,
            IsActive = true
        };

        _context.FiscalVoucherConcepts.Add(concept);
        await _context.SaveChangesAsync();

        return Result<FiscalVoucherConceptDto>.Success(new FiscalVoucherConceptDto(
            concept.Id,
            concept.CompanyId,
            concept.ConceptCode,
            concept.SatClaveProdServ,
            concept.SatClaveUnidad,
            concept.Name,
            concept.Description,
            concept.DefaultUnitPriceMxn,
            concept.DefaultVatRate,
            concept.DefaultRetentionVatRate,
            concept.DefaultRetentionIsrRate,
            concept.AppliesToFreight,
            concept.IsActive));
    }
}
