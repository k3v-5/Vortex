using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class InvoiceItem : Entity<int>
{
    public int InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;

    public string ProductServiceCode { get; private set; } = string.Empty;
    public string? ItemCode { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string UnitCode { get; private set; } = "E48";
    public string Unit { get; private set; } = "Servicio";
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal RetentionRate { get; private set; }
    public decimal RetentionAmount { get; private set; }
    public decimal Total { get; private set; }

    protected InvoiceItem() { }

    public InvoiceItem(
        Invoice invoice,
        string productServiceCode,
        string description,
        string unitCode,
        string unit,
        decimal quantity,
        decimal unitPrice,
        decimal taxRate,
        decimal retentionRate,
        string? itemCode = null)
    {
        Invoice = invoice;
        ProductServiceCode = productServiceCode;
        Description = description;
        UnitCode = unitCode;
        Unit = unit;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRate = taxRate;
        RetentionRate = retentionRate;
        ItemCode = itemCode;

        Subtotal = Math.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
        TaxAmount = Math.Round(Subtotal * taxRate, 2, MidpointRounding.AwayFromZero);
        RetentionAmount = Math.Round(Subtotal * retentionRate, 2, MidpointRounding.AwayFromZero);
        Total = Subtotal + TaxAmount - RetentionAmount;
    }
}

public class InvoiceCartaPorte : Entity<int>
{
    public int InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;

    public string Version { get; private set; } = "3.1";
    public string IdCcp { get; private set; } = string.Empty;
    public decimal TotalDistanceKm { get; private set; }

    public string OriginLocation { get; private set; } = string.Empty;
    public string OriginRfc { get; private set; } = string.Empty;
    public string OriginPostalCode { get; private set; } = string.Empty;
    public DateTime DepartureDateUtc { get; private set; }

    public string DestinationLocation { get; private set; } = string.Empty;
    public string DestinationRfc { get; private set; } = string.Empty;
    public string DestinationPostalCode { get; private set; } = string.Empty;
    public DateTime ArrivalDateUtc { get; private set; }

    public string VehiclePlate { get; private set; } = string.Empty;
    public string VehicleConfig { get; private set; } = "T3S2";
    public int VehicleModelYear { get; private set; } = 2024;
    public string SctPermitType { get; private set; } = "TPAF01";
    public string SctPermitNumber { get; private set; } = string.Empty;
    public string InsuranceCompany { get; private set; } = "Qualitas Seguros";
    public string InsurancePolicy { get; private set; } = string.Empty;

    public string OperatorName { get; private set; } = string.Empty;
    public string OperatorRfc { get; private set; } = string.Empty;
    public string OperatorLicense { get; private set; } = string.Empty;

    public string GoodsDescription { get; private set; } = string.Empty;
    public decimal WeightInKg { get; private set; }

    protected InvoiceCartaPorte() { }

    public InvoiceCartaPorte(
        Invoice invoice,
        string idCcp,
        decimal totalDistanceKm,
        string originLocation,
        string originRfc,
        string originPostalCode,
        DateTime departureDateUtc,
        string destinationLocation,
        string destinationRfc,
        string destinationPostalCode,
        DateTime arrivalDateUtc,
        string vehiclePlate,
        string vehicleConfig,
        int vehicleModelYear,
        string sctPermitType,
        string sctPermitNumber,
        string insuranceCompany,
        string insurancePolicy,
        string operatorName,
        string operatorRfc,
        string operatorLicense,
        string goodsDescription,
        decimal weightInKg,
        string version = "3.1")
    {
        Invoice = invoice;
        IdCcp = idCcp;
        TotalDistanceKm = totalDistanceKm;
        OriginLocation = originLocation;
        OriginRfc = originRfc;
        OriginPostalCode = originPostalCode;
        DepartureDateUtc = departureDateUtc;
        DestinationLocation = destinationLocation;
        DestinationRfc = destinationRfc;
        DestinationPostalCode = destinationPostalCode;
        ArrivalDateUtc = arrivalDateUtc;
        VehiclePlate = vehiclePlate;
        VehicleConfig = vehicleConfig;
        VehicleModelYear = vehicleModelYear;
        SctPermitType = sctPermitType;
        SctPermitNumber = sctPermitNumber;
        InsuranceCompany = insuranceCompany;
        InsurancePolicy = insurancePolicy;
        OperatorName = operatorName;
        OperatorRfc = operatorRfc;
        OperatorLicense = operatorLicense;
        GoodsDescription = goodsDescription;
        WeightInKg = weightInKg;
        Version = version;
    }
}

public class InvoiceTimbre : Entity<int>
{
    public int InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;

    public string Uuid { get; private set; } = string.Empty;
    public DateTime StampedAtUtc { get; private set; }
    public string SatCertificateNumber { get; private set; } = string.Empty;
    public string CfdiDigitalStamp { get; private set; } = string.Empty;
    public string SatDigitalStamp { get; private set; } = string.Empty;
    public string SatOriginalString { get; private set; } = string.Empty;
    public string QrCode { get; private set; } = string.Empty;
    public string XmlPayload { get; private set; } = string.Empty;

    public string? CancellationMotive { get; private set; }
    public string? CancellationStatus { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? CancellationAcuseXml { get; private set; }

    protected InvoiceTimbre() { }

    public InvoiceTimbre(
        Invoice invoice,
        string uuid,
        DateTime stampedAtUtc,
        string satCertificateNumber,
        string cfdiDigitalStamp,
        string satDigitalStamp,
        string satOriginalString,
        string qrCode,
        string xmlPayload)
    {
        Invoice = invoice;
        Uuid = uuid;
        StampedAtUtc = stampedAtUtc;
        SatCertificateNumber = satCertificateNumber;
        CfdiDigitalStamp = cfdiDigitalStamp;
        SatDigitalStamp = satDigitalStamp;
        SatOriginalString = satOriginalString;
        QrCode = qrCode;
        XmlPayload = xmlPayload;
    }

    public void RecordCancellation(string motivo, string acuseXml, string status)
    {
        CancellationMotive = motivo;
        CancellationAcuseXml = acuseXml;
        CancellationStatus = status;
        CancelledAtUtc = DateTime.UtcNow;
    }
}
