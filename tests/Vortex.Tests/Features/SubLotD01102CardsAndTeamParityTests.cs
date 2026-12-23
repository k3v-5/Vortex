using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01102CardsAndTeamParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int cid = 1) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ITenantContext>(t => t.CurrentCompanyId == cid && t.CurrentUser == "tester"),
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    private static FleetTeamAndCrewService CreateFleetService(VortexDbContext db, int cid = 1) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ITenantContext>(t => t.CurrentCompanyId == cid && t.CurrentUser == "tester"),
            NullLogger<FleetTeamAndCrewService>.Instance,
            Mock.Of<IValidator<CreateOrUpdateFleetTeamCrewRequest>>(),
            Mock.Of<IValidator<CreateOrUpdateUnitStatusRequest>>(),
            Mock.Of<IValidator<RecordUnitStatusTransitionRequest>>(),
            Mock.Of<IValidator<CreateOrUpdateUnitGroupRequest>>(),
            Mock.Of<IValidator<CreateOrUpdateUnitCategoryRequest>>(),
            Mock.Of<IValidator<CreateOrUpdateForeignUnitRequest>>(),
            Mock.Of<IValidator<RegisterShiftLogRequest>>(),
            Mock.Of<IValidator<ModifyAssignedUnitOrOperatorRequest>>());

    [Fact]
    public async Task L494_AbcTarjetas_Should_EnforceDigitsOnly_SystemProductCascade_DuplicateGuard_AndAssignedDeleteBlock()
    {
        using var db = CreateDb("D01102_TarjetasExternas");
        const int cid = 21;
        var emp = new Employee(1, cid, "EMP-1", "Juan", null, "Perez", "Lopez", "PELJ850101XXX", "PELJ850101HNLXXX01", "OPERADOR", "j@vortex.test", "8110000001");
        db.Employees.Add(emp);
        await db.SaveChangesAsync();

        var service = CreateTreasuryService(db, cid);
        var sysWithCards = await service.SaveExternalCardSystemLegacyAsync(new(0, cid, "IAVE", "IAVE PASE", true, "usr"));
        var sysNoCards = await service.SaveExternalCardSystemLegacyAsync(new(0, cid, "OTRO", "SIN TARJETAS", false, "usr"));
        sysWithCards.IsSuccess.Should().BeTrue();
        sysNoCards.IsSuccess.Should().BeTrue();

        var prod = await service.SaveExternalCardProductLegacyAsync(new(0, cid, sysWithCards.Value!.Id, "TAG", "Tag Telepeaje", "TAG ELECTRONICO", "usr"));
        prod.IsSuccess.Should().BeTrue();

        var systems = await service.GetExternalCardSystemsLegacyAsync(cid);
        systems.Value!.Should().ContainSingle(s => s.ExternalSystemCode == "IAVE");

        var products = await service.GetExternalCardProductsLegacyAsync(cid, sysWithCards.Value.Id);
        products.Value!.Should().ContainSingle(p => p.ProductCode == "TAG");

        var nonNumeric = await service.SaveExternalCardLegacyAsync(new(0, cid, "ABC123", DateTime.UtcNow.Date, sysWithCards.Value.Id, prod.Value!.Id, null, null, "usr"));
        nonNumeric.IsSuccess.Should().BeFalse();

        var card1 = await service.SaveExternalCardLegacyAsync(new(0, cid, "9900112233", DateTime.UtcNow.Date, sysWithCards.Value.Id, prod.Value.Id, null, null, "usr"));
        card1.IsSuccess.Should().BeTrue();
        card1.Value!.CardType.Should().Be("TAG ELECTRONICO");

        var dup = await service.SaveExternalCardLegacyAsync(new(0, cid, "9900112233", DateTime.UtcNow.Date, sysWithCards.Value.Id, prod.Value.Id, null, null, "usr"));
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Contain("ya existe en el sistema");

        var assign = await service.AssignExternalCardWorkerLegacyAsync(new(cid, card1.Value.Id, emp.Id));
        assign.IsSuccess.Should().BeTrue();

        var blockedDelete = await service.DeleteExternalCardLegacyAsync(new(cid, card1.Value.Id, "Baja", "usr"));
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Contain("relacionada a un trabajador");

        var card2 = await service.SaveExternalCardLegacyAsync(new(0, cid, "9900112244", DateTime.UtcNow.Date, sysWithCards.Value.Id, null, "COMBUSTIBLE", null, "usr"));
        card2.IsSuccess.Should().BeTrue();
        var deleteOk = await service.DeleteExternalCardLegacyAsync(new(cid, card2.Value!.Id, "Extravio", "usr"));
        deleteOk.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L495_AbcTarjetasLowes_Should_EnforceDuplicateGuard_WorkerAssignment_AndDeleteProtection()
    {
        using var db = CreateDb("D01102_TarjetasLowes");
        const int cid = 22;
        var emp = new Employee(10, cid, "EMP-10", "Carlos", null, "Ruiz", null, "RUGC900101XXX", "RUGC900101HNLXXX02", "MECANICO", "c@vortex.test", "8110000010");
        db.Employees.Add(emp);
        await db.SaveChangesAsync();

        var service = CreateTreasuryService(db, cid);
        var card1 = await service.SaveLowesCardLegacyAsync(new(0, cid, "LW-55001", new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), null, "usr"));
        card1.IsSuccess.Should().BeTrue();
        card1.Value!.Status.Should().Be("ACTIVO");

        var duplicate = await service.SaveLowesCardLegacyAsync(new(0, cid, "LW-55001", DateTime.UtcNow.Date, null, "usr"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Contain("ya existe");

        var assignRes = await service.AssignLowesCardWorkerLegacyAsync(new(cid, card1.Value.Id, emp.Id));
        assignRes.IsSuccess.Should().BeTrue();

        var deleteBlocked = await service.DeleteLowesCardLegacyAsync(new(cid, card1.Value.Id, "Sin uso", "usr"));
        deleteBlocked.IsSuccess.Should().BeFalse();

        var card2 = await service.SaveLowesCardLegacyAsync(new(0, cid, "LW-55002", DateTime.UtcNow.Date, null, "usr"));
        card2.IsSuccess.Should().BeTrue();
        var deleteOk = await service.DeleteLowesCardLegacyAsync(new(cid, card2.Value!.Id, "Vencida", "usr"));
        deleteOk.IsSuccess.Should().BeTrue();

        var list = await service.GetLowesCardsLegacyAsync(cid);
        list.Value!.Should().ContainSingle(x => x.CardNumber == "LW-55001" && x.AssignedEmployeeId == emp.Id);
    }

    [Fact]
    public async Task L496_AbcTeam_Should_EnforceDynamicProjectVisibility_ResourceConflicts_AndHistoryAudit()
    {
        using var db = CreateDb("D01102_AbcTeam");
        const int cid = 23;
        var t1 = new Unit(101, "TR-101", "3AKJGLD50JS10101", "101ABC", "FREIGHTLINER", 2024, "TRACTOCAMION", cid);
        var t2 = new Unit(102, "TR-102", "3AKJGLD50JS10102", "102ABC", "FREIGHTLINER", 2024, "TRACTOCAMION", cid);
        var r1 = new Unit(201, "RM-201", "REMVIN201", "201RM", "UTILITY", 2023, "REMOLQUE", cid);
        var r2 = new Unit(202, "RM-202", "REMVIN202", "202RM", "UTILITY", 2023, "REMOLQUE", cid);
        var d1 = new Unit(301, "DL-301", "DOLVIN301", "301DL", "ATRO", 2023, "DOLLY", cid);
        var op1 = new Employee(401, cid, "OP-401", "Luis", null, "Mora", null, "MOPL800101XXX", "MOPL800101HNLXXX01", "OPERADOR", "op1@vortex.test", "8110000401");
        var op2 = new Employee(402, cid, "OP-402", "Mario", null, "Sosa", null, "SOSM820202XXX", "SOSM820202HNLXXX02", "OPERADOR", "op2@vortex.test", "8110000402");
        var proj = new LogisticsProject { CompanyId = cid, ProjectCode = "PRJ-HN", Name = "Proyecto Bajio", ProjectStatus = "ACTIVO" };
        db.Units.AddRange(t1, t2, r1, r2, d1);
        db.Employees.AddRange(op1, op2);
        db.LogisticsProjects.Add(proj);
        await db.SaveChangesAsync();

        var service = CreateFleetService(db, cid);
        var hiddenOpts = await service.GetAbcTeamConfigOptionsLegacyAsync(cid);
        hiddenOpts.Value!.IsProjectVisible.Should().BeFalse();

        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = cid, ParameterKey = "VIEW_PROJECT_TEAM", ParameterName = "Ver Proyectos Team", ParameterValue = "1"
        });
        await db.SaveChangesAsync();

        var visibleOpts = await service.GetAbcTeamConfigOptionsLegacyAsync(cid);
        visibleOpts.Value!.IsProjectVisible.Should().BeTrue();
        visibleOpts.Value.Projects.Should().ContainSingle(p => p.Id == proj.Id);

        var created = await service.SaveAbcTeamLegacyAsync(new(
            0, cid, null, null, t1.Id, op1.Id, op2.Id, r1.Id, r2.Id, d1.Id, proj.Id, true, true, "EN BASE", "coord"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.TractorSerialNumber.Should().Be("3AKJGLD50JS10101");
        created.Value.DollyPlate.Should().Be("301DL");

        var conflictOp = await service.SaveAbcTeamLegacyAsync(new(
            0, cid, null, null, t2.Id, op1.Id, null, null, null, null, null, true, false, null, "coord"));
        conflictOp.IsSuccess.Should().BeFalse();
        conflictOp.Error.Should().Contain("operador principal");

        var deleted = await service.DeleteAbcTeamLegacyAsync(cid, created.Value.Id, "coord");
        deleted.IsSuccess.Should().BeTrue();

        var historyCount = await db.FleetTeamCompositionHistories.CountAsync(h => h.TeamId == created.Value.Id);
        historyCount.Should().Be(2);
    }
}
