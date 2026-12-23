using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave25LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave25Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L389ToL855_FreightOrdersAbcOrdenPedidoWorkshopAndYardHistory_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var freightSvc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());
        var baseLoad = new DateTime(2026, 3, 10, 8, 0, 0, DateTimeKind.Utc);
        var baseUnload = new DateTime(2026, 3, 11, 14, 0, 0, DateTimeKind.Utc);

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "VJ-1", "BK-1", null, baseUnload)))
            .Error.Should().Be("Fecha carga es requerida");

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "VJ-1", "BK-1", baseLoad, null)))
            .Error.Should().Be("Fecha descarga es requerida");

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "VJ-1", "BK-1", baseUnload, baseLoad)))
            .Error.Should().Be("La Fecha de Descarga debe ser mayor a la de Carga");

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "", "BK-1", baseLoad, baseUnload)))
            .Error.Should().Be("El No. Viaje es requerido.");

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "VJ-1", "", baseLoad, baseUnload)))
            .Error.Should().Be("El campo Referencia Booking es requerido.");

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "VJ-1", "BK-1", baseLoad, baseUnload, Trailer1Number: "", Trailer2Number: "REM-2")))
            .Error.Should().Be("Para guardar el remolque 2 primero se tiene que guardar el remolque 1 ");

        (await freightSvc.SaveFreightOrderOrDispatchWave25Async(new FreightOrderDispatchOrderWave25Request(
            CompanyOne, "PEDIDO_V3", "PED-25", "VJ-1", "BK-1", baseLoad, baseUnload, Trailer1Number: "REM-1", Trailer2Number: "REM-2")))
            .IsSuccess.Should().BeTrue();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.SaveWorkshopAppointmentsOrServiceOrderWave25Async(
            new WorkshopAppointmentsExternalOrderWave25Request(CompanyOne, "CITA_TALLER", "CT-25", 1, 950m)))
            .IsSuccess.Should().BeTrue();

        var yardSvc = new YardManagementService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<YardManagementService>.Instance);
        (await yardSvc.SaveYardOriginsOrTraceabilityHistoryWave25Async(
            new YardOriginsDestHistoryWave25Request(CompanyOne, "TRAZABILIDAD", 1, "PAT-25", "T-105")))
            .IsSuccess.Should().BeTrue();

        new FreightOrderDispatchOrderWave25RequestValidator()
            .Validate(new FreightOrderDispatchOrderWave25Request(CompanyOne, "PEDIDO", "P1", "VJ1", "BK1", baseLoad, baseUnload, "", "R2"))
            .IsValid.Should().BeFalse();
    }
}
