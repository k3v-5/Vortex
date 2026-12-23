using System;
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
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01112ExchangeAndUniformEndpointsTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01112ExchangeAndUniformEndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private static VortexDbContext CreateInMemoryDb(string prefix)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task L555_AbcUnidadesParaIntercambio_ShouldCrudTractoAndCajaAndEnforceUniqueness()
    {
        await using var db = CreateInMemoryDb("D01112_Exchange");
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ITrailerInterchangePolicy>(It.IsAny<int>()))
            .Returns(new DefaultTrailerInterchangePolicy());

        var service = new TrailerInterchangeService(
            db,
            policyMock.Object,
            new CreateTrailerInterchangeValidator(),
            new AddTrailerDamageValidator(),
            new CreateTrailerLineOwnerValidator(),
            new RegisterYardMovementValidator(),
            new RegisterAuthorizedTractorValidator());

        var badAxles = await service.SaveExchangeUnitCatalogLegacyAsync(
            new SaveTrailerExchangeUnitCatalogRequest(0, CompanyOne, "TRACTO 3 EJES", 25, "TRACTO"),
            "patio_admin");
        badAxles.IsSuccess.Should().BeFalse();
        badAxles.ErrorCode.Should().Be("VALIDATION_ERROR");

        var tracto = await service.SaveExchangeUnitCatalogLegacyAsync(
            new SaveTrailerExchangeUnitCatalogRequest(0, CompanyOne, "TRACTO QUINTA RUEDA", 6, "TRACTO", "Patio principal"),
            "patio_admin");
        tracto.IsSuccess.Should().BeTrue();
        tracto.Value!.AxleCount.Should().Be(6);

        var dup = await service.SaveExchangeUnitCatalogLegacyAsync(
            new SaveTrailerExchangeUnitCatalogRequest(0, CompanyOne, "TRACTO QUINTA RUEDA", 6, "TRACTO"),
            "patio_admin");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        var otherTenantGet = await service.GetExchangeUnitCatalogByIdLegacyAsync(CompanyTwo, tracto.Value.Id);
        otherTenantGet.IsSuccess.Should().BeFalse();
        otherTenantGet.ErrorCode.Should().Be("NOT_FOUND");

        var del = await service.DeleteExchangeUnitCatalogLegacyAsync(CompanyOne, tracto.Value.Id, "patio_admin");
        del.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L559_AbcUniformesTallasConfig_ShouldEnforceCompanySizeMatrixAndDynamicPolicyCycle()
    {
        await using var db = CreateInMemoryDb("D01112_UniformSizes");
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IUniformPolicy>(CompanyOne)).Returns(new DefaultUniformPolicy());
        policyMock.Setup(p => p.GetPolicy<IUniformPolicy>(CompanyTwo)).Returns(new StrictProfileUniformPolicy());

        var service = new EmployeeUniformService(
            db,
            policyMock.Object,
            NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(),
            new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(),
            new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        (await service.SaveUniformSizeConfigCatalogLegacyAsync(new SaveUniformSizeConfigurationRequest(0, CompanyOne, "CAMISA", "M", "Mediana", 1), "rh")).IsSuccess.Should().BeTrue();
        (await service.SaveUniformSizeConfigCatalogLegacyAsync(new SaveUniformSizeConfigurationRequest(0, CompanyOne, "PANTALON", "32", "Talla 32", 1), "rh")).IsSuccess.Should().BeTrue();

        var summary1 = await service.GetUniformSizeConfigCatalogLegacyAsync(CompanyOne);
        var summary2 = await service.GetUniformSizeConfigCatalogLegacyAsync(CompanyTwo);
        summary1.Value!.DefaultIssuanceCycleMonths.Should().Be(6);
        summary2.Value!.DefaultIssuanceCycleMonths.Should().Be(4);
        summary1.Value.Sizes.Should().HaveCount(2);

        var badProfile = await service.SaveUniformProfileConfigLegacyAsync(
            new SaveEmployeeUniformProfileRequest(1001, "EMP-1001", "Mario Perez", "OPERACIONES", "XXG", "32", "27", "G", "G", null, CompanyOne),
            "rh");
        badProfile.IsSuccess.Should().BeFalse();
        badProfile.ErrorCode.Should().Be("VALIDATION_ERROR");

        var validProfile = await service.SaveUniformProfileConfigLegacyAsync(
            new SaveEmployeeUniformProfileRequest(1001, "EMP-1001", "Mario Perez", "OPERACIONES", "M", "32", "27", "G", "G", null, CompanyOne),
            "rh");
        validProfile.IsSuccess.Should().BeTrue();
        validProfile.Value!.ShirtSize.Should().Be("M");

        var deleted = await service.DeleteUniformProfileConfigLegacyAsync(CompanyOne, 1001, "rh");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData("/api/v1/fleet/units/legacy/landfill")]
    [InlineData("/api/v1/trailer-interchange/legacy/exchange-units")]
    [InlineData("/api/v1/employee-uniforms/tallas-config/sizes")]
    public async Task D01112_HttpEndpoints_ShouldRejectZeroCompanyId_AndReturnOkWhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(badReq)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId={CompanyOne}");
        okReq.Headers.Add("X-Company-Id", $"{CompanyOne}");
        (await _client.SendAsync(okReq)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01112_HttpRoundtrip_ShouldValidateMasterCfdiLandfillExchangeAndUniforms()
    {
        var sfx = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        var cfdiResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/cfdi-stamping?companyId={CompanyOne}",
            new SaveUnitCfdiStampingLegacyRequest(0, CompanyOne, $"CF-{sfx}", $"VINCF{sfx}", $"PC-{sfx}", "TRACTOCAMION", "FIFTH WHEEL", "T3S2", "TPAF01", $"PRM-{sfx}", 52000m, "QUALITAS", $"POL-{sfx}", "PROPIETARIO HTTP"));
        cfdiResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cfdiDto = await cfdiResp.Content.ReadFromJsonAsync<UnitCfdiStampingLegacyDto>(JsonOptions);

        var masterResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/master-profile?companyId={CompanyOne}",
            new SaveUnitMasterProfileLegacyRequest(cfdiDto!.UnitId, CompanyOne, "EST-HTTP", "GPS", 150m, true, $"TEN-{sfx}", 2026, 3800m, InsuranceCoverage: "AMPLIA",
                PeriodicVerifications: [new("ENVIRONMENTAL", 1, "S1", $"V1-{sfx}", DateTime.UtcNow, null, true)]));
        masterResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var fuelResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/general/{cfdiDto.UnitId}/fuel-efficiency?companyId={CompanyOne}",
            new SaveUnitGeneralFuelEfficiencyRequest(cfdiDto.UnitId, CompanyOne, 2.90m, 3.70m, 4));
        fuelResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var lfResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/landfill?companyId={CompanyOne}",
            new SaveUnitLandfillLegacyRequest(0, CompanyOne, $"LF-{sfx}", $"VINLF{sfx}", $"PL-{sfx}", "TRACTOCAMION", "COMPACTADOR", "PESADO", "MACK", "GRANITE", 2024, IsInWorkshop: false));
        lfResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var lfDto = await lfResp.Content.ReadFromJsonAsync<UnitLandfillLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/fleet/units/legacy/landfill/{lfDto!.UnitId}/workshop-status?companyId={CompanyOne}&isInWorkshop=true", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/fleet/units/legacy/landfill/{lfDto.UnitId}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync($"/api/v1/trailer-interchange/legacy/exchange-units?companyId={CompanyOne}",
            new SaveTrailerExchangeUnitCatalogRequest(0, CompanyOne, "", 0, "INVALID")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var exResp = await _client.PostAsJsonAsync($"/api/v1/trailer-interchange/legacy/exchange-units?companyId={CompanyOne}",
            new SaveTrailerExchangeUnitCatalogRequest(0, CompanyOne, $"CAJA53-{sfx}", 2, "CAJA"));
        exResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var exDto = await exResp.Content.ReadFromJsonAsync<TrailerExchangeUnitCatalogDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/trailer-interchange/legacy/exchange-units/{exDto!.Id}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        var szResp = await _client.PostAsJsonAsync($"/api/v1/employee-uniforms/tallas-config/sizes?companyId={CompanyOne}",
            new SaveUniformSizeConfigurationRequest(0, CompanyOne, "CAMISA", $"S{sfx[..3]}", "Talla HTTP", 5));
        szResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var szDto = await szResp.Content.ReadFromJsonAsync<UniformSizeConfigurationItemDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/employee-uniforms/tallas-config/sizes/{szDto!.Id}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
