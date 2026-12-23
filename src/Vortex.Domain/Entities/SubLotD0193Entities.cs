using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FleetOwnerProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string TaxIdRfc { get; set; } = string.Empty;
    public decimal CommissionPercentage { get; set; }
    public bool IsPermisionario { get; set; } = true;
    public bool StampOnDispatch { get; set; }
    public decimal PartnerTariff { get; set; }
    public int AccountingAccountId { get; set; }
    public string AccountingAccountName { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public bool CanSettle { get; set; }
    public bool ReceivesAdvances { get; set; }
    public bool ReceivesComplements { get; set; }
    public bool ReceivesDieselVouchers { get; set; }

    public FleetOwnerOperationalProfile? OperationalProfile { get; set; }
    public FleetOwnerAddressAndFiscalProfile? AddressAndFiscalProfile { get; set; }
    public FleetOwnerCsdCredential? CsdCredential { get; set; }
    public FleetOwnerBonusConfiguration? BonusConfiguration { get; set; }
    public FleetOwnerBonusConceptMapping? BonusConceptMapping { get; set; }
    public ICollection<FleetOwnerAdditionalSettlementConcept> AdditionalConcepts { get; set; } = new List<FleetOwnerAdditionalSettlementConcept>();
    public ICollection<FleetOwnerLocalTripRate> LocalTripRates { get; set; } = new List<FleetOwnerLocalTripRate>();
    public ICollection<FleetOwnerBankAccount> BankAccounts { get; set; } = new List<FleetOwnerBankAccount>();
    public ICollection<FleetOwnerTemplateLink> TemplateLinks { get; set; } = new List<FleetOwnerTemplateLink>();
    public ICollection<FleetOwnerBusinessRuleSetting> RuleSettings { get; set; } = new List<FleetOwnerBusinessRuleSetting>();
    public ICollection<FleetOwnerDocumentAttachment> Attachments { get; set; } = new List<FleetOwnerDocumentAttachment>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerOperationalProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public string Observations { get; set; } = string.Empty;
    public string EmployerRegistrationKey { get; set; } = string.Empty;
    public string ExpensePolicy { get; set; } = string.Empty;
    public string AuthorizedExpenseCaptureUsers { get; set; } = string.Empty;
    public string FiscalDataNotes { get; set; } = string.Empty;
    public bool FuelEnabled { get; set; }
    public bool MaintenanceOrderEnabled { get; set; }
    public bool AssignTiresEnabled { get; set; }
    public bool EcmDownloadEnabled { get; set; }
    public bool ExpressExitEnabled { get; set; }
    public bool ForeignLineEnabled { get; set; }
    public bool HasLogo { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerAddressAndFiscalProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public string CountryName { get; set; } = string.Empty;
    public int StateId { get; set; }
    public string StateName { get; set; } = string.Empty;
    public int MunicipalityId { get; set; }
    public string MunicipalityName { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string InteriorNumber { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string FiscalBusinessName { get; set; } = string.Empty;
    public string FiscalRegime { get; set; } = string.Empty;
    public string FiscalPostalCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerCsdCredential : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public string CerFileName { get; set; } = string.Empty;
    public byte[]? CerContent { get; set; }
    public DateTime? CerExpirationDateUtc { get; set; }
    public string KeyFileName { get; set; } = string.Empty;
    public byte[]? KeyContent { get; set; }
    public string CsdPasswordHash { get; set; } = string.Empty;
    public bool HasCsdPassword { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerBonusConfiguration : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public bool PagoDeRepartos { get; set; }
    public bool BonoFinSemana { get; set; }
    public int ViajeBonoFinSemana { get; set; }
    public bool Sabado { get; set; }
    public bool Domingo { get; set; }
    public decimal ImporteBonoFinSemana { get; set; }
    public bool BonoRegional { get; set; }
    public int ViajeBonoRegional { get; set; }
    public decimal ImporteBonoRegional { get; set; }
    public bool VaciosConfirmados { get; set; }
    public decimal ImporteVaciosConfirmados { get; set; }
    public bool ViajesLocales { get; set; }
    public bool ExcesoTonelaje { get; set; }
    public int ViajeExcesoTonelaje { get; set; }
    public decimal ImporteExcesoTonelaje { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerBonusConceptMapping : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public int IdConceptoPagoDeRepartos { get; set; }
    public string ConceptoPagoDeRepartos { get; set; } = string.Empty;
    public int IdConceptoBonoFinSemana { get; set; }
    public string ConceptoBonoFinSemana { get; set; } = string.Empty;
    public int IdConceptoBonoRegional { get; set; }
    public string ConceptoBonoRegional { get; set; } = string.Empty;
    public int IdConceptoVaciosConfirmados { get; set; }
    public string ConceptoVaciosConfirmados { get; set; } = string.Empty;
    public int IdConceptoViajesLocales { get; set; }
    public string ConceptoViajesLocales { get; set; } = string.Empty;
    public int IdConceptoExcesoTonelaje { get; set; }
    public string ConceptoExcesoTonelaje { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerAdditionalSettlementConcept : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public string OperatorType { get; set; } = string.Empty;
    public bool DeliveryEnabled { get; set; }
    public bool PickupEnabled { get; set; }
    public decimal AmountMxn { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerLocalTripRate : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public int InitialTripId { get; set; }
    public int FinalTripId { get; set; }
    public decimal AmountMxn { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerBankAccount : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public string BeneficiaryName { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerTemplateLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public int TemplateId { get; set; }
    public string TemplateType { get; set; } = string.Empty;
    public string TemplateCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerBusinessRuleSetting : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public string RuleCode { get; set; } = string.Empty;
    public string RuleDescription { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetOwnerDocumentAttachment : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetOwnerProfileId { get; set; }
    public FleetOwnerProfile? FleetOwner { get; set; }

    public int DocumentTypeId { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
