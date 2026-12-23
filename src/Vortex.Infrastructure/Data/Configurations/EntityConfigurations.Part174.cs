using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PayrollCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollCatalogLegacyRecord> entity)
    {
        entity.ToTable("PayrollCatalogLegacyRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollCatalogLegacyRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CatalogCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CatalogCode }).HasDatabaseName("IX_PayrollCatalogLegacy_Company_Code");
    }
}

internal sealed class PayrollPaymentAccountLegacyRecordConfiguration : IEntityTypeConfiguration<PayrollPaymentAccountLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PayrollPaymentAccountLegacyRecord> entity)
    {
        entity.ToTable("PayrollPaymentAccountLegacyRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollPaymentAccountLegacyRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.AccountNumber).HasMaxLength(40);
        entity.HasIndex(e => new { e.CompanyId, e.IsFiscalAccount }).HasDatabaseName("IX_PayrollPayAcctLegacy_Comp_Fiscal");
    }
}

internal sealed class PayrollListaRayaAccumulatedRecordConfiguration : IEntityTypeConfiguration<PayrollListaRayaAccumulatedRecord>
{
    public void Configure(EntityTypeBuilder<PayrollListaRayaAccumulatedRecord> entity)
    {
        entity.ToTable("PayrollListaRayaAccumulatedRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_PayrollListaRayaAccumulatedRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PayrollNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FiscalAccountCode).HasMaxLength(60);
        entity.Property(e => e.NonFiscalAccountCode).HasMaxLength(60);
        entity.Property(e => e.StampUuid).HasMaxLength(64);
        entity.Property(e => e.BaseSalaryAmount).HasPrecision(18, 4);
        entity.Property(e => e.OtherPerceptionsAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalPerceptions).HasPrecision(18, 4);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 4);
        entity.Property(e => e.NetPayAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.IsStamped, e.PeriodDate }).HasDatabaseName("IX_PayrollListaRaya_Comp_Stamp_Date");
    }
}

internal sealed class MassiveAddendaTemplateConfigConfiguration : IEntityTypeConfiguration<MassiveAddendaTemplateConfig>
{
    public void Configure(EntityTypeBuilder<MassiveAddendaTemplateConfig> entity)
    {
        entity.ToTable("MassiveAddendaTemplateConfigs", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_MassiveAddendaTemplateConfigs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AddendaCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AddendaName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.TemplateFileName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.LayoutProcedureName).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.DisplayOrder }).HasDatabaseName("IX_MassiveAddendaTmpl_Comp_Order");
    }
}

internal sealed class MassiveAddendaColumnRuleConfiguration : IEntityTypeConfiguration<MassiveAddendaColumnRule>
{
    public void Configure(EntityTypeBuilder<MassiveAddendaColumnRule> entity)
    {
        entity.ToTable("MassiveAddendaColumnRules", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_MassiveAddendaColumnRules");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TemplateConfig).WithMany().HasForeignKey(e => e.TemplateConfigId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ColumnLetter).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ColumnHeader).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DataTypeRule).HasMaxLength(180).IsRequired();
        entity.HasIndex(e => new { e.TemplateConfigId, e.ColumnOrder }).HasDatabaseName("IX_MassiveAddendaCol_Tmpl_Order");
    }
}

internal sealed class MassiveAddendaBatchExecutionConfiguration : IEntityTypeConfiguration<MassiveAddendaBatchExecution>
{
    public void Configure(EntityTypeBuilder<MassiveAddendaBatchExecution> entity)
    {
        entity.ToTable("MassiveAddendaBatchExecutions", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_MassiveAddendaBatchExecutions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TemplateConfig).WithMany().HasForeignKey(e => e.TemplateConfigId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ExecutedByUser).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExecutionMessage).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ClientId, e.ExecutedAtUtc }).HasDatabaseName("IX_MassiveAddendaExec_Comp_Cli_Date");
    }
}

