using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum OperationalCashFundStatus
{
    ACTIVO = 0,
    EN_ARQUEO = 1,
    SUSPENDIDO = 2,
    CERRADO = 3
}

public enum OperationalCashMovementType
{
    EGRESO_GASTO = 0,
    INGRESO_REEMBOLSO = 1,
    REPOSICION_FONDO = 2,
    DEVOLUCION_SOBRANTE = 3
}

public enum OperationalCashApprovalStatus
{
    BORRADOR = 0,
    SOLICITADO = 1,
    CONFIRMADO = 2,
    AUTORIZADO = 3,
    RECHAZADO = 4
}

public enum ExtraordinaryRouteExpenseStatus
{
    REGISTRADO = 0,
    EN_REVISION = 1,
    APROBADO = 2,
    REEMBOLSADO = 3,
    RECHAZADO = 4
}

public class OperationalCashFund
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string FundCode { get; set; } = string.Empty;
    public string FundName { get; set; } = string.Empty;
    public string TerminalOrHub { get; set; } = string.Empty;
    public int CustodianEmployeeId { get; set; }
    public string CustodianEmployeeName { get; set; } = string.Empty;
    public decimal AssignedAmount { get; set; }
    public decimal CurrentBalance { get; set; }
    public string Currency { get; set; } = "MXN";
    public string BankAccountCode { get; set; } = string.Empty;
    public string AccountingAccountCode { get; set; } = string.Empty;
    public OperationalCashFundStatus Status { get; set; } = OperationalCashFundStatus.ACTIVO;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<OperationalCashMovement> Movements { get; set; } = new List<OperationalCashMovement>();
}

public class OperationalCashMovement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FundId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public OperationalCashMovementType MovementType { get; set; } = OperationalCashMovementType.EGRESO_GASTO;
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;
    public int? RequestingEmployeeId { get; set; }
    public string RequestingEmployeeName { get; set; } = string.Empty;
    public decimal SubtotalAmount { get; set; }
    public decimal TaxesAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string BeneficiaryOrPayee { get; set; } = string.Empty;
    public string ConceptReason { get; set; } = string.Empty;
    public string ReferenceFolio { get; set; } = string.Empty;
    public OperationalCashApprovalStatus ApprovalStatus { get; set; } = OperationalCashApprovalStatus.CONFIRMADO;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public OperationalCashFund? Fund { get; set; }
    public ICollection<OperationalCashVoucher> VoucherDetails { get; set; } = new List<OperationalCashVoucher>();
}

public class OperationalCashVoucher
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int MovementId { get; set; }
    public int ExpenseConceptId { get; set; }
    public string ExpenseConceptCode { get; set; } = string.Empty;
    public string ExpenseConceptName { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string SupplierTaxId { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Taxes { get; set; }
    public decimal Total { get; set; }
    public bool IsDeductibleSat { get; set; } = true;
    public string? AttachmentFileName { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public OperationalCashMovement? Movement { get; set; }
}

public class ExtraordinaryRouteExpense
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? TripAssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public string ExpenseCategory { get; set; } = "MANIOBRA"; 
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public string Justification { get; set; } = string.Empty;
    public string HighwayLocationOrZone { get; set; } = string.Empty;
    public bool IsMassiveLoad { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string ReceiptFolio { get; set; } = string.Empty;
    public ExtraordinaryRouteExpenseStatus Status { get; set; } = ExtraordinaryRouteExpenseStatus.REGISTRADO;
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalCashPolicyEntity
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public decimal MinBalanceThresholdPercent { get; set; } = 25.0m;
    public decimal MaxVoucherAmountWithoutCfdi { get; set; } = 2000.0m;
    public decimal MaxExtraordinaryExpenseLimitAutoApprove { get; set; } = 1500.0m;
    public bool RequireCfdiForFuelOrRepairs { get; set; } = true;
    public bool AllowCashTransfersBetweenFunds { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalCashLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LookupKey { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? AdditionalData { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}
