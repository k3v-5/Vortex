using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ExpenseConceptB1PolicyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public bool RequiresTrip { get; set; }
    public bool RequiresPromissoryNotes { get; set; }
    public bool IsSalaryAdvance { get; set; }
    public decimal? MaxAdvanceLimitMxn { get; set; }
    public int? MaxRepetitionsPerTrip { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseComplementB1Record : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ConceptB1PolicyId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public string ConceptCategory { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int PaymentMethodId { get; set; }
    public string PaymentMethodName { get; set; } = string.Empty;
    public bool PaymentMethodRequiresEvidence { get; set; }
    public int? TripId { get; set; }
    public string? BitacoraFolio { get; set; }
    public decimal AmountMxn { get; set; }
    public decimal AmountCurrency { get; set; }
    public decimal ExchangeRate { get; set; } = 1m;
    public string Observations { get; set; } = string.Empty;
    public string? PromissoryNoteInfo { get; set; }
    public string? EvidenceReference { get; set; }
    public bool CargoOperador { get; set; }
    public bool SinDeposito { get; set; }
    public bool EsperaRefacciones { get; set; }
    public bool Transferencia { get; set; }
    public int CantidadLlantas { get; set; }
    public bool GastoTransfer { get; set; }
    public bool GastoCarretera { get; set; }
    public int RrpCount { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseComplementMassUploadItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchToken { get; set; } = string.Empty;
    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int? TripId { get; set; }
    public string? BitacoraFolio { get; set; }
    public decimal AmountMxn { get; set; }
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;
    public string PaymentMethodName { get; set; } = string.Empty;
    public string? Observations { get; set; }
    public string Status { get; set; } = "PROCESADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardExpenseComplementLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardExpenseConceptId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int TeamId { get; set; }
    public decimal AmountMxn { get; set; }
    public decimal MaxAllowedAmountMxn { get; set; }
    public string Observations { get; set; } = string.Empty;
    public string? EvidenceReference { get; set; }
    public bool IsLiquidated { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExtraordinaryExpenseMassUploadItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchToken { get; set; } = string.Empty;
    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public string ExpenseType { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public decimal AmountMxn { get; set; }
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;
    public string? Observations { get; set; }
    public bool GenerateReceipt { get; set; }
    public string? BatchLabel { get; set; }
    public string Status { get; set; } = "PROCESADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SettlementExpenseConceptCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public string? AccountingAccount { get; set; }
    public string? AccountingConcept { get; set; }
    public bool IsPerception { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
