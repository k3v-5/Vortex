using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BankAccount : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string BankName { get; set; } = "BBVA"; 
    public string AccountNumber { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty; 
    public string Currency { get; set; } = "MXN"; 
    public string Alias { get; set; } = string.Empty; 
    public string AccountType { get; set; } = "CHEQUES"; 
    public decimal CurrentBalance { get; set; }
    public bool IsActive { get; set; } = true;

    public BankAccountAccounting? Accounting { get; set; }

    public List<BankMovement> Movements { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public BankAccount() { }

    public BankAccount(
        int id,
        int companyId,
        string bankName,
        string accountNumber,
        string clabe,
        string alias,
        string accountType = "CHEQUES",
        string currency = "MXN",
        decimal initialBalance = 0m)
    {
        Id = id;
        CompanyId = companyId;
        BankName = bankName;
        AccountNumber = accountNumber;
        Clabe = clabe;
        Alias = alias;
        AccountType = accountType;
        Currency = currency;
        CurrentBalance = initialBalance;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class BankAccountAccounting
{
    public int Id { get; set; }
    public int BankAccountId { get; set; }
    public string AccountingAccountCode { get; set; } = "1120-001-0001";
    public string? ComplementaryAccountCode { get; set; }
    public string FormatCheckNumber { get; set; } = "FORMATO-STD";
    public bool AllowDirectPayments { get; set; } = true;
    public bool AllowDriverAdvances { get; set; } = true;
    public bool AllowSettlementPayments { get; set; } = true;
}

public class BankMovement : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public int BankAccountId { get; set; }
    public string MovementFolio { get; set; } = string.Empty; 
    public string MovementType { get; set; } = "INGRESO"; 
    public string Category { get; set; } = "COBRO_CLIENTE"; 
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "REGISTRADO"; 

    public string Concept { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty; 
    public string? BeneficiaryOrClientName { get; set; }
    public string? BeneficiaryRfc { get; set; }
    public int? RelatedInvoiceId { get; set; }
    public int? RelatedTripSettlementId { get; set; }

    public BankMovementReconciliation? Reconciliation { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public BankMovement() { }

    public BankMovement(
        int id,
        int companyId,
        int bankAccountId,
        string movementFolio,
        string movementType,
        string category,
        decimal amount,
        string concept,
        string referenceNumber,
        string? beneficiaryOrClientName = null,
        string? beneficiaryRfc = null)
    {
        Id = id;
        CompanyId = companyId;
        BankAccountId = bankAccountId;
        MovementFolio = movementFolio;
        MovementType = movementType;
        Category = category;
        Amount = amount;
        Concept = concept;
        ReferenceNumber = referenceNumber;
        BeneficiaryOrClientName = beneficiaryOrClientName;
        BeneficiaryRfc = beneficiaryRfc;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class BankMovementReconciliation
{
    public int Id { get; set; }
    public int BankMovementId { get; set; }
    public bool IsReconciled { get; set; } = false;
    public DateTime? ReconciledAtUtc { get; set; }
    public string? ReconciledBy { get; set; }
    public DateTime? BankStatementDateUtc { get; set; }
    public string? BankStatementFolio { get; set; }
    public string? ReconciliationNotes { get; set; }
}

public class PaymentComplement : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string Series { get; set; } = "REP";
    public int? BankMovementId { get; set; }
    public DateTime PaymentDateUtc { get; set; } = DateTime.UtcNow;
    public string PaymentForm { get; set; } = "03"; 
    public string Currency { get; set; } = "MXN";
    public decimal TotalAmountPaid { get; set; }
    public string Status { get; set; } = "BORRADOR"; 

    public int ClientId { get; set; }
    public string ClientRfc { get; set; } = string.Empty;
    public string ClientBusinessName { get; set; } = string.Empty;
    public string ClientTaxRegime { get; set; } = "601";
    public string ClientPostalCode { get; set; } = "64000";

    public PaymentComplementStamp? Stamp { get; set; }

    public List<PaymentComplementItem> RelatedDocuments { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public PaymentComplement() { }

    public PaymentComplement(
        int id,
        int companyId,
        string folio,
        string series,
        int clientId,
        string clientRfc,
        string clientBusinessName,
        decimal totalAmountPaid,
        string paymentForm = "03",
        string currency = "MXN")
    {
        Id = id;
        CompanyId = companyId;
        Folio = folio;
        Series = series;
        ClientId = clientId;
        ClientRfc = clientRfc;
        ClientBusinessName = clientBusinessName;
        TotalAmountPaid = totalAmountPaid;
        PaymentForm = paymentForm;
        Currency = currency;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void RecalculateTotals()
    {
        TotalAmountPaid = RelatedDocuments.Sum(d => d.PaidAmount);
    }
}

public class PaymentComplementStamp
{
    public int Id { get; set; }
    public int PaymentComplementId { get; set; }
    public string SatUuid { get; set; } = string.Empty;
    public DateTime StampedAtUtc { get; set; } = DateTime.UtcNow;
    public string SatCertificateNumber { get; set; } = "30001000000400002434";
    public string CfdiStamp { get; set; } = string.Empty;
    public string SatStamp { get; set; } = string.Empty;
    public string OriginalString { get; set; } = string.Empty;
    public string QrCode { get; set; } = string.Empty;
    public string XmlPayload { get; set; } = string.Empty;
    public string PacProvider { get; set; } = "EMULADOR_PAC_OFFLINE";
}

public class PaymentComplementItem
{
    public int Id { get; set; }
    public int PaymentComplementId { get; set; }

    public int RelatedInvoiceId { get; set; }
    public string RelatedInvoiceUuid { get; set; } = string.Empty;
    public string RelatedInvoiceFolio { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public string PaymentMethod { get; set; } = "PPD"; 
    public int InstallmentNumber { get; set; } = 1; 
    public decimal PreviousBalanceAmount { get; set; } 
    public decimal PaidAmount { get; set; } 
    public decimal OutstandingBalanceAmount => Math.Max(0m, PreviousBalanceAmount - PaidAmount); 
}
