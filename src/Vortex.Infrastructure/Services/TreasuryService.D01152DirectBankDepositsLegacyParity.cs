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

public partial class TreasuryService
{
    public async Task<Result<List<TreasuryDirectDepositLegacyDto>>> ListTreasuryDirectDepositsLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = null,
        string? beneficiary = null,
        string? requester = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TreasuryDirectDepositLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.TreasuryDirectDepositRequestRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.RequestedDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.RequestedDateUtc <= endDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(beneficiary))
            query = query.Where(x => x.BeneficiaryName.Contains(beneficiary.Trim()));

        if (!string.IsNullOrWhiteSpace(requester))
            query = query.Where(x => x.RequesterName.Contains(requester.Trim()));

        var rows = await query.OrderByDescending(x => x.RequestedDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<TreasuryDirectDepositLegacyDto>>.Success(rows.Select(MapDirectDepositDto).ToList());
    }

    public async Task<Result<TreasuryDirectDepositLegacyDto>> CreateTreasuryDirectDepositLegacyAsync(
        CreateTreasuryDirectDepositLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CreateTreasuryDirectDepositLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TreasuryDirectDepositLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var token = $"{request.User.Trim().ToUpperInvariant()}{nowUtc:ddMMyyHHmmss}";
        var entity = new TreasuryDirectDepositRequestRecord
        {
            CompanyId = request.CompanyId,
            DepositToken = token,
            BeneficiaryName = request.BeneficiaryName.Trim(),
            BeneficiaryBankAccount = request.BeneficiaryBankAccount.Trim(),
            RequesterName = request.RequesterName.Trim(),
            PaymentType = "TRANSFERENCIA",
            RequestedDateUtc = request.RequestedDateUtc,
            Amount = request.Amount,
            Status = "PENDIENTE",
            CreatedAtUtc = nowUtc,
            CreatedBy = request.User.Trim()
        };

        _context.TreasuryDirectDepositRequestRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<TreasuryDirectDepositLegacyDto>.Success(MapDirectDepositDto(entity));
    }

    public async Task<Result<TreasuryDirectDepositLegacyDto>> ExecuteTreasuryDirectDepositPaymentLegacyAsync(
        ExecuteTreasuryDirectDepositPaymentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ExecuteTreasuryDirectDepositPaymentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TreasuryDirectDepositLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Legacy parity (brwDepositosDirectosTesoreriaBancos.aspx.cs L83-102)
        if (string.IsNullOrWhiteSpace(request.OwnBankAccount))
            return Result<TreasuryDirectDepositLegacyDto>.Failure("Seleccione la Cuenta", "OWN_ACCOUNT_REQUIRED");

        var entity = await _context.TreasuryDirectDepositRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RequestId, ct);

        if (entity == null)
            return Result<TreasuryDirectDepositLegacyDto>.Failure("Solicitud de depósito directo no encontrada.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        entity.OwnBankAccount = request.OwnBankAccount.Trim();
        entity.Status = "PAGADO";
        entity.DepositId ??= entity.Id * 10 + 1;
        entity.DepositToken = $"{actor.ToUpperInvariant()}{nowUtc:ddMMyyHHmmssfff}";
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<TreasuryDirectDepositLegacyDto>.Success(MapDirectDepositDto(entity));
    }

    public async Task<Result<TreasuryDirectDepositLegacyDto>> RegisterDirectDepositBankReferenceLegacyAsync(
        RegisterDirectDepositBankReferenceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RegisterDirectDepositBankReferenceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TreasuryDirectDepositLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.TreasuryDirectDepositRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RequestId, ct);

        if (entity == null)
            return Result<TreasuryDirectDepositLegacyDto>.Failure("Solicitud de depósito directo no encontrada.", "NOT_FOUND");

        var paymentType = request.PaymentType.Trim().ToUpperInvariant();
        var checkNo = request.ExplicitCheckNumber ?? 0;
        if (paymentType == "CHEQUE" && checkNo <= 0 && !string.IsNullOrWhiteSpace(entity.OwnBankAccount))
        {
            var lastCheck = await _context.TreasuryDirectDepositRequestRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OwnBankAccount == entity.OwnBankAccount)
                .MaxAsync(x => (int?)x.CheckConsecutive, ct) ?? 0;
            checkNo = lastCheck + 1;
        }

        entity.PaymentType = paymentType;
        entity.ReferenceFolio = request.ReferenceFolio.Trim().ToUpperInvariant();
        entity.CheckConsecutive = checkNo;
        entity.PolicyId ??= 900000 + entity.Id;
        entity.Status = "PAGADO";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<TreasuryDirectDepositLegacyDto>.Success(MapDirectDepositDto(entity));
    }

    public async Task<Result<bool>> DeleteTreasuryDirectDepositLegacyAsync(
        int companyId,
        int requestId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.TreasuryDirectDepositRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == requestId, ct);

        if (entity == null)
            return Result<bool>.Failure("Solicitud de depósito directo no encontrada.", "NOT_FOUND");

        // Legacy parity (brwDepositosDirectosTesoreriaBancos.aspx.cs L222-227)
        if (entity.IsReconciled)
            return Result<bool>.Failure("Depósito conciliado, favor de revisar", "RECONCILED_LOCK");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static TreasuryDirectDepositLegacyDto MapDirectDepositDto(TreasuryDirectDepositRequestRecord x) =>
        new(
            x.Id, x.CompanyId, x.DepositToken, x.BeneficiaryName, x.BeneficiaryBankAccount,
            x.OwnBankAccount, x.RequesterName, x.PaymentType, x.ReferenceFolio, x.CheckConsecutive,
            x.RequestedDateUtc, x.Amount, x.DepositId, x.PolicyId, x.Status, x.IsReconciled);
}
