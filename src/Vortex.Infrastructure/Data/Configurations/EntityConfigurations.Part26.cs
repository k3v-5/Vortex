using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CartaPorte31ComprobanteConfiguration : IEntityTypeConfiguration<CartaPorte31Comprobante>
{
    public void Configure(EntityTypeBuilder<CartaPorte31Comprobante> entity)
    {
        entity.ToTable("CartaPorteComprobantes", "CartaPorte31");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Version).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TipoComprobante).HasMaxLength(5).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CustomerLegalName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.OriginLocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorLicensePlate).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DriverRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CivilLiabilityInsurer).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CivilLiabilityPolicyNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PacUuid).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => e.IdCCP).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });

        entity.HasMany(e => e.Locations)
        .WithOne()
        .HasForeignKey(l => l.CartaPorteComprobanteId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.HighwayStretches)
        .WithOne()
        .HasForeignKey(s => s.CartaPorteComprobanteId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Goods)
        .WithOne()
        .HasForeignKey(g => g.CartaPorteComprobanteId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class CartaPorteLocationDetailConfiguration : IEntityTypeConfiguration<CartaPorteLocationDetail>
{
    public void Configure(EntityTypeBuilder<CartaPorteLocationDetail> entity)
    {
        entity.ToTable("CartaPorteLocationDetails", "CartaPorte31");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LocationIdSat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.LocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RfcRemitenteDestinatario).HasMaxLength(13).IsRequired();
        entity.Property(e => e.NombreRemitenteDestinatario).HasMaxLength(250).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.State).HasMaxLength(50).IsRequired();
        entity.Property(e => e.City).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StreetAddress).HasMaxLength(250).IsRequired();

        entity.HasIndex(e => e.CartaPorteComprobanteId);
    }
}

internal sealed class CartaPorteHighwayStretchConfiguration : IEntityTypeConfiguration<CartaPorteHighwayStretch>
{
    public void Configure(EntityTypeBuilder<CartaPorteHighwayStretch> entity)
    {
        entity.ToTable("CartaPorteHighwayStretches", "CartaPorte31");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginLocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.HighwayCode).HasMaxLength(50);

        entity.HasIndex(e => e.CartaPorteComprobanteId);
    }
}

internal sealed class CartaPorteGoodItemConfiguration : IEntityTypeConfiguration<CartaPorteGoodItem>
{
    public void Configure(EntityTypeBuilder<CartaPorteGoodItem> entity)
    {
        entity.ToTable("CartaPorteGoodItems", "CartaPorte31");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PackagingTypeSat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.HazMatCode).HasMaxLength(50);

        entity.HasIndex(e => e.CartaPorteComprobanteId);
    }
}

internal sealed class CartaPorteCancellationLogConfiguration : IEntityTypeConfiguration<CartaPorteCancellationLog>
{
    public void Configure(EntityTypeBuilder<CartaPorteCancellationLog> entity)
    {
        entity.ToTable("CartaPorteCancellationLogs", "CartaPorte31");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Uuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CancellationReasonCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReplacementUuid).HasMaxLength(100);
        entity.Property(e => e.RequestedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SatAcknowledgementHash).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.CartaPorteComprobanteId });
    }
}

internal sealed class TripCostParametersConfiguration : IEntityTypeConfiguration<TripCostParameters>
{
    public void Configure(EntityTypeBuilder<TripCostParameters> entity)
    {
        entity.ToTable("TripCostParameters", "TripCosts");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CostDieselBase).HasPrecision(18, 4);
        entity.Property(e => e.CostMaintenancePerKm).HasPrecision(18, 4);
        entity.Property(e => e.CostInsurancePerKm).HasPrecision(18, 4);
        entity.Property(e => e.AdministrativeExpensesPercentage).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class TripCostMatrixConfiguration : IEntityTypeConfiguration<TripCostMatrix>
{
    public void Configure(EntityTypeBuilder<TripCostMatrix> entity)
    {
        entity.ToTable("TripCostMatrices", "TripCosts");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleConfiguration).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LoadedRatePerKm).HasPrecision(18, 4);
        entity.Property(e => e.EmptyRatePerKm).HasPrecision(18, 4);
        entity.Property(e => e.LoadedRateFullPerKm).HasPrecision(18, 4);
        entity.Property(e => e.EmptyRateFullPerKm).HasPrecision(18, 4);
        entity.Property(e => e.MinKm).HasPrecision(18, 2);
        entity.Property(e => e.MaxKm).HasPrecision(18, 2);
        entity.Property(e => e.LocalTripFlatRate).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.VehicleConfiguration, e.OperatorCategory });
    }
}

