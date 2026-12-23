using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class WorkshopBaseMaintenanceOrderRecordConfiguration : IEntityTypeConfiguration<WorkshopBaseMaintenanceOrderRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopBaseMaintenanceOrderRecord> entity)
    {
        entity.ToTable("WorkshopBaseMaintenanceOrderLegacies", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.QuotedAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaintenanceCost).HasPrecision(18, 2);
        entity.Property(e => e.LaborCost).HasPrecision(18, 2);
        entity.Property(e => e.SparePartsCost).HasPrecision(18, 2);
        entity.Property(e => e.TiresCost).HasPrecision(18, 2);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderType });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WorkshopAppointmentWorkOrderLinkRecordConfiguration : IEntityTypeConfiguration<WorkshopAppointmentWorkOrderLinkRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopAppointmentWorkOrderLinkRecord> entity)
    {
        entity.ToTable("WorkshopAppointmentWorkOrderLinkLegacies", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InitialKm).HasPrecision(18, 2);
        entity.Property(e => e.FinalKm).HasPrecision(18, 2);
        entity.Property(e => e.KmDifference).HasPrecision(18, 2);
        entity.Property(e => e.Efficiency).HasPrecision(18, 2);
        entity.Property(e => e.MaxSpeed).HasPrecision(18, 2);
        entity.Property(e => e.QuotedAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaintenanceCost).HasPrecision(18, 2);
        entity.Property(e => e.LaborCost).HasPrecision(18, 2);
        entity.Property(e => e.PartsCost).HasPrecision(18, 2);
        entity.Property(e => e.TiresCost).HasPrecision(18, 2);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AppointmentId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CustomerShippingOrderValidationRecordConfiguration : IEntityTypeConfiguration<CustomerShippingOrderValidationRecord>
{
    public void Configure(EntityTypeBuilder<CustomerShippingOrderValidationRecord> entity)
    {
        entity.ToTable("CustomerShippingOrderValidationLegacies", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.BookingReference).HasMaxLength(100);
        entity.Property(e => e.ValidationMessage).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
