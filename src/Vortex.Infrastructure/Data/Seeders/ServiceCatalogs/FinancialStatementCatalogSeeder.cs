using Vortex.Infrastructure.Data;
using Vortex.Common.Security;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Policies;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class FinancialStatementCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, ITenantPolicyProvider? policyProvider = null, CancellationToken ct = default)
    {
        var hasConfigs = await dbContext.FinancialStatementConfigurations
            .IgnoreQueryFilters()
            .AnyAsync(c => c.CompanyId == companyId && !c.IsDeleted, ct);

        if (hasConfigs)
            return;

        var now = DateTime.UtcNow;
        var policy = policyProvider?.GetPolicy<IFinancialStatementPolicy>(companyId)
            ?? (Vortex.Infrastructure.Tenancy.TenantPolicyProvider.ResolveIsStrictFromDb<IFinancialStatementPolicy>(dbContext, companyId)
                ? (IFinancialStatementPolicy)new FinancialStatementSpecializedPolicy()
                : new FinancialStatementDefaultPolicy());
        var prefix = policy.DefaultPrefix;

        var incomeConfig = new FinancialStatementConfiguration
        {
            CompanyId = companyId,
            Name = $"Estado de Resultados Operativo {prefix} 2026",
            StatementType = FinancialStatementType.EstadoResultados,
            AccountantName = policy.DefaultAccountantName,
            ProfessionalLicense = policy.DefaultProfessionalLicense,
            AuthorizerName = policy.DefaultAuthorizerName,
            AuthorizerPosition = policy.DefaultAuthorizerPosition,
            ReportLegend = "Cifras expresadas en Pesos Mexicanos (MXN) conforme a Normas de Información Financiera (NIF B-3).",
            CompareAgainstBudget = true,
            Status = FinancialStatementConfigStatus.Activo,
            ApprovalSealSha256 = policy.RequireHmacSha256ApprovalForFinancialStatements ? AuditDigestHelper.ComputeHexLower($"VTX-SPEC-INCOME-STATEMENT-{companyId}-2026") : null,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };
        dbContext.FinancialStatementConfigurations.Add(incomeConfig);
        await dbContext.SaveChangesAsync(ct);

        var secIngresos = new FinancialStatementSection
        {
            ConfigurationId = incomeConfig.Id,
            CompanyId = companyId,
            Title = "INGRESOS POR SERVICIOS DE TRANSPORTE",
            SectionClassification = "INGRESOS",
            OrderIndex = 1m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var secCostos = new FinancialStatementSection
        {
            ConfigurationId = incomeConfig.Id,
            CompanyId = companyId,
            Title = "COSTOS DIRECTOS DE OPERACIÓN Y TRÁFICO",
            SectionClassification = "COSTOS",
            OrderIndex = 2m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var secGastos = new FinancialStatementSection
        {
            ConfigurationId = incomeConfig.Id,
            CompanyId = companyId,
            Title = "GASTOS GENERALES DE ADMINISTRACIÓN",
            SectionClassification = "GASTOS_OPERACION",
            OrderIndex = 3m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var secImpuestos = new FinancialStatementSection
        {
            ConfigurationId = incomeConfig.Id,
            CompanyId = companyId,
            Title = "IMPUESTOS A LA UTILIDAD Y PTU",
            SectionClassification = "IMPUESTOS",
            OrderIndex = 4m,
            IsCalculatedTotal = false,
            ShowInSummary = true,
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        dbContext.FinancialStatementSections.AddRange(secIngresos, secCostos, secGastos, secImpuestos);
        await dbContext.SaveChangesAsync(ct);

        var map1 = new FinancialStatementAccountMapping
        {
            ConfigurationId = incomeConfig.Id,
            SectionId = secIngresos.Id,
            CompanyId = companyId,
            AccountId = 4101,
            AccountCode = "4101-001",
            AccountName = "Ingresos por Fletes Carretera Nacional",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "401.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var map2 = new FinancialStatementAccountMapping
        {
            ConfigurationId = incomeConfig.Id,
            SectionId = secIngresos.Id,
            CompanyId = companyId,
            AccountId = 4102,
            AccountCode = "4101-002",
            AccountName = "Ingresos por Cruces Transfer y Drayage",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "401.02",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var map3 = new FinancialStatementAccountMapping
        {
            ConfigurationId = incomeConfig.Id,
            SectionId = secCostos.Id,
            CompanyId = companyId,
            AccountId = 5101,
            AccountCode = "5101-001",
            AccountName = "Consumo de Combustible Diésel en Ruta",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "501.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var map4 = new FinancialStatementAccountMapping
        {
            ConfigurationId = incomeConfig.Id,
            SectionId = secCostos.Id,
            CompanyId = companyId,
            AccountId = 5102,
            AccountCode = "5101-002",
            AccountName = "Peajes y Casetas de Autopista IAVE/Capufe",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "501.02",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var map5 = new FinancialStatementAccountMapping
        {
            ConfigurationId = incomeConfig.Id,
            SectionId = secGastos.Id,
            CompanyId = companyId,
            AccountId = 6101,
            AccountCode = "6101-001",
            AccountName = "Sueldos y Prestaciones de Personal Operativo y Patio",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "601.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var map6 = new FinancialStatementAccountMapping
        {
            ConfigurationId = incomeConfig.Id,
            SectionId = secImpuestos.Id,
            CompanyId = companyId,
            AccountId = 7101,
            AccountCode = "7101-001",
            AccountName = "Provisión de ISR Ejercicio",
            SignMultiplier = 1,
            IsMajorAccount = true,
            SatGroupingCode = "701.01",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        dbContext.FinancialStatementAccountMappings.AddRange(map1, map2, map3, map4, map5, map6);
        await dbContext.SaveChangesAsync(ct);

        await EnsureSeededBalanceAndLedgersAsync(dbContext, companyId, now, policy, incomeConfig, ct);
    }
}
