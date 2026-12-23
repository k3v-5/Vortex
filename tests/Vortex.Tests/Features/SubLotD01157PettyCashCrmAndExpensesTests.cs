using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01157PettyCashCrmAndExpensesTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01157Cash_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new FleetMasterService(
            db, policyMock.Object, tenantMock.Object, NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());
    }

    private static CommercialAgreementsPricingService CreatePricingService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new CommercialAgreementsPricingService(db, policyMock.Object, NullLogger<CommercialAgreementsPricingService>.Instance);
    }

    [Fact]
    public async Task L825AndL827_PettyCashStatementAndUnlinkedExpenses_ShouldComputeRunningBalanceAndBlockLinkedDelete()
    {
        await using var db = CreateDb();
        var svc = CreateFleetService(db);
        var d0 = new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc);

        await svc.RecordPettyCashStatementMovementLegacyAsync(new RecordPettyCashStatementMovementLegacyRequest(
            1, 7, "Caja Patio", d0.AddDays(-5), "APLICADO", "APERTURA", "Admin", "Caja", 5000m, 0m, "admin"));
        await svc.RecordPettyCashStatementMovementLegacyAsync(new RecordPettyCashStatementMovementLegacyRequest(
            1, 7, "Caja Patio", d0.AddDays(1), "APLICADO", "REPOSICION", "Carlos Ruiz", "Proveedor", 1200m, 0m, "admin"));
        await svc.RecordPettyCashStatementMovementLegacyAsync(new RecordPettyCashStatementMovementLegacyRequest(
            1, 7, "Caja Patio", d0.AddDays(2), "APLICADO", "VIATICOS", "Admin", "Juan Perez", 0m, 800m, "admin"));

        var stmt = await svc.QueryPettyCashAccountStatementLegacyAsync(1, 7, d0, d0.AddDays(5));
        stmt.IsSuccess.Should().BeTrue();
        stmt.Value!.InitialBalance.Should().Be(5000m);
        stmt.Value.TotalCharges.Should().Be(1200m);
        stmt.Value.TotalCredits.Should().Be(800m);
        stmt.Value.FinalBalance.Should().Be(5400m);
        stmt.Value.Movements[0].DisplayBeneficiary.Should().Be("Carlos Ruiz");
        stmt.Value.Movements[0].RunningBalance.Should().Be(6200m);

        var unlinked = await svc.RecordUnlinkedAuditedExpenseLegacyAsync(new RecordUnlinkedAuditedExpenseLegacyRequest(
            1, "GAS-01", "Mario Lopez", "BIT-1", "Caseta", 450m, d0, false, "admin"));
        var linked = await svc.RecordUnlinkedAuditedExpenseLegacyAsync(new RecordUnlinkedAuditedExpenseLegacyRequest(
            1, "GAS-02", "Mario Lopez", "BIT-2", "Diesel", 900m, d0, true, "admin"));

        var list = await svc.ListUnlinkedAuditedExpensesLegacyAsync(1, "Mario");
        list.Value.Should().ContainSingle(x => x.ExpenseFolio == "GAS-01");

        var blockedDel = await svc.DeleteUnlinkedAuditedExpenseLegacyAsync(1, linked.Value!.Id, "admin");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("HAS_LINKED_DEPOSIT");

        var okDel = await svc.DeleteUnlinkedAuditedExpenseLegacyAsync(1, unlinked.Value!.Id, "admin");
        okDel.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L826_CrmExecutives_ShouldBlockDeleteWhileAssignedCompaniesExistAndAllowAfterUnlink()
    {
        await using var db = CreateDb();
        var svc = CreatePricingService(db);

        var exec = await svc.SaveCrmExecutiveLegacyAsync(
            new SaveCrmExecutiveLegacyRequest(1, 0, "Laura Mendez", "ACTIVO", "admin"));
        exec.IsSuccess.Should().BeTrue();

        var link = await svc.AssignCompanyToCrmExecutiveLegacyAsync(
            new AssignCompanyToCrmExecutiveLegacyRequest(1, exec.Value!.Id, "Cliente Norte SA", "CNO010101XYZ", "8180001234", "admin"));
        link.IsSuccess.Should().BeTrue();

        var blockedDelete = await svc.DeleteCrmExecutiveLegacyAsync(1, exec.Value.Id, "admin");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.ErrorCode.Should().Be("EXECUTIVE_HAS_ASSIGNED_COMPANIES");

        await svc.UnlinkCompanyFromCrmExecutiveLegacyAsync(1, link.Value!.Id, "admin");
        var deleted = await svc.DeleteCrmExecutiveLegacyAsync(1, exec.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();
    }
}
