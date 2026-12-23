using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L764: brwConfiguracionWebControlDinamicosPorUsuario.aspx
public record SaveUserDynamicWebControlRuleLegacyRequest(
    int CompanyId,
    int TargetUserId,
    string TargetUserLogin,
    string Module,
    string? SubModule,
    string ComponentType,
    string ComponentId,
    string ComponentProperty,
    string PropertyDataType,
    string ComponentValue,
    bool IsActive,
    string User);

public record UserDynamicWebControlRuleLegacyDto(
    int Id,
    int CompanyId,
    int TargetUserId,
    string TargetUserLogin,
    string Module,
    string SubModule,
    string ComponentType,
    string ComponentId,
    string ComponentProperty,
    string PropertyDataType,
    string ComponentValue,
    bool IsActive);

// L765: brwConfiguraNombreArchivoDescarga.aspx
public record DynamicDocumentFileNameItemInput(
    int DocumentId,
    string DocumentName,
    string KeywordType,
    string? FileNamePattern);

public record SaveCompanyDownloadFileNamePolicyLegacyRequest(
    int CompanyId,
    string? InvoiceFileName,
    string? CreditNoteFileName,
    string? DebitNoteFileName,
    string? PaymentsFileName,
    string? ActiveBillingReportFileName,
    List<DynamicDocumentFileNameItemInput>? DynamicDocuments,
    string User);

public record DynamicDocumentFileNameLegacyDto(
    int Id,
    int DocumentId,
    string DocumentName,
    string KeywordType,
    string? FileNamePattern);

public record CompanyDownloadFileNamePolicyLegacyDto(
    int Id,
    int CompanyId,
    string? InvoiceFileName,
    string? CreditNoteFileName,
    string? DebitNoteFileName,
    string? PaymentsFileName,
    string? ActiveBillingReportFileName,
    List<DynamicDocumentFileNameLegacyDto> DynamicDocuments);

// L766: brwConfirmacionCargaCombustible.aspx
public record ConfirmFuelChargeLegacyRequest(
    int CompanyId,
    int? ChargeId,
    int VoucherId,
    string FuelType,
    DateTime ChargeDateUtc,
    string UnitNumber,
    string OperatorName,
    int? ProviderId,
    int? WarehouseId,
    bool ProviderEnabled,
    bool WarehouseEnabled,
    decimal OdometerOrHourmeter,
    bool IsReeferOrBoxTrailer,
    bool IsFullTankVoucher,
    decimal VoucherLiters,
    decimal? ResetLiters,
    decimal DieselPumpLiters,
    decimal DieselUnitPrice,
    decimal DieselSubtotal,
    decimal UreaLiters,
    decimal UreaUnitPrice,
    decimal GasLiters,
    decimal GasUnitPrice,
    decimal TotalChargeAmount,
    string? TicketNumber,
    string User);

public record FuelChargeConfirmationLegacyDto(
    int Id,
    int CompanyId,
    int VoucherId,
    string FuelType,
    DateTime ChargeDateUtc,
    string UnitNumber,
    string OperatorName,
    int? ProviderId,
    int? WarehouseId,
    decimal OdometerOrHourmeter,
    decimal VoucherLiters,
    decimal DieselPumpLiters,
    decimal DieselUnitPrice,
    decimal DieselSubtotal,
    decimal UreaLiters,
    decimal GasLiters,
    decimal TotalChargeAmount,
    string? TicketNumber);

public record FuelChargeConfirmationReportLegacyDto(
    List<FuelChargeConfirmationLegacyDto> Items,
    decimal TotalVoucherLiters,
    decimal TotalPumpLiters,
    decimal TotalChargeAmount);

// L767: brwConfirmacionCitasTaller.aspx
public record UpsertWorkshopAppointmentConfirmationLegacyRequest(
    int CompanyId,
    string AppointmentFolio,
    string UnitNumber,
    string WorkshopName,
    DateTime ScheduledDateUtc,
    string? Notes,
    string User);

public record ProcessWorkshopAppointmentConfirmationsLegacyRequest(
    int CompanyId,
    List<int> AppointmentIds,
    string Action,
    string User);

public record WorkshopAppointmentConfirmationLegacyDto(
    int Id,
    int CompanyId,
    string AppointmentFolio,
    string UnitNumber,
    string WorkshopName,
    DateTime ScheduledDateUtc,
    string Status,
    string? ConfirmedOrRejectedBy,
    DateTime? ConfirmedOrRejectedAtUtc,
    string? Notes);

// L768: brwConfirmaMovRevoltura.aspx
public record UpsertMixturePreparationLegacyRequest(
    int CompanyId,
    string MixtureFolio,
    string FormulaPreparer,
    decimal ScheduledQuantity,
    string User);

public record FinalizeMixturePreparationLegacyRequest(
    int CompanyId,
    int MixtureId,
    decimal ConfirmedQuantity,
    string User);

public record MixturePreparationLegacyDto(
    int Id,
    int CompanyId,
    string MixtureFolio,
    string FormulaPreparer,
    decimal ScheduledQuantity,
    decimal ConfirmedQuantity,
    string Status,
    DateTime? FinalizedAtUtc,
    string? FinalizedBy);

// L769: brwConfirmarPagos.aspx
public record UpsertSupplierPaymentConfirmationLegacyRequest(
    int CompanyId,
    string? PurchaseOrderNumber,
    string SupplierName,
    string? FiscalUuid,
    string? Series,
    string InvoiceNumber,
    DateTime InvoiceDateUtc,
    DateTime? PaymentDateUtc,
    string Status,
    string? CurrencyCode,
    decimal Subtotal,
    decimal TransferredTaxAmount,
    decimal WithheldTaxAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    int? ExpensePolicyNumber,
    string? Reference,
    string? ExpenseConcept,
    Dictionary<string, decimal>? DynamicTaxes,
    string User);

public record SupplierPaymentConfirmationFilterLegacyRequest(
    int CompanyId,
    string? PurchaseOrderNumber,
    string? SupplierName,
    string? Series,
    string? InvoiceNumber,
    string? FiscalUuid,
    int BalanceMode,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    int? ExpensePolicyNumber,
    string? Reference,
    string? ExpenseConcept);

public record SupplierPaymentConfirmationRowLegacyDto(
    int Id,
    int CompanyId,
    string PurchaseOrderNumber,
    string SupplierName,
    string FiscalUuid,
    string Series,
    string InvoiceNumber,
    DateTime InvoiceDateUtc,
    DateTime? PaymentDateUtc,
    string Status,
    string CurrencyCode,
    decimal Subtotal,
    decimal TransferredTaxAmount,
    decimal WithheldTaxAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal BalanceAmount,
    int? ExpensePolicyNumber,
    string? Reference,
    string? ExpenseConcept,
    Dictionary<string, decimal> DynamicTaxes);

public record SupplierPaymentConfirmationSummaryLegacyDto(
    List<SupplierPaymentConfirmationRowLegacyDto> Rows,
    bool ShowDepositInvoicePdf,
    decimal SumTransferredTax,
    decimal SumWithheldTax,
    decimal SumTotal,
    decimal SumPaid,
    decimal SumBalance,
    List<string> TransferredTaxColumns,
    List<string> WithheldTaxColumns,
    Dictionary<string, decimal> DynamicTaxTotals);
