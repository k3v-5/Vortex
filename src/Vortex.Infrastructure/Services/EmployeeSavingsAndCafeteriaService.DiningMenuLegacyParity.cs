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

public partial class EmployeeSavingsAndCafeteriaService
{
    public async Task<Result<CafeteriaDiningMenuItemDto>> GetDiningMenuItemLegacyByIdAsync(
        int id,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveCompanyId = ResolveCompanyId(companyId);
        var record = await _context.CafeteriaDiningMenuItemRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CompanyId == effectiveCompanyId && m.Id == id, cancellationToken);

        if (record == null)
        {
            return Result<CafeteriaDiningMenuItemDto>.Failure("Platillo de menú no encontrado.");
        }

        return Result<CafeteriaDiningMenuItemDto>.Success(new CafeteriaDiningMenuItemDto(
            record.Id,
            record.CompanyId,
            record.Name,
            record.Description,
            record.Price,
            record.PhotoPath,
            record.HasPhoto));
    }

    public async Task<Result<IReadOnlyList<CafeteriaDiningMenuItemDto>>> ListDiningMenuItemsLegacyAsync(
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveCompanyId = ResolveCompanyId(companyId);
        var list = await _context.CafeteriaDiningMenuItemRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == effectiveCompanyId)
            .OrderBy(m => m.Name)
            .Select(m => new CafeteriaDiningMenuItemDto(
                m.Id,
                m.CompanyId,
                m.Name,
                m.Description,
                m.Price,
                m.PhotoPath,
                m.HasPhoto))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CafeteriaDiningMenuItemDto>>.Success(list);
    }

    public async Task<Result<CafeteriaDiningMenuItemDto>> SaveDiningMenuItemLegacyAsync(
        SaveCafeteriaDiningMenuItemRequest request,
        string? user = null,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<CafeteriaDiningMenuItemDto>.Failure("El nombre del platillo es requerido.");
        }

        var effectiveCompanyId = ResolveCompanyId(companyId);
        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();

        if (request.Id is null or 0)
        {
            var newRecord = new CafeteriaDiningMenuItemRecord
            {
                CompanyId = effectiveCompanyId,
                Name = request.Name.Trim().ToUpperInvariant(),
                Description = request.Description?.Trim(),
                Price = request.Price,
                PhotoPath = request.PhotoPath,
                HasPhoto = !string.IsNullOrWhiteSpace(request.PhotoPath),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _context.CafeteriaDiningMenuItemRecords.AddAsync(newRecord, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<CafeteriaDiningMenuItemDto>.Success(new CafeteriaDiningMenuItemDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.Name,
                newRecord.Description,
                newRecord.Price,
                newRecord.PhotoPath,
                newRecord.HasPhoto));
        }
        else
        {
            var existing = await _context.CafeteriaDiningMenuItemRecords
                .FirstOrDefaultAsync(m => m.CompanyId == effectiveCompanyId && m.Id == request.Id.Value, cancellationToken);

            if (existing == null)
            {
                return Result<CafeteriaDiningMenuItemDto>.Failure("Platillo no encontrado para actualizar.");
            }

            existing.Name = request.Name.Trim().ToUpperInvariant();
            existing.Description = request.Description?.Trim();
            existing.Price = request.Price;
            if (!string.IsNullOrWhiteSpace(request.PhotoPath))
            {
                existing.PhotoPath = request.PhotoPath;
                existing.HasPhoto = true;
            }
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Result<CafeteriaDiningMenuItemDto>.Success(new CafeteriaDiningMenuItemDto(
                existing.Id,
                existing.CompanyId,
                existing.Name,
                existing.Description,
                existing.Price,
                existing.PhotoPath,
                existing.HasPhoto));
        }
    }

    public async Task<Result<string>> DeleteDiningMenuItemLegacyAsync(
        int id,
        string? user = null,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveCompanyId = ResolveCompanyId(companyId);
        var record = await _context.CafeteriaDiningMenuItemRecords
            .FirstOrDefaultAsync(m => m.CompanyId == effectiveCompanyId && m.Id == id, cancellationToken);

        if (record == null)
        {
            return Result<string>.Failure("Platillo no encontrado.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("¡Menú eliminado correctamente!");
    }

    public async Task<Result<string>> ClearDiningMenuItemPhotoLegacyAsync(
        int id,
        string? user = null,
        int? companyId = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveCompanyId = ResolveCompanyId(companyId);
        var record = await _context.CafeteriaDiningMenuItemRecords
            .FirstOrDefaultAsync(m => m.CompanyId == effectiveCompanyId && m.Id == id, cancellationToken);

        if (record == null)
        {
            return Result<string>.Failure("Platillo no encontrado.");
        }

        record.PhotoPath = null;
        record.HasPhoto = false;
        record.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Foto eliminada correctamente.");
    }
}
