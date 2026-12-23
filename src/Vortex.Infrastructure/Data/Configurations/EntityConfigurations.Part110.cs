using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class MasterSettlementV2RecordConfiguration : IEntityTypeConfiguration<MasterSettlementV2Record>
{
    public void Configure(EntityTypeBuilder<MasterSettlementV2Record> entity)
    {
        entity.ToTable("MasterSettlementV2Records", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).IsRequired().HasMaxLength(50);
        entity.Property(e => e.SettlementToken).IsRequired().HasMaxLength(100);
        entity.Property(e => e.TripSalary1).HasPrecision(18, 2);
        entity.Property(e => e.GrossSalary1).HasPrecision(18, 2);
        entity.Property(e => e.Advances1).HasPrecision(18, 2);
        entity.Property(e => e.Expenses1).HasPrecision(18, 2);
        entity.Property(e => e.Deductions1).HasPrecision(18, 2);
        entity.Property(e => e.OtherIncome1).HasPrecision(18, 2);
        entity.Property(e => e.NetTotal1).HasPrecision(18, 2);
        entity.Property(e => e.NetFiscal1).HasPrecision(18, 2);
        entity.Property(e => e.NetNoFiscal1).HasPrecision(18, 2);
        entity.Property(e => e.TripSalary2).HasPrecision(18, 2);
        entity.Property(e => e.GrossSalary2).HasPrecision(18, 2);
        entity.Property(e => e.Advances2).HasPrecision(18, 2);
        entity.Property(e => e.Expenses2).HasPrecision(18, 2);
        entity.Property(e => e.Deductions2).HasPrecision(18, 2);
        entity.Property(e => e.OtherIncome2).HasPrecision(18, 2);
        entity.Property(e => e.NetTotal2).HasPrecision(18, 2);
        entity.Property(e => e.OdometerStart).HasPrecision(18, 2);
        entity.Property(e => e.OdometerEnd).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio });
        entity.HasIndex(e => new { e.CompanyId, e.Operator1Id });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MasterSettlementV2DeductionLineConfiguration : IEntityTypeConfiguration<MasterSettlementV2DeductionLine>
{
    public void Configure(EntityTypeBuilder<MasterSettlementV2DeductionLine> entity)
    {
        entity.ToTable("MasterSettlementV2DeductionLines", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.HasIndex(e => new { e.CompanyId, e.MasterSettlementV2RecordId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PartnerSettlementExpenseConceptConfiguration : IEntityTypeConfiguration<PartnerSettlementExpenseConcept>
{
    public void Configure(EntityTypeBuilder<PartnerSettlementExpenseConcept> entity)
    {
        entity.ToTable("PartnerSettlementExpenseConcepts", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptName).IsRequired().HasMaxLength(150);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptName });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MassSettlementTripAuditLogConfiguration : IEntityTypeConfiguration<MassSettlementTripAuditLog>
{
    public void Configure(EntityTypeBuilder<MassSettlementTripAuditLog> entity)
    {
        entity.ToTable("MassSettlementTripAuditLogs", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Action).IsRequired().HasMaxLength(50);
        entity.Property(e => e.ActionUser).IsRequired().HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripAssignmentId });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SettlementCompanyPeriodRecordConfiguration : IEntityTypeConfiguration<SettlementCompanyPeriodRecord>
{
    public void Configure(EntityTypeBuilder<SettlementCompanyPeriodRecord> entity)
    {
        entity.ToTable("SettlementCompanyPeriodRecords", "Settlements");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PeriodTypeName).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber });
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
