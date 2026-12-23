using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01137GovernanceFleetTests
{
    private static (VortexDbContext db, CorporateGovernanceService govService, FleetMasterService fleetService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01137GovFleet_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var govService = new CorporateGovernanceService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            NullLogger<CorporateGovernanceService>.Instance
        );

        var fleetService = new FleetMasterService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(),
            Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(),
            Mock.Of<IValidator<UpdateCompanyRequest>>()
        );

        return (db, govService, fleetService);
    }

    [Fact]
    public async Task HighwayTollBooth_ShouldCreateAndQueryCorrectly()
    {
        var (_, govService, _) = CreateHarness();

        // 1. Guardar nueva caseta
        var saveReq = new SaveHighwayTollBoothLegacyRequest(
            Id: 0,
            CompanyId: 1,
            TollBoothCode: "CAS-TEP-01",
            TollBoothName: "Caseta Tepotzotlán Autopista México-Querétaro",
            HighwayName: "México-Querétaro",
            ConcessionaireName: "CAPUFE",
            BaseTollAmount: 185.50m,
            TagType: "IAVE",
            Status: "ACTIVO",
            Notes: "Tarifa estándar eje 5",
            User: "admin");

        var saveRes = await govService.SaveHighwayTollBoothAsync(saveReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.TollBoothCode.Should().Be("CAS-TEP-01");
        saveRes.Value.BaseTollAmount.Should().Be(185.50m);

        // 2. Consulta filtrada por código
        var listRes = await govService.GetHighwayTollBoothsAsync(1, "CAS-TEP");
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].TagType.Should().Be("IAVE");
    }

    [Fact]
    public async Task TollElectronicTagCrossing_ShouldRegisterAndQueryCrossings()
    {
        var (_, govService, _) = CreateHarness();

        // 1. Registro de cruce de TAG
        var crossingReq = new RegisterTollElectronicTagCrossingLegacyRequest(
            CompanyId: 1,
            TagIdentifier: "TAG-IAVE-998877",
            UnitCode: "TR-105",
            CrossingDateUtc: DateTime.UtcNow,
            TollPlazaCode: "PZA-PAL-01",
            TollPlazaName: "Caseta Palmillas",
            ChargedAmount: 220.00m,
            BalanceAfterCrossing: 4500.00m,
            ExternalTransactionId: "TXN-CAPUFE-202611-001",
            User: "operador_iave");

        var regRes = await govService.RegisterTollElectronicTagCrossingAsync(crossingReq);
        regRes.IsSuccess.Should().BeTrue();
        regRes.Value.Id.Should().BeGreaterThan(0);
        regRes.Value.TagIdentifier.Should().Be("TAG-IAVE-998877");
        regRes.Value.ChargedAmount.Should().Be(220.00m);
        regRes.Value.BalanceAfterCrossing.Should().Be(4500.00m);

        // 2. Consultar cruces por identificador de TAG
        var listRes = await govService.GetTollElectronicTagCrossingsAsync(1, "TAG-IAVE");
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].ExternalTransactionId.Should().Be("TXN-CAPUFE-202611-001");
    }

    [Fact]
    public async Task TollBoothExpenseAuthorization_ShouldManageTicketFoliosAndRequestAuthorization()
    {
        var (db, _, fleetService) = CreateHarness();

        // Sembrar 2 tickets para viaje 501
        var t1 = new TollBoothExpenseAuthorizationRecord
        {
            CompanyId = 1,
            TripLogId = 501,
            TripLogFolio = "BIT-501",
            TollBoothName = "Caseta Jorobas",
            NetAmount = 145m,
            TicketFolio = string.Empty,
            AuthorizationStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "seed"
        };
        var t2 = new TollBoothExpenseAuthorizationRecord
        {
            CompanyId = 1,
            TripLogId = 501,
            TripLogFolio = "BIT-501",
            TollBoothName = "Caseta Atlacomulco",
            NetAmount = 160m,
            TicketFolio = string.Empty,
            AuthorizationStatus = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "seed"
        };
        db.TollBoothExpenseAuthorizationRecords.AddRange(t1, t2);
        await db.SaveChangesAsync();

        // 1. Intentar solicitar autorización cuando hay tickets sin folio debe fallar
        var failAuth = await fleetService.RequestTollBoothAuthorizationAsync(new RequestTollBoothAuthorizationLegacyRequest(
            1, 501, "BIT-501", "auditor@vortex.com", null, "admin"));
        failAuth.IsSuccess.Should().BeFalse();
        failAuth.Error.Should().Contain("folio");

        // 2. Asignar folio a t1
        var saveT1 = await fleetService.SaveTollBoothTicketFolioAsync(new SaveTollBoothTicketFolioLegacyRequest(
            t1.Id, 1, "TCK-JOR-001", 145m, "admin"));
        saveT1.IsSuccess.Should().BeTrue();
        saveT1.Value.TicketFolio.Should().Be("TCK-JOR-001");

        // 3. Asignar folio a t2
        var saveT2 = await fleetService.SaveTollBoothTicketFolioAsync(new SaveTollBoothTicketFolioLegacyRequest(
            t2.Id, 1, "TCK-ATL-002", 160m, "admin"));
        saveT2.IsSuccess.Should().BeTrue();
        saveT2.Value.TicketFolio.Should().Be("TCK-ATL-002");

        // 4. Solicitar autorización con todos los folios capturados debe proceder exitosamente
        var okAuth = await fleetService.RequestTollBoothAuthorizationAsync(new RequestTollBoothAuthorizationLegacyRequest(
            1, 501, "BIT-501", "auditor@vortex.com", null, "admin"));
        okAuth.IsSuccess.Should().BeTrue();

        // 5. Verificar que el estatus cambió a SOLICITADO
        var query = await fleetService.GetTollBoothExpenseAuthorizationsAsync(1, 501);
        query.IsSuccess.Should().BeTrue();
        query.Value.Should().HaveCount(2);
        query.Value.Should().OnlyContain(x => x.AuthorizationStatus == "SOLICITADO");
    }
}
