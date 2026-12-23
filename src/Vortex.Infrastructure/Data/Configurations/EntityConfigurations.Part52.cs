using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollConceptLayoutItemConfiguration : IEntityTypeConfiguration<PayrollConceptLayoutItem>
{
    public void Configure(EntityTypeBuilder<PayrollConceptLayoutItem> entity)
    {
        entity.ToTable("PayrollConceptLayoutItems", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(150);
        entity.Property(e => e.ConceptCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(80);
        entity.Property(e => e.ConceptType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.HoursOrDays).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Reference).HasMaxLength(100);
        entity.Property(e => e.ErrorMessage).HasMaxLength(300);

        entity.HasIndex(e => new { e.CompanyId, e.BatchId, e.RowNumber });
    }
}

internal sealed class NonFiscalPayrollTreasuryDisbursementConfiguration : IEntityTypeConfiguration<NonFiscalPayrollTreasuryDisbursement>
{
    public void Configure(EntityTypeBuilder<NonFiscalPayrollTreasuryDisbursement> entity)
    {
        entity.ToTable("NonFiscalPayrollTreasuryDisbursements", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PeriodCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.BankAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DisbursementStatus).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DisbursedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class NonFiscalPayrollAccountPayableConfiguration : IEntityTypeConfiguration<NonFiscalPayrollAccountPayable>
{
    public void Configure(EntityTypeBuilder<NonFiscalPayrollAccountPayable> entity)
    {
        entity.ToTable("NonFiscalPayrollAccountsPayable", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PeriodCode).HasMaxLength(40);
        entity.Property(e => e.BeneficiaryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.HmacSignature).HasMaxLength(64);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class PayrollIncidentsAuditLogConfiguration : IEntityTypeConfiguration<PayrollIncidentsAuditLog>
{
    public void Configure(EntityTypeBuilder<PayrollIncidentsAuditLog> entity)
    {
        entity.ToTable("PayrollIncidentsAuditLogs", "PayrollIncidents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.IpAddress).HasMaxLength(45).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HmacSignature).HasMaxLength(64);

        entity.HasIndex(e => new { e.CompanyId, e.ActionType, e.AuditTimestampUtc });
    }
}

internal sealed class EmployeeTerminationCauseConfiguration : IEntityTypeConfiguration<EmployeeTerminationCause>
{
    public void Configure(EntityTypeBuilder<EmployeeTerminationCause> entity)
    {
        entity.ToTable("EmployeeTerminationCauses", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LegalBasisLft).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class EmployeeTerminationRequestConfiguration : IEntityTypeConfiguration<EmployeeTerminationRequest>
{
    public void Configure(EntityTypeBuilder<EmployeeTerminationRequest> entity)
    {
        entity.ToTable("EmployeeTerminationRequests", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(100);
        entity.Property(e => e.PositionTitle).HasMaxLength(100);
        entity.Property(e => e.TerminationCauseName).HasMaxLength(150);
        entity.Property(e => e.ResignationLetterProof).HasMaxLength(255);
        entity.Property(e => e.AssetsChecklistNotes).HasMaxLength(500);
        entity.Property(e => e.SupervisorApprovalStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SupervisorApprovedBy).HasMaxLength(100);
        entity.Property(e => e.HrApprovalStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.HrApprovedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class PayrollEmployeeSeveranceSettlementConfiguration : IEntityTypeConfiguration<PayrollEmployeeSeveranceSettlement>
{
    public void Configure(EntityTypeBuilder<PayrollEmployeeSeveranceSettlement> entity)
    {
        entity.ToTable("EmployeeSeveranceSettlements", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(100);
        entity.Property(e => e.PositionTitle).HasMaxLength(100);
        entity.Property(e => e.TerminationCauseName).HasMaxLength(150);
        entity.Property(e => e.DailySalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IntegratedDailySalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.MonthlySalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ConstitutionalIndemnityAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TwentyDaysPerYearAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SeniorityPremiumAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalGrossPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExemptPerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxablePerceptions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IsrOrdinaryRetained).HasColumnType("decimal(18,2)");
        entity.Property(e => e.IsrSeveranceRetained).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalDeductions).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetFiscalPayable).HasColumnType("decimal(18,2)");
        entity.Property(e => e.NetNonFiscalPayable).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalNetPayable).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.PacProvider).HasMaxLength(50);
        entity.Property(e => e.HmacAuthorizationToken).HasMaxLength(64);
        entity.Property(e => e.LaborConciliationRatificationFolio).HasMaxLength(60);
        entity.Property(e => e.SettlementStatus).HasMaxLength(30).IsRequired();

        entity.HasMany(e => e.ConceptItems)
        .WithOne()
        .HasForeignKey(ci => ci.SeveranceSettlementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class SeveranceSettlementConceptItemConfiguration : IEntityTypeConfiguration<SeveranceSettlementConceptItem>
{
    public void Configure(EntityTypeBuilder<SeveranceSettlementConceptItem> entity)
    {
        entity.ToTable("SeveranceSettlementConceptItems", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SatConceptCode).HasMaxLength(30);
        entity.Property(e => e.ConceptType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxableAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExemptAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Notes).HasMaxLength(300);

        entity.HasIndex(e => new { e.CompanyId, e.SeveranceSettlementId, e.ConceptCode });
    }
}

internal sealed class SeveranceTreasuryDisbursementConfiguration : IEntityTypeConfiguration<SeveranceTreasuryDisbursement>
{
    public void Configure(EntityTypeBuilder<SeveranceTreasuryDisbursement> entity)
    {
        entity.ToTable("SeveranceTreasuryDisbursements", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DisbursementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SettlementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AmountDisbursed).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DisbursementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankAccountSource).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeDestinationClabe).HasMaxLength(25).IsRequired();
        entity.Property(e => e.SpeiTrackingKey).HasMaxLength(60);
        entity.Property(e => e.DisbursedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.DisbursementFolio }).IsUnique();
    }
}

internal sealed class SeveranceEmployerObligationItemConfiguration : IEntityTypeConfiguration<SeveranceEmployerObligationItem>
{
    public void Configure(EntityTypeBuilder<SeveranceEmployerObligationItem> entity)
    {
        entity.ToTable("SeveranceEmployerObligationItems", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ObligationCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ObligationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BaseAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ContributionPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SeveranceSettlementId, e.ObligationCode });
    }
}

internal sealed class SeveranceAuditLogConfiguration : IEntityTypeConfiguration<SeveranceAuditLog>
{
    public void Configure(EntityTypeBuilder<SeveranceAuditLog> entity)
    {
        entity.ToTable("SeveranceAuditLogs", "PayrollSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Action).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SecurityHash).HasMaxLength(64).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.Action, e.CreatedAtUtc });
    }
}

internal sealed class CafeteriaMenuItemConfiguration : IEntityTypeConfiguration<CafeteriaMenuItem>
{
    public void Configure(EntityTypeBuilder<CafeteriaMenuItem> entity)
    {
        entity.ToTable("CafeteriaMenuItems", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Category).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BasePrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EmployerSubsidyPercentage).HasColumnType("decimal(8,4)");
        entity.Property(e => e.EmployeePrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.ItemCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Category, e.Status });
    }
}

internal sealed class CafeteriaMealTicketConfiguration : IEntityTypeConfiguration<CafeteriaMealTicket>
{
    public void Configure(EntityTypeBuilder<CafeteriaMealTicket> entity)
    {
        entity.ToTable("CafeteriaMealTickets", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TicketFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TicketToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.QrSecurityToken).HasMaxLength(200);
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200);
        entity.Property(e => e.EmployeePosition).HasMaxLength(100);
        entity.Property(e => e.ExternalGuestName).HasMaxLength(200);
        entity.Property(e => e.ExternalAuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.MenuItemName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CompanySubsidyAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EmployeePayrollDeductionAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DiningHallLocation).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.TicketFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TicketToken }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.Status });
    }
}
