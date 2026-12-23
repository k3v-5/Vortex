using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ImportedInvoiceClientReassignRecordConfiguration : IEntityTypeConfiguration<ImportedInvoiceClientReassignRecord>
{
    public void Configure(EntityTypeBuilder<ImportedInvoiceClientReassignRecord> entity)
    {
        entity.ToTable("ImportedInvoiceClientReassignRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_ImportedInvoiceClientReassignRecords");
        entity.Property(e => e.InvoiceSerie).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(64);
        entity.Property(e => e.PreviousClientRfc).HasMaxLength(20);
        entity.Property(e => e.PreviousClientName).HasMaxLength(180);
        entity.Property(e => e.ReassignedClientRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReassignedClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ReassignmentReason).HasMaxLength(250).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceSerie, e.InvoiceFolio })
            .HasDatabaseName("IX_ImportedInvoiceClientReassignRecords_CompanySerieFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class LogisticsTripModificationLegacyRecordConfiguration : IEntityTypeConfiguration<LogisticsTripModificationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<LogisticsTripModificationLegacyRecord> entity)
    {
        entity.ToTable("LogisticsTripModificationLegacyRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_LogisticsTripModificationLegacyRecords");
        entity.Property(e => e.BitacoraNumber).HasMaxLength(50);
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.OperatorName).HasMaxLength(140);
        entity.Property(e => e.OriginName).HasMaxLength(120);
        entity.Property(e => e.DestinationName).HasMaxLength(120);
        entity.Property(e => e.TripStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PermisionarioOperatorName).HasMaxLength(140);
        entity.Property(e => e.PermisionarioUnitCode).HasMaxLength(40);
        entity.Property(e => e.PermisionarioTrailer1Code).HasMaxLength(40);
        entity.Property(e => e.PermisionarioTrailer2Code).HasMaxLength(40);
        entity.Property(e => e.LastActionComments).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.TripId })
            .HasDatabaseName("IX_LogisticsTripModificationLegacyRecords_CompanyTrip");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AssignmentOrderContainerEditRecordConfiguration : IEntityTypeConfiguration<AssignmentOrderContainerEditRecord>
{
    public void Configure(EntityTypeBuilder<AssignmentOrderContainerEditRecord> entity)
    {
        entity.ToTable("AssignmentOrderContainerEditRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_AssignmentOrderContainerEditRecords");
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.DollyCode).HasMaxLength(40);
        entity.Property(e => e.Trailer1Code).HasMaxLength(40);
        entity.Property(e => e.Trailer2Code).HasMaxLength(40);
        entity.Property(e => e.ContainerNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ContainerSizeCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SealNumber).HasMaxLength(50);
        entity.Property(e => e.PedimentoNumber).HasMaxLength(50);
        entity.Property(e => e.CargoWeightKg).HasPrecision(18, 4);
        entity.Property(e => e.OrderStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ObservationLogNote).HasMaxLength(300);
        entity.Property(e => e.RebuiltByUser).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId, e.OrderId })
            .HasDatabaseName("IX_AssignmentOrderContainerEditRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AssignmentRouteDeviationLegacyRecordConfiguration : IEntityTypeConfiguration<AssignmentRouteDeviationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<AssignmentRouteDeviationLegacyRecord> entity)
    {
        entity.ToTable("AssignmentRouteDeviationLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_AssignmentRouteDeviationLegacyRecords");
        entity.Property(e => e.TripFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OriginalRouteName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DeviatedRouteName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DeviationReason).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AdditionalKilometers).HasPrecision(18, 4);
        entity.Property(e => e.ExtraTollsAmount).HasPrecision(18, 4);
        entity.Property(e => e.ContainerCapacityLockFlag).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId, e.TripFolio })
            .HasDatabaseName("IX_AssignmentRouteDeviationLegacyRecords_CompanyTrip");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ColdChainTemperatureMonitorRecordConfiguration : IEntityTypeConfiguration<ColdChainTemperatureMonitorRecord>
{
    public void Configure(EntityTypeBuilder<ColdChainTemperatureMonitorRecord> entity)
    {
        entity.ToTable("ColdChainTemperatureMonitorRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ColdChainTemperatureMonitorRecords");
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReeferEquipmentCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.OperatorName).HasMaxLength(140);
        entity.Property(e => e.CargoType).HasMaxLength(100);
        entity.Property(e => e.TemperatureZone).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TargetSetPointCelsius).HasPrecision(18, 4);
        entity.Property(e => e.CurrentReturnAirTempCelsius).HasPrecision(18, 4);
        entity.Property(e => e.CurrentFuelLevelPercent).HasPrecision(18, 4);
        entity.Property(e => e.ColdChainStatus).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderFolio, e.ReeferEquipmentCode })
            .HasDatabaseName("IX_ColdChainTemperatureMonitorRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CfdiPacStampingQueueMonitorRecordConfiguration : IEntityTypeConfiguration<CfdiPacStampingQueueMonitorRecord>
{
    public void Configure(EntityTypeBuilder<CfdiPacStampingQueueMonitorRecord> entity)
    {
        entity.ToTable("CfdiPacStampingQueueMonitorRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_CfdiPacStampingQueueMonitorRecords");
        entity.Property(e => e.TransactionReference).HasMaxLength(64).IsRequired();
        entity.Property(e => e.VoucherFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PacCertifierName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PacResponseCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SealingStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ErrorDetail).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.PacSentAtUtc, e.TransactionReference })
            .HasDatabaseName("IX_CfdiPacStampingQueueMonitorRecords_CompanyWindow");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
