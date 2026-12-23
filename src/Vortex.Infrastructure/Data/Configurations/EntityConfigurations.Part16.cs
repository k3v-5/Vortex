using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CrossDockHubConsolidationConfiguration : IEntityTypeConfiguration<CrossDockHubConsolidation>
{
    public void Configure(EntityTypeBuilder<CrossDockHubConsolidation> entity)
    {
        entity.ToTable("CrossDockHubConsolidations", "FirstMilePickup");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HubManifestFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceHubWarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationHubWarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SortingDockNumber).HasMaxLength(30);
        entity.Property(e => e.OutboundLoadingDockNumber).HasMaxLength(30);
        entity.Property(e => e.SupervisorEmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);

        entity.Property(e => e.TotalConsolidatedWeightKg).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.HubManifestFolio }).IsUnique();
    }
}

internal sealed class PickupDeliveryIncidentRecordConfiguration : IEntityTypeConfiguration<PickupDeliveryIncidentRecord>
{
    public void Configure(EntityTypeBuilder<PickupDeliveryIncidentRecord> entity)
    {
        entity.ToTable("PickupDeliveryIncidentRecords", "FirstMilePickup");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReportedByDriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DetailedDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.EvidencePhotoUrl).HasMaxLength(250);
        entity.Property(e => e.ResolutionStatus).HasMaxLength(50);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(300);

        entity.HasIndex(e => e.IncidentFolio);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PickupZoneTariffAgreementConfiguration : IEntityTypeConfiguration<PickupZoneTariffAgreement>
{
    public void Configure(EntityTypeBuilder<PickupZoneTariffAgreement> entity)
    {
        entity.ToTable("PickupZoneTariffAgreements", "FirstMilePickup");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ZoneName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ZoneClassification).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(300);

        entity.Property(e => e.BasePickupFee).HasPrecision(18, 2);
        entity.Property(e => e.IncludedWeightBaseKg).HasPrecision(18, 2);
        entity.Property(e => e.PricePerExcessKg).HasPrecision(18, 2);
        entity.Property(e => e.SpecialHandlingPalletFee).HasPrecision(18, 2);
        entity.Property(e => e.DetentionFeePerHour).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AgreementCode }).IsUnique();
    }
}

internal sealed class DriverMedicalExamConfiguration : IEntityTypeConfiguration<DriverMedicalExam>
{
    public void Configure(EntityTypeBuilder<DriverMedicalExam> entity)
    {
        entity.ToTable("DriverMedicalExams", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExamFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeeRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.EmployeeCurp).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Gender).HasMaxLength(20);
        entity.Property(e => e.VisualAcuityRightEye).HasMaxLength(20);
        entity.Property(e => e.VisualAcuityLeftEye).HasMaxLength(20);
        entity.Property(e => e.ExaminingPhysicianName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PhysicianProfessionalLicense).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClinicalObservations).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(150);

        entity.Property(e => e.FastingGlucoseMgDl).HasPrecision(18, 2);
        entity.Property(e => e.WeightKg).HasPrecision(18, 2);
        entity.Property(e => e.HeightCm).HasPrecision(18, 2);
        entity.Property(e => e.BodyMassIndex).HasPrecision(18, 2);

        entity.HasMany(e => e.EvaluationCriteria)
        .WithOne(c => c.DriverMedicalExam)
        .HasForeignKey(c => c.DriverMedicalExamId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => e.ExamFolio).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class MedicalExamCriterionDetailConfiguration : IEntityTypeConfiguration<MedicalExamCriterionDetail>
{
    public void Configure(EntityTypeBuilder<MedicalExamCriterionDetail> entity)
    {
        entity.ToTable("MedicalExamCriterionDetails", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CriterionName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FindingNotes).HasMaxLength(300);

        entity.HasIndex(e => e.DriverMedicalExamId);
    }
}

