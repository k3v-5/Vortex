using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L824: brwEDISRecibidos.aspx
public record ExternalEdiOrderLegacyDto(
    int Id,
    int CompanyId,
    string EdiReference,
    int? ExternalPickupId,
    string ClientName,
    string OriginCity,
    string DestinationCity,
    DateTime ReceivedAtUtc,
    string Status,
    bool RequiresAgreementLink,
    int? LinkedClientId,
    int? LinkedAgreementId,
    string? RateCategoryName,
    string? RejectionReason,
    string? MerchandiseSummary,
    string? StopsSummary);

public record ExternalEdiOrdersQueryResultLegacyDto(
    int ErrorFilesCount,
    IReadOnlyList<ExternalEdiOrderLegacyDto> Orders);

public record UpsertExternalEdiOrderLegacyRequest(
    int CompanyId,
    string EdiReference,
    int? ExternalPickupId,
    string ClientName,
    string OriginCity,
    string DestinationCity,
    DateTime ReceivedAtUtc,
    bool RequiresAgreementLink,
    string? MerchandiseSummary,
    string? StopsSummary,
    string InitialStatus,
    string User);

public record AuthorizeExternalEdiOrderLegacyRequest(
    int CompanyId,
    int EdiOrderId,
    int? LinkedClientId,
    int? LinkedAgreementId,
    string? RateCategoryName,
    string User);

public record RejectExternalEdiOrderLegacyRequest(
    int CompanyId,
    int EdiOrderId,
    string RejectionReason,
    string User);

// L825: brwEdoCtaCajaChica.aspx
public record PettyCashStatementLineLegacyDto(
    int Id,
    DateTime MovementDateUtc,
    string MovementStatus,
    string Concept,
    string DisplayBeneficiary,
    decimal ChargeAmount,
    decimal CreditAmount,
    decimal RunningBalance);

public record PettyCashStatementSummaryLegacyDto(
    int PettyCashBoxId,
    decimal InitialBalance,
    decimal TotalCharges,
    decimal TotalCredits,
    decimal FinalBalance,
    IReadOnlyList<PettyCashStatementLineLegacyDto> Movements);

public record RecordPettyCashStatementMovementLegacyRequest(
    int CompanyId,
    int PettyCashBoxId,
    string PettyCashBoxName,
    DateTime MovementDateUtc,
    string MovementStatus,
    string Concept,
    string RequesterName,
    string BeneficiaryName,
    decimal ChargeAmount,
    decimal CreditAmount,
    string User);

// L826: brwejecutivoscrm.aspx
public record CrmExecutiveDirectoryLegacyDto(
    int Id,
    int CompanyId,
    string ExecutiveName,
    string Status,
    int AssignedCompaniesCount);

public record SaveCrmExecutiveLegacyRequest(
    int CompanyId,
    int Id,
    string ExecutiveName,
    string Status,
    string User);

public record CrmExecutiveAssignedCompanyLegacyDto(
    int Id,
    int CrmExecutiveId,
    string CommercialName,
    string TaxRfc,
    string? PhoneNumber);

public record AssignCompanyToCrmExecutiveLegacyRequest(
    int CompanyId,
    int CrmExecutiveId,
    string CommercialName,
    string TaxRfc,
    string? PhoneNumber,
    string User);

// L827: brwEliminaGastosSinDeposito.aspx
public record UnlinkedAuditedTravelExpenseLegacyDto(
    int Id,
    int CompanyId,
    string ExpenseFolio,
    string OperatorName,
    string TripFolio,
    string ExpenseConcept,
    decimal AuditedAmount,
    DateTime ExpenseDateUtc,
    bool HasLinkedDeposit);

public record RecordUnlinkedAuditedExpenseLegacyRequest(
    int CompanyId,
    string ExpenseFolio,
    string OperatorName,
    string TripFolio,
    string ExpenseConcept,
    decimal AuditedAmount,
    DateTime ExpenseDateUtc,
    bool HasLinkedDeposit,
    string User);

// L828: brwEliminaPedidosMasivamente.aspx
public record PendingFreightOrderMassDeleteLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    string ClientName,
    int AgreementId,
    string AgreementName,
    DateTime OrderDateUtc,
    string OrderStatus);

public record UpsertPendingOrderForMassDeleteLegacyRequest(
    int CompanyId,
    int OrderId,
    string ClientName,
    int AgreementId,
    string AgreementName,
    DateTime OrderDateUtc,
    string User);

public record MassDeletePendingOrdersLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> OrderIds,
    string User);

// L829: brwempresas.aspx
public record CompanyFiscalProfileLegacyDto(
    int Id,
    int CompanyId,
    string LegalBusinessName,
    string TaxRfc,
    string FiscalRegimeCode,
    string CsdCertificateNumber,
    DateTime CsdValidUntilUtc,
    int DaysUntilCsdExpiration,
    bool IsCsdExpired,
    string InvoiceSeries,
    string CartaPorteSeries,
    string ProfileStatus);

public record UpsertCompanyFiscalProfileLegacyRequest(
    int CompanyId,
    string LegalBusinessName,
    string TaxRfc,
    string FiscalRegimeCode,
    string CsdCertificateNumber,
    DateTime CsdValidUntilUtc,
    string InvoiceSeries,
    string CartaPorteSeries,
    string ProfileStatus,
    string User);
