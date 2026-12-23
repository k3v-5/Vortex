using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TeamDriverSettlementReadOnlyRecordConfiguration : IEntityTypeConfiguration<TeamDriverSettlementReadOnlyRecord>
{
    public void Configure(EntityTypeBuilder<TeamDriverSettlementReadOnlyRecord> entity)
    {
        entity.ToTable("TeamDriverSettlementReadOnlyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TeamDriverSettlementReadOnlyRecords");
        entity.Property(e => e.TokenLiquidacion).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PrimaryOperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.SecondaryOperatorName).HasMaxLength(160);
        entity.Property(e => e.CurrencyCode).HasMaxLength(15).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.PrimarySalary).HasPrecision(18, 4);
        entity.Property(e => e.SecondarySalary).HasPrecision(18, 4);
        entity.Property(e => e.PrimaryAdvances).HasPrecision(18, 4);
        entity.Property(e => e.SecondaryAdvances).HasPrecision(18, 4);
        entity.Property(e => e.PrimaryExpensesAndCredit).HasPrecision(18, 4);
        entity.Property(e => e.SecondaryExpensesAndCredit).HasPrecision(18, 4);
        entity.Property(e => e.PrimaryPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.SecondaryPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.PrimaryDeductions).HasPrecision(18, 4);
        entity.Property(e => e.SecondaryDeductions).HasPrecision(18, 4);
        entity.Property(e => e.BitacoraIdsCsv).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TokenLiquidacion })
            .HasDatabaseName("IX_TeamDriverSettlementReadOnlyRecords_CompanyToken");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SettlementDeductionDetailLegacyRecordConfiguration : IEntityTypeConfiguration<SettlementDeductionDetailLegacyRecord>
{
    public void Configure(EntityTypeBuilder<SettlementDeductionDetailLegacyRecord> entity)
    {
        entity.ToTable("SettlementDeductionDetailLegacyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SettlementDeductionDetailLegacyRecords");
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.DeductionType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.SatDeductionCode).HasMaxLength(20);
        entity.Property(e => e.SourceReferenceFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementId, e.DeductionType })
            .HasDatabaseName("IX_SettlementDeductionDetailLegacyRecords_CompanySettleType");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripSettlementMarginBiRecordConfiguration : IEntityTypeConfiguration<TripSettlementMarginBiRecord>
{
    public void Configure(EntityTypeBuilder<TripSettlementMarginBiRecord> entity)
    {
        entity.ToTable("TripSettlementMarginBiRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripSettlementMarginBiRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.TotalRevenueMxn).HasPrecision(18, 4);
        entity.Property(e => e.TotalDirectCostsMxn).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio })
            .HasDatabaseName("IX_TripSettlementMarginBiRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class OperatorSettlementSummaryLegacyRecordConfiguration : IEntityTypeConfiguration<OperatorSettlementSummaryLegacyRecord>
{
    public void Configure(EntityTypeBuilder<OperatorSettlementSummaryLegacyRecord> entity)
    {
        entity.ToTable("OperatorSettlementSummaryLegacyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_OperatorSettlementSummaryLegacyRecords");
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.SettlementType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.TotalFreightInvoicedAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalPerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalDeductionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.Currency).HasMaxLength(15).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio })
            .HasDatabaseName("IX_OperatorSettlementSummaryLegacyRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SettlementPayrollSatReceiptRecordConfiguration : IEntityTypeConfiguration<SettlementPayrollSatReceiptRecord>
{
    public void Configure(EntityTypeBuilder<SettlementPayrollSatReceiptRecord> entity)
    {
        entity.ToTable("SettlementPayrollSatReceiptRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SettlementPayrollSatReceiptRecords");
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.SatUuid).HasMaxLength(64);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 4);
        entity.Property(e => e.StampingStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.StampError).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.StampingStatus, e.SettlementFolio })
            .HasDatabaseName("IX_SettlementPayrollSatReceiptRecords_CompanyStatusFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class OperatorSettlementRouteLegPaymentRecordConfiguration : IEntityTypeConfiguration<OperatorSettlementRouteLegPaymentRecord>
{
    public void Configure(EntityTypeBuilder<OperatorSettlementRouteLegPaymentRecord> entity)
    {
        entity.ToTable("OperatorSettlementRouteLegPaymentRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_OperatorSettlementRouteLegPaymentRecords");
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteOrigin).HasMaxLength(120).IsRequired();
        entity.Property(e => e.RouteDestination).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.FreightBilledAmount).HasPrecision(18, 4);
        entity.Property(e => e.RatePerKmOrPercent).HasPrecision(18, 4);
        entity.Property(e => e.CalculationMode).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DriverTripSettlementId })
            .HasDatabaseName("IX_OperatorSettlementRouteLegPaymentRecords_CompanySettle");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
