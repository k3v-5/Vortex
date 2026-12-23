using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class Customer : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public string CustomerCode { get; set; } = string.Empty; 
    public string LegalName { get; set; } = string.Empty; 
    public string TradeName { get; set; } = string.Empty; 
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string CustomerType { get; set; } = "NACIONAL"; 
    public bool IsActive { get; set; } = true;

    public CustomerCreditProfile? CreditProfile { get; set; }
    public CustomerTaxProfile? TaxProfile { get; set; }

    public List<CustomerPaymentApplication> PaymentApplications { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public Customer() { }

    public Customer(
        int id,
        int companyId,
        string customerCode,
        string legalName,
        string tradeName,
        string contactEmail,
        string contactPhone,
        string customerType = "NACIONAL")
    {
        Id = id;
        CompanyId = companyId;
        CustomerCode = customerCode;
        LegalName = legalName;
        TradeName = tradeName;
        ContactEmail = contactEmail;
        ContactPhone = contactPhone;
        CustomerType = customerType;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class CustomerCreditProfile : Entity<int>, IAuditableEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public decimal CreditLimit { get; set; } 
    public int CreditDays { get; set; } = 30; 
    public decimal CurrentBalance { get; set; } 
    public bool IsCreditBlocked { get; set; } 
    public string? CreditBlockReason { get; set; } 
    public int AllowGraceDays { get; set; } = 0; 
    public bool RequiresCollectionReceipt { get; set; } = true; 
    public string? Notes { get; set; }

    public decimal AvailableCredit => Math.Max(0, CreditLimit - CurrentBalance);

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public CustomerCreditProfile() { }

    public CustomerCreditProfile(
        int id,
        int customerId,
        decimal creditLimit,
        int creditDays = 30,
        decimal currentBalance = 0m,
        int allowGraceDays = 0,
        bool requiresCollectionReceipt = true)
    {
        Id = id;
        CustomerId = customerId;
        CreditLimit = creditLimit;
        CreditDays = creditDays;
        CurrentBalance = currentBalance;
        AllowGraceDays = allowGraceDays;
        RequiresCollectionReceipt = requiresCollectionReceipt;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class CustomerTaxProfile : Entity<int>, IAuditableEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string Rfc { get; set; } = string.Empty; 
    public string FiscalRegime { get; set; } = "601"; 
    public string FiscalPostalCode { get; set; } = "01000"; 
    public string DefaultCfdiUsage { get; set; } = "G03"; 
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = "MEX";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public CustomerTaxProfile() { }

    public CustomerTaxProfile(
        int id,
        int customerId,
        string rfc,
        string fiscalRegime,
        string fiscalPostalCode,
        string defaultCfdiUsage,
        string streetAddress,
        string city,
        string state,
        string country = "MEX")
    {
        Id = id;
        CustomerId = customerId;
        Rfc = rfc;
        FiscalRegime = fiscalRegime;
        FiscalPostalCode = fiscalPostalCode;
        DefaultCfdiUsage = defaultCfdiUsage;
        StreetAddress = streetAddress;
        City = city;
        State = state;
        Country = country;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class CustomerPaymentApplication : Entity<int>, IAuditableEntity
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int InvoiceId { get; set; } 
    public string InvoiceFolio { get; set; } = string.Empty;
    public int? BankMovementId { get; set; } 
    public string ApplicationFolio { get; set; } = string.Empty; 
    public DateTime PaymentDateUtc { get; set; }

    public decimal PreviousBalance { get; set; } 
    public decimal AmountApplied { get; set; } 
    public decimal RemainingBalance { get; set; } 
    public int InstallmentNumber { get; set; } = 1; 

    public string PaymentMethodSat { get; set; } = "03"; 
    public string ReferenceOrTrackingKey { get; set; } = string.Empty; 
    public decimal ExchangeRate { get; set; } = 1.0m; 
    public string Status { get; set; } = "APLICADO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public CustomerPaymentApplication() { }

    public CustomerPaymentApplication(
        int id,
        int companyId,
        int customerId,
        int invoiceId,
        string invoiceFolio,
        string applicationFolio,
        DateTime paymentDateUtc,
        decimal previousBalance,
        decimal amountApplied,
        int installmentNumber = 1,
        string paymentMethodSat = "03",
        string referenceOrTrackingKey = "",
        int? bankMovementId = null,
        decimal exchangeRate = 1.0m,
        string? notes = null)
    {
        Id = id;
        CompanyId = companyId;
        CustomerId = customerId;
        InvoiceId = invoiceId;
        InvoiceFolio = invoiceFolio;
        ApplicationFolio = applicationFolio;
        PaymentDateUtc = paymentDateUtc;
        PreviousBalance = previousBalance;
        AmountApplied = amountApplied;
        RemainingBalance = Math.Max(0, previousBalance - amountApplied);
        InstallmentNumber = installmentNumber;
        PaymentMethodSat = paymentMethodSat;
        ReferenceOrTrackingKey = referenceOrTrackingKey;
        BankMovementId = bankMovementId;
        ExchangeRate = exchangeRate;
        Status = "APLICADO";
        Notes = notes;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
