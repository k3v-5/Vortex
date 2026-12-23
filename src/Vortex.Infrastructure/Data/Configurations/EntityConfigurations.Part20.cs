using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PreTripVehicleInspectionConfiguration : IEntityTypeConfiguration<PreTripVehicleInspection>
{
    public void Configure(EntityTypeBuilder<PreTripVehicleInspection> entity)
    {
        entity.ToTable("PreTripVehicleInspections", "Inspections");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectionFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Trailer1EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DollyEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Trailer2EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectorFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectionYardCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.OverallStatusLamp).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DispatchBlockedReason).HasMaxLength(250);
        entity.Property(e => e.GeneratedWorkOrderFolio).HasMaxLength(50);
        entity.Property(e => e.InspectorDigitalSignature).HasMaxLength(100);
        entity.Property(e => e.DriverDigitalSignature).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.InspectionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId });
        entity.HasIndex(e => new { e.CompanyId, e.DriverId });

        entity.HasMany(e => e.Items)
        .WithOne(i => i.PreTripInspection)
        .HasForeignKey(i => i.PreTripInspectionId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PreTripInspectionItemConfiguration : IEntityTypeConfiguration<PreTripInspectionItem>
{
    public void Configure(EntityTypeBuilder<PreTripInspectionItem> entity)
    {
        entity.ToTable("PreTripInspectionItems", "Inspections");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SystemCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ItemDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Severity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DefectDescription).HasMaxLength(250);
        entity.Property(e => e.CorrectiveActionRequired).HasMaxLength(250);

        entity.HasIndex(e => new { e.CompanyId, e.PreTripInspectionId });
    }
}

internal sealed class Security17PointInspectionConfiguration : IEntityTypeConfiguration<Security17PointInspection>
{
    public void Configure(EntityTypeBuilder<Security17PointInspection> entity)
    {
        entity.ToTable("Security17PointInspections", "Inspections");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SecurityInspectionFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SecuritySealNumber).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SealPhotoEvidenceUrl).HasMaxLength(300);
        entity.Property(e => e.InspectionVerdict).HasMaxLength(40).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SecurityInspectionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerEconomicNumber });
    }
}

internal sealed class SafetyChecklistTemplateConfiguration : IEntityTypeConfiguration<SafetyChecklistTemplate>
{
    public void Configure(EntityTypeBuilder<SafetyChecklistTemplate> entity)
    {
        entity.ToTable("SafetyChecklistTemplates", "Inspections");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TemplateCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TemplateName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehicleType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Version).HasMaxLength(20).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.TemplateCode }).IsUnique();
    }
}

internal sealed class OperationalSafetyChecklistConfiguration : IEntityTypeConfiguration<OperationalSafetyChecklist>
{
    public void Configure(EntityTypeBuilder<OperationalSafetyChecklist> entity)
    {
        entity.ToTable("OperationalSafetyChecklists", "Inspections");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ChecklistFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ComplianceScore).HasPrecision(18, 2);
        entity.Property(e => e.ResultStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InspectorSignature).HasMaxLength(100);
        entity.Property(e => e.DriverSignature).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.ChecklistFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TemplateId });
    }
}

internal sealed class VehicleSafetyEquipmentCatalogConfiguration : IEntityTypeConfiguration<VehicleSafetyEquipmentCatalog>
{
    public void Configure(EntityTypeBuilder<VehicleSafetyEquipmentCatalog> entity)
    {
        entity.ToTable("VehicleSafetyEquipmentCatalogs", "Inspections");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EquipmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NormativeReference).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.EquipmentCode }).IsUnique();
    }
}

internal sealed class PettyCashFundConfiguration : IEntityTypeConfiguration<PettyCashFund>
{
    public void Configure(EntityTypeBuilder<PettyCashFund> entity)
    {
        entity.ToTable("PettyCashFunds", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FundCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FundName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CustodianFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AssignedLimitAmount).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        entity.Property(e => e.PendingReplenishmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GeneralLedgerAccount).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatingYardCode).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FundCode }).IsUnique();
    }
}

