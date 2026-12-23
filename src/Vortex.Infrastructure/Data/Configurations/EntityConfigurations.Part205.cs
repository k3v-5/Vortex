using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SatellitePatrimonialCustodyRecordConfiguration : IEntityTypeConfiguration<SatellitePatrimonialCustodyRecord>
{
    public void Configure(EntityTypeBuilder<SatellitePatrimonialCustodyRecord> entity)
    {
        entity.ToTable("SatellitePatrimonialCustodyRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_SatellitePatrimonialCustodyRecords");
        entity.Property(e => e.CustodyFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustodianCompany).HasMaxLength(150).IsRequired();
        entity.Property(e => e.GuardianName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.GpsProvider).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EscortPlate).HasMaxLength(40);
        entity.Property(e => e.RouteOrigin).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RouteDestination).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustodyFee).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CustodyFolio }).HasDatabaseName("IX_SatellitePatrimonialCustodyRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VehicleTransitDamageRecordConfiguration : IEntityTypeConfiguration<VehicleTransitDamageRecord>
{
    public void Configure(EntityTypeBuilder<VehicleTransitDamageRecord> entity)
    {
        entity.ToTable("VehicleTransitDamageRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_VehicleTransitDamageRecords");
        entity.Property(e => e.ClientName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CorridorName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.BitacoraNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(60);
        entity.Property(e => e.UnitNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VinCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VehicleModel).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DamageOrigin).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DamageArea).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DamageType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DamageSeverity).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DamageSide).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EvaluatedPart).HasMaxLength(120).IsRequired();
        entity.Property(e => e.CauseDescription).HasMaxLength(300);
        entity.Property(e => e.DeductibleAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SupervisorComments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VinCode, e.BitacoraNumber }).HasDatabaseName("IX_VehicleTransitDamageRecords_CompanyVinBitacora");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmExecutiveDashboardGoalRecordConfiguration : IEntityTypeConfiguration<CrmExecutiveDashboardGoalRecord>
{
    public void Configure(EntityTypeBuilder<CrmExecutiveDashboardGoalRecord> entity)
    {
        entity.ToTable("CrmExecutiveDashboardGoalRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_CrmExecutiveDashboardGoalRecords");
        entity.Property(e => e.MonthlySalesGoalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.GoalYear, e.GoalMonth }).HasDatabaseName("IX_CrmExecutiveDashboardGoalRecords_CompanyPeriod");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TreasuryDirectDepositRequestRecordConfiguration : IEntityTypeConfiguration<TreasuryDirectDepositRequestRecord>
{
    public void Configure(EntityTypeBuilder<TreasuryDirectDepositRequestRecord> entity)
    {
        entity.ToTable("TreasuryDirectDepositRequestRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TreasuryDirectDepositRequestRecords");
        entity.Property(e => e.DepositToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryBankAccount).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OwnBankAccount).HasMaxLength(60);
        entity.Property(e => e.RequesterName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.PaymentType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReferenceFolio).HasMaxLength(80);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.RequestedDateUtc }).HasDatabaseName("IX_TreasuryDirectDepositRequestRecords_CompanyStatusDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ApiFileDownloadQueueRecordConfiguration : IEntityTypeConfiguration<ApiFileDownloadQueueRecord>
{
    public void Configure(EntityTypeBuilder<ApiFileDownloadQueueRecord> entity)
    {
        entity.ToTable("ApiFileDownloadQueueRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ApiFileDownloadQueueRecords");
        entity.Property(e => e.RequestToken).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SourceModule).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RequestUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TargetBaseUrl).HasMaxLength(250).IsRequired();
        entity.Property(e => e.TenantVaultCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.RequestToken }).HasDatabaseName("IX_ApiFileDownloadQueueRecords_CompanyToken");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SatBulkDownloadRequestRecordConfiguration : IEntityTypeConfiguration<SatBulkDownloadRequestRecord>
{
    public void Configure(EntityTypeBuilder<SatBulkDownloadRequestRecord> entity)
    {
        entity.ToTable("SatBulkDownloadRequestRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_SatBulkDownloadRequestRecords");
        entity.Property(e => e.SatRequestUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TaxpayerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DownloadType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RequestKind).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PackageToken).HasMaxLength(120);
        entity.Property(e => e.ErrorMessage).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TaxpayerRfc, e.Status }).HasDatabaseName("IX_SatBulkDownloadRequestRecords_CompanyRfcStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
