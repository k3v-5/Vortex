using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<DriverPayrollSettlementDto>> AuthorizeSettlementAsync(AuthorizeDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _authValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverPayrollSettlementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var settlement = await _context.DriverPayrollSettlements
            .Include(s => s.Bonuses)
            .Include(s => s.Expenses)
            .Include(s => s.DocumentAudits)
            .FirstOrDefaultAsync(s => s.Id == dto.SettlementId && !s.IsDeleted, cancellationToken);

        if (settlement == null)
            return Result<DriverPayrollSettlementDto>.Failure($"No se encontró la liquidación con ID {dto.SettlementId}.");

        if (settlement.Status == DriverPayrollSettlementStatus.Authorized || settlement.Status == DriverPayrollSettlementStatus.DisbursedSpei)
            return Result<DriverPayrollSettlementDto>.Failure("La liquidación ya se encuentra autorizada o dispersada.");

        if (settlement.Status == DriverPayrollSettlementStatus.Cancelled)
            return Result<DriverPayrollSettlementDto>.Failure("No se puede autorizar una liquidación cancelada.");

        var policy = _policyProvider.GetPolicy<IDriverSettlementPayrollPolicy>(settlement.CompanyId);
        if (!policy.ValidateSettlementAuthorization(settlement, out var validationError))
            return Result<DriverPayrollSettlementDto>.Failure(validationError);

        if (dto.IsSecondLevelApproval || policy.RequiresDualAuthorizationForDisbursement)
        {
            settlement.SecondAuthorizedByUser = dto.AuthorizedByUser;
            settlement.SecondAuthorizedAtUtc = DateTime.UtcNow;
            settlement.Status = DriverPayrollSettlementStatus.Authorized;
        }
        else
        {
            settlement.AuthorizedByUser = dto.AuthorizedByUser;
            settlement.AuthorizedAtUtc = DateTime.UtcNow;
            settlement.Status = DriverPayrollSettlementStatus.Authorized;
        }

        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = dto.AuthorizedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<DriverPayrollSettlementDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<DriverPayrollSettlementDto>> RevokeSettlementAsync(RevokeDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _revokeValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverPayrollSettlementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var settlement = await _context.DriverPayrollSettlements
            .FirstOrDefaultAsync(s => s.Id == dto.SettlementId && !s.IsDeleted, cancellationToken);

        if (settlement == null)
            return Result<DriverPayrollSettlementDto>.Failure($"No se encontró la liquidación con ID {dto.SettlementId}.");

        if (settlement.Status == DriverPayrollSettlementStatus.DisbursedSpei || settlement.Status == DriverPayrollSettlementStatus.StampedCfdi)
            return Result<DriverPayrollSettlementDto>.Failure("No se puede revocar una liquidación que ya fue dispersada por SPEI o timbrada ante el SAT.");

        settlement.Status = DriverPayrollSettlementStatus.UnderReview;
        settlement.RevokedByUser = dto.RevokedByUser;
        settlement.RevokedAtUtc = DateTime.UtcNow;
        settlement.RevocationReason = dto.RevocationReason;
        settlement.AuthorizedByUser = null;
        settlement.AuthorizedAtUtc = null;
        settlement.SecondAuthorizedByUser = null;
        settlement.SecondAuthorizedAtUtc = null;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = dto.RevokedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<DriverPayrollSettlementDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<bool>> CancelSettlementAsync(CancelDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _cancelValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<bool>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var settlement = await _context.DriverPayrollSettlements
            .FirstOrDefaultAsync(s => s.Id == dto.SettlementId && !s.IsDeleted, cancellationToken);

        if (settlement == null)
            return Result<bool>.Failure($"No se encontró la liquidación con ID {dto.SettlementId}.");

        if (settlement.Status == DriverPayrollSettlementStatus.DisbursedSpei || settlement.Status == DriverPayrollSettlementStatus.StampedCfdi)
            return Result<bool>.Failure("No se puede cancelar una liquidación ya pagada o timbrada.");

        settlement.Status = DriverPayrollSettlementStatus.Cancelled;
        settlement.CancellationReason = dto.CancellationReason;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = dto.User;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<DriverPayrollSettlementDto>> StampCfdiAsync(int id, int companyId, string user, CancellationToken cancellationToken = default)
    {
        var settlement = await _context.DriverPayrollSettlements
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted, cancellationToken);

        if (settlement == null)
            return Result<DriverPayrollSettlementDto>.Failure($"No se encontró la liquidación {id}.");

        if (settlement.Status != DriverPayrollSettlementStatus.Authorized && settlement.Status != DriverPayrollSettlementStatus.DisbursedSpei)
            return Result<DriverPayrollSettlementDto>.Failure("La liquidación debe estar autorizada o pagada antes de timbrar el CFDI de nómina.");

        settlement.Status = DriverPayrollSettlementStatus.StampedCfdi;
        settlement.CfdiFiscalUuid = Guid.NewGuid().ToString();
        settlement.CfdiStampedAtUtc = DateTime.UtcNow;
        settlement.EmailNotificationSent = true;
        settlement.EmailSentAtUtc = DateTime.UtcNow;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = user;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<DriverPayrollSettlementDto>.Success(MapToDto(settlement));
    }
}
