using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrafficExpenseUserAuthorizationExtensionConfiguration : IEntityTypeConfiguration<TrafficExpenseUserAuthorizationExtension>
{
    public void Configure(EntityTypeBuilder<TrafficExpenseUserAuthorizationExtension> entity)
    {
        entity.ToTable("TrafficExpenseUserAuthorizationExtensions", "TripAdvances");
        entity.HasKey(e => e.Id).HasName("PK_TrafficExpenseUserAuthorizationExtensions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<TrafficExpenseAuthorizationRecord>().WithMany().HasForeignKey(e => e.TrafficExpenseAuthorizationRecordId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AuthorizationToken).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DepositFolio).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TrafficExpenseAuthorizationRecordId })
            .HasDatabaseName("IX_TrafficExpenseUserAuthExt_Comp_Record");
    }
}

internal sealed class SettlementModificationAuthorizationRequestConfiguration : IEntityTypeConfiguration<SettlementModificationAuthorizationRequest>
{
    public void Configure(EntityTypeBuilder<SettlementModificationAuthorizationRequest> entity)
    {
        entity.ToTable("SettlementModificationAuthorizationRequests", "Settlements");
        entity.HasKey(e => e.Id).HasName("PK_SettlementModificationAuthorizationRequests");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OperatorFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ModifiedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Comments).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.AuthorizedByUserName).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.CreatedAtUtc })
            .HasDatabaseName("IX_SettlementModificationAuthReq_Comp_Status_Created");
    }
}

internal sealed class PartnerSettlementAuthorizationRecordConfiguration : IEntityTypeConfiguration<PartnerSettlementAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementAuthorizationRecord> entity)
    {
        entity.ToTable("PartnerSettlementAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PartnerSettlementAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BaseName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PartnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PartnerBalance).HasPrecision(18, 2);
        entity.Property(e => e.Concept).HasMaxLength(300).IsRequired();
        entity.Property(e => e.TripBitacoras).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.DeauthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.SettlementDateUtc })
            .HasDatabaseName("IX_PartnerSettlementAuthRec_Comp_Status_Date");
    }
}

internal sealed class TripBitacoraPrintableItemConfiguration : IEntityTypeConfiguration<TripBitacoraPrintableItem>
{
    public void Configure(EntityTypeBuilder<TripBitacoraPrintableItem> entity)
    {
        entity.ToTable("TripBitacoraPrintableItems", "Operations");
        entity.HasKey(e => e.Id).HasName("PK_TripBitacoraPrintableItems");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BitacoraFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.HelperName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DieselLiters).HasPrecision(18, 4);
        entity.Property(e => e.ItemCategory).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RouteOrConcept).HasMaxLength(250).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MovementTypeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Kilometers).HasPrecision(18, 2);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.ItemStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ServiceOrderCustomer).HasMaxLength(200).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId, e.ItemCategory })
            .HasDatabaseName("IX_TripBitacoraPrintableItems_Comp_Assign_Cat");
    }
}
