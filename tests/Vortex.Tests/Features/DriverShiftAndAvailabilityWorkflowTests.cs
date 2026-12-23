using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class DriverShiftAndAvailabilityWorkflowTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DriverAvailabilityWorkflowTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private static Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IDriverShiftAndAvailabilityPolicy>(1))
            .Returns(new DefaultDriverShiftAndAvailabilityPolicy());
        mock.Setup(p => p.GetPolicy<IDriverShiftAndAvailabilityPolicy>(2))
            .Returns(new StrictProfileDriverShiftAndAvailabilityPolicy());
        return mock;
    }

    private static DriverShiftAndAvailabilityService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        var logger = NullLogger<DriverShiftAndAvailabilityService>.Instance;
        return new DriverShiftAndAvailabilityService(context, policyMock.Object, logger);
    }

    [Fact]
    public async Task Service_RegisterAbsenceIncident_WithAdvanceNotice_CreatesPendingIncident()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var startDate = DateTime.UtcNow.Date.AddDays(3);
        var noticeDate = DateTime.UtcNow.Date;

        var request = new RegisterDriverAbsenceIncidentRequest(
            CompanyId: 1,
            DriverId: 105,
            DriverName: "Armando Garza",
            AbsenceTypeCode: "PERMISO_GOCE",
            AbsenceTypeName: "Permiso con Goce de Sueldo",
            StartDateUtc: startDate,
            EndDateUtc: startDate.AddDays(2),
            TotalDaysCount: 3,
            IsPreNotified: true,
            NoticeDateUtc: noticeDate,
            SupportingDocumentFolio: "DOC-PERMISO-2026-99",
            Reason: "Trámite de renovación de licencia federal",
            CreatedBy: "HR_OFFICER"
        );

        var result = await service.CreateAbsenceIncidentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IncidentFolio.Should().StartWith("INC-");
        result.Value.Status.Should().Be("PENDING");
        result.Value.TotalDaysCount.Should().Be(3);
        result.Value.NoticeAdvanceHours.Should().Be(72);
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Service_ApproveAbsenceIncident_UpdatesIncidentAndAvailabilityStatus()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var startDate = DateTime.UtcNow.Date;
        var regRequest = new RegisterDriverAbsenceIncidentRequest(
            CompanyId: 1,
            DriverId: 106,
            DriverName: "Miguel Torres",
            AbsenceTypeCode: "INCAPACIDAD_IMSS",
            AbsenceTypeName: "Incapacidad Médica por Enfermedad General",
            StartDateUtc: startDate,
            EndDateUtc: startDate.AddDays(1),
            TotalDaysCount: 2,
            IsPreNotified: false,
            NoticeDateUtc: null,
            SupportingDocumentFolio: "IMSS-FOLIO-778899",
            Reason: "Cuadro gripal severo",
            CreatedBy: "MEDICO_EMPRESA"
        );

        var registered = await service.CreateAbsenceIncidentAsync(regRequest);
        registered.IsSuccess.Should().BeTrue();

        await service.CreateDailyAvailabilityAsync(new RegisterDriverDailyAvailabilityRequest(
            CompanyId: 1,
            AvailabilityDateUtc: startDate,
            DriverId: 106,
            DriverName: "Miguel Torres",
            DriverEmployeeNumber: "EMP-106",
            AssignedTractorId: null,
            TractorEconomicNumber: null,
            AssignedTrailerId: null,
            TrailerEconomicNumber: null,
            OperationalCellId: null,
            OperationalCellName: null,
            AvailabilityStatus: "DISPONIBLE",
            DrivingHoursAccumulated: 0,
            RestHoursAccumulated: 0,
            IsOnCallGuard: false,
            IsTeamDrivingEligible: false,
            Notes: "",
            CreatedBy: "INIT"
        ));

        var approveRequest = new ApproveDriverAbsenceIncidentRequest(
            IncidentId: registered.Value!.Id,
            CompanyId: 1,
            ApprovedByUserId: 50,
            ApprovedByUserName: "DIRECTOR_RH",
            ResolutionNotes: "Aprobado conforme al certificado IMSS recibido"
        );

        var result = await service.ApproveAbsenceIncidentAsync(approveRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("APPROVED");
        result.Value.ApprovedByUserName.Should().Be("DIRECTOR_RH");

        var availRecords = await service.GetDailyAvailabilityRecordsAsync(1, startDate);
        availRecords.Value!.First(a => a.DriverId == 106).AvailabilityStatus.Should().Be("INCAPACIDAD_MEDICA");
    }

    [Fact]
    public async Task Service_CreateOperationalWorkCell_AndAssignDriver_Success()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var cellReq = new CreateOperationalWorkCellRequest(
            CompanyId: 1,
            CellCode: "CEL-NORTE-01",
            CellName: "Célula Monterrey - Laredo Transfer",
            SupervisorUserId: 15,
            SupervisorName: "Gerardo Ramos Supervisor",
            PrimaryOperatingZone: "Corredor Monterrey - Nuevo Laredo",
            TargetDriversCapacity: 25,
            Notes: "Operaciones de cruce fronterizo",
            CreatedBy: "OPS_MANAGER"
        );

        var cellResult = await service.CreateWorkCellAsync(cellReq);

        cellResult.IsSuccess.Should().BeTrue();
        cellResult.Value!.CellCode.Should().Be("CEL-NORTE-01");

        var assignReq = new AssignDriverToCellRequest(
            OperationalWorkCellId: cellResult.Value.Id,
            CompanyId: 1,
            DriverId: 107,
            DriverName: "Héctor Valenzuela",
            DriverCategory: "TRANSFER_CRUCE",
            IsPostureroGuard: true,
            DesignatedTractorId: 202,
            DesignatedTractorEconomicNumber: "TR-602",
            DesignatedTrailerId: 302,
            DesignatedTrailerEconomicNumber: "REM-902",
            IsTeamDrivingEligible: false,
            TeamPartnerDriverId: null,
            TeamPartnerDriverName: null,
            CreatedBy: "SUPERVISOR_CELULA"
        );

        var assignResult = await service.AssignDriverToCellAsync(assignReq);
        assignResult.IsSuccess.Should().BeTrue();
        assignResult.Value!.DriverName.Should().Be("Héctor Valenzuela");
        assignResult.Value.IsPostureroGuard.Should().BeTrue();
        assignResult.Value.OperationalWorkCellName.Should().Be("Célula Monterrey - Laredo Transfer");

        var assignments = await service.GetCellAssignmentsAsync(cellResult.Value.Id);
        assignments.Value!.Should().HaveCount(1);
    }

    [Fact]
    public async Task Service_CreateWeeklySchedule_AndCalculateKpis_Success()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var scheduleReq = new CreateDriverWeeklyShiftScheduleRequest(
            CompanyId: 1,
            DriverId: 108,
            DriverName: "Alejandro Luna",
            WeekNumber: 42,
            Year: 2026,
            ShiftPatternName: "Rotativo-5x2",
            MondayActive: true,
            MondayStartTime: new TimeSpan(6, 0, 0),
            MondayEndTime: new TimeSpan(14, 0, 0),
            TuesdayActive: true,
            TuesdayStartTime: new TimeSpan(6, 0, 0),
            TuesdayEndTime: new TimeSpan(14, 0, 0),
            WednesdayActive: true,
            WednesdayStartTime: new TimeSpan(6, 0, 0),
            WednesdayEndTime: new TimeSpan(14, 0, 0),
            ThursdayActive: true,
            ThursdayStartTime: new TimeSpan(6, 0, 0),
            ThursdayEndTime: new TimeSpan(14, 0, 0),
            FridayActive: true,
            FridayStartTime: new TimeSpan(6, 0, 0),
            FridayEndTime: new TimeSpan(14, 0, 0),
            SaturdayActive: false,
            SaturdayStartTime: null,
            SaturdayEndTime: null,
            SundayActive: false,
            SundayStartTime: null,
            SundayEndTime: null,
            CreatedBy: "TRAFFIC_LEAD"
        );

        var schedResult = await service.CreateWeeklyScheduleAsync(scheduleReq);

        schedResult.IsSuccess.Should().BeTrue();
        schedResult.Value!.TotalScheduledHours.Should().Be(40.0m);
        schedResult.Value.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();

        await service.CreateDailyAvailabilityAsync(new RegisterDriverDailyAvailabilityRequest(
            CompanyId: 1,
            AvailabilityDateUtc: DateTime.UtcNow.Date,
            DriverId: 108,
            DriverName: "Alejandro Luna",
            DriverEmployeeNumber: "EMP-108",
            AssignedTractorId: null,
            TractorEconomicNumber: null,
            AssignedTrailerId: null,
            TrailerEconomicNumber: null,
            OperationalCellId: null,
            OperationalCellName: null,
            AvailabilityStatus: "DISPONIBLE",
            DrivingHoursAccumulated: 0,
            RestHoursAccumulated: 10,
            IsOnCallGuard: true,
            IsTeamDrivingEligible: true,
            Notes: "",
            CreatedBy: "SYSTEM"
        ));

        await service.EvaluateRestCycleAsync(new EvaluateDriverRestCycleRequest(
            CompanyId: 1,
            DriverId: 108,
            DriverName: "Alejandro Luna",
            ShiftDateUtc: DateTime.UtcNow.Date,
            DrivingHoursAccumulated: 8.0m,
            RestHoursAccumulated: 10.0m,
            LastBreakStartUtc: null,
            LastBreakDurationMinutes: 30,
            ContinuousDrivingHoursWithoutBreak: 4.0m,
            AuditorUser: "SAFETY"
        ));

        var kpis = await service.GetAvailabilityKpisAsync(1);
        kpis.IsSuccess.Should().BeTrue();
        kpis.Value!.TotalDriversAvailable.Should().Be(1);
        kpis.Value.OnCallGuardsAvailable.Should().Be(1);
        kpis.Value.TeamDriversCount.Should().Be(1);
        kpis.Value.ComplianceRatePercentage.Should().Be(100.0m);
        kpis.Value.Nom087ViolationsCount.Should().Be(0);
    }
}
