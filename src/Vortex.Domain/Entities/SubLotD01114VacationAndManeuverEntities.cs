using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Liquidación de días de vacaciones pagadas no tomadas vinculada al periodo de nómina vigente
/// (abcVacacionesNoTomadas.aspx / e_Nomina_VacacionesPagadasNoTomadas).
/// </summary>
public class VacationNonTakenPayrollSettlementRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public int? VacationPeriodId { get; set; }
    public VacationFiscalPeriodCatalog? VacationPeriod { get; set; }
    public int? PayrollCompanyPeriodId { get; set; }
    public PayrollCompanyPeriodLegacyRecord? PayrollCompanyPeriod { get; set; }

    public string SettlementFolio { get; set; } = string.Empty;
    public DateTime PaymentDateUtc { get; set; }
    public int DaysPaid { get; set; }
    public decimal DailySalarySnapshot { get; set; }
    public decimal BasePayAmount { get; set; }
    public decimal VacationBonusAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public string PayPeriodicity { get; set; } = "SEMANAL";
    public string? Notes { get; set; }
    public string Status { get; set; } = "PAGADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Vale de maniobras asociado a pedido de embarque, booking y contenedor
/// (abcValeManiobras.aspx / e_ValeManiobras).
/// </summary>
public class YardContainerManeuverVoucher : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? OperatingBaseId { get; set; }
    public OperatingBase? OperatingBase { get; set; }
    public int? CustomerShippingOrderId { get; set; }
    public CustomerShippingOrder? CustomerShippingOrder { get; set; }
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public string BookingReference { get; set; } = string.Empty;
    public string ContainerNumber { get; set; } = string.Empty;
    public string? Seals { get; set; }
    public DateTime? OrderDateUtc { get; set; }
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? ExternalOperatorName { get; set; }
    public string? Observations { get; set; }
    public bool IsReconciledToInvoice { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Relación de conciliación entre vales de maniobras de contenedor y facturas
/// (r_ConciliacionValeManiobrasFacturas — bloqueo de eliminación en stp_ValeManiobras_Delete).
/// </summary>
public class YardContainerManeuverInvoiceLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardContainerManeuverVoucherId { get; set; }
    public YardContainerManeuverVoucher? Voucher { get; set; }
    public int? CustomerInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public decimal MatchedAmount { get; set; }
    public string Status { get; set; } = "CONCILIADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
