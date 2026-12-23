using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    public async Task<Result<ClientBankDepositDto>> CreateClientBankDepositAsync(
        CreateClientBankDepositRequest request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IFinancialFactoringPolicy>(companyId);

            var count = await _dbContext.ClientBankDeposits
                .CountAsync(d => d.CompanyId == companyId, cancellationToken);
            var folio = $"DEP-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

            var deposit = new ClientBankDeposit
            {
                CompanyId = companyId,
                DepositFolio = folio,
                BankMovementReference = request.BankMovementReference,
                DepositDateUtc = request.DepositDate.ToUniversalTime(),
                BankAccountId = request.BankAccountId,
                BankName = request.BankName,
                BankAccountNumber = request.BankAccountNumber,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName,
                CustomerRfc = request.CustomerRfc,
                TotalDepositAmount = request.TotalDepositAmount,
                AvailableBalance = request.TotalDepositAmount,
                AppliedAmount = 0m,
                DepositType = request.DepositType,
                Currency = request.Currency,
                ExchangeRate = request.ExchangeRate,
                ReconciliationStatus = "PENDIENTE",
                Token = Guid.NewGuid().ToString("N"),
                Notes = request.Notes,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            deposit.DigitalSignatureSha256 = policy.GenerateDepositAuditSeal(deposit);

            _dbContext.ClientBankDeposits.Add(deposit);

            var auditLog = new FactoringAuditLog
            {
                CompanyId = companyId,
                ClientBankDepositId = deposit.Id,
                ActionType = "DEPOSITO_REGISTRADO",
                Description = $"Depósito bancario {deposit.DepositFolio} registrado por {deposit.TotalDepositAmount:C2} ref: {deposit.BankMovementReference}.",
                EventTimestampUtc = DateTime.UtcNow,
                IntegrityHash = deposit.DigitalSignatureSha256,
                PerformedBy = createdBy,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FactoringAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<ClientBankDepositDto>.Success(MapToDepositDto(deposit));
        }
        catch (Exception ex)
        {
            return Result<ClientBankDepositDto>.Failure($"Error al registrar depósito bancario: {ex.Message}");
        }
    }

    public async Task<Result<ClientBankDepositDto>> GetClientBankDepositByIdAsync(int depositId, CancellationToken cancellationToken = default)
    {
        try
        {
            var deposit = await _dbContext.ClientBankDeposits
                .Include(d => d.PaymentApplications)
                .Include(d => d.AttachedDocuments)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == depositId && !d.IsDeleted, cancellationToken);

            if (deposit == null)
                return Result<ClientBankDepositDto>.Failure("Depósito bancario no encontrado.");

            return Result<ClientBankDepositDto>.Success(MapToDepositDto(deposit));
        }
        catch (Exception ex)
        {
            return Result<ClientBankDepositDto>.Failure($"Error al consultar depósito: {ex.Message}");
        }
    }

    public async Task<Result<List<ClientBankDepositDto>>> GetClientBankDepositsAsync(
        int companyId,
        string? status = null,
        int? customerId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.ClientBankDeposits
                .Include(d => d.PaymentApplications)
                .Include(d => d.AttachedDocuments)
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(d => d.ReconciliationStatus == status);

            if (customerId.HasValue && customerId.Value > 0)
                query = query.Where(d => d.CustomerId == customerId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(d => d.DepositFolio.ToLower().Contains(term) ||
                                         d.BankMovementReference.ToLower().Contains(term) ||
                                         d.CustomerName.ToLower().Contains(term) ||
                                         d.BankName.ToLower().Contains(term));
            }

            var list = await query.OrderByDescending(d => d.DepositDateUtc)
                .Select(d => MapToDepositDto(d))
                .ToListAsync(cancellationToken);

            return Result<List<ClientBankDepositDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<ClientBankDepositDto>>.Failure($"Error al listar depósitos bancarios: {ex.Message}");
        }
    }

    public async Task<Result<List<ClientPaymentApplicationDto>>> ApplyPaymentToInvoicesAsync(
        ApplyPaymentToInvoicesRequest request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var deposit = await _dbContext.ClientBankDeposits
                .Include(d => d.PaymentApplications)
                .FirstOrDefaultAsync(d => d.Id == request.ClientBankDepositId && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);

            if (deposit == null)
                return Result<List<ClientPaymentApplicationDto>>.Failure("Depósito bancario no encontrado.");

            var totalAmountToApply = request.InvoicesToApply.Sum(i => i.AmountToApply);
            if (totalAmountToApply > deposit.AvailableBalance)
                return Result<List<ClientPaymentApplicationDto>>.Failure($"El importe total a aplicar ({totalAmountToApply:C2}) excede el saldo disponible del depósito ({deposit.AvailableBalance:C2}).");

            var appliedDtos = new List<ClientPaymentApplicationDto>();

            foreach (var inv in request.InvoicesToApply)
            {
                if (inv.AmountToApply > inv.PreviousBalance)
                    return Result<List<ClientPaymentApplicationDto>>.Failure($"El importe a aplicar en la factura {inv.InvoiceSeries}-{inv.InvoiceFolio} ({inv.AmountToApply:C2}) excede el saldo insoluto previo ({inv.PreviousBalance:C2}).");

                var outstanding = inv.PreviousBalance - inv.AmountToApply;
                var rawSha = $"APP|CO:{companyId}|DEP:{deposit.Id}|INV:{inv.InvoiceId}|AMT:{inv.AmountToApply:F2}|TS:{DateTime.UtcNow:s}";
                var sha = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSha);

                var application = new ClientPaymentApplication
                {
                    CompanyId = companyId,
                    ClientBankDepositId = deposit.Id,
                    InvoiceId = inv.InvoiceId,
                    InvoiceUuid = inv.InvoiceUuid,
                    InvoiceSeries = inv.InvoiceSeries,
                    InvoiceFolio = inv.InvoiceFolio,
                    InstallmentNumber = deposit.PaymentApplications.Count + 1,
                    PreviousBalanceAmount = inv.PreviousBalance,
                    AmountPaid = inv.AmountToApply,
                    OutstandingBalance = outstanding,
                    CommissionDeductionAmount = inv.CommissionDeduction,
                    TaxTreatmentCode = "02",
                    ApplicationDateUtc = DateTime.UtcNow,
                    Currency = deposit.Currency,
                    ExchangeRate = deposit.ExchangeRate,
                    Status = "APLICADO",
                    FiscalReceiptUuid = null,
                    AuditSha256 = sha,
                    CreatedBy = createdBy,
                    CreatedAtUtc = DateTime.UtcNow
                };

                deposit.AvailableBalance -= inv.AmountToApply;
                deposit.AppliedAmount += inv.AmountToApply;
                deposit.PaymentApplications.Add(application);

                appliedDtos.Add(new ClientPaymentApplicationDto(
                    application.Id,
                    companyId,
                    deposit.Id,
                    inv.InvoiceId,
                    inv.InvoiceUuid,
                    inv.InvoiceSeries,
                    inv.InvoiceFolio,
                    null,
                    application.InstallmentNumber,
                    inv.PreviousBalance,
                    inv.AmountToApply,
                    outstanding,
                    inv.CommissionDeduction,
                    "02",
                    application.ApplicationDateUtc,
                    deposit.Currency,
                    deposit.ExchangeRate,
                    application.Status,
                    null,
                    sha
                ));
            }

            deposit.ReconciliationStatus = deposit.AvailableBalance <= 0m ? "TOTALMENTE_APLICADO" : "PARCIALMENTE_APLICADO";
            deposit.UpdatedAtUtc = DateTime.UtcNow;
            deposit.UpdatedBy = createdBy;

            var auditLog = new FactoringAuditLog
            {
                CompanyId = companyId,
                ClientBankDepositId = deposit.Id,
                ActionType = "PAGO_APLICADO",
                Description = $"Aplicación contable de {totalAmountToApply:C2} distribuida en {request.InvoicesToApply.Count} facturas fiscales. Saldo remanente: {deposit.AvailableBalance:C2}.",
                EventTimestampUtc = DateTime.UtcNow,
                IntegrityHash = deposit.DigitalSignatureSha256,
                PerformedBy = createdBy,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FactoringAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<List<ClientPaymentApplicationDto>>.Success(appliedDtos);
        }
        catch (Exception ex)
        {
            return Result<List<ClientPaymentApplicationDto>>.Failure($"Error al aplicar pago a facturas: {ex.Message}");
        }
    }

    public async Task<Result<ClientDepositDocumentDto>> AttachDepositDocumentAsync(
        AttachDepositDocumentRequest request,
        int companyId,
        string createdBy,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var deposit = await _dbContext.ClientBankDeposits
                .FirstOrDefaultAsync(d => d.Id == request.ClientBankDepositId && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);

            if (deposit == null)
                return Result<ClientDepositDocumentDto>.Failure("Depósito bancario no encontrado.");

            var ext = System.IO.Path.GetExtension(request.FileName);

            var doc = new ClientDepositDocument
            {
                CompanyId = companyId,
                ClientBankDepositId = deposit.Id,
                FileName = request.FileName,
                FileExtension = ext,
                StoragePath = request.StoragePath,
                DocumentType = request.DocumentType,
                FileSizeBytes = request.FileSizeBytes,
                FileSha256 = request.FileSha256,
                ContentType = request.ContentType,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.ClientDepositDocuments.Add(doc);

            var auditLog = new FactoringAuditLog
            {
                CompanyId = companyId,
                ClientBankDepositId = deposit.Id,
                ActionType = "DOCUMENTO_ADJUNTO",
                Description = $"Documento '{request.FileName}' ({request.DocumentType}) adjuntado al depósito {deposit.DepositFolio}.",
                EventTimestampUtc = DateTime.UtcNow,
                IntegrityHash = request.FileSha256,
                PerformedBy = createdBy,
                CreatedBy = createdBy,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.FactoringAuditLogs.Add(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new ClientDepositDocumentDto(
                doc.Id,
                companyId,
                deposit.Id,
                doc.FileName,
                doc.FileExtension,
                doc.StoragePath,
                doc.DocumentType,
                doc.FileSizeBytes,
                doc.FileSha256,
                doc.ContentType,
                doc.CreatedAtUtc
            );

            return Result<ClientDepositDocumentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<ClientDepositDocumentDto>.Failure($"Error al adjuntar documento de depósito: {ex.Message}");
        }
    }
}