internal sealed class DrugAlcoholTestRecordConfiguration : IEntityTypeConfiguration<DrugAlcoholTestRecord>
{
    public void Configure(EntityTypeBuilder<DrugAlcoholTestRecord> entity)
    {
        entity.ToTable("DrugAlcoholTestRecords", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TestFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SubstancesDetectedSummary).HasMaxLength(300);
        entity.Property(e => e.CertifiedLaboratoryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ChainOfCustodyFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MedicalReviewOfficerName).HasMaxLength(150).IsRequired();

        entity.Property(e => e.BreathAlcoholLevel).HasPrecision(18, 4);

        entity.HasIndex(e => e.TestFolio).IsUnique();
        entity.HasIndex(e => e.ChainOfCustodyFolio);
    }
}

internal sealed class OccupationalDisabilityRecordConfiguration : IEntityTypeConfiguration<OccupationalDisabilityRecord>
{
    public void Configure(EntityTypeBuilder<OccupationalDisabilityRecord> entity)
    {
        entity.ToTable("OccupationalDisabilityRecords", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ImssFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MedicalDiagnosisCie10).HasMaxLength(250).IsRequired();
        entity.Property(e => e.TreatingDoctorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ImssClinicNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizedByHrUser).HasMaxLength(100);
        entity.Property(e => e.ClinicalEvidenceUrl).HasMaxLength(250);

        entity.Property(e => e.SubsidyPercentage).HasPrecision(18, 2);

        entity.HasIndex(e => e.ImssFolio);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class DriverFatigueAssessmentNOM087Configuration : IEntityTypeConfiguration<DriverFatigueAssessmentNOM087>
{
    public void Configure(EntityTypeBuilder<DriverFatigueAssessmentNOM087> entity)
    {
        entity.ToTable("DriverFatigueAssessmentsNOM087", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssessmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectorOrDoctorName).HasMaxLength(150).IsRequired();

        entity.Property(e => e.ConsecutiveRestHours).HasPrecision(18, 2);
        entity.Property(e => e.AccumulatedDrivingHoursLast24).HasPrecision(18, 2);
        entity.Property(e => e.BreathAlcoholReading).HasPrecision(18, 4);

        entity.HasIndex(e => e.AssessmentFolio).IsUnique();
    }
}

internal sealed class OccupationalConsultationPrescriptionConfiguration : IEntityTypeConfiguration<OccupationalConsultationPrescription>
{
    public void Configure(EntityTypeBuilder<OccupationalConsultationPrescription> entity)
    {
        entity.ToTable("OccupationalConsultationPrescriptions", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PrescriptionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ChiefComplaint).HasMaxLength(250).IsRequired();
        entity.Property(e => e.DiagnosisCie10).HasMaxLength(250).IsRequired();
        entity.Property(e => e.PrescribedMedications).HasMaxLength(500).IsRequired();
        entity.Property(e => e.TreatingDoctorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DoctorLicenseNumber).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => e.PrescriptionFolio).IsUnique();
    }
}

internal sealed class VehicleEnvironmentalVerificationConfiguration : IEntityTypeConfiguration<VehicleEnvironmentalVerification>
{
    public void Configure(EntityTypeBuilder<VehicleEnvironmentalVerification> entity)
    {
        entity.ToTable("VehicleEnvironmentalVerifications", "EnvironmentalEmissions");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VerificationCertificateFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VerificationPeriod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VerificationCenterName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LocationState).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LocationMunicipality).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ApprovedByTechnician).HasMaxLength(150).IsRequired();

        entity.Property(e => e.SmokeAbsorptionCoefficientK).HasPrecision(18, 4);
        entity.Property(e => e.SmokeOpacityPercentage).HasPrecision(18, 2);
        entity.Property(e => e.DynamometerHydrocarbonsPpm).HasPrecision(18, 2);
        entity.Property(e => e.DynamometerCarbonMonoxidePercent).HasPrecision(18, 4);
        entity.Property(e => e.DynamometerNitrogenOxidesPpm).HasPrecision(18, 2);
        entity.Property(e => e.CostAmount).HasPrecision(18, 2);

        entity.HasIndex(e => e.VerificationCertificateFolio).IsUnique();
    }
}

