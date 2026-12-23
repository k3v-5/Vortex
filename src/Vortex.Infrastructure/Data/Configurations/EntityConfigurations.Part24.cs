using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ToolEquipmentAssignmentItemConfiguration : IEntityTypeConfiguration<ToolEquipmentAssignmentItem>
{
    public void Configure(EntityTypeBuilder<ToolEquipmentAssignmentItem> entity)
    {
        entity.ToTable("ToolEquipmentAssignmentItems", "EmployeeToolEquipment");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.QuantityAssigned).HasPrecision(18, 2);
        entity.Property(e => e.QuantityReturned).HasPrecision(18, 2);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.PenaltyChargeAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasOne(e => e.ToolEquipmentItem)
        .WithMany(i => i.AssignmentItems)
        .HasForeignKey(e => e.ToolEquipmentItemId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId });
        entity.HasIndex(e => new { e.CompanyId, e.ToolEquipmentItemId });
    }
}

internal sealed class CustodyTransferHistoryConfiguration : IEntityTypeConfiguration<CustodyTransferHistory>
{
    public void Configure(EntityTypeBuilder<CustodyTransferHistory> entity)
    {
        entity.ToTable("CustodyTransferHistories", "EmployeeToolEquipment");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PreviousEmployeeName).HasMaxLength(150);
        entity.Property(e => e.NewEmployeeName).HasMaxLength(150);
        entity.Property(e => e.UnitEco).HasMaxLength(50);
        entity.Property(e => e.Reason).HasMaxLength(300).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.AssignmentId });
    }
}

internal sealed class VehicleAccessoryAuditRecordConfiguration : IEntityTypeConfiguration<VehicleAccessoryAuditRecord>
{
    public void Configure(EntityTypeBuilder<VehicleAccessoryAuditRecord> entity)
    {
        entity.ToTable("VehicleAccessoryAuditRecords", "EmployeeToolEquipment");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEco).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorFullName).HasMaxLength(150);
        entity.Property(e => e.InspectorFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TotalMissingCost).HasPrecision(18, 2);
        entity.Property(e => e.CalculatedPayrollDeduction).HasPrecision(18, 2);
        entity.Property(e => e.CorrectiveActionNotes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.AuditDate });
    }
}

internal sealed class VacationLeaveBalanceConfiguration : IEntityTypeConfiguration<VacationLeaveBalance>
{
    public void Configure(EntityTypeBuilder<VacationLeaveBalance> entity)
    {
        entity.ToTable("VacationLeaveBalances", "EmployeeVacations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100);
        entity.Property(e => e.DailySalary).HasPrecision(18, 2);
        entity.Property(e => e.VacationBonusRate).HasPrecision(5, 2);
        entity.Property(e => e.VacationBonusAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeNumber });
    }
}

