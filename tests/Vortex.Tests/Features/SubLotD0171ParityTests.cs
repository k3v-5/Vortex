using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0171ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static PettyCashService CreatePettyCashService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new PettyCashService(db, pp.Object);
    }

    private static TrailerInterchangeService CreateTrailerInterchangeService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITrailerInterchangePolicy>(It.IsAny<int>())).Returns(new DefaultTrailerInterchangePolicy());

        var val1 = new Mock<IValidator<CreateTrailerInterchangeDto>>();
        var val2 = new Mock<IValidator<AddTrailerDamageDto>>();
        var val3 = new Mock<IValidator<CreateTrailerLineOwnerDto>>();
        var val4 = new Mock<IValidator<RegisterYardMovementDto>>();
        var val5 = new Mock<IValidator<RegisterAuthorizedTractorDto>>();

        return new TrailerInterchangeService(db, pp.Object, val1.Object, val2.Object, val3.Object, val4.Object, val5.Object);
    }

    private static YardManagementService CreateYardManagementService(VortexDbContext db, int companyId = 1)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("ADMIN");

        return new YardManagementService(db, pp.Object, tenantMock.Object, NullLogger<YardManagementService>.Instance);
    }

    [Fact]
    public async Task AbcMovimientosCajaChicaDetalle_ValidatesLimit2000_InsertsAndDeletesDetailWithTaxes()
    {
        using var db = CreateDb("D0171_PettyCashDetail_Tests");
        var service = CreatePettyCashService(db);

        // 1. Validation: Neto > 2000
        var reqOverLimit = new SavePettyCashMovementDetailDto(
            0, 101, 5, "PROV-TEST", "F-999", DateTime.UtcNow, "Consumibles", "FACTURA", "Obs", 2500m, 2500.50m, null, null, null, null, 1, "TEST_USER");
        var resOverLimit = await service.SavePettyCashMovementDetailLegacyAsync(reqOverLimit);
        resOverLimit.IsSuccess.Should().BeFalse();
        resOverLimit.Error.Should().Be("El comprobante no debe ser mayor a la Cantidad de $2000.00 .");

        // 2. Insert valid detail
        var reqValid = new SavePettyCashMovementDetailDto(
            0, 101, 5, "PROV-TEST", "F-999", DateTime.UtcNow, "Consumibles", "FACTURA", "Obs", 1500m, 1740m, null, null, null, null, 1, "TEST_USER");
        var resValid = await service.SavePettyCashMovementDetailLegacyAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.Message.Should().Be("El registro fue Guardado");
        var detailId = resValid.Value.Id;

        // 3. Add Tax
        var taxReq = new AddPettyCashDetailTaxDto(detailId, "IVA", 16m, 1m, 240m, 1, "TEST_USER");
        var taxRes = await service.AddPettyCashDetailTaxLegacyAsync(taxReq);
        taxRes.IsSuccess.Should().BeTrue();
        taxRes.Value!.Message.Should().Contain("Guardado");

        // 4. Get by ID
        var getRes = await service.GetPettyCashMovementDetailByIdLegacyAsync(1, detailId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Taxes.Should().HaveCount(1);

        // 5. Delete Tax
        var delTaxRes = await service.DeletePettyCashDetailTaxLegacyAsync(taxRes.Value.Id, "TEST_USER");
        delTaxRes.IsSuccess.Should().BeTrue();
        delTaxRes.Value.Should().Contain("fue Cancelado!.");

        // 6. Delete Detail
        var delDetailRes = await service.DeletePettyCashMovementDetailLegacyAsync(1, detailId, "TEST_USER");
        delDetailRes.IsSuccess.Should().BeTrue();
        delDetailRes.Value.Should().Be($" Tipo de Gasto {detailId} Eliminado.");
    }

    [Fact]
    public async Task AbcMovimientosCajaChicaEntradasSalidas_ValidatesNetoAndConcept_InsertsAndDeletesCashMovement()
    {
        using var db = CreateDb("D0171_PettyCashCashMovements_Tests");
        var service = CreatePettyCashService(db);

        // 1. Validation: Neto <= 0 or Concepto <= 0
        var reqInvalid = new SavePettyCashCashMovementDto(
            0, 1, 5, 12, "F-123", DateTime.UtcNow, "SIN COMPROBANTE", "Observaciones", 0m, 0m, null, null, 0, 1, "GASTO", 1, "TEST_USER");
        var resInvalid = await service.SavePettyCashCashMovementLegacyAsync(reqInvalid);
        resInvalid.IsSuccess.Should().BeFalse();
        resInvalid.Error.Should().Be("Seleccione el concepto e indique el importe.");

        // 2. Insert valid cash movement
        var reqValid = new SavePettyCashCashMovementDto(
            0, 1, 5, 12, "F-123", DateTime.UtcNow, "SIN COMPROBANTE", "Observaciones", 350m, 350m, null, null, 2, 1, "GASTO CAJA", 1, "TEST_USER");
        var resValid = await service.SavePettyCashCashMovementLegacyAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.Message.Should().Be($" Movimiento Caja Chica {resValid.Value.Id} Guardado.");
        var movId = resValid.Value.Id;

        // 3. Read (and verify uppercase Observaciones per legacy)
        var getRes = await service.GetPettyCashCashMovementByIdLegacyAsync(1, movId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Record!.Neto.Should().Be(350m);
        getRes.Value.Record.Observaciones.Should().Be("OBSERVACIONES");

        // 4. Delete
        var delRes = await service.DeletePettyCashCashMovementLegacyAsync(1, movId, "TEST_USER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Movimiento {movId} Eliminado.");
    }

    [Fact]
    public async Task AbcMovimientosCajaExtranjera_ValidatesRequiredFields_InsertsAndDeletesMovement()
    {
        using var db = CreateDb("D0171_ForeignTrailerMovements_Tests");
        db.GeographicLocalityLegacyRecords.AddRange(
            new GeographicLocalityLegacyRecord { Id = 10, CompanyId = 1, LocalityName = "Patio Nuevo Laredo" },
            new GeographicLocalityLegacyRecord { Id = 20, CompanyId = 1, LocalityName = "Bodega Laredo TX" });
        await db.SaveChangesAsync();

        var service = CreateTrailerInterchangeService(db);

        // 1. Missing required field
        var reqInvalid = new SaveForeignTrailerMovementDto(
            0, 0, 1, 2, 1, "TIPO", "SUBTIPO", 500m, "PESOS", 1.0m, 3, DateTime.UtcNow, null, 4, "Obs", null, null, null, null, null, false, null, null, null, null, null, null, true, 1, "TEST_USER");
        var resInvalid = await service.SaveForeignTrailerMovementLegacyAsync(reqInvalid);
        resInvalid.IsSuccess.Should().BeFalse();
        resInvalid.Error.Should().Be("Se deben capurar todos los datos requeridos");

        // 2. Valid save (PESOS normalizes exchange rate to 1.0)
        var reqValid = new SaveForeignTrailerMovementDto(
            0, 10, 1, 2, 1, "ENTREGA", "NORMAL", 850m, "PESOS", 0m, 3, DateTime.UtcNow, DateTime.UtcNow.AddDays(1), 4, "Obs", 99, "SUB", "AGENCIA", "DESTINO", "RUTA-1", false, null, null, 10, 20, 15, 20, true, 1, "TEST_USER");
        var resValid = await service.SaveForeignTrailerMovementLegacyAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.Message.Should().Be("El movimiento se ha guardado");
        resValid.Value.Record!.TipoDeCambio.Should().Be(1.0m);
        var movId = resValid.Value.Id;

        // 3. Read + Tenant Isolation
        var getRes = await service.GetForeignTrailerMovementByIdLegacyAsync(1, movId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Record!.ImporteMovimiento.Should().Be(850m);
        var wrongTenant = await service.GetForeignTrailerMovementByIdLegacyAsync(2, movId);
        wrongTenant.IsSuccess.Should().BeFalse();

        // 4. Origin/Dest distribution from real DB localities
        var distRes = await service.GetOriginDestinationDistributionLegacyAsync(1, 10, 20);
        distRes.IsSuccess.Should().BeTrue();
        distRes.Value!.NombreOrigen.Should().Be("Patio Nuevo Laredo");
        distRes.Value.NombreDestino.Should().Be("Bodega Laredo TX");

        // 5. Delete
        var delRes = await service.DeleteForeignTrailerMovementLegacyAsync(1, movId, "TEST_USER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($"El registro <b>{movId}</b> fue Cancelado!.");
    }

    [Fact]
    public async Task AbcMovimientosCajaExtranjeraLARMONT_ValidatesRequiredFieldsAndDate_InsertsAndDeletesMovement()
    {
        using var db = CreateDb("D0171_ForeignTrailerLarmontMovements_Tests");
        db.TripLogs.Add(new TripLog
        {
            Id = 101,
            CompanyId = 1,
            TrailerUnitId = 500,
            TrailerEconomicNumber = "CAJA-EXT-500",
            ScheduledDepartureUtc = DateTime.UtcNow,
            ScheduledArrivalUtc = DateTime.UtcNow.AddHours(4)
        });
        await db.SaveChangesAsync();

        var service = CreateTrailerInterchangeService(db);

        // 1. Missing colocador
        var reqNoColocador = new SaveForeignTrailerLarmontMovementDto(
            0, null, 10, 1, 2, "SUBTIPO", 1200m, "PESOS", 1.0m, 3, DateTime.UtcNow, "", null, null, 4, "Obs", null, null, null, null, null, null, false, false, null, null, null, null, null, true, 1, "TEST_USER");
        var resNoColocador = await service.SaveForeignTrailerLarmontMovementLegacyAsync(reqNoColocador);
        resNoColocador.IsSuccess.Should().BeFalse();
        resNoColocador.Error.Should().Be("Se deben capurar todos los datos requeridos");

        // 2. Missing all dates
        var reqNoDates = new SaveForeignTrailerLarmontMovementDto(
            0, null, 10, 1, 2, "SUBTIPO", 1200m, "PESOS", 1.0m, 3, null, "COLOCADOR", null, null, 4, "Obs", null, null, null, null, null, null, false, false, null, null, null, null, null, true, 1, "TEST_USER");
        var resNoDates = await service.SaveForeignTrailerLarmontMovementLegacyAsync(reqNoDates);
        resNoDates.IsSuccess.Should().BeFalse();
        resNoDates.Error.Should().Be("Se debe capturar al menos una fecha");

        // 3. Valid save
        var reqValid = new SaveForeignTrailerLarmontMovementDto(
            0, null, 10, 1, 2, "SUBTIPO", 1200m, "PESOS", 1.0m, 3, DateTime.UtcNow, "COLOCADOR", DateTime.UtcNow.AddDays(1), null, 4, "Obs", 55, "SUB", "AGENCIA", "DESTINO", "RUTA-LARMONT", "FORANEA", false, false, null, null, 1, 2, 25, true, 1, "TEST_USER");
        var resValid = await service.SaveForeignTrailerLarmontMovementLegacyAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.Message.Should().Be("El movimiento se ha guardado");
        var movId = resValid.Value.Id;

        // 4. Order trailer unit lookup from TripLog
        var unitRes = await service.GetOrderTrailerUnitLegacyAsync(1, 101);
        unitRes.IsSuccess.Should().BeTrue();
        unitRes.Value!.IdCaja.Should().Be(500);
        unitRes.Value.Caja.Should().Be("CAJA-EXT-500");

        // 5. Delete
        var delRes = await service.DeleteForeignTrailerLarmontMovementLegacyAsync(1, movId, "TEST_USER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($"El registro <b>{movId}</b> fue Cancelado!.");
    }

    [Fact]
    public async Task AbcMovimientosPatio_InsertsContainerMovement_SearchesAndDeletes()
    {
        using var db = CreateDb("D0171_YardContainerMovements_Tests");
        var service = CreateYardManagementService(db);

        // 1. Insert advanced yard container movement
        var req = new SaveAdvancedYardContainerMovementDto(
            0, DateTime.UtcNow, 15, 20, 100.5m, 150.2m, 1, "Observaciones movimiento patio", "CONT-12345", "BOOK-999", 5, 6, "SEAL-01", 1, 2, 3, 40, 1, 2, "64000", DateTime.UtcNow, DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(4), DateTime.UtcNow.AddHours(6), DateTime.UtcNow.AddHours(8), 1, 250m, 1, 1, "TEST_USER");
        var res = await service.SaveAdvancedYardContainerMovementLegacyAsync(req);
        res.IsSuccess.Should().BeTrue();
        res.Value!.Message.Should().Contain("|1");
        var movId = res.Value.Id;

        // 2. Read
        var getRes = await service.GetAdvancedYardContainerMovementByIdLegacyAsync(1, movId);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value!.Record!.NoContenedor.Should().Be("CONT-12345");
        getRes.Value.Record.Booking.Should().Be("BOOK-999");

        // 3. Search
        var searchRes = await service.SearchAdvancedYardContainerMovementLegacyAsync(1, movId.ToString());
        searchRes.IsSuccess.Should().BeTrue();
        searchRes.Value.Should().Contain(movId.ToString());

        // 4. Delete
        var delRes = await service.DeleteAdvancedYardContainerMovementLegacyAsync(1, movId, "TEST_USER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($"Movimiento de patio {movId} eliminado correctamente.");
    }
}
