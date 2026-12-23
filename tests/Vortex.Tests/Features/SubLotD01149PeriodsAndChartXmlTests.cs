using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01149PeriodsAndChartXmlTests
{
    private static TreasuryService CreateService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("contador");

        return new TreasuryService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IPacTimbradoService>().Object,
            NullLogger<TreasuryService>.Instance,
            new Mock<IValidator<CreateBankAccountRequest>>().Object,
            new Mock<IValidator<CreateBankMovementRequest>>().Object,
            new Mock<IValidator<ReconcileBankMovementRequest>>().Object,
            new Mock<IValidator<CreatePaymentComplementRequest>>().Object);
    }

    [Fact]
    public async Task L779_FiscalPeriods_ShouldUpsertFormatDdMmYyyyDatesAndFilterByYearMonth()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01149_Periods_{Guid.NewGuid():N}")
            .Options;
        await using var db = new VortexDbContext(options);
        var service = CreateService(db);

        var p1 = await service.UpsertElectronicAccountingFiscalPeriodLegacyAsync(
            new UpsertElectronicAccountingFiscalPeriodLegacyRequest(
                1, 2026, 11,
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                "VTX850101AAA", "1.3", false, "contador"));
        p1.IsSuccess.Should().BeTrue();
        p1.Value!.StartDateFormatted.Should().Be("01/11/2026");
        p1.Value.EndDateFormatted.Should().Be("30/11/2026");

        var filtered = await service.ListElectronicAccountingFiscalPeriodsLegacyAsync(1, 2026, 11);
        filtered.Value.Should().ContainSingle(x => x.Id == p1.Value.Id && x.CompanyRfc == "VTX850101AAA");
    }

    [Fact]
    public async Task L777AndL778_ChartAccountsAndXml_ShouldBlockMissingSatCodeFilterMovementsAndFormatCtXml()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01149_Chart_{Guid.NewGuid():N}")
            .Options;
        await using var db = new VortexDbContext(options);
        var service = CreateService(db);

        var period = await service.UpsertElectronicAccountingFiscalPeriodLegacyAsync(
            new UpsertElectronicAccountingFiscalPeriodLegacyRequest(
                1, 2026, 11,
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                "VTX850101AAA", "1.3", false, "contador"));

        await service.UpsertElectronicAccountingChartAccountLegacyAsync(
            new UpsertElectronicAccountingChartAccountLegacyRequest(1, "102-001", "Bancos", null, "102.01", 1, "D", true, "contador"));
        await service.UpsertElectronicAccountingChartAccountLegacyAsync(
            new UpsertElectronicAccountingChartAccountLegacyRequest(1, "105-001", "Clientes Sin Movimiento", null, null, 1, "D", false, "contador"));

        // Blocked when any account lacks SAT grouping code
        var blocked = await service.GenerateAndSaveElectronicAccountingChartXmlLegacyAsync(
            new GenerateElectronicAccountingChartXmlLegacyRequest(1, period.Value!.Id, null, false, "contador"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("MISSING_SAT_GROUPING_CODE");
        blocked.Error.Should().Be("se encontraron 1 Cuentas sin Código agrupador de cuentas del SAT.");

        // Fix SAT grouping code and generate CT.xml filtering only accounts with movements
        await service.UpsertElectronicAccountingChartAccountLegacyAsync(
            new UpsertElectronicAccountingChartAccountLegacyRequest(1, "105-001", "Clientes Sin Movimiento", null, "105.01", 1, "D", false, "contador"));

        var generated = await service.GenerateAndSaveElectronicAccountingChartXmlLegacyAsync(
            new GenerateElectronicAccountingChartXmlLegacyRequest(1, period.Value.Id, 1, true, "contador"));
        generated.IsSuccess.Should().BeTrue();
        generated.Value!.FileName.Should().Be("VTX850101AAA202611CT.xml");
        generated.Value.TotalAccountsIncluded.Should().Be(1);
        generated.Value.XmlPayload.Should().Contain("102-001").And.NotContain("105-001");
    }
}
