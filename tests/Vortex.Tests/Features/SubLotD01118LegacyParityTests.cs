using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01118LegacyParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Transportes Vortex Norte SA", "Vortex Norte", "TVN010101AAA", "TVN"),
            new Company(CompanyTwo, "Transportes Vortex Sur SA", "Vortex Sur", "TVS020202BBB", "TVS"));
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task AnticiposUsuario_ShouldApply30DayWindowTokenRuleAndReceiptDepositGuard()
    {
        using var db = CreateDb(nameof(AnticiposUsuario_ShouldApply30DayWindowTokenRuleAndReceiptDepositGuard));
        var now = DateTime.UtcNow;

        var oldPending = new TrafficExpenseAuthorizationRecord
        {
            CompanyId = CompanyOne,
            OriginCode = "GC",
            ConceptName = "CASETAS",
            OperatorId = 10,
            OperatorName = "Juan Perez",
            Amount = 500m,
            ExpenseDateUtc = now.AddDays(-45),
            Status = "PENDIENTE",
            IsCritical = false
        };
        var recentGc = new TrafficExpenseAuthorizationRecord
        {
            CompanyId = CompanyOne,
            OriginCode = "GC",
            ConceptName = "MANIOBRAS",
            OperatorId = 11,
            OperatorName = "Luis Gomez",
            Amount = 850m,
            ExpenseDateUtc = now.AddDays(-5),
            Status = "PENDIENTE",
            IsCritical = true
        };
        var recentAnBlocked = new TrafficExpenseAuthorizationRecord
        {
            CompanyId = CompanyOne,
            OriginCode = "AN",
            ConceptName = "ALIMENTOS",
            OperatorId = 12,
            OperatorName = "Pedro Ruiz",
            Amount = 300m,
            ExpenseDateUtc = now.AddDays(-2),
            Status = "PENDIENTE",
            SettlementReceiptId = 99
        };
        db.TrafficExpenseAuthorizationRecords.AddRange(oldPending, recentGc, recentAnBlocked);
        await db.SaveChangesAsync();

        var svc = new TripAdvanceService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);

        var defaultList = await svc.GetUserTrafficExpensesForAuthorizationLegacyAsync(
            new UserTrafficExpenseAuthorizationFilterLegacyDto(CompanyOne, null, "PENDIENTE", null, null, null, null, null, "USR1"));
        defaultList.IsSuccess.Should().BeTrue();
        defaultList.Value!.Select(x => x.Id).Should().Contain(recentGc.Id).And.NotContain(oldPending.Id);
        defaultList.Value!.Single(x => x.Id == recentGc.Id).IsCriticalBold.Should().BeTrue();

        var emptyAction = await svc.GenerateUserTrafficExpensesAuthorizationLegacyAsync(
            new GenerateUserTrafficExpenseAuthorizationLegacyRequest(CompanyOne, "PENDIENTE", [], "USR1"));
        emptyAction.Value!.Message.Should().Be("No se a Realizado Ninguna Accion");

        var genRes = await svc.GenerateUserTrafficExpensesAuthorizationLegacyAsync(
            new GenerateUserTrafficExpenseAuthorizationLegacyRequest(
                CompanyOne,
                "PENDIENTE",
                [
                    new UserTrafficExpenseSelectionItemDto(recentGc.Id, "GC", true),
                    new UserTrafficExpenseSelectionItemDto(recentAnBlocked.Id, "AN", false)
                ],
                "USR1"));

        genRes.IsSuccess.Should().BeTrue();
        genRes.Value!.ProcessedCount.Should().Be(1);
        genRes.Value!.Message.Should().Be("Se Generaron <b>1</b>");
        genRes.Value!.AuthorizationToken.Length.Should().Be(12);

        var revertRes = await svc.GenerateUserTrafficExpensesAuthorizationLegacyAsync(
            new GenerateUserTrafficExpenseAuthorizationLegacyRequest(
                CompanyOne,
                "AUTORIZADO",
                [new UserTrafficExpenseSelectionItemDto(recentGc.Id, "GC", true)],
                "USR1"));
        revertRes.Value!.ProcessedCount.Should().Be(1);
        revertRes.Value!.AuthorizationToken.Should().BeEmpty();
    }

    [Fact]
    public async Task AutorizaCambiosLiquidaciones_ShouldFilterUnder24HoursAndResolveStatus()
    {
        using var db = CreateDb(nameof(AutorizaCambiosLiquidaciones_ShouldFilterUnder24HoursAndResolveStatus));
        var now = DateTime.UtcNow;

        db.SettlementModificationAuthorizationRequests.AddRange(
            new SettlementModificationAuthorizationRequest
            {
                CompanyId = CompanyOne,
                SettlementId = 500,
                OperatorId = 20,
                OperatorFullName = "Carlos Diaz",
                ConceptId = 3,
                ConceptDescription = "COMPENSACION",
                OriginalAmount = 1000m,
                ModifiedAmount = 1250m,
                Comments = "Ajuste tarifa",
                Status = "PENDIENTE",
                CreatedAtUtc = now.AddHours(-10)
            },
            new SettlementModificationAuthorizationRequest
            {
                CompanyId = CompanyOne,
                SettlementId = 501,
                OperatorId = 21,
                OperatorFullName = "Mario Silva",
                ConceptId = 3,
                ConceptDescription = "BONO",
                OriginalAmount = 400m,
                ModifiedAmount = 600m,
                Comments = "Expirado",
                Status = "PENDIENTE",
                CreatedAtUtc = now.AddHours(-25)
            });
        await db.SaveChangesAsync();

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var svc = new OperatorTripSettlementService(db, Mock.Of<ITenantPolicyProvider>(), tenantMock.Object, NullLogger<OperatorTripSettlementService>.Instance);

        var pending = await svc.ListPendingSettlementModificationRequestsLegacyAsync(CompanyOne, now);
        pending.IsSuccess.Should().BeTrue();
        pending.Value!.Should().ContainSingle(x => x.SettlementId == 500);

        var resolved = await svc.ResolveSettlementModificationRequestLegacyAsync(
            new ResolveSettlementModificationAuthorizationLegacyRequest(CompanyOne, pending.Value![0].Id, "AUTORIZADO", 7, "DIR_FINANZAS"));
        resolved.IsSuccess.Should().BeTrue();
        resolved.Value!.Status.Should().Be("AUTORIZADO");

        var retry = await svc.ResolveSettlementModificationRequestLegacyAsync(
            new ResolveSettlementModificationAuthorizationLegacyRequest(CompanyOne, pending.Value![0].Id, "DENEGADO", 7, "DIR_FINANZAS"));
        retry.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AutorizacionLiquidacionesSocios_ShouldValidateSelectionAuthorizeAndDeauthorize()
    {
        using var db = CreateDb(nameof(AutorizacionLiquidacionesSocios_ShouldValidateSelectionAuthorizeAndDeauthorize));
        db.OperatingBases.Add(new OperatingBase { CompanyId = CompanyOne, Code = "MTY", Name = "BASE MONTERREY", Status = "ACTIVO", Order = 1 });
        var rec = new PartnerSettlementAuthorizationRecord
        {
            CompanyId = CompanyOne,
            BaseId = 1,
            BaseName = "BASE MONTERREY",
            PartnerId = 45,
            PartnerName = "Socio Transportista Del Norte",
            SettlementDateUtc = DateTime.UtcNow.Date,
            Status = "PENDIENTE",
            PartnerBalance = 18500.50m,
            Concept = "Liquidacion Semanal",
            TripBitacoras = "BIT-101,BIT-102"
        };
        db.PartnerSettlementAuthorizationRecords.Add(rec);
        await db.SaveChangesAsync();

        var svc = new PartnerSettlementService(db, Mock.Of<ITenantPolicyProvider>());

        var bases = await svc.GetPartnerSettlementOperatingBasesLegacyAsync(CompanyOne);
        bases.Value!.First().Description.Should().Be("TODOS");
        bases.Value!.Should().Contain(b => b.Description == "BASE MONTERREY");

        var emptyBatch = await svc.AuthorizePartnerSettlementsBatchLegacyAsync(
            new AuthorizePartnerSettlementsBatchLegacyRequest(CompanyOne, [], "TESORERO"));
        emptyBatch.IsSuccess.Should().BeFalse();
        emptyBatch.Error.Should().Be("Debe seleccionar al menos 1 registro.");

        var okBatch = await svc.AuthorizePartnerSettlementsBatchLegacyAsync(
            new AuthorizePartnerSettlementsBatchLegacyRequest(CompanyOne, [rec.Id], "TESORERO"));
        okBatch.IsSuccess.Should().BeTrue();
        okBatch.Value!.AuthorizedCount.Should().Be(1);

        var deauth = await svc.DeauthorizePartnerSettlementByIdLegacyAsync(
            new DeauthorizePartnerSettlementByIdLegacyRequest(CompanyOne, rec.Id, "TESORERO"));
        deauth.IsSuccess.Should().BeTrue();
        (await svc.SearchPartnerSettlementsForAuthorizationLegacyAsync(new PartnerSettlementAuthorizationSearchFilterDto(
            CompanyOne, rec.Id, null, null, null, null, null, DateTime.UtcNow.Date.AddDays(-1), DateTime.UtcNow.Date.AddDays(1), null)))
            .Value!.Single().CanSelect.Should().BeTrue();
    }

    [Fact]
    public async Task AutorizarSolicitudBaja_ShouldBlockAuthorizedDeletionAndHandleLegacyMessages()
    {
        using var db = CreateDb(nameof(AutorizarSolicitudBaja_ShouldBlockAuthorizedDeletionAndHandleLegacyMessages));
        var pending = new EmployeeSeparationRequestLegacyRecord
        {
            CompanyId = CompanyOne,
            RequesterEmployeeId = 10,
            RequesterEmployeeName = "Supervisor Uno",
            TargetEmployeeId = 200,
            TargetEmployeeName = "Trabajador Baja Uno",
            Observations = "Renuncia voluntaria",
            RequestStatus = "PENDIENTE"
        };
        var toReject = new EmployeeSeparationRequestLegacyRecord
        {
            CompanyId = CompanyOne,
            RequesterEmployeeId = 10,
            RequesterEmployeeName = "Supervisor Dos",
            TargetEmployeeId = 201,
            TargetEmployeeName = "Trabajador Baja Dos",
            Observations = "Duplicada",
            RequestStatus = "PENDIENTE"
        };
        db.EmployeeSeparationRequestLegacyRecords.AddRange(pending, toReject);
        await db.SaveChangesAsync();

        var svc = new WorkforceService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<WorkforceService>.Instance);

        var noSelAuth = await svc.AuthorizeWorkerTerminationRequestsLegacyAsync(
            new BatchWorkerTerminationRequestLegacyDto(CompanyOne, [], "RH_ADMIN"));
        noSelAuth.IsSuccess.Should().BeFalse();
        noSelAuth.Error.Should().Be("Seleccione los trabajadores que desea dar de baja ");

        var authRes = await svc.AuthorizeWorkerTerminationRequestsLegacyAsync(
            new BatchWorkerTerminationRequestLegacyDto(CompanyOne, [pending.Id], "RH_ADMIN"));
        authRes.Value!.Message.Should().Be("Se autorizaron 1 solicitudes.");

        var delAuthorized = await svc.DeleteWorkerTerminationRequestLegacyAsync(
            new DeleteSingleWorkerTerminationRequestLegacyDto(CompanyOne, pending.Id, "RH_ADMIN"));
        delAuthorized.IsSuccess.Should().BeFalse();

        var rejRes = await svc.RejectWorkerTerminationRequestsLegacyAsync(
            new BatchWorkerTerminationRequestLegacyDto(CompanyOne, [toReject.Id], "RH_ADMIN"));
        rejRes.Value!.Message.Should().Be("Se eliminaron 1 solicitudes.");
    }

    [Fact]
    public async Task BitacoraImpresionYMapaDistribuidores_ShouldComputeTotalsAndFilterZeroCoordinates()
    {
        using var db = CreateDb(nameof(BitacoraImpresionYMapaDistribuidores_ShouldComputeTotalsAndFilterZeroCoordinates));
        db.AuthorizedDealerAgencies.AddRange(
            new AuthorizedDealerAgency { CompanyId = CompanyOne, DealerCode = "AG-1", TradeName = "Agencia Centro", Latitude = 20.659698m, Longitude = -103.349609m, AgreementStatus = "ACTIVE" },
            new AuthorizedDealerAgency { CompanyId = CompanyOne, DealerCode = "AG-2", TradeName = "Sin GPS", Latitude = null, Longitude = null, AgreementStatus = "ACTIVE" },
            new AuthorizedDealerAgency { CompanyId = CompanyTwo, DealerCode = "AG-9", TradeName = "Agencia Ajena", Latitude = 25.686614m, Longitude = -100.316113m, AgreementStatus = "ACTIVE" });
        await db.SaveChangesAsync();

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var distSvc = new DistributionNetworkService(db, Mock.Of<ITenantPolicyProvider>(), tenantMock.Object, NullLogger<DistributionNetworkService>.Instance);

        var markers = await distSvc.GetDistributorsMapMarkersLegacyAsync(CompanyOne);
        markers.IsSuccess.Should().BeTrue();
        markers.Value!.Should().ContainSingle(m => m.Code == "AG-1" && m.PopupTitle == "Concesionario: Agencia Centro");

        var auditSvc = new TripInTransitAuditService(db, Mock.Of<ITenantPolicyProvider>());
        var saveRes = await auditSvc.UpsertPrintableTripBitacoraDataLegacyAsync(new SavePrintableTripBitacoraLegacyRequest(
            CompanyOne,
            777,
            "BIT-0777",
            "TR-55",
            "Operador Titular",
            string.Empty,
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow,
            420.5m,
            [
                new PrintableBitacoraItemInputDto("TRAMO", 1, "GDL-MTY", "CARGADO", "CARGADO", 780m, 0m, "ACTIVO", string.Empty),
                new PrintableBitacoraItemInputDto("TRAMO", 2, "MTY-LAREDO", "VACIO", "VACIO", 220m, 0m, "ACTIVO", string.Empty),
                new PrintableBitacoraItemInputDto("PERCEPCION_OPERADOR", 1, "SUELDO BASE", string.Empty, string.Empty, 0m, 3500m, "ACTIVO", string.Empty),
                new PrintableBitacoraItemInputDto("PERCEPCION_OPERADOR", 2, "BONO ANULADO", string.Empty, string.Empty, 0m, 999m, "ELIMINADO", string.Empty),
                new PrintableBitacoraItemInputDto("GASTO_OPERADOR", 1, "CASETAS", string.Empty, string.Empty, 0m, 1450m, "ACTIVO", string.Empty),
                new PrintableBitacoraItemInputDto("ORDEN_SERVICIO", 1, string.Empty, string.Empty, string.Empty, 0m, 0m, "ACTIVO", "CLIENTE AUTOMOTRIZ SA")
            ],
            "TRAFICO_USR"));

        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.ShowHelperSection.Should().BeFalse();
        saveRes.Value!.TotalLoadedKilometers.Should().Be(780m);
        saveRes.Value!.TotalEmptyKilometers.Should().Be(220m);
        saveRes.Value!.TotalOperatorPerceptions.Should().Be(3500m);
        saveRes.Value!.TotalOperatorExpenses.Should().Be(1450m);
        saveRes.Value!.ServiceOrders.Should().ContainSingle(o => o.CustomerName == "CLIENTE AUTOMOTRIZ SA");
    }
}
