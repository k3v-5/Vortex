using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkshopCalendarAppointmentRecordConfiguration : IEntityTypeConfiguration<WorkshopCalendarAppointmentRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopCalendarAppointmentRecord> entity)
    {
        entity.ToTable("WorkshopCalendarAppointmentRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_WorkshopCalendarAppointmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.Observations).HasMaxLength(250);
        entity.Property(e => e.ConfirmationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ScheduledDateUtc, e.Status }).HasDatabaseName("IX_WorkshopCalAppt_Company_Date_Status");
    }
}

internal sealed class PaymentComplementSatCheckLogRecordConfiguration : IEntityTypeConfiguration<PaymentComplementSatCheckLogRecord>
{
    public void Configure(EntityTypeBuilder<PaymentComplementSatCheckLogRecord> entity)
    {
        entity.ToTable("PaymentComplementSatCheckLogRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PaymentComplementSatCheckLogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StatusCode).HasMaxLength(100);
        entity.Property(e => e.SatState).HasMaxLength(100);
        entity.Property(e => e.CancelableState).HasMaxLength(100);
        entity.Property(e => e.CancellationStatus).HasMaxLength(100);
        entity.Property(e => e.EfosValidation).HasMaxLength(100);
        entity.Property(e => e.SatMessage).HasMaxLength(500);
        entity.Property(e => e.RegistrationStatus).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid, e.LastCheckedAtUtc }).HasDatabaseName("IX_PaymentCompSatCheck_Company_Uuid_Date");
    }
}

internal sealed class DynamicChecklistProgressRecordConfiguration : IEntityTypeConfiguration<DynamicChecklistProgressRecord>
{
    public void Configure(EntityTypeBuilder<DynamicChecklistProgressRecord> entity)
    {
        entity.ToTable("DynamicChecklistProgressRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_DynamicChecklistProgressRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<DynamicChecklistTemplateRecord>().WithMany().HasForeignKey(e => e.ChecklistTemplateId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FormDataJson).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ChecklistTemplateId, e.Status }).HasDatabaseName("IX_DynamicChecklistProgress_Company_Tpl_Status");
    }
}
