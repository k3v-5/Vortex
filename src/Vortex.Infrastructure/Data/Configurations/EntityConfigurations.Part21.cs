using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PettyCashEvidenceAttachmentConfiguration : IEntityTypeConfiguration<PettyCashEvidenceAttachment>
{
    public void Configure(EntityTypeBuilder<PettyCashEvidenceAttachment> entity)
    {
        entity.ToTable("PettyCashEvidenceAttachments", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.FileType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500);
        entity.Property(e => e.UserComments).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.PettyCashTransactionId });
        entity.HasOne(e => e.PettyCashTransaction)
        .WithMany()
        .HasForeignKey(e => e.PettyCashTransactionId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PettyCashAuditLogConfiguration : IEntityTypeConfiguration<PettyCashAuditLog>
{
    public void Configure(EntityTypeBuilder<PettyCashAuditLog> entity)
    {
        entity.ToTable("PettyCashAuditLogs", "PettyCash");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Action).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SecurityHashHmacSha256).HasMaxLength(128).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EntityName, e.EntityId });
    }
}

internal sealed class EmployeeVacationBalanceConfiguration : IEntityTypeConfiguration<EmployeeVacationBalance>
{
    public void Configure(EntityTypeBuilder<EmployeeVacationBalance> entity)
    {
        entity.ToTable("EmployeeVacationBalances", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100);
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.DailyBaseSalary).HasPrecision(18, 2);
        entity.Property(e => e.VacationBonusPercentage).HasPrecision(5, 2);
        entity.Property(e => e.VacationBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeNumber });
    }
}

internal sealed class EmployeeVacationRequestConfiguration : IEntityTypeConfiguration<EmployeeVacationRequest>
{
    public void Configure(EntityTypeBuilder<EmployeeVacationRequest> entity)
    {
        entity.ToTable("EmployeeVacationRequests", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RequestFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VacationSalaryAmount).HasPrecision(18, 2);
        entity.Property(e => e.VacationBonusCalculated).HasPrecision(18, 2);
        entity.Property(e => e.SubstituteEmployeeName).HasMaxLength(200);
        entity.Property(e => e.ApprovedByManager).HasMaxLength(200);
        entity.Property(e => e.AuthorizedByHR).HasMaxLength(200);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.RequestFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });

        entity.HasOne(e => e.VacationBalance)
        .WithMany(b => b.VacationRequests)
        .HasForeignKey(e => e.VacationBalanceId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class EmployeeLaborIncidentConfiguration : IEntityTypeConfiguration<EmployeeLaborIncident>
{
    public void Configure(EntityTypeBuilder<EmployeeLaborIncident> entity)
    {
        entity.ToTable("EmployeeLaborIncidents", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalHours).HasPrecision(6, 2);
        entity.Property(e => e.ReasonOrCause).HasMaxLength(500).IsRequired();
        entity.Property(e => e.SatAbsenceCode).HasMaxLength(20);
        entity.Property(e => e.ImssAbsenceCode).HasMaxLength(20);
        entity.Property(e => e.DeductionOrBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(200);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.IncidentFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.IncidentDateUtc });
    }
}

internal sealed class EmployeeMedicalDisabilityConfiguration : IEntityTypeConfiguration<EmployeeMedicalDisability>
{
    public void Configure(EntityTypeBuilder<EmployeeMedicalDisability> entity)
    {
        entity.ToTable("EmployeeMedicalDisabilities", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.NssNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ImssCertificateFolio).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SubsidizedPercentage).HasPrecision(5, 2);
        entity.Property(e => e.MedicalDiagnostic).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ClinicOrHospital).HasMaxLength(200);
        entity.Property(e => e.ValidatedByHR).HasMaxLength(200);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.ImssCertificateFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class AnnualBonusCalculationConfiguration : IEntityTypeConfiguration<AnnualBonusCalculation>
{
    public void Configure(EntityTypeBuilder<AnnualBonusCalculation> entity)
    {
        entity.ToTable("AnnualBonusCalculations", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DailyBaseSalary).HasPrecision(18, 2);
        entity.Property(e => e.GrossBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetBonusAmountToPay).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankDisbursementReference).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId }).IsUnique();
    }
}

internal sealed class ProfitSharingDistributionConfiguration : IEntityTypeConfiguration<ProfitSharingDistribution>
{
    public void Configure(EntityTypeBuilder<ProfitSharingDistribution> entity)
    {
        entity.ToTable("ProfitSharingDistributions", "HumanResources");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.AnnualWagesEarned).HasPrecision(18, 2);
        entity.Property(e => e.AmountByDaysWorked).HasPrecision(18, 2);
        entity.Property(e => e.AmountByWagesEarned).HasPrecision(18, 2);
        entity.Property(e => e.TotalPtuGrossAmount).HasPrecision(18, 2);
        entity.Property(e => e.PtuCappedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptPtuAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxablePtuAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetPtuAmountToPay).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BankDisbursementReference).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId }).IsUnique();
    }
}

