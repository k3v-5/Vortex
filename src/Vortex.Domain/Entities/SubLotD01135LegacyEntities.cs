// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01135LegacyEntities.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;

namespace Vortex.Domain.Entities
{
    /// <summary>
    /// L692: brwCalendarioDiasFestivos.aspx (Master.StatutoryHolidayCalendarRecords)
    /// Calendario oficial de días festivos e inhábiles estatutarios (LFT / corporativo).
    /// </summary>
    public class StatutoryHolidayCalendarRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int FiscalYear { get; set; }
        public int FiscalMonth { get; set; }
        public int DayNumber { get; set; }
        public DateTime HolidayDate { get; set; }
        public string HolidayName { get; set; } = string.Empty;
        public bool IsStatutoryHoliday { get; set; }
        public bool IsHalfDay { get; set; }
        public bool IsMandatoryBankingRestDay { get; set; }
        public decimal OvertimePremiumMultiplier { get; set; } = 2.0000m;
        public string OperationalImpactLevel { get; set; } = "NORMAL";
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// L693: brwCambioImpuestosOperador.aspx (Payroll.OperatorTaxRateAdjustmentAuthorizationRecords)
    /// Registro y autorización de ajuste de tasas fiscales y crédito Infonavit de operadores.
    /// </summary>
    public class OperatorTaxRateAdjustmentAuthorizationRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int OperatorId { get; set; }
        public string OperatorCode { get; set; } = string.Empty;
        public string OperatorFullName { get; set; } = string.Empty;
        public string InfonavitCreditNumber { get; set; } = string.Empty;
        public bool HasInfonavitCredit { get; set; }
        public decimal InfonavitRetentionRateOrAmount { get; set; }
        public string TaxRegimeCode { get; set; } = string.Empty;
        public decimal CurrentIsrRetentionRate { get; set; }
        public decimal RequestedIsrRetentionRate { get; set; }
        public string AdjustmentReason { get; set; } = string.Empty;
        public string AuthorizationStatus { get; set; } = "PENDIENTE";
        public DateTime? EffectiveStartDateUtc { get; set; }
        public DateTime? AuthorizedAtUtc { get; set; }
        public string? AuthorizedBy { get; set; }
        public string? AuthorizationNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// L694: brwCancelaCFDIEstatusSAT.aspx (Billing.SatCfdiCancellationSyncRecords)
    /// Monitoreo y conciliación de estatus de cancelación CFDI ante servicios SAT.
    /// </summary>
    public class SatCfdiCancellationSyncRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceFolio { get; set; } = string.Empty;
        public string FiscalUuid { get; set; } = string.Empty;
        public string ReceptorRfc { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal InvoiceTotalAmount { get; set; }
        public string CancellationMotiveCode { get; set; } = "02";
        public string ReplacementUuid { get; set; } = string.Empty;
        public string SatCancellationStatus { get; set; } = "EN_PROCESO";
        public string SatAcceptanceStatus { get; set; } = "PENDIENTE";
        public bool RouteLockVerified { get; set; }
        public bool AssetPolicyCancelled { get; set; }
        public DateTime? SatSynchronizedAtUtc { get; set; }
        public string? SatSyncNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// L695: brwCancelacionAnticiposProveedor.aspx (Treasury.VendorAdvanceCancellationRecords)
    /// Cancelación y desvinculación contable de anticipos a proveedores de flota y servicios.
    /// </summary>
    public class VendorAdvanceCancellationRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int AdvanceId { get; set; }
        public string AdvanceFolio { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string ExpenseConcept { get; set; } = string.Empty;
        public int AccountingAccountId { get; set; }
        public string AccountingAccountNumber { get; set; } = string.Empty;
        public decimal AdvanceOriginalAmount { get; set; }
        public decimal AdvanceCancelledAmount { get; set; }
        public DateTime CancellationDateUtc { get; set; }
        public string CancellationStatus { get; set; } = "CANCELADO";
        public string CancellationReason { get; set; } = string.Empty;
        public string CancelledBy { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// L696: brwCancelacionAnticiposProveedor_v2.aspx (Treasury.VendorAdvanceBalanceAdjustmentRecords)
    /// Cancelación y ajuste de saldos de anticipos de proveedores sin póliza o con conciliación parcial.
    /// </summary>
    public class VendorAdvanceBalanceAdjustmentRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int AdvanceId { get; set; }
        public string AdvanceFolio { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public decimal OriginalBalanceAmount { get; set; }
        public decimal AdjustedBalanceAmount { get; set; }
        public decimal ReleasedAmount { get; set; }
        public bool IsWithoutPolicy { get; set; }
        public string AdjustmentType { get; set; } = "SALDO_REMANENTE";
        public string AdjustmentStatus { get; set; } = "APLICADO";
        public string JustificationNotes { get; set; } = string.Empty;
        public DateTime AdjustedAtUtc { get; set; }
        public string AdjustedBy { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    /// <summary>
    /// L697: brwCancelacionCFDI.aspx (Billing.InvoiceCancellationWorkflowRecords)
    /// Flujo integral de cancelación, sustitución y desvinculación de pedidos para CFDI 4.0.
    /// </summary>
    public class InvoiceCancellationWorkflowRecord
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceFolio { get; set; } = string.Empty;
        public string FiscalUuid { get; set; } = string.Empty;
        public string CancellationReasonCode { get; set; } = "01";
        public string ReplacementInvoiceFolio { get; set; } = string.Empty;
        public string ReplacementFiscalUuid { get; set; } = string.Empty;
        public bool RouteLockValidated { get; set; }
        public bool ActiveOrdersRelinked { get; set; }
        public decimal OriginalInvoiceAmount { get; set; }
        public decimal RecalculatedTripAmount { get; set; }
        public string WorkflowStatus { get; set; } = "CANCELADO";
        public DateTime CancelledAtUtc { get; set; }
        public string CancelledBy { get; set; } = string.Empty;
        public string? CancellationNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
