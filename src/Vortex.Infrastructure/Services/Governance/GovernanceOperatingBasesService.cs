using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Governance;

public sealed class GovernanceOperatingBasesService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public GovernanceOperatingBasesService(VortexDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<List<OperatingBaseDto>>> GetOperatingBasesAsync(CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;

        var list = await _dbContext.OperatingBases
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .OrderBy(e => e.Code)
            .Select(e => new OperatingBaseDto(
                e.Id, e.CompanyId, e.Code, e.Name, e.Address, e.LocationCity, e.State,
                e.RadiusKm, e.IsRegionalHub, e.AccountingPrefix, e.Status, e.CreatedAtUtc,
                e.Order, e.LocalityId, e.StateId, e.ClientId, e.ClientName,
                e.Latitude, e.Longitude, e.CountryId, e.CountryName))
            .ToListAsync(cancellationToken);

        return Result<List<OperatingBaseDto>>.Success(list);
    }

    public async Task<Result<OperatingBaseDto>> GetOperatingBaseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var entity = await _dbContext.OperatingBases
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == id && !e.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<OperatingBaseDto>.Failure($"La terminal o base operativa con ID {id} no existe.");

        return Result<OperatingBaseDto>.Success(MapDto(entity));
    }

    public async Task<Result<OperatingBaseDto>> CreateOperatingBaseAsync(CreateOperatingBaseRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        if (await _dbContext.OperatingBases.AnyAsync(e => e.CompanyId == companyId && e.Code == request.Code && !e.IsDeleted, cancellationToken))
            return Result<OperatingBaseDto>.Failure($"Ya existe una terminal o base operativa con el código {request.Code}.");

        var entity = new OperatingBase
        {
            CompanyId = companyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            LocationCity = request.LocationCity.Trim(),
            State = request.State.Trim(),
            RadiusKm = request.RadiusKm,
            IsRegionalHub = request.IsRegionalHub,
            AccountingPrefix = request.AccountingPrefix.Trim(),
            Status = "ACTIVO",
            Order = request.Order,
            LocalityId = request.LocalityId,
            StateId = request.StateId,
            ClientId = request.ClientId,
            ClientName = request.ClientName?.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            CountryId = request.CountryId,
            CountryName = request.CountryName?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.OperatingBases.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<OperatingBaseDto>.Success(MapDto(entity));
    }

    public async Task<Result<OperatingBaseDto>> UpdateOperatingBaseAsync(int id, UpdateOperatingBaseRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var entity = await _dbContext.OperatingBases
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == id && !e.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<OperatingBaseDto>.Failure($"La terminal o base operativa con ID {id} no existe.");

        if (await _dbContext.OperatingBases.AnyAsync(e => e.CompanyId == companyId && e.Id != id && e.Code == request.Code && !e.IsDeleted, cancellationToken))
            return Result<OperatingBaseDto>.Failure($"Ya existe otra terminal o base operativa con el código {request.Code}.");

        entity.Code = request.Code.Trim().ToUpperInvariant();
        entity.Name = request.Name.Trim();
        entity.Address = request.Address.Trim();
        entity.LocationCity = request.LocationCity.Trim();
        entity.State = request.State.Trim();
        entity.RadiusKm = request.RadiusKm;
        entity.IsRegionalHub = request.IsRegionalHub;
        entity.AccountingPrefix = request.AccountingPrefix.Trim();
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim();
        entity.Order = request.Order;
        entity.LocalityId = request.LocalityId;
        entity.StateId = request.StateId;
        entity.ClientId = request.ClientId;
        entity.ClientName = request.ClientName?.Trim();
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.CountryId = request.CountryId;
        entity.CountryName = request.CountryName?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<OperatingBaseDto>.Success(MapDto(entity));
    }

    public async Task<Result<bool>> DeleteOperatingBaseAsync(int id, string user, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var entity = await _dbContext.OperatingBases
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == id && !e.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<bool>.Failure($"La terminal o base operativa con ID {id} no existe.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    private static OperatingBaseDto MapDto(OperatingBase entity) => new(
        entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Address, entity.LocationCity, entity.State,
        entity.RadiusKm, entity.IsRegionalHub, entity.AccountingPrefix, entity.Status, entity.CreatedAtUtc,
        entity.Order, entity.LocalityId, entity.StateId, entity.ClientId, entity.ClientName,
        entity.Latitude, entity.Longitude, entity.CountryId, entity.CountryName);
}
