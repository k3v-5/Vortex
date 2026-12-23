using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AiAgentChatSessionRecordConfiguration : IEntityTypeConfiguration<AiAgentChatSessionRecord>
{
    public void Configure(EntityTypeBuilder<AiAgentChatSessionRecord> entity)
    {
        entity.ToTable("AiAgentChatSessionRecords", "Analytics");
        entity.HasKey(e => e.Id).HasName("PK_AiAgentChatSessionRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Username).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OriginScreen).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ThreadId).HasMaxLength(80).IsRequired();
        entity.Property(e => e.AssistantId).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Username, e.Status }).HasDatabaseName("IX_AiAgentChatSession_Comp_User");
    }
}

internal sealed class AiAgentChatMessageRecordConfiguration : IEntityTypeConfiguration<AiAgentChatMessageRecord>
{
    public void Configure(EntityTypeBuilder<AiAgentChatMessageRecord> entity)
    {
        entity.ToTable("AiAgentChatMessageRecords", "Analytics");
        entity.HasKey(e => e.Id).HasName("PK_AiAgentChatMessageRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.ChatSession).WithMany(s => s.Messages).HasForeignKey(e => e.ChatSessionId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.Role).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RawContent).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.CleanedContent).HasMaxLength(4000).IsRequired();
        entity.Property(e => e.DirectiveType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AttachmentFileName).HasMaxLength(260);
        entity.Property(e => e.AttachmentFileUrl).HasMaxLength(1024);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ActorUser).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ChatSessionId }).HasDatabaseName("IX_AiAgentChatMsg_Comp_Session");
    }
}

internal sealed class SettledConceptSupportRecordConfiguration : IEntityTypeConfiguration<SettledConceptSupportRecord>
{
    public void Configure(EntityTypeBuilder<SettledConceptSupportRecord> entity)
    {
        entity.ToTable("SettledConceptSupportRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_SettledConceptSupportRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ConceptCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.UnionSupportName).HasMaxLength(160);
        entity.Property(e => e.SupportBeneficiary).HasMaxLength(180);
        entity.Property(e => e.AgreementName).HasMaxLength(160);
        entity.Property(e => e.DeductionAmount).HasPrecision(18, 4);
        entity.Property(e => e.SupportAmount).HasPrecision(18, 4);
        entity.Property(e => e.PerceptionAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.MovementType, e.SettlementDateUtc }).HasDatabaseName("IX_SettledConceptSupport_Comp_Type_Date");
    }
}

internal sealed class AnnualAdjustmentNoCalcCauseCatalogConfiguration : IEntityTypeConfiguration<AnnualAdjustmentNoCalcCauseCatalog>
{
    public void Configure(EntityTypeBuilder<AnnualAdjustmentNoCalcCauseCatalog> entity)
    {
        entity.ToTable("AnnualAdjustmentNoCalcCauseCatalogs", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_AnnualAdjustmentNoCalcCauseCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code }).HasDatabaseName("IX_AnnualAdjCause_Comp_Code");
    }
}

internal sealed class AnnualPayrollAdjustmentRecordConfiguration : IEntityTypeConfiguration<AnnualPayrollAdjustmentRecord>
{
    public void Configure(EntityTypeBuilder<AnnualPayrollAdjustmentRecord> entity)
    {
        entity.ToTable("AnnualPayrollAdjustmentRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_AnnualPayrollAdjustmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.PayrollNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NoAdjustmentCauseName).HasMaxLength(160);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ClosedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.EmployeeId }).HasDatabaseName("IX_AnnualPayrollAdj_Comp_Year_Emp");
    }
}

internal sealed class AnnualPayrollAdjustmentTaxRecordConfiguration : IEntityTypeConfiguration<AnnualPayrollAdjustmentTaxRecord>
{
    public void Configure(EntityTypeBuilder<AnnualPayrollAdjustmentTaxRecord> entity)
    {
        entity.ToTable("AnnualPayrollAdjustmentTaxRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_AnnualPayrollAdjustmentTaxRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.AnnualAdjustment).WithOne(a => a.TaxBreakdown)
            .HasForeignKey<AnnualPayrollAdjustmentTaxRecord>(e => e.AnnualAdjustmentId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.TotalIncome).HasPrecision(18, 4);
        entity.Property(e => e.AccumulatedTaxableBase).HasPrecision(18, 4);
        entity.Property(e => e.ProjectedTaxableBase).HasPrecision(18, 4);
        entity.Property(e => e.Art152Tax).HasPrecision(18, 4);
        entity.Property(e => e.ApplicableSubsidy).HasPrecision(18, 4);
        entity.Property(e => e.AccumulatedSubsidy).HasPrecision(18, 4);
        entity.Property(e => e.AnnualTax).HasPrecision(18, 4);
        entity.Property(e => e.WithheldTax).HasPrecision(18, 4);
        entity.Property(e => e.BalancePayable).HasPrecision(18, 4);
        entity.Property(e => e.BalanceCreditable).HasPrecision(18, 4);
        entity.Property(e => e.CompensationsWithholdingsApplied).HasPrecision(18, 4);
        entity.Property(e => e.FinalTaxPayable).HasPrecision(18, 4);
        entity.Property(e => e.FinalTaxCreditable).HasPrecision(18, 4);
        entity.Property(e => e.NetSettlementBalance).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.AnnualAdjustmentId }).IsUnique().HasDatabaseName("IX_AnnualPayrollAdjTax_Comp_Adj");
    }
}
