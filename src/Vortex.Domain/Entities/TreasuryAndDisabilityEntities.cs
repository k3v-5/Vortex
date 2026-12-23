using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum BankAccountType
{
    OperativaConcentradora = 1,
    DispersionNomina = 2,
    CajaChicaFondoFijo = 3,
    DolaresTransferUsd = 4,
    InversionRendimiento = 5
}

public enum BankMovementType
{
    DepositoCliente = 1,
    TransferenciaSpeiEgreso = 2,
    TraspasoEntreCuentas = 3,
    ChequeCobrado = 4,
    ComisionBancaria = 5,
    InteresGanado = 6,
    DevolucionSpei = 7
}

public enum BankReconciliationStatus
{
    Borrador = 1,
    EnProceso = 2,
    Conciliado = 3,
    CerradoConDiferencias = 4
}

public enum CashFlowMovementClassification
{
    Operacion = 1,
    Inversion = 2,
    Financiamiento = 3
}

public enum DisabilityRiskBranchType
{
    RiesgoTrabajoAccidente = 1, 
    RiesgoTrabajoTrayecto = 2,  
    EnfermedadGeneral = 3,      
    MaternidadPrenatal = 4,     
    MaternidadPostnatal = 5     
}

public enum DisabilityCertificateStatus
{
    Inicial = 1,
    Subsecuente = 2,
    AltaMedica = 3,
    ValuacionSecuela = 4,
    Defuncion = 5
}

public class CorporateBankAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string ClabeNumber { get; set; } = string.Empty;
    public string BankKey { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public BankAccountType AccountType { get; set; }
    public decimal InitialBalance { get; set; }
    public decimal CurrentBalance { get; set; }
    public string AccountingLedgerCode { get; set; } = string.Empty;
    public string SatBankCode { get; set; } = string.Empty;
    public bool RequiresDualAuthorization { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BankMovementTransaction> Movements { get; set; } = new List<BankMovementTransaction>();
    public ICollection<ManualBankReconciliationBatch> ReconciliationBatches { get; set; } = new List<ManualBankReconciliationBatch>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BankMovementTransaction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CorporateBankAccountId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public DateTime ValueDate { get; set; }
    public BankMovementType MovementType { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public string ReferenceNumber { get; set; } = string.Empty;
    public string BeneficiaryOrPayerName { get; set; } = string.Empty;
    public string BeneficiaryRfc { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsReconciled { get; set; }
    public int? ManualBankReconciliationBatchId { get; set; }
    public DateTime? ReconciledAtUtc { get; set; }
    public string? ReconciledBy { get; set; }
    public string? AccountingVoucherFolio { get; set; }
    public int? LinkedTripLogisticsId { get; set; }

    public CorporateBankAccount? CorporateBankAccount { get; set; }
    public ManualBankReconciliationBatch? ReconciliationBatch { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ManualBankReconciliationBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CorporateBankAccountId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int MonthNumber { get; set; }
    public DateTime CutoffDate { get; set; }
    public decimal BankStatementClosingBalance { get; set; }
    public decimal BookLedgerClosingBalance { get; set; }
    public decimal InTransitDepositsTotal { get; set; }
    public decimal OutstandingChecksAndChargesTotal { get; set; }
    public decimal NetReconciliationDifference { get; set; }
    public BankReconciliationStatus Status { get; set; }
    public string ReconciliationNotes { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? ApprovedBy { get; set; }

    public CorporateBankAccount? CorporateBankAccount { get; set; }
    public ICollection<BankMovementTransaction> Movements { get; set; } = new List<BankMovementTransaction>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CashFlowCategoryBudget : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public bool IsIncome { get; set; } 
    public CashFlowMovementClassification Classification { get; set; }
    public decimal ProjectedMonthlyBudget { get; set; }
    public decimal RealAccruedAmount { get; set; }
    public decimal VarianceDelta => RealAccruedAmount - ProjectedMonthlyBudget;
    public string AccountingLedgerGroup { get; set; } = string.Empty;
    public string SatGroupCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TreasuryLayOutBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LayoutFolio { get; set; } = string.Empty;
    public int CorporateBankAccountId { get; set; }
    public string BankDestinationProtocol { get; set; } = string.Empty; 
    public DateTime ExecutionDate { get; set; }
    public int TotalTransactionsCount { get; set; }
    public decimal TotalBatchAmount { get; set; }
    public string PayloadSha256Hash { get; set; } = string.Empty;
    public bool IsDispersed { get; set; }
    public DateTime? DispersedAtUtc { get; set; }
    public string? DispersedBy { get; set; }
    public string? BankDispersalTrackingCode { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerMedicalDisability : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CertificateFolioImss { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public DisabilityRiskBranchType RiskBranch { get; set; }
    public DisabilityCertificateStatus CertificateStatus { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int DaysAuthorized { get; set; }
    public decimal SubsidyPercentage { get; set; }
    public decimal BaseDailySalary { get; set; }
    public decimal TotalEstimatedSubsidyAmount { get; set; }
    public string DiagnosisCodeCie10 { get; set; } = string.Empty;
    public string DiagnosisDescription { get; set; } = string.Empty;
    public string MedicalUnitClinicNumber { get; set; } = string.Empty;
    public string AttendingPhysicianName { get; set; } = string.Empty;
    public bool HasDigitalEvidenceAttached { get; set; }
    public string? EvidenceDocumentUrl { get; set; }
    public string? EvidenceSha256 { get; set; }
    public bool IsSubsidizedByCompanyDirectly { get; set; }
    public bool IsRegisteredInSuaIdse { get; set; }
    public string? SuaIncidentRegistrationFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TreasuryLookupItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LookupType { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal NumericValue { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
