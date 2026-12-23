using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityAndComplianceService
{
    public async Task<Result<IsoDocumentArchiveLocationDto>> CreateArchiveLocationAsync(
        CreateArchiveLocationRequest request,
        CancellationToken ct = default)
    {
        var validation = await _archiveLocationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<IsoDocumentArchiveLocationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var location = new IsoDocumentArchiveLocation
        {
            CompanyId = request.CompanyId,
            LocationCode = request.LocationCode,
            LocationName = request.LocationName,
            Description = request.Description,
            PhysicalBuilding = string.IsNullOrWhiteSpace(request.PhysicalBuilding) ? "Oficinas Centrales SGC" : request.PhysicalBuilding,
            RackOrVaultShelf = request.RackOrVaultShelf,
            IsCloudStorage = request.IsCloudStorage,
            StorageBucketUrl = request.StorageBucketUrl,
            Status = "ACTIVO"
        };

        _context.IsoDocumentArchiveLocations.Add(location);
        await _context.SaveChangesAsync(ct);

        return Result<IsoDocumentArchiveLocationDto>.Success(new IsoDocumentArchiveLocationDto(
            location.Id,
            location.CompanyId,
            location.LocationCode,
            location.LocationName,
            location.Description,
            location.PhysicalBuilding,
            location.RackOrVaultShelf,
            location.IsCloudStorage,
            location.StorageBucketUrl,
            location.Status
        ));
    }

    public async Task<Result<PagedResult<IsoDocumentArchiveLocationDto>>> GetArchiveLocationsPagedAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.IsoDocumentArchiveLocations
            .AsNoTracking()
            .Where(l => companyId == 0 || l.CompanyId == companyId);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderBy(l => l.LocationCode)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new IsoDocumentArchiveLocationDto(
                l.Id,
                l.CompanyId,
                l.LocationCode,
                l.LocationName,
                l.Description,
                l.PhysicalBuilding,
                l.RackOrVaultShelf,
                l.IsCloudStorage,
                l.StorageBucketUrl,
                l.Status
            ))
            .ToListAsync(ct);

        return Result<PagedResult<IsoDocumentArchiveLocationDto>>.Success(
            new PagedResult<IsoDocumentArchiveLocationDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<IsoDocumentUserPermissionDto>> GrantDocumentPermissionAsync(
        GrantDocumentPermissionRequest request,
        CancellationToken ct = default)
    {
        var validation = await _permissionValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<IsoDocumentUserPermissionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var existing = await _context.IsoDocumentUserPermissions
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId &&
                                      p.UserId == request.UserId &&
                                      p.DocumentId == request.DocumentId &&
                                      p.DepartmentId == request.DepartmentId, ct);

        if (existing != null)
        {
            existing.CanRead = request.CanRead;
            existing.CanDownloadPdf = request.CanDownloadPdf;
            existing.CanRequestPrintedCopy = request.CanRequestPrintedCopy;
            existing.CanApproveOrReview = request.CanApproveOrReview;
            existing.HasPricingAccess = request.HasPricingAccess;
            existing.Status = "ACTIVO";
            await _context.SaveChangesAsync(ct);

            return Result<IsoDocumentUserPermissionDto>.Success(new IsoDocumentUserPermissionDto(
                existing.Id,
                existing.CompanyId,
                existing.DocumentId,
                existing.DocumentCode,
                existing.DepartmentId,
                existing.DepartmentName,
                existing.UserId,
                existing.UserLogin,
                existing.UserFullName,
                existing.CanRead,
                existing.CanDownloadPdf,
                existing.CanRequestPrintedCopy,
                existing.CanApproveOrReview,
                existing.HasPricingAccess,
                existing.Status
            ));
        }

        var perm = new IsoDocumentUserPermission
        {
            CompanyId = request.CompanyId,
            DocumentId = request.DocumentId,
            DocumentCode = request.DocumentCode,
            DepartmentId = request.DepartmentId,
            DepartmentName = request.DepartmentName,
            UserId = request.UserId,
            UserLogin = request.UserLogin,
            UserFullName = request.UserFullName,
            CanRead = request.CanRead,
            CanDownloadPdf = request.CanDownloadPdf,
            CanRequestPrintedCopy = request.CanRequestPrintedCopy,
            CanApproveOrReview = request.CanApproveOrReview,
            HasPricingAccess = request.HasPricingAccess,
            Status = "ACTIVO"
        };

        _context.IsoDocumentUserPermissions.Add(perm);
        await _context.SaveChangesAsync(ct);

        return Result<IsoDocumentUserPermissionDto>.Success(new IsoDocumentUserPermissionDto(
            perm.Id,
            perm.CompanyId,
            perm.DocumentId,
            perm.DocumentCode,
            perm.DepartmentId,
            perm.DepartmentName,
            perm.UserId,
            perm.UserLogin,
            perm.UserFullName,
            perm.CanRead,
            perm.CanDownloadPdf,
            perm.CanRequestPrintedCopy,
            perm.CanApproveOrReview,
            perm.HasPricingAccess,
            perm.Status
        ));
    }

    public async Task<Result<PagedResult<IsoDocumentUserPermissionDto>>> GetDocumentPermissionsPagedAsync(
        int companyId,
        int? userId,
        int? documentId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.IsoDocumentUserPermissions
            .AsNoTracking()
            .Where(p => companyId == 0 || p.CompanyId == companyId);

        if (userId.HasValue && userId.Value > 0)
            query = query.Where(p => p.UserId == userId.Value);

        if (documentId.HasValue && documentId.Value > 0)
            query = query.Where(p => p.DocumentId == documentId.Value);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.UserFullName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new IsoDocumentUserPermissionDto(
                p.Id,
                p.CompanyId,
                p.DocumentId,
                p.DocumentCode,
                p.DepartmentId,
                p.DepartmentName,
                p.UserId,
                p.UserLogin,
                p.UserFullName,
                p.CanRead,
                p.CanDownloadPdf,
                p.CanRequestPrintedCopy,
                p.CanApproveOrReview,
                p.HasPricingAccess,
                p.Status
            ))
            .ToListAsync(ct);

        return Result<PagedResult<IsoDocumentUserPermissionDto>>.Success(
            new PagedResult<IsoDocumentUserPermissionDto>(items, totalItems, pageNumber, pageSize));
    }
}
