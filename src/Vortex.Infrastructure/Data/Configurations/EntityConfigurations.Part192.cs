using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrailerNom068InspectionCertificateRecordConfiguration : IEntityTypeConfiguration<TrailerNom068InspectionCertificateRecord>
{
    public void Configure(EntityTypeBuilder<TrailerNom068InspectionCertificateRecord> entity)
    {
        entity.ToTable("TrailerNom068InspectionCertificateRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_TrailerNom068InspectionCertificateRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CertificateFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerVin).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Plates).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedInspectionUnit).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TechnicianLicense).HasMaxLength(60).IsRequired();
        entity.Property(e => e.StickerNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.BrakesScore).HasPrecision(18, 4);
        entity.Property(e => e.SuspensionScore).HasPrecision(18, 4);
        entity.Property(e => e.TiresScore).HasPrecision(18, 4);
        entity.Property(e => e.LightsAndElectricalScore).HasPrecision(18, 4);
        entity.Property(e => e.CertificatePdfPath).HasMaxLength(500);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber, e.IsApproved }).HasDatabaseName("IX_TrailerNom068Inspection_Company_Trailer_Approved");
    }
}

internal sealed class YardPreCoolingCertificateRecordConfiguration : IEntityTypeConfiguration<YardPreCoolingCertificateRecord>
{
    public void Configure(EntityTypeBuilder<YardPreCoolingCertificateRecord> entity)
    {
        entity.ToTable("YardPreCoolingCertificateRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_YardPreCoolingCertificateRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CertificateFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReeferEquipmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectionYardLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AmbientTemperatureCelsius).HasPrecision(18, 4);
        entity.Property(e => e.InitialBoxTemperatureCelsius).HasPrecision(18, 4);
        entity.Property(e => e.TargetPreCoolTemperatureCelsius).HasPrecision(18, 4);
        entity.Property(e => e.FinalPreCoolTemperatureCelsius).HasPrecision(18, 4);
        entity.Property(e => e.InspectorFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.InspectionYardLocation, e.IsInspectionApproved }).HasDatabaseName("IX_YardPreCoolingCert_Company_Yard_Approved");
    }
}

internal sealed class IssuedCfdiCounterReportRecordConfiguration : IEntityTypeConfiguration<IssuedCfdiCounterReportRecord>
{
    public void Configure(EntityTypeBuilder<IssuedCfdiCounterReportRecord> entity)
    {
        entity.ToTable("IssuedCfdiCounterReportRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_IssuedCfdiCounterReportRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.IssuerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReceiverRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 4);
        entity.Property(e => e.IvaRetainedAmount).HasPrecision(18, 4);
        entity.Property(e => e.NetAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.IssuedDateUtc, e.Status }).HasDatabaseName("IX_IssuedCfdiCounterReport_Company_Date_Status");
    }
}

internal sealed class DynamicChecklistTemplateRecordConfiguration : IEntityTypeConfiguration<DynamicChecklistTemplateRecord>
{
    public void Configure(EntityTypeBuilder<DynamicChecklistTemplateRecord> entity)
    {
        entity.ToTable("DynamicChecklistTemplateRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_DynamicChecklistTemplateRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000);
        entity.Property(e => e.ElementsJson).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status }).HasDatabaseName("IX_DynamicChecklistTemplate_Company_Status");
    }
}

internal sealed class DynamicChecklistCompletionRecordConfiguration : IEntityTypeConfiguration<DynamicChecklistCompletionRecord>
{
    public void Configure(EntityTypeBuilder<DynamicChecklistCompletionRecord> entity)
    {
        entity.ToTable("DynamicChecklistCompletionRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_DynamicChecklistCompletionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<DynamicChecklistTemplateRecord>().WithMany().HasForeignKey(e => e.ChecklistTemplateId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Title).HasMaxLength(255).IsRequired();
        entity.Property(e => e.CompletedDataJson).IsRequired();
        entity.Property(e => e.RenderedHtml).IsRequired();
        entity.Property(e => e.CompletedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ChecklistTemplateId, e.Status }).HasDatabaseName("IX_DynamicChecklistCompletion_Company_Tpl_Status");
    }
}

internal sealed class YardDockAppointmentRecordConfiguration : IEntityTypeConfiguration<YardDockAppointmentRecord>
{
    public void Configure(EntityTypeBuilder<YardDockAppointmentRecord> entity)
    {
        entity.ToTable("YardDockAppointmentRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_YardDockAppointmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.YardName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AppointmentType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AssignedDockDoor).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VehiclePlates).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CargoDescription).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.YardName, e.AssignedDockDoor, e.ScheduledStartUtc }).HasDatabaseName("IX_YardDockAppointment_Company_Yard_Door_Start");
    }
}
