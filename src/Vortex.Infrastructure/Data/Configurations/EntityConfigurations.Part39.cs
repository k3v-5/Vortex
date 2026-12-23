using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VeederRootAnnex30ReconciliationConfiguration : IEntityTypeConfiguration<VeederRootAnnex30Reconciliation>
{
    public void Configure(EntityTypeBuilder<VeederRootAnnex30Reconciliation> entity)
    {
        entity.ToTable("VeederRootAnnex30Reconciliations", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReconciliationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OpeningInventoryLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalReceptionsPurchasedLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalDispensedLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalTransfersInLiters).HasPrecision(18, 2);
        entity.Property(e => e.TotalTransfersOutLiters).HasPrecision(18, 2);
        entity.Property(e => e.TheoreticalClosingInventoryLiters).HasPrecision(18, 2);
        entity.Property(e => e.PhysicalVeederRootClosingLiters).HasPrecision(18, 2);
        entity.Property(e => e.VolumeVarianceLiters).HasPrecision(18, 2);
        entity.Property(e => e.VariancePercentage).HasPrecision(18, 4);
        entity.Property(e => e.AverageTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CompensatedClosingInventory15CLiters).HasPrecision(18, 2);
        entity.Property(e => e.SatAnnex30JsonHash).HasMaxLength(128);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.AuditorComments).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.StorageTankId, e.ReconciliationDate });
    }
}

internal sealed class CarHaulerCarrierConfiguration : IEntityTypeConfiguration<CarHaulerCarrier>
{
    public void Configure(EntityTypeBuilder<CarHaulerCarrier> entity)
    {
        entity.ToTable("CarHaulerCarriers", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlateNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.CarrierModel).HasMaxLength(100);
        entity.Property(e => e.Make).HasMaxLength(100);
        entity.Property(e => e.MaxOverallHeightMeters).HasPrecision(18, 2);
        entity.Property(e => e.MaxTotalPayloadWeightTons).HasPrecision(18, 2);
        entity.Property(e => e.CurrentOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CurrentYardLocation).HasMaxLength(200);
        entity.Property(e => e.AssignedTractorPlate).HasMaxLength(50);
        entity.Property(e => e.AssignedTrailerPlate).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber }).IsUnique();
    }
}

internal sealed class VehicleVinMasterConfiguration : IEntityTypeConfiguration<VehicleVinMaster>
{
    public void Configure(EntityTypeBuilder<VehicleVinMaster> entity)
    {
        entity.ToTable("VehicleVinMasters", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Vin).HasMaxLength(17).IsRequired();
        entity.Property(e => e.OemManufacturer).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VehicleModel).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ColorCode).HasMaxLength(50);
        entity.Property(e => e.ColorDescription).HasMaxLength(100);
        entity.Property(e => e.BodyType).HasMaxLength(50);
        entity.Property(e => e.WeightKg).HasPrecision(18, 2);
        entity.Property(e => e.HeightMeters).HasPrecision(18, 2);
        entity.Property(e => e.LengthMeters).HasPrecision(18, 2);
        entity.Property(e => e.WidthMeters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginYardName).HasMaxLength(200);
        entity.Property(e => e.DestinationDealershipCode).HasMaxLength(50);
        entity.Property(e => e.DestinationDealershipName).HasMaxLength(200);
        entity.Property(e => e.DestinationAddress).HasMaxLength(300);
        entity.Property(e => e.DestinationCity).HasMaxLength(100);
        entity.Property(e => e.DestinationState).HasMaxLength(100);
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.CommercialInvoiceFolio).HasMaxLength(100);
        entity.Property(e => e.UnitTariffMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalBillingAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.DamageHoldReason).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.Vin }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CurrentStatus });
        entity.HasIndex(e => new { e.CompanyId, e.DestinationDealershipId });
    }
}

