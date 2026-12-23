using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripSettlementConfiguration : IEntityTypeConfiguration<TripSettlement>
{
    public void Configure(EntityTypeBuilder<TripSettlement> entity)
    {
        entity.ToTable("TripSettlements", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(50).IsRequired();


        entity.HasOne(e => e.FuelSummary)
        .WithOne()
        .HasForeignKey<TripSettlementFuelSummary>(f => f.TripSettlementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Expenses)
        .WithOne()
        .HasForeignKey(exp => exp.TripSettlementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Advances)
        .WithOne()
        .HasForeignKey(adv => adv.TripSettlementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TripSettlementFuelSummaryConfiguration : IEntityTypeConfiguration<TripSettlementFuelSummary>
{
    public void Configure(EntityTypeBuilder<TripSettlementFuelSummary> entity)
    {
        entity.ToTable("TripSettlementFuelSummaries", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AuditStatus).HasMaxLength(50).IsRequired();
    }
}

internal sealed class TripSettlementExpenseConfiguration : IEntityTypeConfiguration<TripSettlementExpense>
{
    public void Configure(EntityTypeBuilder<TripSettlementExpense> entity)
    {
        entity.ToTable("TripSettlementExpenses", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VoucherOrTicketNumber).HasMaxLength(100);
        entity.Property(e => e.ElectronicTagOrUuid).HasMaxLength(100);
    }
}

internal sealed class TripSettlementAdvanceConfiguration : IEntityTypeConfiguration<TripSettlementAdvance>
{
    public void Configure(EntityTypeBuilder<TripSettlementAdvance> entity)
    {
        entity.ToTable("TripSettlementAdvances", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PaymentMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
    }
}

internal sealed class FuelLoadConfiguration : IEntityTypeConfiguration<FuelLoad>
{
    public void Configure(EntityTypeBuilder<FuelLoad> entity)
    {
        entity.ToTable("FuelLoads", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.StationName).HasMaxLength(150);
        entity.Property(e => e.StationCity).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(50).IsRequired();


        entity.HasOne(e => e.Voucher)
        .WithOne()
        .HasForeignKey<SettlementFuelVoucher>(v => v.FuelLoadId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SettlementFuelVoucherConfiguration : IEntityTypeConfiguration<SettlementFuelVoucher>
{
    public void Configure(EntityTypeBuilder<SettlementFuelVoucher> entity)
    {
        entity.ToTable("SettlementFuelVouchers", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
    }
}

internal sealed class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> entity)
    {
        entity.ToTable("BankAccounts", "Treasury");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.BankName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Clabe).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Alias).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AccountType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);

        entity.HasOne(e => e.Accounting)
        .WithOne()
        .HasForeignKey<BankAccountAccounting>(a => a.BankAccountId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Movements)
        .WithOne()
        .HasForeignKey(m => m.BankAccountId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class BankAccountAccountingConfiguration : IEntityTypeConfiguration<BankAccountAccounting>
{
    public void Configure(EntityTypeBuilder<BankAccountAccounting> entity)
    {
        entity.ToTable("BankAccountAccountings", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FormatCheckNumber).HasMaxLength(50);
    }
}

internal sealed class BankMovementConfiguration : IEntityTypeConfiguration<BankMovement>
{
    public void Configure(EntityTypeBuilder<BankMovement> entity)
    {
        entity.ToTable("BankMovements", "Treasury");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ReferenceNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.BeneficiaryOrClientName).HasMaxLength(200);
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(13);

        entity.HasOne(e => e.Reconciliation)
        .WithOne()
        .HasForeignKey<BankMovementReconciliation>(r => r.BankMovementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class BankMovementReconciliationConfiguration : IEntityTypeConfiguration<BankMovementReconciliation>
{
    public void Configure(EntityTypeBuilder<BankMovementReconciliation> entity)
    {
        entity.ToTable("BankMovementReconciliations", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankStatementFolio).HasMaxLength(50);
        entity.Property(e => e.ReconciledBy).HasMaxLength(100);
        entity.Property(e => e.ReconciliationNotes).HasMaxLength(500);
    }
}

internal sealed class PaymentComplementConfiguration : IEntityTypeConfiguration<PaymentComplement>
{
    public void Configure(EntityTypeBuilder<PaymentComplement> entity)
    {
        entity.ToTable("PaymentComplements", "Treasury");
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PaymentForm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TotalAmountPaid).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ClientRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.ClientBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ClientTaxRegime).HasMaxLength(10);
        entity.Property(e => e.ClientPostalCode).HasMaxLength(10);

        entity.HasOne(e => e.Stamp)
        .WithOne()
        .HasForeignKey<PaymentComplementStamp>(s => s.PaymentComplementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.RelatedDocuments)
        .WithOne()
        .HasForeignKey(d => d.PaymentComplementId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PaymentComplementStampConfiguration : IEntityTypeConfiguration<PaymentComplementStamp>
{
    public void Configure(EntityTypeBuilder<PaymentComplementStamp> entity)
    {
        entity.ToTable("PaymentComplementStamps", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SatUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatCertificateNumber).HasMaxLength(50);
        entity.Property(e => e.PacProvider).HasMaxLength(100);
    }
}

internal sealed class PaymentComplementItemConfiguration : IEntityTypeConfiguration<PaymentComplementItem>
{
    public void Configure(EntityTypeBuilder<PaymentComplementItem> entity)
    {
        entity.ToTable("PaymentComplementItems", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RelatedInvoiceUuid).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RelatedInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PreviousBalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaidAmount).HasPrecision(18, 2);
    }
}

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> entity)
    {
        entity.ToTable("Customers", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.TradeName).HasMaxLength(250);
        entity.Property(e => e.ContactEmail).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.CustomerType).HasMaxLength(50);


        entity.HasOne(e => e.CreditProfile)
        .WithOne(c => c.Customer)
        .HasForeignKey<CustomerCreditProfile>(c => c.CustomerId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.TaxProfile)
        .WithOne(t => t.Customer)
        .HasForeignKey<CustomerTaxProfile>(t => t.CustomerId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.PaymentApplications)
        .WithOne(p => p.Customer)
        .HasForeignKey(p => p.CustomerId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CustomerCreditProfileConfiguration : IEntityTypeConfiguration<CustomerCreditProfile>
{
    public void Configure(EntityTypeBuilder<CustomerCreditProfile> entity)
    {
        entity.ToTable("CustomerCreditProfiles", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreditLimit).HasPrecision(18, 2);
        entity.Property(e => e.CurrentBalance).HasPrecision(18, 2);
        entity.Property(e => e.CreditBlockReason).HasMaxLength(250);
        entity.Property(e => e.Notes).HasMaxLength(500);
    }
}

internal sealed class CustomerTaxProfileConfiguration : IEntityTypeConfiguration<CustomerTaxProfile>
{
    public void Configure(EntityTypeBuilder<CustomerTaxProfile> entity)
    {
        entity.ToTable("CustomerTaxProfiles", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.FiscalRegime).HasMaxLength(10);
        entity.Property(e => e.FiscalPostalCode).HasMaxLength(10);
        entity.Property(e => e.DefaultCfdiUsage).HasMaxLength(10);
        entity.Property(e => e.StreetAddress).HasMaxLength(250);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Country).HasMaxLength(10);
    }
}
