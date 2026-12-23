using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CartaPorteInstructionLetterConfiguration : IEntityTypeConfiguration<CartaPorteInstructionLetter>
{
    public void Configure(EntityTypeBuilder<CartaPorteInstructionLetter> entity)
    {
        entity.ToTable("CartaPorteInstructionLetters", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InstructionFolio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.ClientName).HasMaxLength(150);
        entity.Property(e => e.CommodityType).HasMaxLength(100);
        entity.Property(e => e.AuthorizedRouteCorridor).HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.InstructionFolio }).IsUnique();
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TransitDamageRecordConfiguration : IEntityTypeConfiguration<TransitDamageRecord>
{
    public void Configure(EntityTypeBuilder<TransitDamageRecord> entity)
    {
        entity.ToTable("TransitDamageRecords", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DamageFolio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.VehicleVin).HasMaxLength(50);
        entity.Property(e => e.ClientName).HasMaxLength(150);
        entity.Property(e => e.RouteCorridor).HasMaxLength(150);
        entity.Property(e => e.DamageOriginCategory).HasMaxLength(50);
        entity.Property(e => e.DamageCodeVw).HasMaxLength(30);
        entity.Property(e => e.SeverityLevel).HasMaxLength(30);
        entity.Property(e => e.ClaimStatus).HasMaxLength(50);
        entity.Property(e => e.InsuranceClaimNumber).HasMaxLength(50);
        entity.Property(e => e.ReportedByOperator).HasMaxLength(150);
        entity.Property(e => e.EstimatedRepairCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.DamageFolio }).IsUnique();
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TransitDamageCatalogCodeConfiguration : IEntityTypeConfiguration<TransitDamageCatalogCode>
{
    public void Configure(EntityTypeBuilder<TransitDamageCatalogCode> entity)
    {
        entity.ToTable("TransitDamageCatalogCodes", "BillingLogistics");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DamageCode).IsRequired().HasMaxLength(30);
        entity.Property(e => e.DamageAreaName).HasMaxLength(100);
        entity.Property(e => e.DamageTypeName).HasMaxLength(100);
        entity.Property(e => e.StandardSeverity).HasMaxLength(30);
        entity.Property(e => e.StandardRepairHours).HasPrecision(8, 2);
        entity.HasIndex(e => e.DamageCode).IsUnique();
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerTripSettlementConfiguration : IEntityTypeConfiguration<PartnerTripSettlement>
{
    public void Configure(EntityTypeBuilder<PartnerTripSettlement> entity)
    {
        entity.ToTable("PartnerTripSettlements", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.PartnerName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.PartnerTaxId).HasMaxLength(20);
        entity.Property(e => e.SettlementType).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.PaymentMethod).HasMaxLength(50);
        entity.Property(e => e.BankAccountClabe).HasMaxLength(30);
        entity.Property(e => e.TotalFreightRevenue).HasPrecision(18, 2);
        entity.Property(e => e.TotalPerceptions).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 2);
        entity.Property(e => e.NetPayableAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasMany(e => e.Details).WithOne().HasForeignKey(e => e.SettlementId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.Deductions).WithOne().HasForeignKey(e => e.SettlementId).OnDelete(DeleteBehavior.Cascade);
        entity.HasMany(e => e.AuthorizationLogs).WithOne().HasForeignKey(e => e.SettlementId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PartnerTripSettlementDetailConfiguration : IEntityTypeConfiguration<PartnerTripSettlementDetail>
{
    public void Configure(EntityTypeBuilder<PartnerTripSettlementDetail> entity)
    {
        entity.ToTable("PartnerTripSettlementDetails", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50);
        entity.Property(e => e.WaybillFolio).HasMaxLength(50);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.RouteOrigin).HasMaxLength(150);
        entity.Property(e => e.RouteDestination).HasMaxLength(150);
        entity.Property(e => e.FreightAmount).HasPrecision(18, 2);
        entity.Property(e => e.ManeuverCharges).HasPrecision(18, 2);
        entity.Property(e => e.OperatorSalaryDeduction).HasPrecision(18, 2);
        entity.Property(e => e.PartnerCommissionRate).HasPrecision(6, 4);
        entity.Property(e => e.PartnerGrossEarnings).HasPrecision(18, 2);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerSettlementDeductionExpenseConfiguration : IEntityTypeConfiguration<PartnerSettlementDeductionExpense>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementDeductionExpense> entity)
    {
        entity.ToTable("PartnerSettlementDeductionExpenses", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(150);
        entity.Property(e => e.ExpenseCategory).HasMaxLength(50);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50);
        entity.Property(e => e.TaxVoucherUuid).HasMaxLength(60);
        entity.Property(e => e.SupplierTaxId).HasMaxLength(20);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerSettlementAuthorizationLogConfiguration : IEntityTypeConfiguration<PartnerSettlementAuthorizationLog>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementAuthorizationLog> entity)
    {
        entity.ToTable("PartnerSettlementAuthorizationLogs", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuthorizedByUserName).HasMaxLength(150);
        entity.Property(e => e.AuthorizationLevel).HasMaxLength(50);
        entity.Property(e => e.Decision).HasMaxLength(30);
        entity.Property(e => e.PreviousStatus).HasMaxLength(30);
        entity.Property(e => e.NewStatus).HasMaxLength(30);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 2);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CargoLasherReceiptConfiguration : IEntityTypeConfiguration<CargoLasherReceipt>
{
    public void Configure(EntityTypeBuilder<CargoLasherReceipt> entity)
    {
        entity.ToTable("CargoLasherReceipts", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.LasherWorkerName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.LasherWorkerTaxId).HasMaxLength(20);
        entity.Property(e => e.YardLocationName).HasMaxLength(150);
        entity.Property(e => e.OperationType).HasMaxLength(50);
        entity.Property(e => e.VehiclePlates).HasMaxLength(30);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.WaybillFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.GrossPayAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxWithheld).HasPrecision(18, 2);
        entity.Property(e => e.NetPayAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ReceiptFolio }).IsUnique();
    }
}

internal sealed class CargoLasherReceiptGroupConfiguration : IEntityTypeConfiguration<CargoLasherReceiptGroup>
{
    public void Configure(EntityTypeBuilder<CargoLasherReceiptGroup> entity)
    {
        entity.ToTable("CargoLasherReceiptGroups", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GroupFolio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.GroupStatus).HasMaxLength(30);
        entity.Property(e => e.DispersalMethod).HasMaxLength(50);
        entity.Property(e => e.TotalGrossAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalGroupAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.GroupFolio }).IsUnique();
    }
}

internal sealed class CargoLasherConceptCatalogConfiguration : IEntityTypeConfiguration<CargoLasherConceptCatalog>
{
    public void Configure(EntityTypeBuilder<CargoLasherConceptCatalog> entity)
    {
        entity.ToTable("CargoLasherConceptCatalogs", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).IsRequired().HasMaxLength(30);
        entity.Property(e => e.ConceptName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.StandardRate).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode }).IsUnique();
    }
}