internal sealed class MassiveAddendaBatchLineRecordConfiguration : IEntityTypeConfiguration<MassiveAddendaBatchLineRecord>
{
    public void Configure(EntityTypeBuilder<MassiveAddendaBatchLineRecord> entity)
    {
        entity.ToTable("MassiveAddendaBatchLineRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_MassiveAddendaBatchLineRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.BatchExecution).WithMany().HasForeignKey(e => e.BatchExecutionId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.FiscalUuid).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(30);
        entity.Property(e => e.Folio).HasMaxLength(60);
        entity.Property(e => e.LineItemCode).HasMaxLength(60);
        entity.Property(e => e.BusinessUnit).HasMaxLength(60);
        entity.Property(e => e.ContraRecibo).HasMaxLength(60);
        entity.Property(e => e.PurchaseOrder).HasMaxLength(60);
        entity.Property(e => e.ValidationStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ValidationMessage).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.ClientId, e.ValidationStatus }).HasDatabaseName("IX_MassiveAddendaLine_Comp_Cli_Status");
    }
}

internal sealed class KpiChartCatalogRecordConfiguration : IEntityTypeConfiguration<KpiChartCatalogRecord>
{
    public void Configure(EntityTypeBuilder<KpiChartCatalogRecord> entity)
    {
        entity.ToTable("KpiChartCatalogRecords", "Analytics");
        entity.HasKey(e => e.Id).HasName("PK_KpiChartCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ChartCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ChartName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ChartType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(400);
        entity.HasIndex(e => new { e.CompanyId, e.ChartCode }).HasDatabaseName("IX_KpiChartCatalog_Comp_Code");
    }
}

internal sealed class GraphicGroupChartAssignmentConfiguration : IEntityTypeConfiguration<GraphicGroupChartAssignment>
{
    public void Configure(EntityTypeBuilder<GraphicGroupChartAssignment> entity)
    {
        entity.ToTable("GraphicGroupChartAssignments", "Analytics");
        entity.HasKey(e => e.Id).HasName("PK_GraphicGroupChartAssignments");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Group).WithMany().HasForeignKey(e => e.GroupId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.Chart).WithMany().HasForeignKey(e => e.ChartId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.GroupId, e.ChartId }).HasDatabaseName("IX_GraphicGroupChart_Comp_Grp_Chrt");
    }
}

internal sealed class AccountingPeriodModuleStatusRecordConfiguration : IEntityTypeConfiguration<AccountingPeriodModuleStatusRecord>
{
    public void Configure(EntityTypeBuilder<AccountingPeriodModuleStatusRecord> entity)
    {
        entity.ToTable("AccountingPeriodModuleStatusRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_AccountingPeriodModuleStatusRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.AccountingPeriodControl).WithMany().HasForeignKey(e => e.AccountingPeriodControlId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.ModuleName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LastJustification).HasMaxLength(500);
        entity.Property(e => e.ModifiedByUser).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber, e.ModuleName }).HasDatabaseName("IX_AccPeriodMod_Comp_Yr_Per_Mod");
    }
}

internal sealed class AccountingPeriodModuleAuditRecordConfiguration : IEntityTypeConfiguration<AccountingPeriodModuleAuditRecord>
{
    public void Configure(EntityTypeBuilder<AccountingPeriodModuleAuditRecord> entity)
    {
        entity.ToTable("AccountingPeriodModuleAuditRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_AccountingPeriodModuleAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ActionType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ModuleName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Justification).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ActorUser).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber }).HasDatabaseName("IX_AccPeriodModAudit_Comp_Yr_Per");
    }
}

internal sealed class AccountingPeriodRecalculatedBalanceRecordConfiguration : IEntityTypeConfiguration<AccountingPeriodRecalculatedBalanceRecord>
{
    public void Configure(EntityTypeBuilder<AccountingPeriodRecalculatedBalanceRecord> entity)
    {
        entity.ToTable("AccountingPeriodRecalculatedBalanceRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_AccountingPeriodRecalculatedBalanceRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OpeningBalance).HasPrecision(18, 4);
        entity.Property(e => e.Debits).HasPrecision(18, 4);
        entity.Property(e => e.Credits).HasPrecision(18, 4);
        entity.Property(e => e.ClosingBalance).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.PeriodNumber, e.AccountId }).HasDatabaseName("IX_AccRecalcBal_Comp_Yr_Per_Acct");
    }
}