internal sealed class TripClosureTypeConfiguration : IEntityTypeConfiguration<TripClosureType>
{
    public void Configure(EntityTypeBuilder<TripClosureType> entity)
    {
        entity.ToTable("TripClosureTypes", "TripCosts");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class TripProfitabilityAnalysisConfiguration : IEntityTypeConfiguration<TripProfitabilityAnalysis>
{
    public void Configure(EntityTypeBuilder<TripProfitabilityAnalysis> entity)
    {
        entity.ToTable("TripProfitabilityAnalyses", "TripCosts");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Origin).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Destination).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasPrecision(18, 2);
        entity.Property(e => e.FreightRevenue).HasPrecision(18, 2);
        entity.Property(e => e.DieselFuelCost).HasPrecision(18, 2);
        entity.Property(e => e.TollCost).HasPrecision(18, 2);
        entity.Property(e => e.DriverPayrollCost).HasPrecision(18, 2);
        entity.Property(e => e.MaintenanceProjectedCost).HasPrecision(18, 2);
        entity.Property(e => e.AdministrativeExpensesCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalOperatingCost).HasPrecision(18, 2);
        entity.Property(e => e.ContributionMargin).HasPrecision(18, 2);
        entity.Property(e => e.NetProfitMarginPercentage).HasPrecision(18, 2);
        entity.Property(e => e.CostPerKm).HasPrecision(18, 2);
        entity.Property(e => e.ClosingDigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.ClosureNotes).HasMaxLength(500);

        entity.HasOne(e => e.ClosureType)
        .WithMany()
        .HasForeignKey(e => e.ClosureTypeId)
        .OnDelete(DeleteBehavior.SetNull);

        entity.HasIndex(e => new { e.CompanyId, e.TripFolio }).IsUnique();
    }
}

internal sealed class TripHistoricalAuditLogConfiguration : IEntityTypeConfiguration<TripHistoricalAuditLog>
{
    public void Configure(EntityTypeBuilder<TripHistoricalAuditLog> entity)
    {
        entity.ToTable("TripHistoricalAuditLogs", "TripCosts");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EventType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PreviousStatus).HasMaxLength(50);
        entity.Property(e => e.NewStatus).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.TriggeredByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ActionHashSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.TripFolio });
    }
}

internal sealed class ExtraordinaryExpenseConfiguration : IEntityTypeConfiguration<ExtraordinaryExpense>
{
    public void Configure(EntityTypeBuilder<ExtraordinaryExpense> entity)
    {
        entity.ToTable("ExtraordinaryExpenses", "ExtraordinaryExpenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50);
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(300);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.ProofTicketReference).HasMaxLength(100);
        entity.Property(e => e.ProofInvoiceUuid).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class ManeuverVoucherConfiguration : IEntityTypeConfiguration<ManeuverVoucher>
{
    public void Configure(EntityTypeBuilder<ManeuverVoucher> entity)
    {
        entity.ToTable("ManeuverVouchers", "ExtraordinaryExpenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RequestingDriverFullName).HasMaxLength(200);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CancellationReason).HasMaxLength(300);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.BaseLocationCode).HasMaxLength(50);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class ExpenseSettlementReceiptConfiguration : IEntityTypeConfiguration<ExpenseSettlementReceipt>
{
    public void Configure(EntityTypeBuilder<ExpenseSettlementReceipt> entity)
    {
        entity.ToTable("ExpenseSettlementReceipts", "ExtraordinaryExpenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TotalExpensesPerception).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 2);
        entity.Property(e => e.NetSettlementAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.GeneratedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReceiptHashSha256).HasMaxLength(128);
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio }).IsUnique();
    }
}
