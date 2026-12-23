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

public partial class DirectDepositReimbursementService
{
    public async Task<Result<AdditionalViaticoDepositLegacyResultDto>> SaveAdditionalViaticoDepositLegacyAsync(
        SaveAdditionalViaticoDepositLegacyRequest request,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.TripAssignmentId <= 0)
            return Result<AdditionalViaticoDepositLegacyResultDto>.Failure("Debe especificar una solicitud de viáticos válida.");
        if (request.RequestedAmount <= 0m)
            return Result<AdditionalViaticoDepositLegacyResultDto>.Failure("El importe del viático adicional debe ser mayor a 0.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        AdditionalViaticoDeposit entity;
        if (request.Id is > 0)
        {
            var found = await _dbContext.AdditionalViaticoDeposits
                .FirstOrDefaultAsync(v => v.Id == request.Id.Value && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);
            if (found == null)
                return Result<AdditionalViaticoDepositLegacyResultDto>.Failure($"No se encontró la solicitud de viático adicional con ID {request.Id.Value}.");
            entity = found;
        }
        else
        {
            entity = new AdditionalViaticoDeposit
            {
                CompanyId = companyId,
                Folio = $"VIA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                Status = "ADICIONAL",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.AdditionalViaticoDeposits.Add(entity);
        }

        entity.TripAssignmentId = request.TripAssignmentId;
        entity.RequestDateUtc = request.RequestDate ?? DateTime.UtcNow;
        entity.RequestedAmount = Math.Round(request.RequestedAmount, 2, MidpointRounding.AwayFromZero);
        entity.ContingencyReason = string.IsNullOrWhiteSpace(request.ContingencyReason) ? "ADICIONAL" : request.ContingencyReason.Trim();
        entity.Justification = request.Justification?.Trim() ?? string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var msg = $"Deposito Adicional {entity.Id} Guardada";
        return Result<AdditionalViaticoDepositLegacyResultDto>.Success(new AdditionalViaticoDepositLegacyResultDto(
            entity.Id,
            entity.Folio,
            entity.CompanyId,
            entity.TripAssignmentId,
            entity.RequestedAmount,
            msg
        ));
    }

    public async Task<Result<string>> CancelAdditionalViaticoDepositLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<string>.Failure("ID de registro inválido.");

        var entity = await _dbContext.AdditionalViaticoDeposits
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<string>.Failure($"No se encontró la solicitud de viático adicional con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "CANCELADO";

        await _dbContext.SaveChangesAsync(cancellationToken);

        var msg = $"El registro <b>{id}</b> fue Cancelado!.";
        return Result<string>.Success(msg);
    }

    public async Task<Result<List<AdditionalViaticoDepositDto>>> GetAdditionalViaticosByTripAssignmentAsync(
        int tripAssignmentId,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.AdditionalViaticoDeposits
            .AsNoTracking()
            .Where(v => v.TripAssignmentId == tripAssignmentId && v.CompanyId == companyId && !v.IsDeleted)
            .OrderByDescending(v => v.RequestDateUtc)
            .Select(v => MapToDto(v))
            .ToListAsync(cancellationToken);

        return Result<List<AdditionalViaticoDepositDto>>.Success(list);
    }
}