internal sealed class TreasurySettlementBankLayoutConfiguration : IEntityTypeConfiguration<TreasurySettlementBankLayout>
{
    public void Configure(EntityTypeBuilder<TreasurySettlementBankLayout> entity)
    {
        entity.ToTable("TreasurySettlementBankLayouts", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LayoutFolio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.BankEntity).HasMaxLength(50);
        entity.Property(e => e.SettlementType).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.FileHashMd5).HasMaxLength(64);
        entity.Property(e => e.DownloadToken).HasMaxLength(100);
        entity.Property(e => e.LayoutStatus).HasMaxLength(30);
        entity.Property(e => e.TotalDispersedAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.LayoutFolio }).IsUnique();
        entity.HasMany(e => e.Items).WithOne().HasForeignKey(e => e.LayoutId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TreasuryBankLayoutBeneficiaryItemConfiguration : IEntityTypeConfiguration<TreasuryBankLayoutBeneficiaryItem>
{
    public void Configure(EntityTypeBuilder<TreasuryBankLayoutBeneficiaryItem> entity)
    {
        entity.ToTable("TreasuryBankLayoutBeneficiaryItems", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BeneficiaryName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.BeneficiaryTaxId).HasMaxLength(20);
        entity.Property(e => e.ClabeAccount).HasMaxLength(30);
        entity.Property(e => e.BankCode).HasMaxLength(20);
        entity.Property(e => e.ConceptReference).HasMaxLength(100);
        entity.Property(e => e.PaymentFolio).HasMaxLength(50);
        entity.Property(e => e.ItemStatus).HasMaxLength(30);
        entity.Property(e => e.DispersedAmount).HasPrecision(18, 2);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerSettlementCompanyConfigurationConfiguration : IEntityTypeConfiguration<PartnerSettlementCompanyConfiguration>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementCompanyConfiguration> entity)
    {
        entity.ToTable("PartnerSettlementCompanyConfigurations", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DualApprovalThresholdAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxAdvanceAllowedPercentage).HasPrecision(6, 2);
        entity.Property(e => e.DefaultWithholdingRate).HasPrecision(6, 4);
        entity.Property(e => e.TreasuryLayoutBankFormat).HasMaxLength(50);
        entity.HasIndex(e => e.CompanyId).IsUnique();
    }
}

internal sealed class BeneficiaryMasterConfiguration : IEntityTypeConfiguration<BeneficiaryMaster>
{
    public void Configure(EntityTypeBuilder<BeneficiaryMaster> entity)
    {
        entity.ToTable("BeneficiaryMasters", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BeneficiaryCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CommercialName).HasMaxLength(250);
        entity.Property(e => e.TaxId).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(20);
        entity.Property(e => e.ForeignTaxId).HasMaxLength(30);
        entity.Property(e => e.PersonType).HasMaxLength(10);
        entity.Property(e => e.Nationality).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.HasIndex(e => new { e.CompanyId, e.TaxId });
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryCode });

        entity.HasOne(e => e.FiscalProfile)
        .WithOne(p => p.Beneficiary)
        .HasForeignKey<BeneficiaryTaxAndFiscalProfile>(p => p.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.CommercialTerm)
        .WithOne(c => c.Beneficiary)
        .HasForeignKey<BeneficiaryCommercialTerm>(c => c.BeneficiaryId)
        .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.InvoiceEmails).HasMaxLength(500);
            entity.Property(e => e.PaymentEmails).HasMaxLength(500);
    }
}

