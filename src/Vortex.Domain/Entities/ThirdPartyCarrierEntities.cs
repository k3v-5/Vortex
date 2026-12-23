using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ThirdPartyCarrier : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string CommercialName { get; set; } = string.Empty;
    public string TaxIdRfc { get; set; } = string.Empty;
    public string FiscalRegime { get; set; } = "601";
    public string PostalCode { get; set; } = string.Empty;
    public string StreetAddress { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string CarrierType { get; set; } = "HombreCamion"; 
    public string SctPermitType { get; set; } = "TPAF01"; 
    public string SctPermitNumber { get; set; } = string.Empty;
    public decimal CommissionPercentage { get; set; } = 0.00m;
    public bool RequiresCtpatCertification { get; set; } = false;
    public bool IsForeignCarrier { get; set; } = false;
    public string Status { get; set; } = "Activo"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CarrierBankAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int ThirdPartyCarrierId { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string ClabeInterbancaria { get; set; } = string.Empty; 
    public string Currency { get; set; } = "MXN"; 
    public string AccountHolder { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = true;
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CarrierAssignedEquipment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int ThirdPartyCarrierId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleYear { get; set; } = string.Empty;
    public string VehicleConfiguration { get; set; } = "T3S2"; 
    public string InsuranceCarrier { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
    public DateTime InsuranceExpirationDate { get; set; } = DateTime.UtcNow.AddYears(1);
    public string EnvironmentalPolicyNumber { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverTaxIdRfc { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;
    public string Trailer1Plate { get; set; } = string.Empty;
    public string Trailer1Type { get; set; } = "CTR001"; 
    public string? Trailer2Plate { get; set; }
    public string? Trailer2Type { get; set; }
    public string Status { get; set; } = "Disponible"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractedTripAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string AssignmentFolio { get; set; } = string.Empty;
    public int ThirdPartyCarrierId { get; set; }
    public int CarrierAssignedEquipmentId { get; set; }
    public int TripAssignmentOrderId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public decimal AgreedFreightRate { get; set; } = 0.00m;
    public decimal AdvanceFuelAmount { get; set; } = 0.00m;
    public decimal AdvanceTollAmount { get; set; } = 0.00m;
    public decimal AdvanceCashAmount { get; set; } = 0.00m;
    public string Currency { get; set; } = "MXN";
    public DateTime ScheduledDeparture { get; set; } = DateTime.UtcNow;
    public DateTime? ActualDeliveryDate { get; set; }
    public string Status { get; set; } = "Asignado"; 
    public string InstructionSheetNumber { get; set; } = string.Empty; 
    public string CartaPorteFolio { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CarrierFreightSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int SubcontractedTripAssignmentId { get; set; }
    public int ThirdPartyCarrierId { get; set; }
    public decimal GrossFreightAmount { get; set; } = 0.00m;
    public decimal ManeuversAndAccessorials { get; set; } = 0.00m; 
    public decimal TaxableAmount { get; set; } = 0.00m;
    public decimal IvaRate { get; set; } = 0.16m;
    public decimal IvaAmount { get; set; } = 0.00m;
    public decimal IvaWithholdingRate { get; set; } = 0.04m; 
    public decimal IvaWithholdingAmount { get; set; } = 0.00m;
    public decimal ResicoWithholdingRate { get; set; } = 0.00m; 
    public decimal ResicoWithholdingAmount { get; set; } = 0.00m;
    public decimal TotalAdvancesDeduction { get; set; } = 0.00m; 
    public decimal CargoDamageDeduction { get; set; } = 0.00m;
    public decimal NetPayableAmount { get; set; } = 0.00m;
    public string Currency { get; set; } = "MXN";
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Borrador"; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizationDateUtc { get; set; }
    public string PaymentReferenceSpei { get; set; } = string.Empty;
    public DateTime? PaymentDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CarrierInvoiceReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CarrierFreightSettlementId { get; set; }
    public int ThirdPartyCarrierId { get; set; }
    public string CfdiUuid { get; set; } = string.Empty; 
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow;
    public decimal InvoiceTotalAmount { get; set; } = 0.00m;
    public decimal InvoiceIvaWithheld { get; set; } = 0.00m;
    public bool IsSatBlacklistChecked { get; set; } = true;
    public bool SatBlacklistCompliant { get; set; } = true; 
    public string ReconciliationStatus { get; set; } = "Conciliado"; 
    public string ReconciliationRemarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
