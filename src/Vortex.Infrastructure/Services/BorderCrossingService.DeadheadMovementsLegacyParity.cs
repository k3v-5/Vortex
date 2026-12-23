using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BorderCrossingService
{
    public async Task<Result<DeadheadMovementOperationResult>> MarkDeadheadMovementLegacyAsync(
        MarkDeadheadMovementLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<DeadheadMovementOperationResult>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (request.IdMovimientoTransfer <= 0)
        {
            return Result<DeadheadMovementOperationResult>.Failure("Identificador de movimiento transfer requerido.", "INVALID_TRANSFER_ID");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;

        var existing = await _dbContext.BorderCrossingDeadheadMovementRecords
            .FirstOrDefaultAsync(x => x.IdMovimientoTransfer == request.IdMovimientoTransfer && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);

        if (existing != null)
        {
            existing.EsFalso = true;
            existing.FechaMovimientoEnFalso = DateTime.UtcNow;
            existing.UserMovimientoEnFalso = actor;
            existing.Motivo = request.Motivo ?? existing.Motivo;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DeadheadMovementOperationResult>.Success(
                new DeadheadMovementOperationResult(true, existing.Id, "Movimiento transfer marcado en falso correctamente."));
        }

        var record = new BorderCrossingDeadheadMovementRecord
        {
            IdMovimientoTransfer = request.IdMovimientoTransfer,
            IdViaje = request.IdViaje,
            IdTracto = request.IdTracto,
            IdOperador = request.IdOperador,
            EsFalso = true,
            FechaMovimientoEnFalso = DateTime.UtcNow,
            UserMovimientoEnFalso = actor,
            Motivo = request.Motivo,
            CompanyId = request.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        await _dbContext.BorderCrossingDeadheadMovementRecords.AddAsync(record, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<DeadheadMovementOperationResult>.Success(
            new DeadheadMovementOperationResult(true, record.Id, "Movimiento transfer marcado en falso correctamente."));
    }
}
