using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EmployeeSavingsAccountConfiguration : IEntityTypeConfiguration<EmployeeSavingsAccount>
{
    public void Configure(EntityTypeBuilder<EmployeeSavingsAccount> entity)
    {
        entity.ToTable("EmployeeSavingsAccounts", "Savings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.EmployeeRfc).HasMaxLength(20);
        entity.Property(e => e.EmployeePosition).HasMaxLength(50);
        entity.Property(e => e.SavingsDeductionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ScheduledDeductionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAccumulatedSavings).HasPrecision(18, 2);
        entity.Property(e => e.TotalAccumulatedInterest).HasPrecision(18, 2);
        entity.Property(e => e.TotalLoansBorrowed).HasPrecision(18, 2);
        entity.Property(e => e.CurrentOutstandingLoanBalance).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.AccountNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.SavingsCycleId }).IsUnique();
    }
}

internal sealed class SavingsBeneficiaryConfiguration : IEntityTypeConfiguration<SavingsBeneficiary>
{
    public void Configure(EntityTypeBuilder<SavingsBeneficiary> entity)
    {
        entity.ToTable("SavingsBeneficiaries", "Savings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Relationship).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AllocationPercentage).HasPrecision(18, 2);
        entity.Property(e => e.ContactPhone).HasMaxLength(30);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SavingsAccountId });
    }
}

internal sealed class SavingsContributionConfiguration : IEntityTypeConfiguration<SavingsContribution>
{
    public void Configure(EntityTypeBuilder<SavingsContribution> entity)
    {
        entity.ToTable("SavingsContributions", "Savings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContributionFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ContributionType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ContributionAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaymentModule).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PayrollReceiptFolio).HasMaxLength(50);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ContributionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SavingsAccountId });
    }
}

internal sealed class SavingsLoanConfiguration : IEntityTypeConfiguration<SavingsLoan>
{
    public void Configure(EntityTypeBuilder<SavingsLoan> entity)
    {
        entity.ToTable("SavingsLoans", "Savings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LoanFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PrincipalAmount).HasPrecision(18, 2);
        entity.Property(e => e.InterestRatePercentage).HasPrecision(18, 2);
        entity.Property(e => e.TotalInterestAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmountPayable).HasPrecision(18, 2);
        entity.Property(e => e.InstallmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductionPeriodicity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LoanType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalAmountPaid).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.LoanFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SavingsAccountId });
    }
}

internal sealed class SavingsLoanPaymentConfiguration : IEntityTypeConfiguration<SavingsLoanPayment>
{
    public void Configure(EntityTypeBuilder<SavingsLoanPayment> entity)
    {
        entity.ToTable("SavingsLoanPayments", "Savings");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PaymentFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PrincipalAmount).HasPrecision(18, 2);
        entity.Property(e => e.InterestAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaymentSource).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BankDepositReference).HasMaxLength(60);
        entity.Property(e => e.PayrollFolio).HasMaxLength(50);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50);
        entity.Property(e => e.BalanceAfterPayment).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.PaymentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SavingsLoanId });
    }
}

internal sealed class YardTireInventoryConfiguration : IEntityTypeConfiguration<YardTireInventory>
{
    public void Configure(EntityTypeBuilder<YardTireInventory> entity)
    {
        entity.ToTable("YardTireInventories", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SizeSpecification).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TireCondition).HasMaxLength(40).IsRequired();
        entity.Property(e => e.YardLocationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CurrentRackPosition).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.PressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.PurchaseCost).HasPrecision(18, 2);
        entity.Property(e => e.AccumulatedCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CurrentUnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.CurrentAxlePositionCode).HasMaxLength(50);
        entity.Property(e => e.AttachedTpmsSensorCode).HasMaxLength(60);

        entity.HasIndex(e => new { e.CompanyId, e.TireCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class YardTireMountingConfiguration : IEntityTypeConfiguration<YardTireMounting>
{
    public void Configure(EntityTypeBuilder<YardTireMounting> entity)
    {
        entity.ToTable("YardTireMountings", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MountingFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PositionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AxleType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MountingTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CalibratedTorqueFootPounds).HasPrecision(18, 2);
        entity.Property(e => e.TorqueWrenchSerial).HasMaxLength(60);
        entity.Property(e => e.TechnicianName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DismountTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.DismountReason).HasMaxLength(100);
        entity.Property(e => e.DismountTechnicianName).HasMaxLength(150);

        entity.HasIndex(e => new { e.CompanyId, e.MountingFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TireInventoryId });
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
    }
}

internal sealed class YardTireMillimeterInspectionConfiguration : IEntityTypeConfiguration<YardTireMillimeterInspection>
{
    public void Configure(EntityTypeBuilder<YardTireMillimeterInspection> entity)
    {
        entity.ToTable("YardTireMillimeterInspections", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectionFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PositionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AxleType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InspectorTechnicianName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectionYardCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OuterShoulderDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CenterTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.InnerShoulderDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.AverageTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.TpmsMeasuredPressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.NominalPressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.TemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.WearStatusLamp).HasMaxLength(30).IsRequired();
        entity.Property(e => e.IrregularWearType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActionTaken).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.InspectionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TireInventoryId });
    }
}

internal sealed class YardTireRotationConfiguration : IEntityTypeConfiguration<YardTireRotation>
{
    public void Configure(EntityTypeBuilder<YardTireRotation> entity)
    {
        entity.ToTable("YardTireRotations", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RotationFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RotationTechnicianName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.YardLocationCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RotationPattern).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AppliedTorqueFootPounds).HasPrecision(18, 2);
        entity.Property(e => e.TorqueWrenchSerial).HasMaxLength(60);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.RotationFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
    }
}

internal sealed class YardTireRotationDetailConfiguration : IEntityTypeConfiguration<YardTireRotationDetail>
{
    public void Configure(EntityTypeBuilder<YardTireRotationDetail> entity)
    {
        entity.ToTable("YardTireRotationDetails", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FromPositionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ToPositionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TreadDepthBeforeMm).HasPrecision(18, 2);
        entity.Property(e => e.PressureBeforePsi).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RotationId });
    }
}

internal sealed class YardTireRetreadOrderConfiguration : IEntityTypeConfiguration<YardTireRetreadOrder>
{
    public void Configure(EntityTypeBuilder<YardTireRetreadOrder> entity)
    {
        entity.ToTable("YardTireRetreadOrders", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RetreadPlantName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ShipmentGuideNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ApprovedRetreadTreadPattern).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RetreadCycleIndex).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceptionQualityInspector).HasMaxLength(150);
        entity.Property(e => e.PostRetreadTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.RetreadCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RejectionReason).HasMaxLength(200);

        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TireInventoryId });
    }
}

internal sealed class YardTireScrapDisposalConfiguration : IEntityTypeConfiguration<YardTireScrapDisposal>
{
    public void Configure(EntityTypeBuilder<YardTireScrapDisposal> entity)
    {
        entity.ToTable("YardTireScrapDisposals", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ScrapFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CertifiedTechnicianName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AuthorizingManagerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DamageClassification).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FinalTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.EcologicalDisposalCertificateNumber).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ScrapRecyclingFacilityName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SalvageRecoveryAmount).HasPrecision(18, 2);
        entity.Property(e => e.RootCauseDiagnosis).HasMaxLength(250);

        entity.HasIndex(e => new { e.CompanyId, e.ScrapFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TireInventoryId });
    }
}
