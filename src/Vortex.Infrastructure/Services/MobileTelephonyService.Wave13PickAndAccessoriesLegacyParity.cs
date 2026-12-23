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

public partial class MobileTelephonyService
{
    public async Task<Result<IReadOnlyList<TelephonyCatalogItemWave13Dto>>> LookupTelephonyCatalogWave13Async(
        int companyId, string catalogKind, string? filter = null, CancellationToken ct = default)
    {
        var kind = (catalogKind ?? "ACCESSORIES").Trim().ToUpperInvariant();
        var term = filter?.Trim() ?? string.Empty;

        if (kind == "DEVICES" || kind == "EQUIPOS")
        {
            var q = _dbContext.MobileTelephonyDevices.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
            if (!string.IsNullOrEmpty(term)) q = q.Where(x => x.Imei.Contains(term) || x.Model.Contains(term) || x.Brand.Contains(term));
            var list = await q.Take(200)
                .Select(x => new TelephonyCatalogItemWave13Dto(x.Id, "EQUIPO", x.Imei, $"{x.Brand} {x.Model}", x.Status))
                .ToListAsync(ct);
            return Result<IReadOnlyList<TelephonyCatalogItemWave13Dto>>.Success(list);
        }

        if (kind == "ASSIGNMENTS" || kind == "ASIGNACIONES")
        {
            var q = _dbContext.MobileTelephonyAssignments.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
            if (!string.IsNullOrEmpty(term)) q = q.Where(x => x.AssignmentFolio.Contains(term) || x.EmployeeFullName.Contains(term));
            var list = await q.Take(200)
                .Select(x => new TelephonyCatalogItemWave13Dto(x.Id, "ASIGNACION", x.AssignmentFolio, x.EmployeeFullName, x.Status))
                .ToListAsync(ct);
            return Result<IReadOnlyList<TelephonyCatalogItemWave13Dto>>.Success(list);
        }

        var accQ = _dbContext.MobileTelephonyAccessories.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (!string.IsNullOrEmpty(term)) accQ = accQ.Where(x => x.SerialNumber.Contains(term) || x.AccessoryType.Contains(term));
        var accessories = await accQ.Take(200)
            .Select(x => new TelephonyCatalogItemWave13Dto(x.Id, "ACCESORIO", x.SerialNumber, $"{x.AccessoryType} {x.Brand}", x.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<TelephonyCatalogItemWave13Dto>>.Success(accessories);
    }

    public async Task<Result<int>> AssignAccessoriesToTelephonyWave13Async(
        int companyId, AssignTelephonyAccessoriesWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var assignment = await _dbContext.MobileTelephonyAssignments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.AssignmentId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (assignment == null)
            return Result<int>.Failure("Resguardo de telefonia no encontrado.", "TELEPHONY_ASSIGNMENT_NOT_FOUND");

        var count = 0;
        foreach (var accessoryId in request.AccessoryIds.Distinct())
        {
            var acc = await _dbContext.MobileTelephonyAccessories
                .FirstOrDefaultAsync(x => x.Id == accessoryId && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (acc == null) continue;

            _dbContext.MobileTelephonyAssignmentAccessories.Add(new MobileTelephonyAssignmentAccessory
            {
                CompanyId = companyId,
                AssignmentId = assignment.Id,
                AccessoryId = acc.Id,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
            acc.CurrentAssignmentId = assignment.Id;
            acc.Status = "ASIGNADO";
            count++;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(count);
    }
}
