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

public partial class SavingsAndLoansService
{
    public async Task<Result<IReadOnlyList<AgreementUnitCategoryPayLegacyDto>>> GetAgreementUnitCategoryPaysLegacyAsync(
        int companyId,
        int salesAgreementId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AgreementUnitCategoryPayLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.AgreementUnitCategoryPayLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.SalesAgreementId == salesAgreementId && !x.IsDeleted)
            .OrderBy(x => x.UnitCategoryName)
            .Select(x => MapCategoryPayDto(x, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AgreementUnitCategoryPayLegacyDto>>.Success(items);
    }

    public async Task<Result<AgreementUnitCategoryPayLegacyDto>> GetAgreementUnitCategoryPayByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.AgreementUnitCategoryPayLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Registro de pago por categoría no encontrado.");

        return Result<AgreementUnitCategoryPayLegacyDto>.Success(MapCategoryPayDto(entity, string.Empty));
    }

    public async Task<Result<AgreementUnitCategoryPayLegacyDto>> SaveAgreementUnitCategoryPayLegacyAsync(
        SaveAgreementUnitCategoryPayLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Empresa requerida.");

        if (!request.UsaPagoCategoria)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("La empresa no tiene habilitado el pago por categoría de unidad en convenio.");

        if (request.SalesAgreementId <= 0)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Debe seleccionar un Convenio de Venta");

        if (request.UnitCategoryId < 1)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Debe seleccionar una categoria de unidad.");

        if (request.OperatorPay <= 0m)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Sueldo pago operador es requerido.");

        var currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        if (currency != "MXN" && currency != "0" && request.ExchangeRate <= 0m)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Tipo de cambio requerido para moneda extranjera.");

        var duplicateExists = await _dbContext.AgreementUnitCategoryPayLegacyRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId
                && x.SalesAgreementId == request.SalesAgreementId
                && x.UnitCategoryId == request.UnitCategoryId
                && x.Id != request.Id
                && !x.IsDeleted, ct);

        if (duplicateExists)
            return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Ya existe un pago para esa categoria.", "-2");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var effectiveRate = (currency == "MXN" || currency == "0") ? 1m : request.ExchangeRate;
        AgreementUnitCategoryPayLegacyRecord? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.AgreementUnitCategoryPayLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<AgreementUnitCategoryPayLegacyDto>.Failure("Registro de pago por categoría no encontrado.");

            entity.SalesAgreementId = request.SalesAgreementId;
            entity.AgreementName = request.AgreementName?.Trim() ?? string.Empty;
            entity.UnitCategoryId = request.UnitCategoryId;
            entity.UnitCategoryName = request.UnitCategoryName?.Trim() ?? string.Empty;
            entity.OperatorPay = request.OperatorPay;
            entity.Currency = currency;
            entity.ExchangeRate = effectiveRate;
            entity.Reembark1OperatorPay = request.Reembark1OperatorPay;
            entity.Reembark2OperatorPay = request.Reembark2OperatorPay;
            entity.HasExpeditedReturn = request.HasExpeditedReturn;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new AgreementUnitCategoryPayLegacyRecord
            {
                CompanyId = request.CompanyId,
                SalesAgreementId = request.SalesAgreementId,
                AgreementName = request.AgreementName?.Trim() ?? string.Empty,
                UnitCategoryId = request.UnitCategoryId,
                UnitCategoryName = request.UnitCategoryName?.Trim() ?? string.Empty,
                OperatorPay = request.OperatorPay,
                Currency = currency,
                ExchangeRate = effectiveRate,
                Reembark1OperatorPay = request.Reembark1OperatorPay,
                Reembark2OperatorPay = request.Reembark2OperatorPay,
                HasExpeditedReturn = request.HasExpeditedReturn,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.AgreementUnitCategoryPayLegacyRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<AgreementUnitCategoryPayLegacyDto>.Success(
            MapCategoryPayDto(entity, "Pago Guardado Correctamente."));
    }

