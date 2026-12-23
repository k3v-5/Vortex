using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthAndQualityService
{
    public async Task<Result<IncidentAgreementCatalogItemDto>> GetIncidentAgreementCatalogByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _context.HealthAndQualityLookupItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && l.CategoryGroup == "ACUERDO_INCIDENCIA" && !l.IsDeleted, cancellationToken);

        if (item == null)
            return Result<IncidentAgreementCatalogItemDto>.Failure("El acuerdo especificado no existe.");

        int currentCompany = _tenantContext?.CurrentCompanyId ?? 0;
        if (currentCompany > 0 && item.CompanyId != 0 && item.CompanyId != currentCompany)
            return Result<IncidentAgreementCatalogItemDto>.Failure("No tiene autorización para consultar acuerdos de otra empresa.");

        return Result<IncidentAgreementCatalogItemDto>.Success(new IncidentAgreementCatalogItemDto(
            item.Id,
            item.CompanyId,
            item.Name,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy,
            item.UpdatedAtUtc,
            item.UpdatedBy
        ));
    }

    public async Task<Result<PagedResult<IncidentAgreementCatalogItemDto>>> GetIncidentAgreementCatalogPagedAsync(
        int companyId,
        int? id,
        string? name,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        int resolvedCompanyId = companyId > 0 ? companyId : (_tenantContext?.CurrentCompanyId ?? 0);

        var query = _context.HealthAndQualityLookupItems
            .AsNoTracking()
            .Where(l => l.CategoryGroup == "ACUERDO_INCIDENCIA" && !l.IsDeleted && l.Status == "ACTIVO");

        if (resolvedCompanyId > 0)
            query = query.Where(l => l.CompanyId == resolvedCompanyId || l.CompanyId == 0);

        if (id.HasValue && id.Value > 0)
            query = query.Where(l => l.Id == id.Value);

        if (!string.IsNullOrWhiteSpace(name))
        {
            string cleanName = name.Trim().ToLower();
            query = query.Where(l => l.Name.ToLower().Contains(cleanName));
        }

        var totalItems = await query.CountAsync(cancellationToken);
        int page = pageNumber > 0 ? pageNumber : 1;
        int size = pageSize > 0 ? pageSize : 20;

        var items = await query
            .OrderBy(l => l.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(l => new IncidentAgreementCatalogItemDto(
                l.Id,
                l.CompanyId,
                l.Name,
                l.Description,
                l.Status,
                l.CreatedAtUtc,
                l.CreatedBy,
                l.UpdatedAtUtc,
                l.UpdatedBy
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<IncidentAgreementCatalogItemDto>>.Success(
            new PagedResult<IncidentAgreementCatalogItemDto>(items, totalItems, page, size));
    }

    public async Task<Result<IncidentAgreementCatalogItemDto>> SaveIncidentAgreementCatalogItemAsync(
        SaveIncidentAgreementCatalogRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<IncidentAgreementCatalogItemDto>.Failure("Favor de capturar el Nombre");

        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<IncidentAgreementCatalogItemDto>.Failure("Favor de capturar la Descripción");

        int targetCompanyId = request.CompanyId > 0
            ? request.CompanyId
            : (_tenantContext?.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        string currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";

        HealthAndQualityLookupItem item;

        if (request.Id <= 0)
        {
            string code = $"ACU-{DateTime.UtcNow:yyyyMMdd}-{DateTime.UtcNow.Ticks % 10000:D4}";
            item = new HealthAndQualityLookupItem
            {
                CompanyId = targetCompanyId,
                CategoryGroup = "ACUERDO_INCIDENCIA",
                Code = code,
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Status = "ACTIVO",
                IsRevisionCheck = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.HealthAndQualityLookupItems.Add(item);
        }
        else
        {
            var existing = await _context.HealthAndQualityLookupItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CategoryGroup == "ACUERDO_INCIDENCIA" && !l.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<IncidentAgreementCatalogItemDto>.Failure("El acuerdo especificado no existe.");

            if (targetCompanyId > 0 && existing.CompanyId != 0 && existing.CompanyId != targetCompanyId)
                return Result<IncidentAgreementCatalogItemDto>.Failure("No tiene autorización para modificar acuerdos de otra empresa.");

            existing.Name = request.Name.Trim();
            existing.Description = request.Description.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            item = existing;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<IncidentAgreementCatalogItemDto>.Success(new IncidentAgreementCatalogItemDto(
            item.Id,
            item.CompanyId,
            item.Name,
            item.Description,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy,
            item.UpdatedAtUtc,
            item.UpdatedBy
        ));
    }

    public async Task<Result<bool>> DeleteIncidentAgreementCatalogItemAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("Favor de seleccionar un registro.");

        var item = await _context.HealthAndQualityLookupItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.Id == id && l.CategoryGroup == "ACUERDO_INCIDENCIA" && !l.IsDeleted, cancellationToken);

        if (item == null)
            return Result<bool>.Failure("El acuerdo especificado no existe.");

        int currentCompany = _tenantContext?.CurrentCompanyId ?? 0;
        if (currentCompany > 0 && item.CompanyId != 0 && item.CompanyId != currentCompany)
            return Result<bool>.Failure("No tiene autorización para eliminar acuerdos de otra empresa.");

        bool isReferencedInAgreements = await _context.WorkerIncidentAgreements
            .AnyAsync(a => !a.IsDeleted && (a.IncidentCategory == item.Name || a.SettlementTerms.Contains(item.Name)), cancellationToken);

        if (isReferencedInAgreements || item.Status == "UTILIZADO")
        {
            return Result<bool>.Failure("No es posible eliminar un acuerdo si ya fue utilizado anteriormente.");
        }

        string currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";
        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = currentUser;
        item.Status = "BAJA";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<WorkerIncidentAgreementDto>> GetIncidentAgreementByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var agreement = await _context.WorkerIncidentAgreements
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

        if (agreement == null)
            return Result<WorkerIncidentAgreementDto>.Failure("El acta de acuerdo no existe.");

        int currentCompany = _tenantContext?.CurrentCompanyId ?? 0;
        if (currentCompany > 0 && agreement.CompanyId != currentCompany)
            return Result<WorkerIncidentAgreementDto>.Failure("No tiene autorización para consultar actas de otra empresa.");

        return Result<WorkerIncidentAgreementDto>.Success(new WorkerIncidentAgreementDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.WorkerId,
            agreement.WorkerEmployeeNumber,
            agreement.WorkerFullName,
            agreement.IncidentDate,
            agreement.AgreementDate,
            agreement.IncidentCategory,
            agreement.DescriptionOfFacts,
            agreement.SettlementTerms,
            agreement.HumanResourcesRepresentative,
            agreement.UnionRepresentative,
            agreement.Status
        ));
    }

    public async Task<Result<bool>> DeleteIncidentAgreementAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("Favor de seleccionar un registro.");

        var agreement = await _context.WorkerIncidentAgreements
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, cancellationToken);

        if (agreement == null)
            return Result<bool>.Failure("El acta de acuerdo no existe.");

        int currentCompany = _tenantContext?.CurrentCompanyId ?? 0;
        if (currentCompany > 0 && agreement.CompanyId != currentCompany)
            return Result<bool>.Failure("No tiene autorización para eliminar actas de otra empresa.");

        if (agreement.Status == "FIRMADO" || agreement.Status == "APLICADO")
        {
            return Result<bool>.Failure("No es posible eliminar un acuerdo si ya fue utilizado anteriormente.");
        }

        string currentUser = _tenantContext?.CurrentUser ?? "SYSTEM";
        agreement.IsDeleted = true;
        agreement.DeletedAtUtc = DateTime.UtcNow;
        agreement.DeletedBy = currentUser;
        agreement.Status = "BAJA";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
