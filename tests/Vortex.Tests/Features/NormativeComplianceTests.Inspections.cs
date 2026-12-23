using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public partial class NormativeComplianceTests
{
    [Fact]
    public async Task Service_CreateWeightDimensionAudit_ValidatesAndSavesSuccessfully()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateWeightDimensionAuditRequest(
            UnitId: 1,
            EconomicNumber: "TR-101",
            Trailer1Id: null,
            Trailer1EconomicNumber: null,
            Trailer2Id: null,
            Trailer2EconomicNumber: null,
            DollyId: null,
            DollyEconomicNumber: null,
            ConfigurationCode: "T3-S2",
            RoadClassification: "ET",
            MaximumAuthorizedWeightKg: 46500.0m,
            ActualGrossWeightKg: 45000.0m,
            TareWeightKg: 15000.0m,
            PayloadWeightKg: 30000.0m,
            TotalLengthMeters: 16.50m,
            MaxAuthorizedLengthMeters: 16.50m,
            TotalWidthMeters: 2.55m,
            TotalHeightMeters: 4.15m,
            HasConnectivityAuthorization: false,
            ConnectivityAuthorizationFolio: null,
            ConnectivityAuthorizationExpiryDateUtc: null,
            ScaleTicketFolio: "TKT-BASC-001",
            OriginLocation: "Monterrey",
            DestinationLocation: "Saltillo",
            InspectorNotes: "Auditoría en orden"
        );

        var result = await service.CreateWeightDimensionAuditAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AuditFolio.Should().StartWith("AUD-NOM012-");
        result.Value.ComplianceStatus.Should().Be("APROBADO_CONFORME");

        var dbRecord = await context.VehicleWeightAndDimensionAudits.FirstOrDefaultAsync();
        dbRecord.Should().NotBeNull();
        dbRecord!.ActualGrossWeightKg.Should().Be(45000.0m);
    }

    [Fact]
    public async Task Service_CreateInspection_CriticalDefectSetsOutOfServiceAndMaintenanceOrder()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateInspectionRequest(
            UnitId: 2,
            EconomicNumber: "TR-102",
            OperatorId: 1,
            OperatorName: "Juan Pérez",
            InspectorName: "Ing. Inspector",
            InspectionDateUtc: DateTime.UtcNow,
            OdometerKm: 120000.0m,
            InspectionType: "PRE_VIAJE_PATIO",
            Comments: "Falla severa de frenado",
            UvaDictamenFolio: null,
            UvaVerificationCenter: null,
            UvaHologramNumber: null,
            UvaValidityExpirationDateUtc: null,
            Items: new List<CreateInspectionItemRequest>
            {
                new("FRENOS", "Línea neumática principal", "NG_CRITICO", "Fuga audible en acople de manguera", "Reemplazo de manguera")
            }
        );

        var result = await service.CreateInspectionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.OverallResult.Should().Be("DEFECTO_CRITICO_FUERA_SERVICIO");
        result.Value.IsOutOfService.Should().BeTrue();
        result.Value.MaintenanceOrderId.Should().BePositive();

        var dbInspection = await context.PhysicalMechanicalInspections.FirstOrDefaultAsync();
        dbInspection.Should().NotBeNull();
        dbInspection!.IsOutOfService.Should().BeTrue();
    }

    [Fact]
    public async Task Service_RegisterDriverDutyStatus_SavesLogAndAlert()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new RegisterDriverDutyStatusRequest(
            OperatorId: 10,
            OperatorName: "Carlos Ramírez",
            UnitId: 5,
            EconomicNumber: "TR-505",
            TripAssignmentFolio: "ASG-881",
            DutyStatus: "DRIVING",
            StartTimeUtc: DateTime.UtcNow.AddMinutes(-340),
            DurationMinutes: 340,
            ContinuousDrivingMinutes: 340, 
            Accumulated24hDrivingMinutes: 680,
            RestPeriodMinutes: 480,
            WeeklyAccumulatedHours: 42.0m,
            LocationName: "Carretera Federal 57",
            Latitude: 21.156m,
            Longitude: -100.932m,
            SupervisorAcknowledgmentNotes: "Conducción en ruta"
        );

        var result = await service.CreateDriverDutyStatusAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ViolationType.Should().Be("EXCESO_CONDUCCION_CONTINUA_5H");
        result.Value.IsAlertActive.Should().BeTrue();

        var dbLog = await context.DriverElectronicLogRecords.FirstOrDefaultAsync();
        dbLog.Should().NotBeNull();
        dbLog!.ViolationType.Should().Be("EXCESO_CONDUCCION_CONTINUA_5H");
    }

    [Fact]
    public async Task Service_AcknowledgeDriverLogAlert_ClearsAlertStatus()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var log = new DriverElectronicLogRecord
        {
            Id = 1,
            CompanyId = 1,
            LogFolio = "ELD-TEST-001",
            OperatorId = 10,
            OperatorName = "Carlos Ramírez",
            UnitId = 5,
            EconomicNumber = "TR-505",
            DutyStatus = "DRIVING",
            StartTimeUtc = DateTime.UtcNow.AddMinutes(-340),
            DurationMinutes = 340,
            ContinuousDrivingMinutes = 340,
            Accumulated24hDrivingMinutes = 680,
            RestPeriodMinutes = 480,
            WeeklyAccumulatedHours = 42.0m,
            LocationName = "Carretera Federal 57",
            Latitude = 21.156m,
            Longitude = -100.932m,
            ViolationType = "EXCESO_CONDUCCION_CONTINUA_5H",
            IsAlertActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        await context.DriverElectronicLogRecords.AddAsync(log);
        await context.SaveChangesAsync();

        var ackRequest = new AcknowledgeDriverLogAlertRequest(
            Notes: "Operador instruido para descenso inmediato en parador km 180",
            AcknowledgedBy: "TORRE_CONTROL"
        );

        var result = await service.AcknowledgeDriverLogAlertAsync(1, ackRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsAlertActive.Should().BeFalse();
        result.Value.AcknowledgedBy.Should().Be("TORRE_CONTROL");
    }

    [Fact]
    public async Task Service_RegisterSctPermit_CalculatesStatusCorrectly()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new RegisterSctPermitRequest(
            PermitFolio: "SICT-TEST-2026",
            PermitType: "AUTOTRANSPORTE_FEDERAL_CARGA",
            UnitId: 1,
            EconomicNumber: "TR-101",
            TrailerId: null,
            IssuedByAuthority: "SICT",
            IssuedDateUtc: DateTime.UtcNow.AddYears(-1),
            ExpirationDateUtc: DateTime.UtcNow.AddYears(1),
            DocumentUrl: "https://docs.vortex.com/permits/sict-test.pdf",
            Notes: "Permiso federal vigente"
        );

        var result = await service.CreateSctPermitAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("VIGENTE");

        var dbPermit = await context.SctRegulatoryPermits.FirstOrDefaultAsync();
        dbPermit.Should().NotBeNull();
        dbPermit!.Status.Should().Be("VIGENTE");
    }

    [Fact]
    public async Task Service_GetSummary_CalculatesAggregatedMetrics()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var insp1 = new PhysicalMechanicalInspection
        {
            Id = 1,
            CompanyId = 1,
            InspectionFolio = "INSP-001",
            UnitId = 1,
            EconomicNumber = "TR-101",
            InspectorName = "Inspector",
            OverallResult = "APROBADO_CONFORME",
            IsOutOfService = false,
            CreatedAtUtc = DateTime.UtcNow
        };
        var insp2 = new PhysicalMechanicalInspection
        {
            Id = 2,
            CompanyId = 1,
            InspectionFolio = "INSP-002",
            UnitId = 2,
            EconomicNumber = "TR-102",
            InspectorName = "Inspector",
            OverallResult = "DEFECTO_CRITICO_FUERA_SERVICIO",
            IsOutOfService = true,
            MaintenanceOrderId = 15002,
            CreatedAtUtc = DateTime.UtcNow
        };
        var audit = new VehicleWeightAndDimensionAudit
        {
            Id = 1,
            CompanyId = 1,
            AuditFolio = "AUD-001",
            UnitId = 1,
            EconomicNumber = "TR-101",
            ConfigurationCode = "T3-S2",
            RoadClassification = "ET",
            ComplianceStatus = "SOBREPESO_DETECTADO",
            CreatedAtUtc = DateTime.UtcNow
        };
        var log = new DriverElectronicLogRecord
        {
            Id = 1,
            CompanyId = 1,
            LogFolio = "ELD-001",
            OperatorId = 1,
            OperatorName = "Operador",
            UnitId = 1,
            EconomicNumber = "TR-101",
            DutyStatus = "DRIVING",
            ViolationType = "EXCESO_CONDUCCION_CONTINUA_5H",
            IsAlertActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        await context.PhysicalMechanicalInspections.AddRangeAsync(insp1, insp2);
        await context.VehicleWeightAndDimensionAudits.AddAsync(audit);
        await context.DriverElectronicLogRecords.AddAsync(log);
        await context.SaveChangesAsync();

        var result = await service.GetNormativeComplianceSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalInspectionsCount.Should().Be(2);
        result.Value.OutOfServiceUnitsCount.Should().Be(1);
        result.Value.ApprovedInspectionsCount.Should().Be(1);
        result.Value.OverweightAuditsCount.Should().Be(1);
        result.Value.ActiveEldAlertsCount.Should().Be(1);
    }
}
