// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01131LegacyDtos.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    // =========================================================================
    // 1. brwAutorizarPTU.aspx (L668)
    // =========================================================================
    public record ProfitSharingFilterRequestDto(
        int CompanyId,
        int? PeriodId = null,
        string? Status = null,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? EmployeeSearch = null,
        string? PayrollCategoryNumber = null,
        int? ReceiptId = null,
        string ViewType = "DETALLE"
    );

    public record ProfitSharingReceiptItemDto(
        int Id,
        int CompanyId,
        int PeriodId,
        string EmployeeNumber,
        string EmployeeName,
        decimal TaxableProfitAmount,
        decimal ExemptProfitAmount,
        decimal WithholdingTaxAmount,
        decimal NetProfitSharingAmount,
        decimal TotalWorkedDays,
        decimal AccruedSalary,
        string Status,
        string AuthorizationType,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc
    );

    public record ProfitSharingSummaryItemDto(
        int CompanyId,
        int PeriodId,
        string PeriodName,
        int EmployeeCount,
        decimal TotalTaxableProfitAmount,
        decimal TotalExemptProfitAmount,
        decimal TotalWithholdingTaxAmount,
        decimal TotalNetProfitAmount,
        string Status
    );

    public record AuthorizeProfitSharingRequestDto(
        int CompanyId,
        int PeriodId,
        string AuthorizationType,
        List<int> SelectedPeriodIds,
        string AuthorizerUser
    );

    public record CancelProfitSharingAuthorizationRequestDto(
        int CompanyId,
        int PeriodId,
        string AuthorizationType,
        List<int> SelectedPeriodIds,
        string CancelledByUser
    );

    // =========================================================================
    // 2. brwAutorizarViaticos.aspx (L669)
    // =========================================================================
    public record OperatorPerDiemFilterRequestDto(
        int CompanyId,
        int? VoucherFolio = null,
        string? OperatorSearch = null,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? Concept = null,
        string? Status = null
    );

    public record OperatorPerDiemItemDto(
        int Id,
        int CompanyId,
        int VoucherFolio,
        int AdditionalDepositRequestId,
        string EmployeeNumber,
        string OperatorName,
        DateTime RequestDate,
        DateTime? AuthorizedDate,
        string ExpenseConcept,
        decimal RequestedAmount,
        decimal AuthorizedAmount,
        string Status,
        string? AuthorizedBy
    );

    public record OperatorPerDiemBatchActionItemDto(
        int VoucherFolio,
        int AdditionalDepositRequestId,
        decimal AuthorizedAmount
    );

    public record AuthorizeOperatorPerDiemBatchRequestDto(
        int CompanyId,
        List<OperatorPerDiemBatchActionItemDto> Items,
        string AuthorizerUser,
        string AuthorizerUserId
    );

    public record OperatorPerDiemBatchCancelItemDto(
        int VoucherFolio,
        int AdditionalDepositRequestId
    );

    public record CancelOperatorPerDiemBatchRequestDto(
        int CompanyId,
        List<OperatorPerDiemBatchCancelItemDto> Items,
        string CancelledByUser
    );

    public record RevertOperatorPerDiemToRegisteredRequestDto(
        int CompanyId,
        int VoucherFolio,
        int AdditionalDepositRequestId,
        string User
    );

    // =========================================================================
    // 3. brwAutorizaValeDiesel.aspx (L670)
    // =========================================================================
    public record DieselFuelVoucherInfoRequestDto(
        int CompanyId,
        int VoucherId
    );

    public record DieselFuelVoucherInfoDto(
        int Id,
        int CompanyId,
        int VoucherId,
        string ProviderName,
        string RelatedTripLogFolio,
        string UnitNumber,
        string OperatorCode,
        string OperatorName,
        string RequestingOperatorName,
        string HologramCode,
        DateTime VoucherDate,
        DateTime? ValidUntilDate,
        string FuelType,
        decimal RequestedLiters,
        decimal VoucherAmount,
        bool IsTankFull,
        bool HasOperatorCharge,
        bool HasCgiDelivery,
        string Comments,
        string Status,
        bool CanAuthorizeOrReject
    );

    public record AuthorizeDieselFuelVoucherRequestDto(
        int CompanyId,
        int VoucherId,
        string? AuthorizationEmail,
        string AuthorizerUser
    );

    public record RejectDieselFuelVoucherRequestDto(
        int CompanyId,
        int VoucherId,
        string? AuthorizationEmail,
        string CancelledByUser
    );

    // =========================================================================
    // 4. brwAuxiliarContable.aspx (L671)
    // =========================================================================
    public record GeneralLedgerAuxiliaryFilterRequestDto(
        int CompanyId,
        string? AccountStart = null,
        string? AccountEnd = null,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? Beneficiary = null,
        string? Reference = null,
        string? Concept = null,
        string? PolicyNumber = null,
        string? PolicyType = null,
        string? PolicyStatus = null,
        string? PolicyOrigin = null,
        bool WithDetail = false
    );

    public record GeneralLedgerAuxiliaryItemDto(
        int Id,
        int CompanyId,
        string AccountNumber,
        string AccountName,
        DateTime VoucherDate,
        string VoucherNumber,
        string VoucherType,
        string PolicyOrigin,
        string Reference,
        string Concept,
        string BeneficiaryName,
        decimal InitialBalance,
        decimal DebitAmount,
        decimal CreditAmount,
        decimal RunningBalance,
        string ReportToken,
        bool HasDetail,
        string PolicyStatus
    );

    public record GeneralLedgerAuxiliaryTotalsDto(
        string ReportToken,
        decimal TotalDebits,
        decimal TotalCredits,
        decimal NetBalance
    );

    // =========================================================================
    // 5. brwAyuda.aspx (L672)
    // =========================================================================
    public record SystemModuleHelpRequestDto(
        int CompanyId,
        string PageReference,
        int SectionId = 0
    );

    public record SystemModuleHelpSectionDto(
        int Id,
        int CompanyId,
        string PageReference,
        string SectionTitle,
        string ContentType,
        string TextContent,
        string FileName,
        string FileToken,
        string AssistantId,
        int SortOrder,
        bool IsActive
    );

    public record SystemModuleAssistantIdDto(
        string PageReference,
        string AssistantId
    );

    // =========================================================================
    // 6. brwAñadirQuitarPedidoToFactura.aspx (L673)
    // =========================================================================
    public record FreightOrderInvoiceCandidateFilterRequestDto(
        int CompanyId,
        int InvoiceId,
        int? OrderId = null,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? WaybillFolio = null,
        string? Customer = null,
        string? Container = null,
        string? Booking = null,
        string? Agreement = null,
        decimal? FreightCost = null,
        bool? IsFull = null,
        string? UnitNumber = null,
        string? Operator = null,
        string? Status = null
    );

    public record FreightOrderInvoiceCandidateItemDto(
        int TransportOrderId,
        string WaybillFolio,
        string CustomerName,
        string ContainerNumber,
        string BookingNumber,
        string AgreementFolio,
        decimal FreightCostAmount,
        bool IsFullTrip,
        string UnitNumber,
        string OperatorName,
        string OrderStatus,
        bool IsAttached
    );

    public record AttachOrderToInvoiceRequestDto(
        int CompanyId,
        int InvoiceId,
        int TransportOrderId,
        string User,
        string? ComponentUrl = null
    );

    public record DetachOrderFromInvoiceRequestDto(
        int CompanyId,
        int InvoiceId,
        int TransportOrderId,
        string User,
        string? ComponentUrl = null
    );

    public record InvoiceCustomerNameDto(
        int InvoiceId,
        string CustomerName
    );
}
