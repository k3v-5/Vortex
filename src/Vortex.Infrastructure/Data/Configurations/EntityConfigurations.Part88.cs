using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EquipmentToolHandoverConfiguration : IEntityTypeConfiguration<EquipmentToolHandover>
{
    public void Configure(EntityTypeBuilder<EquipmentToolHandover> entity)
    {
        entity.ToTable("EquipmentToolHandovers", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FrontPlateNumber).HasMaxLength(30);
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatingBaseName).HasMaxLength(120);
        entity.Property(e => e.AdministratorName).HasMaxLength(150);
        entity.Property(e => e.OdometerKm).HasPrecision(14, 2);
        entity.Property(e => e.FuelLevelPercentage).HasPrecision(8, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasMany(e => e.Details).WithOne(d => d.Handover).HasForeignKey(d => d.EquipmentToolHandoverId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Tires).WithOne(t => t.Handover).HasForeignKey(t => t.EquipmentToolHandoverId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Attachments).WithOne(a => a.Handover).HasForeignKey(a => a.EquipmentToolHandoverId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.HandoverDateUtc });
    }
}

internal sealed class EquipmentToolHandoverDetailConfiguration : IEntityTypeConfiguration<EquipmentToolHandoverDetail>
{
    public void Configure(EntityTypeBuilder<EquipmentToolHandoverDetail> entity)
    {
        entity.ToTable("EquipmentToolHandoverDetails", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ToolName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.EquipmentToolHandoverId, e.ToolItemId });
    }
}

internal sealed class EquipmentToolHandoverTireConfiguration : IEntityTypeConfiguration<EquipmentToolHandoverTire>
{
    public void Configure(EntityTypeBuilder<EquipmentToolHandoverTire> entity)
    {
        entity.ToTable("EquipmentToolHandoverTires", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Brand).HasMaxLength(100);
        entity.Property(e => e.EconomicCode).HasMaxLength(60);
        entity.Property(e => e.OriginalDepth).HasMaxLength(40);
        entity.Property(e => e.RetreadedDepth).HasMaxLength(40);
        entity.Property(e => e.LifeCode).HasMaxLength(40);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.EquipmentToolHandoverId, e.UnitId, e.UnitRole, e.Position });
    }
}

internal sealed class EquipmentToolHandoverAttachmentConfiguration : IEntityTypeConfiguration<EquipmentToolHandoverAttachment>
{
    public void Configure(EntityTypeBuilder<EquipmentToolHandoverAttachment> entity)
    {
        entity.ToTable("EquipmentToolHandoverAttachments", "EquipmentChecklist");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.ContentHashSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.EquipmentToolHandoverId, e.InspectionItemId });
    }
}

internal sealed class PhysicalInspectionTireCheckConfiguration : IEntityTypeConfiguration<PhysicalInspectionTireCheck>
{
    public void Configure(EntityTypeBuilder<PhysicalInspectionTireCheck> entity)
    {
        entity.ToTable("PhysicalInspectionTireChecks", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DamageDescription).HasMaxLength(120);
        entity.Property(e => e.RimTypeName).HasMaxLength(80);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PhysicalMechanicalInspectionId, e.UnitId, e.Position });
    }
}

internal sealed class OperatorLoanAgreementConfiguration : IEntityTypeConfiguration<OperatorLoanAgreement>
{
    public void Configure(EntityTypeBuilder<OperatorLoanAgreement> entity)
    {
        entity.ToTable("OperatorLoanAgreements", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Frequency).HasMaxLength(30).IsRequired();
        entity.Property(e => e.B1Currency).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaidOrBackedAmount).HasPrecision(18, 2);
        entity.Property(e => e.InstallmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
        entity.HasMany(e => e.PromissoryNotes).WithOne(n => n.Agreement).HasForeignKey(n => n.OperatorLoanAgreementId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId, e.Status });
    }
}

