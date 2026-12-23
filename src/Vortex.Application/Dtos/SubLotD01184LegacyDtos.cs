using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L986: brwprefacturasproveedor.aspx
public record VendorPortalPreInvoiceBrowseItemLegacyDto(
    int Id,
    int CompanyId,
    int VendorId,
    string VendorBusinessName,
    string Folio,
    string Uuid,
    string Serie,
    string FolioFactura,
    DateTime InvoiceDateUtc,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetainedTaxAmount,
    decimal Total,
    string Currency,
    string Status,
    string? VerifiedBy,
    string? AuthorizedBy);

public record ReviewVendorPreInvoiceLegacyRequest(
    int CompanyId,
    int SubmissionId,
    string Action,
    string? Reason,
    string? PerformedBy);

// L987: brwPrestamosExtraordinariosCajaAhorro.aspx
public record ExtraordinarySavingsLoanBrowseItemLegacyDto(
    int Id,
    int CompanyId,
    string LoanFolio,
    int EmployeeId,
    string EmployeeFullName,
    string LoanType,
    decimal PrincipalAmount,
    decimal TotalAmountPayable,
    int TermInstallmentsCount,
    string Status,
    string? PresidentApprovalUserId,
    string? TreasurerApprovalUserId,
    string? CommissionerApprovalUserId);

public record ExtraordinarySavingsLoanDecisionLegacyRequest(
    int CompanyId,
    int LoanId,
    string CommitteeRole,
    bool Authorize,
    string? Reason,
    string? PerformedBy);

// L988: brwpricingautorizacotizacion.aspx
public record PricingQuoteRouteAuthorizationLegacyDto(
    int Id,
    int CompanyId,
    long QuoteId,
    string QuoteFolio,
    string RouteFolio,
    string CustomerName,
    string OriginName,
    string DestinationName,
    decimal TotalCostExpense,
    decimal CustomerSellRate,
    decimal RatePerKm,
    decimal ProfitAmount,
    decimal ProfitMarginPct,
    string ContactName,
    string ContactEmail,
    string RouteStatus,
    int EmailSentCount,
    DateTime? LastEmailSentAtUtc);

public record PricingQuoteRouteAuthorizationQueryResultLegacyDto(
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    IReadOnlyList<PricingQuoteRouteAuthorizationLegacyDto> Routes);

public record SavePricingQuoteRouteAuthorizationLegacyRequest(
    int? Id,
    int CompanyId,
    long QuoteId,
    string QuoteFolio,
    string RouteFolio,
    string CustomerName,
    string OriginName,
    string DestinationName,
    decimal TotalCostExpense,
    decimal CustomerSellRate,
    decimal RatePerKm,
    string? ContactName,
    string? ContactEmail,
    string? RouteStatus,
    string? PerformedBy);

public record DecidePricingQuoteRouteLegacyRequest(
    int CompanyId,
    int RouteRecordId,
    string Action,
    string? PerformedBy);

public record SendPricingQuoteRouteEmailLegacyRequest(
    int CompanyId,
    int RouteRecordId,
    string ToEmail,
    string? CcEmail,
    string? CustomMessage,
    string? PerformedBy);

public record SendPricingQuoteRouteEmailResultLegacyDto(
    int RouteRecordId,
    string FromEmail,
    string ToEmail,
    string Subject,
    int EmailSentCount);