internal sealed class BeneficiaryTaxAndFiscalProfileConfiguration : IEntityTypeConfiguration<BeneficiaryTaxAndFiscalProfile>
{
    public void Configure(EntityTypeBuilder<BeneficiaryTaxAndFiscalProfile> entity)
    {
        entity.ToTable("BeneficiaryTaxAndFiscalProfiles", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FiscalRegimeSat).HasMaxLength(10);
        entity.Property(e => e.CfdiUsageDefault).HasMaxLength(10);
        entity.Property(e => e.PostalCode).HasMaxLength(10);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Municipality).HasMaxLength(100);
        entity.Property(e => e.Neighborhood).HasMaxLength(150);
        entity.Property(e => e.Street).HasMaxLength(200);
        entity.Property(e => e.ExternalNumber).HasMaxLength(30);
        entity.Property(e => e.InternalNumber).HasMaxLength(30);
        entity.Property(e => e.TaxValidationStatus).HasMaxLength(30);
        entity.Property(e => e.ConstanciaSatUuid).HasMaxLength(50);
    }
}

internal sealed class BeneficiaryCommercialTermConfiguration : IEntityTypeConfiguration<BeneficiaryCommercialTerm>
{
    public void Configure(EntityTypeBuilder<BeneficiaryCommercialTerm> entity)
    {
        entity.ToTable("BeneficiaryCommercialTerms", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreditLimitAmount).HasPrecision(18, 2);
        entity.Property(e => e.DiscountRatePercent).HasPrecision(6, 2);
        entity.Property(e => e.PaymentMethodDefault).HasMaxLength(10);
        entity.Property(e => e.CurrencyDefault).HasMaxLength(10);
        entity.Property(e => e.OperationType).HasMaxLength(50);
        entity.Property(e => e.SupplierCategory).HasMaxLength(50);
        entity.Property(e => e.AccountingAccountVendor).HasMaxLength(50);
        entity.Property(e => e.AccountingAccountCustomer).HasMaxLength(50);
    }
}
