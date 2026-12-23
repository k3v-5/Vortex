using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class YardLocationConfiguration : IEntityTypeConfiguration<YardLocation>
{
    public void Configure(EntityTypeBuilder<YardLocation> entity)
    {
        entity.ToTable("YardLocations", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.YardType).HasMaxLength(50).IsRequired();

        entity.HasMany(e => e.Spots)
        .WithOne(s => s.YardLocation)
        .HasForeignKey(s => s.YardLocationId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.GateEvents)
        .WithOne(g => g.YardLocation)
        .HasForeignKey(g => g.YardLocationId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(e => e.Movements)
        .WithOne(m => m.YardLocation)
        .HasForeignKey(m => m.YardLocationId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class YardSpotConfiguration : IEntityTypeConfiguration<YardSpot>
{
    public void Configure(EntityTypeBuilder<YardSpot> entity)
    {
        entity.ToTable("YardSpots", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SpotCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Zone).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SpotType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
    }
}

internal sealed class YardGateEventConfiguration : IEntityTypeConfiguration<YardGateEvent>
{
    public void Configure(EntityTypeBuilder<YardGateEvent> entity)
    {
        entity.ToTable("YardGateEvents", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EventType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CargoStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InspectionStatus).HasMaxLength(30).IsRequired();
    }
}

internal sealed class PhysicalInspectionRecordConfiguration : IEntityTypeConfiguration<PhysicalInspectionRecord>
{
    public void Configure(EntityTypeBuilder<PhysicalInspectionRecord> entity)
    {
        entity.ToTable("PhysicalInspectionRecords", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ResultStatus).HasMaxLength(30).IsRequired();

        entity.HasMany(e => e.Items)
        .WithOne(i => i.PhysicalInspectionRecord)
        .HasForeignKey(i => i.PhysicalInspectionRecordId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PhysicalInspectionItemConfiguration : IEntityTypeConfiguration<PhysicalInspectionItem>
{
    public void Configure(EntityTypeBuilder<PhysicalInspectionItem> entity)
    {
        entity.ToTable("PhysicalInspectionItems", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PointDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.DefectSeverity).HasMaxLength(30).IsRequired();
    }
}

internal sealed class CtpatInspectionRecordConfiguration : IEntityTypeConfiguration<CtpatInspectionRecord>
{
    public void Configure(EntityTypeBuilder<CtpatInspectionRecord> entity)
    {
        entity.ToTable("CtpatInspectionRecords", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerOrContainerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();

        entity.HasMany(e => e.Points)
        .WithOne(p => p.CtpatInspectionRecord)
        .HasForeignKey(p => p.CtpatInspectionRecordId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CtpatInspectionPointConfiguration : IEntityTypeConfiguration<CtpatInspectionPoint>
{
    public void Configure(EntityTypeBuilder<CtpatInspectionPoint> entity)
    {
        entity.ToTable("CtpatInspectionPoints", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SectionName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectionCriteria).HasMaxLength(300).IsRequired();
    }
}

internal sealed class YardMovementConfiguration : IEntityTypeConfiguration<YardMovement>
{
    public void Configure(EntityTypeBuilder<YardMovement> entity)
    {
        entity.ToTable("YardMovements", "Yard");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerOrContainerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginSpot).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DestinationSpot).HasMaxLength(50).IsRequired();
        entity.Property(e => e.HostlerUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.HostlerDriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
    }
}

internal sealed class VendorPortalAccountConfiguration : IEntityTypeConfiguration<VendorPortalAccount>
{
    public void Configure(EntityTypeBuilder<VendorPortalAccount> entity)
    {
        entity.ToTable("VendorPortalAccounts", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ContactName).HasMaxLength(150);
        entity.Property(e => e.ContactEmail).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);

        entity.HasMany(e => e.DockAppointments)
        .WithOne(d => d.VendorPortalAccount)
        .HasForeignKey(d => d.VendorPortalAccountId)
        .OnDelete(DeleteBehavior.SetNull);

        entity.HasMany(e => e.PreInvoices)
        .WithOne(p => p.VendorPortalAccount)
        .HasForeignKey(p => p.VendorPortalAccountId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class VendorComplianceDocumentConfiguration : IEntityTypeConfiguration<VendorComplianceDocument>
{
    public void Configure(EntityTypeBuilder<VendorComplianceDocument> entity)
    {
        entity.ToTable("VendorComplianceDocuments", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(60);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VerificationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VerifiedBy).HasMaxLength(100);
    }
}

internal sealed class DockAppointmentConfiguration : IEntityTypeConfiguration<DockAppointment>
{
    public void Configure(EntityTypeBuilder<DockAppointment> entity)
    {
        entity.ToTable("DockAppointments", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AppointmentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignedDockDoor).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehiclePlates).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverPhone).HasMaxLength(50);
        entity.Property(e => e.CargoDescription).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
    }
}

internal sealed class VendorPreInvoiceSubmissionConfiguration : IEntityTypeConfiguration<VendorPreInvoiceSubmission>
{
    public void Configure(EntityTypeBuilder<VendorPreInvoiceSubmission> entity)
    {
        entity.ToTable("VendorPreInvoiceSubmissions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Uuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(20);
        entity.Property(e => e.FolioFactura).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedTaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.Total).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VerifiedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);

        entity.HasMany(e => e.Observations)
        .WithOne(o => o.Submission)
        .HasForeignKey(o => o.SubmissionId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class VendorSubmissionObservationConfiguration : IEntityTypeConfiguration<VendorSubmissionObservation>
{
    public void Configure(EntityTypeBuilder<VendorSubmissionObservation> entity)
    {
        entity.ToTable("VendorSubmissionObservations", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Subject).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Comment).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.CreatedByRole).HasMaxLength(50).IsRequired();
    }
}

internal sealed class VendorEvidenceTypeConfiguration : IEntityTypeConfiguration<VendorEvidenceType>
{
    public void Configure(EntityTypeBuilder<VendorEvidenceType> entity)
    {
        entity.ToTable("VendorEvidenceTypes", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AllowedExtensions).HasMaxLength(100).IsRequired();
    }
}

internal sealed class ChartOfAccountConfiguration : IEntityTypeConfiguration<ChartOfAccount>
{
    public void Configure(EntityTypeBuilder<ChartOfAccount> entity)
    {
        entity.ToTable("ChartOfAccounts", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatGroupingCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Nature).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ParentAccountNumber).HasMaxLength(50);

        entity.HasMany(e => e.VoucherEntries)
        .WithOne(v => v.ChartOfAccount)
        .HasForeignKey(v => v.ChartOfAccountId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TrialBalanceConfiguration : IEntityTypeConfiguration<TrialBalance>
{
    public void Configure(EntityTypeBuilder<TrialBalance> entity)
    {
        entity.ToTable("TrialBalances", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BalanceType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalInitialDebit).HasPrecision(18, 2);
        entity.Property(e => e.TotalInitialCredit).HasPrecision(18, 2);
        entity.Property(e => e.TotalPeriodDebit).HasPrecision(18, 2);
        entity.Property(e => e.TotalPeriodCredit).HasPrecision(18, 2);
        entity.Property(e => e.TotalEndingDebit).HasPrecision(18, 2);
        entity.Property(e => e.TotalEndingCredit).HasPrecision(18, 2);
        entity.Property(e => e.ValidationRemarks).HasMaxLength(1000);
        entity.Property(e => e.GeneratedBy).HasMaxLength(100);

        entity.HasMany(e => e.Items)
        .WithOne(i => i.TrialBalance)
        .HasForeignKey(i => i.TrialBalanceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}
