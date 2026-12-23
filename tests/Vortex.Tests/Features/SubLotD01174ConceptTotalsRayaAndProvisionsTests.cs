using System;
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

public class SubLotD01174ConceptTotalsRayaAndProvisionsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01174B_{Guid.NewGuid():N}")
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
    public async Task L928_And_L929_SeveranceConceptTotals_ShouldResolveCompanyHeaderAndRowHighlightRules()
    {
        await using var ctx = CreateDbContext();
        ctx.Companies.Add(new Company(1, "Vortex Transportes SA de CV", "Vortex", "VTR190101ABC")
        {
            TaxProfile = new CompanyTaxProfile { CompanyId = 1, ImssEmployerRegistration = "Y60-98765-10" }
        });
        await ctx.SaveChangesAsync();

        var service = CreatePayrollService(ctx);

        await service.SavePayrollSeveranceConceptByDeptPeriodLegacyAsync(new(
            1, 2, "QUINCENAL", 10, "QNA-10", 1, "OPERACIONES", "", "SUB", "SUBTOTAL OPERACIONES",
            null, 0m, 0m, 0m, 0m, 2026, 1, "rh"));
        await service.SavePayrollSeveranceConceptByDeptPeriodLegacyAsync(new(
            1, 2, "QUINCENAL", 11, "QNA-11", 1, "OPERACIONES", "Mario Lopez", "P001", "SUELDO FINIQUITO",
            6000m, 5500m, 500m, 420m, 180m, 2026, 2, "rh"));
        await service.SavePayrollSeveranceConceptByDeptPeriodLegacyAsync(new(
            1, 2, "QUINCENAL", 11, "QNA-11", 1, "OPERACIONES", "", "RES", "RESUMEN POR CONCEPTO",
            6000m, 5500m, 500m, 420m, 180m, 2026, 3, "rh"));

        var badPeriod = await service.QueryPayrollSeveranceConceptSummaryByDeptPeriodLegacyAsync(1, 2, 12, 10);
        badPeriod.IsSuccess.Should().BeFalse();
        badPeriod.ErrorCode.Should().Be("INVALID_PERIOD_RANGE");

        var byPeriod = await service.QueryPayrollSeveranceConceptSummaryByDeptPeriodLegacyAsync(
            1, 2, 10, 11, 1, "QNA-10", "QNA-11");
        byPeriod.IsSuccess.Should().BeTrue();
        byPeriod.Value!.CompanyHeader.BusinessName.Should().Be("Vortex Transportes SA de CV");
        byPeriod.Value.CompanyHeader.EmployerRegistration.Should().Be("Y60-98765-10");
        byPeriod.Value.ReportTitle.Should().Be("REPORTE QUINCENAL QNA-10 al QNA-11");
        byPeriod.Value.Rows.Should().HaveCount(3);
        byPeriod.Value.Rows[0].HighlightHex.Should().Be("#F9FCB4");
        byPeriod.Value.Rows[1].HighlightHex.Should().BeNull();
        byPeriod.Value.Rows[2].HighlightHex.Should().Be("#B4F9FC");

        var currentYear = DateTime.UtcNow.Year;
        await service.SavePayrollSeveranceConceptByDateLegacyAsync(new(
            1, currentYear, 3, "MANTENIMIENTO", "", "SUB", "SUBTOTAL MANTENIMIENTO",
            null, 0m, 0m, 0m, 0m, DateTime.UtcNow.Date, 1, "rh"));
        await service.SavePayrollSeveranceConceptByDateLegacyAsync(new(
            1, currentYear, 3, "MANTENIMIENTO", "Jose Perez", "P004", "PRIMA ANTIGUEDAD",
            4500m, 3000m, 1500m, 210m, 95m, DateTime.UtcNow.Date, 2, "rh"));

        var byDate = await service.QueryPayrollSeveranceConceptSummaryByDateLegacyAsync(1, null, 3);
        byDate.IsSuccess.Should().BeTrue();
        byDate.Value!.Rows.Should().HaveCount(2);
        byDate.Value.Rows[0].RowHighlightType.Should().Be("DEPARTMENT_SUBTOTAL_HEADER");
        byDate.Value.PerceptionsTotal.Should().Be(4500m);
    }

    [Fact]
    public async Task L930_And_L931_RegularListaRayaAndProvisions_ShouldFilterAndAggregateFooterTotals()
    {
        await using var ctx = CreateDbContext();
        var service = CreatePayrollService(ctx);

        var r1 = await service.SavePayrollRegularListaRayaLineLegacyAsync(new(
            1, 25, "NOM-25", 1, "OPERADORES", 4, 8, "TRAFICO", "Vortex", "Jorge Torres", "TORJ860505JK5",
            1, 9000m, 1500m, 850m, 230m, "rh"));
        r1.IsSuccess.Should().BeTrue();
        r1.Value!.TotalPerceptions.Should().Be(10500m);
        r1.Value.TotalDeductions.Should().Be(1080m);
        r1.Value.NetPayAmount.Should().Be(9420m);

        var raya = await service.QueryPayrollRegularListaRayaLegacyAsync(1, periodId: 25, departmentId: 8, fiscalScheme: 1);
        raya.IsSuccess.Should().BeTrue();
        raya.Value!.NetPayAmountTotal.Should().Be(9420m);
        raya.Value.ReceiptQueryDescriptor.Should().Contain("Recibo_Lista_Raya.rpt");

        var p1 = await service.SavePayrollProvisionReportLineLegacyAsync(new(
            1, 25, "NOM-25", 1, "OPERADORES", "Vortex", "Jorge Torres", "TORJ860505JK5",
            3, 1100m, 400m, 100m, 250m, 1200m, 750m, "PROVISIONADO", "rh"));
        p1.IsSuccess.Should().BeTrue();
        p1.Value!.TotalProvisionAmount.Should().Be(3800m);

        var prov = await service.QueryPayrollProvisionsReportLegacyAsync(1, periodId: 25, rfc: "TORJ", fiscalScheme: 3);
        prov.IsSuccess.Should().BeTrue();
        prov.Value!.GrandTotalProvisions.Should().Be(3800m);
        prov.Value.ChristmasBonusTotal.Should().Be(1100m);
    }
}
