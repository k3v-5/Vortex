using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01167ModulesBlacklistAndAuditTests
{
    private static VortexDbContext CreateDbContext()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01167A_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    [Fact]
    public async Task L884_And_L888_ModulesCatalogAndPageVisits_ShouldFilterResolveDrilldownAndRejectBadDates()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(ctx, new Mock<ITenantPolicyProvider>().Object, new Mock<ITenantContext>().Object, NullLogger<CorporateGovernanceService>.Instance);

        var mod1 = await gov.UpsertSystemModuleCatalogLegacyAsync(new(
            1, 412, "Flota", "Liquidaciones", "Consulta B1", "WebForms", "brwLiquidacionConsulta_B1.aspx", 9.5m, "Admin,Finanzas", true, "admin"));
        var mod2 = await gov.UpsertSystemModuleCatalogLegacyAsync(new(
            1, 413, "Taller", "Llantas", "Milimetraje", "WebForms", "brwllantas.aspx", 5.5m, "Taller", false, "admin"));

        mod1.IsSuccess.Should().BeTrue();
        mod1.Value!.ModuleEditRoute.Should().Be("abcMenu.aspx?Id=412");
        mod1.Value.RoleAssignmentRoute.Should().Be("pickMenuQuien.aspx?idMenu=412");
        mod2.IsSuccess.Should().BeTrue();

        var query = await gov.QuerySystemModulesCatalogLegacyAsync(1, mainModule: "Flota", optionName: "B1");
        query.IsSuccess.Should().BeTrue();
        query.Value!.TotalModules.Should().Be(1);
        query.Value.ActiveModules.Should().Be(1);
        query.Value.AverageWeightScore.Should().Be(9.5m);

        var logSaved = await gov.RecordSystemPageAccessAuditLegacyAsync(new(
            1, 1, "brwListadoModulos.aspx", "Listado de Modulos", "auditor", "10.0.0.15", 901, 44, DateTime.UtcNow, 125));
        logSaved.IsSuccess.Should().BeTrue();
        logSaved.Value!.ReportCategoryLabel.Should().Be("Paginas Visitadas");
        logSaved.Value.TicketReferenceRoute.Should().Be("pickTicket.aspx?id=901&pcli=44");

        var badDates = await gov.QuerySystemPageAccessAuditsLegacyAsync(1, startDateUtc: DateTime.UtcNow.AddDays(1), endDateUtc: DateTime.UtcNow);
        badDates.IsFailure.Should().BeTrue();
        badDates.ErrorCode.Should().Be("INVALID_DATE_RANGE");
    }

    [Fact]
    public async Task L885_SatArt69BBlacklist_ShouldEnforcePaymentBlockOnDefinitiveAndPresumed()
    {
        await using var ctx = CreateDbContext();
        var bi = new ExecutiveBiService(ctx, new Mock<ITenantPolicyProvider>().Object,
            new Mock<IValidator<CreateKpiTargetRequest>>().Object,
            new Mock<IValidator<ResolveControlTowerAlertRequest>>().Object,
            NullLogger<ExecutiveBiService>.Instance);

        var def = await bi.UpsertSatArt69BBlacklistEntryLegacyAsync(new(
            1, "EFOS010203AA1", "Proveedor Facturero SA", "DEFINITIVO", "DOF-2025-01", DateTime.UtcNow.AddMonths(-6), "DOF-2025-09", DateTime.UtcNow.AddMonths(-1), "Bloqueado Art 69-B", "admin"));
        var cleared = await bi.UpsertSatArt69BBlacklistEntryLegacyAsync(new(
            1, "PROV990101BB2", "Proveedor Aclarado SA", "DESVIRTUADO", "DOF-2025-02", DateTime.UtcNow.AddMonths(-5), "", null, "Desvirtuado ante SAT", "admin"));

        def.IsSuccess.Should().BeTrue();
        def.Value!.IsBlockedForPayments.Should().BeTrue();
        def.Value.RiskTier.Should().Be("ALTO_FISCAL");

        cleared.IsSuccess.Should().BeTrue();
        cleared.Value!.IsBlockedForPayments.Should().BeFalse();
        cleared.Value.RiskTier.Should().Be("LIBERADO");

        var verifyBlocked = await bi.VerifySatArt69BRfcLegacyAsync(1, "efos010203aa1");
        verifyBlocked.IsSuccess.Should().BeTrue();
        verifyBlocked.Value!.FoundInBlacklist.Should().BeTrue();
        verifyBlocked.Value.IsBlockedForPayments.Should().BeTrue();

        var verifyClean = await bi.VerifySatArt69BRfcLegacyAsync(1, "CLEAN900101CC3");
        verifyClean.IsSuccess.Should().BeTrue();
        verifyClean.Value!.FoundInBlacklist.Should().BeFalse();
        verifyClean.Value.RiskTier.Should().Be("SIN_RIESGO");
    }
}
