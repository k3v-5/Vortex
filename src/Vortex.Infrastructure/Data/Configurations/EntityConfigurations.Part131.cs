using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FreightOrderLeasingRecordConfiguration : IEntityTypeConfiguration<FreightOrderLeasingRecord>
{
    public void Configure(EntityTypeBuilder<FreightOrderLeasingRecord> entity)
    {
        entity.ToTable("FreightOrderLeasings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DailyRate).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FreightOrderExternalMetadataRecordConfiguration : IEntityTypeConfiguration<FreightOrderExternalMetadataRecord>
{
    public void Configure(EntityTypeBuilder<FreightOrderExternalMetadataRecord> entity)
    {
        entity.ToTable("FreightOrderExternalMetadatas", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExternalSystem).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExternalDocEntry).HasMaxLength(100);
        entity.Property(e => e.ExternalDocNum).HasMaxLength(100);
        entity.Property(e => e.AddendaType).HasMaxLength(50);
        entity.Property(e => e.AddendaCustomerCode).HasMaxLength(50);
        entity.Property(e => e.CustomField1).HasMaxLength(250);
        entity.Property(e => e.CustomField2).HasMaxLength(250);
        entity.Property(e => e.SyncStatus).HasMaxLength(30);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FreightOrderInstructionLetterRecordConfiguration : IEntityTypeConfiguration<FreightOrderInstructionLetterRecord>
{
    public void Configure(EntityTypeBuilder<FreightOrderInstructionLetterRecord> entity)
    {
        entity.ToTable("FreightOrderInstructionLetters", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CarrierName).HasMaxLength(200);
        entity.Property(e => e.CarrierTariff).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.RevokedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
