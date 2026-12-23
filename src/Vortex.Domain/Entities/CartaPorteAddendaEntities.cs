using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum CartaPorteCfdiType
{
    Ingreso = 1,
    Traslado = 2
}

public enum CartaPorteStatus
{
    Borrador = 1,
    Timbrada = 2,
    Cancelada = 3,
    Sustituida = 4,
    EnProcesoTimbrado = 5
}

public enum CorporateAddendaType
{
    WalmartAmece = 1,
    SorianaCedis = 2,
    TerniumSteel = 3,
    FordAutomotive = 4,
    GeneralMotorsMgo = 5,
    MabeCommercial = 6,
    PemexLogistics = 7,
    AmazonASN = 8,
    GenericaPersonalizada = 9
}

public class CartaPorteDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int? AssignmentOrderId { get; set; }
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public CartaPorteCfdiType CfdiType { get; set; } = CartaPorteCfdiType.Ingreso;
    public string VersionCpp { get; set; } = "3.1";
    public string IdCCP { get; set; } = string.Empty; 
    public DateTime IssuedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StampedAtUtc { get; set; }
    public string SatUuid { get; set; } = string.Empty;
    public string PacProvider { get; set; } = "EDICOM / SAT PAC";
    public string SatCertificateNumber { get; set; } = string.Empty;
    public string DigitalSeal { get; set; } = string.Empty;
    public string OriginalChain { get; set; } = string.Empty;
    public bool IsInternationalTransport { get; set; } = false;
    public string? CustomsPortCode { get; set; }
    public decimal TotalDistanceCoveredKm { get; set; } = 0.0m;
    public decimal GrossWeightTotalKg { get; set; } = 0.0m;
    public int TotalCargoItemsCount { get; set; } = 0;
    public string VehicleConfigurationCode { get; set; } = "T3S2";
    public string VehicleLicensePlate { get; set; } = string.Empty;
    public string TrailerLicensePlate { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverRfc { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;
    public CartaPorteStatus Status { get; set; } = CartaPorteStatus.Borrador;
    public string? CancellationReasonCode { get; set; } 
    public string? ReplacementUuid { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancellationUser { get; set; }
    public string CustomerBusinessName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public decimal TotalFreightAmount { get; set; } = 0.0m;
    public decimal TotalVatAmount { get; set; } = 0.0m;
    public decimal TotalRetentionAmount { get; set; } = 0.0m;
    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<CartaPorteCargoItem> CargoItems { get; set; } = new List<CartaPorteCargoItem>();
    public virtual ICollection<CartaPorteLocationStop> LocationStops { get; set; } = new List<CartaPorteLocationStop>();
    public virtual CustomerCorporateAddenda? CorporateAddenda { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteCargoItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CartaPorteDocumentId { get; set; }
    public string SatProductServiceCode { get; set; } = string.Empty; 
    public string? StccCode { get; set; } 
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1.0m;
    public string SatUnitCode { get; set; } = "KGM"; 
    public string UnitMeasurementDescription { get; set; } = "Kilogramos";
    public decimal WeightInKg { get; set; } = 0.0m;
    public bool IsHazardousMaterial { get; set; } = false;
    public string? HazardousMaterialKey { get; set; } 
    public string? PackagingTypeKey { get; set; } 
    public string? CustomsTariffFraction { get; set; } 
    public string? ForeignTradeUuid { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal EstimatedCommercialValue { get; set; } = 0.0m;
    public string? DimensionsDimensionsCm { get; set; } 
    public string? LogisticsBatchNumber { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CartaPorteLocationStop : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CartaPorteDocumentId { get; set; }
    public string LocationType { get; set; } = "Origen"; 
    public int SequenceOrder { get; set; } = 1;
    public string LocationIdSat { get; set; } = "OR000001"; 
    public string SenderReceiverRfc { get; set; } = string.Empty;
    public string SenderReceiverName { get; set; } = string.Empty;
    public DateTime EstimatedDepartureArrivalUtc { get; set; } = DateTime.UtcNow;
    public decimal DistanceCoveredKm { get; set; } = 0.0m;
    public string StreetAddress { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string NeighborhoodColonia { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string MunicipalityCity { get; set; } = string.Empty;
    public string StateCodeSat { get; set; } = "NLE";
    public string CountryCodeSat { get; set; } = "MEX";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerCorporateAddenda : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CartaPorteDocumentId { get; set; }
    public int CompanyId { get; set; }
    public CorporateAddendaType AddendaType { get; set; } = CorporateAddendaType.GenericaPersonalizada;
    public string CustomerIdentifier { get; set; } = string.Empty;
    public string VendorNumber { get; set; } = string.Empty; 
    public string PurchaseOrderNumber { get; set; } = string.Empty; 
    public string DeliveryRemisionNumber { get; set; } = string.Empty; 
    public string DistributionCenterCedis { get; set; } = string.Empty; 
    public string DestinationStoreCode { get; set; } = string.Empty;
    public string RawAddendaXml { get; set; } = string.Empty; 
    public bool IsValidatedAgainstSchema { get; set; } = true;
    public string ValidationMessage { get; set; } = "Addenda XML validada con éxito.";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateAddendaLayoutConfig : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public CorporateAddendaType AddendaType { get; set; } = CorporateAddendaType.GenericaPersonalizada;
    public string XmlSchemaNamespace { get; set; } = string.Empty;
    public string DefaultVendorCode { get; set; } = string.Empty;
    public bool RequiresPurchaseOrderValidation { get; set; } = true;
    public bool RequiresCedisValidation { get; set; } = true;
    public string CustomFieldsJsonMapping { get; set; } = "{}";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ThirdPartyCartaPorteValidation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int? ThirdPartyCarrierId { get; set; }
    public string ProviderRfc { get; set; } = string.Empty;
    public string ProviderBusinessName { get; set; } = string.Empty;
    public string SatUuid { get; set; } = string.Empty;
    public string IdCCP { get; set; } = string.Empty;
    public DateTime StampedDate { get; set; } = DateTime.UtcNow;
    public decimal SubtotalFreight { get; set; } = 0.0m;
    public decimal VatTransferred16 { get; set; } = 0.0m;
    public decimal VatRetained4 { get; set; } = 0.0m;
    public decimal TotalAmount { get; set; } = 0.0m;
    public bool HasValidCartaPorteComplement { get; set; } = true;
    public bool IsRetention4PercentCompliant { get; set; } = true;
    public string SatStatus { get; set; } = "Vigente"; 
    public string ValidationSummary { get; set; } = "CFDI y Complemento Carta Porte 3.1 verificado ante SAT.";
    public bool IsApprovedForPayment { get; set; } = false;
    public DateTime? ApprovedAtUtc { get; set; }
    public string? ApprovedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
