using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinancialFactoringService
{
    public async Task<Result<List<FactoringContractLegacyOperationDto>>> GetFactoringContractsLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<FactoringContractLegacyOperationDto>>.Failure("Debe especificar una empresa válida.");

        var contracts = await _dbContext.FinancialFactoringContracts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderByDescending(c => c.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var extensions = await _dbContext.FactoringContractLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .ToDictionaryAsync(e => e.FinancialFactoringContractId, cancellationToken);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            contracts = contracts
                .Where(c => c.Folio.ToUpperInvariant().Contains(term) || c.ContractNumber.ToUpperInvariant().Contains(term))
                .ToList();
        }

        var result = contracts.Select(c =>
        {
            extensions.TryGetValue(c.Id, out var ext);
            return MapLegacyFactoringDto(c, ext, string.Empty);
        }).ToList();

        return Result<List<FactoringContractLegacyOperationDto>>.Success(result);
    }

    public async Task<Result<FactoringContractLegacyOperationDto>> SaveFactoringContractLegacyAsync(
        SaveFactoringContractLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<FactoringContractLegacyOperationDto>.Failure("Debe especificar una empresa válida.");

        if (request.OwnBankAccountId <= 0 && string.IsNullOrWhiteSpace(request.OwnBankAccountNumber))
            return Result<FactoringContractLegacyOperationDto>.Failure("Debe tener una cuenta seleccionada.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var policy = _policyProvider.GetPolicy<IFinancialFactoringPolicy>(request.CompanyId);

        FinancialFactoringContract? contract = null;
        if (request.Id > 0)
        {
            contract = await _dbContext.FinancialFactoringContracts
                .Include(c => c.AssignedInvoices)
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);
            if (contract == null)
                return Result<FactoringContractLegacyOperationDto>.Failure("Contrato de factoraje no encontrado.");
        }
        else
        {
            var count = await _dbContext.FinancialFactoringContracts.CountAsync(c => c.CompanyId == request.CompanyId, cancellationToken);
            contract = new FinancialFactoringContract
            {
                CompanyId = request.CompanyId,
                Folio = $"FACT-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}",
                ContractStatus = "BORRADOR",
                ContractDateUtc = DateTime.UtcNow,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FinancialFactoringContracts.Add(contract);
        }

        contract.FactoringInstitutionId = request.FactoringInstitutionId;
        contract.FactoringInstitutionName = request.FactoringInstitutionName.Trim().ToUpperInvariant();
        contract.FactoringInstitutionRfc = request.FactoringInstitutionRfc.Trim().ToUpperInvariant();
        contract.FactoringType = string.IsNullOrWhiteSpace(request.FactoringType) ? "SIN_RECURSO" : request.FactoringType.Trim().ToUpperInvariant();
        contract.ContractNumber = request.ContractNumber.Trim().ToUpperInvariant();
        contract.OwnBankAccountId = request.OwnBankAccountId;
        contract.OwnBankAccountNumber = request.OwnBankAccountNumber.Trim();
        contract.FactoringBankAccountId = request.FactoringBankAccountId;
        contract.FactoringBankAccountNumber = request.FactoringBankAccountNumber.Trim();
        contract.DiscountRatePercentage = request.DiscountRatePercentage;
        contract.RetentionReservePercentage = request.RetentionReservePercentage;
        contract.BankCommissionPercentage = request.BankCommissionPercentage;
        contract.UpdatedAtUtc = DateTime.UtcNow;
        contract.UpdatedBy = actor;

        if (request.Invoices != null && request.Invoices.Count > 0)
        {
            foreach (var inv in request.Invoices)
            {
                var calc = policy.CalculateFactoringDisbursement(inv.InvoiceTotal, request.DiscountRatePercentage, request.RetentionReservePercentage);
                contract.AssignedInvoices.Add(new FactoringInvoiceAssignment
                {
                    CompanyId = request.CompanyId,
                    InvoiceId = inv.InvoiceId,
                    InvoiceSeries = inv.InvoiceSeries,
                    InvoiceFolio = inv.InvoiceFolio,
                    InvoiceUuid = inv.InvoiceUuid,
                    CustomerId = inv.CustomerId,
                    CustomerName = inv.CustomerName,
                    CustomerRfc = inv.CustomerRfc,
                    InvoiceTotal = inv.InvoiceTotal,
                    FinancedAmount = calc.FinancedAmount,
                    InterestAmount = calc.InterestAmount,
                    ReserveAmount = calc.ReserveAmount,
                    AssignmentDateUtc = DateTime.UtcNow,
                    Status = "CEDIDA",
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        RecalculateFactoringTotals(contract);

        var validation = policy.ValidateContractCreation(contract);
        if (!validation.IsAllowed)
            return Result<FactoringContractLegacyOperationDto>.Failure($"Validación de política rechazada: {validation.Message}");

        contract.AuditDigestSha256 = validation.DigitalSealSha256;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.FactoringContractLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.FinancialFactoringContractId == contract.Id && !e.IsDeleted, cancellationToken);
        if (ext == null)
        {
            ext = new FactoringContractLegacyExtension
            {
                CompanyId = request.CompanyId,
                FinancialFactoringContractId = contract.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FactoringContractLegacyExtensions.Add(ext);
        }

        ext.ThirdPartyBankAccountCode = request.ThirdPartyBankAccountCode?.Trim();
        ext.FactoristaName = request.FactoristaName?.Trim().ToUpperInvariant();
        ext.FactoristaRfc = request.FactoristaRfc?.Trim().ToUpperInvariant();
        ext.FactoristaAccountCode = request.FactoristaAccountCode?.Trim();
        ext.PagoConFactorista = request.PagoConFactorista;
        ext.SinTimbreFiscal = request.SinTimbreFiscal;
        ext.ThirdPartyTaxHolderName = request.ThirdPartyTaxHolderName?.Trim().ToUpperInvariant();
        ext.ThirdPartyTaxAddress = request.ThirdPartyTaxAddress?.Trim().ToUpperInvariant();
        ext.ThirdPartyTaxRegime = request.ThirdPartyTaxRegime?.Trim();
        ext.ThirdPartyTaxRfc = request.ThirdPartyTaxRfc?.Trim().ToUpperInvariant();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<FactoringContractLegacyOperationDto>.Success(MapLegacyFactoringDto(contract, ext, "¡Guardado exitosamente!."));
    }

    public async Task<Result<FactoringContractLegacyOperationDto>> UpdateFactoringInvoicesLegacyAsync(
        int companyId,
        int contractId,
        UpdateFactoringInvoicesLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Lines == null || request.Lines.Count == 0)
            return Result<FactoringContractLegacyOperationDto>.Failure("Debe enviar al menos un comprobante para actualizar.");

        var contract = await _dbContext.FinancialFactoringContracts
            .Include(c => c.AssignedInvoices)
            .FirstOrDefaultAsync(c => c.Id == contractId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (contract == null)
            return Result<FactoringContractLegacyOperationDto>.Failure("Contrato de factoraje no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var line in request.Lines)
        {
            var target = contract.AssignedInvoices.FirstOrDefault(a =>
                !a.IsDeleted && (a.Id == line.AssignmentId || a.InvoiceId == line.InvoiceId));
            if (target == null)
                continue;

            target.FinancedAmount = line.FinancedAmount;
            target.InterestAmount = line.InterestAmount;
            target.ReserveAmount = line.ReserveAmount;
            target.UpdatedAtUtc = DateTime.UtcNow;
            target.UpdatedBy = actor;
        }

        RecalculateFactoringTotals(contract);
        contract.UpdatedAtUtc = DateTime.UtcNow;
        contract.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var ext = await _dbContext.FactoringContractLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.FinancialFactoringContractId == contract.Id && !e.IsDeleted, cancellationToken);

        return Result<FactoringContractLegacyOperationDto>.Success(MapLegacyFactoringDto(contract, ext, "Comprobantes actualizados"));
    }

    public async Task<Result<FactoringContractLegacyOperationDto>> GenerateFactoringDepositsLegacyAsync(
        int companyId,
        int contractId,
        GenerateFactoringDepositsLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var contract = await _dbContext.FinancialFactoringContracts
            .Include(c => c.AssignedInvoices)
            .FirstOrDefaultAsync(c => c.Id == contractId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (contract == null)
            return Result<FactoringContractLegacyOperationDto>.Failure("Contrato de factoraje no encontrado.");

        var activeLines = contract.AssignedInvoices.Where(a => !a.IsDeleted).ToList();
        var sumInvoices = activeLines.Sum(a => a.InvoiceTotal);
        if (activeLines.Count == 0 || Math.Abs(sumInvoices - contract.TotalAssignedInvoicesAmount) > 0.01m)
            return Result<FactoringContractLegacyOperationDto>.Failure("Valida porfavor los montos de los comprobantes y los montos globales del factoraje");

        var paymentDate = request.PaymentDateUtc == default ? DateTime.UtcNow : request.PaymentDateUtc.ToUniversalTime();
        if (request.GenerateAccountingPolicy)
        {
            var periodClosed = await _dbContext.ErpAccountingPeriods.AnyAsync(p =>
                                   p.CompanyId == companyId && p.FiscalYear == paymentDate.Year && p.PeriodMonth == paymentDate.Month && p.IsClosed && !p.IsDeleted, cancellationToken)
                               || await _dbContext.AccountingFiscalPeriods.AnyAsync(p =>
                                   p.CompanyId == companyId && p.FiscalYear == paymentDate.Year && p.FiscalMonth == paymentDate.Month && p.PeriodStatus == "CERRADO" && !p.IsDeleted, cancellationToken)
                               || await _dbContext.AccountingPeriods.AnyAsync(p =>
                                   p.CompanyId == companyId && p.FiscalYear == paymentDate.Year && p.PeriodNumber == paymentDate.Month && p.Status == "CERRADO", cancellationToken);
            if (periodClosed)
                return Result<FactoringContractLegacyOperationDto>.Failure("No se creo la póliza por periodo cerrado.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ext = await _dbContext.FactoringContractLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.FinancialFactoringContractId == contract.Id && !e.IsDeleted, cancellationToken);

        var policy = _policyProvider.GetPolicy<IFinancialFactoringPolicy>(companyId);
        var firstInv = activeLines[0];
        var deposit = new ClientBankDeposit
        {
            CompanyId = companyId,
            DepositFolio = $"DEP-FACT-{contract.Id}",
            BankMovementReference = contract.Folio,
            DepositDateUtc = paymentDate,
            BankAccountId = contract.OwnBankAccountId,
            BankName = ext?.PagoConFactorista == true ? (ext.FactoristaName ?? contract.FactoringInstitutionName) : contract.FactoringInstitutionName,
            BankAccountNumber = contract.OwnBankAccountNumber,
            CustomerId = firstInv.CustomerId,
            CustomerName = firstInv.CustomerName,
            CustomerRfc = firstInv.CustomerRfc,
            TotalDepositAmount = contract.TotalFinancedAmount,
            AvailableBalance = 0m,
            AppliedAmount = contract.TotalFinancedAmount,
            DepositType = ext?.PagoConFactorista == true ? "FACTORAJE_FACTORISTA" : "FACTORAJE",
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
            ReconciliationStatus = "APLICADO",
            Token = Guid.NewGuid().ToString("N"),
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        deposit.DigitalSignatureSha256 = policy.GenerateDepositAuditSeal(deposit);

        _dbContext.ClientBankDeposits.Add(deposit);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (ext != null)
        {
            ext.LinkedDepositId = deposit.Id;
            ext.UpdatedAtUtc = DateTime.UtcNow;
            ext.UpdatedBy = actor;
        }

        contract.ContractStatus = "APLICADO";
        contract.SettlementDateUtc = paymentDate;
        contract.UpdatedAtUtc = DateTime.UtcNow;
        contract.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<FactoringContractLegacyOperationDto>.Success(MapLegacyFactoringDto(contract, ext, "Se aplicó el pago"));
    }

    public async Task<Result<string>> DeleteFactoringContractLegacyAsync(
        int companyId,
        int contractId,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var contract = await _dbContext.FinancialFactoringContracts
            .FirstOrDefaultAsync(c => c.Id == contractId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (contract == null)
            return Result<string>.Failure("Contrato de factoraje no encontrado.");

        var ext = await _dbContext.FactoringContractLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.FinancialFactoringContractId == contract.Id && !e.IsDeleted, cancellationToken);

        var hasActiveDeposit = (ext?.LinkedDepositId != null &&
                                await _dbContext.ClientBankDeposits.AnyAsync(d => d.Id == ext.LinkedDepositId.Value && !d.IsDeleted, cancellationToken))
                               || await _dbContext.ClientBankDeposits.AnyAsync(d =>
                                   d.CompanyId == companyId && d.BankMovementReference == contract.Folio && !d.IsDeleted, cancellationToken);

        if (hasActiveDeposit)
            return Result<string>.Failure("No puedes eliminar el registro ya que cuenta con depositos activos");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        contract.IsDeleted = true;
        contract.DeletedAtUtc = DateTime.UtcNow;
        contract.DeletedBy = actor;
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El registro fue eliminado.");
    }

    private static void RecalculateFactoringTotals(FinancialFactoringContract contract)
    {
        var active = contract.AssignedInvoices.Where(a => !a.IsDeleted).ToList();
        contract.TotalAssignedInvoicesAmount = active.Sum(a => a.InvoiceTotal);
        contract.TotalFinancedAmount = active.Sum(a => a.FinancedAmount);
        contract.TotalInterestAmount = active.Sum(a => a.InterestAmount);
        contract.TotalReserveAmount = active.Sum(a => a.ReserveAmount);
        contract.TotalBankCommissionAmount = Math.Round(contract.TotalFinancedAmount * (contract.BankCommissionPercentage / 100m), 2);
    }

    private static FactoringContractLegacyOperationDto MapLegacyFactoringDto(
        FinancialFactoringContract contract,
        FactoringContractLegacyExtension? ext,
        string message)
    {
        return new FactoringContractLegacyOperationDto(
            contract.Id,
            contract.CompanyId,
            contract.Folio,
            contract.ContractStatus,
            contract.TotalAssignedInvoicesAmount,
            contract.TotalFinancedAmount,
            contract.TotalInterestAmount,
            contract.TotalReserveAmount,
            ext?.PagoConFactorista ?? false,
            ext?.SinTimbreFiscal ?? false,
            ext?.LinkedDepositId,
            message);
    }
}
