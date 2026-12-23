using System;
using System.Collections.Generic;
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
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01104TicketsParityTests
{
    private static (ServiceDeskService service, VortexDbContext db) CreateServiceDeskHarness()
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01104_Tickets_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);

        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IServiceDeskPolicy>(It.IsAny<int>()))
            .Returns(new ServiceDeskDefaultPolicy());

        return (new ServiceDeskService(db, policyMock.Object), db);
    }

    [Fact]
    public async Task CreateLegacySupportTicket_ShouldValidatePriorityAndPersistMetadataAndAttachments()
    {
        var (service, db) = CreateServiceDeskHarness();
        await using var _ = db;

        var invalid = await service.CreateLegacySupportTicketAsync(
            new CreateLegacySupportTicketRequest(1, "Falla CFDI", "Detalle", 0, true), "USR_SUP");
        invalid.IsSuccess.Should().BeFalse();

        var b64 = Convert.ToBase64String(new byte[] { 1, 2, 3, 4 });
        var created = await service.CreateLegacySupportTicketAsync(
            new CreateLegacySupportTicketRequest(
                1, "Error Carta Porte", "No genera XML", 1, false, "OPER_SOPORTE",
                new[] { new LegacyTicketAttachmentUploadDto("CAPTURA", "error.png", b64) }),
            "OPER_SOPORTE");

        created.IsSuccess.Should().BeTrue();
        created.Value.Priority.Should().Be("CriticaSLA");
        created.Value.IsVisibleToClient.Should().BeFalse();
        created.Value.OriginScreen.Should().Be("abcTicket");
        created.Value.AttachmentsCount.Should().Be(1);
    }

    [Fact]
    public async Task CreateLegacyTiTicket_ShouldEvaluateEmailNotificationRuleDynamically()
    {
        var (service, db) = CreateServiceDeskHarness();
        await using var _ = db;

        var withoutParam = await service.CreateLegacyTiTicketAsync(
            new CreateLegacyTiTicketRequest(1, "Impresora offline", "Sin red", "Ana Ruiz", "Trafico", "PC-TRAF-04"), "USR");
        withoutParam.IsSuccess.Should().BeTrue();
        withoutParam.Value.EmailNotificationQueued.Should().BeFalse();
        withoutParam.Value.OriginScreen.Should().Be("abcTicketTI");

        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "BTN_CREAR_TICKET_TI_NOTIFICA_CORREO",
            ParameterName = "Notifica correo TI",
            ParameterValue = "1"
        });
        await db.SaveChangesAsync();

        var b64 = Convert.ToBase64String(new byte[] { 0x25, 0x50, 0x44, 0x46 });
        var withParam = await service.CreateLegacyTiTicketAsync(
            new CreateLegacyTiTicketRequest(
                1, "VPN caída", "Error TLS", "Luis Soto", "Sistemas", "LAP-09", "luis", "luis@vortex.local",
                new[] { new LegacyTicketAttachmentUploadDto("LOG", "vpn.pdf", b64) }),
            "luis");
        withParam.IsSuccess.Should().BeTrue();
        withParam.Value.EmailNotificationQueued.Should().BeTrue();
        withParam.Value.EmailNotificationRuleCode.Should().Be("BTN_CREAR_TICKET_TI_NOTIFICA_CORREO");
        withParam.Value.AttachmentsCount.Should().Be(1);
        db.ServiceDeskTaskAttachmentDetails.Should().ContainSingle(d => d.DocumentType == "LOG" && d.FileExtension == ".pdf");
    }
}