internal sealed class EmployeeSeveranceSettlementConfiguration : IEntityTypeConfiguration<EmployeeSeveranceSettlement>
{
    public void Configure(EntityTypeBuilder<EmployeeSeveranceSettlement> entity)
    {
        entity.ToTable("EmployeeSeveranceSettlements", "EmployeeSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DailyBaseSalary).HasPrecision(18, 2);
        entity.Property(e => e.IntegratedDailySalarySdi).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalVacationDays).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalVacationAmount).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalVacationBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalAnnualBonusDays).HasPrecision(18, 2);
        entity.Property(e => e.ProportionalAnnualBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.WorkedDaysPendingAmount).HasPrecision(18, 2);
        entity.Property(e => e.ConstitutionalIndemnityAmount).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityIndemnityDaysPerYear).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityIndemnityAmount).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityPremiumDays).HasPrecision(18, 2);
        entity.Property(e => e.SeniorityPremiumAmount).HasPrecision(18, 2);
        entity.Property(e => e.AdditionalGratificationAmount).HasPrecision(18, 2);
        entity.Property(e => e.GrossSeveranceAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptSeveranceAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableSeveranceAmount).HasPrecision(18, 2);
        entity.Property(e => e.IsrWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalDeductionsAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetSeveranceAmountToPay).HasPrecision(18, 2);
        entity.Property(e => e.ApprovedByHR).HasMaxLength(100);
        entity.Property(e => e.AuthorizedByLegal).HasMaxLength(100);
        entity.Property(e => e.DisbursedByTreasury).HasMaxLength(100);
        entity.Property(e => e.BankDisbursementReference).HasMaxLength(100);
        entity.Property(e => e.CfcrlRatificationFolio).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(1000);

        entity.HasMany(e => e.Perceptions)
        .WithOne(p => p.SeveranceSettlement)
        .HasForeignKey(p => p.SeveranceSettlementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Deductions)
        .WithOne(d => d.SeveranceSettlement)
        .HasForeignKey(d => d.SeveranceSettlementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Agreements)
        .WithOne(a => a.SeveranceSettlement)
        .HasForeignKey(a => a.SeveranceSettlementId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class EmployeeSeverancePerceptionItemConfiguration : IEntityTypeConfiguration<EmployeeSeverancePerceptionItem>
{
    public void Configure(EntityTypeBuilder<EmployeeSeverancePerceptionItem> entity)
    {
        entity.ToTable("EmployeeSeverancePerceptionItems", "EmployeeSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PerceptionConceptCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatPerceptionCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.FactorDays).HasPrecision(18, 2);
        entity.Property(e => e.GrossAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExemptAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxableAmount).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.SeveranceSettlementId });
    }
}

internal sealed class EmployeeSeveranceDeductionItemConfiguration : IEntityTypeConfiguration<EmployeeSeveranceDeductionItem>
{
    public void Configure(EntityTypeBuilder<EmployeeSeveranceDeductionItem> entity)
    {
        entity.ToTable("EmployeeSeveranceDeductionItems", "EmployeeSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionConceptCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.SatDeductionCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 2);
        entity.Property(e => e.ReferenceDocumentNumber).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.SeveranceSettlementId });
    }
}

internal sealed class SeveranceConciliationAgreementConfiguration : IEntityTypeConfiguration<SeveranceConciliationAgreement>
{
    public void Configure(EntityTypeBuilder<SeveranceConciliationAgreement> entity)
    {
        entity.ToTable("SeveranceConciliationAgreements", "EmployeeSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AgreementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CfcrlBranchOffice).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ConciliatorOfficialName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DigitalSignatureToken).HasMaxLength(256);
        entity.Property(e => e.SignedSettlementLetterPdfToken).HasMaxLength(256);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SeveranceSettlementId });
    }
}

internal sealed class SeveranceSeparationCauseCatalogConfiguration : IEntityTypeConfiguration<SeveranceSeparationCauseCatalog>
{
    public void Configure(EntityTypeBuilder<SeveranceSeparationCauseCatalog> entity)
    {
        entity.ToTable("SeveranceSeparationCauseCatalogs", "EmployeeSeverance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CauseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CauseName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.LegalArticleReference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.CauseCode }).IsUnique();
    }
}
