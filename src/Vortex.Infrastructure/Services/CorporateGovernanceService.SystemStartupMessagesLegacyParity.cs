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

public partial class CorporateGovernanceService
{
    public async Task<Result<SystemStartupMessageDto>> GetSystemStartupMessageLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.SystemStartupMessageRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<SystemStartupMessageDto>.Failure("Mensaje de inicio no encontrado.");
        }

        return Result<SystemStartupMessageDto>.Success(new SystemStartupMessageDto(
            record.Id,
            record.CompanyId,
            record.Message,
            record.ValidFromUtc,
            record.ValidToUtc,
            record.Priority,
            record.Status));
    }

    public async Task<Result<IReadOnlyList<SystemStartupMessageDto>>> ListSystemStartupMessagesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.SystemStartupMessageRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.Status == "ACTIVO")
            .OrderByDescending(m => m.Id)
            .Select(m => new SystemStartupMessageDto(
                m.Id,
                m.CompanyId,
                m.Message,
                m.ValidFromUtc,
                m.ValidToUtc,
                m.Priority,
                m.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SystemStartupMessageDto>>.Success(list);
    }

    public async Task<Result<SystemStartupMessageDto>> SaveSystemStartupMessageLegacyAsync(
        int companyId,
        SaveSystemStartupMessageRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return Result<SystemStartupMessageDto>.Failure("El mensaje es requerido.");
        }

        string normalizedPriority = string.IsNullOrWhiteSpace(request.Priority)
            ? "MUY IMPORTANTE"
            : request.Priority.Trim().ToUpperInvariant();

        if (request.Id is null or 0)
        {
            var newRecord = new SystemStartupMessageRecord
            {
                CompanyId = companyId,
                Message = request.Message.Trim(),
                ValidFromUtc = request.ValidFromUtc ?? DateTime.UtcNow,
                ValidToUtc = request.ValidToUtc ?? DateTime.UtcNow.AddDays(7),
                Priority = normalizedPriority,
                Status = "ACTIVO",
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.SystemStartupMessageRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<SystemStartupMessageDto>.Success(new SystemStartupMessageDto(
                newRecord.Id,
                newRecord.CompanyId,
                newRecord.Message,
                newRecord.ValidFromUtc,
                newRecord.ValidToUtc,
                newRecord.Priority,
                newRecord.Status));
        }
        else
        {
            var existing = await _dbContext.SystemStartupMessageRecords
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<SystemStartupMessageDto>.Failure("Mensaje no encontrado para actualizar.");
            }

            existing.Message = request.Message.Trim();
            existing.ValidFromUtc = request.ValidFromUtc ?? existing.ValidFromUtc;
            existing.ValidToUtc = request.ValidToUtc ?? existing.ValidToUtc;
            existing.Priority = normalizedPriority;
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<SystemStartupMessageDto>.Success(new SystemStartupMessageDto(
                existing.Id,
                existing.CompanyId,
                existing.Message,
                existing.ValidFromUtc,
                existing.ValidToUtc,
                existing.Priority,
                existing.Status));
        }
    }

    public async Task<Result<string>> DeleteSystemStartupMessageLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.SystemStartupMessageRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Mensaje no encontrado.");
        }

        record.Status = "ELIMINADO";
        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro eliminado.");
    }
}
