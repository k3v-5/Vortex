using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TravelExpenseConceptCatalogConfiguration : IEntityTypeConfiguration<TravelExpenseConceptCatalog>
{
    public void Configure(EntityTypeBuilder<TravelExpenseConceptCatalog> entity)
    {
        entity.ToTable("TravelExpenseConceptCatalogs", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseConceptCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TopeInter).HasPrecision(18, 2);
        entity.Property(e => e.TopeTransCar).HasPrecision(18, 2);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AccountingAccountName).HasMaxLength(200).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ConceptName })
            .HasDatabaseName("IX_TravelExpenseConceptCatalogs_CompanyId_ConceptName");
    }
}

internal sealed class TelecomMobileLinkedDeviceConfiguration : IEntityTypeConfiguration<TelecomMobileLinkedDevice>
{
    public void Configure(EntityTypeBuilder<TelecomMobileLinkedDevice> entity)
    {
        entity.ToTable("TelecomMobileLinkedDevices", "Operations");
        entity.HasKey(e => e.Id).HasName("PK_TelecomMobileLinkedDevices");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.MobileAppAccess).WithMany().HasForeignKey(e => e.TelecomMobileAppAccessId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.WorkerFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ApplicationName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DeviceIdentifier).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DeviceModel).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UnlinkedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.IsLinked })
            .HasDatabaseName("IX_TelecomMobileLinkedDevices_CompanyId_WorkerId_IsLinked");
    }
}

internal sealed class SystemReleaseNoteConfiguration : IEntityTypeConfiguration<SystemReleaseNote>
{
    public void Configure(EntityTypeBuilder<SystemReleaseNote> entity)
    {
        entity.ToTable("SystemReleaseNotes", "Master");
        entity.HasKey(e => e.Id).HasName("PK_SystemReleaseNotes");
        entity.Property(e => e.VersionNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReleaseTitle).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Summary).HasMaxLength(2000).IsRequired();
        entity.Property(e => e.ModuleTag).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ChangeType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VideoUrl).HasMaxLength(400);
        entity.HasIndex(e => new { e.CompanyId, e.VersionNumber, e.IsPublished })
            .HasDatabaseName("IX_SystemReleaseNotes_CompanyId_Version_Published");
    }
}

internal sealed class UserEmailConfirmationTokenConfiguration : IEntityTypeConfiguration<UserEmailConfirmationToken>
{
    public void Configure(EntityTypeBuilder<UserEmailConfirmationToken> entity)
    {
        entity.ToTable("UserEmailConfirmationTokens", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserEmailConfirmationTokens");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TokenHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.NotificationTrackingId).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.Status })
            .HasDatabaseName("IX_UserEmailConfirmationTokens_CompanyId_UserId_Status");
    }
}
