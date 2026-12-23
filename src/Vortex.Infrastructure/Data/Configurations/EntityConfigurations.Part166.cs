using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FuelVoucherMasterRecordConfiguration : IEntityTypeConfiguration<FuelVoucherMasterRecord>
{
    public void Configure(EntityTypeBuilder<FuelVoucherMasterRecord> entity)
    {
        entity.ToTable("FuelVoucherMasters", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_FuelVoucherMasters");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.OperatingBase).WithMany().HasForeignKey(e => e.OperatingBaseId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.AssignmentOrder).WithMany().HasForeignKey(e => e.AssignmentOrderId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.Unit).WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.Driver).WithMany().HasForeignKey(e => e.DriverId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.FuelStation).WithMany().HasForeignKey(e => e.FuelStationId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.VoucherCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Mode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(40);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ReeferUnitCode).HasMaxLength(40);
        entity.Property(e => e.DriverName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.FuelCategoryCode).HasMaxLength(40);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VoucherCode }).IsUnique()
            .HasDatabaseName("IX_FuelVoucherMasters_Company_VoucherCode");
        entity.HasIndex(e => new { e.CompanyId, e.Mode, e.VoucherDateUtc })
            .HasDatabaseName("IX_FuelVoucherMasters_Company_Mode_Date");
    }
}

internal sealed class FuelVoucherDieselLineConfiguration : IEntityTypeConfiguration<FuelVoucherDieselLine>
{
    public void Configure(EntityTypeBuilder<FuelVoucherDieselLine> entity)
    {
        entity.ToTable("FuelVoucherDieselLines", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_FuelVoucherDieselLines");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.VoucherMaster).WithMany().HasForeignKey(e => e.VoucherMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.DieselWarehouse).WithMany().HasForeignKey(e => e.DieselWarehouseId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.DieselLiters).HasPrecision(18, 4);
        entity.Property(e => e.DieselGallons).HasPrecision(18, 4);
        entity.Property(e => e.DieselUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.DieselSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.DieselIepsRatePerLiter).HasPrecision(18, 4);
        entity.Property(e => e.DieselIepsAmount).HasPrecision(18, 2);
        entity.Property(e => e.DieselIvaPercent).HasPrecision(8, 2);
        entity.Property(e => e.DieselIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.DieselTotalNet).HasPrecision(18, 2);
        entity.Property(e => e.PreviousOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.CurrentOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.PreviousHorometer).HasPrecision(18, 2);
        entity.Property(e => e.CurrentHorometer).HasPrecision(18, 2);
        entity.Property(e => e.YieldKmPerLiter).HasPrecision(10, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => e.VoucherMasterId).IsUnique()
            .HasDatabaseName("IX_FuelVoucherDieselLines_VoucherMaster");
    }
}

internal sealed class FuelVoucherAuxiliaryFuelsDetailConfiguration : IEntityTypeConfiguration<FuelVoucherAuxiliaryFuelsDetail>
{
    public void Configure(EntityTypeBuilder<FuelVoucherAuxiliaryFuelsDetail> entity)
    {
        entity.ToTable("FuelVoucherAuxiliaryFuelsDetails", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_FuelVoucherAuxiliaryFuelsDetails");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.VoucherMaster).WithMany().HasForeignKey(e => e.VoucherMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.UreaWarehouse).WithMany().HasForeignKey(e => e.UreaWarehouseId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.UreaLiters).HasPrecision(18, 4);
        entity.Property(e => e.UreaGallons).HasPrecision(18, 4);
        entity.Property(e => e.UreaUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.UreaSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.UreaIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.UreaTotalNet).HasPrecision(18, 2);
        entity.Property(e => e.GasLiters).HasPrecision(18, 4);
        entity.Property(e => e.GasGallons).HasPrecision(18, 4);
        entity.Property(e => e.GasUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.GasSubtotal).HasPrecision(18, 2);
        entity.Property(e => e.GasIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.GasTotalNet).HasPrecision(18, 2);
        entity.Property(e => e.GrandTotalNet).HasPrecision(18, 2);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => e.VoucherMasterId).IsUnique()
            .HasDatabaseName("IX_FuelVoucherAuxiliaryFuelsDetails_VoucherMaster");
    }
}

internal sealed class FuelVoucherResetAndGovernanceSatelliteConfiguration : IEntityTypeConfiguration<FuelVoucherResetAndGovernanceSatellite>
{
    public void Configure(EntityTypeBuilder<FuelVoucherResetAndGovernanceSatellite> entity)
    {
        entity.ToTable("FuelVoucherResetAndGovernances", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_FuelVoucherResetAndGovernances");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.VoucherMaster).WithMany().HasForeignKey(e => e.VoucherMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ResetLiters).HasPrecision(18, 4);
        entity.Property(e => e.ResetKm).HasPrecision(18, 2);
        entity.Property(e => e.ResetYieldKmPerLiter).HasPrecision(10, 4);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CancelledBy).HasMaxLength(100);
        entity.Property(e => e.CancellationReason).HasMaxLength(250);
        entity.Property(e => e.OperatorChargeRemovedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => e.VoucherMasterId).IsUnique()
            .HasDatabaseName("IX_FuelVoucherResetAndGovernances_VoucherMaster");
    }
}

internal sealed class FuelVoucherExternalPartnerDetailConfiguration : IEntityTypeConfiguration<FuelVoucherExternalPartnerDetail>
{
    public void Configure(EntityTypeBuilder<FuelVoucherExternalPartnerDetail> entity)
    {
        entity.ToTable("FuelVoucherExternalPartnerDetails", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_FuelVoucherExternalPartnerDetails");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.VoucherMaster).WithMany().HasForeignKey(e => e.VoucherMasterId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.OwnerPartnerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ExternalUnitCode).HasMaxLength(50);
        entity.Property(e => e.ExternalUnitPlates).HasMaxLength(40);
        entity.Property(e => e.ExternalDriverName).HasMaxLength(160);
        entity.Property(e => e.OriginWarehouseOrSupplier).HasMaxLength(160);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60);
        entity.Property(e => e.OwnerSettlementFolio).HasMaxLength(60);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => e.VoucherMasterId).IsUnique()
            .HasDatabaseName("IX_FuelVoucherExternalPartnerDetails_VoucherMaster");
    }
}
