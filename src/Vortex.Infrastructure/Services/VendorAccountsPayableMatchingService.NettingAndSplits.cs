using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services
{
    public partial class VendorAccountsPayableMatchingService
    {
        public async Task<Result<VendorPayableCustomerNettingDto>> CreateCustomerNettingAsync(
            int companyId,
            CreateCustomerNettingRequest request,
            string username,
            CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.VendorPayableInvoiceId && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<VendorPayableCustomerNettingDto>.Failure($"Factura CXP con ID {request.VendorPayableInvoiceId} no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<IVendorPayableMatchingPolicy>(companyId);

            var validation = policy.ValidateNettingOperation(companyId, invoice.CurrentBalance, request.NettingAmount, request.NettingAmount);
            if (!validation.IsAllowed)
            {
                return Result<VendorPayableCustomerNettingDto>.Failure(validation.Message);
            }

            var requiresDualApproval = policy.IsDualApprovalRequiredForNetting(companyId, request.NettingAmount);
            var initialStatus = requiresDualApproval ? "PENDING_APPROVAL" : "APPROVED";

            var nettingFolio = $"NET-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            var netting = new VendorPayableCustomerNetting
            {
                CompanyId = companyId,
                VendorPayableInvoiceId = request.VendorPayableInvoiceId,
                CustomerReceivableInvoiceId = request.CustomerReceivableInvoiceId,
                CustomerFolio = request.CustomerFolio.Trim(),
                CustomerRfc = request.CustomerRfc.Trim().ToUpperInvariant(),
                CustomerName = request.CustomerName.Trim(),
                NettingFolio = nettingFolio,
                NettingDate = DateTime.UtcNow,
                NettingAmount = request.NettingAmount,
                Currency = request.Currency ?? "MXN",
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
                Status = initialStatus,
                RequestedBy = username,
                ApprovedBy = requiresDualApproval ? null : username,
                Notes = request.Notes,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (initialStatus == "APPROVED")
            {
                invoice.CurrentBalance = Math.Max(0m, invoice.CurrentBalance - request.NettingAmount);
                invoice.Status = invoice.CurrentBalance == 0 ? "PAID" : "PARTIALLY_PAID";
            }

            _dbContext.VendorPayableCustomerNettings.Add(netting);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new VendorPayableCustomerNettingDto(
                netting.Id,
                netting.CompanyId,
                netting.VendorPayableInvoiceId,
                netting.CustomerReceivableInvoiceId,
                netting.CustomerFolio,
                netting.CustomerRfc,
                netting.CustomerName,
                netting.NettingFolio,
                netting.NettingDate,
                netting.NettingAmount,
                netting.Currency,
                netting.ExchangeRate,
                netting.AccountingPolicyNumber,
                netting.Status,
                netting.RequestedBy,
                netting.ApprovedBy,
                netting.CancellationReason,
                netting.Notes
            );

            return Result<VendorPayableCustomerNettingDto>.Success(dto);
        }

        public async Task<Result<List<VendorPayableSplitRecordDto>>> SplitInvoiceAsync(
            int companyId,
            SplitInvoiceRequest request,
            string username,
            CancellationToken ct = default)
        {
            var invoice = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && (companyId == 0 || i.CompanyId == companyId), ct);

            if (invoice == null)
            {
                return Result<List<VendorPayableSplitRecordDto>>.Failure($"Factura con ID {request.InvoiceId} no encontrada.");
            }

            var totalSplit = request.Splits.Sum(s => s.SplitAmount);
            if (totalSplit > invoice.CurrentBalance)
            {
                return Result<List<VendorPayableSplitRecordDto>>.Failure($"La suma de las parcialidades (${totalSplit:N2}) supera el saldo pendiente de la factura (${invoice.CurrentBalance:N2}).");
            }

            var records = new List<VendorPayableSplitRecord>();
            int seq = 1;
            foreach (var s in request.Splits)
            {
                var split = new VendorPayableSplitRecord
                {
                    CompanyId = companyId,
                    VendorPayableInvoiceId = request.InvoiceId,
                    SplitSequence = seq++,
                    SplitAmount = s.SplitAmount,
                    SplitDueDate = s.SplitDueDate,
                    CostCenterCode = s.CostCenterCode,
                    BusinessUnitCode = s.BusinessUnitCode,
                    Status = "PENDING",
                    Notes = s.Notes,
                    CreatedBy = username,
                    CreatedAtUtc = DateTime.UtcNow
                };
                records.Add(split);
            }

            _dbContext.VendorPayableSplitRecords.AddRange(records);
            await _dbContext.SaveChangesAsync(ct);

            var dtos = records.Select(r => new VendorPayableSplitRecordDto(
                r.Id,
                r.CompanyId,
                r.VendorPayableInvoiceId,
                r.SplitSequence,
                r.SplitAmount,
                r.SplitDueDate,
                r.CostCenterCode,
                r.BusinessUnitCode,
                r.Status,
                r.Notes
            )).ToList();

            return Result<List<VendorPayableSplitRecordDto>>.Success(dtos);
        }

        public async Task<Result<AccountsPayableAgingSummaryDto>> GetAgingSummaryAsync(int companyId, CancellationToken ct = default)
        {
            var invoices = await _dbContext.VendorPayableInvoices
                .AsNoTracking()
                .Where(i => (companyId == 0 || i.CompanyId == companyId) && i.CurrentBalance > 0 && !i.IsDeleted)
                .ToListAsync(ct);

            var now = DateTime.UtcNow.Date;
            decimal notDue = 0m;
            decimal d1To30 = 0m;
            decimal d31To60 = 0m;
            decimal d61To90 = 0m;
            decimal d90Plus = 0m;

            foreach (var inv in invoices)
            {
                if (inv.DueDate >= now)
                {
                    notDue += inv.CurrentBalance;
                }
                else
                {
                    var daysOverdue = (now - inv.DueDate.Date).Days;
                    if (daysOverdue <= 30) d1To30 += inv.CurrentBalance;
                    else if (daysOverdue <= 60) d31To60 += inv.CurrentBalance;
                    else if (daysOverdue <= 90) d61To90 += inv.CurrentBalance;
                    else d90Plus += inv.CurrentBalance;
                }
            }

            var summary = new AccountsPayableAgingSummaryDto(
                TotalOutstandingBalance: invoices.Sum(i => i.CurrentBalance),
                CurrentNotDueAmount: notDue,
                Overdue1To30Days: d1To30,
                Overdue31To60Days: d31To60,
                Overdue61To90Days: d61To90,
                OverdueMoreThan90Days: d90Plus,
                TotalActiveInvoicesCount: invoices.Count,
                PendingValidationInvoicesCount: invoices.Count(i => i.Status == "REGISTERED"),
                AuthorizedInvoicesCount: invoices.Count(i => i.Status == "AUTHORIZED")
            );

            return Result<AccountsPayableAgingSummaryDto>.Success(summary);
        }

        public async Task<Result<List<VendorPayableExpenseConceptDto>>> GetExpenseConceptsAsync(int companyId, CancellationToken ct = default)
        {
            var concepts = await _dbContext.VendorPayableExpenseConcepts
                .AsNoTracking()
                .Where(c => (companyId == 0 || c.CompanyId == companyId) && c.IsActive && !c.IsDeleted)
                .Select(c => new VendorPayableExpenseConceptDto(
                    c.Id,
                    c.CompanyId,
                    c.ConceptCode,
                    c.ConceptName,
                    c.Description,
                    c.AccountingAccountCode,
                    c.IsDeductible,
                    c.RequiresXmlValidation,
                    c.RequiresTripAssociation,
                    c.IsActive
                ))
                .ToListAsync(ct);

            return Result<List<VendorPayableExpenseConceptDto>>.Success(concepts);
        }
    }
}
