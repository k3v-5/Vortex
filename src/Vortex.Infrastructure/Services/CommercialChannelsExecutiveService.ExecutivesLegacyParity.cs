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

public partial class CommercialChannelsExecutiveService
{
    public async Task<Result<IReadOnlyList<AccountExecutiveStretchOptionDto>>> GetExecutiveStretchOptionsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AccountExecutiveStretchOptionDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.CommercialAgreementStretches
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId)
            .OrderBy(s => s.StretchName)
            .Select(s => new AccountExecutiveStretchOptionDto(s.Id, s.StretchName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountExecutiveStretchOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<AccountExecutiveRelationshipLegacyDto>>> ListExecutiveRelationshipsLegacyAsync(
        int companyId,
        string? filter,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AccountExecutiveRelationshipLegacyDto>>.Failure("Empresa requerida.");

        var rels = await _dbContext.AccountExecutiveRelationships
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .OrderBy(r => r.ExecutiveName)
            .ToListAsync(ct);

        var exts = await _dbContext.AccountExecutiveLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId)
            .ToDictionaryAsync(e => e.AccountExecutiveRelationshipId, ct);

        var userIds = exts.Values.Select(e => e.SystemUserId).Where(id => id > 0).Distinct().ToList();
        var users = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted && userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Username, ct);

        var list = rels.Select(r =>
        {
            exts.TryGetValue(r.Id, out var ext);
            var userName = ext != null && users.TryGetValue(ext.SystemUserId, out var un) ? un : string.Empty;
            return MapExecutiveLegacyDto(r, ext, userName);
        });

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            list = list.Where(x =>
                x.ExecutiveName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ClientBusinessName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ExecutiveCode.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return Result<IReadOnlyList<AccountExecutiveRelationshipLegacyDto>>.Success(list.ToList());
    }

    public async Task<Result<AccountExecutiveRelationshipLegacyDto>> GetExecutiveRelationshipLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Empresa requerida.");

        var rel = await _dbContext.AccountExecutiveRelationships
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);

        if (rel is null)
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Relación ejecutivo-cliente no encontrada.");

        var ext = await _dbContext.AccountExecutiveLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AccountExecutiveRelationshipId == rel.Id, ct);

        var userName = ext != null && ext.SystemUserId > 0
            ? await _dbContext.SystemUsers.IgnoreQueryFilters().AsNoTracking()
                .Where(u => !u.IsDeleted && u.Id == ext.SystemUserId)
                .Select(u => u.Username)
                .FirstOrDefaultAsync(ct) ?? string.Empty
            : string.Empty;

        return Result<AccountExecutiveRelationshipLegacyDto>.Success(MapExecutiveLegacyDto(rel, ext, userName));
    }

    public async Task<Result<AccountExecutiveRelationshipLegacyDto>> SaveExecutiveRelationshipLegacyAsync(
        int companyId,
        SaveAccountExecutiveLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Empresa requerida.");
        if (request.EmployeeId <= 0)
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Trabajador ejecutivo requerido.");
        if (request.ClientBeneficiaryId <= 0)
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Cliente beneficiario requerido.");
        if (request.AllowedHours < 0m)
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Las horas permitidas no pueden ser negativas.");

        var duplicateExists = await (
            from ext in _dbContext.AccountExecutiveLegacyExtensions.IgnoreQueryFilters()
            join rel in _dbContext.AccountExecutiveRelationships.IgnoreQueryFilters()
                on ext.AccountExecutiveRelationshipId equals rel.Id
            where !ext.IsDeleted && !rel.IsDeleted
                && ext.CompanyId == companyId && rel.CompanyId == companyId
                && ext.EmployeeId == request.EmployeeId
                && rel.ClientId == request.ClientBeneficiaryId
                && rel.Id != request.Id
            select rel.Id).AnyAsync(ct);

        if (duplicateExists)
        {
            return Result<AccountExecutiveRelationshipLegacyDto>.Failure(
                "La Relación Trabajador-Cliente que ha elegido ya existe en la base de datos");
        }

        var employee = await _dbContext.Employees.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == request.EmployeeId, ct);
        var customer = await _dbContext.Customers.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.ClientBeneficiaryId, ct);
        var sysUser = request.SystemUserId > 0
            ? await _dbContext.SystemUsers.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.Id == request.SystemUserId, ct)
            : null;

        var execName = !string.IsNullOrWhiteSpace(employee?.FullName)
            ? employee.FullName
            : (request.ExecutiveName?.Trim() ?? string.Empty);
        var clientName = !string.IsNullOrWhiteSpace(customer?.TradeName)
            ? customer.TradeName
            : (!string.IsNullOrWhiteSpace(customer?.LegalName)
                ? customer.LegalName
                : (request.ClientBusinessName?.Trim() ?? string.Empty));
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        AccountExecutiveRelationship? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.AccountExecutiveRelationships.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.Id, ct);
            if (entity is null)
                return Result<AccountExecutiveRelationshipLegacyDto>.Failure("Relación ejecutivo-cliente no encontrada.");

            entity.ExecutiveName = execName;
            entity.ClientId = request.ClientBeneficiaryId;
            entity.ClientBusinessName = clientName;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new AccountExecutiveRelationship
            {
                CompanyId = companyId,
                ExecutiveCode = employee?.EmployeeNumber ?? $"EJ-{request.EmployeeId}",
                ExecutiveName = execName,
                ExecutiveEmail = employee?.Email ?? string.Empty,
                ClientId = request.ClientBeneficiaryId,
                ClientBusinessName = clientName,
                AssignmentDateUtc = now,
                Status = "VIGENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.AccountExecutiveRelationships.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var extension = await _dbContext.AccountExecutiveLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AccountExecutiveRelationshipId == entity.Id, ct);

        if (extension is null)
        {
            extension = new AccountExecutiveLegacyExtension
            {
                CompanyId = companyId,
                AccountExecutiveRelationshipId = entity.Id,
                EmployeeId = request.EmployeeId,
                EmployeeFullName = execName,
                SystemUserId = request.SystemUserId,
                RouteStretchId = request.RouteStretchId,
                AllowedHours = request.AllowedHours,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.AccountExecutiveLegacyExtensions.AddAsync(extension, ct);
        }
        else
        {
            extension.EmployeeId = request.EmployeeId;
            extension.EmployeeFullName = execName;
            extension.SystemUserId = request.SystemUserId;
            extension.RouteStretchId = request.RouteStretchId;
            extension.AllowedHours = request.AllowedHours;
            extension.UpdatedAtUtc = now;
            extension.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<AccountExecutiveRelationshipLegacyDto>.Success(
            MapExecutiveLegacyDto(entity, extension, sysUser?.Username ?? string.Empty, "Registro guardado correctamente."));
    }

    public async Task<Result<string>> DeleteExecutiveRelationshipLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var rel = await _dbContext.AccountExecutiveRelationships.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (rel is null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        rel.IsDeleted = true;
        rel.Status = "INACTIVO";
        rel.DeletedAtUtc = now;
        rel.DeletedBy = actor;

        var ext = await _dbContext.AccountExecutiveLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AccountExecutiveRelationshipId == rel.Id, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.Status = "INACTIVO";
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado.");
    }

    private static AccountExecutiveRelationshipLegacyDto MapExecutiveLegacyDto(
        AccountExecutiveRelationship rel,
        AccountExecutiveLegacyExtension? ext,
        string userName,
        string? message = null) =>
        new(
            rel.Id,
            rel.CompanyId,
            rel.ExecutiveCode,
            rel.ExecutiveName,
            ext?.EmployeeId ?? 0,
            ext?.SystemUserId ?? 0,
            userName,
            rel.ClientId,
            rel.ClientBusinessName,
            ext?.RouteStretchId,
            ext?.AllowedHours ?? 0m,
            rel.Status,
            message);
}
