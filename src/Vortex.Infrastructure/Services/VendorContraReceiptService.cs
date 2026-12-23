using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class VendorContraReceiptService : IVendorContraReceiptService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<VendorContraReceiptService> _logger;

    public VendorContraReceiptService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext,
        ILogger<VendorContraReceiptService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    private int ResolveCompanyId(int companyId)
    {
        if (companyId > 0) return companyId;
        if (_tenantContext.CurrentCompanyId > 0) return _tenantContext.CurrentCompanyId;
        return 1;
    }

    public async Task<Result<VendorContraReceiptDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);

        var activeContraReceipts = await _dbContext.VendorContraReceipts
            .Where(r => r.CompanyId == cid && r.Status != ContraReceiptStatus.Cancelled)
            .ToListAsync(ct);

        var totalActive = activeContraReceipts.Count;
        var totalBalance = activeContraReceipts.Sum(r => r.BalanceRemainingAmount);

        var unassignedInvoicesCount = await _dbContext.VendorTaxInvoiceValidations
            .CountAsync(i => i.CompanyId == cid && !i.IsAssignedToContraReceipt, ct);

        var currentMonth = DateTime.UtcNow.Month;
        var currentYear = DateTime.UtcNow.Year;

        var validatedThisMonth = await _dbContext.VendorTaxInvoiceValidations
            .CountAsync(i => i.CompanyId == cid && i.StampedDateUtc.Month == currentMonth && i.StampedDateUtc.Year == currentYear, ct);

        var disbursedThisMonth = activeContraReceipts
            .Where(r => r.ReceptionDateUtc.Month == currentMonth && r.ReceptionDateUtc.Year == currentYear)
            .Sum(r => r.TotalPaidAmount);

        var efosAlerts = await _dbContext.VendorTaxInvoiceValidations
            .CountAsync(i => i.CompanyId == cid && i.IsEfosBlacklisted, ct);

        var diotRecords = await _dbContext.DiotTaxTransactionRecords
            .Where(d => d.CompanyId == cid && d.FiscalYear == currentYear && d.FiscalMonth == currentMonth)
            .ToListAsync(ct);

        var totalDiotRecords = diotRecords.Count;
        var totalDiotVatCreditable = diotRecords.Sum(d => d.PaidVat16Amount + d.PaidVat8BorderAmount);

        var summary = new VendorContraReceiptDashboardSummaryDto(
            totalActive,
            totalBalance,
            unassignedInvoicesCount,
            validatedThisMonth,
            disbursedThisMonth,
            efosAlerts,
            totalDiotRecords,
            totalDiotVatCreditable
        );

        return Result<VendorContraReceiptDashboardSummaryDto>.Success(summary);
    }

    public async Task<PagedResult<VendorContraReceiptDto>> GetContraReceiptsAsync(
        int companyId,
        string? status = null,
        string? search = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var query = _dbContext.VendorContraReceipts
            .Include(r => r.Invoices)
            .Where(r => r.CompanyId == cid)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ContraReceiptStatus>(status, true, out var st))
        {
            query = query.Where(r => r.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(r => r.ContraReceiptFolio.ToLower().Contains(s) ||
                                     r.VendorRfc.ToLower().Contains(s) ||
                                     r.VendorBusinessName.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.ReceptionDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => MapToContraReceiptDto(r))
            .ToListAsync(ct);

        return new PagedResult<VendorContraReceiptDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<VendorContraReceiptDto>> GetContraReceiptByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.VendorContraReceipts
            .Include(r => r.Invoices)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == cid, ct);

        if (entity == null)
            return Result<VendorContraReceiptDto>.Failure($"Contra-recibo con ID #{id} no encontrado.");

        return Result<VendorContraReceiptDto>.Success(MapToContraReceiptDto(entity));
    }

    public async Task<Result<VendorContraReceiptDto>> CreateContraReceiptAsync(CreateVendorContraReceiptDto dto, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(dto.CompanyId);
        var policy = _tenantPolicyProvider.GetPolicy<IVendorContraReceiptPolicy>(cid);

        var exists = await _dbContext.VendorContraReceipts
            .AnyAsync(r => r.CompanyId == cid && r.ContraReceiptFolio == dto.ContraReceiptFolio, ct);
        if (exists)
            return Result<VendorContraReceiptDto>.Failure($"Ya existe un contra-recibo con el folio '{dto.ContraReceiptFolio}'.");

        var scheduledDate = dto.ScheduledPaymentDateUtc > DateTime.MinValue
            ? dto.ScheduledPaymentDateUtc
            : DateTime.UtcNow.AddDays(policy.DefaultCreditDays);

        var contraReceipt = new VendorContraReceipt
        {
            CompanyId = cid,
            ContraReceiptFolio = dto.ContraReceiptFolio,
            VendorId = dto.VendorId,
            VendorRfc = dto.VendorRfc.ToUpperInvariant(),
            VendorBusinessName = dto.VendorBusinessName,
            ReceptionDateUtc = DateTime.UtcNow,
            ScheduledPaymentDateUtc = scheduledDate,
            Status = ContraReceiptStatus.PendingReview,
            Currency = dto.Currency ?? "MXN",
            ExchangeRate = dto.ExchangeRate > 0 ? dto.ExchangeRate : 1.0m,
            PaymentMethodPreferred = dto.PaymentMethodPreferred ?? "PPD",
            PaymentTermsNotes = dto.PaymentTermsNotes ?? $"{policy.DefaultCreditDays} días de crédito comercial",
            ReceptionNotes = dto.ReceptionNotes ?? string.Empty,
            ReceivedByEmployeeName = dto.ReceivedByEmployeeName ?? "Recepcionista CxP",
            Invoices = new List<VendorContraReceiptInvoiceItem>()
        };

        decimal subtotalSum = 0;
        decimal vatSum = 0;
        decimal vatRetSum = 0;
        decimal isrRetSum = 0;
        decimal totalSum = 0;

        foreach (var inv in dto.Invoices)
        {
            var lineTotal = (inv.Subtotal + inv.VatAmount) - (inv.VatRetainedAmount + inv.IsrRetainedAmount);

            var invoiceItem = new VendorContraReceiptInvoiceItem
            {
                PurchaseOrderId = inv.PurchaseOrderId,
                PurchaseOrderFolio = inv.PurchaseOrderFolio,
                InvoiceSeries = inv.InvoiceSeries ?? string.Empty,
                InvoiceFolio = inv.InvoiceFolio,
                SatUuid = inv.SatUuid,
                InvoiceDateUtc = inv.InvoiceDateUtc,
                DueDateUtc = inv.DueDateUtc > DateTime.MinValue ? inv.DueDateUtc : scheduledDate,
                Subtotal = inv.Subtotal,
                VatAmount = inv.VatAmount,
                VatRetainedAmount = inv.VatRetainedAmount,
                IsrRetainedAmount = inv.IsrRetainedAmount,
                TotalAmount = lineTotal,
                AmountPaid = 0,
                PendingBalance = lineTotal,
                AccountingExpenseAccountCode = inv.AccountingExpenseAccountCode ?? "601-01-001",
                ExpenseConceptDescription = inv.ExpenseConceptDescription ?? "Refacciones y consumibles de transporte",
                IsXmlValidatedAgainstSat = true,
                TaxStatus = VendorTaxStatus.SatValidActive
            };

            contraReceipt.Invoices.Add(invoiceItem);

            subtotalSum += inv.Subtotal;
            vatSum += inv.VatAmount;
            vatRetSum += inv.VatRetainedAmount;
            isrRetSum += inv.IsrRetainedAmount;
            totalSum += lineTotal;

            var taxValidation = await _dbContext.VendorTaxInvoiceValidations
                .FirstOrDefaultAsync(t => t.CompanyId == cid && t.SatUuid == inv.SatUuid, ct);
            if (taxValidation != null)
            {
                taxValidation.IsAssignedToContraReceipt = true;
            }
        }

        contraReceipt.SubtotalAmount = subtotalSum;
        contraReceipt.VatTransferred16Amount = vatSum;
        contraReceipt.VatRetainedAmount = vatRetSum;
        contraReceipt.IsrRetainedAmount = isrRetSum;
        contraReceipt.TotalAmount = totalSum;
        contraReceipt.TotalPaidAmount = 0;
        contraReceipt.BalanceRemainingAmount = totalSum;

        _dbContext.VendorContraReceipts.Add(contraReceipt);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Contra-Recibo {Folio} creado con éxito para proveedor {Vendor} con {Count} facturas por un total de {Total}",
            contraReceipt.ContraReceiptFolio, contraReceipt.VendorBusinessName, contraReceipt.Invoices.Count, contraReceipt.TotalAmount);

        return Result<VendorContraReceiptDto>.Success(MapToContraReceiptDto(contraReceipt));
    }

    public async Task<Result<VendorContraReceiptDto>> ApproveContraReceiptAsync(int id, int companyId, string approvedBy, CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var contraReceipt = await _dbContext.VendorContraReceipts
            .Include(r => r.Invoices)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == cid, ct);

        if (contraReceipt == null)
            return Result<VendorContraReceiptDto>.Failure($"Contra-recibo #{id} no encontrado.");

        if (contraReceipt.Status == ContraReceiptStatus.Cancelled)
            return Result<VendorContraReceiptDto>.Failure("No se puede aprobar un contra-recibo cancelado.");

        contraReceipt.Status = ContraReceiptStatus.ApprovedForPayment;
        contraReceipt.ApprovedBySupervisorName = approvedBy;
        contraReceipt.ApprovedAtUtc = DateTime.UtcNow;

        var currentPeriod = DateTime.UtcNow;

        foreach (var inv in contraReceipt.Invoices)
        {
            var diotRecord = new DiotTaxTransactionRecord
            {
                CompanyId = cid,
                FiscalYear = currentPeriod.Year,
                FiscalMonth = currentPeriod.Month,
                BatchFolio = $"DIOT-{currentPeriod.Year}{currentPeriod.Month:D2}-{contraReceipt.ContraReceiptFolio}",
                OperationType = DiotVendorOperationType.GoodsAcquisition,
                VendorType = "04", 
                VendorRfc = contraReceipt.VendorRfc,
                VendorBusinessName = contraReceipt.VendorBusinessName,
                CountryCode = "MEX",
                InvoiceSeriesAndFolio = $"{inv.InvoiceSeries}-{inv.InvoiceFolio}",
                SatUuid = inv.SatUuid,
                PaymentDisbursedDateUtc = contraReceipt.ScheduledPaymentDateUtc,
                ElectronicPaymentFolioOrSpei = $"PEND-SPEI-{contraReceipt.ContraReceiptFolio}",
                BaseAmount16Vat = inv.Subtotal,
                PaidVat16Amount = inv.VatAmount,
                BaseAmount8VatBorder = 0,
                PaidVat8BorderAmount = 0,
                BaseAmount0Vat = 0,
                ExemptAmount = 0,
                RetainedVatAmount = inv.VatRetainedAmount,
                RetainedIsrAmount = inv.IsrRetainedAmount,
                TotalDisbursedPaymentAmount = inv.TotalAmount,
                ExpenseAccountCode = inv.AccountingExpenseAccountCode,
                ConceptNotes = inv.ExpenseConceptDescription,
                IsIncludedInOfficialDeclarationFile = false
            };

            _dbContext.DiotTaxTransactionRecords.Add(diotRecord);
        }

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Contra-Recibo #{Id} aprobado para pago por {User}.", id, approvedBy);

        return Result<VendorContraReceiptDto>.Success(MapToContraReceiptDto(contraReceipt));
    }

    public async Task<Result<VendorContraReceiptDto>> CancelContraReceiptAsync(
        int id,
        int companyId,
        string cancelledBy,
        string cancellationReason,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var contraReceipt = await _dbContext.VendorContraReceipts
            .Include(r => r.Invoices)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == cid, ct);

        if (contraReceipt == null)
            return Result<VendorContraReceiptDto>.Failure($"Contra-recibo #{id} no encontrado.");

        if (contraReceipt.TotalPaidAmount > 0)
            return Result<VendorContraReceiptDto>.Failure($"No se puede cancelar un contra-recibo que ya cuenta con pagos aplicados (${contraReceipt.TotalPaidAmount}).");

        contraReceipt.Status = ContraReceiptStatus.Cancelled;
        contraReceipt.ReceptionNotes += $" | Cancelado por {cancelledBy}: {cancellationReason}";

        foreach (var inv in contraReceipt.Invoices)
        {
            var taxValidation = await _dbContext.VendorTaxInvoiceValidations
                .FirstOrDefaultAsync(t => t.CompanyId == cid && t.SatUuid == inv.SatUuid, ct);
            if (taxValidation != null)
            {
                taxValidation.IsAssignedToContraReceipt = false;
                taxValidation.AssignedContraReceiptId = null;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorContraReceiptDto>.Success(MapToContraReceiptDto(contraReceipt));
    }

    private static VendorContraReceiptDto MapToContraReceiptDto(VendorContraReceipt r)
    {
        return new VendorContraReceiptDto(
            r.Id,
            r.CompanyId,
            r.ContraReceiptFolio,
            r.VendorId,
            r.VendorRfc,
            r.VendorBusinessName,
            r.ReceptionDateUtc,
            r.ScheduledPaymentDateUtc,
            r.Status,
            r.Currency,
            r.ExchangeRate,
            r.SubtotalAmount,
            r.VatTransferred16Amount,
            r.VatTransferred8BorderAmount,
            r.VatRetainedAmount,
            r.IsrRetainedAmount,
            r.TotalAmount,
            r.TotalPaidAmount,
            r.BalanceRemainingAmount,
            r.PaymentMethodPreferred,
            r.PaymentTermsNotes,
            r.ReceptionNotes,
            r.ReceivedByEmployeeName,
            r.ApprovedBySupervisorName,
            r.ApprovedAtUtc,
            r.Invoices.Select(i => new VendorContraReceiptInvoiceItemDto(
                i.Id,
                i.VendorContraReceiptId,
                i.PurchaseOrderId,
                i.PurchaseOrderFolio,
                i.InvoiceSeries,
                i.InvoiceFolio,
                i.SatUuid,
                i.InvoiceDateUtc,
                i.DueDateUtc,
                i.Subtotal,
                i.VatAmount,
                i.VatRetainedAmount,
                i.IsrRetainedAmount,
                i.TotalAmount,
                i.AmountPaid,
                i.PendingBalance,
                i.AccountingExpenseAccountCode,
                i.ExpenseConceptDescription,
                i.IsXmlValidatedAgainstSat,
                i.TaxStatus
            )).ToList()
        );
    }
}
