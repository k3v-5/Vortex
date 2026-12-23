using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinancialFactoringService
{
    public async Task<Result<FinancialFactoringContractDto>> CreateFactoringContractAsync(
        CreateFactoringContractRequest request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IFinancialFactoringPolicy>(companyId);

            var count = await _dbContext.FinancialFactoringContracts
                .CountAsync(c => c.CompanyId == companyId, cancellationToken);
            var folio = $"FACT-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

            var contract = new FinancialFactoringContract
            {
                CompanyId = companyId,
                Folio = folio,
                FactoringInstitutionId = request.FactoringInstitutionId,
                FactoringInstitutionName = request.FactoringInstitutionName,
                FactoringInstitutionRfc = request.FactoringInstitutionRfc,
                FactoringType = request.FactoringType,
                ContractNumber = request.ContractNumber,
                DiscountRatePercentage = request.DiscountRatePercentage,
                RetentionReservePercentage = request.RetentionReservePercentage,
                BankCommissionPercentage = request.BankCommissionPercentage,
                OwnBankAccountId = request.OwnBankAccountId,
                OwnBankAccountNumber = request.OwnBankAccountNumber,
                FactoringBankAccountId = request.FactoringBankAccountId,
                FactoringBankAccountNumber = request.FactoringBankAccountNumber,
                ContractStatus = "BORRADOR",
                ContractDateUtc = DateTime.UtcNow,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            decimal totalInvoiced = 0m;
            decimal totalFinanced = 0m;
            decimal totalInterest = 0m;
            decimal totalReserve = 0m;

            foreach (var inv in request.Invoices)
            {
                var calc = policy.CalculateFactoringDisbursement(inv.InvoiceTotal, request.DiscountRatePercentage, request.RetentionReservePercentage);
                totalInvoiced += calc.TotalInvoiced;
                totalFinanced += calc.FinancedAmount;
                totalInterest += calc.InterestAmount;
                totalReserve += calc.ReserveAmount;

                var item = new FactoringInvoiceAssignment
                {
                    CompanyId = companyId,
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
                    CreatedBy = createdBy,
                    CreatedAtUtc = DateTime.UtcNow
                };

                contract.AssignedInvoices.Add(item);
            }

            contract.TotalAssignedInvoicesAmount = totalInvoiced;
            contract.TotalFinancedAmount = totalFinanced;
            contract.TotalInterestAmount = totalInterest;
            contract.TotalReserveAmount = totalReserve;
            contract.TotalBankCommissionAmount = Math.Round(totalFinanced * (request.BankCommissionPercentage / 100m), 2);

            var validation = policy.ValidateContractCreation(contract);
            if (!validation.IsAllowed)
            {
                return Result<FinancialFactoringContractDto>.Failure($"Validación de política rechazada: {validation.Message}");
            }

            contract.AuditDigestSha256 = validation.DigitalSealSha256;

            _dbContext.FinancialFactoringContracts.Add(contract);

            var auditLog = new FactoringAuditLog
            {
                CompanyId = companyId,
                ActionType = "CONTRATO_CREADO",
                Description = $"Contrato de factoraje {contract.Folio} generado por un total de {contract.TotalAssignedInvoicesAmount:C2} con {contract.AssignedInvoices.Count} facturas cedidas.",
                EventTimestampUtc = DateTime.UtcNow,
                IntegrityHash = contract.AuditDigestSha256,
                PerformedBy = createdBy,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FactoringAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = MapToContractDto(contract);
            return Result<FinancialFactoringContractDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<FinancialFactoringContractDto>.Failure($"Error al crear contrato de factoraje: {ex.Message}");
        }
    }

    public async Task<Result<FinancialFactoringContractDto>> AuthorizeFactoringContractAsync(
        AuthorizeFactoringContractRequest request,
        int companyId,
        string authorizedBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var contract = await _dbContext.FinancialFactoringContracts
                .Include(c => c.AssignedInvoices)
                .FirstOrDefaultAsync(c => c.Id == request.ContractId && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (contract == null)
                return Result<FinancialFactoringContractDto>.Failure("Contrato de factoraje no encontrado.");

            if (contract.ContractStatus != "BORRADOR")
                return Result<FinancialFactoringContractDto>.Failure($"El contrato ya se encuentra en estatus {contract.ContractStatus}.");

            contract.IsAuthorized = true;
            contract.AuthorizedBy = authorizedBy;
            contract.AuthorizedAtUtc = DateTime.UtcNow;
            contract.ContractStatus = "AUTORIZADO";
            contract.UpdatedBy = authorizedBy;
            contract.UpdatedAtUtc = DateTime.UtcNow;

            var auditLog = new FactoringAuditLog
            {
                CompanyId = companyId,
                FinancialFactoringContractId = contract.Id,
                ActionType = "CONTRATO_AUTORIZADO",
                Description = $"Contrato {contract.Folio} formalmente autorizado por {authorizedBy}. {request.Notes}",
                EventTimestampUtc = DateTime.UtcNow,
                IntegrityHash = contract.AuditDigestSha256,
                PerformedBy = authorizedBy,
                CreatedBy = authorizedBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FactoringAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<FinancialFactoringContractDto>.Success(MapToContractDto(contract));
        }
        catch (Exception ex)
        {
            return Result<FinancialFactoringContractDto>.Failure($"Error al autorizar contrato de factoraje: {ex.Message}");
        }
    }

    public async Task<Result<FinancialFactoringContractDto>> GetFactoringContractByIdAsync(int contractId, CancellationToken cancellationToken = default)
    {
        try
        {
            var contract = await _dbContext.FinancialFactoringContracts
                .Include(c => c.AssignedInvoices)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == contractId && !c.IsDeleted, cancellationToken);

            if (contract == null)
                return Result<FinancialFactoringContractDto>.Failure("Contrato de factoraje no encontrado.");

            return Result<FinancialFactoringContractDto>.Success(MapToContractDto(contract));
        }
        catch (Exception ex)
        {
            return Result<FinancialFactoringContractDto>.Failure($"Error al consultar contrato: {ex.Message}");
        }
    }

    public async Task<Result<List<FinancialFactoringContractDto>>> GetFactoringContractsAsync(
        int companyId,
        string? status = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.FinancialFactoringContracts
                .Include(c => c.AssignedInvoices)
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(c => c.ContractStatus == status);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c => c.Folio.ToLower().Contains(term) ||
                                         c.FactoringInstitutionName.ToLower().Contains(term) ||
                                         c.ContractNumber.ToLower().Contains(term));
            }

            var list = await query.OrderByDescending(c => c.CreatedAtUtc)
                .Select(c => MapToContractDto(c))
                .ToListAsync(cancellationToken);

            return Result<List<FinancialFactoringContractDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<FinancialFactoringContractDto>>.Failure($"Error al listar contratos: {ex.Message}");
        }
    }
}
