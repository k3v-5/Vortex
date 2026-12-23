using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService
{
    public async Task<Result<IReadOnlyList<ComputerAccessoryDto>>> GetComputerAccessoriesAsync(int companyId, string? accessoryType = null, string? status = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.ComputerAccessories.Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(accessoryType))
            query = query.Where(a => a.AccessoryType == accessoryType);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.Status == status);

        var list = await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync(ct);

        var dtos = list.Select(a => new ComputerAccessoryDto(
            a.Id,
            a.CompanyId,
            a.AccessoryType,
            a.Brand,
            a.Model,
            a.SerialNumber,
            a.Status,
            a.CommercialValue,
            a.PurchaseDate,
            a.CreatedAtUtc
        )).ToList();

        return Result<IReadOnlyList<ComputerAccessoryDto>>.Success(dtos);
    }

    public async Task<Result<ComputerAccessoryDto>> CreateComputerAccessoryAsync(CreateComputerAccessoryRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAccessoryDto>.Failure("La solicitud de periférico o accesorio es nula.");

        var acc = new ComputerAccessory
        {
            CompanyId = companyId,
            AccessoryType = request.AccessoryType.Trim().ToUpperInvariant(),
            Brand = request.Brand.Trim(),
            Model = request.Model?.Trim() ?? string.Empty,
            SerialNumber = request.SerialNumber?.Trim().ToUpperInvariant() ?? string.Empty,
            Status = "DISPONIBLE",
            CommercialValue = request.CommercialValue,
            PurchaseDate = request.PurchaseDate,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "IT_ADMIN"
        };

        _dbContext.ComputerAccessories.Add(acc);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerAccessoryDto(
            acc.Id,
            acc.CompanyId,
            acc.AccessoryType,
            acc.Brand,
            acc.Model,
            acc.SerialNumber,
            acc.Status,
            acc.CommercialValue,
            acc.PurchaseDate,
            acc.CreatedAtUtc
        );

        return Result<ComputerAccessoryDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ComputerAssignmentDto>>> GetComputerAssignmentsAsync(int companyId, int? workerId = null, string? status = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.ComputerAssignments.Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (workerId.HasValue && workerId.Value > 0)
            query = query.Where(a => a.WorkerId == workerId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.Status == status);

        var assignments = await query.OrderByDescending(a => a.AssignmentDate).ToListAsync(ct);
        var assetIds = assignments.Select(a => a.ComputerAssetId).Distinct().ToList();
        var assets = await _dbContext.ComputerAssets.Where(c => assetIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, ct);

        var dtos = assignments.Select(a =>
        {
            assets.TryGetValue(a.ComputerAssetId, out var asset);
            return new ComputerAssignmentDto(
                a.Id,
                a.CompanyId,
                a.WorkerId,
                a.WorkerName,
                a.ComputerAssetId,
                asset?.SerialNumber ?? "N/A",
                asset != null ? $"{asset.Brand} {asset.Model}" : "N/A",
                a.AssignmentDate,
                a.ReturnDate,
                a.Observations,
                a.IsAssignedToThirdParty,
                a.ThirdPartyName,
                a.Status,
                a.SignedResponsibilityToken,
                a.CreatedAtUtc
            );
        }).ToList();

        return Result<IReadOnlyList<ComputerAssignmentDto>>.Success(dtos);
    }

    public async Task<Result<ComputerAssignmentDto>> AssignComputerAssetAsync(AssignComputerAssetRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAssignmentDto>.Failure("La solicitud de asignación es nula.");

        var policy = _tenantPolicyProvider.GetPolicy<IItAssetsPolicy>(companyId);

        var activeCount = await _dbContext.ComputerAssignments.CountAsync(a =>
            a.CompanyId == companyId && a.WorkerId == request.WorkerId && a.Status == "ACTIVA" && !a.IsDeleted, ct);

        var maxAllowed = policy.GetMaxActiveAssignmentsPerWorker(companyId);
        if (activeCount >= maxAllowed)
            return Result<ComputerAssignmentDto>.Failure($"El colaborador ya cuenta con el número máximo de equipos asignados permitidos ({maxAllowed}).", "MAX_ASSIGNMENTS_REACHED");

        if (policy.RequireSignedDocumentForAssetAssignment(companyId) && string.IsNullOrWhiteSpace(request.SignedResponsibilityToken))
        {
            return Result<ComputerAssignmentDto>.Failure("La política corporativa exige un token criptográfico de responsiva firmada para autorizar la asignación.", "SIGNED_RESPONSIVE_TOKEN_REQUIRED");
        }

        var asset = await _dbContext.ComputerAssets.FirstOrDefaultAsync(c => c.Id == request.ComputerAssetId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (asset == null)
            return Result<ComputerAssignmentDto>.Failure($"No se encontró el equipo de cómputo con ID {request.ComputerAssetId}.");

        if (asset.Status == "ASIGNADO")
            return Result<ComputerAssignmentDto>.Failure($"El equipo de cómputo con serie '{asset.SerialNumber}' ya se encuentra asignado.");

        var assignment = new ComputerAssignment
        {
            CompanyId = companyId,
            WorkerId = request.WorkerId,
            WorkerName = request.WorkerName.Trim(),
            ComputerAssetId = request.ComputerAssetId,
            AssignmentDate = DateTime.UtcNow,
            Observations = request.Observations?.Trim() ?? string.Empty,
            IsAssignedToThirdParty = request.IsAssignedToThirdParty,
            ThirdPartyName = request.ThirdPartyName?.Trim(),
            Status = "ACTIVA",
            SignedResponsibilityToken = request.SignedResponsibilityToken,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "IT_ADMIN"
        };

        asset.Status = "ASIGNADO";
        asset.UpdatedAtUtc = DateTime.UtcNow;

        _dbContext.ComputerAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.WorkerId,
            assignment.WorkerName,
            assignment.ComputerAssetId,
            asset.SerialNumber,
            $"{asset.Brand} {asset.Model}",
            assignment.AssignmentDate,
            null,
            assignment.Observations,
            assignment.IsAssignedToThirdParty,
            assignment.ThirdPartyName,
            assignment.Status,
            assignment.SignedResponsibilityToken,
            assignment.CreatedAtUtc
        );

        return Result<ComputerAssignmentDto>.Success(dto);
    }

    public async Task<Result<ComputerAssignmentDto>> ReturnComputerAssetAsync(int assignmentId, ReturnComputerAssetRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<ComputerAssignmentDto>.Failure("La solicitud de devolución es nula.");

        var assignment = await _dbContext.ComputerAssignments.FirstOrDefaultAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (assignment == null)
            return Result<ComputerAssignmentDto>.Failure($"No se encontró la asignación con ID {assignmentId}.");

        if (assignment.Status != "ACTIVA")
            return Result<ComputerAssignmentDto>.Failure($"La asignación con ID {assignmentId} no se encuentra en estado ACTIVA (estado actual: {assignment.Status}).");

        var asset = await _dbContext.ComputerAssets.FirstOrDefaultAsync(c => c.Id == assignment.ComputerAssetId && c.CompanyId == companyId && !c.IsDeleted, ct);

        assignment.Status = "DEVUELTA";
        assignment.ReturnDate = DateTime.UtcNow;
        assignment.Observations = string.IsNullOrWhiteSpace(assignment.Observations)
            ? $"[Devolución]: {request.ReturnConditionNotes}"
            : $"{assignment.Observations} | [Devolución]: {request.ReturnConditionNotes}";
        assignment.UpdatedAtUtc = DateTime.UtcNow;

        if (asset != null)
        {
            asset.Status = string.IsNullOrWhiteSpace(request.AssetStatusAfterReturn) ? "DISPONIBLE" : request.AssetStatusAfterReturn;
            asset.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new ComputerAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.WorkerId,
            assignment.WorkerName,
            assignment.ComputerAssetId,
            asset?.SerialNumber ?? "N/A",
            asset != null ? $"{asset.Brand} {asset.Model}" : "N/A",
            assignment.AssignmentDate,
            assignment.ReturnDate,
            assignment.Observations,
            assignment.IsAssignedToThirdParty,
            assignment.ThirdPartyName,
            assignment.Status,
            assignment.SignedResponsibilityToken,
            assignment.CreatedAtUtc
        );

        return Result<ComputerAssignmentDto>.Success(dto);
    }
}
