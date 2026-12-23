using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableService : IVendorAccountsPayableService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<VendorAccountsPayableService> _logger;

    public VendorAccountsPayableService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<VendorAccountsPayableService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<VendorInvoiceSummaryDto>>> GetVendorInvoicesAsync(
        int companyId,
        int? vendorId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.VendorFiscalInvoices
                .AsNoTracking()
                .Include(v => v.Items)
                .Where(v => v.CompanyId == companyId);

            if (vendorId.HasValue)
            {
                query = query.Where(v => v.VendorId == vendorId.Value);
            }

            var invoices = await query
                .OrderByDescending(v => v.InvoiceDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = invoices.Select(MapToSummaryDto).ToList();
            return Result<IReadOnlyList<VendorInvoiceSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar facturas de proveedores para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<VendorInvoiceSummaryDto>>.Failure($"Error al consultar facturas de proveedores: {ex.Message}");
        }
    }

    public async Task<Result<VendorInvoiceDetailDto>> GetVendorInvoiceByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var invoice = await _dbContext.VendorFiscalInvoices
                .AsNoTracking()
                .Include(v => v.Items)
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (invoice == null)
            {
                return Result<VendorInvoiceDetailDto>.Failure($"No se encontró la factura de proveedor con ID {id}.");
            }

            var detail = new VendorInvoiceDetailDto(
                Invoice: MapToSummaryDto(invoice),
                Items: invoice.Items.Select(MapToItemDto).ToList());

            return Result<VendorInvoiceDetailDto>.Success(detail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar detalle de factura de proveedor ID {Id}", id);
            return Result<VendorInvoiceDetailDto>.Failure($"Error al consultar detalle: {ex.Message}");
        }
    }

    public async Task<Result<VendorInvoiceDetailDto>> CreateVendorInvoiceAsync(
        CreateVendorInvoiceCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IVendorAccountsPayablePolicy>(command.CompanyId);

            decimal subtotal = 0m;
            decimal vatAmount = 0m;
            var items = new List<VendorFiscalInvoiceItem>();

            foreach (var itemCmd in command.Items)
            {
                decimal itemSubtotal = Math.Round(itemCmd.Quantity * itemCmd.UnitPrice, 2);
                decimal itemVat = Math.Round(itemSubtotal * itemCmd.VatRate, 2);
                decimal itemTotal = itemSubtotal + itemVat;

                subtotal += itemSubtotal;
                vatAmount += itemVat;

                items.Add(new VendorFiscalInvoiceItem
                {
                    SatProductCode = itemCmd.SatProductCode,
                    SatUnitCode = itemCmd.SatUnitCode,
                    Description = itemCmd.Description,
                    Quantity = itemCmd.Quantity,
                    UnitPrice = itemCmd.UnitPrice,
                    Subtotal = itemSubtotal,
                    VatAmount = itemVat,
                    TotalAmount = itemTotal,
                    RelatedTripAssignmentId = itemCmd.RelatedTripAssignmentId
                });
            }

            decimal totalAmount = subtotal + vatAmount - command.VatRetentionAmount - command.IsrRetentionAmount;

            var invoice = new VendorFiscalInvoice
            {
                CompanyId = command.CompanyId,
                Folio = command.Folio,
                Serie = command.Serie,
                VendorId = command.VendorId,
                VendorName = command.VendorName,
                VendorRfc = command.VendorRfc.Trim().ToUpperInvariant(),
                FiscalUuid = command.FiscalUuid.Trim().ToUpperInvariant(),
                InvoiceDateUtc = command.InvoiceDateUtc,
                DueDateUtc = command.DueDateUtc,
                Currency = command.Currency,
                ExchangeRate = command.ExchangeRate,
                Subtotal = subtotal,
                VatAmount = vatAmount,
                VatRetentionAmount = command.VatRetentionAmount,
                IsrRetentionAmount = command.IsrRetentionAmount,
                TotalAmount = totalAmount,
                PendingBalance = totalAmount,
                Status = VendorInvoiceStatus.Valid,
                SatStatus = SatValidationStatus.ValidActive,
                ExpenseCategory = command.ExpenseCategory,
                PaymentMethodSat = command.PaymentMethodSat,
                PaymentFormSat = command.PaymentFormSat,
                RequiresDualApproval = totalAmount > policy.DualApprovalThreshold,
                IsPaymentAuthorized = false,
                SecurityHashSha256 = SecurityHelper.ComputeSha256Hash($"{command.CompanyId}|{command.Folio}|{command.FiscalUuid}|{totalAmount}"),
                Items = items
            };

            var validation = policy.ValidateVendorInvoiceForAcceptance(invoice);
            if (!validation.IsAcceptable)
            {
                return Result<VendorInvoiceDetailDto>.Failure(string.Join(" | ", validation.ValidationErrors));
            }

            _dbContext.VendorFiscalInvoices.Add(invoice);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var detail = new VendorInvoiceDetailDto(
                Invoice: MapToSummaryDto(invoice),
                Items: invoice.Items.Select(MapToItemDto).ToList());

            return Result<VendorInvoiceDetailDto>.Success(detail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar factura de proveedor para empresa {CompanyId}", command.CompanyId);
            return Result<VendorInvoiceDetailDto>.Failure($"Error al registrar factura de proveedor: {ex.Message}");
        }
    }

    public async Task<Result<VendorInvoiceSummaryDto>> ValidateSatStatusAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var invoice = await _dbContext.VendorFiscalInvoices
                .Include(v => v.Items)
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (invoice == null)
            {
                return Result<VendorInvoiceSummaryDto>.Failure($"No se encontró la factura de proveedor con ID {id}.");
            }

            invoice.SatStatus = SatValidationStatus.ValidActive;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<VendorInvoiceSummaryDto>.Success(MapToSummaryDto(invoice));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar estatus SAT de factura ID {Id}", id);
            return Result<VendorInvoiceSummaryDto>.Failure($"Error al validar estatus SAT: {ex.Message}");
        }
    }

    public async Task<Result<AuthorizeVendorPaymentResult>> AuthorizeVendorPaymentAsync(
        int id,
        AuthorizeVendorPaymentCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var invoice = await _dbContext.VendorFiscalInvoices
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (invoice == null)
            {
                return Result<AuthorizeVendorPaymentResult>.Failure($"No se encontró la factura con ID {id}.");
            }

            var policy = _policyProvider.GetPolicy<IVendorAccountsPayablePolicy>(invoice.CompanyId);
            var validation = policy.ValidatePaymentAuthorization(invoice, command.AmountToAuthorize);

            if (!validation.IsAllowed)
            {
                return Result<AuthorizeVendorPaymentResult>.Failure(string.Join(" | ", validation.ValidationErrors));
            }

            invoice.IsPaymentAuthorized = true;
            invoice.AuthorizedByUser = command.AuthorizedByUser;
            invoice.AuthorizedAtUtc = DateTime.UtcNow;
            invoice.AuthorizationNotes = command.AuthorizationNotes;
            invoice.Status = VendorInvoiceStatus.Authorized;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var result = new AuthorizeVendorPaymentResult(
                VendorInvoiceId: invoice.Id,
                Folio: invoice.Folio,
                AuthorizedAmount: command.AmountToAuthorize,
                RequiresDualApproval: validation.RequiresDualApproval,
                ApprovalReason: validation.ApprovalReason,
                IsFullyAuthorized: true,
                AuthorizedByUser: command.AuthorizedByUser,
                AuthorizedAtUtc: invoice.AuthorizedAtUtc.Value);

            return Result<AuthorizeVendorPaymentResult>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar pago de factura ID {Id}", id);
            return Result<AuthorizeVendorPaymentResult>.Failure($"Error al autorizar pago: {ex.Message}");
        }
    }

    private static VendorInvoiceSummaryDto MapToSummaryDto(VendorFiscalInvoice v) =>
        new(
            Id: v.Id,
            CompanyId: v.CompanyId,
            Folio: v.Folio,
            Serie: v.Serie,
            VendorId: v.VendorId,
            VendorName: v.VendorName,
            VendorRfc: v.VendorRfc,
            FiscalUuid: v.FiscalUuid,
            InvoiceDateUtc: v.InvoiceDateUtc,
            DueDateUtc: v.DueDateUtc,
            Currency: v.Currency,
            ExchangeRate: v.ExchangeRate,
            Subtotal: v.Subtotal,
            VatAmount: v.VatAmount,
            VatRetentionAmount: v.VatRetentionAmount,
            IsrRetentionAmount: v.IsrRetentionAmount,
            TotalAmount: v.TotalAmount,
            PendingBalance: v.PendingBalance,
            Status: v.Status,
            SatStatus: v.SatStatus,
            ExpenseCategory: v.ExpenseCategory,
            RequiresDualApproval: v.RequiresDualApproval,
            IsPaymentAuthorized: v.IsPaymentAuthorized,
            AuthorizedByUser: v.AuthorizedByUser,
            AuthorizedAtUtc: v.AuthorizedAtUtc,
            SecurityHashSha256: v.SecurityHashSha256,
            ItemsCount: v.Items.Count,
            CreatedAtUtc: v.CreatedAtUtc);

    private static VendorInvoiceItemDto MapToItemDto(VendorFiscalInvoiceItem i) =>
        new(
            Id: i.Id,
            VendorInvoiceId: i.VendorInvoiceId,
            SatProductCode: i.SatProductCode,
            SatUnitCode: i.SatUnitCode,
            Description: i.Description,
            Quantity: i.Quantity,
            UnitPrice: i.UnitPrice,
            Subtotal: i.Subtotal,
            VatAmount: i.VatAmount,
            TotalAmount: i.TotalAmount,
            RelatedTripAssignmentId: i.RelatedTripAssignmentId);
}
