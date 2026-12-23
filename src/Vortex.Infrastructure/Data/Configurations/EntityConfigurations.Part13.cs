using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DrayageTransferTripConfiguration : IEntityTypeConfiguration<DrayageTransferTrip>
{
    public void Configure(EntityTypeBuilder<DrayageTransferTrip> entity)
    {
        entity.ToTable("DrayageTransferTrips", "InternationalDrayage");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TransferType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Requestor).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CargoType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerLine).HasMaxLength(100);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(200);
        entity.Property(e => e.DrayageCarrierSupplierName).HasMaxLength(200);
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginFacilityName).HasMaxLength(200);
        entity.Property(e => e.DestinationFacilityName).HasMaxLength(200);
        entity.Property(e => e.CustomsBrokerName).HasMaxLength(200);
        entity.Property(e => e.CustomsBrokerPatent).HasMaxLength(20);
        entity.Property(e => e.CustomsPort).HasMaxLength(100);
        entity.Property(e => e.InternationalBridgeName).HasMaxLength(100);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TripStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DodaBarcodeSat).HasMaxLength(100);
        entity.Property(e => e.CbpAceManifestNumber).HasMaxLength(100);
        entity.Property(e => e.InBondNumber).HasMaxLength(100);

        entity.Property(e => e.RateAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.CrossBorderBridgeTollAmountUsd).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TripStatus });
    }
}