internal sealed class CarHaulerLoadingAssignmentConfiguration : IEntityTypeConfiguration<CarHaulerLoadingAssignment>
{
    public void Configure(EntityTypeBuilder<CarHaulerLoadingAssignment> entity)
    {
        entity.ToTable("CarHaulerLoadingAssignments", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CarrierEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Trailer1Plate).HasMaxLength(50);
        entity.Property(e => e.Trailer2Plate).HasMaxLength(50);
        entity.Property(e => e.PrimaryDriverName).HasMaxLength(200);
        entity.Property(e => e.SecondaryDriverName).HasMaxLength(200);
        entity.Property(e => e.PreManifestFolio).HasMaxLength(50);
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.MaxMeasuredOverallHeightMeters).HasPrecision(18, 2);
        entity.Property(e => e.TotalPayloadWeightTons).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CarrierId, e.Status });
        entity.HasOne(e => e.Carrier)
        .WithMany(c => c.LoadingAssignments)
        .HasForeignKey(e => e.CarrierId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CarHaulerStowagePositionConfiguration : IEntityTypeConfiguration<CarHaulerStowagePosition>
{
    public void Configure(EntityTypeBuilder<CarHaulerStowagePosition> entity)
    {
        entity.ToTable("CarHaulerStowagePositions", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeckLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PositionDescription).HasMaxLength(150);
        entity.Property(e => e.Vin).HasMaxLength(17).IsRequired();
        entity.Property(e => e.RampAngleDegrees).HasPrecision(18, 2);
        entity.Property(e => e.UnstowReason).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.LoadingAssignmentId, e.PositionNumber });
        entity.HasIndex(e => new { e.CompanyId, e.VehicleVinMasterId });
        entity.HasOne(e => e.LoadingAssignment)
        .WithMany(a => a.StowagePositions)
        .HasForeignKey(e => e.LoadingAssignmentId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.VehicleVinMaster)
        .WithMany(v => v.StowageHistories)
        .HasForeignKey(e => e.VehicleVinMasterId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class AutomotiveAiagDamageClaimConfiguration : IEntityTypeConfiguration<AutomotiveAiagDamageClaim>
{
    public void Configure(EntityTypeBuilder<AutomotiveAiagDamageClaim> entity)
    {
        entity.ToTable("AutomotiveAiagDamageClaims", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClaimFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Vin).HasMaxLength(17).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.InspectionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AiagPartCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AiagPartDescription).HasMaxLength(100);
        entity.Property(e => e.AiagDamageTypeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AiagDamageTypeDescription).HasMaxLength(100);
        entity.Property(e => e.AiagSeverityCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AiagSeverityDescription).HasMaxLength(100);
        entity.Property(e => e.AiagLocationSideCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AiagLocationSideDescription).HasMaxLength(100);
        entity.Property(e => e.FullAiagCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DamageOrigin).HasMaxLength(100);
        entity.Property(e => e.DamageZone).HasMaxLength(150);
        entity.Property(e => e.DamageHeadingDirection).HasMaxLength(50);
        entity.Property(e => e.RepairCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.DriverLiabilityAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.QualityApprovedBy).HasMaxLength(100);
        entity.Property(e => e.DriverLiabilityApprovedBy).HasMaxLength(100);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Vin, e.FullAiagCode });
        entity.HasOne(e => e.VehicleVinMaster)
        .WithMany(v => v.DamageClaims)
        .HasForeignKey(e => e.VehicleVinMasterId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class AiagDamageEvidenceAttachmentConfiguration : IEntityTypeConfiguration<AiagDamageEvidenceAttachment>
{
    public void Configure(EntityTypeBuilder<AiagDamageEvidenceAttachment> entity)
    {
        entity.ToTable("AiagDamageEvidenceAttachments", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PhotoUrl).HasMaxLength(500).IsRequired();
        entity.Property(e => e.PhotoAngle).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UploadedDevice).HasMaxLength(100);
        entity.Property(e => e.UploadedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.DamageClaimId });
        entity.HasOne(e => e.DamageClaim)
        .WithMany(c => c.EvidenceAttachments)
        .HasForeignKey(e => e.DamageClaimId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VinDeliveryPreManifestConfiguration : IEntityTypeConfiguration<VinDeliveryPreManifest>
{
    public void Configure(EntityTypeBuilder<VinDeliveryPreManifest> entity)
    {
        entity.ToTable("VinDeliveryPreManifests", "FinishedVehicle");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PreManifestFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CarrierEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.DealershipName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(200);
        entity.Property(e => e.OriginBaseCode).HasMaxLength(50);
        entity.Property(e => e.DestinationBaseCode).HasMaxLength(50);
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.RouteCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.DieselLitersAssigned).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReceivedByContactName).HasMaxLength(200);
        entity.Property(e => e.ReceivedBySignatureHash).HasMaxLength(128);
        entity.Property(e => e.DeliveryNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.PreManifestFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DealershipId, e.Status });
    }
}

internal sealed class CommercialLitigationCaseConfiguration : IEntityTypeConfiguration<CommercialLitigationCase>
{
    public void Configure(EntityTypeBuilder<CommercialLitigationCase> entity)
    {
        entity.ToTable("CommercialLitigationCases", "LegalCollection");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CaseFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.LawFirmOrAttorneyName).HasMaxLength(200);
        entity.Property(e => e.CourtJurisdiction).HasMaxLength(250);
        entity.Property(e => e.DocketNumber).HasMaxLength(100);
        entity.Property(e => e.TotalDebtClaimedMxn).HasPrecision(18, 2);
        entity.Property(e => e.InterestRateMoratoriaMonthlyPercentage).HasPrecision(8, 4);
        entity.Property(e => e.AccumulatedMoratoriumInterestMxn).HasPrecision(18, 2);
        entity.Property(e => e.LitigationStage).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LegalStrategyNotes).HasMaxLength(1000);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CaseFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.Status });
    }
}

internal sealed class LitigationInvoiceAttachmentConfiguration : IEntityTypeConfiguration<LitigationInvoiceAttachment>
{
    public void Configure(EntityTypeBuilder<LitigationInvoiceAttachment> entity)
    {
        entity.ToTable("LitigationInvoiceAttachments", "LegalCollection");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100);
        entity.Property(e => e.InvoicedAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.OutstandingBalanceMxn).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.LitigationCaseId, e.InvoiceId });
        entity.HasOne(e => e.LitigationCase)
        .WithMany(c => c.Invoices)
        .HasForeignKey(e => e.LitigationCaseId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PrecautionaryEmbargoAssetConfiguration : IEntityTypeConfiguration<PrecautionaryEmbargoAsset>
{
    public void Configure(EntityTypeBuilder<PrecautionaryEmbargoAsset> entity)
    {
        entity.ToTable("PrecautionaryEmbargoAssets", "LegalCollection");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmbargoFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssetType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssetDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.EstimatedAssetValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.OfficialActuatorName).HasMaxLength(200);
        entity.Property(e => e.DepositaryTrusteeName).HasMaxLength(200);
        entity.Property(e => e.CourtOrderFolio).HasMaxLength(100);
        entity.Property(e => e.ReleaseCourtOrderFolio).HasMaxLength(100);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.LitigationCaseId, e.EmbargoFolio }).IsUnique();
        entity.HasOne(e => e.LitigationCase)
        .WithMany(c => c.EmbargoAssets)
        .HasForeignKey(e => e.LitigationCaseId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
