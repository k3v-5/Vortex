using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01129EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01129EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
        {
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task PensionAlimony_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.PensionAlimonyAuthorizationRecords.Add(new PensionAlimonyAuthorizationRecord
            {
                CompanyId = CompanyOne,
                PeriodId = 202602,
                EmployeeCode = "EMP_PENS_01",
                EmployeeName = "Pedro Ramirez",
                AuthorizedAmount = 2500m,
                Status = "PENDIENTE",
                CreatedBy = "seeder"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.GetAsync("/api/v1/payroll/pension-alimony/search?EmployeeCode=EMP_PENS_01");
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var data = await searchResp.Content.ReadFromJsonAsync<PagedResult<PensionAlimonyItemDto>>(JsonOptions);
        data.Should().NotBeNull();
        var item = data!.Items.First(x => x.EmployeeCode == "EMP_PENS_01");

        var authResp = await _client.PostAsJsonAsync("/api/v1/payroll/pension-alimony/authorize",
            new AuthorizePensionAlimonyRequest(item.Id, 202602, "admin", "DETALLE"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ChristmasBonus_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.ChristmasBonusAuthorizationRecords.Add(new ChristmasBonusAuthorizationRecord
            {
                CompanyId = CompanyOne,
                PeriodId = 202612,
                EmployeeCode = "EMP_AGUIN_01",
                EmployeeName = "Laura Morales",
                CalculatedBonusAmount = 12000m,
                Status = "PENDIENTE",
                CreatedBy = "seeder"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.GetAsync("/api/v1/payroll/christmas-bonus/search?EmployeeCode=EMP_AGUIN_01");
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var data = await searchResp.Content.ReadFromJsonAsync<PagedResult<ChristmasBonusItemDto>>(JsonOptions);
        data.Should().NotBeNull();
        var item = data!.Items.First(x => x.EmployeeCode == "EMP_AGUIN_01");

        var authResp = await _client.PostAsJsonAsync("/api/v1/payroll/christmas-bonus/authorize",
            new AuthorizeChristmasBonusRequest(item.Id, 202612, "admin", "DETALLE"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SavingsBankContribution_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.SavingsBankContributionAuthorizationRecords.Add(new SavingsBankContributionAuthorizationRecord
            {
                CompanyId = CompanyOne,
                EmployeeId = 101,
                EmployeeName = "Alejandro Torres",
                RequestFolio = "SOL-AHORRO-TEST",
                FixedDeductionAmount = 300m,
                RequestedDeductionAmount = 600m,
                Status = "PENDIENTE",
                RequestedBy = "atorres",
                RequestedAtUtc = DateTime.UtcNow,
                CreatedBy = "atorres"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.GetAsync("/api/v1/treasury/accounts/savings-bank-contributions/search?RequestFolio=SOL-AHORRO-TEST");
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var data = await searchResp.Content.ReadFromJsonAsync<PagedResult<SavingsBankContributionItemDto>>(JsonOptions);
        data.Should().NotBeNull();
        var item = data!.Items.First(x => x.RequestFolio == "SOL-AHORRO-TEST");

        var authResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/savings-bank-contributions/authorize",
            new AuthorizeSavingsBankContributionRequest(item.Id, "admin"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task YardFuelSelfConsumption_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.YardFuelSelfConsumptionAuthorizationRecords.Add(new YardFuelSelfConsumptionAuthorizationRecord
            {
                CompanyId = CompanyOne,
                FuelChargeId = 8844,
                UnitEconomicNumber = "TRK-YARD-01",
                OperatorName = "Guillermo Mendez",
                ChargeDateUtc = DateTime.UtcNow,
                LitersLoaded = 500m,
                Status = "PENDIENTE",
                CreatedBy = "yard_op"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.GetAsync("/api/v1/fuel-diesel/self-consumption/authorizations/search?UnitEconomicNumber=TRK-YARD-01");
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var data = await searchResp.Content.ReadFromJsonAsync<PagedResult<YardFuelSelfConsumptionItemDto>>(JsonOptions);
        data.Should().NotBeNull();
        var item = data!.Items.First(x => x.UnitEconomicNumber == "TRK-YARD-01");

        var authResp = await _client.PostAsJsonAsync("/api/v1/fuel-diesel/self-consumption/authorizations/authorize",
            new AuthorizeYardFuelSelfConsumptionRequest(item.Id, "admin"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CommercialFreightAndSalesAgreements_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.CommercialFreightAgreementAuthorizationRecords.Add(new CommercialFreightAgreementAuthorizationRecord
            {
                CompanyId = CompanyOne,
                AgreementCode = "AGR-INTEG-01",
                BusinessUnit = "Transportes",
                CustomerId = 1,
                CustomerName = "Cliente Norte",
                FreightCost = 28000m,
                AssignedLegsCount = 3,
                Status = "PENDIENTE",
                CreatedBy = "pricing_op"
            });
            db.CommercialSalesAgreementRateChangeAuthorizationRecords.Add(new CommercialSalesAgreementRateChangeAuthorizationRecord
            {
                CompanyId = CompanyOne,
                AgreementName = "Convenio Ruta Centro",
                ModifiedByUser = "pricing_op",
                PreviousRateAmount = 12000m,
                CurrentRateAmount = 14500m,
                Status = "PENDIENTE",
                CreatedBy = "pricing_op"
            });
            await db.SaveChangesAsync();
        }

        var searchFreight = await _client.GetAsync("/api/v1/commercial-agreements-pricing/freight-agreements/authorizations/search?AgreementCode=AGR-INTEG-01");
        searchFreight.StatusCode.Should().Be(HttpStatusCode.OK);
        var freightData = await searchFreight.Content.ReadFromJsonAsync<PagedResult<CommercialFreightAgreementItemDto>>(JsonOptions);
        freightData.Should().NotBeNull();
        var freightItem = freightData!.Items.First(x => x.AgreementCode == "AGR-INTEG-01");

        var authFreight = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/freight-agreements/authorizations/authorize",
            new AuthorizeCommercialFreightAgreementRequest(freightItem.Id, "admin"));
        authFreight.StatusCode.Should().Be(HttpStatusCode.OK);

        var searchRate = await _client.GetAsync("/api/v1/commercial-agreements-pricing/sales-agreements/rate-changes/search?AgreementName=Convenio Ruta Centro");
        searchRate.StatusCode.Should().Be(HttpStatusCode.OK);
        var rateData = await searchRate.Content.ReadFromJsonAsync<PagedResult<CommercialSalesAgreementRateChangeItemDto>>(JsonOptions);
        rateData.Should().NotBeNull();
        var rateItem = rateData!.Items.First(x => x.AgreementName == "Convenio Ruta Centro");

        var authRate = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/sales-agreements/rate-changes/authorize",
            new AuthorizeSalesAgreementRateChangeRequest(rateItem.Id, "admin"));
        authRate.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
