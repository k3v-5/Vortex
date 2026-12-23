using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PreCoolingInspectionCertificateConfiguration : IEntityTypeConfiguration<PreCoolingInspectionCertificate>
{
    public void Configure(EntityTypeBuilder<PreCoolingInspectionCertificate> entity)
    {
        entity.ToTable("PreCoolingInspectionCertificates", "ReeferColdChain");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CertificateFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReeferEquipmentCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InspectionYardLocation).HasMaxLength(100).IsRequired();
        entity.Property(e => e.InspectorFullName).HasMaxLength(150).IsRequired();

        entity.Property(e => e.AmbientTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.InitialBoxTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.TargetPreCoolTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.FinalPreCoolTemperatureCelsius).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CertificateFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerEconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.IsInspectionApproved });
    }
}

internal sealed class DriverTripSettlementConfiguration : IEntityTypeConfiguration<DriverTripSettlement>
{
    public void Configure(EntityTypeBuilder<DriverTripSettlement> entity)
    {
        entity.ToTable("DriverTripSettlements", "DriverSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SettlementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.InitialOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.FinalOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.TotalLoadedDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.TotalEmptyDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.TotalFreightInvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.BaseSalaryAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPerceptionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalDieselLitersReal).HasPrecision(18, 2);
        entity.Property(e => e.TotalDieselLitersExpected).HasPrecision(18, 2);
        entity.Property(e => e.AverageFuelEconomyKmPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.FuelBonusOrPenaltyAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.SettlementDateUtc });
    }
}

internal sealed class DriverSettlementPerceptionConfiguration : IEntityTypeConfiguration<DriverSettlementPerception>
{
    public void Configure(EntityTypeBuilder<DriverSettlementPerception> entity)
    {
        entity.ToTable("DriverSettlementPerceptions", "DriverSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PerceptionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SatPerceptionCode).HasMaxLength(10).IsRequired();

        entity.Property(e => e.Quantity).HasPrecision(18, 2);
        entity.Property(e => e.UnitRate).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DriverTripSettlementId });
        entity.HasIndex(e => new { e.CompanyId, e.PerceptionType });
    }
}

internal sealed class DriverSettlementDeductionConfiguration : IEntityTypeConfiguration<DriverSettlementDeduction>
{
    public void Configure(EntityTypeBuilder<DriverSettlementDeduction> entity)
    {
        entity.ToTable("DriverSettlementDeductions", "DriverSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SatDeductionCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DriverTripSettlementId });
        entity.HasIndex(e => new { e.CompanyId, e.DeductionType });
    }
}

internal sealed class DriverRouteLegPaymentConfiguration : IEntityTypeConfiguration<DriverRouteLegPayment>
{
    public void Configure(EntityTypeBuilder<DriverRouteLegPayment> entity)
    {
        entity.ToTable("DriverRouteLegPayments", "DriverSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteOrigin).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RouteDestination).HasMaxLength(150).IsRequired();

        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.FreightBilledAmount).HasPrecision(18, 2);
        entity.Property(e => e.RatePerKmOrPercent).HasPrecision(18, 2);
        entity.Property(e => e.SubtotalLegEarnings).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.DriverTripSettlementId });
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
    }
}

internal sealed class DriverSettlementFiscalStampConfiguration : IEntityTypeConfiguration<DriverSettlementFiscalStamp>
{
    public void Configure(EntityTypeBuilder<DriverSettlementFiscalStamp> entity)
    {
        entity.ToTable("DriverSettlementFiscalStamps", "DriverSettlement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Uuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.PacCertificateNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PacProviderName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StampingStatus).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DriverTripSettlementId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Uuid }).IsUnique();
    }
}

internal sealed class VehicleCargoInsurancePolicyConfiguration : IEntityTypeConfiguration<VehicleCargoInsurancePolicy>
{
    public void Configure(EntityTypeBuilder<VehicleCargoInsurancePolicy> entity)
    {
        entity.ToTable("VehicleCargoInsurancePolicies", "CargoInsurance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PolicyFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InsuranceCarrierName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PolicyType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PolicyStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContactPhoneEmergency).HasMaxLength(50);
        entity.Property(e => e.AgentBrokerName).HasMaxLength(150);

        entity.Property(e => e.InsuredSumAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductiveMaterialDamagePercent).HasPrecision(18, 2);
        entity.Property(e => e.DeductiveTotalTheftPercent).HasPrecision(18, 2);
        entity.Property(e => e.DeductiveCargoPercent).HasPrecision(18, 2);
        entity.Property(e => e.AnnualPremiumAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.PolicyFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PolicyStatus });
    }
}

internal sealed class AccidentSiniestroRecordConfiguration : IEntityTypeConfiguration<AccidentSiniestroRecord>
{
    public void Configure(EntityTypeBuilder<AccidentSiniestroRecord> entity)
    {
        entity.ToTable("AccidentSiniestroRecords", "CargoInsurance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SiniestroFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InsuranceReportNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.HighwayLocationDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SiniestroType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SiniestroSeverity).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SiniestroStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TowYardLocation).HasMaxLength(150);
        entity.Property(e => e.LegalRepresentativeAssigned).HasMaxLength(150);

        entity.Property(e => e.Latitude).HasPrecision(10, 6);
        entity.Property(e => e.Longitude).HasPrecision(10, 6);

        entity.HasIndex(e => new { e.CompanyId, e.SiniestroFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SiniestroStatus });
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });

