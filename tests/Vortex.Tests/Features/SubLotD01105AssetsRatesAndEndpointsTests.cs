using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01105AssetsAndRatesTests
{
    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options, tenantMock.Object);
    }

    [Fact]
    public async Task UnitAssetTypesAndSupportTypes_ShouldNormalizeValidateAndBlockDuplicates()
    {
        await using var db = CreateDb("SubLotD01105_Cats");
        var services = new ServiceCollection();
        services.AddTransient<DefaultDriverSettlementPayrollPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPayrollPolicy>();
        var sp = services.BuildServiceProvider();

        var fleetSvc = new FleetEquipmentTaxonomyService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<FleetEquipmentTaxonomyService>.Instance);

        var settlementSvc = new DriverSettlementPayrollService(
            db,
            new TenantPolicyProvider(sp),
            new CreateDriverPayrollSettlementDtoValidator(),
            new AuthorizeDriverPayrollSettlementDtoValidator(),
            new RevokeDriverPayrollSettlementDtoValidator(),
            new CancelDriverPayrollSettlementDtoValidator(),
            new AddSettlementBonusDtoValidator(),
            new AddSettlementExpenseDtoValidator(),
            new AuditSettlementDocumentDtoValidator(),
            new GenerateBankBatchDtoValidator());

        var badSub = await fleetSvc.SaveUnitAssetTypeLegacyAsync(
            1, new SaveUnitAssetTypeCatalogRequest(null, 1, "TRAC", "Tractocamion", "INVALIDO", "Unidad motriz"), "ADMIN");
        badSub.IsSuccess.Should().BeFalse();

        var createdAsset = await fleetSvc.SaveUnitAssetTypeLegacyAsync(
            1, new SaveUnitAssetTypeCatalogRequest(null, 1, " trac ", "Tractocamion", "conmotor", "Unidad motriz"), "ADMIN");
        createdAsset.IsSuccess.Should().BeTrue();
        createdAsset.Value.Code.Should().Be("TRAC");
        createdAsset.Value.SubType.Should().Be("CONMOTOR");

        var dupAsset = await fleetSvc.SaveUnitAssetTypeLegacyAsync(
            1, new SaveUnitAssetTypeCatalogRequest(null, 1, "TRAC", "Otro", "ARRASTRE", "Desc"), "ADMIN");
        dupAsset.IsSuccess.Should().BeFalse();
        dupAsset.ErrorCode.Should().Be("DUPLICATE_CODE");

        var delAsset = await fleetSvc.DeleteUnitAssetTypeLegacyAsync(1, createdAsset.Value.Id, "ADMIN");
        delAsset.IsSuccess.Should().BeTrue();

        var recreated = await fleetSvc.SaveUnitAssetTypeLegacyAsync(
            1, new SaveUnitAssetTypeCatalogRequest(null, 1, "TRAC", "Tractocamion Nuevo", "ARRASTRE", "Remolque"), "ADMIN");
        recreated.IsSuccess.Should().BeTrue();

        var support1 = await settlementSvc.SaveSettlementSupportTypeLegacyAsync(
            1, new SaveSettlementSupportTypeRequest(null, 1, " ap01 ", " apoyo alimentos ruta ", null), "ADMIN");
        support1.IsSuccess.Should().BeTrue();
        support1.Value.Code.Should().Be("AP01");
        support1.Value.ConceptDescription.Should().Be("APOYO ALIMENTOS RUTA");

        var dupSupport = await settlementSvc.SaveSettlementSupportTypeLegacyAsync(
            1, new SaveSettlementSupportTypeRequest(null, 1, "ap01", "Duplicado", null), "ADMIN");
        dupSupport.IsSuccess.Should().BeFalse();
        dupSupport.ErrorCode.Should().Be("DUPLICATE_CODE");

        var delSupport = await settlementSvc.DeleteSettlementSupportTypeLegacyAsync(1, support1.Value.Id, "ADMIN");
        delSupport.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task CurrencyRatesAndAverageHouses_ShouldUseDecimalPrecisionAndRecalculateMasterAverage()
    {
        await using var db = CreateDb("SubLotD01105_FX");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var treasurySvc = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var day1 = new DateTime(2026, 6, 15, 14, 0, 0, DateTimeKind.Utc);
        var rate1 = await treasurySvc.SaveDailyCurrencyRateLegacyAsync(
            new SaveDailyCurrencyRateLegacyRequest(null, 1, day1, 19.8750m, 20.1250m, 19.6250m, 19.8000m, 19.9100m, 19.8850m, "TESORERO"));
        rate1.IsSuccess.Should().BeTrue();
        rate1.Value.FixRate.Should().Be(19.9100m);

        var dupDay = await treasurySvc.SaveDailyCurrencyRateLegacyAsync(
            new SaveDailyCurrencyRateLegacyRequest(null, 1, day1.Date.AddHours(2), 19.9000m, 20.1000m, 19.7000m, 19.8500m, 19.9200m, 19.9000m, "TESORERO"));
        dupDay.IsSuccess.Should().BeFalse();
        dupDay.ErrorCode.Should().Be("DUPLICATE_DATE");

        var header = await treasurySvc.SaveAverageExchangeRateHeaderLegacyAsync(
            new SaveAverageExchangeRateHeaderRequest(null, 1, day1, "TC-JUN-15", null, "TESORERO"));
        header.IsSuccess.Should().BeTrue();
        header.Value.AverageExchangeRate.Should().Be(0m);

        var h1 = await treasurySvc.SaveExchangeHouseRateItemLegacyAsync(
            new SaveExchangeHouseRateItemRequest(null, 1, header.Value.Id, day1, "Banorte", 19.8500m, "TESORERO"));
        h1.IsSuccess.Should().BeTrue();
        h1.Value.AverageExchangeRate.Should().Be(19.8500m);

        var h2 = await treasurySvc.SaveExchangeHouseRateItemLegacyAsync(
            new SaveExchangeHouseRateItemRequest(null, 1, header.Value.Id, day1, "Monex", 20.1500m, "TESORERO"));
        h2.IsSuccess.Should().BeTrue();
        h2.Value.AverageExchangeRate.Should().Be(20.0000m);

        var dupHouse = await treasurySvc.SaveExchangeHouseRateItemLegacyAsync(
            new SaveExchangeHouseRateItemRequest(null, 1, header.Value.Id, day1, "BANORTE", 20.5000m, "TESORERO"));
        dupHouse.IsSuccess.Should().BeFalse();
        dupHouse.ErrorCode.Should().Be("DUPLICATE_HOUSE");

        var h3 = await treasurySvc.SaveExchangeHouseRateItemLegacyAsync(
            new SaveExchangeHouseRateItemRequest(null, 1, header.Value.Id, day1, "CiBanco", 20.0300m, "TESORERO"));
        h3.IsSuccess.Should().BeTrue();
        h3.Value.AverageExchangeRate.Should().Be(20.0100m);

        var banorteItem = h3.Value.ExchangeHouses[0];
        var afterDelHouse = await treasurySvc.DeleteExchangeHouseRateItemLegacyAsync(1, header.Value.Id, banorteItem.Id, "TESORERO");
        afterDelHouse.IsSuccess.Should().BeTrue();
        afterDelHouse.Value.AverageExchangeRate.Should().Be(20.0900m);

        var delHeader = await treasurySvc.DeleteAverageExchangeRateHeaderLegacyAsync(1, header.Value.Id, "TESORERO");
        delHeader.IsSuccess.Should().BeTrue();
    }
}

