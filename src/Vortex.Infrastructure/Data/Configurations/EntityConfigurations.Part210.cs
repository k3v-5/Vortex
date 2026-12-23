using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ExternalEdiOrderLegacyRecordConfiguration : IEntityTypeConfiguration<ExternalEdiOrderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<ExternalEdiOrderLegacyRecord> entity)
    {
        entity.ToTable("ExternalEdiOrderLegacyRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ExternalEdiOrderLegacyRecords");
        entity.Property(e => e.EdiReference).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RateCategoryName).HasMaxLength(80);
        entity.Property(e => e.RejectionReason).HasMaxLength(300);
        entity.Property(e => e.MerchandiseSummary).HasMaxLength(300);
        entity.Property(e => e.StopsSummary).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ReceivedAtUtc, e.Status }).HasDatabaseName("IX_ExternalEdiOrderLegacyRecords_CompanyDateStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PettyCashStatementMovementRecordConfiguration : IEntityTypeConfiguration<PettyCashStatementMovementRecord>
{
    public void Configure(EntityTypeBuilder<PettyCashStatementMovementRecord> entity)
    {
        entity.ToTable("PettyCashStatementMovementRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PettyCashStatementMovementRecords");
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.MovementStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ChargeAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashBoxId, e.MovementDateUtc }).HasDatabaseName("IX_PettyCashStatementMovementRecords_CompanyBoxDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmExecutiveDirectoryRecordConfiguration : IEntityTypeConfiguration<CrmExecutiveDirectoryRecord>
{
    public void Configure(EntityTypeBuilder<CrmExecutiveDirectoryRecord> entity)
    {
        entity.ToTable("CrmExecutiveDirectoryRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmExecutiveDirectoryRecords");
        entity.Property(e => e.ExecutiveName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ExecutiveName }).HasDatabaseName("IX_CrmExecutiveDirectoryRecords_CompanyName");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CrmExecutiveCompanyLinkRecordConfiguration : IEntityTypeConfiguration<CrmExecutiveCompanyLinkRecord>
{
    public void Configure(EntityTypeBuilder<CrmExecutiveCompanyLinkRecord> entity)
    {
        entity.ToTable("CrmExecutiveCompanyLinkRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmExecutiveCompanyLinkRecords");
        entity.Property(e => e.CommercialName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.TaxRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PhoneNumber).HasMaxLength(40);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CrmExecutiveId, e.TaxRfc }).HasDatabaseName("IX_CrmExecutiveCompanyLinkRecords_ExecutiveRfc");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UnlinkedAuditedTravelExpenseRecordConfiguration : IEntityTypeConfiguration<UnlinkedAuditedTravelExpenseRecord>
{
    public void Configure(EntityTypeBuilder<UnlinkedAuditedTravelExpenseRecord> entity)
    {
        entity.ToTable("UnlinkedAuditedTravelExpenseRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnlinkedAuditedTravelExpenseRecords");
        entity.Property(e => e.ExpenseFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AuditedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorName, e.HasLinkedDeposit }).HasDatabaseName("IX_UnlinkedAuditedTravelExpenseRecords_CompanyOperator");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PendingFreightOrderMassDeleteRecordConfiguration : IEntityTypeConfiguration<PendingFreightOrderMassDeleteRecord>
{
    public void Configure(EntityTypeBuilder<PendingFreightOrderMassDeleteRecord> entity)
    {
        entity.ToTable("PendingFreightOrderMassDeleteRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_PendingFreightOrderMassDeleteRecords");
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.AgreementName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.OrderStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId }).HasDatabaseName("IX_PendingFreightOrderMassDeleteRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CompanyFiscalProfileLegacyRecordConfiguration : IEntityTypeConfiguration<CompanyFiscalProfileLegacyRecord>
{
    public void Configure(EntityTypeBuilder<CompanyFiscalProfileLegacyRecord> entity)
    {
        entity.ToTable("CompanyFiscalProfileLegacyRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyFiscalProfileLegacyRecords");
        entity.Property(e => e.LegalBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaxRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FiscalRegimeCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CsdCertificateNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CartaPorteSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ProfileStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TaxRfc }).HasDatabaseName("IX_CompanyFiscalProfileLegacyRecords_CompanyRfc");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
