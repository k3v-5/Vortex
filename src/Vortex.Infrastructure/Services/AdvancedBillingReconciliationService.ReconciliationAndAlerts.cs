using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingReconciliationService
{
    public async Task<Result<PagedResult<PendingDocumentAuditAlertDto>>> GetPendingDocumentAlertsAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        bool? onlyUnresolved = true,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PendingDocumentAuditAlerts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId);

        if (onlyUnresolved.HasValue && onlyUnresolved.Value)
        {
            query = query.Where(a => !a.IsResolved);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(a => a.AlertSeverity == "CRITICO")
            .ThenByDescending(a => a.ElapsedDays)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new PendingDocumentAuditAlertDto(
                a.Id,
                a.CompanyId,
                a.DocumentType,
                a.SourceFolio,
                a.CustomerId,
                a.CustomerName,
                a.DocumentDateUtc,
                a.ElapsedDays,
                a.PendingAmount,
                a.AlertSeverity,
                a.IsResolved,
                a.ResolutionActionNotes
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<PendingDocumentAuditAlertDto>>.Success(
            new PagedResult<PendingDocumentAuditAlertDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<PendingDocumentAuditAlertDto>> CreatePendingDocumentAlertAsync(CreatePendingDocumentAlertCommand command, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedBillingReconciliationPolicy>(command.CompanyId);

        var elapsedDays = (DateTime.UtcNow - command.DocumentDateUtc).Days;
        if (elapsedDays < 0) elapsedDays = 0;

        var severity = command.AlertSeverity;
        if (policy.IsDocumentCriticalPending(elapsedDays))
        {
            severity = "CRITICO";
        }

        var alert = new PendingDocumentAuditAlert
        {
            CompanyId = command.CompanyId,
            DocumentType = command.DocumentType,
            SourceFolio = command.SourceFolio,
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            DocumentDateUtc = command.DocumentDateUtc == default ? DateTime.UtcNow : command.DocumentDateUtc,
            ElapsedDays = elapsedDays,
            PendingAmount = command.PendingAmount,
            AlertSeverity = severity,
            IsResolved = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "AUDIT_MONITOR"
        };

        _dbContext.PendingDocumentAuditAlerts.Add(alert);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new PendingDocumentAuditAlertDto(
            alert.Id,
            alert.CompanyId,
            alert.DocumentType,
            alert.SourceFolio,
            alert.CustomerId,
            alert.CustomerName,
            alert.DocumentDateUtc,
            alert.ElapsedDays,
            alert.PendingAmount,
            alert.AlertSeverity,
            alert.IsResolved,
            alert.ResolutionActionNotes
        );

        return Result<PendingDocumentAuditAlertDto>.Success(dto);
    }

    public async Task<Result<PendingDocumentAuditAlertDto>> ResolvePendingDocumentAlertAsync(ResolvePendingDocumentAlertCommand command, CancellationToken cancellationToken = default)
    {
        var alert = await _dbContext.PendingDocumentAuditAlerts
            .FirstOrDefaultAsync(a => a.Id == command.Id, cancellationToken);

        if (alert == null)
            return Result<PendingDocumentAuditAlertDto>.Failure($"Alerta ID {command.Id} no encontrada.");

        alert.IsResolved = true;
        alert.ResolutionActionNotes = command.ResolutionActionNotes;
        alert.UpdatedAtUtc = DateTime.UtcNow;
        alert.UpdatedBy = "BILLING_AUDITOR";

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new PendingDocumentAuditAlertDto(
            alert.Id,
            alert.CompanyId,
            alert.DocumentType,
            alert.SourceFolio,
            alert.CustomerId,
            alert.CustomerName,
            alert.DocumentDateUtc,
            alert.ElapsedDays,
            alert.PendingAmount,
            alert.AlertSeverity,
            alert.IsResolved,
            alert.ResolutionActionNotes
        );

        return Result<PendingDocumentAuditAlertDto>.Success(dto);
    }

    public async Task<Result<PagedResult<PaymentReconciliationApplicationDto>>> GetPaymentReconciliationsAsync(
        int companyId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.PaymentReconciliationApplications
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.PaymentDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PaymentReconciliationApplicationDto(
                p.Id,
                p.CompanyId,
                p.MasterInvoiceId,
                p.PaymentComplementFolio,
                p.PaymentUuid,
                p.InstallmentNumber,
                p.PreviousBalanceAmount,
                p.PaidAmount,
                p.RemainingBalanceAmount,
                p.PaymentDateUtc,
                p.PaymentForm,
                p.ReconciliationStatus
            ))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<PaymentReconciliationApplicationDto>>.Success(
            new PagedResult<PaymentReconciliationApplicationDto>(items, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<PaymentReconciliationApplicationDto>> CreatePaymentReconciliationAsync(CreatePaymentReconciliationCommand command, CancellationToken cancellationToken = default)
    {
        var invoice = await _dbContext.AdvancedBillingMasterInvoices
            .FirstOrDefaultAsync(i => i.Id == command.MasterInvoiceId, cancellationToken);

        if (invoice == null)
            return Result<PaymentReconciliationApplicationDto>.Failure($"Factura Master ID {command.MasterInvoiceId} no encontrada.");

        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedBillingReconciliationPolicy>(command.CompanyId);

        var prevBalance = invoice.OutstandingBalanceAmount;
        var remainingBalance = prevBalance - command.PaidAmount;
        if (remainingBalance < 0m) remainingBalance = 0m;

        var reconciliation = new PaymentReconciliationApplication
        {
            CompanyId = command.CompanyId,
            MasterInvoiceId = command.MasterInvoiceId,
            PaymentComplementFolio = command.PaymentComplementFolio,
            PaymentUuid = command.PaymentUuid,
            InstallmentNumber = command.InstallmentNumber,
            PreviousBalanceAmount = prevBalance,
            PaidAmount = command.PaidAmount,
            RemainingBalanceAmount = remainingBalance,
            PaymentDateUtc = command.PaymentDateUtc == default ? DateTime.UtcNow : command.PaymentDateUtc,
            PaymentForm = command.PaymentForm,
            ReconciliationStatus = "APLICADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PAYMENT_RECONCILER"
        };

        _dbContext.PaymentReconciliationApplications.Add(reconciliation);

        invoice.OutstandingBalanceAmount = remainingBalance;
        if (policy.CanFinalizeInvoice(remainingBalance))
        {
            invoice.InvoiceStatus = "PAGADA";
        }
        invoice.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new PaymentReconciliationApplicationDto(
            reconciliation.Id,
            reconciliation.CompanyId,
            reconciliation.MasterInvoiceId,
            reconciliation.PaymentComplementFolio,
            reconciliation.PaymentUuid,
            reconciliation.InstallmentNumber,
            reconciliation.PreviousBalanceAmount,
            reconciliation.PaidAmount,
            reconciliation.RemainingBalanceAmount,
            reconciliation.PaymentDateUtc,
            reconciliation.PaymentForm,
            reconciliation.ReconciliationStatus
        );

        return Result<PaymentReconciliationApplicationDto>.Success(dto);
    }
}
