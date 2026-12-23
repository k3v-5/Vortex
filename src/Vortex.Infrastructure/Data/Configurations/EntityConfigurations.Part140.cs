using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FleetOwnerProfileConfiguration : IEntityTypeConfiguration<FleetOwnerProfile>
{
    public void Configure(EntityTypeBuilder<FleetOwnerProfile> entity)
    {
        entity.ToTable("FleetOwnerProfiles", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaxIdRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CommissionPercentage).HasPrecision(18, 4);
        entity.Property(e => e.PartnerTariff).HasPrecision(18, 4);
        entity.Property(e => e.AccountingAccountName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TaxIdRfc })
            .HasDatabaseName("IX_FleetOwnerProfiles_Company_Rfc");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerOperationalProfileConfiguration : IEntityTypeConfiguration<FleetOwnerOperationalProfile>
{
    public void Configure(EntityTypeBuilder<FleetOwnerOperationalProfile> entity)
    {
        entity.ToTable("FleetOwnerOperationalProfiles", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.EmployerRegistrationKey).HasMaxLength(60);
        entity.Property(e => e.ExpensePolicy).HasMaxLength(300);
        entity.Property(e => e.AuthorizedExpenseCaptureUsers).HasMaxLength(300);
        entity.Property(e => e.FiscalDataNotes).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId })
            .HasDatabaseName("IX_FleetOwnerOperationalProfiles_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithOne(p => p.OperationalProfile).HasForeignKey<FleetOwnerOperationalProfile>(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerAddressAndFiscalProfileConfiguration : IEntityTypeConfiguration<FleetOwnerAddressAndFiscalProfile>
{
    public void Configure(EntityTypeBuilder<FleetOwnerAddressAndFiscalProfile> entity)
    {
        entity.ToTable("FleetOwnerAddressAndFiscalProfiles", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CountryName).HasMaxLength(100);
        entity.Property(e => e.StateName).HasMaxLength(100);
        entity.Property(e => e.MunicipalityName).HasMaxLength(100);
        entity.Property(e => e.Neighborhood).HasMaxLength(150);
        entity.Property(e => e.Street).HasMaxLength(200);
        entity.Property(e => e.ExteriorNumber).HasMaxLength(40);
        entity.Property(e => e.InteriorNumber).HasMaxLength(40);
        entity.Property(e => e.PostalCode).HasMaxLength(20);
        entity.Property(e => e.FiscalBusinessName).HasMaxLength(250);
        entity.Property(e => e.FiscalRegime).HasMaxLength(40);
        entity.Property(e => e.FiscalPostalCode).HasMaxLength(20);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId })
            .HasDatabaseName("IX_FleetOwnerAddressAndFiscalProfiles_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithOne(p => p.AddressAndFiscalProfile).HasForeignKey<FleetOwnerAddressAndFiscalProfile>(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerCsdCredentialConfiguration : IEntityTypeConfiguration<FleetOwnerCsdCredential>
{
    public void Configure(EntityTypeBuilder<FleetOwnerCsdCredential> entity)
    {
        entity.ToTable("FleetOwnerCsdCredentials", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CerFileName).HasMaxLength(200);
        entity.Property(e => e.KeyFileName).HasMaxLength(200);
        entity.Property(e => e.CsdPasswordHash).HasMaxLength(200);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId })
            .HasDatabaseName("IX_FleetOwnerCsdCredentials_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithOne(p => p.CsdCredential).HasForeignKey<FleetOwnerCsdCredential>(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerBonusConfigurationConfiguration : IEntityTypeConfiguration<FleetOwnerBonusConfiguration>
{
    public void Configure(EntityTypeBuilder<FleetOwnerBonusConfiguration> entity)
    {
        entity.ToTable("FleetOwnerBonusConfigurations", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ImporteBonoFinSemana).HasPrecision(18, 4);
        entity.Property(e => e.ImporteBonoRegional).HasPrecision(18, 4);
        entity.Property(e => e.ImporteVaciosConfirmados).HasPrecision(18, 4);
        entity.Property(e => e.ImporteExcesoTonelaje).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId })
            .HasDatabaseName("IX_FleetOwnerBonusConfigurations_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithOne(p => p.BonusConfiguration).HasForeignKey<FleetOwnerBonusConfiguration>(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerBonusConceptMappingConfiguration : IEntityTypeConfiguration<FleetOwnerBonusConceptMapping>
{
    public void Configure(EntityTypeBuilder<FleetOwnerBonusConceptMapping> entity)
    {
        entity.ToTable("FleetOwnerBonusConceptMappings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptoPagoDeRepartos).HasMaxLength(150);
        entity.Property(e => e.ConceptoBonoFinSemana).HasMaxLength(150);
        entity.Property(e => e.ConceptoBonoRegional).HasMaxLength(150);
        entity.Property(e => e.ConceptoVaciosConfirmados).HasMaxLength(150);
        entity.Property(e => e.ConceptoViajesLocales).HasMaxLength(150);
        entity.Property(e => e.ConceptoExcesoTonelaje).HasMaxLength(150);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId })
            .HasDatabaseName("IX_FleetOwnerBonusConceptMappings_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithOne(p => p.BonusConceptMapping).HasForeignKey<FleetOwnerBonusConceptMapping>(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}