[Collection("ApiIntegrationTests")]
public class SubLotD01104EndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01104EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    [InlineData("/api/v1/driver-settlement-payroll/legacy/treasury-layout/bank-accounts")]
    [InlineData("/api/v1/driver-settlement-payroll/legacy/treasury-layout/items")]
    [InlineData("/api/v1/specialized-payroll/legacy/alimony-treasury/items")]
    [InlineData("/api/v1/specialized-payroll/legacy/alimony-treasury/bank-accounts")]
    [InlineData("/api/v1/service-desk/legacy/support-tickets")]
    public async Task D01104_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(badReq)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        (await _client.SendAsync(okReq)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01104_HttpRoundtrip_ShouldValidateInputs_AndPersistTicketsAndDeposits()
    {
        var badTicket = await _client.PostAsJsonAsync(
            "/api/v1/service-desk/legacy/support-tickets?companyId=1",
            new CreateLegacySupportTicketRequest(1, "Sin prioridad", "Detalle", 0, true));
        badTicket.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okTicket = await _client.PostAsJsonAsync(
            "/api/v1/service-desk/legacy/support-tickets?companyId=1",
            new CreateLegacySupportTicketRequest(1, "Ticket HTTP D01104", "Prueba soporte", 2, true));
        okTicket.StatusCode.Should().Be(HttpStatusCode.OK);

        var okTi = await _client.PostAsJsonAsync(
            "/api/v1/service-desk/legacy/ti-tickets?companyId=1",
            new CreateLegacyTiTicketRequest(1, "Ticket TI HTTP", "Mouse", "Juan", "Trafico", "PC-01"));
        okTi.StatusCode.Should().Be(HttpStatusCode.OK);

        var listTickets = await _client.GetFromJsonAsync<List<LegacySupportTicketDto>>(
            "/api/v1/service-desk/legacy/support-tickets?companyId=1", JsonOptions);
        listTickets.Should().Contain(t => t.Title == "Ticket HTTP D01104" && t.OriginScreen == "abcTicket");
        listTickets.Should().Contain(t => t.Title == "Ticket TI HTTP" && t.OriginScreen == "abcTicketTI");

        var bankAccounts = await _client.GetFromJsonAsync<List<SettlementTreasuryBankAccountOptionDto>>(
            "/api/v1/driver-settlement-payroll/legacy/treasury-layout/bank-accounts?companyId=1", JsonOptions);
        bankAccounts.Should().NotBeNull();
        if (bankAccounts!.Count > 0)
        {
            var bankId = bankAccounts[0].BankAccountId;
            var staged = await _client.PostAsJsonAsync(
                "/api/v1/driver-settlement-payroll/legacy/treasury-layout/stage?companyId=1",
                new StageSettlementTreasuryItemRequest(
                    1, SettlementTreasuryScopes.Fiscal, 9910, "LI", 88, "OP HTTP", "LIQ-HTTP-9910",
                    2500.00m, "MXN", 12, bankAccounts[0].BankName, "0123456789", "012180001234567891"));
            staged.StatusCode.Should().Be(HttpStatusCode.OK);
            var stagedDto = await staged.Content.ReadFromJsonAsync<SettlementTreasuryDepositItemDto>(JsonOptions);

            var badCheck = await _client.PostAsJsonAsync(
                "/api/v1/driver-settlement-payroll/legacy/treasury-layout/save-reference?companyId=1",
                new SaveSettlementDepositReferenceRequest(
                    1, SettlementTreasuryScopes.Fiscal, bankId, stagedDto!.DepositItemId, "REF-BAD-CHK", "02", null));
            badCheck.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        var stageAlimony = await _client.PostAsJsonAsync(
            "/api/v1/specialized-payroll/legacy/alimony-treasury/stage?companyId=1",
            new StageAlimonyTreasuryDepositRequest(
                1, 7701, "OPERADOR ALIM", "BENEF ALIM", "OF-HTTP", 12, "BBVA", "SEM-10", 10, 1200.00m));
        stageAlimony.StatusCode.Should().Be(HttpStatusCode.OK);
        var alimonyDto = await stageAlimony.Content.ReadFromJsonAsync<AlimonyTreasuryDepositItemDto>(JsonOptions);

        var saveAlimonyRef = await _client.PostAsJsonAsync(
            "/api/v1/specialized-payroll/legacy/alimony-treasury/references?companyId=1",
            new SaveAlimonyTreasuryReferencesRequest(1, new[] { alimonyDto!.Id }, "REF-ALIM-HTTP"));
        saveAlimonyRef.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
