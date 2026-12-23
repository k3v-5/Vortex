using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01121BiAndPeriodAdminParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static AutomatedReportsBiService CreateBiService(VortexDbContext db, int companyId = CompanyOne)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.bi");
        return new AutomatedReportsBiService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tc,
            NullLogger<AutomatedReportsBiService>.Instance,
            Mock.Of<IValidator<CreateAutomatedReportScheduleRequest>>(),
            Mock.Of<IValidator<EnqueueAsyncReportRequest>>(),
            Mock.Of<IValidator<CreateGraphicDashboardGroupRequest>>(),
            Mock.Of<IValidator<CreateGraphicDashboardItemRequest>>(),
            Mock.Of<IValidator<CreateAnalyticsMetricRequest>>(),
            Mock.Of<IValidator<QueueNotificationMessageRequest>>(),
            Mock.Of<IValidator<ExecuteBiInsightQueryRequest>>());
    }

    private static GeneralLedgerService CreateGlService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateJournalEntryCommand>>(),
        Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
        Mock.Of<IValidator<CancelJournalEntryCommand>>(),
        Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
        Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(),
        Mock.Of<IValidator<GenerateDiotLayoutCommand>>());

    [Fact]
    public async Task GraphicGroupsAdmin_ShouldSupportCrudDualList409ConflictAndBatchRemove()
    {
        await using var db = CreateDb(nameof(GraphicGroupsAdmin_ShouldSupportCrudDualList409ConflictAndBatchRemove));
        db.KpiChartCatalogRecords.AddRange(
            new KpiChartCatalogRecord { CompanyId = CompanyOne, ChartCode = "KPI-VENTAS", ChartName = "Ventas Mensuales", ChartType = "BAR", IsActive = true },
            new KpiChartCatalogRecord { CompanyId = CompanyOne, ChartCode = "KPI-DIESEL", ChartName = "Consumo Diesel", ChartType = "LINE", IsActive = true },
            new KpiChartCatalogRecord { CompanyId = CompanyTwo, ChartCode = "KPI-C2", ChartName = "Otra Empresa", ChartType = "PIE", IsActive = true });
        await db.SaveChangesAsync();

        var svc = CreateBiService(db);

        var created = await svc.SaveGraphicGroupAdminLegacyAsync(
            CompanyOne,
            new SaveGraphicGroupAdminRequest(CompanyOne, null, "Dirección General", "Tablero ejecutivo", "EJECUTIVO", true, "qa.bi"),
            "qa.bi");
        created.IsSuccess.Should().BeTrue();
        int groupId = created.Value!.Id;

        var dup = await svc.SaveGraphicGroupAdminLegacyAsync(
            CompanyOne,
            new SaveGraphicGroupAdminRequest(CompanyOne, null, "Dirección General", "Duplicado", "EJECUTIVO", true, "qa.bi"),
            "qa.bi");
        dup.IsSuccess.Should().BeFalse();

        var dualBefore = await svc.GetGraphicGroupChartsDualListLegacyAsync(CompanyOne, groupId);
        dualBefore.IsSuccess.Should().BeTrue();
        dualBefore.Value!.UniverseCharts.Should().HaveCount(2);
        dualBefore.Value.AssignedCharts.Should().BeEmpty();

        int firstChartId = dualBefore.Value.UniverseCharts.First(c => c.ChartCode == "KPI-VENTAS").Id;

        var missingGroupRes = await svc.AssignChartsToGraphicGroupLegacyAsync(
            CompanyOne,
            new BatchGraphicGroupAssignmentRequest(CompanyOne, 0, [firstChartId], "qa.bi"),
            assignAll: false,
            "qa.bi");
        missingGroupRes.Error.Should().Be("Debe seleccionar un grupo primero");

        var assignFirst = await svc.AssignChartsToGraphicGroupLegacyAsync(
            CompanyOne,
            new BatchGraphicGroupAssignmentRequest(CompanyOne, groupId, [firstChartId], "qa.bi"),
            assignAll: false,
            "qa.bi");
        assignFirst.IsSuccess.Should().BeTrue();
        assignFirst.Value!.ProcessedSuccessCount.Should().Be(1);

        var assignDup = await svc.AssignChartsToGraphicGroupLegacyAsync(
            CompanyOne,
            new BatchGraphicGroupAssignmentRequest(CompanyOne, groupId, [firstChartId], "qa.bi"),
            assignAll: false,
            "qa.bi");
        assignDup.IsSuccess.Should().BeTrue();
        assignDup.Value!.Results.Should().ContainSingle(r => r.StatusCode == 409 && r.Message == "La gráfica ya estaba asignada al grupo.");

        var assignAll = await svc.AssignChartsToGraphicGroupLegacyAsync(
            CompanyOne,
            new BatchGraphicGroupAssignmentRequest(CompanyOne, groupId, Array.Empty<int>(), "qa.bi"),
            assignAll: true,
            "qa.bi");
        assignAll.IsSuccess.Should().BeTrue();

        var dualAfterAssignAll = await svc.GetGraphicGroupChartsDualListLegacyAsync(CompanyOne, groupId);
        dualAfterAssignAll.Value!.UniverseCharts.Should().BeEmpty();
        dualAfterAssignAll.Value.AssignedCharts.Should().HaveCount(2);

        var removeAll = await svc.RemoveChartsFromGraphicGroupLegacyAsync(
            CompanyOne,
            new BatchGraphicGroupAssignmentRequest(CompanyOne, groupId, Array.Empty<int>(), "qa.bi"),
            removeAll: true,
            "qa.bi");
        removeAll.IsSuccess.Should().BeTrue();
        removeAll.Value!.SummaryMessage.Should().Be("Se removieron todas las gráficas del grupo.");

        var delRes = await svc.DeleteGraphicGroupAdminLegacyAsync(CompanyOne, groupId, "qa.bi");
        delRes.IsSuccess.Should().BeTrue();
        var afterDelete = await svc.GetGraphicGroupAdminByIdLegacyAsync(CompanyOne, groupId);
        afterDelete.IsSuccess.Should().BeFalse();
        afterDelete.Error.Should().Be("No pudo obtener los datos del grupo de gráficas.");
    }

    [Fact]
    public async Task AccountingPeriodsAndModulesAdmin_ShouldRecalculateEnforceGuardsAndVerifyUserHash()
    {
        await using var db = CreateDb(nameof(AccountingPeriodsAndModulesAdmin_ShouldRecalculateEnforceGuardsAndVerifyUserHash));
        string dynamicVerificationCode = $"tok-{Guid.NewGuid():N}";
        var hasher = new Pbkdf2PasswordHasher();

        db.SystemUsers.Add(new SystemUser(
            10,
            "conta.admin",
            "conta@vortex.local",
            "Contador General",
            hasher.HashPassword(dynamicVerificationCode),
            CompanyOne,
            isSuperAdmin: false,
            isActive: true));

        db.AccountingAccounts.AddRange(
            new AccountingAccount { CompanyId = CompanyOne, AccountNumber = "1105-01", AccountName = "Bancos MN", Nature = "DEUDORA", Status = "ACTIVA" },
            new AccountingAccount { CompanyId = CompanyOne, AccountNumber = "4101-01", AccountName = "Ingresos Flete", Nature = "ACREEDORA", Status = "ACTIVA" });

        var p1 = new AccountingPeriod { CompanyId = CompanyOne, FiscalYear = 2026, PeriodNumber = 1, StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), EndDateUtc = new DateTime(2026, 1, 31, 0, 0, 0, DateTimeKind.Utc), Status = "ABIERTO" };
        var p2 = new AccountingPeriod { CompanyId = CompanyOne, FiscalYear = 2026, PeriodNumber = 2, StartDateUtc = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), EndDateUtc = new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc), Status = "ABIERTO" };
        db.AccountingPeriods.AddRange(p1, p2);
        await db.SaveChangesAsync();

        var appliedEntry = new AccountingJournalEntry
        {
            CompanyId = CompanyOne,
            Folio = "DR-1",
            Series = "DR",
            EntryType = JournalEntryType.Diario,
            FiscalYear = 2026,
            FiscalMonth = 1,
            Concept = "Cobro viaje 1",
            TotalDebits = 1500m,
            TotalCredits = 1500m,
            Status = JournalEntryStatus.Applied,
            CreatedBy = "conta.admin"
        };
        appliedEntry.Items.Add(new AccountingJournalEntryItem { LineNumber = 1, AccountCode = "1105-01", AccountName = "Bancos MN", Debit = 1500m, Credit = 0m, CreatedBy = "conta.admin" });
        appliedEntry.Items.Add(new AccountingJournalEntryItem { LineNumber = 2, AccountCode = "4101-01", AccountName = "Ingresos Flete", Debit = 0m, Credit = 1500m, CreatedBy = "conta.admin" });

        var draftEntryP1 = new AccountingJournalEntry
        {
            CompanyId = CompanyOne,
            Folio = "EG-9",
            Series = "EG",
            EntryType = JournalEntryType.Egreso,
            FiscalYear = 2026,
            FiscalMonth = 1,
            Concept = "Pendiente",
            Status = JournalEntryStatus.Draft,
            CreatedBy = "conta.admin"
        };
        db.AccountingJournalEntries.AddRange(appliedEntry, draftEntryP1);

        var modBanksP1 = new AccountingPeriodModuleStatusRecord { CompanyId = CompanyOne, FiscalYear = 2026, PeriodNumber = 1, ModuleName = "BANCOS", Status = "Abierto" };
        var modCxpP1 = new AccountingPeriodModuleStatusRecord { CompanyId = CompanyOne, FiscalYear = 2026, PeriodNumber = 1, ModuleName = "CUENTAS POR PAGAR", Status = "Abierto" };
        db.AccountingPeriodModuleStatusRecords.AddRange(modBanksP1, modCxpP1);
        await db.SaveChangesAsync();

        var svc = CreateGlService(db);

        var gridRes = await svc.ListAccountingPeriodsAdminLegacyAsync(CompanyOne, 2026);
        gridRes.IsSuccess.Should().BeTrue();
        gridRes.Value!.TotalPolizasDr.Should().Be(1);
        gridRes.Value.TotalPendientesDeAplicar.Should().Be(1);

        var missingJust = await svc.ToggleAccountingPeriodModuleStatusLegacyAsync(
            CompanyOne,
            new ToggleAccountingPeriodModuleStatusRequest(CompanyOne, modBanksP1.Id, "CERRAR", "", dynamicVerificationCode, "conta.admin"),
            "conta.admin");
        missingJust.Error.Should().Be("Es necesario agregar una justificación para realizar la modificación.");

        var badSecret = await svc.ToggleAccountingPeriodModuleStatusLegacyAsync(
            CompanyOne,
            new ToggleAccountingPeriodModuleStatusRequest(CompanyOne, modBanksP1.Id, "CERRAR", "Cierre mes", "wrong-input", "conta.admin"),
            "conta.admin");
        badSecret.Error.Should().Be("Contraseña incorrecta, el módulo NO se modificará");

        var closeBlockedOpenMod = await svc.ToggleAccountingPeriodStatusLegacyAsync(CompanyOne, p1.Id, "conta.admin");
        closeBlockedOpenMod.ErrorCode.Should().Be("OPEN_MODULES_EXIST");

        var bulkClose = await svc.BulkChangeAccountingPeriodModulesStatusLegacyAsync(CompanyOne, p1.Id, closeAll: true, "conta.admin");
        bulkClose.IsSuccess.Should().BeTrue();
        bulkClose.Value.Should().Be("Se cerraron los modulos.");

        var closeBlockedDraft = await svc.ToggleAccountingPeriodStatusLegacyAsync(CompanyOne, p1.Id, "conta.admin");
        closeBlockedDraft.ErrorCode.Should().Be("UNPOSTED_VOUCHERS_EXIST");

        draftEntryP1.Status = JournalEntryStatus.Applied;
        await db.SaveChangesAsync();

        var closeP2BeforeP1 = await svc.ToggleAccountingPeriodStatusLegacyAsync(CompanyOne, p2.Id, "conta.admin");
        closeP2BeforeP1.ErrorCode.Should().Be("PRIOR_PERIOD_OPEN");

        var closedP1 = await svc.ToggleAccountingPeriodStatusLegacyAsync(CompanyOne, p1.Id, "conta.admin");
        closedP1.IsSuccess.Should().BeTrue();
        closedP1.Value!.Status.Should().Be("Cerrado");

        var recalcP1 = await svc.RecalculateAccountingPeriodBalancesLegacyAsync(CompanyOne, p1.Id, "conta.admin");
        recalcP1.IsSuccess.Should().BeTrue();
        recalcP1.Value!.TotalDebits.Should().Be(1500m);
        recalcP1.Value.TotalCredits.Should().Be(1500m);
        recalcP1.Value.TotalClosingBalance.Should().Be(3000m);

        var modToggle = await svc.ToggleAccountingPeriodModuleStatusLegacyAsync(
            CompanyOne,
            new ToggleAccountingPeriodModuleStatusRequest(CompanyOne, modCxpP1.Id, "ABRIR", "Ajuste autorizado", dynamicVerificationCode, "conta.admin"),
            "conta.admin");
        modToggle.IsSuccess.Should().BeTrue();
        modToggle.Value!.Status.Should().Be("Abierto");
    }
}
