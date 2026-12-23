// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01135LegacyDtos.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    // =========================================================================
    // L692: brwCalendarioDiasFestivos.aspx (StatutoryHolidayCalendarRecords)
    // =========================================================================

    public record HolidayCalendarFilterRequest(
        int CompanyId,
        int FiscalYear,
        int? FiscalMonth = null,
        bool? OnlyStatutoryHolidays = null
    );

    public record SaveHolidayCalendarDayRequest(
        int CompanyId,
        int FiscalYear,
        int FiscalMonth,
        int DayNumber,
        DateTime HolidayDate,
        string HolidayName,
        bool IsStatutoryHoliday,
        bool IsHalfDay,
        bool IsMandatoryBankingRestDay,
        decimal OvertimePremiumMultiplier = 2.0000m,
        string? OperationalImpactLevel = "NORMAL",
        string? Notes = null
    );

    public record StatutoryHolidayCalendarDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        int FiscalMonth,
        int DayNumber,
        DateTime HolidayDate,
        string HolidayName,
        bool IsStatutoryHoliday,
        bool IsHalfDay,
        bool IsMandatoryBankingRestDay,
        decimal OvertimePremiumMultiplier,
        string OperationalImpactLevel,
        string Notes,
        DateTime CreatedAtUtc
    );

    // =========================================================================
    // L693: brwCambioImpuestosOperador.aspx (OperatorTaxRateAdjustmentAuthorizationRecords)
    // =========================================================================

    public record OperatorTaxAdjustmentFilterRequest(
        int CompanyId,
        string? OperatorNameOrCode = null,
        string? AuthorizationStatus = null,
        bool? HasInfonavitCredit = null
    );

    public record AuthorizeOperatorTaxAdjustmentRequest(
        int CompanyId,
        int OperatorId,
        string OperatorCode,
        string OperatorFullName,
        string? InfonavitCreditNumber,
        bool HasInfonavitCredit,
        decimal InfonavitRetentionRateOrAmount,
        string? TaxRegimeCode,
        decimal CurrentIsrRetentionRate,
        decimal RequestedIsrRetentionRate,
        string? AdjustmentReason,
        DateTime? EffectiveStartDateUtc,
        string? AuthorizationNotes
    );

    public record RemoveOperatorTaxAdjustmentRequest(
        int CompanyId,
        int RecordId,
        string RemovalReason
    );

    public record OperatorTaxRateAdjustmentDto(
        int Id,
        int CompanyId,
        int OperatorId,
        string OperatorCode,
        string OperatorFullName,
        string InfonavitCreditNumber,
        bool HasInfonavitCredit,
        decimal InfonavitRetentionRateOrAmount,
        string TaxRegimeCode,
        decimal CurrentIsrRetentionRate,
        decimal RequestedIsrRetentionRate,
        string AdjustmentReason,
        string AuthorizationStatus,
        DateTime? EffectiveStartDateUtc,
        DateTime? AuthorizedAtUtc,
        string? AuthorizedBy,
        string? AuthorizationNotes,
        DateTime CreatedAtUtc
    );

    // =========================================================================
    // L694: brwCancelaCFDIEstatusSAT.aspx (SatCfdiCancellationSyncRecords)
    // =========================================================================

    public record SatCfdiCancellationFilterRequest(
        int CompanyId,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? InvoiceFolio = null,
        string? FiscalUuid = null,
        string? CustomerName = null,
        string? SatCancellationStatus = null
    );

    public record SyncSatCfdiStatusRequest(
        int CompanyId,
        int InvoiceId,
        string InvoiceFolio,
        string FiscalUuid,
        string ReceptorRfc,
        string? CustomerName,
        decimal InvoiceTotalAmount,
        string CancellationMotiveCode,
        string? ReplacementUuid,
        string SatCancellationStatus,
        string SatAcceptanceStatus,
        bool RouteLockVerified,
        bool AssetPolicyCancelled,
        string? SyncNotes
    );

    public record ReactivateSatCfdiInvoiceRequest(
        int CompanyId,
        int InvoiceId,
        string JustificationNotes
    );

    public record SatCfdiCancellationSyncDto(
        int Id,
        int CompanyId,
        int InvoiceId,
        string InvoiceFolio,
        string FiscalUuid,
        string ReceptorRfc,
        string CustomerName,
        decimal InvoiceTotalAmount,
        string CancellationMotiveCode,
        string ReplacementUuid,
        string SatCancellationStatus,
        string SatAcceptanceStatus,
        bool RouteLockVerified,
        bool AssetPolicyCancelled,
        DateTime? SatSynchronizedAtUtc,
        string? SatSyncNotes,
        DateTime CreatedAtUtc
    );

    // =========================================================================
    // L695: brwCancelacionAnticiposProveedor.aspx (VendorAdvanceCancellationRecords)
    // =========================================================================

    public record VendorAdvanceCancellationFilterRequest(
        int CompanyId,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? VendorName = null,
        string? CancellationStatus = null
    );

    public record CancelVendorAdvanceRequest(
        int CompanyId,
        int AdvanceId,
        string AdvanceFolio,
        int VendorId,
        string VendorName,
        string? ExpenseConcept,
        int AccountingAccountId,
        string? AccountingAccountNumber,
        decimal AdvanceOriginalAmount,
        decimal AdvanceCancelledAmount,
        string CancellationReason
    );

    public record UncancelVendorAdvanceRequest(
        int CompanyId,
        int AdvanceCancellationRecordId,
        string UncancelReason
    );

    public record VendorAdvanceCancellationDto(
        int Id,
        int CompanyId,
        int AdvanceId,
        string AdvanceFolio,
        int VendorId,
        string VendorName,
        string ExpenseConcept,
        int AccountingAccountId,
        string AccountingAccountNumber,
        decimal AdvanceOriginalAmount,
        decimal AdvanceCancelledAmount,
        DateTime CancellationDateUtc,
        string CancellationStatus,
        string CancellationReason,
        string CancelledBy,
        DateTime CreatedAtUtc
    );

    // =========================================================================
    // L696: brwCancelacionAnticiposProveedor_v2.aspx (VendorAdvanceBalanceAdjustmentRecords)
    // =========================================================================

    public record VendorAdvanceBalanceAdjustmentFilterRequest(
        int CompanyId,
        string? VendorName = null,
        string? AdjustmentStatus = null,
        bool? OnlyWithoutPolicy = null
    );

    public record AdjustVendorAdvanceBalanceRequest(
        int CompanyId,
        int AdvanceId,
        string AdvanceFolio,
        int VendorId,
        string VendorName,
        decimal OriginalBalanceAmount,
        decimal AdjustedBalanceAmount,
        decimal ReleasedAmount,
        bool IsWithoutPolicy,
        string? AdjustmentType,
        string JustificationNotes
    );

    public record VendorAdvanceBalanceAdjustmentDto(
        int Id,
        int CompanyId,
        int AdvanceId,
        string AdvanceFolio,
        int VendorId,
        string VendorName,
        decimal OriginalBalanceAmount,
        decimal AdjustedBalanceAmount,
        decimal ReleasedAmount,
        bool IsWithoutPolicy,
        string AdjustmentType,
        string AdjustmentStatus,
        string JustificationNotes,
        DateTime AdjustedAtUtc,
        string AdjustedBy,
        DateTime CreatedAtUtc
    );

    // =========================================================================
    // L697: brwCancelacionCFDI.aspx (InvoiceCancellationWorkflowRecords)
    // =========================================================================

    public record InvoiceCancellationWorkflowFilterRequest(
        int CompanyId,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        string? InvoiceFolio = null,
        string? FiscalUuid = null,
        string? WorkflowStatus = null
    );

    public record ProcessInvoiceCancellationWorkflowRequest(
        int CompanyId,
        int InvoiceId,
        string InvoiceFolio,
        string FiscalUuid,
        string CancellationReasonCode,
        string? ReplacementInvoiceFolio,
        string? ReplacementFiscalUuid,
        bool RouteLockValidated,
        bool ActiveOrdersRelinked,
        decimal OriginalInvoiceAmount,
        decimal RecalculatedTripAmount,
        string? CancellationNotes
    );

    public record RelinkOrderToReplacementInvoiceRequest(
        int CompanyId,
        int WorkflowRecordId,
        string ReplacementInvoiceFolio,
        string ReplacementFiscalUuid
    );

    public record InvoiceCancellationWorkflowDto(
        int Id,
        int CompanyId,
        int InvoiceId,
        string InvoiceFolio,
        string FiscalUuid,
        string CancellationReasonCode,
        string ReplacementInvoiceFolio,
        string ReplacementFiscalUuid,
        bool RouteLockValidated,
        bool ActiveOrdersRelinked,
        decimal OriginalInvoiceAmount,
        decimal RecalculatedTripAmount,
        string WorkflowStatus,
        DateTime CancelledAtUtc,
        string CancelledBy,
        string? CancellationNotes,
        DateTime CreatedAtUtc
    );
}
