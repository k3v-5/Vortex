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

public partial class EquipmentChecklistService
{
    public async Task<Result<ContainerInventoryLegacyDetailDto>> UpdateContainerEntryDateLegacyAsync(
        int companyId,
        int id,
        UpdateContainerEntryDateLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<ContainerInventoryLegacyDetailDto>.Failure("Identificador inválido.");

        var container = await _dbContext.YardContainerInventories.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (container == null)
            return Result<ContainerInventoryLegacyDetailDto>.Failure("Contenedor no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        container.EntryDateUtc = request.EntryDateUtc;
        container.UpdatedAtUtc = DateTime.UtcNow;
        container.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.ContainerInventoryLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.YardContainerInventoryId == container.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        return Result<ContainerInventoryLegacyDetailDto>.Success(MapContainerLegacyDto(container, ext));
    }

    public async Task<Result<string>> CancelContainerLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador inválido.");

        var container = await _dbContext.YardContainerInventories.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (container == null)
            return Result<string>.Failure("Contenedor no encontrado.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        container.Status = "CANCELADO";
        container.IsDeleted = true;
        container.DeletedAtUtc = now;
        container.DeletedBy = actor;
        container.UpdatedAtUtc = now;
        container.UpdatedBy = actor;

        var ext = await _dbContext.ContainerInventoryLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.YardContainerInventoryId == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"El registro <b>{id}</b> fue Cancelado!.");
    }

    public async Task<Result<IReadOnlyList<ContainerInventoryAttachmentDto>>> GetContainerAttachmentsLegacyAsync(
        int companyId,
        int containerId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || containerId <= 0)
            return Result<IReadOnlyList<ContainerInventoryAttachmentDto>>.Failure("Contenedor requerido.");

        var items = await _dbContext.ContainerInventoryAttachments
            .IgnoreQueryFilters()
            .Where(a => a.CompanyId == companyId && a.YardContainerInventoryId == containerId && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Select(a => new ContainerInventoryAttachmentDto(
                a.Id, a.YardContainerInventoryId, a.FileName, a.FileUrl,
                a.ContentType, a.SizeBytes, a.CreatedAtUtc, a.CreatedBy))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ContainerInventoryAttachmentDto>>.Success(items);
    }

    public async Task<Result<ContainerInventoryAttachmentDto>> AddContainerAttachmentLegacyAsync(
        int companyId,
        int containerId,
        AddContainerAttachmentLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || containerId <= 0 || string.IsNullOrWhiteSpace(request.FileName))
            return Result<ContainerInventoryAttachmentDto>.Failure("Datos de archivo inválidos.");

        var exists = await _dbContext.YardContainerInventories.IgnoreQueryFilters()
            .AnyAsync(c => c.Id == containerId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (!exists)
            return Result<ContainerInventoryAttachmentDto>.Failure("Contenedor no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var item = new ContainerInventoryAttachment
        {
            CompanyId = companyId,
            YardContainerInventoryId = containerId,
            FileName = request.FileName.Trim(),
            FileUrl = request.FileUrl?.Trim() ?? string.Empty,
            ContentType = !string.IsNullOrWhiteSpace(request.ContentType) ? request.ContentType.Trim() : "application/pdf",
            SizeBytes = request.SizeBytes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.ContainerInventoryAttachments.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ContainerInventoryAttachmentDto>.Success(new ContainerInventoryAttachmentDto(
            item.Id, item.YardContainerInventoryId, item.FileName, item.FileUrl,
            item.ContentType, item.SizeBytes, item.CreatedAtUtc, item.CreatedBy));
    }

    public async Task<Result<string>> DeleteContainerAttachmentLegacyAsync(
        int companyId,
        int containerId,
        int attachmentId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || containerId <= 0 || attachmentId <= 0)
            return Result<string>.Failure("Identificador de adjunto inválido.");

        var item = await _dbContext.ContainerInventoryAttachments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == attachmentId && a.YardContainerInventoryId == containerId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
        if (item == null)
            return Result<string>.Failure("Archivo adjunto no encontrado.");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Archivo eliminado correctamente");
    }
}
