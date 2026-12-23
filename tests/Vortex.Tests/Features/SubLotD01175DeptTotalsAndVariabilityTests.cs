using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01175DeptTotalsAndVariabilityTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01175B_{Guid.NewGuid():N}")
            .Options);

    private static PayrollService CreatePayrollService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
        Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
        Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
        Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

    [Fact]
    public async Task L935_And_L936_DeptAndWorkerConceptTotals_ShouldFilterCategoriesAndApplyHighlights()
    {
        await using var ctx = CreateDbContext();
        ctx.Companies.Add(new Company(1, "Vortex Logistica SA", "Vortex", "VLO210101ABC")
        {
            TaxProfile = new CompanyTaxProfile { CompanyId = 1, ImssEmployerRegistration = "Z10-22334-10" }
        });
        await ctx.SaveChangesAsync();

        var service = CreatePayrollService(ctx);

        await service.SavePayrollDepartmentConceptLegacyAsync(new(
            1, 1, "SEMANAL", 5, "SEM-05", 1, 7, "OPERADORES", "HDR", "OPERADORES LINEA", null, 2026, 1, "rh"));
        await service.SavePayrollDepartmentConceptLegacyAsync(new(
            1, 1, "SEMANAL", 6, "SEM-06", 1, 7, "OPERADORES", "P01", "SUELDO BASE", 45000m, 2026, 2, "rh"));
        await service.SavePayrollDepartmentConceptLegacyAsync(new(
            1, 1, "SEMANAL", 6, "SEM-06", 1, 9, "ADMINISTRACION", "P01", "SUELDO BASE", 20000m, 2026, 3, "rh"));

        var deptCat7 = await service.QueryPayrollDepartmentConceptSummaryLegacyAsync(
            1, 1, 5, 6, 1, categoryId: 7, "SEM-05", "SEM-06");
        deptCat7.IsSuccess.Should().BeTrue();
        deptCat7.Value!.CompanyHeader.EmployerRegistration.Should().Be("Z10-22334-10");
        deptCat7.Value.ReportTitle.Should().Be("REPORTE SEMANAL SEM-05 al SEM-06");
        deptCat7.Value.Rows.Should().HaveCount(2);
        deptCat7.Value.Rows[0].HighlightHex.Should().Be("#F9FCB4");
        deptCat7.Value.TotalAmount.Should().Be(45000m);

        await service.SavePayrollWorkerDeptConceptLegacyAsync(new(
            1, 1, "SEMANAL", 5, "SEM-05", 1, "TRAFICO", "", "SUB", "SUBTOTAL TRAFICO",
            null, 0m, 0m, 0m, 0m, 2026, 1, "rh"));
        await service.SavePayrollWorkerDeptConceptLegacyAsync(new(
            1, 1, "SEMANAL", 6, "SEM-06", 1, "TRAFICO", "Hugo Mora", "P01", "SUELDO",
            8500m, 8000m, 500m, 700m, 300m, 2026, 2, "rh"));
        await service.SavePayrollWorkerDeptConceptLegacyAsync(new(
            1, 1, "SEMANAL", 6, "SEM-06", 1, "TRAFICO", "", "RES", "RESUMEN POR CONCEPTO",
            8500m, 8000m, 500m, 700m, 300m, 2026, 3, "rh"));

        var workerDept = await service.QueryPayrollWorkerDeptConceptSummaryLegacyAsync(1, 1, 5, 6, 1);
        workerDept.IsSuccess.Should().BeTrue();
        workerDept.Value!.Rows[0].HighlightHex.Should().Be("#F9FCB4");
        workerDept.Value.Rows[2].HighlightHex.Should().Be("#B4F9FC");
    }

    [Fact]
    public async Task L937_PayrollVariability_ShouldEnforceSelectionEligibilityAndGenerateImssLayout()
    {
        await using var ctx = CreateDbContext();
        var service = CreatePayrollService(ctx);

        var empty = await service.ApplyPayrollVariabilityBatchLegacyAsync(new(1, 2, new List<int>(), "rh"));
        empty.IsSuccess.Should().BeFalse();
        empty.ErrorCode.Should().Be("EMPTY_VARIABILITY_SELECTION");

        var eligible = await service.SavePayrollVariabilityImssLegacyAsync(new(
            1, 2026, 2, 1001, "NOM-01", 1, "Oscar Ruiz", "12345678901", 420.50m, 45.20m, 465.70m, true, "rh"));
        var locked = await service.SavePayrollVariabilityImssLegacyAsync(new(
            1, 2026, 2, 1002, "NOM-01", 1, "Mario Pea", "10987654321", 390.00m, 0m, 390.00m, false, "rh"));

        var preQuery = await service.QueryPayrollVariabilityImssLegacyAsync(1, bimesterNumber: 2);
        preQuery.Value!.CanUpdateSbc.Should().BeTrue();
        preQuery.Value.TotalRows.Should().Be(2);

        var blocked = await service.ApplyPayrollVariabilityBatchLegacyAsync(new(1, 2, new List<int> { locked.Value!.Id }, "rh"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("ROW_NOT_ELIGIBLE_FOR_SBC_UPDATE");

        var applied = await service.ApplyPayrollVariabilityBatchLegacyAsync(new(1, 2, new List<int> { eligible.Value!.Id }, "rh"));
        applied.IsSuccess.Should().BeTrue();
        applied.Value!.TotalUpdated.Should().Be(1);
        applied.Value.LayoutType.Should().Be("NOMINA");
        applied.Value.TreasuryType.Should().Be("MODIFICACIONSBC");
        applied.Value.ImssLayoutText.Should().Contain("12345678901");

        var postQuery = await service.QueryPayrollVariabilityImssLegacyAsync(1, bimesterNumber: 2);
        postQuery.Value!.CanUpdateSbc.Should().BeFalse();
    }
}
