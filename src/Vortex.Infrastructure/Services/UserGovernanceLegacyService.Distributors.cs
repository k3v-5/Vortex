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

public partial class UserGovernanceLegacyService
{
    public async Task<Result<IReadOnlyList<DistributorPortalCredentialDto>>> ListDistributorPortalUsersAsync(
        int companyId,
        string? search,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DistributorPortalCredentialDto>>.Failure("Empresa requerida.", "VALIDATION");

        var query = _db.DistributorPortalCredentials
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.DistributorName.ToUpper().Contains(term) ||
                x.DistributorCode.ToUpper().Contains(term) ||
                x.PortalUsername.ToUpper().Contains(term));
        }

        var rows = await query.OrderBy(x => x.DistributorName).ThenBy(x => x.PortalUsername).ToListAsync(ct);
        return Result<IReadOnlyList<DistributorPortalCredentialDto>>.Success(rows.Select(MapDistributorDto).ToList());
    }

    public async Task<Result<DistributorPortalCredentialDto>> SaveDistributorPortalUserAsync(
        SaveDistributorPortalCredentialRequest request,
        CancellationToken ct = default)
    {
        var vr = await _distributorValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<DistributorPortalCredentialDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var distributor = await _db.DistributionCenters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.Id == request.DistributorId && !c.IsDeleted, ct);

        if (distributor == null)
            return Result<DistributorPortalCredentialDto>.Failure("Distribuidor no encontrado en la empresa.", "NOT_FOUND");

        var portalUsername = request.PortalUsername.Trim();
        var normUser = portalUsername.ToUpperInvariant();
        var actor = NormalizeActor(request.ActorUser);

        var conflict = await _db.DistributorPortalCredentials
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x =>
                x.CompanyId == request.CompanyId &&
                x.DistributorId != request.DistributorId &&
                x.PortalUsername.ToUpper() == normUser &&
                !x.IsDeleted, ct);

        if (conflict != null)
            return Result<DistributorPortalCredentialDto>.Failure(
                $"El usuario portal '{portalUsername}' ya está asignado a otro distribuidor.",
                "DISTRIBUTOR_USERNAME_CONFLICT");

        var entity = await _db.DistributorPortalCredentials
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.DistributorId == request.DistributorId && !x.IsDeleted, ct);

        if (entity == null)
        {
            if (string.IsNullOrWhiteSpace(request.Password))
                return Result<DistributorPortalCredentialDto>.Failure("La contraseña es obligatoria al registrar usuario de distribuidor.", "VALIDATION");

            entity = new DistributorPortalCredential
            {
                CompanyId = request.CompanyId,
                DistributorId = distributor.Id,
                DistributorCode = distributor.Code,
                DistributorName = distributor.CommercialName,
                PortalUsername = portalUsername,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                PortalAccessEnabled = request.PortalAccessEnabled,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.DistributorPortalCredentials.Add(entity);
        }
        else
        {
            entity.DistributorCode = distributor.Code;
            entity.DistributorName = distributor.CommercialName;
            entity.PortalUsername = portalUsername;
            entity.PortalAccessEnabled = request.PortalAccessEnabled;
            if (!string.IsNullOrWhiteSpace(request.Password))
                entity.PasswordHash = _passwordHasher.HashPassword(request.Password);
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return Result<DistributorPortalCredentialDto>.Success(MapDistributorDto(entity));
    }

    private static DistributorPortalCredentialDto MapDistributorDto(DistributorPortalCredential x) => new(
        x.Id,
        x.CompanyId,
        x.DistributorId,
        x.DistributorCode,
        x.DistributorName,
        x.PortalUsername,
        x.PortalAccessEnabled,
        x.Status);
}
