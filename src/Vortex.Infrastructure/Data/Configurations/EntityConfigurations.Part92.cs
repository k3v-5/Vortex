using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrainingCourseLegacyProfileConfiguration : IEntityTypeConfiguration<TrainingCourseLegacyProfile>
{
    public void Configure(EntityTypeBuilder<TrainingCourseLegacyProfile> entity)
    {
        entity.ToTable("TrainingCourseLegacyProfiles", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HoursPerSession).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedDurationHours).HasPrecision(18, 2);
        entity.Property(e => e.TrainerAgentType).HasMaxLength(50);
        entity.Property(e => e.CoursePlace).HasMaxLength(150);
        entity.Property(e => e.SiteBaseName).HasMaxLength(150);
        entity.Property(e => e.LegacyStatusText).HasMaxLength(40).IsRequired();
        entity.HasOne(e => e.TrainingCourse)
            .WithOne()
            .HasForeignKey<TrainingCourseLegacyProfile>(e => e.TrainingCourseId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.TrainingCourseId }).IsUnique();
    }
}

internal sealed class TrainingCourseFrequencyScheduleConfiguration : IEntityTypeConfiguration<TrainingCourseFrequencySchedule>
{
    public void Configure(EntityTypeBuilder<TrainingCourseFrequencySchedule> entity)
    {
        entity.ToTable("TrainingCourseFrequencySchedules", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DayName).HasMaxLength(30).IsRequired();
        entity.Property(e => e.StartTimeText).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DurationHours).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.TrainingCourse)
            .WithMany()
            .HasForeignKey(e => e.TrainingCourseId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.TrainingCourseId, e.DayOfWeekNumber });
    }
}

internal sealed class TireDamageCatalogItemConfiguration : IEntityTypeConfiguration<TireDamageCatalogItem>
{
    public void Configure(EntityTypeBuilder<TireDamageCatalogItem> entity)
    {
        entity.ToTable("TireDamageCatalogItems", "TireWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasOne(e => e.DamageClassification)
            .WithMany()
            .HasForeignKey(e => e.DamageClassificationId)
            .OnDelete(DeleteBehavior.SetNull);
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class TrailerInterchangeDamageCatalogItemConfiguration : IEntityTypeConfiguration<TrailerInterchangeDamageCatalogItem>
{
    public void Configure(EntityTypeBuilder<TrailerInterchangeDamageCatalogItem> entity)
    {
        entity.ToTable("TrailerInterchangeDamageCatalogItems", "TrailerInterchange");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DamageName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Section).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DamageName });
    }
}