[Collection("ApiIntegrationTests")]
public class SubLotD01105EndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01105EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = 1
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/service-desk/legacy/ti-tickets/assignees")]
    [InlineData("/api/v1/workforce-attendance/time-off/legacy")]
    [InlineData("/api/v1/workforce-attendance/time-off/legacy/authorizer-emails")]
    [InlineData("/api/v1/fleet-taxonomy/legacy/unit-asset-types")]
    [InlineData("/api/v1/driver-settlement-payroll/legacy/support-types")]
    [InlineData("/api/v1/treasury/accounts/legacy/exchange-rates")]
    [InlineData("/api/v1/treasury/accounts/legacy/average-exchange-rates")]
    public async Task D01105_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(badReq)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        (await _client.SendAsync(okReq)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01105_HttpRoundtrip_ShouldValidateInputs_AndPersistEntities()
    {
        var badAsset = await _client.PostAsJsonAsync(
            "/api/v1/fleet-taxonomy/legacy/unit-asset-types?companyId=1",
            new SaveUnitAssetTypeCatalogRequest(null, 1, "", "Nombre", "INVALID", ""));
        badAsset.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okAsset = await _client.PostAsJsonAsync(
            "/api/v1/fleet-taxonomy/legacy/unit-asset-types?companyId=1",
            new SaveUnitAssetTypeCatalogRequest(null, 1, "REM-D105", "Caja Seca", "ARRASTRE", "53 pies"));
        okAsset.StatusCode.Should().Be(HttpStatusCode.OK);
        var assetDto = await okAsset.Content.ReadFromJsonAsync<UnitAssetTypeCatalogDto>(JsonOptions);
        assetDto!.SubType.Should().Be("ARRASTRE");

        var okSupport = await _client.PostAsJsonAsync(
            "/api/v1/driver-settlement-payroll/legacy/support-types?companyId=1",
            new SaveSettlementSupportTypeRequest(null, 1, "sup-105", "Apoyo Peaje Extra", null));
        okSupport.StatusCode.Should().Be(HttpStatusCode.OK);
        var supDto = await okSupport.Content.ReadFromJsonAsync<SettlementSupportTypeDto>(JsonOptions);
        supDto!.Code.Should().Be("SUP-105");
        supDto.ConceptDescription.Should().Be("APOYO PEAJE EXTRA");

        var avgHeaderResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/average-exchange-rates?companyId=1",
            new SaveAverageExchangeRateHeaderRequest(null, 1, new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc), "AVG-D105", null));
        avgHeaderResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var avgHeader = await avgHeaderResp.Content.ReadFromJsonAsync<AverageExchangeRateHeaderDto>(JsonOptions);

        var houseResp = await _client.PostAsJsonAsync(
            $"/api/v1/treasury/accounts/legacy/average-exchange-rates/{avgHeader!.Id}/houses?companyId=1",
            new SaveExchangeHouseRateItemRequest(null, 1, avgHeader.Id, new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc), "Intercam", 19.7500m));
        houseResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedHeader = await houseResp.Content.ReadFromJsonAsync<AverageExchangeRateHeaderDto>(JsonOptions);
        updatedHeader!.AverageExchangeRate.Should().Be(19.7500m);

        var createTicket = await _client.PostAsJsonAsync(
            "/api/v1/service-desk/legacy/ti-tickets?companyId=1",
            new CreateLegacyTiTicketRequest(1, "Ticket D01105", "Prueba detalle", "Luis", "TI", "WS-10"));
        createTicket.StatusCode.Should().Be(HttpStatusCode.OK);
        var ticketDto = await createTicket.Content.ReadFromJsonAsync<LegacySupportTicketDto>(JsonOptions);

        var saveDetail = await _client.PostAsJsonAsync(
            $"/api/v1/service-desk/legacy/ti-tickets/{ticketDto!.TicketId}/detail?companyId=1",
            new SaveLegacyTiTicketDetailRequest(ticketDto.TicketId, 1, "Ticket D01105 Updated", "Con SLA N2", DateTime.UtcNow.Date.AddDays(1), null, "admin", 3, "N2"));
        saveDetail.StatusCode.Should().Be(HttpStatusCode.OK);

        var uploadAtt = await _client.PostAsJsonAsync(
            $"/api/v1/service-desk/legacy/ti-tickets/{ticketDto.TicketId}/attachments?companyId=1",
            new UploadLegacyTiTicketAttachmentRequest(ticketDto.TicketId, 1, "log.txt", "LOG", Convert.ToBase64String(new byte[] { 65, 66, 67 })));
        uploadAtt.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