internal sealed class OperatorAgreementPromissoryNoteConfiguration : IEntityTypeConfiguration<OperatorAgreementPromissoryNote>
{
    public void Configure(EntityTypeBuilder<OperatorAgreementPromissoryNote> entity)
    {
        entity.ToTable("OperatorAgreementPromissoryNotes", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.NoteType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Balance).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.OperatorLoanAgreementId, e.PromissoryNumber });
    }
}

internal sealed class CommercialAgreementB1ProfileConfiguration : IEntityTypeConfiguration<CommercialAgreementB1Profile>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementB1Profile> entity)
    {
        entity.ToTable("CommercialAgreementB1Profiles", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BusinessUnitCode).HasMaxLength(50);
        entity.Property(e => e.OriginLocationName).HasMaxLength(150);
        entity.Property(e => e.DestinationLocationName).HasMaxLength(150);
        entity.Property(e => e.RouteDistanceKm).HasPrecision(14, 2);
        entity.Property(e => e.BilledKm).HasPrecision(14, 2);
        entity.Property(e => e.OperatingKm).HasPrecision(14, 2);
        entity.Property(e => e.TotalQuotedTollsMxn).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTripHours).HasPrecision(10, 2);
        entity.Property(e => e.DieselCostMxn).HasPrecision(18, 2);
        entity.HasMany(e => e.SaleCharges).WithOne(c => c.B1Profile).HasForeignKey(c => c.CommercialAgreementB1ProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.CategoryPays).WithOne(p => p.B1Profile).HasForeignKey(p => p.CommercialAgreementB1ProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.CategoryExtraPays).WithOne(p => p.B1Profile).HasForeignKey(p => p.CommercialAgreementB1ProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Stretches).WithOne(s => s.B1Profile).HasForeignKey(s => s.CommercialAgreementB1ProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Pickups).WithOne(p => p.B1Profile).HasForeignKey(p => p.CommercialAgreementB1ProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialFreightAgreementId }).IsUnique();
    }
}

internal sealed class CommercialAgreementSaleChargeB1Configuration : IEntityTypeConfiguration<CommercialAgreementSaleChargeB1>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementSaleChargeB1> entity)
    {
        entity.ToTable("CommercialAgreementSaleChargesB1", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Side).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatPercent).HasPrecision(8, 4);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionVatPercent).HasPrecision(8, 4);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(12, 4);
        entity.HasIndex(e => new { e.CommercialAgreementB1ProfileId, e.Side, e.SortOrder });
    }
}

internal sealed class CommercialAgreementVehicleCategoryPayConfiguration : IEntityTypeConfiguration<CommercialAgreementVehicleCategoryPay>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementVehicleCategoryPay> entity)
    {
        entity.ToTable("CommercialAgreementVehicleCategoryPays", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperatorPayAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(12, 4);
        entity.Property(e => e.Reembark1Pay).HasPrecision(18, 2);
        entity.Property(e => e.Reembark2Pay).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CommercialAgreementB1ProfileId, e.VehicleCategoryId });
    }
}

internal sealed class CommercialAgreementCategoryExtraPayConfiguration : IEntityTypeConfiguration<CommercialAgreementCategoryExtraPay>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementCategoryExtraPay> entity)
    {
        entity.ToTable("CommercialAgreementCategoryExtraPays", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AdditionalPayAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CommercialAgreementB1ProfileId, e.ExpenseConceptId, e.VehicleCategoryId });
    }
}

internal sealed class CommercialAgreementStretchConfiguration : IEntityTypeConfiguration<CommercialAgreementStretch>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementStretch> entity)
    {
        entity.ToTable("CommercialAgreementStretches", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.StretchName).HasMaxLength(200);
        entity.HasIndex(e => new { e.CommercialAgreementB1ProfileId, e.SortOrder });
    }
}

internal sealed class CommercialAgreementPickupConfiguration : IEntityTypeConfiguration<CommercialAgreementPickup>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementPickup> entity)
    {
        entity.ToTable("CommercialAgreementPickups", "Pricing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PickupClientName).HasMaxLength(200);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CommercialAgreementB1ProfileId, e.SortOrder });
    }
}
