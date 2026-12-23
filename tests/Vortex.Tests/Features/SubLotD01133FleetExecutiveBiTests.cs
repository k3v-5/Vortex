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
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01133FleetExecutiveBiTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_SubLotD01133_FEB_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static ITenantContext CreateTenantContext(int companyId = 1)
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(c => c.CurrentCompanyId).Returns(companyId);
        mock.Setup(c => c.CurrentUser).Returns("TestUser");
        return mock.Object;
    }

    private static FleetMasterService CreateFleetMasterService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenantContext(1),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(),
        Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(),
        Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static ExecutiveBiService CreateExecutiveBiService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateKpiTargetRequest>>(),
        Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
        NullLogger<ExecutiveBiService>.Instance);

    [Fact]
    public async Task L683_TripCancellationAudit_CancelWithAudit_CancelsFuelVoucherAndStoresLog()
    {
        var context = CreateInMemoryDbContext();
        var service = CreateFleetMasterService(context);

        var cancelReq = new CancelTripWithAuditRequest(
            1, 2045, "VIAJE-2026-0045", 55, "TR-055",
            102, "Roberto Hernandez", "FALLA_MECANICA_GRAVE",
            "Falla en diferencial antes de salida a ruta", "DespachadorTurno",
            "Patio Central", "Monterrey", 450.0m, 3500.0m, true);

        var cancelRes = await service.CancelTripWithAuditAsync(cancelReq);
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Status.Should().Be("CANCELADO");
        cancelRes.Value.IsFuelVoucherCancelled.Should().BeTrue();
        cancelRes.Value.RecoveredFuelLiters.Should().Be(450.0m);

        var listRes = await service.GetTripCancellationAuditLogsAsync(new TripCancellationAuditFilterRequest(1, 55));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].CancellationReasonCode.Should().Be("FALLA_MECANICA_GRAVE");
    }

    [Fact]
    public async Task L684_EcmDownloadLog_RegisterAndQueryParameters_WorksCorrectly()
    {
        var context = CreateInMemoryDbContext();
        var service = CreateFleetMasterService(context);

        var ecmReq = new RegisterEcmEngineDownloadRecordRequest(
            1, 88, "TR-088", DateTime.UtcNow, "ISX15-8839201",
            450200.5m, 12500.0m, 1850.0m, 185000.0m, 9200.0m,
            2.43m, 108.5m, 3, 0, "TecnicoECM", "ECM_TR088_20261116.ddl");

        var ecmRes = await service.RegisterEcmDownloadAsync(ecmReq);
        ecmRes.IsSuccess.Should().BeTrue();
        ecmRes.Value.UnitNumber.Should().Be("TR-088");
        ecmRes.Value.AverageFuelYieldKmPerLiter.Should().Be(2.43m);
        ecmRes.Value.MaxSpeedKmH.Should().Be(108.5m);
        ecmRes.Value.Status.Should().Be("PROCESADO");

        var listRes = await service.GetEcmDownloadLogsAsync(new EcmDownloadLogFilterRequest(1, 88));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task L685_EldHoursOfService_DetectsNom087RestBreakViolationAndDailyShiftViolation()
    {
        var context = CreateInMemoryDbContext();
        var service = CreateExecutiveBiService(context);

        // Caso 1: Conducción > 300 minutos sin pausa de descanso obligatoria (Infracción NOM-087)
        var drivingReqViolation = new RegisterEldDutyEventRequest(
            1, 201, "Carlos Sanchez", 44, "TR-044", DateTime.UtcNow.Date,
            "DRIVING", DateTime.UtcNow.AddMinutes(-330), DateTime.UtcNow,
            330, 330, 330, false, "25.6866,-100.3161");

        var res1 = await service.RegisterEldDutyEventAsync(drivingReqViolation);
        res1.IsSuccess.Should().BeTrue();
        res1.Value.HasViolation.Should().BeTrue();
        res1.Value.ViolationType.Should().Be("EXCESO_CONDUCCION_SIN_PAUSA_NOM087");
        res1.Value.Status.Should().Be("CON_INFRACCION");

        // Caso 2: Conducción dentro del límite con pausa de descanso obligatoria tomada (Válido)
        var drivingReqValid = new RegisterEldDutyEventRequest(
            1, 202, "Miguel Morales", 45, "TR-045", DateTime.UtcNow.Date,
            "DRIVING", DateTime.UtcNow.AddMinutes(-270), DateTime.UtcNow,
            270, 270, 270, true, "25.6866,-100.3161");

        var res2 = await service.RegisterEldDutyEventAsync(drivingReqValid);
        res2.IsSuccess.Should().BeTrue();
        res2.Value.HasViolation.Should().BeFalse();
        res2.Value.ViolationType.Should().BeNull();
        res2.Value.Status.Should().Be("VALIDO");

        var listRes = await service.GetEldHoursOfServiceLogsAsync(new EldHoursOfServiceFilterRequest(1, null, null, null, null, null, true));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].OperatorName.Should().Be("Carlos Sanchez");
    }
}