internal sealed class CleanTransportationSmartWayAssessmentConfiguration : IEntityTypeConfiguration<CleanTransportationSmartWayAssessment>
{
    public void Configure(EntityTypeBuilder<CleanTransportationSmartWayAssessment> entity)
    {
        entity.ToTable("CleanTransportationSmartWayAssessments", "EnvironmentalEmissions");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();

        entity.Property(e => e.AnnualDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.AnnualDieselConsumedLiters).HasPrecision(18, 2);
        entity.Property(e => e.AverageFuelEfficiencyKmPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.AnnualFreightTonKilometers).HasPrecision(18, 2);
        entity.Property(e => e.CarbonIntensityGramsCo2PerTonKm).HasPrecision(18, 2);
        entity.Property(e => e.AwardScore).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.VehicleId, e.AssessmentYear });
    }
}

internal sealed class TripCarbonFootprintEmissionConfiguration : IEntityTypeConfiguration<TripCarbonFootprintEmission>
{
    public void Configure(EntityTypeBuilder<TripCarbonFootprintEmission> entity)
    {
        entity.ToTable("TripCarbonFootprintEmissions", "EnvironmentalEmissions");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationLocation).HasMaxLength(200).IsRequired();

        entity.Property(e => e.DistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.CargoWeightTons).HasPrecision(18, 2);
        entity.Property(e => e.TonKilometers).HasPrecision(18, 2);
        entity.Property(e => e.DieselConsumedLiters).HasPrecision(18, 2);
        entity.Property(e => e.EmissionFactorKgCo2ePerLiter).HasPrecision(18, 4);
        entity.Property(e => e.TotalCo2eEmissionsKg).HasPrecision(18, 2);
        entity.Property(e => e.CarbonIntensityGramsCo2ePerTonKm).HasPrecision(18, 2);
        entity.Property(e => e.BaselineExpectedEmissionsKg).HasPrecision(18, 2);
        entity.Property(e => e.EmissionsSavedKg).HasPrecision(18, 2);

        entity.HasIndex(e => e.TripFolio);
    }
}

internal sealed class EnvironmentalInsuranceAndCarbonOffsetConfiguration : IEntityTypeConfiguration<EnvironmentalInsuranceAndCarbonOffset>
{
    public void Configure(EntityTypeBuilder<EnvironmentalInsuranceAndCarbonOffset> entity)
    {
        entity.ToTable("EnvironmentalInsuranceAndCarbonOffsets", "EnvironmentalEmissions");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PolicyFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InsuranceCarrierName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PolicyNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CarbonOffsetProjectName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.InsuredAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductibleAmount).HasPrecision(18, 2);
        entity.Property(e => e.CarbonCreditsPurchasedTons).HasPrecision(18, 2);
        entity.Property(e => e.AnnualPremiumAmount).HasPrecision(18, 2);

        entity.HasIndex(e => e.PolicyFolio).IsUnique();
    }
}

internal sealed class TireRfidTagPairingConfiguration : IEntityTypeConfiguration<TireRfidTagPairing>
{
    public void Configure(EntityTypeBuilder<TireRfidTagPairing> entity)
    {
        entity.ToTable("TireRfidTagPairings", "AdvancedTireRfid");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RfidTagEpcHex).HasMaxLength(64).IsRequired();
        entity.Property(e => e.RfidFrequencyBand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProtocolStandard).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PairedByTechnician).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LastScannedLocation).HasMaxLength(150);
        entity.Property(e => e.LastScannedVehicleEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.LastScannedRssiSignalDbm).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RfidTagEpcHex });
    }
}
