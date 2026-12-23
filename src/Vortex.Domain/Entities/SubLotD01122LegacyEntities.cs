using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Sesión de conversación con el asistente de IA corporativo (equivalente normalizado de e_Chats).
/// </summary>
public class AiAgentChatSessionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string OriginScreen { get; set; } = "brwAgenteIA";
    public string ThreadId { get; set; } = string.Empty;
    public string AssistantId { get; set; } = "VORTEX-ORCHESTRATOR";
    public string Status { get; set; } = "ACTIVO";
    public string? SystemNotes { get; set; }
    public string? VortexNotes { get; set; }

    public ICollection<AiAgentChatMessageRecord> Messages { get; set; } = new List<AiAgentChatMessageRecord>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Mensaje de conversación del agente de IA con depuración de referencias documentales (e_ChatMensajesPrint).
/// </summary>
public class AiAgentChatMessageRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ChatSessionId { get; set; }
    public string Role { get; set; } = "user";
    public string RawContent { get; set; } = string.Empty;
    public string CleanedContent { get; set; } = string.Empty;
    public string DirectiveType { get; set; } = "STANDARD";
    public string? AttachmentFileName { get; set; }
    public string? AttachmentFileUrl { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string? SystemNotes { get; set; }
    public string? VortexNotes { get; set; }
    public string ActorUser { get; set; } = "SYSTEM";

    public AiAgentChatSessionRecord? ChatSession { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Registro agrupado de conceptos liquidados, apoyos sindicales y convenios de operadores.
/// </summary>
public class SettledConceptSupportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "PERCEPCION";
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public string OperatorName { get; set; } = string.Empty;
    public string UnionSupportName { get; set; } = string.Empty;
    public string SupportBeneficiary { get; set; } = string.Empty;
    public string AgreementName { get; set; } = string.Empty;
    public decimal DeductionAmount { get; set; }
    public decimal SupportAmount { get; set; }
    public decimal PerceptionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de causas por las que no aplica el cálculo del ajuste anual de ISR.
/// </summary>
public class AnnualAdjustmentNoCalcCauseCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Encabezado laboral del cálculo de ajuste anual por trabajador y ejercicio (descomposición de e_nomina_AjusteAnual).
/// </summary>
public class AnnualPayrollAdjustmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string PayrollNumber { get; set; } = string.Empty;
    public int? PayrollReceiptId { get; set; }
    public DateTime? HireDateUtc { get; set; }
    public DateTime? TerminationDateUtc { get; set; }
    public bool AppliesCalculation { get; set; } = true;
    public int? NoAdjustmentCauseCode { get; set; }
    public string? NoAdjustmentCauseName { get; set; }
    public int CompaniesCount { get; set; } = 1;
    public int PaidDays { get; set; }
    public int WorkedDays { get; set; }
    public bool IsLayoutUpdated { get; set; }
    public string Status { get; set; } = "ABIERTO";
    public string? ClosedBy { get; set; }
    public DateTime? ClosedAtUtc { get; set; }

    public AnnualPayrollAdjustmentTaxRecord? TaxBreakdown { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite fiscal 1:1 del cálculo de ISR Art. 152, subsidio y saldos a cargo o compensar del ajuste anual.
/// </summary>
public class AnnualPayrollAdjustmentTaxRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AnnualAdjustmentId { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal AccumulatedTaxableBase { get; set; }
    public decimal ProjectedTaxableBase { get; set; }
    public decimal Art152Tax { get; set; }
    public decimal ApplicableSubsidy { get; set; }
    public decimal AccumulatedSubsidy { get; set; }
    public decimal AnnualTax { get; set; }
    public decimal WithheldTax { get; set; }
    public decimal BalancePayable { get; set; }
    public decimal BalanceCreditable { get; set; }
    public decimal CompensationsWithholdingsApplied { get; set; }
    public decimal FinalTaxPayable { get; set; }
    public decimal FinalTaxCreditable { get; set; }
    public decimal NetSettlementBalance { get; set; }

    public AnnualPayrollAdjustmentRecord? AnnualAdjustment { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
