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

public partial class ProcurementWorkflowService
{
    public async Task<Result<IReadOnlyList<WarrantyProviderLegacyDto>>> ListWarrantyProvidersLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<WarrantyProviderLegacyDto>>.Failure("Empresa requerida.");

        var providers = await _dbContext.ProcurementWarrantyProviders
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .OrderByDescending(p => p.Id)
            .ToListAsync(ct);

        var extensions = await _dbContext.WarrantyProviderLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .ToDictionaryAsync(e => e.ProcurementWarrantyProviderId, ct);

        var dtos = providers.Select(p =>
        {
            extensions.TryGetValue(p.Id, out var ext);
            return new WarrantyProviderLegacyDto(
                p.Id,
                p.CompanyId,
                p.VendorName,
                ext?.ContactName ?? string.Empty,
                p.ContactPhone,
                ext?.Address ?? string.Empty,
                p.ContactEmail,
                p.Status);
        }).ToList();

        return Result<IReadOnlyList<WarrantyProviderLegacyDto>>.Success(dtos);
    }

    public async Task<Result<WarrantyProviderLegacyDto>> GetWarrantyProviderLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<WarrantyProviderLegacyDto>.Failure("Empresa requerida.");
        var provider = await _dbContext.ProcurementWarrantyProviders
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id, ct);

        if (provider is null)
            return Result<WarrantyProviderLegacyDto>.Failure("Proveedor de garantía no encontrado.");

        var ext = await _dbContext.WarrantyProviderLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ProcurementWarrantyProviderId == id, ct);

        return Result<WarrantyProviderLegacyDto>.Success(new WarrantyProviderLegacyDto(
            provider.Id,
            provider.CompanyId,
            provider.VendorName,
            ext?.ContactName ?? string.Empty,
            provider.ContactPhone,
            ext?.Address ?? string.Empty,
            provider.ContactEmail,
            provider.Status));
    }

    public async Task<Result<WarrantyProviderLegacyDto>> SaveWarrantyProviderLegacyAsync(
        SaveWarrantyProviderLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<WarrantyProviderLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.VendorName))
            return Result<WarrantyProviderLegacyDto>.Failure("El nombre del proveedor de garantía es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        ProcurementWarrantyProvider? provider = request.Id > 0
            ? await _dbContext.ProcurementWarrantyProviders.FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.Id, ct)
            : null;

        if (request.Id > 0 && provider is null)
            return Result<WarrantyProviderLegacyDto>.Failure("Proveedor de garantía no encontrado.");

        if (provider is null)
        {
            provider = new ProcurementWarrantyProvider
            {
                CompanyId = request.CompanyId,
                VendorId = 0,
                WarrantyPolicyFolio = $"GAR-{DateTime.UtcNow:yyyyMMddHHmmss}",
                CoverageType = "GARANTIAS",
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.ProcurementWarrantyProviders.Add(provider);
        }

        provider.VendorName = request.VendorName.Trim();
        provider.ContactPhone = request.ContactPhone?.Trim() ?? string.Empty;
        provider.ContactEmail = request.ContactEmail?.Trim() ?? string.Empty;
        provider.UpdatedAtUtc = DateTime.UtcNow;
        provider.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.WarrantyProviderLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.ProcurementWarrantyProviderId == provider.Id, ct);

        if (ext is null)
        {
            ext = new WarrantyProviderLegacyExtension
            {
                CompanyId = request.CompanyId,
                ProcurementWarrantyProviderId = provider.Id,
                CreatedBy = actor
            };
            _dbContext.WarrantyProviderLegacyExtensions.Add(ext);
        }

        ext.ContactName = request.ContactName?.Trim() ?? string.Empty;
        ext.Address = request.Address?.Trim() ?? string.Empty;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<WarrantyProviderLegacyDto>.Success(new WarrantyProviderLegacyDto(
            provider.Id,
            provider.CompanyId,
            provider.VendorName,
            ext.ContactName,
            provider.ContactPhone,
            ext.Address,
            provider.ContactEmail,
            provider.Status));
    }

    public async Task<Result<string>> DeleteWarrantyProviderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var provider = await _dbContext.ProcurementWarrantyProviders
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id, ct);

        if (provider is null)
            return Result<string>.Failure("Proveedor de garantía no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        provider.IsDeleted = true;
        provider.DeletedAtUtc = DateTime.UtcNow;
        provider.DeletedBy = actor;
        provider.Status = "DELETED";

        var ext = await _dbContext.WarrantyProviderLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ProcurementWarrantyProviderId == id, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue Eliminado!.");
    }
}