    public async Task<Result<string>> DeleteAgreementUnitCategoryPayLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.AgreementUnitCategoryPayLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Registro de pago por categoría no encontrado.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Pago eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<SavingsLoanManualPaymentLegacyDto>>> GetSavingsLoanManualPaymentsLegacyAsync(
        int companyId,
        int loanId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SavingsLoanManualPaymentLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.SavingsLoanManualPaymentLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.LoanId == loanId && !x.IsDeleted)
            .OrderByDescending(x => x.PaymentDateUtc)
            .Select(x => MapLoanManualPaymentDto(x, string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SavingsLoanManualPaymentLegacyDto>>.Success(items);
    }

    public async Task<Result<SavingsLoanManualPaymentLegacyDto>> GetSavingsLoanManualPaymentByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SavingsLoanManualPaymentLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.SavingsLoanManualPaymentLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<SavingsLoanManualPaymentLegacyDto>.Failure("Pago manual de préstamo no encontrado.");

        return Result<SavingsLoanManualPaymentLegacyDto>.Success(MapLoanManualPaymentDto(entity, string.Empty));
    }

    public async Task<Result<SavingsLoanManualPaymentLegacyDto>> SaveSavingsLoanManualPaymentLegacyAsync(
        SaveSavingsLoanManualPaymentLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SavingsLoanManualPaymentLegacyDto>.Failure("Empresa requerida.");

        var totalPayment = request.PrincipalAmount + request.InterestAmount;
        if (request.LoanId <= 0 || request.PrincipalAmount < 0m || request.InterestAmount < 0m || totalPayment <= 0m)
            return Result<SavingsLoanManualPaymentLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        SavingsLoanManualPaymentLegacyRecord? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.SavingsLoanManualPaymentLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<SavingsLoanManualPaymentLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            entity.PrincipalAmount = request.PrincipalAmount;
            entity.InterestAmount = request.InterestAmount;
            entity.TotalPaymentAmount = totalPayment;
            entity.PaymentDateUtc = request.PaymentDateUtc ?? entity.PaymentDateUtc;
            entity.PaymentModule = "MANUAL";
            entity.DepositDateUtc = request.DepositDateUtc;
            entity.DepositAccount = request.DepositAccount?.Trim() ?? string.Empty;
            entity.SettlementId = request.SettlementId;
            entity.Notes = request.Notes?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new SavingsLoanManualPaymentLegacyRecord
            {
                CompanyId = request.CompanyId,
                LoanId = request.LoanId,
                PrincipalAmount = request.PrincipalAmount,
                InterestAmount = request.InterestAmount,
                TotalPaymentAmount = totalPayment,
                PaymentDateUtc = request.PaymentDateUtc ?? DateTime.UtcNow,
                PaymentModule = "MANUAL",
                DepositDateUtc = request.DepositDateUtc,
                DepositAccount = request.DepositAccount?.Trim() ?? string.Empty,
                SettlementId = request.SettlementId,
                Notes = request.Notes?.Trim() ?? string.Empty,
                Status = "APLICADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.SavingsLoanManualPaymentLegacyRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<SavingsLoanManualPaymentLegacyDto>.Success(
            MapLoanManualPaymentDto(entity, $" Pago Prestamo {entity.Id} Guardado."));
    }

    public async Task<Result<string>> DeleteSavingsLoanManualPaymentLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.SavingsLoanManualPaymentLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($" Pago Prestamo {id} Eliminado.");
    }

    private static AgreementUnitCategoryPayLegacyDto MapCategoryPayDto(AgreementUnitCategoryPayLegacyRecord x, string message) =>
        new(
            x.Id,
            x.CompanyId,
            x.SalesAgreementId,
            x.AgreementName,
            x.UnitCategoryId,
            x.UnitCategoryName,
            x.OperatorPay,
            x.Currency,
            x.ExchangeRate,
            x.Reembark1OperatorPay,
            x.Reembark2OperatorPay,
            x.HasExpeditedReturn,
            x.Status,
            message);

    private static SavingsLoanManualPaymentLegacyDto MapLoanManualPaymentDto(SavingsLoanManualPaymentLegacyRecord x, string message) =>
        new(
            x.Id,
            x.CompanyId,
            x.LoanId,
            x.PrincipalAmount,
            x.InterestAmount,
            x.TotalPaymentAmount,
            x.PaymentDateUtc,
            x.PaymentModule,
            x.DepositDateUtc,
            x.DepositAccount,
            x.SettlementId,
            x.Notes,
            x.Status,
            message);
}
