using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VendorInvoiceAddendaConfiguration : IEntityTypeConfiguration<VendorInvoiceAddenda>
{
    public void Configure(EntityTypeBuilder<VendorInvoiceAddenda> entity)
    {
        entity.ToTable("VendorInvoiceAddendas", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AddendaFormat).HasMaxLength(50);
        entity.Property(e => e.FieldKey).HasMaxLength(80).IsRequired();
        entity.Property(e => e.FieldValue).HasMaxLength(500);
        entity.Property(e => e.DataType).HasMaxLength(30);
    }
}

internal sealed class VendorCarrierComplementConfiguration : IEntityTypeConfiguration<VendorCarrierComplement>
{
    public void Configure(EntityTypeBuilder<VendorCarrierComplement> entity)
    {
        entity.ToTable("VendorCarrierComplements", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CarrierPermitNumberSct).HasMaxLength(50);
        entity.Property(e => e.VehicleTractorPlate).HasMaxLength(20);
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150);
        entity.Property(e => e.OriginLocationAddress).HasMaxLength(250);
        entity.Property(e => e.DestinationLocationAddress).HasMaxLength(250);
        entity.Property(e => e.SecuritySealNumber).HasMaxLength(50);

        entity.Property(e => e.TotalDistanceKm).HasColumnType("decimal(10,2)");
        entity.Property(e => e.TotalWeightTons).HasColumnType("decimal(10,3)");
    }
}

internal sealed class VendorInvoiceCancellationLogConfiguration : IEntityTypeConfiguration<VendorInvoiceCancellationLog>
{
    public void Configure(EntityTypeBuilder<VendorInvoiceCancellationLog> entity)
    {
        entity.ToTable("VendorInvoiceCancellationLogs", "Purchasing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatCancellationReasonCode).HasMaxLength(10);
        entity.Property(e => e.ReplacementFiscalUuid).HasMaxLength(50);
        entity.Property(e => e.RequestedByUsername).HasMaxLength(100);
        entity.Property(e => e.CancellationReceiptXmlSnippet).HasColumnType("text");
    }
}

internal sealed class BankInternalTransferConfiguration : IEntityTypeConfiguration<BankInternalTransfer>
{
    public void Configure(EntityTypeBuilder<BankInternalTransfer> entity)
    {
        entity.ToTable("BankInternalTransfers", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransferFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SourceAccountNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SourceBankName).HasMaxLength(100);
        entity.Property(e => e.DestinationAccountNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DestinationBankName).HasMaxLength(100);
        entity.Property(e => e.TransferAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DestinationCreditedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.SpeiTrackingKey).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class BankElectronicStatementBatchConfiguration : IEntityTypeConfiguration<BankElectronicStatementBatch>
{
    public void Configure(EntityTypeBuilder<BankElectronicStatementBatch> entity)
    {
        entity.ToTable("BankElectronicStatementBatches", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankAccountAlias).HasMaxLength(100);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.AccountNumber).HasMaxLength(30);
        entity.Property(e => e.StatementOpeningBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDebitsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalCreditsAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.StatementClosingBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class BankBeneficiaryAccountConfiguration : IEntityTypeConfiguration<BankBeneficiaryAccount>
{
    public void Configure(EntityTypeBuilder<BankBeneficiaryAccount> entity)
    {
        entity.ToTable("BankBeneficiaryAccounts", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.InstitutionCodeSat).HasMaxLength(10);
        entity.Property(e => e.InstitutionName).HasMaxLength(100);
        entity.Property(e => e.AccountNumber).HasMaxLength(30);
        entity.Property(e => e.Clabe18Digits).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10);
    }
}

internal sealed class BankDisbursementLayoutConfiguration : IEntityTypeConfiguration<BankDisbursementLayout>
{
    public void Configure(EntityTypeBuilder<BankDisbursementLayout> entity)
    {
        entity.ToTable("BankDisbursementLayouts", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LayoutFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceAccountNumber).HasMaxLength(30);
        entity.Property(e => e.BankFormatCode).HasMaxLength(50);
        entity.Property(e => e.TargetPurpose).HasMaxLength(50);
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.GeneratedFilePayload).HasColumnType("text");
        entity.Property(e => e.Status).HasMaxLength(30);
    }
}

internal sealed class BankConciliationAuditRecordConfiguration : IEntityTypeConfiguration<BankConciliationAuditRecord>
{
    public void Configure(EntityTypeBuilder<BankConciliationAuditRecord> entity)
    {
        entity.ToTable("BankConciliationAuditRecords", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConciliationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankAccountAlias).HasMaxLength(100);
        entity.Property(e => e.PeriodCode).HasMaxLength(20);
        entity.Property(e => e.StatementClosingBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BookClosingBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DepositsInTransit).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OutstandingChecksInTransit).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AdjustedStatementBalance).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VarianceAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(100);
        entity.Property(e => e.ClosedByUsername).HasMaxLength(100);
    }
}

internal sealed class FuelVoucherConfiguration : IEntityTypeConfiguration<FuelVoucher>
{
    public void Configure(EntityTypeBuilder<FuelVoucher> entity)
    {
        entity.ToTable("FuelVouchers", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.TractorPlate).HasMaxLength(20);
        entity.Property(e => e.DriverFullName).HasMaxLength(150);
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50);
        entity.Property(e => e.FuelStationName).HasMaxLength(150);
        entity.Property(e => e.AuthorizedLiters).HasColumnType("decimal(18,2)");
        entity.Property(e => e.MaxAllowedAmountMxn).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedPricePerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExpectedKmPerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.QrCodeVerificationPayload).HasMaxLength(500);
        entity.HasOne(e => e.Dispensation)
        .WithOne()
        .HasForeignKey<FuelDispensation>(d => d.FuelVoucherId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class FuelDispensationConfiguration : IEntityTypeConfiguration<FuelDispensation>
{
    public void Configure(EntityTypeBuilder<FuelDispensation> entity)
    {
        entity.ToTable("FuelDispensations", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DispensationTicketFolio).HasMaxLength(50);
        entity.Property(e => e.DispensedLiters).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PricePerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmountMxn).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CalculatedKmPerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.ReconciledInvoiceFolio).HasMaxLength(50);
    }
}