internal sealed class CrossBorderRouteLegConfiguration : IEntityTypeConfiguration<CrossBorderRouteLeg>
{
    public void Configure(EntityTypeBuilder<CrossBorderRouteLeg> entity)
    {
        entity.ToTable("CrossBorderRouteLegs", "InternationalDrayage");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginLocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LegStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DistanceMilesOrKm).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DrayageTransferTripId });

        entity.HasOne(e => e.DrayageTransferTrip)
        .WithMany(t => t.RouteLegs)
        .HasForeignKey(e => e.DrayageTransferTripId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class InterchangeContractTirConfiguration : IEntityTypeConfiguration<InterchangeContractTir>
{
    public void Configure(EntityTypeBuilder<InterchangeContractTir> entity)
    {
        entity.ToTable("InterchangeContractTirs", "InternationalDrayage");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContractFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InterchangeType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BoxOwnerName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BoxType).HasMaxLength(50);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(200);
        entity.Property(e => e.InterchangeYardLocation).HasMaxLength(200);
        entity.Property(e => e.CtpatSecuritySealNumber1).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CtpatSecuritySealNumber2).HasMaxLength(100);
        entity.Property(e => e.PhysicalConditionAssessment).HasMaxLength(50);
        entity.Property(e => e.TiresWearCondition).HasMaxLength(50);
        entity.Property(e => e.InspectorFullName).HasMaxLength(200);
        entity.Property(e => e.ReceiverSignatureName).HasMaxLength(200);

        entity.Property(e => e.DamagesEstimatedRepairCostUsd).HasPrecision(18, 2);
        entity.Property(e => e.DailyDemurrageChargeUsd).HasPrecision(18, 2);
        entity.Property(e => e.DemurrageTotalChargedUsd).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ContractFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerEconomicNumber });

        entity.HasOne(e => e.DrayageTransferTrip)
        .WithMany(t => t.Interchanges)
        .HasForeignKey(e => e.DrayageTransferTripId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class CustomsPedimentoRegistrationConfiguration : IEntityTypeConfiguration<CustomsPedimentoRegistration>
{
    public void Configure(EntityTypeBuilder<CustomsPedimentoRegistration> entity)
    {
        entity.ToTable("CustomsPedimentoRegistrations", "InternationalDrayage");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PedimentoNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomsKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CustomsPortCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CustomsBrokerPatent).HasMaxLength(20);
        entity.Property(e => e.CommercialInvoiceNumber).HasMaxLength(100);
        entity.Property(e => e.ImporterExporterRfcOrTaxId).HasMaxLength(50);
        entity.Property(e => e.ImporterExporterName).HasMaxLength(200);
        entity.Property(e => e.TariffFractionCode).HasMaxLength(50);
        entity.Property(e => e.ValidationStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.CommercialValueUsd).HasPrecision(18, 2);
        entity.Property(e => e.CommercialValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.TotalGrossWeightKg).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.PedimentoNumber });

        entity.HasOne(e => e.DrayageTransferTrip)
        .WithMany(t => t.Pedimentos)
        .HasForeignKey(e => e.DrayageTransferTripId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class CrossBorderBridgeTollRecordConfiguration : IEntityTypeConfiguration<CrossBorderBridgeTollRecord>
{
    public void Configure(EntityTypeBuilder<CrossBorderBridgeTollRecord> entity)
    {
        entity.ToTable("CrossBorderBridgeTollRecords", "InternationalDrayage");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TollFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BridgeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CrossingDirection).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TransponderTagNumber).HasMaxLength(100);
        entity.Property(e => e.PaymentMethod).HasMaxLength(50);
        entity.Property(e => e.TicketReceiptNumber).HasMaxLength(100);

        entity.Property(e => e.TollCostUsd).HasPrecision(18, 2);
        entity.Property(e => e.TollCostMxn).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TollFolio }).IsUnique();

        entity.HasOne(e => e.DrayageTransferTrip)
        .WithMany(t => t.BridgeTolls)
        .HasForeignKey(e => e.DrayageTransferTripId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class InternationalFreightInvoiceConfiguration : IEntityTypeConfiguration<InternationalFreightInvoice>
{
    public void Configure(EntityTypeBuilder<InternationalFreightInvoice> entity)
    {
        entity.ToTable("InternationalFreightInvoices", "InternationalDrayage");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfcOrTaxId).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CfdiVersion).HasMaxLength(10);
        entity.Property(e => e.CartaPorteVersion).HasMaxLength(10);
        entity.Property(e => e.ComercioExteriorVersion).HasMaxLength(10);
        entity.Property(e => e.FiscalStampUuid).HasMaxLength(100);
        entity.Property(e => e.PaymentStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalUsd).HasPrecision(18, 2);
        entity.Property(e => e.SubtotalMxn).HasPrecision(18, 2);
        entity.Property(e => e.VatRatePercent).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatWithholdingRatePercent).HasPrecision(18, 2);
        entity.Property(e => e.VatWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalUsd).HasPrecision(18, 2);
        entity.Property(e => e.TotalMxn).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio }).IsUnique();

        entity.HasOne(e => e.DrayageTransferTrip)
        .WithMany(t => t.Invoices)
        .HasForeignKey(e => e.DrayageTransferTripId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class ThirdPartyCarrierConfiguration : IEntityTypeConfiguration<ThirdPartyCarrier>
{
    public void Configure(EntityTypeBuilder<ThirdPartyCarrier> entity)
    {
        entity.ToTable("ThirdPartyCarriers", "ThirdPartyCarrier");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CommercialName).HasMaxLength(150);
        entity.Property(e => e.TaxIdRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.FiscalRegime).HasMaxLength(10);
        entity.Property(e => e.PostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.StreetAddress).HasMaxLength(200);
        entity.Property(e => e.Neighborhood).HasMaxLength(100);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.ContactEmail).HasMaxLength(100);
        entity.Property(e => e.CarrierType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SctPermitType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SctPermitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.CommissionPercentage).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class CarrierBankAccountConfiguration : IEntityTypeConfiguration<CarrierBankAccount>
{
    public void Configure(EntityTypeBuilder<CarrierBankAccount> entity)
    {
        entity.ToTable("CarrierBankAccounts", "ThirdPartyCarrier");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccountNumber).HasMaxLength(50);
        entity.Property(e => e.ClabeInterbancaria).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AccountHolder).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BranchName).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class CarrierAssignedEquipmentConfiguration : IEntityTypeConfiguration<CarrierAssignedEquipment>
{
    public void Configure(EntityTypeBuilder<CarrierAssignedEquipment> entity)
    {
        entity.ToTable("CarrierAssignedEquipments", "ThirdPartyCarrier");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LicensePlate).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VehicleYear).HasMaxLength(10);
        entity.Property(e => e.VehicleConfiguration).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InsuranceCarrier).HasMaxLength(100).IsRequired();
        entity.Property(e => e.InsurancePolicyNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EnvironmentalPolicyNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverTaxIdRfc).HasMaxLength(13);
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50);
        entity.Property(e => e.Trailer1Plate).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Trailer1Type).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Trailer2Plate).HasMaxLength(20);
        entity.Property(e => e.Trailer2Type).HasMaxLength(20);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class SubcontractedTripAssignmentConfiguration : IEntityTypeConfiguration<SubcontractedTripAssignment>
{
    public void Configure(EntityTypeBuilder<SubcontractedTripAssignment> entity)
    {
        entity.ToTable("SubcontractedTripAssignments", "ThirdPartyCarrier");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InstructionSheetNumber).HasMaxLength(50);
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(50);

        entity.Property(e => e.AgreedFreightRate).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceFuelAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceTollAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceCashAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AssignmentFolio }).IsUnique();
    }
}
