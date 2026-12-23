using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features
{
    public class PredictiveMaintenanceWorkflowTests
    {
        [Fact]
        public async Task CreateWorkshopAsync_ValidRequest_ShouldPersistAndReturnDto()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var request = new CreateMaintenanceWorkshopRequest(
                WorkshopCode: "TAL-MTY-01",
                WorkshopName: "Taller Patio Monterrey Central",
                WorkshopType: "PROPIO_PATIO",
                YardLocation: "Patio Monterrey",
                Address: "Av. San Nicolás 400",
                ContactPhone: "81-8300-1122",
                ManagerName: "Ing. Roberto Múzquiz",
                CapacityBays: 6,
                HourlyLaborRate: 480.00m);

            var result = await service.CreateWorkshopAsync(request);

            result.IsSuccess.Should().BeTrue();
            result.Value.WorkshopCode.Should().Be("TAL-MTY-01");
            result.Value.CapacityBays.Should().Be(6);
            result.Value.HourlyLaborRate.Should().Be(480.00m);

            var dbWorkshop = await context.MaintenanceWorkshops.FirstOrDefaultAsync(w => w.WorkshopCode == "TAL-MTY-01");
            dbWorkshop.Should().NotBeNull();
            dbWorkshop!.Status.Should().Be("ACTIVO");
        }

        [Fact]
        public async Task CreateDiagnosticTroubleCodeAsync_ValidRequest_ShouldFormatDtcCode()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var request = new CreateDiagnosticTroubleCodeRequest(
                SpnCode: 100,
                FmiCode: 1,
                SystemCategory: "MOTOR",
                Description: "Baja presión de aceite de motor",
                DashLamp: "RED_STOP_LAMP",
                RecommendedAction: "Detener unidad inmediatamente",
                DerateRisk: true,
                MaxOperatingHoursBeforeLockout: 0);

            var result = await service.CreateDiagnosticTroubleCodeAsync(request);

            result.IsSuccess.Should().BeTrue();
            result.Value.DtcFormattedCode.Should().Be("SPN 100 FMI 1");
            result.Value.DashLamp.Should().Be("RED_STOP_LAMP");
            result.Value.DerateRisk.Should().BeTrue();
        }

        [Fact]
        public async Task RecordEcmTelematicsAsync_NormalTelematics_ShouldRecordSuccessfully()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var request = new RecordEcmTelematicsRequest(
                UnitId: 1,
                UnitEconomicNumber: "TR-101",
                OdometerKm: 125430.0m,
                EngineHours: 3450.0m,
                FuelConsumedTotalLiters: 48500.0m,
                InstantFuelEconomyKmPerLiter: 2.58m,
                DefLevelPercentage: 75.0m,
                DefConsumedTotalLiters: 1940.0m,
                EngineCoolantTempCelsius: 88.0m,
                EngineOilPressurePsi: 38.5m,
                ActiveDtcCount: 0,
                TelematicsProvider: "SAMSARA",
                Latitude: 25.6866m,
                Longitude: -100.3161m,
                IsIgnitionOn: true);

            var result = await service.CreateEcmTelematicsAsync(request);

            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be("NORMAL");
            result.Value.OdometerKm.Should().Be(125430.0m);
            result.Value.DefLevelPercentage.Should().Be(75.0m);
        }

        [Fact]
        public async Task RecordEcmTelematicsAsync_CriticalDefLevel_ShouldTriggerAlertAndCreateIncident()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var request = new RecordEcmTelematicsRequest(
                UnitId: 2,
                UnitEconomicNumber: "TR-202",
                OdometerKm: 210850.0m,
                EngineHours: 5620.0m,
                FuelConsumedTotalLiters: 81200.0m,
                InstantFuelEconomyKmPerLiter: 2.65m,
                DefLevelPercentage: 4.0m,
                DefConsumedTotalLiters: 3250.0m,
                EngineCoolantTempCelsius: 94.0m,
                EngineOilPressurePsi: 34.0m,
                ActiveDtcCount: 1,
                TelematicsProvider: "GEOTAB",
                Latitude: 20.9430m,
                Longitude: -101.4270m,
                IsIgnitionOn: true);

            var result = await service.CreateEcmTelematicsAsync(request);

            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be("ALERTA_DISPARADA");

            var incident = await context.WorkshopMaintenanceIncidents
                .FirstOrDefaultAsync(i => i.UnitId == 2 && i.SystemCategory == "EMISIONES_AFTERTREATMENT");

            incident.Should().NotBeNull();
            incident!.BlockDispatch.Should().BeTrue();
            incident.SeverityLevel.Should().Be("CRITICA");
            incident.DashLamp.Should().Be("RED_STOP_LAMP");
        }

        [Fact]
        public async Task ReportIncidentAsync_RedStopLamp_ShouldActivateBlockDispatch()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var request = new ReportWorkshopIncidentRequest(
                UnitId: 4,
                UnitEconomicNumber: "TR-201",
                OperatorId: 4,
                OperatorName: "Ricardo Ramos",
                DtcId: null,
                SpnFmiCode: "SPN 100 FMI 1",
                SystemCategory: "MOTOR",
                SeverityLevel: "CRITICA",
                DashLamp: "RED_STOP_LAMP",
                IncidentDescription: "Baja presión de aceite en carretera federal",
                Latitude: 20.5280m,
                Longitude: -100.8140m,
                WorkshopId: null,
                EstimatedLaborCost: 3500.00m,
                EstimatedPartsCost: 4200.00m,
                EstimatedTowingCost: 5500.00m,
                IsDriverChargeable: false,
                DriverChargeAmount: 0m);

            var result = await service.ReportIncidentAsync(request);

            result.IsSuccess.Should().BeTrue();
            result.Value.IncidentFolio.Should().StartWith("INC-");
            result.Value.BlockDispatch.Should().BeTrue();
            result.Value.EstimatedTotalCost.Should().Be(13200.00m);
            result.Value.Status.Should().Be("ABIERTO");
        }

        [Fact]
        public async Task ResolveIncidentAsync_ShouldClearBlockDispatchAndSetResolvedStatus()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var incident = new WorkshopMaintenanceIncident
            {
                Id = 10,
                CompanyId = 1,
                IncidentFolio = "INC-2026-TEST",
                UnitId = 5,
                UnitEconomicNumber = "TR-301",
                IncidentDescription = "Falla de alternador",
                BlockDispatch = true,
                BlockOrderCreation = true,
                Status = "ABIERTO",
                EstimatedTotalCost = 3000m
            };
            context.WorkshopMaintenanceIncidents.Add(incident);
            await context.SaveChangesAsync();

            var resolveReq = new ResolveWorkshopIncidentRequest(
                AssignedWorkOrderFolio: "OT-2026-0042",
                ResolutionNotes: "Alternador reemplazado con éxito. Baterías cargadas al 100%.",
                ActualLaborCost: 1500m,
                ActualPartsCost: 1800m);

            var result = await service.ResolveIncidentAsync(10, resolveReq);

            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be("RESUELTO");
            result.Value.BlockDispatch.Should().BeFalse();
            result.Value.BlockOrderCreation.Should().BeFalse();
            result.Value.AssignedWorkOrderFolio.Should().Be("OT-2026-0042");
            result.Value.ResolvedAtUtc.Should().NotBeNull();
            result.Value.EstimatedTotalCost.Should().Be(3300.00m);
        }

        [Fact]
        public async Task CreatePlanAsync_ValidRequest_ShouldPersistPlan()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            var request = new CreatePredictiveMaintenancePlanRequest(
                PlanCode: "PLAN-X15-PREV",
                PlanName: "Mantenimiento Preventivo Cummins X15",
                VehicleModelFamily: "Kenworth T680",
                ServiceType: "SERVICIO_A",
                IntervalKm: 25000.0m,
                IntervalHours: 500.0m,
                AdvanceWarningKm: 2000.0m,
                AdvanceWarningHours: 40.0m,
                GraceExcessKmAllowed: 1000.0m,
                EstimatedDurationHours: 6.0m,
                ChecklistSummary: "Aceite y filtros");

            var result = await service.CreatePlanAsync(request);

            result.IsSuccess.Should().BeTrue();
            result.Value.PlanCode.Should().Be("PLAN-X15-PREV");
            result.Value.IntervalKm.Should().Be(25000.0m);
        }

        [Fact]
        public async Task GetUnitServiceProjectionsAsync_ShouldCalculateRemainingKmAndStatus()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            context.PredictiveMaintenancePlans.Add(new PredictiveMaintenancePlan
            {
                Id = 1,
                CompanyId = 1,
                PlanCode = "PLAN-ESTANDAR",
                VehicleModelFamily = "Kenworth",
                ServiceType = "SERVICIO_A",
                IntervalKm = 25000.0m,
                AdvanceWarningKm = 2500.0m,
                Status = "ACTIVO"
            });

            context.EcmTelematicsIngestions.Add(new EcmTelematicsIngestion
            {
                Id = 1,
                CompanyId = 1,
                UnitId = 1,
                UnitEconomicNumber = "TR-101",
                OdometerKm = 23000.0m,
                DefLevelPercentage = 60.0m,
                IngestionTimestampUtc = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var result = await service.GetUnitServiceProjectionsAsync();

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().HaveCount(1);
            var proj = result.Value[0];
            proj.UnitEconomicNumber.Should().Be("TR-101");
            proj.KmRemaining.Should().Be(2000.0m);
            proj.Status.Should().Be("PROXIMO_A_VENCER");
            proj.RequiresAppointment.Should().BeTrue();
            proj.IsOverdue.Should().BeFalse();
        }

        [Fact]
        public async Task GetSummaryAsync_ShouldReturnAggregatedMetrics()
        {
            using var context = PredictiveMaintenanceTestHelper.CreateInMemoryContext();
            var service = PredictiveMaintenanceTestHelper.BuildService(context, companyId: 1);

            context.MaintenanceWorkshops.Add(new MaintenanceWorkshop
            {
                Id = 1,
                CompanyId = 1,
                WorkshopCode = "TAL-01",
                WorkshopName = "Taller Patio",
                Status = "ACTIVO"
            });

            context.WorkshopMaintenanceIncidents.Add(new WorkshopMaintenanceIncident
            {
                Id = 1,
                CompanyId = 1,
                IncidentFolio = "INC-01",
                UnitEconomicNumber = "TR-101",
                IncidentDescription = "Falla",
                BlockDispatch = true,
                SeverityLevel = "CRITICA",
                DashLamp = "RED_STOP_LAMP",
                Status = "ABIERTO"
            });

            context.EcmTelematicsIngestions.Add(new EcmTelematicsIngestion
            {
                Id = 1,
                CompanyId = 1,
                UnitId = 1,
                UnitEconomicNumber = "TR-101",
                OdometerKm = 100000.0m,
                DefLevelPercentage = 10.0m,
                IngestionTimestampUtc = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var result = await service.GetSummaryAsync();

            result.IsSuccess.Should().BeTrue();
            result.Value.TotalWorkshops.Should().Be(1);
            result.Value.ActiveIncidentsCount.Should().Be(1);
            result.Value.BlockedUnitsCount.Should().Be(1);
            result.Value.CriticalDtcAlertsCount.Should().Be(1);
            result.Value.AverageFleetOdometerKm.Should().Be(100000.0m);
            result.Value.FleetLowDefUnitsCount.Should().Be(1);
        }
    }
}