        entity.HasOne(e => e.InsurancePolicy)
        .WithMany(p => p.Siniestros)
        .HasForeignKey(e => e.InsurancePolicyId)
        .OnDelete(DeleteBehavior.SetNull);

        entity.HasOne(e => e.AdjusterAssessment)
        .WithOne(a => a.AccidentSiniestro)
        .HasForeignKey<SiniestroAdjusterAssessment>(a => a.AccidentSiniestroRecordId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CargoDamageClaimRecordConfiguration : IEntityTypeConfiguration<CargoDamageClaimRecord>
{
    public void Configure(EntityTypeBuilder<CargoDamageClaimRecord> entity)
    {
        entity.ToTable("CargoDamageClaimRecords", "CargoInsurance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ClaimFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.GoodsDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SerialOrVinNumber).HasMaxLength(50);
        entity.Property(e => e.DamageOrigin).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DamageExternalPart).HasMaxLength(50);
        entity.Property(e => e.DamageType).HasMaxLength(50);
        entity.Property(e => e.DamageSeverity).HasMaxLength(50);
        entity.Property(e => e.ResolutionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClaimStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.QualityInspectorUser).HasMaxLength(50);

        entity.Property(e => e.ClaimedDamageAmount).HasPrecision(18, 2);
        entity.Property(e => e.AssessedDamageAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductibleApplicableAmount).HasPrecision(18, 2);
        entity.Property(e => e.InsuranceCoveredAmount).HasPrecision(18, 2);
        entity.Property(e => e.OperatorLiabilityAmount).HasPrecision(18, 2);
        entity.Property(e => e.CompanyAbsorbedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ClaimStatus });

        entity.HasOne(e => e.AccidentSiniestro)
        .WithMany(s => s.CargoClaims)
        .HasForeignKey(e => e.AccidentSiniestroRecordId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class SiniestroAdjusterAssessmentConfiguration : IEntityTypeConfiguration<SiniestroAdjusterAssessment>
{
    public void Configure(EntityTypeBuilder<SiniestroAdjusterAssessment> entity)
    {
        entity.ToTable("SiniestroAdjusterAssessments", "CargoInsurance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AdjusterFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InsuranceCompanyName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AdjusterLicenseNumber).HasMaxLength(50);
        entity.Property(e => e.AdjusterContactPhone).HasMaxLength(50);
        entity.Property(e => e.ResponsibilityVerdict).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorDamageVerdict).HasMaxLength(50);
        entity.Property(e => e.TrailerDamageVerdict).HasMaxLength(50);
        entity.Property(e => e.CargoDamageVerdict).HasMaxLength(50);
        entity.Property(e => e.AssignedWorkshopName).HasMaxLength(150);
        entity.Property(e => e.SettlementAgreementNumber).HasMaxLength(100);

        entity.Property(e => e.EstimatedTractorRepairCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTrailerRepairCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedCargoLossCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedThirdPartyDamageCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalEstimatedLossAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductiblePayableAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AccidentSiniestroRecordId }).IsUnique();
    }
}

internal sealed class InsuranceIndemnificationRecoveryConfiguration : IEntityTypeConfiguration<InsuranceIndemnificationRecovery>
{
    public void Configure(EntityTypeBuilder<InsuranceIndemnificationRecovery> entity)
    {
        entity.ToTable("InsuranceIndemnificationRecoveries", "CargoInsurance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RecoveryFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InsuranceCarrierName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PaymentConcept).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankReferenceTrackingNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RecoveryStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.IndemnifiedGrossAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductibleSubtractedAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetSettlementPaidAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RecoveryFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AccidentSiniestroRecordId });

        entity.HasOne(e => e.AccidentSiniestro)
        .WithMany(s => s.Indemnifications)
        .HasForeignKey(e => e.AccidentSiniestroRecordId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.CargoDamageClaim)
        .WithMany()
        .HasForeignKey(e => e.CargoDamageClaimRecordId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}
