using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.VendorAccountsPayable.Dtos;

public record VendorInvoiceSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string Serie,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string FiscalUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal IsrRetentionAmount,
    decimal TotalAmount,
    decimal PendingBalance,
    VendorInvoiceStatus Status,
    SatValidationStatus SatStatus,
    string ExpenseCategory,
    bool RequiresDualApproval,
    bool IsPaymentAuthorized,
    string? AuthorizedByUser,
    DateTime? AuthorizedAtUtc,
    string SecurityHashSha256,
    int ItemsCount,
    DateTime CreatedAtUtc);

public record VendorInvoiceItemDto(
    int Id,
    int VendorInvoiceId,
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal VatAmount,
    decimal TotalAmount,
    int? RelatedTripAssignmentId);

public record VendorInvoiceDetailDto(
    VendorInvoiceSummaryDto Invoice,
    List<VendorInvoiceItemDto> Items);

public record CreateVendorInvoiceItemCommand(
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal VatRate,
    int? RelatedTripAssignmentId);

public record CreateVendorInvoiceCommand(
    int CompanyId,
    string Folio,
    string Serie,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string FiscalUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    string Currency,
    decimal ExchangeRate,
    string ExpenseCategory,
    string PaymentMethodSat,
    string PaymentFormSat,
    decimal VatRetentionAmount,
    decimal IsrRetentionAmount,
    List<CreateVendorInvoiceItemCommand> Items);

public record AuthorizeVendorPaymentCommand(
    int VendorInvoiceId,
    decimal AmountToAuthorize,
    string AuthorizedByUser,
    string AuthorizationNotes);

public record AuthorizeVendorPaymentResult(
    int VendorInvoiceId,
    string Folio,
    decimal AuthorizedAmount,
    bool RequiresDualApproval,
    string? ApprovalReason,
    bool IsFullyAuthorized,
    string AuthorizedByUser,
    DateTime AuthorizedAtUtc);

public record CustomerVendorNeteoSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    int CustomerId,
    string CustomerName,
    int VendorId,
    string VendorName,
    int CustomerFreightInvoiceId,
    string CustomerInvoiceFolio,
    int VendorInvoiceId,
    string VendorInvoiceFolio,
    decimal AmountNeteado,
    decimal CustomerInvoicePreviousBalance,
    decimal CustomerInvoiceRemainingBalance,
    decimal VendorInvoicePreviousBalance,
    decimal VendorInvoiceRemainingBalance,
    NeteoStatus Status,
    string AgreementReference,
    string AppliedByUser,
    DateTime AppliedAtUtc,
    string AuditTokenSha256);

public record ApplyNeteoCommand(
    int CompanyId,
    int CustomerFreightInvoiceId,
    int VendorInvoiceId,
    decimal AmountToNeteo,
    string AgreementReference,
    string AppliedByUser,
    string? Notes);

public record ApplyNeteoResult(
    int NeteoId,
    string Folio,
    decimal AmountNeteado,
    decimal CustomerRemainingBalance,
    decimal VendorRemainingBalance,
    string AuditTokenSha256,
    DateTime AppliedAtUtc);

public record VendorAdvancePaymentDto(
    int Id,
    int CompanyId,
    string Folio,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string BankName,
    string AccountOrClabe,
    decimal RequestedAmount,
    decimal AmortizedAmount,
    decimal RemainingBalance,
    VendorAdvanceStatus Status,
    string Reason,
    string RequestedByUser,
    string? AuthorizedByUser,
    DateTime? AuthorizedAtUtc,
    string? DisbursementReference,
    DateTime? DispersedAtUtc,
    DateTime CreatedAtUtc);

public record CreateVendorAdvanceCommand(
    int CompanyId,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string BankName,
    string AccountOrClabe,
    decimal RequestedAmount,
    string Reason,
    string RequestedByUser);

public record AuthorizeVendorAdvanceCommand(
    int AdvanceId,
    string AuthorizedByUser,
    string DisbursementReference);

public record AccountsPayableStatsDto(
    int CompanyId,
    int TotalInvoicesCount,
    int PendingValidationCount,
    int PendingPaymentAuthorizationCount,
    decimal TotalPendingAccountsPayableAmount,
    int NeteosCount,
    decimal TotalNeteadoAmount,
    int ActiveAdvancesCount,
    decimal TotalPendingAdvancesAmount);
