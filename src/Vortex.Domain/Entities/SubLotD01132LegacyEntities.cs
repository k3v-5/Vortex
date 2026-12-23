using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de Cuentas para Balance General (Legacy dbo.e_CatalogoDeCuentasBalanceGeneral).
/// brwBalanceGeneral.aspx (L674).
/// </summary>
public class GeneralBalanceSheetAccountRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal PreviousMonthBalance { get; set; }
    public decimal CurrentMonthBalance { get; set; }
    public decimal DifferenceAmount { get; set; }
    public string PreviousMonthName { get; set; } = string.Empty;
    public string CurrentMonthName { get; set; } = string.Empty;
    public string Group1 { get; set; } = string.Empty;
    public string Group2 { get; set; } = string.Empty;
    public string Group3 { get; set; } = string.Empty;
    public int Order { get; set; }
    public int Group1Order { get; set; }
    public int Group2Order { get; set; }
    public int Group3Order { get; set; }
    public int ShowSumSub { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public int? TemporaryAccountId { get; set; }
    public int FiscalYear { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Control de Períodos para Balance General (Legacy usp_FinancialStatement_PeriodControl_List).
/// brwbalancegeneral_periodos.aspx (L675).
/// </summary>
public class GeneralBalanceSheetPeriodRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PeriodNumber { get; set; }
    public int FiscalYear { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalAssets { get; set; }
    public decimal TotalLiabilities { get; set; }
    public decimal TotalEquity { get; set; }
    public decimal CalculatedResult { get; set; }
    public string Status { get; set; } = "ABIERTO";
    public bool IsClosed { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? ClosedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cuentas de Balanza de Comprobación SAT (Legacy dbo.CatalogoCuentasSAT / stp_Reporte_BalanzaComprobacion_select).
/// brwbalanzacomprobacionsat.aspx (L676).
/// </summary>
public class SatTrialBalanceAccountRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public string AccountSubType { get; set; } = string.Empty;
    public string SatGroupingCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public int AccountLevel { get; set; }
    public int MajorAccount { get; set; }
    public int RubroId { get; set; }
    public decimal InitialBalance { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public decimal FinalBalance { get; set; }
    public int FiscalYear { get; set; }
    public int MonthNumber { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de Cuentas Bancarias de Tesorería (Legacy dbo.e_BancoCuenta / stp_BancoCuenta_Browser_v1).
/// brwbancocuenta.aspx (L677).
/// </summary>
public class TreasuryBankAccountCatalogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BankId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public string BankContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVA";
    public string AccountAlias { get; set; } = string.Empty;
    public string AccountType { get; set; } = "CHEQUES";
    public string GeneralLedgerAccount { get; set; } = string.Empty;
    public string ComplementaryLedgerAccount { get; set; } = string.Empty;
    public decimal InitialBalance { get; set; }
    public decimal CurrentBalance { get; set; }
    public DateTime? InitialBalanceDate { get; set; }
    public bool IsActiveForTreasury { get; set; } = true;
    public bool GeneratesDepositVoucher { get; set; } = true;
    public string AssignedBankClientNumber { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Partida de Estado de Cuenta Bancario (Legacy dbo.e_BancoEstadoCuenta / stp_BancoEstadoCuenta_Browser_v1).
/// brwbancoestadocuenta.aspx (L678).
/// </summary>
public class TreasuryBankStatementItemRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? BankReconciliationId { get; set; }
    public int? MovementId { get; set; }
    public string BankAccountNumber { get; set; } = string.Empty;
    public DateTime StatementDate { get; set; }
    public DateTime? ValueDate { get; set; }
    public string Reference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int MovementType { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string ConciliationToken { get; set; } = string.Empty;
    public string OperationDescription { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
    public string TransactionCode { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public decimal StatementBalance { get; set; }
    public string MovementName { get; set; } = string.Empty;
    public string CheckNumber { get; set; } = string.Empty;
    public int? ConsecutiveReference { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Movimiento de Cuenta Bancaria en Tesorería (Legacy dbo.r_BancoMovimientosCuenta / stp_BancoMovimientos_Browser_v1).
/// brwbancomovimientoscuenta.aspx (L679).
/// </summary>
public class TreasuryBankTransactionRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public decimal Amount { get; set; }
    public string Concept { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public DateTime? BankDate { get; set; }
    public int? WorkerId { get; set; }
    public int? BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public int MovementType { get; set; }
    public string Status { get; set; } = "REGISTRADO";
    public string MovementReason { get; set; } = string.Empty;
    public string OwnBankAccount { get; set; } = string.Empty;
    public string ThirdPartyAccount { get; set; } = string.Empty;
    public int? OwnBankAccountId { get; set; }
    public int? ThirdPartyAccountId { get; set; }
    public string Reference { get; set; } = string.Empty;
    public decimal RunningBalance { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal ExchangeRate { get; set; } = 1.0000m;
    public bool IsConciliated { get; set; }
    public DateTime? ConciliationDate { get; set; }
    public int? AccountingVoucherId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
