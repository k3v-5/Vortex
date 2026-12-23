using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<InternalYardHostlerMovementLegacyDto>>> QueryInternalYardHostlerMovementsLegacyAsync(
        int companyId,
        string? search = null,
        string? status = null,
        string? movementType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<InternalYardHostlerMovementLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.InternalYardHostlerMovementRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(movementType) && !string.Equals(movementType.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.MovementType == movementType.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.Folio.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.YardName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.TrailerOrContainerCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.HostlerUnitCode.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var rows = await query.OrderByDescending(x => x.RequestedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<InternalYardHostlerMovementLegacyDto>>.Success(rows.Select(MapHostlerDto).ToList());
    }

    public async Task<Result<InternalYardHostlerMovementLegacyDto>> SaveInternalYardHostlerMovementLegacyAsync(
        SaveInternalYardHostlerMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveInternalYardHostlerMovementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InternalYardHostlerMovementLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "SAME_ORIGIN_AND_DESTINATION_SPOT");

        var folio = request.Folio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = await _context.InternalYardHostlerMovementRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Folio == folio, ct);

        if (entity == null)
        {
            entity = new InternalYardHostlerMovementRecord
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                YardName = request.YardName.Trim(),
                TrailerOrContainerCode = request.TrailerOrContainerCode.Trim().ToUpperInvariant(),
                OriginSpot = request.OriginSpot.Trim().ToUpperInvariant(),
                DestinationSpot = request.DestinationSpot.Trim().ToUpperInvariant(),
                HostlerUnitCode = request.HostlerUnitCode.Trim().ToUpperInvariant(),
                HostlerDriverName = request.HostlerDriverName.Trim(),
                MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "ANDEN" : request.MovementType.Trim().ToUpperInvariant(),
                Status = string.IsNullOrWhiteSpace(request.Status) ? "SOLICITADO" : request.Status.Trim().ToUpperInvariant(),
                Priority = string.IsNullOrWhiteSpace(request.Priority) ? "NORMAL" : request.Priority.Trim().ToUpperInvariant(),
                RequestedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.InternalYardHostlerMovementRecords.Add(entity);
        }
        else
        {
            entity.YardName = request.YardName.Trim();
            entity.TrailerOrContainerCode = request.TrailerOrContainerCode.Trim().ToUpperInvariant();
            entity.OriginSpot = request.OriginSpot.Trim().ToUpperInvariant();
            entity.DestinationSpot = request.DestinationSpot.Trim().ToUpperInvariant();
            entity.HostlerUnitCode = request.HostlerUnitCode.Trim().ToUpperInvariant();
            entity.HostlerDriverName = request.HostlerDriverName.Trim();
            entity.MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? entity.MovementType : request.MovementType.Trim().ToUpperInvariant();
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.Priority = string.IsNullOrWhiteSpace(request.Priority) ? entity.Priority : request.Priority.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<InternalYardHostlerMovementLegacyDto>.Success(MapHostlerDto(entity));
    }

    public async Task<Result<List<InternationalTransferMovementLegLegacyDto>>> QueryInternationalTransferLegsLegacyAsync(
        int companyId,
        int? orderId = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<InternationalTransferMovementLegLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.InternationalTransferMovementLegRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (orderId.HasValue && orderId.Value > 0)
            query = query.Where(x => x.OrderId == orderId.Value);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.SegmentStatus == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.OrderId).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<List<InternationalTransferMovementLegLegacyDto>>.Success(rows.Select(MapTransferLegDto).ToList());
    }

    public async Task<Result<InternationalTransferMovementLegLegacyDto>> SaveInternationalTransferLegLegacyAsync(
        SaveInternationalTransferLegLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveInternationalTransferLegLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InternationalTransferMovementLegLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new InternationalTransferMovementLegRecord
        {
            CompanyId = request.CompanyId,
            OrderId = request.OrderId,
            Trailer1Code = request.Trailer1Code.Trim().ToUpperInvariant(),
            Trailer2Code = request.Trailer2Code.Trim().ToUpperInvariant(),
            OriginLocalityId = request.OriginLocalityId,
            OriginLocalityName = request.OriginLocalityName.Trim(),
            DestinationLocalityId = request.DestinationLocalityId,
            DestinationLocalityName = request.DestinationLocalityName.Trim(),
            TransferSegmentId = request.TransferSegmentId,
            SegmentDescription = request.SegmentDescription.Trim(),
            SegmentStatus = "ASIGNADO",
            AssignedAtUtc = request.AssignedAtUtc ?? DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _context.InternationalTransferMovementLegRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<InternationalTransferMovementLegLegacyDto>.Success(MapTransferLegDto(entity));
    }

    public async Task<Result<InternationalTransferMovementLegLegacyDto>> CompleteInternationalTransferLegLegacyAsync(
        CompleteInternationalTransferLegLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.LegRecordId <= 0)
            return Result<InternationalTransferMovementLegLegacyDto>.Failure("CompanyId y LegRecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.InternationalTransferMovementLegRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.LegRecordId, ct);
        if (entity == null)
            return Result<InternationalTransferMovementLegLegacyDto>.Failure("No se encontró el tramo de movimiento transfer.", "NOT_FOUND");
        if (entity.SegmentStatus == "COMPLETADO")
            return Result<InternationalTransferMovementLegLegacyDto>.Failure("El tramo transfer ya cuenta con fecha fin registrada.", "TRANSFER_LEG_ALREADY_COMPLETED");
        if (request.CompletedAtUtc < entity.AssignedAtUtc)
            return Result<InternationalTransferMovementLegLegacyDto>.Failure("La fecha fin no puede ser menor a la fecha de asignación.", "INVALID_END_TIMESTAMP");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.SegmentStatus = "COMPLETADO";
        entity.CompletedAtUtc = request.CompletedAtUtc;
        entity.CompletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<InternationalTransferMovementLegLegacyDto>.Success(MapTransferLegDto(entity));
    }

    private static InternalYardHostlerMovementLegacyDto MapHostlerDto(InternalYardHostlerMovementRecord e) =>
        new(
            e.Id, e.CompanyId, e.Folio, e.YardName, e.TrailerOrContainerCode, e.OriginSpot, e.DestinationSpot,
            e.HostlerUnitCode, e.HostlerDriverName, e.MovementType, e.RequestedAtUtc, e.Status, e.Priority);

    private static InternationalTransferMovementLegLegacyDto MapTransferLegDto(InternationalTransferMovementLegRecord e) =>
        new(
            e.Id, e.CompanyId, e.OrderId, e.Trailer1Code, e.Trailer2Code,
            e.OriginLocalityId, e.OriginLocalityName, e.DestinationLocalityId, e.DestinationLocalityName,
            e.TransferSegmentId, e.SegmentDescription, e.SegmentStatus, e.AssignedAtUtc, e.CompletedAtUtc, e.CompletedBy);
}
