using System;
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

public class SubLotD0198WarehouseAndSeparationTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    [Fact]
    public async Task AbcSolicitudAlmacen_Should_ValidateCurrencyAndCompanyDateParams_SupportSinArticulo_AndBlockHeaderCancelWhenAuthorized()
    {
        using var db = CreateDb("D0198_SupplyRequest");
        var wh = new WarehouseLocation { CompanyId = 31, WarehouseCode = "ALM-31", WarehouseName = "Almacen Central", Status = "ACTIVE" };
        db.WarehouseLocations.Add(wh);
        await db.SaveChangesAsync();

        var part = new WarehousePartItem
        {
            CompanyId = 31,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "BAL-31",
            Description = "Balata Trasera",
            CurrentStock = 12m,
            AverageUnitCost = 420m
        };
        db.WarehousePartItems.Add(part);
        db.CompanyParameterSettings.AddRange(
            new CompanyParameterSetting { CompanyId = 31, ParameterKey = "VALIDA_CAPTURA_FECHA_SOLICITUD", ParameterName = "ReqDate", ParameterValue = "1" },
            new CompanyParameterSetting { CompanyId = 31, ParameterKey = "VALIDA_FECHAS_ANTERIORES_PARA_SOLICITUD", ParameterName = "NoPast", ParameterValue = "1" },
            new CompanyParameterSetting { CompanyId = 31, ParameterKey = "VALIDA_FECHAS_FUTURAS_PARA_SOLICITUD", ParameterName = "NoFuture", ParameterValue = "1" });
        await db.SaveChangesAsync();

        var service = new WarehousePartsRequisitionService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<WarehousePartsRequisitionService>.Instance);
        var todayUtc = DateTime.UtcNow.Date.AddHours(12);

        (await service.SaveSupplyRequestLegacyAsync(new SaveWarehouseSupplyRequestLegacyRequest(
            0, 31, null, null, 50, "UNIDAD", 10, "T-10", todayUtc, todayUtc, "-1", null, null, "obs", "ALM_USR")))
            .Error.Should().Be("Favor de seleccionar una Moneda");

        (await service.SaveSupplyRequestLegacyAsync(new SaveWarehouseSupplyRequestLegacyRequest(
            0, 31, null, null, 50, "UNIDAD", 10, "T-10", null, null, "MXN", null, null, "obs", "ALM_USR")))
            .IsSuccess.Should().BeFalse();

        (await service.SaveSupplyRequestLegacyAsync(new SaveWarehouseSupplyRequestLegacyRequest(
            0, 31, null, null, 50, "UNIDAD", 10, "T-10", todayUtc, todayUtc.AddDays(-1), "MXN", null, null, "obs", "ALM_USR")))
            .IsSuccess.Should().BeFalse();

        (await service.SaveSupplyRequestLegacyAsync(new SaveWarehouseSupplyRequestLegacyRequest(
            0, 31, null, null, 50, "UNIDAD", 10, "T-10", todayUtc, todayUtc.AddDays(1), "MXN", null, null, "obs", "ALM_USR")))
            .IsSuccess.Should().BeFalse();

        var header = await service.SaveSupplyRequestLegacyAsync(new SaveWarehouseSupplyRequestLegacyRequest(
            0, 31, null, null, 50, "unidad", 10, "T-10", todayUtc, todayUtc, "mxn", 101, null, "urgente freno", "ALM_USR"));
        header.IsSuccess.Should().BeTrue();
        header.Value!.Message.Should().Be($"Solicitud Almacen {header.Value.Id} Guardada");
        header.Value.Request.Currency.Should().Be("MXN");
        header.Value.Request.DestinationType.Should().Be("UNIDAD");
        header.Value.Request.Observations.Should().Be("URGENTE FRENO");

        var missingCustomDesc = await service.AddSupplyRequestDetailLegacyAsync(new AddWarehouseSupplyRequestDetailLegacyRequest(
            31, header.Value.Id, null, true, wh.Id, 1, null, 2m, "  ", null, null, "ALM_USR"));
        missingCustomDesc.IsSuccess.Should().BeFalse();

        var partLine = await service.AddSupplyRequestDetailLegacyAsync(new AddWarehouseSupplyRequestDetailLegacyRequest(
            31, header.Value.Id, part.Id, false, wh.Id, 1, null, 3m, null, "Juego completo", "cambio preventivo", "ALM_USR"));
        partLine.IsSuccess.Should().BeTrue();
        partLine.Value!.Message.Should().Be($"Articulo {partLine.Value.DetailId} Guardada");
        partLine.Value.Detail.PartNumber.Should().Be("BAL-31");
        partLine.Value.Detail.DetailStatus.Should().Be("REGISTRADA");

        var sinArticuloLine = await service.AddSupplyRequestDetailLegacyAsync(new AddWarehouseSupplyRequestDetailLegacyRequest(
            31, header.Value.Id, null, true, wh.Id, 1, null, 1m, "tornillo especial 5/8", "nota", "urgente", "ALM_USR"));
        sinArticuloLine.IsSuccess.Should().BeTrue();
        sinArticuloLine.Value!.Detail.PartNumber.Should().Be("SIN ARTICULO");
        sinArticuloLine.Value.Detail.DetailStatus.Should().Be("SIN ARTICULO");
        sinArticuloLine.Value.Detail.PersonalDescription.Should().Be("TORNILLO ESPECIAL 5/8");

        var cancelPart = await service.CancelSupplyRequestDetailLegacyAsync(31, partLine.Value.DetailId, "Ya no requerido", "ALM_USR");
        cancelPart.IsSuccess.Should().BeTrue();
        cancelPart.Value.Should().Be($"El registro <b>{partLine.Value.DetailId}</b> fue Cancelado!.");

        var authEntity = await db.WarehouseSupplyRequestDetailLegacyRecords.SingleAsync(d => d.Id == sinArticuloLine.Value.DetailId);
        authEntity.DetailStatus = "AUTORIZADA";
        await db.SaveChangesAsync();

        var blockedHeaderCancel = await service.CancelSupplyRequestLegacyAsync(31, header.Value.Id, "ALM_USR");
        blockedHeaderCancel.IsSuccess.Should().BeFalse();
        blockedHeaderCancel.ErrorCode.Should().Be("0");

        var deletableHeader = await service.SaveSupplyRequestLegacyAsync(new SaveWarehouseSupplyRequestLegacyRequest(
            0, 31, null, null, 50, "TRABAJADOR", 101, "Juan", todayUtc, todayUtc, "MXN", 101, null, "Segunda solicitud", "ALM_USR"));
        await service.AddSupplyRequestDetailLegacyAsync(new AddWarehouseSupplyRequestDetailLegacyRequest(
            31, deletableHeader.Value!.Id, part.Id, false, wh.Id, 1, null, 1m, null, null, null, "ALM_USR"));

        var cancelAll = await service.CancelSupplyRequestLegacyAsync(31, deletableHeader.Value.Id, "ALM_DEL");
        cancelAll.IsSuccess.Should().BeTrue();
        cancelAll.Value.Should().Be("La Solicitud Almacen ha sido eliminada!.");
        (await service.ListSupplyRequestsLegacyAsync(99)).Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcSolicitudBaja_Should_ValidateRequesterTargetAndObservations_PreventDuplicatePending_AndSoftDelete()
    {
        using var db = CreateDb("D0198_SeparationRequest");
        var service = new SeveranceSettlementService(db, Array.Empty<ISeveranceSettlementPolicy>());

        (await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            0, 41, null, 0, null, 200, "Operador", "Motivo", "HR_USR"))).IsSuccess.Should().BeFalse();

        (await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            0, 41, null, 100, "Supervisor", 200, "Operador", "   ", "HR_USR"))).IsSuccess.Should().BeFalse();

        (await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            0, 41, 99999, 100, "Supervisor", 200, "Operador", "Renuncia voluntaria", "HR_USR")))
            .ErrorCode.Should().Be("NOT_FOUND");

        var saved = await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            0, 41, null, 100, "Jefe Trafico", 200, "Pedro Solis", "Incumplimiento reiterado", "HR_USR"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue actualizado!.");
        saved.Value.Request.RequestStatus.Should().Be("PENDIENTE");

        var duplicate = await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            0, 41, null, 100, "Jefe Trafico", 200, "Pedro Solis", "Segundo intento", "HR_USR"));
        duplicate.IsSuccess.Should().BeFalse();

        var otherCompany = await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            0, 42, null, 100, "Jefe Trafico", 200, "Pedro Solis", "Misma persona otro tenant", "HR_USR"));
        otherCompany.IsSuccess.Should().BeTrue();

        var updated = await service.SaveSeparationRequestLegacyAsync(new SaveEmployeeSeparationRequestLegacyRequest(
            saved.Value.Id, 41, null, 100, "Jefe Trafico", 200, "Pedro Solis", "Acta administrativa adjunta", "HR_USR"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Request.Observations.Should().Be("Acta administrativa adjunta");

        var filtered = await service.ListSeparationRequestsLegacyAsync(41, "acta administrativa");
        filtered.Value!.Should().ContainSingle(r => r.Id == saved.Value.Id);

        var deleted = await service.DeleteSeparationRequestLegacyAsync(41, saved.Value.Id, "HR_DEL");
        deleted.IsSuccess.Should().BeTrue();
        (await service.ListSeparationRequestsLegacyAsync(41)).Value!.Should().BeEmpty();
    }
}
