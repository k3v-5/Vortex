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

public partial class ExecutiveBiService
{
    public async Task<Result<CancellationReasonLegacyResponse>> GetCancellationReasonLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.OperationCancellationReasonLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

        if (item == null)
        {
            return Result<CancellationReasonLegacyResponse>.Failure("Motivo de cancelación no encontrado.");
        }

        return Result<CancellationReasonLegacyResponse>.Success(new CancellationReasonLegacyResponse(
            item.Id,
            item.Descripcion,
            item.Estatus));
    }

    public async Task<Result<IReadOnlyList<CancellationReasonLegacyResponse>>> ListCancellationReasonsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.OperationCancellationReasonLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.Descripcion)
            .Select(x => new CancellationReasonLegacyResponse(
                x.Id,
                x.Descripcion,
                x.Estatus))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CancellationReasonLegacyResponse>>.Success(list);
    }

    public async Task<Result<CancellationReasonLegacyOperationResult>> SaveCancellationReasonLegacyAsync(
        int companyId,
        SaveCancellationReasonLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Descripcion))
        {
            return Result<CancellationReasonLegacyOperationResult>.Failure("La descripción del motivo es requerida.");
        }

        string desc = request.Descripcion.Trim().ToUpperInvariant();
        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();

        if (request.Id > 0)
        {
            var existing = await _dbContext.OperationCancellationReasonLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId, cancellationToken);

            if (existing == null)
            {
                return Result<CancellationReasonLegacyOperationResult>.Failure("No se pudo guardar, por favor contacte a soporte");
            }

            if (existing.ComentariosSistema == "IN_USE")
            {
                return Result<CancellationReasonLegacyOperationResult>.Failure("El motivo de cancelación ya ha sido utilizado, no es posible modificarlo.");
            }

            existing.Descripcion = desc;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CancellationReasonLegacyOperationResult>.Success(new CancellationReasonLegacyOperationResult(true, "Guardado Correctamente", existing.Id));
        }
        else
        {
            var newRecord = new OperationCancellationReasonLegacyRecord
            {
                CompanyId = companyId,
                Descripcion = desc,
                Estatus = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.OperationCancellationReasonLegacyRecords.AddAsync(newRecord, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CancellationReasonLegacyOperationResult>.Success(new CancellationReasonLegacyOperationResult(true, "Guardado Correctamente", newRecord.Id));
        }
    }

    public async Task<Result<string>> DeleteCancellationReasonLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.OperationCancellationReasonLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, cancellationToken);

        if (record == null)
        {
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");
        }

        if (record.ComentariosSistema == "IN_USE")
        {
            return Result<string>.Failure("El motivo de cancelación ya ha sido utilizado, no es posible eliminarlo.");
        }

        record.IsDeleted = true;
        record.Estatus = "ELIMINADO";
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Eliminado Correctamente");
    }
}
