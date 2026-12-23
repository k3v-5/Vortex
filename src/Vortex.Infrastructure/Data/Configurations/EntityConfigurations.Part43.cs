using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class RouteExpenseReimbursementConfiguration : IEntityTypeConfiguration<RouteExpenseReimbursement>
{
    public void Configure(EntityTypeBuilder<RouteExpenseReimbursement> entity)
    {
        entity.ToTable("RouteExpenseReimbursements", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperatorRfc).HasMaxLength(20);
        entity.Property(e => e.WaybillFolio).HasMaxLength(50);
        entity.Property(e => e.UnitCode).HasMaxLength(50);
        entity.Property(e => e.ReimbursementCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.InvoiceFolioOrReceiptNumber).HasMaxLength(100);
        entity.Property(e => e.FiscalUuid).HasMaxLength(64);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.SupplierRfc).HasMaxLength(20);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReviewComments).HasMaxLength(500);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
    }
}

internal sealed class DepositReturnRecordConfiguration : IEntityTypeConfiguration<DepositReturnRecord>
{
    public void Configure(EntityTypeBuilder<DepositReturnRecord> entity)
    {
        entity.ToTable("DepositReturnRecords", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ReturnReason).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReturnMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.DestinationBankName).HasMaxLength(100);
        entity.Property(e => e.DestinationClabe).HasMaxLength(30);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OriginalDepositId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class AdditionalViaticoDepositConfiguration : IEntityTypeConfiguration<AdditionalViaticoDeposit>
{
    public void Configure(EntityTypeBuilder<AdditionalViaticoDeposit> entity)
    {
        entity.ToTable("AdditionalViaticoDeposits", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WaybillNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ContingencyReason).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Justification).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class PettyCashTreasuryDisbursementConfiguration : IEntityTypeConfiguration<PettyCashTreasuryDisbursement>
{
    public void Configure(EntityTypeBuilder<PettyCashTreasuryDisbursement> entity)
    {
        entity.ToTable("PettyCashTreasuryDisbursements", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PettyCashBoxName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CustodianName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BankAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankLayoutFormat).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankLayoutToken).HasMaxLength(100);
        entity.Property(e => e.RequestToken).HasMaxLength(100);
        entity.Property(e => e.LayoutGeneratedBy).HasMaxLength(100);
        entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispersedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashBoxId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class BankDepositAgreementConfiguration : IEntityTypeConfiguration<BankDepositAgreement>
{
    public void Configure(EntityTypeBuilder<BankDepositAgreement> entity)
    {
        entity.ToTable("BankDepositAgreements", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BankCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AgreementNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispersalAccount).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispersalClabe).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SupportedServiceType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BankCode });
    }
}

internal sealed class DirectDepositAuditLogConfiguration : IEntityTypeConfiguration<DirectDepositAuditLog>
{
    public void Configure(EntityTypeBuilder<DirectDepositAuditLog> entity)
    {
        entity.ToTable("DirectDepositAuditLogs", "DirectDepositReimbursement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PerformedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SecurityVerificationDigest).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityId });
        entity.HasIndex(e => new { e.CompanyId, e.ActionType });
        entity.HasIndex(e => new { e.CompanyId, e.EventTimestampUtc });
    }
}

internal sealed class ElectronicFuelCardConfiguration : IEntityTypeConfiguration<ElectronicFuelCard>
{
    public void Configure(EntityTypeBuilder<ElectronicFuelCard> entity)
    {
        entity.ToTable("ElectronicFuelCards", "FuelCardsAndVouchers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CardNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CardProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CardAlias).HasMaxLength(100);
        entity.Property(e => e.AssignedOperatorName).HasMaxLength(150);
        entity.Property(e => e.AssignedUnitCode).HasMaxLength(50);
        entity.Property(e => e.DedicatedAccountName).HasMaxLength(100);
        entity.Property(e => e.CardStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreditLimit).HasPrecision(18, 2);
        entity.Property(e => e.DailyLimit).HasPrecision(18, 2);
        entity.Property(e => e.BalanceAvailable).HasPrecision(18, 2);
        entity.Property(e => e.TokenId).HasMaxLength(128);
        entity.Property(e => e.CardNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CardNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CardStatus });
        entity.HasIndex(e => new { e.CompanyId, e.AssignedOperatorId });
        entity.HasIndex(e => new { e.CompanyId, e.AssignedUnitCode });
    }
}

internal sealed class ElectronicDieselVoucherConfiguration : IEntityTypeConfiguration<ElectronicDieselVoucher>
{
    public void Configure(EntityTypeBuilder<ElectronicDieselVoucher> entity)
    {
        entity.ToTable("ElectronicDieselVouchers", "FuelCardsAndVouchers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WaybillNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TractorUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReeferUnitCode).HasMaxLength(50);
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedLiters).HasPrecision(18, 2);
        entity.Property(e => e.DispatchedLiters).HasPrecision(18, 2);
        entity.Property(e => e.PricePerLiter).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.CurrentOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.PreviousOdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedYieldKmPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.StationOrVendorName).HasMaxLength(150);
        entity.Property(e => e.StationLocation).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizationToken).HasMaxLength(128);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.DispatchedBy).HasMaxLength(100);
        entity.Property(e => e.VoidReason).HasMaxLength(500);
        entity.Property(e => e.SecurityVerificationDigest).HasMaxLength(128).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId });
        entity.HasIndex(e => new { e.CompanyId, e.TractorUnitCode });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.VoucherDateUtc });
    }
}

internal sealed class FuelDispensationReconciliationConfiguration : IEntityTypeConfiguration<FuelDispensationReconciliation>
{
    public void Configure(EntityTypeBuilder<FuelDispensationReconciliation> entity)
    {
        entity.ToTable("FuelDispensationReconciliations", "FuelCardsAndVouchers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FuelInvoiceUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceSeriesAndFolio).HasMaxLength(50);
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoicedLiters).HasPrecision(18, 2);
        entity.Property(e => e.InvoicedUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.InvoicedTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VolumeVarianceLiters).HasPrecision(18, 2);
        entity.Property(e => e.AmountVariance).HasPrecision(18, 2);
        entity.Property(e => e.ReconciliationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DiscrepancyReason).HasMaxLength(500);
        entity.Property(e => e.ReconciledBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DieselFuelVoucherId });
        entity.HasIndex(e => new { e.CompanyId, e.FuelInvoiceUuid });
        entity.HasIndex(e => new { e.CompanyId, e.ReconciliationStatus });
    }
}

internal sealed class ManeuverYardVoucherConfiguration : IEntityTypeConfiguration<ManeuverYardVoucher>
{
    public void Configure(EntityTypeBuilder<ManeuverYardVoucher> entity)
    {
        entity.ToTable("ManeuverYardVouchers", "FuelCardsAndVouchers");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WaybillNumber).HasMaxLength(50);
        entity.Property(e => e.YardOrStationLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.CrewLeaderName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ManeuverCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.RateAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPayable).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
        entity.HasIndex(e => new { e.CompanyId, e.VoucherDateUtc });
    }
}
