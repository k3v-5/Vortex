// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01131EndpointsIntegrationTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01131EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01131EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task L668_ProfitSharing_AuthorizeEndpoint_ReturnsSuccess()
    {
        int ptuId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var ptu = new ProfitSharingAuthorizationRecord
            {
                CompanyId = CompanyOne,
                PeriodId = 2026,
                EmployeeNumber = "EMP-INT-001",
                EmployeeName = "ROBERTO ESCOBAR",
                TaxableProfitAmount = 18000.0000m,
                ExemptProfitAmount = 3000.0000m,
                WithholdingTaxAmount = 2500.0000m,
                NetProfitSharingAmount = 18500.0000m,
                TotalWorkedDays = 365.0000m,
                AccruedSalary = 360000.0000m,
                Status = "PENDIENTE",
                AuthorizationType = "DETALLE"
            };
            db.ProfitSharingAuthorizationRecords.Add(ptu);
            await db.SaveChangesAsync();
            ptuId = ptu.Id;
        }

        var payload = new AuthorizeProfitSharingRequestDto(CompanyOne, 2026, "DETALLE", new List<int>(), "admin");
        var response = await _client.PostAsJsonAsync("/api/v1/payroll/brw-autorizar-ptu/authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L669_OperatorPerDiem_AuthorizeEndpoint_ReturnsSuccess()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var viatico = new OperatorPerDiemTravelExpenseAuthorizationRecord
            {
                CompanyId = CompanyOne,
                VoucherFolio = 7701,
                AdditionalDepositRequestId = 501,
                EmployeeNumber = "OP-INT-01",
                OperatorName = "MANUEL HERNANDEZ",
                ExpenseConcept = "VIATICOS DE RUTA INT",
                RequestedAmount = 4000.0000m,
                Status = "REGISTRADA"
            };
            db.OperatorPerDiemTravelExpenseAuthorizationRecords.Add(viatico);
            await db.SaveChangesAsync();
        }

        var payload = new AuthorizeOperatorPerDiemBatchRequestDto(
            CompanyOne,
            new List<OperatorPerDiemBatchActionItemDto> { new(7701, 501, 4000.0000m) },
            "admin_user",
            "USER_1"
        );
        var response = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/autorizar-viaticos-operadores/authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L670_DieselFuelVoucher_AuthorizeEndpoint_ReturnsSuccess()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var voucher = new DieselFuelVoucherAuthorizationRecord
            {
                CompanyId = CompanyOne,
                VoucherId = 6601,
                ProviderName = "ESTACION DIESEL INT",
                RelatedTripLogFolio = "BIT-INT-01",
                UnitNumber = "TR-888",
                OperatorCode = "OP-88",
                OperatorName = "LUCAS VAZQUEZ",
                RequestingOperatorName = "LUCAS VAZQUEZ",
                HologramCode = "HOLO-INT-01",
                FuelType = "DIESEL",
                RequestedLiters = 500.0000m,
                VoucherAmount = 12500.0000m,
                Comments = "CARGA PROGRAMADA",
                Status = "PENDIENTE"
            };
            db.DieselFuelVoucherAuthorizationRecords.Add(voucher);
            await db.SaveChangesAsync();
        }

        var payload = new AuthorizeDieselFuelVoucherRequestDto(CompanyOne, 6601, "diesel@vortex.internal", "admin_diesel");
        var response = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/autorizar-vales-diesel/authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L671_GeneralLedgerAuxiliary_SearchEndpoint_ReturnsSuccess()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var row = new GeneralLedgerAuxiliaryInquiryRecord
            {
                CompanyId = CompanyOne,
                AccountNumber = "1102-001",
                AccountName = "BANCOS NACIONALES",
                VoucherDate = DateTime.UtcNow,
                VoucherNumber = "POL-INT-01",
                VoucherType = "DIARIO",
                PolicyOrigin = "SISTEMAS",
                Reference = "REF-INT-01",
                Concept = "INTEGRACION SISTEMA",
                BeneficiaryName = "BANCO VORTEX",
                InitialBalance = 50000.0000m,
                DebitAmount = 10000.0000m,
                CreditAmount = 0.0000m,
                RunningBalance = 60000.0000m,
                ReportToken = "TOK-INT-01",
                PolicyStatus = "ACTIVA"
            };
            db.GeneralLedgerAuxiliaryInquiryRecords.Add(row);
            await db.SaveChangesAsync();
        }

        var payload = new GeneralLedgerAuxiliaryFilterRequestDto(CompanyOne, AccountStart: "1102-000", AccountEnd: "1102-999");
        var response = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/brw-auxiliar-contable/search", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L672_SystemHelpDocumentation_GetSectionsEndpoint_ReturnsSuccess()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var doc = new SystemModuleHelpDocumentationRecord
            {
                CompanyId = CompanyOne,
                PageReference = "brwAyuda.aspx",
                SectionTitle = "Introducción al Módulo de Ayuda",
                ContentType = "TEXTO",
                TextContent = "Documentación integral del sistema Vortex.",
                FileName = "help.pdf",
                FileToken = "TOK-HELP-INT",
                AssistantId = "asst_help_int",
                SortOrder = 1,
                IsActive = true
            };
            db.SystemModuleHelpDocumentationRecords.Add(doc);
            await db.SaveChangesAsync();
        }

        var payload = new SystemModuleHelpRequestDto(CompanyOne, "brwAyuda.aspx");
        var response = await _client.PostAsJsonAsync("/api/v1/corporate-governance/documentation/sections", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L673_FreightOrderInvoiceAttachment_AttachEndpoint_ReturnsSuccess()
    {
        var payload = new AttachOrderToInvoiceRequestDto(CompanyOne, 8001, 9501, "admin_billing");
        var response = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/freight-order-attachments/attach", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
