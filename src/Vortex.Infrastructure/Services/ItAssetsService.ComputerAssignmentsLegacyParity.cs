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

public partial class ItAssetsService
{
    public async Task<Result<ComputerAssignmentLegacyDto>> SaveComputerAssignmentLegacyAsync(
        SaveComputerAssignmentLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAssignmentLegacyDto>.Failure("La solicitud de asignación de equipo no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<ComputerAssignmentLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (request.WorkerId <= 0 && !request.IsAssignedToThirdParty)
            return Result<ComputerAssignmentLegacyDto>.Failure("Debe seleccionar un trabajador válido para la asignación.");

        if (request.ComputerAssetId <= 0)
            return Result<ComputerAssignmentLegacyDto>.Failure("Debe seleccionar un equipo de cómputo válido.");

        ComputerAssignment? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.ComputerAssignments
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<ComputerAssignmentLegacyDto>.Failure($"No se encontró la asignación de equipo con ID {request.Id.Value}.");

            entity.WorkerId = request.WorkerId;
            entity.WorkerName = request.WorkerName?.Trim() ?? string.Empty;
            entity.ComputerAssetId = request.ComputerAssetId;
            entity.AssignmentDate = request.AssignmentDate;
            entity.ReturnDate = request.ReturnDate;
            entity.Observations = request.Observations?.Trim() ?? string.Empty;
            entity.IsAssignedToThirdParty = request.IsAssignedToThirdParty;
            entity.ThirdPartyName = request.ThirdPartyName?.Trim();
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVA" : request.Status.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new ComputerAssignment
            {
                CompanyId = request.CompanyId,
                WorkerId = request.WorkerId,
                WorkerName = request.WorkerName?.Trim() ?? string.Empty,
                ComputerAssetId = request.ComputerAssetId,
                AssignmentDate = request.AssignmentDate != default ? request.AssignmentDate : DateTime.UtcNow,
                ReturnDate = request.ReturnDate,
                Observations = request.Observations?.Trim() ?? string.Empty,
                IsAssignedToThirdParty = request.IsAssignedToThirdParty,
                ThirdPartyName = request.ThirdPartyName?.Trim(),
                Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVA" : request.Status.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _dbContext.ComputerAssignments.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerAssignmentLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.WorkerId,
            entity.WorkerName,
            entity.ComputerAssetId,
            entity.AssignmentDate,
            entity.ReturnDate,
            entity.Observations,
            entity.IsAssignedToThirdParty,
            entity.ThirdPartyName,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<ComputerAssignmentLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteComputerAssignmentLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _dbContext.ComputerAssignments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró la asignación de equipo con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {id} fue Eliminado!.");
    }

    public async Task<Result<ComputerAssignmentLegacyDto>> GetComputerAssignmentByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<ComputerAssignmentLegacyDto>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.ComputerAssignments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<ComputerAssignmentLegacyDto>.Failure($"No se encontró la asignación de equipo con ID {id}.");

        var dto = new ComputerAssignmentLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.WorkerId,
            entity.WorkerName,
            entity.ComputerAssetId,
            entity.AssignmentDate,
            entity.ReturnDate,
            entity.Observations,
            entity.IsAssignedToThirdParty,
            entity.ThirdPartyName,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<ComputerAssignmentLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ComputerAssignmentLegacyDto>>> GetComputerAssignmentsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ComputerAssignmentLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _dbContext.ComputerAssignments
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new ComputerAssignmentLegacyDto(
                x.Id,
                x.CompanyId,
                x.WorkerId,
                x.WorkerName,
                x.ComputerAssetId,
                x.AssignmentDate,
                x.ReturnDate,
                x.Observations,
                x.IsAssignedToThirdParty,
                x.ThirdPartyName,
                x.Status,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ComputerAssignmentLegacyDto>>.Success(list);
    }
}
