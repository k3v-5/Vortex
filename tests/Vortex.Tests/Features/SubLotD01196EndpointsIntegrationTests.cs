using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01196EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01196EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync($"/api/v1/purchase-orders/legacy/master-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/purchase-orders/legacy/supplier-purchases-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/infonavit-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/employees-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/movements-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/movements-confronta-by-date-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01196Screens()
    {
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var oc = new PurchaseOrder(CompanyOne, "OC-INT-196", 960, "Proveedor Integracion 196", 12, "Solicitante 196", 1, "Almacen", "Taller", "MXN", "ok", "seed");
            oc.AddItem(200, "FLT-196", "Filtro Aceite", 5m, 300m, 16m, "seed");
            db.PurchaseOrders.Add(oc);

            db.PayrollSuaInfonavitConfrontas.Add(new PayrollSuaInfonavitConfronta
            {
                CompanyId = CompanyOne,
                FiscalYear = 2026,
                MonthNumber = 11,
                EmployerRegistrationNumber = "Y601234510",
                EmployeeId = 961,
                EmployeeNumber = "EMP-961",
                EmployeeName = "Empleado Infonavit Int",
                Nss = "34019996100",
                InfonavitCreditNumber = "INF-961",
                InternalPayrollAmount = 1800m,
                InfonavitEbaAmount = 1950m,
                SuaEmittedAmount = 1950m,
                NetDifferenceAmount = 150m,
                DifferenceType = ConfrontaDifferenceType.DiferenciaAmortizacionInfonavit
            });

            db.ImssAffiliationMovements.Add(new ImssAffiliationMovement
            {
                CompanyId = CompanyOne,
                EmployeeId = 961,
                EmployeeCode = "EMP-961",
                EmployeeFullName = "Empleado Infonavit Int",
                Nss = "34019996100",
                MovementType = "MOD_SALARIO",
                MovementDate = nowUtc,
                DailyIntegratedSalary = 520m,
                EmployerRegistration = "Y601234510",
                Status = "ENVIADO"
            });

            await db.SaveChangesAsync();
        }

        // L1058
        var masterResp = await _client.GetAsync($"/api/v1/purchase-orders/legacy/master-report?companyId={CompanyOne}&supplierFilter=Integracion%20196");
        masterResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var master = await masterResp.Content.ReadFromJsonAsync<PurchaseMasterReportResultLegacyDto>(JsonOptions);
        master!.GrandSubtotal.Should().BeGreaterOrEqualTo(1500m);

        // L1059
        var suppResp = await _client.GetAsync($"/api/v1/purchase-orders/legacy/supplier-purchases-report?companyId={CompanyOne}&supplierId=960");
        suppResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var supp = await suppResp.Content.ReadFromJsonAsync<SupplierPurchaseReportResultLegacyDto>(JsonOptions);
        supp!.SumaTotal.Should().Be(1500m);

        // L1060
        var infResp = await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/infonavit-confronta-report?companyId={CompanyOne}&fiscalYear=2026");
        infResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var inf = await infResp.Content.ReadFromJsonAsync<InfonavitConfrontaReportResultLegacyDto>(JsonOptions);
        inf!.ImssRowsCount.Should().BeGreaterOrEqualTo(1);

        // L1061
        var empResp = await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/employees-confronta-report?companyId={CompanyOne}&employeeSearch=EMP-961");
        empResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var emp = await empResp.Content.ReadFromJsonAsync<EmployeeConfrontaReportResultLegacyDto>(JsonOptions);
        emp!.SuaCount.Should().Be(1);

        // L1062 & L1063
        var movResp = await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/movements-confronta-report?companyId={CompanyOne}&movementType=MOD_SALARIO");
        movResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var mov = await movResp.Content.ReadFromJsonAsync<MovementConfrontaReportResultLegacyDto>(JsonOptions);
        mov!.ImssMovementsCount.Should().BeGreaterOrEqualTo(1);

        var movDateResp = await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/movements-confronta-by-date-report?companyId={CompanyOne}&movementType=MOD_SALARIO");
        movDateResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