internal sealed class VacationLeaveRequestConfiguration : IEntityTypeConfiguration<VacationLeaveRequest>
{
    public void Configure(EntityTypeBuilder<VacationLeaveRequest> entity)
    {
        entity.ToTable("VacationLeaveRequests", "EmployeeVacations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeePosition).HasMaxLength(100);
        entity.Property(e => e.ImmediateSupervisorName).HasMaxLength(150);
        entity.Property(e => e.HrApproverName).HasMaxLength(150);
        entity.Property(e => e.RejectionReason).HasMaxLength(300);
        entity.Property(e => e.VacationBonusPaymentAmount).HasPrecision(18, 2);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class VacationNonTakenSettlementConfiguration : IEntityTypeConfiguration<VacationNonTakenSettlement>
{
    public void Configure(EntityTypeBuilder<VacationNonTakenSettlement> entity)
    {
        entity.ToTable("VacationNonTakenSettlements", "EmployeeVacations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DailySalaryRate).HasPrecision(18, 2);
        entity.Property(e => e.TotalCompensationAmount).HasPrecision(18, 2);
        entity.Property(e => e.VacationBonusCompensationAmount).HasPrecision(18, 2);
        entity.Property(e => e.GrandTotalSettlement).HasPrecision(18, 2);
        entity.Property(e => e.Reason).HasMaxLength(250).IsRequired();
        entity.Property(e => e.PaymentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class WorkIncidentTypeConfiguration : IEntityTypeConfiguration<WorkIncidentType>
{
    public void Configure(EntityTypeBuilder<WorkIncidentType> entity)
    {
        entity.ToTable("WorkIncidentTypes", "EmployeeVacations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300);

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();

        entity.HasMany(e => e.Incidents)
        .WithOne(i => i.IncidentType)
        .HasForeignKey(i => i.IncidentTypeId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class EmployeeWorkIncidentConfiguration : IEntityTypeConfiguration<EmployeeWorkIncident>
{
    public void Configure(EntityTypeBuilder<EmployeeWorkIncident> entity)
    {
        entity.ToTable("EmployeeWorkIncidents", "EmployeeVacations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeePosition).HasMaxLength(100);
        entity.Property(e => e.IncidentTypeCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.IncidentTypeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SupervisorNotes).HasMaxLength(500);
        entity.Property(e => e.JustificationEvidenceUrl).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(150);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.IncidentDate });
    }
}

internal sealed class OfficialHolidayCalendarConfiguration : IEntityTypeConfiguration<OfficialHolidayCalendar>
{
    public void Configure(EntityTypeBuilder<OfficialHolidayCalendar> entity)
    {
        entity.ToTable("OfficialHolidayCalendars", "EmployeeVacations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.OvertimePremiumMultiplier).HasPrecision(5, 2);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.HolidayDate }).IsUnique();
    }
}

internal sealed class LoanAgreementTypeConfiguration : IEntityTypeConfiguration<LoanAgreementType>
{
    public void Configure(EntityTypeBuilder<LoanAgreementType> entity)
    {
        entity.ToTable("LoanAgreementTypes", "EmployeeLoans");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.MaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.DefaultAnnualInterestRatePercentage).HasPrecision(5, 2);
        entity.Property(e => e.AccountingExpenseAccountId).HasMaxLength(50);

        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class EmployeePersonalLoanConfiguration : IEntityTypeConfiguration<EmployeePersonalLoan>
{
    public void Configure(EntityTypeBuilder<EmployeePersonalLoan> entity)
    {
        entity.ToTable("EmployeePersonalLoans", "EmployeeLoans");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeeRfc).HasMaxLength(20);
        entity.Property(e => e.EmployeePosition).HasMaxLength(100);
        entity.Property(e => e.EmployeeDailySalary).HasPrecision(18, 2);
        entity.Property(e => e.LoanAgreementTypeName).HasMaxLength(150);
        entity.Property(e => e.PrincipalAmount).HasPrecision(18, 2);
        entity.Property(e => e.AnnualInterestRatePercentage).HasPrecision(5, 2);
        entity.Property(e => e.TotalInterestAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmountPayable).HasPrecision(18, 2);
        entity.Property(e => e.InstallmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmountRepaid).HasPrecision(18, 2);
        entity.Property(e => e.OutstandingBalance).HasPrecision(18, 2);
        entity.Property(e => e.PurposeNotes).HasMaxLength(500);
        entity.Property(e => e.PromissoryNoteNumber).HasMaxLength(50);
        entity.Property(e => e.PromissoryNoteSignedHash).HasMaxLength(128);
        entity.Property(e => e.SupervisorApprovalUserId).HasMaxLength(100);
        entity.Property(e => e.FinanceApprovalUserId).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class PersonalLoanInstallmentConfiguration : IEntityTypeConfiguration<PersonalLoanInstallment>
{
    public void Configure(EntityTypeBuilder<PersonalLoanInstallment> entity)
    {
        entity.ToTable("PersonalLoanInstallments", "EmployeeLoans");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PrincipalAmount).HasPrecision(18, 2);
        entity.Property(e => e.InterestAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalInstallmentAmount).HasPrecision(18, 2);
        entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalance).HasPrecision(18, 2);
        entity.Property(e => e.PayrollFolio).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(300);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeePersonalLoanId, e.InstallmentNumber }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DueDateUtc });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class EmployeeSalaryAdvanceConfiguration : IEntityTypeConfiguration<EmployeeSalaryAdvance>
{
    public void Configure(EntityTypeBuilder<EmployeeSalaryAdvance> entity)
    {
        entity.ToTable("EmployeeSalaryAdvances", "EmployeeLoans");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployeePosition).HasMaxLength(100);
        entity.Property(e => e.AdvanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceType).HasMaxLength(50);
        entity.Property(e => e.Reason).HasMaxLength(300).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.PayrollDeductionFolio).HasMaxLength(50);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(128);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class PersonalLoanSettlementConfiguration : IEntityTypeConfiguration<PersonalLoanSettlement>
{
    public void Configure(EntityTypeBuilder<PersonalLoanSettlement> entity)
    {
        entity.ToTable("PersonalLoanSettlements", "EmployeeLoans");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginalPrincipal).HasPrecision(18, 2);
        entity.Property(e => e.TotalInterests).HasPrecision(18, 2);
        entity.Property(e => e.TotalRepaidPrior).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalanceAtSettlement).HasPrecision(18, 2);
        entity.Property(e => e.DiscountOrForgivenAmount).HasPrecision(18, 2);
        entity.Property(e => e.FinalAmountPaid).HasPrecision(18, 2);
        entity.Property(e => e.PaymentMethod).HasMaxLength(50);
        entity.Property(e => e.BankReference).HasMaxLength(100);
        entity.Property(e => e.SettlementNotes).HasMaxLength(500);
        entity.Property(e => e.ReceiptSignedHash).HasMaxLength(128);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeePersonalLoanId });
    }
}
