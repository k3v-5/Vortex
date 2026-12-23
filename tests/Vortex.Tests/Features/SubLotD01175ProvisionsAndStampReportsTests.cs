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

public class SubLotD01175ProvisionsAndStampReportsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01175A_{Guid.NewGuid():N}")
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
    public async Task L932_AnnualProvisionsReport_ShouldComputeTotalsAndFilterByFiscalYearAndScheme()
    {
        await using var ctx = CreateDbContext();
        var service = CreatePayrollService(ctx);

        var p1 = await service.SavePayrollAnnualProvisionLegacyAsync(new(
            1, 2026, "ANUAL-01", 1, "OPERADORES", "Vortex Logistics", "Carlos Diaz", "DIAC850101AB1",
            1, 4500m, 1800m, 450m, 950m, 3200m, 1600m, "rh"));
        p1.IsSuccess.Should().BeTrue();
        p1.Value!.GrandTotalProvision.Should().Be(12500m);

        await service.SavePayrollAnnualProvisionLegacyAsync(new(
            1, 2025, "ANUAL-02", 1, "OPERADORES", "Vortex Logistics", "Luis Vera", "VERL880202CD2",
            2, 2000m, 800m, 200m, 400m, 0m, 600m, "rh"));

        var all2026 = await service.QueryPayrollAnnualProvisionsLegacyAsync(1, fiscalYear: 2026);
        all2026.IsSuccess.Should().BeTrue();
        all2026.Value!.TotalRows.Should().Be(1);
        all2026.Value.GrandTotalProvisions.Should().Be(12500m);

        var nonFiscal = await service.QueryPayrollAnnualProvisionsLegacyAsync(1, fiscalScheme: 2);
        nonFiscal.IsSuccess.Should().BeTrue();
        nonFiscal.Value!.Items.Should().ContainSingle(x => x.PayrollNumber == "ANUAL-02");
    }

    [Fact]
    public async Task L933_And_L934_StampReports_ShouldEnforceAlertColorsStampErrorsCancelAndPolicy()
    {
        await using var ctx = CreateDbContext();
        ctx.Companies.Add(new Company(1, "Vortex Transportes SA", "Vortex", "VTR200101XYZ")
        {
            TaxProfile = new CompanyTaxProfile
            {
                CompanyId = 1,
                PostalCode = "64000",
                TaxRegime = "601",
                ImssEmployerRegistration = "Y60-55443-10"
            }
        });
        await ctx.SaveChangesAsync();

        var service = CreatePayrollService(ctx);
        var today = DateTime.UtcNow.Date;

        var recOnTime = await service.SavePayrollOrdinaryStampRecordLegacyAsync(new(
            1, 501, 10, 20, "NOM-501", 1, 2, 1, "F-501", "NOM", "Ana Silva", "ana@vortex.mx",
            today.AddDays(-2), 11, "REF-501", 8500m, "nom"));
        var recWarn = await service.SavePayrollOrdinaryStampRecordLegacyAsync(new(
            1, 502, 11, 20, "NOM-502", 1, 2, 1, "F-502", "NOM", "Beto Cruz", "beto@vortex.mx",
            today.AddDays(-5), 11, "REF-502", 9200m, "nom"));
        var recCrit = await service.SavePayrollOrdinaryStampRecordLegacyAsync(new(
            1, 503, 12, 20, "NOM-503", 1, 2, 1, "F-503", "NOM", "Cesar Lara", "cesar@vortex.mx",
            today.AddDays(-8), 11, "REF-503", 7800m, "nom"));

        recOnTime.Value!.AlertHex.Should().BeNull();
        recWarn.Value!.AlertHex.Should().Be("#FF4500");
        recCrit.Value!.AlertHex.Should().Be("#B22222");

        var list = await service.QueryPayrollOrdinaryStampReportLegacyAsync(1, stampStatus: "PENDIENTE");
        list.IsSuccess.Should().BeTrue();
        list.Value!.StampProfile.PostalCode.Should().Be("64000");
        list.Value.StampProfile.EmployerRegistration.Should().Be("Y60-55443-10");

        var cancelNoUuid = await service.CancelOrdinaryPayrollReceiptsLegacyAsync(new(1, new List<int> { recOnTime.Value.Id }));
        cancelNoUuid.Value!.ErrorCount.Should().Be(1);
        cancelNoUuid.Value.Errors[0].Should().Contain("uuid");

        var pacFail = await service.StampOrdinaryPayrollReceiptsLegacyAsync(new(1, new List<int> { recWarn.Value.Id }, "4.0", "PAC RFC receptor inválido"));
        pacFail.Value!.ErrorCount.Should().Be(1);

        var stampOk = await service.StampOrdinaryPayrollReceiptsLegacyAsync(new(1, new List<int> { recOnTime.Value.Id }, "4.0", null, "cfdi"));
        stampOk.Value!.ProcessedCount.Should().Be(1);

        var docs = await service.GetOrdinaryStampDocumentPacketsLegacyAsync(1, new List<int> { recOnTime.Value.Id });
        docs.Value!.Should().ContainSingle(d => d.HasPdf && d.HasXml && d.PdfFileName == "Recibo_501.pdf");

        var cancelOk = await service.CancelOrdinaryPayrollReceiptsLegacyAsync(new(1, new List<int> { recOnTime.Value.Id }, "03", "cfdi"));
        cancelOk.Value!.ProcessedCount.Should().Be(1);

        var aguinaldo = await service.SavePayrollAguinaldoStampRecordLegacyAsync(new(
            1, 701, 10, 30, "AG-701", "A-701", "AGU", "Ana Silva", today, 15, "REF-AG", 12000m, "nom"));
        var stampAg = await service.StampAguinaldoPayrollReceiptsLegacyAsync(new(1, new List<int> { aguinaldo.Value!.Id }, "4.0", null, "cfdi"));
        stampAg.Value!.ProcessedCount.Should().Be(1);
        var agRows = await service.QueryPayrollAguinaldoStampReportLegacyAsync(1, liquidationId: 701);
        agRows.Value!.Should().ContainSingle(x => x.StampStatus == "TIMBRADA" && x.AccountingPolicyId > 0);
    }
}
