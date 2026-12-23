using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.AccountsPayable.DTOs;
using Vortex.Application.Features.AccountsPayable.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class AccountsPayableService : IAccountsPayableService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public AccountsPayableService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<List<VendorInvoiceDto>>> GetVendorInvoicesAsync(int companyId, string? status, CancellationToken ct = default)
    {
        var query = _dbContext.VendorInvoices
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var entities = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var dtos = entities.Select(MapInvoiceToDto).ToList();
        return Result<List<VendorInvoiceDto>>.Success(dtos);
    }

    public async Task<Result<VendorInvoiceDto>> GetVendorInvoiceByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity == null)
            return Result<VendorInvoiceDto>.Failure($"Factura de proveedor con ID {id} no encontrada.", "NOT_FOUND");

        return Result<VendorInvoiceDto>.Success(MapInvoiceToDto(entity));
    }

    public async Task<Result<VendorInvoiceDto>> CreateVendorInvoiceAsync(int companyId, CreateVendorInvoiceRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IAccountsPayableAndVendorPolicy>(companyId);

        var taxes = policy.CalculateTaxWithholdings(request.Subtotal, request.IsFreightService, request.IsResicoVendor);

        var matching = policy.ValidateThreeWayMatching(
            taxes.TotalAmount,
            request.PurchaseOrderTotal,
            request.ReceivedQuantity,
            request.OrderedQuantity
        );

        var pendingComplementsCount = await _dbContext.VendorInvoices
            .CountAsync(x => x.CompanyId == companyId && x.VendorId == request.VendorId && x.PaymentMethod == "PPD" && x.Status == "PAGADA", ct);

        var compliance = policy.ValidateVendorComplianceStatus(
            request.VendorRfc,
            request.HasPositiveSatOpinion32D,
            pendingComplementsCount
        );

        var dueDate = policy.CalculateVendorPaymentDueDate(request.IssueDateUtc, request.CreditDays);

        var status = !matching.IsMatched
            ? "RECHAZADA_DISCREPANCIA"
            : !compliance.IsApprovedForPayment
                ? compliance.Status
                : "VALIDADA_SAT";

        var entity = new VendorInvoice
        {
            CompanyId = companyId,
            VendorId = request.VendorId,
            VendorRfc = request.VendorRfc,
            VendorLegalName = request.VendorLegalName,
            VendorTradeName = request.VendorTradeName,
            Series = request.Series,
            Folio = request.Folio,
            Uuid = string.IsNullOrWhiteSpace(request.Uuid) ? Guid.NewGuid().ToString().ToUpper() : request.Uuid,
            IssueDateUtc = request.IssueDateUtc,
            StampedAtUtc = DateTime.UtcNow,
            PacProvider = "SAT_OFFLINE_PAC",
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency,
            ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
            Subtotal = request.Subtotal,
            DiscountAmount = request.DiscountAmount,
            VatAmount = taxes.VatAmount,
            VatRetentionAmount = taxes.VatRetentionAmount,
            IncomeTaxRetentionAmount = taxes.IncomeTaxRetentionAmount,
            TotalAmount = taxes.TotalAmount,
            CurrentBalance = taxes.TotalAmount,
            PaymentMethod = request.PaymentMethod,
            PaymentForm = request.PaymentForm,
            CfdiUsage = request.CfdiUsage,
            ExpenseCategory = request.ExpenseCategory,
            Status = status,
            CreditDays = request.CreditDays,
            DueDateUtc = dueDate,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio,
            WorkOrderId = request.WorkOrderId,
            WorkOrderFolio = request.WorkOrderFolio,
            IsThreeWayMatched = matching.IsMatched,
            MatchingNotes = matching.Message,
            IsSatCompliant = compliance.IsApprovedForPayment,
            SatValidationMessage = compliance.Message,
            Notes = request.Notes
        };

        _dbContext.VendorInvoices.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorInvoiceDto>.Success(MapInvoiceToDto(entity));
    }

    public async Task<Result<VendorInvoiceDto>> UpdateVendorInvoiceStatusAsync(int companyId, int id, UpdateVendorInvoiceStatusRequest request, CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorInvoices
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity == null)
            return Result<VendorInvoiceDto>.Failure($"Factura con ID {id} no encontrada.", "NOT_FOUND");

        entity.Status = request.Status;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            entity.Notes = $"{entity.Notes} | {request.Notes}".Trim(' ', '|');
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorInvoiceDto>.Success(MapInvoiceToDto(entity));
    }

    public async Task<Result<AccountsPayableDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var invoices = await _dbContext.VendorInvoices
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        var contraRecibos = await _dbContext.VendorContraRecibos
            .Include(x => x.Items)
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        var schedules = await _dbContext.VendorPaymentSchedules
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.Id)
            .Take(5)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var totalPendingInvoices = invoices.Count(x => x.Status != "PAGADA" && x.Status != "CANCELADA");
        var totalBalance = invoices.Where(x => x.Status != "PAGADA" && x.Status != "CANCELADA").Sum(x => x.CurrentBalance);
        var activeContraRecibosCount = contraRecibos.Count(x => x.Status == "EMITIDO" || x.Status == "AUTORIZADO_PAGO");
        var totalScheduledPayments = contraRecibos.Where(x => x.Status == "AUTORIZADO_PAGO").Sum(x => x.OutstandingAmount);

        var overdueInvoices = invoices.Where(x => x.Status != "PAGADA" && x.Status != "CANCELADA" && x.DueDateUtc < now).ToList();
        var totalOverdueCount = overdueInvoices.Count;
        var totalOverdueBalance = overdueInvoices.Sum(x => x.CurrentBalance);

        var summary = new AccountsPayableDashboardSummaryDto(
            TotalPendingInvoicesCount: totalPendingInvoices,
            TotalAccountsPayableBalanceMxn: totalBalance,
            ActiveContraRecibosCount: activeContraRecibosCount,
            TotalScheduledPaymentsMxn: totalScheduledPayments,
            TotalOverdueInvoicesCount: totalOverdueCount,
            TotalOverdueBalanceMxn: totalOverdueBalance,
            RecentInvoices: invoices.OrderByDescending(x => x.Id).Take(10).Select(MapInvoiceToDto).ToList(),
            ActiveContraRecibos: contraRecibos.OrderByDescending(x => x.Id).Take(5).Select(MapContraReciboToDto).ToList(),
            RecentPaymentBatches: schedules.Select(MapScheduleToDto).ToList()
        );

        return Result<AccountsPayableDashboardSummaryDto>.Success(summary);
    }

    private static VendorInvoiceDto MapInvoiceToDto(VendorInvoice x) =>
        new(
            x.Id,
            x.CompanyId,
            x.VendorId,
            x.VendorRfc,
            x.VendorLegalName,
            x.VendorTradeName,
            x.Series,
            x.Folio,
            x.InvoiceNumber,
            x.Uuid,
            x.IssueDateUtc,
            x.StampedAtUtc,
            x.PacProvider,
            x.Currency,
            x.ExchangeRate,
            x.Subtotal,
            x.DiscountAmount,
            x.VatAmount,
            x.VatRetentionAmount,
            x.IncomeTaxRetentionAmount,
            x.TotalAmount,
            x.CurrentBalance,
            x.PaymentMethod,
            x.PaymentForm,
            x.CfdiUsage,
            x.ExpenseCategory,
            x.Status,
            x.CreditDays,
            x.DueDateUtc,
            x.PurchaseOrderId,
            x.PurchaseOrderFolio,
            x.WorkOrderId,
            x.WorkOrderFolio,
            x.ContraReciboId,
            x.ContraReciboFolio,
            x.IsThreeWayMatched,
            x.MatchingNotes,
            x.IsSatCompliant,
            x.SatValidationMessage,
            x.Notes,
            x.CreatedAtUtc
        );
}
