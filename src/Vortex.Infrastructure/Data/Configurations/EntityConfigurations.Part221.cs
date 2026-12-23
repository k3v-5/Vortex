using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DealerNetworkGeoMapRecordConfiguration : IEntityTypeConfiguration<DealerNetworkGeoMapRecord>
{
    public void Configure(EntityTypeBuilder<DealerNetworkGeoMapRecord> entity)
    {
        entity.ToTable("DealerNetworkGeoMapRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_DealerNetworkGeoMapRecords");
        entity.Property(e => e.DealerCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DealerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CityName).HasMaxLength(100);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.HasIndex(e => new { e.CompanyId, e.DealerCode })
            .HasDatabaseName("IX_DealerNetworkGeoMapRecords_CompanyCode");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class LocalityGeoMapLegacyRecordConfiguration : IEntityTypeConfiguration<LocalityGeoMapLegacyRecord>
{
    public void Configure(EntityTypeBuilder<LocalityGeoMapLegacyRecord> entity)
    {
        entity.ToTable("LocalityGeoMapLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_LocalityGeoMapLegacyRecords");
        entity.Property(e => e.LocalityCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
        entity.Property(e => e.State).HasMaxLength(80).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(20);
        entity.Property(e => e.HubType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.HasIndex(e => new { e.CompanyId, e.State, e.LocalityCode })
            .HasDatabaseName("IX_LocalityGeoMapLegacyRecords_CompanyStateCode");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PreBitacoraRouteSegmentLegacyRecordConfiguration : IEntityTypeConfiguration<PreBitacoraRouteSegmentLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PreBitacoraRouteSegmentLegacyRecord> entity)
    {
        entity.ToTable("PreBitacoraRouteSegmentLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PreBitacoraRouteSegmentLegacyRecords");
        entity.Property(e => e.SegmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginLocalityName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DestinationLocalityName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DistanceKm).HasPrecision(18, 4);
        entity.Property(e => e.TotalTollAmount).HasPrecision(18, 4);
        entity.Property(e => e.CashTollAmount).HasPrecision(18, 4);
        entity.Property(e => e.AgreementTollAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.PreBitacoraId, e.SequenceOrder })
            .HasDatabaseName("IX_PreBitacoraRouteSegmentLegacyRecords_CompanyBitSeq");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PreBitacoraFerryTicketLegacyRecordConfiguration : IEntityTypeConfiguration<PreBitacoraFerryTicketLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PreBitacoraFerryTicketLegacyRecord> entity)
    {
        entity.ToTable("PreBitacoraFerryTicketLegacyRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_PreBitacoraFerryTicketLegacyRecords");
        entity.Property(e => e.TripReference).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FerryTicketCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(120);
        entity.Property(e => e.RegisteredByUser).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.PreBitacoraId, e.TripReference })
            .HasDatabaseName("IX_PreBitacoraFerryTicketLegacyRecords_CompanyBitTrip");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SatDownloadedVoucherMetadataRecordConfiguration : IEntityTypeConfiguration<SatDownloadedVoucherMetadataRecord>
{
    public void Configure(EntityTypeBuilder<SatDownloadedVoucherMetadataRecord> entity)
    {
        entity.ToTable("SatDownloadedVoucherMetadataRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_SatDownloadedVoucherMetadataRecords");
        entity.Property(e => e.Uuid).HasMaxLength(64).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IssuerName).HasMaxLength(220).IsRequired();
        entity.Property(e => e.ReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.VoucherType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SatStatus, e.Uuid })
            .HasDatabaseName("IX_SatDownloadedVoucherMetadataRecords_CompanyStatusUuid");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ExecutiveKpiMetricTargetRecordConfiguration : IEntityTypeConfiguration<ExecutiveKpiMetricTargetRecord>
{
    public void Configure(EntityTypeBuilder<ExecutiveKpiMetricTargetRecord> entity)
    {
        entity.ToTable("ExecutiveKpiMetricTargetRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_ExecutiveKpiMetricTargetRecords");
        entity.Property(e => e.Concept).HasMaxLength(140).IsRequired();
        entity.Property(e => e.TargetGoal).HasPrecision(18, 4);
        entity.Property(e => e.UpdatedByUser).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.TargetYear, e.TargetMonth, e.Concept })
            .HasDatabaseName("IX_ExecutiveKpiMetricTargetRecords_CompanyPeriodConcept");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
