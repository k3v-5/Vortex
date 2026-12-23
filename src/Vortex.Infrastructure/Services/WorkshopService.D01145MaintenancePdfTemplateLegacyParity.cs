using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<List<MaintenanceOrderPdfTemplateLinkLegacyDto>>> ListMaintenanceOrderPdfTemplatesLegacyAsync(
        int companyId,
        int? orderTypeId = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveCompanyId(companyId > 0 ? companyId : null);
        var query = _dbContext.MaintenanceOrderPdfTemplateLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Status == "ACTIVO" && x.OriginModule == "ORDEN_MTTO");

        if (orderTypeId is > 0)
            query = query.Where(x => x.OrderTypeId == orderTypeId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<MaintenanceOrderPdfTemplateLinkLegacyDto>>.Success(rows.Select(MapMttoPdfTemplateDto).ToList());
    }

    public async Task<Result<MaintenanceOrderPdfTemplateLinkLegacyDto>> AssignMaintenanceOrderPdfTemplateLegacyAsync(
        AssignMaintenanceOrderPdfTemplateLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AssignMaintenanceOrderPdfTemplateLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<MaintenanceOrderPdfTemplateLinkLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveCompanyId(request.CompanyId > 0 ? request.CompanyId : null);
        var dup = await _dbContext.MaintenanceOrderPdfTemplateLinkRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                && x.OrderTypeId == request.OrderTypeId && x.TemplateId == request.TemplateId, ct);
        if (dup)
            return Result<MaintenanceOrderPdfTemplateLinkLegacyDto>.Failure("La plantilla ya está asignada a este tipo de orden de mantenimiento.", "DUPLICATE_TEMPLATE_LINK");

        var entity = new MaintenanceOrderPdfTemplateLinkRecord
        {
            CompanyId = companyId,
            OrderTypeId = request.OrderTypeId,
            OrderTypeName = request.OrderTypeName.Trim(),
            TemplateId = request.TemplateId,
            TemplateType = request.TemplateType.Trim(),
            TemplateCode = request.TemplateCode.Trim(),
            OriginModule = "ORDEN_MTTO",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _dbContext.MaintenanceOrderPdfTemplateLinkRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<MaintenanceOrderPdfTemplateLinkLegacyDto>.Success(MapMttoPdfTemplateDto(entity));
    }

    public async Task<Result<bool>> DeleteMaintenanceOrderPdfTemplateLegacyAsync(
        int companyId,
        int linkId,
        string user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveCompanyId(companyId > 0 ? companyId : null);
        var entity = await _dbContext.MaintenanceOrderPdfTemplateLinkRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == linkId, ct);
        if (entity == null)
            return Result<bool>.Failure("Relación de plantilla de orden de mantenimiento no encontrada.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "INACTIVO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static MaintenanceOrderPdfTemplateLinkLegacyDto MapMttoPdfTemplateDto(MaintenanceOrderPdfTemplateLinkRecord x) => new(
        x.Id, x.CompanyId, x.OrderTypeId, x.OrderTypeName, x.TemplateId,
        x.TemplateType, x.TemplateCode, x.OriginModule, x.Status);
}