internal sealed class FuelVoucherAuditLogConfiguration : IEntityTypeConfiguration<FuelVoucherAuditLog>
{
    public void Configure(EntityTypeBuilder<FuelVoucherAuditLog> entity)
    {
        entity.ToTable("FuelVoucherAuditLogs", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50);
        entity.Property(e => e.EventType).HasMaxLength(50);
        entity.Property(e => e.PerformedByUsername).HasMaxLength(100);
    }
}

internal sealed class ExternalFuelCardTransactionConfiguration : IEntityTypeConfiguration<ExternalFuelCardTransaction>
{
    public void Configure(EntityTypeBuilder<ExternalFuelCardTransaction> entity)
    {
        entity.ToTable("ExternalFuelCardTransactions", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProviderCardType).HasMaxLength(50);
        entity.Property(e => e.CardNumberMasked).HasMaxLength(30);
        entity.Property(e => e.AuthorizationNumber).HasMaxLength(50);
        entity.Property(e => e.TransactionExternalId).HasMaxLength(100);
        entity.Property(e => e.MerchantEstablishmentName).HasMaxLength(150);
        entity.Property(e => e.LitersPurchased).HasColumnType("decimal(18,2)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmountChargedMxn).HasColumnType("decimal(18,2)");
    }
}

internal sealed class FuelEcmPerformanceAuditConfiguration : IEntityTypeConfiguration<FuelEcmPerformanceAudit>
{
    public void Configure(EntityTypeBuilder<FuelEcmPerformanceAudit> entity)
    {
        entity.ToTable("FuelEcmPerformanceAudits", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150);
        entity.Property(e => e.RouteTargetKmPerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EcmMeasuredKmPerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PumpDispensedKmPerLiter).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VariancePercentage).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FuelTheftSuspectedLiters).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AnomalyClassification).HasMaxLength(50);
        entity.Property(e => e.InvestigatedByUsername).HasMaxLength(100);
    }
}

internal sealed class FuelTerminalPricingConfiguration : IEntityTypeConfiguration<FuelTerminalPricing>
{
    public void Configure(EntityTypeBuilder<FuelTerminalPricing> entity)
    {
        entity.ToTable("FuelTerminalPricings", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TerminalZoneCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TerminalZoneName).HasMaxLength(150);
        entity.Property(e => e.FuelBrand).HasMaxLength(50);
        entity.Property(e => e.BasePricePerLiterExTax).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IepsFiscalRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.IvaTaxRate).HasColumnType("decimal(18,4)");
        entity.Property(e => e.FinalPumpPriceWithTax).HasColumnType("decimal(18,2)");
    }
}

internal sealed class TireAxleSchemePositionConfiguration : IEntityTypeConfiguration<TireAxleSchemePosition>
{
    public void Configure(EntityTypeBuilder<TireAxleSchemePosition> entity)
    {
        entity.ToTable("TireAxleSchemePositions", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VehicleConfiguration).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PositionCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PositionName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AxleFunction).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Side).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DualPlacement).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VehicleConfiguration, e.PositionCode }).IsUnique();
    }
}

internal sealed class TireModelDesignConfiguration : IEntityTypeConfiguration<TireModelDesign>
{
    public void Configure(EntityTypeBuilder<TireModelDesign> entity)
    {
        entity.ToTable("TireModelDesigns", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BrandName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ModelCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ModelName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.SizeSpecification).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TireTypeCategory).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatingApplication).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginalTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.RecommendedInflationPsi).HasPrecision(18, 2);
        entity.Property(e => e.SpeedRating).HasMaxLength(10);
        entity.HasIndex(e => new { e.CompanyId, e.BrandName, e.ModelCode }).IsUnique();
    }
}

internal sealed class TireTechnicalSpecificationConfiguration : IEntityTypeConfiguration<TireTechnicalSpecification>
{
    public void Configure(EntityTypeBuilder<TireTechnicalSpecification> entity)
    {
        entity.ToTable("TireTechnicalSpecifications", "Tires");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(80);
        entity.Property(e => e.DotCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Size).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RimType).HasMaxLength(40);
        entity.Property(e => e.PurchaseCost).HasPrecision(18, 2);
        entity.Property(e => e.ConditionStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InitialTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CurrentTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CostPerKm).HasPrecision(18, 4);
        entity.Property(e => e.CurrentUnitPlate).HasMaxLength(30);
        entity.Property(e => e.CurrentPositionCode).HasMaxLength(30);
        entity.Property(e => e.SelloDigitalSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.TireCode }).IsUnique();
    }
}
