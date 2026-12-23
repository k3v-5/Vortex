using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SettlementTreasuryDepositExtensionConfiguration : IEntityTypeConfiguration<SettlementTreasuryDepositExtension>
{
    public void Configure(EntityTypeBuilder<SettlementTreasuryDepositExtension> entity)
    {
        entity.ToTable("SettlementTreasuryDepositExtensions", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<TreasuryLayoutDepositItem>().WithMany().HasForeignKey(e => e.TreasuryLayoutDepositItemId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.SettlementScope).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginType).HasMaxLength(15).IsRequired();
        entity.Property(e => e.EvidenceFileName).HasMaxLength(200);
        entity.Property(e => e.EvidenceFileExtension).HasMaxLength(20);
        entity.Property(e => e.EvidenceSha256).HasMaxLength(64);
        entity.Property(e => e.CfdiFiscalUuid).HasMaxLength(64);
        entity.HasIndex(e => new { e.CompanyId, e.TreasuryLayoutDepositItemId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SettlementScope, e.SettlementId });
    }
}

internal sealed class PayrollAlimonyTreasuryDepositLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollAlimonyTreasuryDepositLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollAlimonyTreasuryDepositLegacyRecord> entity)
    {
        entity.ToTable("AlimonyTreasuryDeposits", "Payroll");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Trabajador).HasMaxLength(200).IsRequired();
        entity.Property(e => e.NombrePensionado).HasMaxLength(200).IsRequired();
        entity.Property(e => e.NoOficio).HasMaxLength(100);
        entity.Property(e => e.BancoNombre).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Periodo).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ImporteNeto).HasPrecision(18, 4);
        entity.Property(e => e.ConsecutivoBajio).HasMaxLength(60);
        entity.Property(e => e.Referencia).HasMaxLength(100);
        entity.Property(e => e.BatchToken).HasMaxLength(80);
        entity.Property(e => e.Estatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Estatus, e.ReceiptId });
    }
}

internal sealed class ServiceDeskLegacyTicketMetadataConfiguration : IEntityTypeConfiguration<ServiceDeskLegacyTicketMetadata>
{
    public void Configure(EntityTypeBuilder<ServiceDeskLegacyTicketMetadata> entity)
    {
        entity.ToTable("LegacyTicketMetadata", "ServiceDesk");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ServiceDeskTicket>().WithMany().HasForeignKey(e => e.ServiceDeskTicketId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.OriginScreen).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequesterArea).HasMaxLength(150);
        entity.Property(e => e.EquipmentName).HasMaxLength(200);
        entity.Property(e => e.EmailNotificationRuleCode).HasMaxLength(120);
        entity.Property(e => e.EmailNotificationRecipient).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.ServiceDeskTicketId }).IsUnique();
    }
}

internal sealed class ServiceDeskTaskAttachmentDetailConfiguration : IEntityTypeConfiguration<ServiceDeskTaskAttachmentDetail>
{
    public void Configure(EntityTypeBuilder<ServiceDeskTaskAttachmentDetail> entity)
    {
        entity.ToTable("TaskAttachmentDetails", "ServiceDesk");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<ServiceDeskAttachment>().WithMany().HasForeignKey(e => e.ServiceDeskAttachmentId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.DocumentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ServiceDeskAttachmentId }).IsUnique();
    }
}
