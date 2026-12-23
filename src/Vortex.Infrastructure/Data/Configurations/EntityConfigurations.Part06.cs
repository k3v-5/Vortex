using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BankReconciliationRecordConfiguration : IEntityTypeConfiguration<BankReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<BankReconciliationRecord> entity)
    {
        entity.ToTable("BankReconciliationRecords", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasMany(e => e.Matches)
        .WithOne()
        .HasForeignKey(e => e.BankReconciliationRecordId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BankReconciliationMatchConfiguration : IEntityTypeConfiguration<BankReconciliationMatch>
{
    public void Configure(EntityTypeBuilder<BankReconciliationMatch> entity)
    {
        entity.ToTable("BankReconciliationMatches", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MatchType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CashFlowForecastItemConfiguration : IEntityTypeConfiguration<CashFlowForecastItem>
{
    public void Configure(EntityTypeBuilder<CashFlowForecastItem> entity)
    {
        entity.ToTable("CashFlowForecastItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FlowType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class FixedAssetConfiguration : IEntityTypeConfiguration<FixedAsset>
{
    public void Configure(EntityTypeBuilder<FixedAsset> entity)
    {
        entity.ToTable("FixedAssets", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssetCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AssetType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasMany(e => e.Depreciations)
        .WithOne(e => e.FixedAsset)
        .HasForeignKey(e => e.FixedAssetId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FixedAssetDepreciationConfiguration : IEntityTypeConfiguration<FixedAssetDepreciation>
{
    public void Configure(EntityTypeBuilder<FixedAssetDepreciation> entity)
    {
        entity.ToTable("FixedAssetDepreciations", "Assets");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class TireAssetConfiguration : IEntityTypeConfiguration<TireAsset>
{
    public void Configure(EntityTypeBuilder<TireAsset> entity)
    {
        entity.ToTable("TireAssets", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ConditionStatus).HasMaxLength(50).IsRequired();

        entity.HasMany(e => e.Inspections)
        .WithOne(e => e.TireAsset)
        .HasForeignKey(e => e.TireAssetId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.RetreadLogs)
        .WithOne(e => e.TireAsset)
        .HasForeignKey(e => e.TireAssetId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TireInspectionConfiguration : IEntityTypeConfiguration<TireInspection>
{
    public void Configure(EntityTypeBuilder<TireInspection> entity)
    {
        entity.ToTable("TireInspections", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ActionRecommended).HasMaxLength(100).IsRequired();
    }
}

internal sealed class TireRetreadLogConfiguration : IEntityTypeConfiguration<TireRetreadLog>
{
    public void Configure(EntityTypeBuilder<TireRetreadLog> entity)
    {
        entity.ToTable("TireRetreadLogs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RetreadProviderName).HasMaxLength(200).IsRequired();
    }
}

internal sealed class VehicleInsurancePolicyConfiguration : IEntityTypeConfiguration<VehicleInsurancePolicy>
{
    public void Configure(EntityTypeBuilder<VehicleInsurancePolicy> entity)
    {
        entity.ToTable("VehicleInsurancePolicies", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InsuranceCompanyName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PolicyNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PolicyStatus).HasMaxLength(50).IsRequired();
    }
}

internal sealed class CommercialAgreementConfiguration : IEntityTypeConfiguration<CommercialAgreement>
{
    public void Configure(EntityTypeBuilder<CommercialAgreement> entity)
    {
        entity.ToTable("CommercialAgreements", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();


        entity.HasMany(e => e.RouteRates)
        .WithOne(e => e.CommercialAgreement)
        .HasForeignKey(e => e.CommercialAgreementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.AccessorialCharges)
        .WithOne(e => e.CommercialAgreement)
        .HasForeignKey(e => e.CommercialAgreementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.FuelSurchargeMatrices)
        .WithOne(e => e.CommercialAgreement)
        .HasForeignKey(e => e.CommercialAgreementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class RouteRateItemConfiguration : IEntityTypeConfiguration<RouteRateItem>
{
    public void Configure(EntityTypeBuilder<RouteRateItem> entity)
    {
        entity.ToTable("RouteRateItems", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RouteCode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RouteDescription).HasMaxLength(300).IsRequired();
        entity.Property(e => e.VehicleConfiguration).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class RateAccessorialChargeConfiguration : IEntityTypeConfiguration<RateAccessorialCharge>
{
    public void Configure(EntityTypeBuilder<RateAccessorialCharge> entity)
    {
        entity.ToTable("RateAccessorialCharges", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ChargeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ChargeDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ChargeType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
    }
}

internal sealed class FuelSurchargeMatrixConfiguration : IEntityTypeConfiguration<FuelSurchargeMatrix>
{
    public void Configure(EntityTypeBuilder<FuelSurchargeMatrix> entity)
    {
        entity.ToTable("FuelSurchargeMatrices", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IndexName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdateFrequency).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
    }
}

internal sealed class PayrollPeriodConfiguration : IEntityTypeConfiguration<PayrollPeriod>
{
    public void Configure(EntityTypeBuilder<PayrollPeriod> entity)
    {
        entity.ToTable("PayrollPeriods", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PeriodType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasMany(e => e.Receipts)
        .WithOne(r => r.PayrollPeriod)
        .HasForeignKey(r => r.PayrollPeriodId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PayrollReceiptConfiguration : IEntityTypeConfiguration<PayrollReceipt>
{
    public void Configure(EntityTypeBuilder<PayrollReceipt> entity)
    {
        entity.ToTable("PayrollReceipts", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(25).IsRequired();
        entity.Property(e => e.Nss).HasMaxLength(25).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasMany(e => e.Items)
        .WithOne(i => i.PayrollReceipt)
        .HasForeignKey(i => i.PayrollReceiptId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Stamp)
        .WithOne(s => s.PayrollReceipt)
        .HasForeignKey<PayrollReceiptStamp>(s => s.PayrollReceiptId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PayrollReceiptItemConfiguration : IEntityTypeConfiguration<PayrollReceiptItem>
{
    public void Configure(EntityTypeBuilder<PayrollReceiptItem> entity)
    {
        entity.ToTable("PayrollReceiptItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
    }
}

internal sealed class PayrollReceiptStampConfiguration : IEntityTypeConfiguration<PayrollReceiptStamp>
{
    public void Configure(EntityTypeBuilder<PayrollReceiptStamp> entity)
    {
        entity.ToTable("PayrollReceiptStamps", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Uuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PacRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmisorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceptorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
    }
}

internal sealed class EmployeeLoanConfiguration : IEntityTypeConfiguration<EmployeeLoan>
{
    public void Configure(EntityTypeBuilder<EmployeeLoan> entity)
    {
        entity.ToTable("EmployeeLoans", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LoanType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
    }
}
