using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PensionAlimonyAuthorizationRecordConfiguration : IEntityTypeConfiguration<PensionAlimonyAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PensionAlimonyAuthorizationRecord> entity)
    {
        entity.ToTable("PensionAlimonyAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PensionAlimonyAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PayrollName).HasMaxLength(150);
        entity.Property(e => e.WorkerCategoryName).HasMaxLength(150);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_PensionAlimonyAuthorizationRecords_Company_Status");
    }
}

internal sealed class ChristmasBonusAuthorizationRecordConfiguration : IEntityTypeConfiguration<ChristmasBonusAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<ChristmasBonusAuthorizationRecord> entity)
    {
        entity.ToTable("ChristmasBonusAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_ChristmasBonusAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PayrollName).HasMaxLength(150);
        entity.Property(e => e.WorkerCategoryName).HasMaxLength(150);
        entity.Property(e => e.CalculatedBonusAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizedBonusAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.PeriodId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_ChristmasBonusAuthorizationRecords_Company_Period_Status");
    }
}

internal sealed class SavingsBankContributionAuthorizationRecordConfiguration : IEntityTypeConfiguration<SavingsBankContributionAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<SavingsBankContributionAuthorizationRecord> entity)
    {
        entity.ToTable("SavingsBankContributionAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SavingsBankContributionAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RequestFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FixedDeductionAmount).HasPrecision(18, 4);
        entity.Property(e => e.RequestedDeductionAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_SavingsBankContributionAuthorizationRecords_Company_Status");
    }
}

internal sealed class YardFuelSelfConsumptionAuthorizationRecordConfiguration : IEntityTypeConfiguration<YardFuelSelfConsumptionAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<YardFuelSelfConsumptionAuthorizationRecord> entity)
    {
        entity.ToTable("YardFuelSelfConsumptionAuthorizationRecords", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_YardFuelSelfConsumptionAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LitersLoaded).HasPrecision(18, 4);
        entity.Property(e => e.DeliverySlipFolio).HasMaxLength(100);
        entity.Property(e => e.InitialLiters).HasPrecision(18, 4);
        entity.Property(e => e.FinalLiters).HasPrecision(18, 4);
        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.TareWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.NetWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_YardFuelSelfConsumptionAuthorizationRecords_Company_Status");
    }
}

internal sealed class CommercialFreightAgreementAuthorizationRecordConfiguration : IEntityTypeConfiguration<CommercialFreightAgreementAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<CommercialFreightAgreementAuthorizationRecord> entity)
    {
        entity.ToTable("CommercialFreightAgreementAuthorizationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CommercialFreightAgreementAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AgreementCode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BusinessUnit).HasMaxLength(100);
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginCustomerName).HasMaxLength(200);
        entity.Property(e => e.DestinationCustomerName).HasMaxLength(200);
        entity.Property(e => e.TripType).HasMaxLength(50);
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.FreightCost).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AgreementCode, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_CommercialFreightAgreementAuthorizationRecords_Company_Code");
    }
}

internal sealed class CommercialSalesAgreementRateChangeAuthorizationRecordConfiguration : IEntityTypeConfiguration<CommercialSalesAgreementRateChangeAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<CommercialSalesAgreementRateChangeAuthorizationRecord> entity)
    {
        entity.ToTable("CommercialSalesAgreementRateChangeAuthorizationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CommercialSalesAgreementRateChangeAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AgreementName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ModifiedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PreviousOriginName).HasMaxLength(200);
        entity.Property(e => e.CurrentOriginName).HasMaxLength(200);
        entity.Property(e => e.PreviousDestinationName).HasMaxLength(200);
        entity.Property(e => e.CurrentDestinationName).HasMaxLength(200);
        entity.Property(e => e.PreviousRateAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrentRateAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsDeleted })
            .HasDatabaseName("IX_CommercialSalesAgreementRateChangeAuthorizationRecords_Company_Status");
    }
}
