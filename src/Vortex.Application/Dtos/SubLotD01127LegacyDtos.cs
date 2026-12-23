using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// 1. brwAutorizaCasetas.aspx
public record TollBoothAuthorizationDto(
    long Id,
    int CompanyId,
    long LogbookId,
    long UnitId,
    long OperatorEmployeeId,
    string RouteName,
    string BoothName,
    decimal Amount,
    string TagNumber,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Notes);

public record CreateTollBoothReplenishmentRequest(
    long LogbookId,
    long UnitId,
    long OperatorEmployeeId,
    string RouteName,
    string BoothName,
    decimal Amount,
    string TagNumber,
    string? Notes);

public record ProcessTollBoothAuthorizationRequest(
    int AuthorizeFlag, // 1 = Autorizar, 0 = Rechazar
    string? Notes);

public record TollBoothAuthorizationSummaryDto(
    int TotalRequests,
    int PendingCount,
    int AuthorizedCount,
    int RejectedCount,
    decimal TotalAuthorizedAmount);

// 2. brwAutorizacionCXP.aspx
public record VendorAccountsPayableAuthDto(
    long Id,
    int CompanyId,
    string Folio,
    long VendorId,
    string VendorName,
    string InvoiceSeries,
    string InvoiceNumber,
    string FiscalUuid,
    decimal TotalAmount,
    string CurrencyCode,
    string Origin,
    long? PurchaseInvoiceId,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? RejectionReason,
    string RegisteredBy,
    DateTime RegistrationDate);

public record CreateVendorAccountsPayableAuthRequest(
    string Folio,
    long VendorId,
    string VendorName,
    string InvoiceSeries,
    string InvoiceNumber,
    string FiscalUuid,
    decimal TotalAmount,
    string CurrencyCode,
    string Origin,
    long? PurchaseInvoiceId);

public record RejectVendorCxpRequest(
    string? Reason);

public record VendorAccountsPayableSummaryDto(
    int TotalCount,
    int PendingCount,
    int AuthorizedCount,
    int RejectedCount,
    decimal TotalAuthorizedAmount);

// 3. brwAutorizacionFacturaProveedor.aspx
public record VendorTaxInvoiceApprovalDto(
    long Id,
    int CompanyId,
    long RequestId,
    long VendorId,
    string VendorName,
    string VendorEmail,
    string InvoiceSeries,
    string InvoiceNumber,
    string FiscalUuid,
    DateTime DocumentDate,
    decimal Subtotal,
    decimal VatAmount,
    decimal TotalAmount,
    string InstructionLettersSummary,
    string Status,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    long? GeneratedAccountsPayableId,
    string? ApprovalComments,
    bool IsInstructionLetterReleased);

public record CreateVendorTaxInvoiceApprovalRequest(
    long RequestId,
    long VendorId,
    string VendorName,
    string VendorEmail,
    string InvoiceSeries,
    string InvoiceNumber,
    string FiscalUuid,
    DateTime DocumentDate,
    decimal Subtotal,
    decimal VatAmount,
    decimal TotalAmount,
    string InstructionLettersSummary);

public record ProcessVendorTaxInvoiceApprovalRequest(
    string Action, // "AUTORIZAR" or "RECHAZAR"
    string Comments);

public record ReleaseInstructionLetterRequest(
    long TripId);

// 4. brwautorizaciongenerica.aspx
public record GenericTokenAuthorizationDto(
    long Id,
    int CompanyId,
    string AuthorizationToken,
    string TargetModule,
    string TargetEntityId,
    string RequestedBy,
    DateTime ExpiresAtUtc,
    bool IsUsed,
    DateTime? UsedAtUtc,
    string? UsedBy,
    int ResponseStatusCode,
    string ResultMessage);

public record CreateGenericTokenAuthorizationRequest(
    string TargetModule,
    string TargetEntityId,
    int ExpirationMinutes);

public record RedeemGenericTokenAuthorizationRequest(
    string Token);

public record GenericTokenAuthorizationResultDto(
    int StatusCode,
    string Message,
    string UserMessage,
    bool IsSuccess);

// 5. brwAutorizacionPedidosDespacho.aspx
public record DispatchOrderAuthorizationDto(
    long Id,
    int CompanyId,
    long OrderId,
    string LoadNumber,
    long CustomerId,
    string CustomerName,
    string SalesAgreement,
    DateTime? LoadingAppointmentStart,
    DateTime? LoadingAppointmentEnd,
    string OriginCity,
    string DestinationCity,
    string GoodsDescription,
    decimal WeightKg,
    decimal VolumeM3,
    string Status,
    string? ValidatedBy,
    DateTime? ValidatedAtUtc);

public record CreateDispatchOrderAuthorizationRequest(
    long OrderId,
    string LoadNumber,
    long CustomerId,
    string CustomerName,
    string SalesAgreement,
    DateTime? LoadingAppointmentStart,
    DateTime? LoadingAppointmentEnd,
    string OriginCity,
    string DestinationCity,
    string GoodsDescription,
    decimal WeightKg,
    decimal VolumeM3);

public record ValidateDispatchOrderRequest(
    string ValidationType); // "AUTORIZADO" or "RECHAZADO"

// 6. brwAutorizacionRequisicionPersonal.aspx
public record PersonnelRequisitionAuthorizationDto(
    long Id,
    int CompanyId,
    string RequisitionNumber,
    long DepartmentId,
    string DepartmentName,
    long JobPositionId,
    string JobPositionTitle,
    int RequestedHeadcount,
    decimal MonthlySalaryBudget,
    DateTime? RequiredStartDate,
    string Status,
    DateTime? HumanResourcesApprovalDate,
    string? HumanResourcesApprovedBy,
    DateTime? ExecutiveApprovalDate,
    string? ExecutiveApprovedBy,
    string RequestedBy,
    DateTime RequestDate,
    string? Comments);

public record CreatePersonnelRequisitionAuthorizationRequest(
    string RequisitionNumber,
    long DepartmentId,
    string DepartmentName,
    long JobPositionId,
    string JobPositionTitle,
    int RequestedHeadcount,
    decimal MonthlySalaryBudget,
    DateTime? RequiredStartDate,
    string? Comments);

public record AuthorizePersonnelRequisitionsBatchRequest(
    List<long> RequisitionIds,
    DateTime? ApprovalDate,
    string ProfileRole); // CAPITAL HUMANO, DIRECCION, ADMINISTRADOR

public record PersonnelRequisitionsSummaryDto(
    int TotalCount,
    int PendingCount,
    int AuthorizedCount,
    int RejectedCount,
    decimal TotalSalaryBudget);
