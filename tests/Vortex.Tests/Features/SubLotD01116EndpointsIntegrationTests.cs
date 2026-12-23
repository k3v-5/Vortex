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
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01116EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01116EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Http_D01116_AllFiveModules_ShouldEnforceAuthRulesAndTenantIsolation()
    {
        using var unauthClient = _factory.CreateClient();
        (await unauthClient.GetAsync($"/api/v1/travel-expenses/legacy/expense-concepts?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/treasury-reconciliation/legacy/viaticos-layout/deposits?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/telecom/legacy/mobile-access?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/system-administration/legacy/about?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/corporate-security/legacy/password-update/context/1?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        int workerId;
        int bankAccountId;
        int advanceId;
        int testUserId;
        var suffix = Guid.NewGuid().ToString("N")[..6];

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var emp = new Employee(0, CompanyOne, $"EV-{suffix}", "Raul", null, "Perez", null, "PER800101AA1", "PER800101HDFRN01", "OPERADOR", $"r{suffix}@vortex-logistics.com", "5511223344");
            db.Employees.Add(emp);

            var worker = new EmployeeMaster
            {
                CompanyId = CompanyOne,
                EmployeeNumber = $"WM-{suffix}",
                FirstName = "Raul",
                LastName = "Perez",
                FullName = $"Raul Perez {suffix}",
                WorkerType = "OPERADOR",
                EmploymentStatus = "ACTIVE"
            };
            db.EmployeeMasters.Add(worker);

            var bank = new BankAccount
            {
                CompanyId = CompanyOne,
                BankName = "BBVA",
                AccountNumber = $"019{suffix}",
                Clabe = $"01218000019{suffix}",
                Currency = "MXN",
                Alias = $"BBVA-{suffix}",
                IsActive = true
            };
            db.BankAccounts.Add(bank);

            var sysUser = new SystemUser(0, $"u_{suffix}", $"u_{suffix}@vortex-logistics.com", $"Usuario {suffix}", new Pbkdf2PasswordHasher().HashPassword("InitPass#1"), CompanyOne, isSuperAdmin: false);
            db.SystemUsers.Add(sysUser);
            await db.SaveChangesAsync();

            workerId = worker.Id;
            bankAccountId = bank.Id;
            testUserId = sysUser.Id;

            var sameTpl = new TreasuryLayoutTemplate
            {
                CompanyId = CompanyOne,
                BankId = bankAccountId,
                BankCode = "012",
                BankName = "BBVA",
                LayoutName = $"BBVA H2H {suffix}",
                TreasuryType = "VIATICOS",
                IsSameBank = true,
                FileExtension = "txt",
                FieldDelimiter = "|",
                IncludeHeader = true,
                IncludeSummary = true
            };
            var interTpl = new TreasuryLayoutTemplate
            {
                CompanyId = CompanyOne,
                BankId = bankAccountId,
                BankCode = "012",
                BankName = "BBVA",
                LayoutName = $"BBVA SPEI {suffix}",
                TreasuryType = "VIATICOS",
                IsSameBank = false,
                FileExtension = "txt",
                FieldDelimiter = "|",
                IncludeHeader = true,
                IncludeSummary = true
            };
            db.TreasuryLayoutTemplates.AddRange(sameTpl, interTpl);
            db.BankAccountTreasuryProfiles.Add(new BankAccountTreasuryProfile
            {
                CompanyId = CompanyOne,
                BankAccountId = bankAccountId,
                BankCatalogId = bankAccountId,
                ShowPettyCash = true,
                ShowAdvancesAndExpenses = true,
                CheckFormatId = 1,
                PolicyGenerationMode = 1,
                SkipClientDepositPolicy = false,
                Status = "ACTIVO"
            });
            await db.SaveChangesAsync();

            db.BankAccountTreasuryLayoutLinks.AddRange(
                new BankAccountTreasuryLayoutLink { CompanyId = CompanyOne, BankAccountId = bankAccountId, LayoutType = "MISMO_BANCO", LayoutId = sameTpl.Id, Status = "ACTIVO" },
                new BankAccountTreasuryLayoutLink { CompanyId = CompanyOne, BankAccountId = bankAccountId, LayoutType = "INTERBANCARIO", LayoutId = interTpl.Id, Status = "ACTIVO" });

            var adv = new TravelExpenseAdvance
            {
                CompanyId = CompanyOne,
                Folio = $"VIAT-HTTP-{suffix}",
                EmployeeId = emp.Id,
                EmployeeNumber = $"EV-{suffix}",
                EmployeeFullName = emp.FullName,
                RequestedAmount = 1450.00m,
                AuthorizedAmount = 1450.00m,
                OriginCity = "MTY",
                DestinationCity = "GDL",
                Purpose = "Viatico HTTP"
            };
            db.TravelExpenseAdvances.Add(adv);

            var salt = "1122334455667788";
            db.UserSecurityCredentials.Add(new UserSecurityCredential
            {
                CompanyId = CompanyOne,
                UserId = testUserId,
                Username = $"u_{suffix}",
                PasswordSalt = salt,
                PasswordHash = SecurityHelper.ComputeSha256Hash($"InitPass#1:{salt}"),
                Status = "ACTIVO"
            });
            db.UserLegacyAccountProfiles.Add(new UserLegacyAccountProfile
            {
                CompanyId = CompanyOne,
                UserId = testUserId,
                Username = $"u_{suffix}",
                FullName = $"Usuario {suffix}"
            });
            db.CompanySystemConfigurationParameters.Add(new CompanySystemConfigurationParameter
            {
                CompanyId = CompanyOne,
                ParameterKey = "DOMINIO_PRINCIPAL",
                ParameterValue = "@vortex-logistics.com"
            });
            await db.SaveChangesAsync();
            advanceId = adv.Id;
        }

        // L578 AbcViaticosGastos
        var conceptSave = await _client.PostAsJsonAsync("/api/v1/travel-expenses/legacy/expense-concepts", new SaveTravelExpenseConceptLegacyRequest(
            null, CompanyOne, $"Concepto-{suffix}", 900m, 750m, true, true, false, true, false, true, null, null, null));
        conceptSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var conceptDto = await conceptSave.Content.ReadFromJsonAsync<TravelExpenseConceptLegacyDto>(JsonOptions);
        (await _client.GetAsync($"/api/v1/travel-expenses/legacy/expense-concepts/{conceptDto!.Id}?companyId={CompanyTwo}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.DeleteAsync($"/api/v1/travel-expenses/legacy/expense-concepts/{conceptDto.Id}?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L579 abcViaticosTesoreriaLayOut
        var stageResp = await _client.PostAsJsonAsync("/api/v1/treasury-reconciliation/legacy/viaticos-layout/deposits/stage", new StageViaticosDepositFromAdvanceRequest(
            CompanyOne, advanceId, bankAccountId, bankAccountId, "BBVA", $"015{suffix}", null, null));
        stageResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var stagedDto = await stageResp.Content.ReadFromJsonAsync<TreasuryLayoutDepositItemDto>(JsonOptions);

        var genBatchResp = await _client.PostAsJsonAsync("/api/v1/treasury-reconciliation/legacy/viaticos-layout/generate", new GenerateViaticosLayoutBatchLegacyRequest(
            CompanyOne, bankAccountId, new[] { stagedDto!.Id }, SendEmailNotifications: false));
        genBatchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var policyResp = await _client.PostAsJsonAsync("/api/v1/treasury-reconciliation/legacy/viaticos-layout/policy-without-reference", new GenerateTreasuryPolicyWithoutReferenceRequest(
            CompanyOne, stagedDto.Id, bankAccountId, DateTime.UtcNow, "admin"));
        policyResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var summaryResp = await _client.GetFromJsonAsync<ViaticosPolicyPrintItemDto[]>(
            $"/api/v1/treasury-reconciliation/legacy/viaticos-layout/policy-print-summary?companyId={CompanyOne}&ids={stagedDto.Id}", JsonOptions);
        summaryResp.Should().ContainSingle(s => s.DepositItemId == stagedDto.Id);

        // L580 abcVortexMovilAcceso
        var regenResp = await _client.PostAsync($"/api/v1/telecom/legacy/mobile-access/{workerId}/regenerate-token?companyId={CompanyOne}", null);
        regenResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var saveMovilResp = await _client.PostAsJsonAsync("/api/v1/telecom/legacy/mobile-access", new SaveVortexMobileAccessLegacyRequest(
            CompanyOne, workerId, $"WM-{suffix}", true, $"movil.{suffix}", "Secr3t!", "GPO-HTTP", AllowAutoGenerateMissingToken: false));
        saveMovilResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/telecom/legacy/mobile-access/{workerId}/unlink-device?companyId={CompanyOne}", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L581 & L582 About & Actualizacion
        var aboutDto = await _client.GetFromJsonAsync<SystemAboutInfoLegacyDto>(
            $"/api/v1/system-administration/legacy/about?companyId={CompanyOne}", JsonOptions);
        aboutDto!.BrandName.Should().Be("Vortex Cloud ERP");

        var relNoteResp = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/system-updates", new SaveSystemReleaseNoteLegacyRequest(
            null, CompanyOne, $"9.0.{suffix}", "Update HTTP", "Notas publicadas", "CORE", "NEW"));
        relNoteResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var notes = await _client.GetFromJsonAsync<SystemReleaseNoteLegacyDto[]>(
            $"/api/v1/system-administration/legacy/system-updates?companyId={CompanyOne}", JsonOptions);
        notes.Should().Contain(n => n.VersionNumber == $"9.0.{suffix}");

        // L583 ActualizarContrasena
        var ctxDto = await _client.GetFromJsonAsync<UserPasswordUpdateContextLegacyDto>(
            $"/api/v1/corporate-security/legacy/password-update/context/{testUserId}?companyId={CompanyOne}", JsonOptions);
        ctxDto!.Username.Should().Be($"u_{suffix}");

        var passUpdate = await _client.PostAsJsonAsync("/api/v1/corporate-security/legacy/password-update", new UpdatePasswordLegacyRequest(
            CompanyOne, testUserId, testUserId, false, false, "InitPass#1", "NewVortex#2", "NewVortex#2"));
        passUpdate.StatusCode.Should().Be(HttpStatusCode.OK);

        var sendConf = await _client.PostAsJsonAsync("/api/v1/corporate-security/legacy/password-update/send-email-confirmation", new SendEmailDomainConfirmationRequest(
            CompanyOne, testUserId, $"op_{suffix}@vortex-logistics.com"));
        sendConf.StatusCode.Should().Be(HttpStatusCode.OK);
        var confDto = await sendConf.Content.ReadFromJsonAsync<EmailDomainConfirmationResultDto>(JsonOptions);

        (await _client.PostAsJsonAsync("/api/v1/corporate-security/legacy/password-update/confirm-email", new ConfirmEmailByTokenRequest(
            CompanyOne, testUserId, confDto!.Token)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
