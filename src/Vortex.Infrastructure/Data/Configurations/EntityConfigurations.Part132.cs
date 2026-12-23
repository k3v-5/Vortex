using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class YardOriginDestinationLegacyRecordConfiguration : IEntityTypeConfiguration<YardOriginDestinationLegacyRecord>
{
    public void Configure(EntityTypeBuilder<YardOriginDestinationLegacyRecord> entity)
    {
        entity.ToTable("YardOriginDestinationLegacies", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CountryName).HasMaxLength(150);
        entity.Property(e => e.StateName).HasMaxLength(150);
        entity.Property(e => e.MunicipalityName).HasMaxLength(150);
        entity.Property(e => e.Latitude).HasPrecision(12, 7);
        entity.Property(e => e.Longitude).HasPrecision(12, 7);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PostalCode });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AgreementUnitCategoryPayLegacyRecordConfiguration : IEntityTypeConfiguration<AgreementUnitCategoryPayLegacyRecord>
{
    public void Configure(EntityTypeBuilder<AgreementUnitCategoryPayLegacyRecord> entity)
    {
        entity.ToTable("AgreementUnitCategoryPayLegacies", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementName).HasMaxLength(500);
        entity.Property(e => e.UnitCategoryName).HasMaxLength(200);
        entity.Property(e => e.OperatorPay).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(20);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.Reembark1OperatorPay).HasPrecision(18, 2);
        entity.Property(e => e.Reembark2OperatorPay).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SalesAgreementId, e.UnitCategoryId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SavingsLoanManualPaymentLegacyRecordConfiguration : IEntityTypeConfiguration<SavingsLoanManualPaymentLegacyRecord>
{
    public void Configure(EntityTypeBuilder<SavingsLoanManualPaymentLegacyRecord> entity)
    {
        entity.ToTable("SavingsLoanManualPaymentLegacies", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PrincipalAmount).HasPrecision(18, 2);
        entity.Property(e => e.InterestAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.PaymentModule).HasMaxLength(30);
        entity.Property(e => e.DepositAccount).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.LoanId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SupplierPaymentLayoutRefLegacyRecordConfiguration : IEntityTypeConfiguration<SupplierPaymentLayoutRefLegacyRecord>
{
    public void Configure(EntityTypeBuilder<SupplierPaymentLayoutRefLegacyRecord> entity)
    {
        entity.ToTable("SupplierPaymentLayoutRefLegacies", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OwnAccountCurrency).HasMaxLength(20);
        entity.Property(e => e.SupplierBankAccount).HasMaxLength(100);
        entity.Property(e => e.PayableCurrency).HasMaxLength(20);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.PaymentReference).HasMaxLength(100);
        entity.Property(e => e.PolicyNumber).HasMaxLength(100);
        entity.Property(e => e.DepositAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.AllowedMargin).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.BankAccountId, e.SupplierId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