internal sealed class PettyCashTransactionConfiguration : IEntityTypeConfiguration<PettyCashTransaction>
{
    public void Configure(EntityTypeBuilder<PettyCashTransaction> entity)
    {
        entity.ToTable("PettyCashTransactions", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransactionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TransactionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(13);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.ConceptDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedTaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.ProofTicketFolio).HasMaxLength(50);
        entity.Property(e => e.CfdiUuid).HasMaxLength(36);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.TransactionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashFundId });

        entity.HasOne(e => e.PettyCashFund)
        .WithMany(f => f.Transactions)
        .HasForeignKey(e => e.PettyCashFundId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(e => e.ExpenseCategory)
        .WithMany()
        .HasForeignKey(e => e.ExpenseCategoryId)
        .OnDelete(DeleteBehavior.SetNull);

        entity.HasOne(e => e.Replenishment)
        .WithMany(r => r.IncludedTransactions)
        .HasForeignKey(e => e.ReplenishmentId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class PettyCashTransactionItemConfiguration : IEntityTypeConfiguration<PettyCashTransactionItem>
{
    public void Configure(EntityTypeBuilder<PettyCashTransactionItem> entity)
    {
        entity.ToTable("PettyCashTransactionItems", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptDescription).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.VatRate).HasPrecision(6, 4);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.CfdiUuid).HasMaxLength(36);
        entity.Property(e => e.FiscalExpenseAccount).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.PettyCashTransactionId });

        entity.HasOne(e => e.PettyCashTransaction)
        .WithMany(t => t.Items)
        .HasForeignKey(e => e.PettyCashTransactionId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PettyCashReplenishmentConfiguration : IEntityTypeConfiguration<PettyCashReplenishment>
{
    public void Configure(EntityTypeBuilder<PettyCashReplenishment> entity)
    {
        entity.ToTable("PettyCashReplenishments", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReplenishmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TotalReplenishmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.BankDisbursementReference).HasMaxLength(100);
        entity.Property(e => e.BankLayoutToken).HasMaxLength(100);
        entity.Property(e => e.AccountingVoucherNumber).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.ReplenishmentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashFundId });

        entity.HasOne(e => e.PettyCashFund)
        .WithMany(f => f.Replenishments)
        .HasForeignKey(e => e.PettyCashFundId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PettyCashExpenseCategoryConfiguration : IEntityTypeConfiguration<PettyCashExpenseCategory>
{
    public void Configure(EntityTypeBuilder<PettyCashExpenseCategory> entity)
    {
        entity.ToTable("PettyCashExpenseCategories", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CategoryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CategoryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.GeneralLedgerAccount).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MaximumAmountAllowed).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CategoryCode }).IsUnique();
    }
}

internal sealed class PettyCashAuditCountConfiguration : IEntityTypeConfiguration<PettyCashAuditCount>
{
    public void Configure(EntityTypeBuilder<PettyCashAuditCount> entity)
    {
        entity.ToTable("PettyCashAuditCounts", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuditFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CashCountedAmount).HasPrecision(18, 2);
        entity.Property(e => e.PendingVouchersAmount).HasPrecision(18, 2);
        entity.Property(e => e.PendingInvoicesAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPhysicalBalance).HasPrecision(18, 2);
        entity.Property(e => e.BookBalance).HasPrecision(18, 2);
        entity.Property(e => e.DifferenceAmount).HasPrecision(18, 2);
        entity.Property(e => e.AuditResult).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CustodianSignatureToken).HasMaxLength(100);
        entity.Property(e => e.AuditorSignatureToken).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.AuditFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashFundId });

        entity.HasOne(e => e.PettyCashFund)
        .WithMany(f => f.AuditCounts)
        .HasForeignKey(e => e.PettyCashFundId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
