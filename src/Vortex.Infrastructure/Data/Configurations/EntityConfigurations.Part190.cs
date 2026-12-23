using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class HighwayTollBoothCatalogRecordConfiguration : IEntityTypeConfiguration<HighwayTollBoothCatalogRecord>
{
    public void Configure(EntityTypeBuilder<HighwayTollBoothCatalogRecord> entity)
    {
        entity.ToTable("HighwayTollBoothCatalogRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_HighwayTollBoothCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TollBoothCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.HighwayName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ConcessionaireName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BaseTollAmount).HasPrecision(18, 4);
        entity.Property(e => e.TagType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TollBoothCode }).HasDatabaseName("IX_HighwayTollBoothCatalog_Company_Code");
        entity.HasIndex(e => new { e.CompanyId, e.Status }).HasDatabaseName("IX_HighwayTollBoothCatalog_Company_Status");
    }
}

internal sealed class TollBoothExpenseAuthorizationRecordConfiguration : IEntityTypeConfiguration<TollBoothExpenseAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<TollBoothExpenseAuthorizationRecord> entity)
    {
        entity.ToTable("TollBoothExpenseAuthorizationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TollBoothExpenseAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripLogFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TicketFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NetAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestEmailRecipient).HasMaxLength(150);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripLogId }).HasDatabaseName("IX_TollBoothExpenseAuth_Company_TripLog");
        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus }).HasDatabaseName("IX_TollBoothExpenseAuth_Company_Status");
    }
}

internal sealed class TollConcessionCfdiReconciliationRecordConfiguration : IEntityTypeConfiguration<TollConcessionCfdiReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<TollConcessionCfdiReconciliationRecord> entity)
    {
        entity.ToTable("TollConcessionCfdiReconciliationRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_TollConcessionCfdiReconciliationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConcessionaireRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ExpenseAmount).HasPrecision(18, 4);
        entity.Property(e => e.CfdiAmount).HasPrecision(18, 4);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 4);
        entity.Property(e => e.TolerancePercentage).HasPrecision(18, 4);
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid }).HasDatabaseName("IX_TollConcessionCfdiReconciliation_Company_Uuid");
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationStatus }).HasDatabaseName("IX_TollConcessionCfdiReconciliation_Company_Status");
    }
}

internal sealed class TollCfdiAuthorizationRecordConfiguration : IEntityTypeConfiguration<TollCfdiAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<TollCfdiAuthorizationRecord> entity)
    {
        entity.ToTable("TollCfdiAuthorizationRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_TollCfdiAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripLogFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TicketFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationId }).HasDatabaseName("IX_TollCfdiAuthorization_Company_Reconciliation");
        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus }).HasDatabaseName("IX_TollCfdiAuthorization_Company_Status");
    }
}

internal sealed class TollConcessionCfdiComplementRecordConfiguration : IEntityTypeConfiguration<TollConcessionCfdiComplementRecord>
{
    public void Configure(EntityTypeBuilder<TollConcessionCfdiComplementRecord> entity)
    {
        entity.ToTable("TollConcessionCfdiComplementRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_TollConcessionCfdiComplementRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TripLogFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TicketFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PdfStoragePath).HasMaxLength(500);
        entity.Property(e => e.XmlStoragePath).HasMaxLength(500);
        entity.Property(e => e.ValidationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid }).HasDatabaseName("IX_TollConcessionCfdiComplement_Company_Uuid");
        entity.HasIndex(e => new { e.CompanyId, e.ValidationStatus }).HasDatabaseName("IX_TollConcessionCfdiComplement_Company_Status");
    }
}

internal sealed class TollElectronicTagCrossingRecordConfiguration : IEntityTypeConfiguration<TollElectronicTagCrossingRecord>
{
    public void Configure(EntityTypeBuilder<TollElectronicTagCrossingRecord> entity)
    {
        entity.ToTable("TollElectronicTagCrossingRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_TollElectronicTagCrossingRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TagIdentifier).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TollPlazaCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TollPlazaName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ChargedAmount).HasPrecision(18, 4);
        entity.Property(e => e.BalanceAfterCrossing).HasPrecision(18, 4);
        entity.Property(e => e.CrossingStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExternalTransactionId).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TagIdentifier, e.CrossingDateUtc }).HasDatabaseName("IX_TollElectronicTagCrossing_Company_Tag_Date");
        entity.HasIndex(e => new { e.CompanyId, e.CrossingStatus }).HasDatabaseName("IX_TollElectronicTagCrossing_Company_Status");
    }
}
