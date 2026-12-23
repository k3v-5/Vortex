using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DispatchComplianceOrderLegacyRecordConfiguration : IEntityTypeConfiguration<DispatchComplianceOrderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<DispatchComplianceOrderLegacyRecord> entity)
    {
        entity.ToTable("DispatchComplianceOrderLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_DispatchComplianceOrderLegacyRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkerDocsStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Operator1Name).HasMaxLength(140).IsRequired();
        entity.Property(e => e.Operator2Name).HasMaxLength(140).IsRequired();
        entity.Property(e => e.Trailer1Ref).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DispatchStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio }).HasDatabaseName("IX_DispatchComplianceOrder_Company_Folio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CarrierPermitDispatchLegacyRecordConfiguration : IEntityTypeConfiguration<CarrierPermitDispatchLegacyRecord>
{
    public void Configure(EntityTypeBuilder<CarrierPermitDispatchLegacyRecord> entity)
    {
        entity.ToTable("CarrierPermitDispatchLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_CarrierPermitDispatchLegacyRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CarrierName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.PurchaseOrderRef).HasMaxLength(60).IsRequired();
        entity.Property(e => e.InstructionLetterFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.InstructionStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio }).HasDatabaseName("IX_CarrierPermitDispatch_Company_Folio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
