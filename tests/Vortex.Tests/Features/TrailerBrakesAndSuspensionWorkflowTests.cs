using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features
{
    public class TrailerBrakesAndSuspensionWorkflowTests
    {
        private VortexDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"TrailerBrakeWorkflowTestDb_{Guid.NewGuid()}")
                .Options;

            return new VortexDbContext(options);
        }

        private TrailerAirBrakeAndSuspensionService CreateService(VortexDbContext db)
        {
            var policies = new List<ITrailerAirBrakeAndSuspensionPolicy>
            {
                new DefaultTrailerAirBrakeAndSuspensionPolicy(),
                new StrictProfileTrailerAirBrakeAndSuspensionPolicy()
            };

            return new TrailerAirBrakeAndSuspensionService(
                db,
                policies,
                NullLogger<TrailerAirBrakeAndSuspensionService>.Instance);
        }

        [Fact]
        public async Task CreateOrderAsync_CreatesOrderAndAuditLog()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            var req = new CreateTrailerBrakeOrderRequest(
                CompanyId: 1,
                TrailerNumber: "REM-001",
                TrailerType: "CajaSeca",
                Subtype: "Semirremolque",
                MaintenanceType: "Preventivo",
                Priority: "ALTA",
                WorkshopName: "Taller Central",
                MechanicName: "Carlos Méndez",
                OdometerKm: 125000m,
                ScheduledDate: DateTime.UtcNow,
                Observations: "Servicio mayor de frenos y suspensión"
            );

            var created = await service.CreateOrderAsync(req);

            created.Should().NotBeNull();
            created.Folio.Should().StartWith("REM-MTTO-");
            created.Status.Should().Be("PROGRAMADA");

            var orderInDb = await db.TrailerBrakeOrders.FirstOrDefaultAsync(o => o.Id == created.Id);
            orderInDb.Should().NotBeNull();
            orderInDb!.TrailerNumber.Should().Be("REM-001");

            var audit = await db.TrailerBrakeAuditLogs.FirstOrDefaultAsync(a => a.EntityId == created.Id);
            audit.Should().NotBeNull();
            audit!.Action.Should().Be("CREACION");
        }

        [Fact]
        public async Task CompleteOrderAsync_UpdatesStatusAndCost()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            var order = new TrailerBrakeOrder
            {
                CompanyId = 1,
                Folio = "ORD-TEST-001",
                TrailerNumber = "REM-002",
                WorkshopName = "Taller Central",
                MechanicName = "Roberto Gomez",
                Status = "EN_PROCESO"
            };
            db.TrailerBrakeOrders.Add(order);
            await db.SaveChangesAsync();

            var completed = await service.CompleteOrderAsync(order.Id, 8500.50m);

            completed.Should().NotBeNull();
            completed!.Status.Should().Be("COMPLETADA");
            completed.TotalCost.Should().Be(8500.50m);
            completed.CompletedDate.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateBrakeInspectionAsync_EvaluatesPolicyAndCreatesAudit()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            var req = new CreateAirBrakeInspectionRequest(
                CompanyId: 1,
                TrailerBrakeOrderId: null,
                TrailerNumber: "REM-100",
                InspectorName: "Ing. Fernando Silva",
                BrakeChamberType: "Tipo 30/30 Vastago Estandar",
                StrokeMeasurementMmAxle1: 42.0m,
                StrokeMeasurementMmAxle2: 44.0m,
                StrokeMeasurementMmAxle3: null,
                LiningThicknessMmAxle1: 11.0m,
                LiningThicknessMmAxle2: 10.5m,
                DrumDiameterMmAxle1: 419.1m,
                DrumDiameterMmAxle2: 419.1m,
                AirPressureLeakPsiPerMin: 1.8m,
                Recommendations: "Frenos en excelente estado"
            );

            var result = await service.CreateBrakeInspectionAsync(req);

            result.Should().NotBeNull();
            result.Nom068Compliant.Should().BeTrue();
            result.Verdict.Should().Be("APROBADO");
            result.Folio.Should().StartWith("BRK-");

            var inDb = await db.AirBrakeInspections.FirstOrDefaultAsync(i => i.Id == result.Id);
            inDb.Should().NotBeNull();

            var audit = await db.TrailerBrakeAuditLogs.FirstOrDefaultAsync(a => a.EntityName == "AirBrakeInspection" && a.EntityId == result.Id);
            audit.Should().NotBeNull();
            audit!.IntegrityDigest.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateSuspensionCalibrationAsync_EvaluatesPolicyAndSaves()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            var req = new CreateSuspensionCalibrationRequest(
                CompanyId: 1,
                TrailerBrakeOrderId: null,
                TrailerNumber: "REM-200",
                SuspensionType: "NeumaticaHendrickson",
                RideHeightTargetMm: 381.0m,
                RideHeightActualMm: 382.5m,
                AirBagCondition: "BUENA",
                ShockAbsorberStatus: "OPERATIVO",
                AxleAlignmentDeviationDegrees: 0.15m,
                CalibratedBy: "Técnico Juan Perez"
            );

            var result = await service.CreateSuspensionCalibrationAsync(req);

            result.Should().NotBeNull();
            result.Status.Should().Be("CALIBRADA");
            result.Folio.Should().StartWith("SUSP-");

            var inDb = await db.SuspensionCalibrations.FirstOrDefaultAsync(s => s.Id == result.Id);
            inDb.Should().NotBeNull();
        }

        [Fact]
        public async Task CreatePneumaticValveConfigAsync_PersistsCorrectly()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            var req = new CreatePneumaticValveConfigRequest(
                CompanyId: 1,
                ValveCode: "VALV-RELAY-01",
                ValveType: "ValvulaRelayRG2",
                Manufacturer: "Bendix",
                PartNumber: "BX-102626",
                OperatingPressurePsi: 125.0m,
                RelayCrackPressurePsi: 4.5m,
                AbsBlinkCode: null,
                Notes: "Válvula relay nueva con calibración de fábrica"
            );

            var result = await service.CreatePneumaticValveConfigAsync(req);

            result.Should().NotBeNull();
            result.ValveCode.Should().Be("VALV-RELAY-01");
            result.Manufacturer.Should().Be("Bendix");

            var inDb = await db.PneumaticValveConfigs.FirstOrDefaultAsync(v => v.ValveCode == "VALV-RELAY-01");
            inDb.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateNom068CertificationAsync_VerifiesScoresAndCompliance()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            var req = new CreateNom068CertificationRequest(
                CompanyId: 1,
                TrailerNumber: "REM-300",
                TrailerVin: "3E1A2938481029384",
                Plates: "54-TY-8P",
                AuthorizedInspectionUnit: "UV-SCT-045",
                TechnicianLicense: "LIC-SCT-9921",
                StickerNumber: "NOM068-2026-00441",
                BrakesScore: 96.0m,
                SuspensionScore: 92.0m,
                TiresScore: 90.0m,
                LightsAndElectricalScore: 98.0m,
                Observations: "Unidad apta para transitar en caminos de jurisdicción federal"
            );

            var result = await service.CreateNom068CertificationAsync(req);

            result.Should().NotBeNull();
            result.IsApproved.Should().BeTrue();
            result.CertificateFolio.Should().StartWith("NOM068-");
            result.StickerNumber.Should().Be("NOM068-2026-00441");

            var inDb = await db.TrailerNom068Certifications.FirstOrDefaultAsync(c => c.Id == result.Id);
            inDb.Should().NotBeNull();
        }

        [Fact]
        public async Task GetKpisAsync_CalculatesMetricsCorrectly()
        {
            using var db = CreateInMemoryDbContext();
            var service = CreateService(db);
            long companyId = 1;

            db.TrailerBrakeOrders.AddRange(
                new TrailerBrakeOrder { CompanyId = companyId, Folio = "ORD-1", TrailerNumber = "R-1", Status = "EN_PROCESO" },
                new TrailerBrakeOrder { CompanyId = companyId, Folio = "ORD-2", TrailerNumber = "R-2", Status = "PROGRAMADA" },
                new TrailerBrakeOrder { CompanyId = companyId, Folio = "ORD-3", TrailerNumber = "R-3", Status = "COMPLETADA" }
            );

            db.AirBrakeInspections.AddRange(
                new AirBrakeInspection { CompanyId = companyId, Folio = "INSP-1", TrailerNumber = "R-1", Nom068Compliant = true, AirPressureLeakPsiPerMin = 1.5m },
                new AirBrakeInspection { CompanyId = companyId, Folio = "INSP-2", TrailerNumber = "R-2", Nom068Compliant = true, AirPressureLeakPsiPerMin = 2.0m },
                new AirBrakeInspection { CompanyId = companyId, Folio = "INSP-3", TrailerNumber = "R-3", Nom068Compliant = false, AirPressureLeakPsiPerMin = 4.0m }
            );

            db.SuspensionCalibrations.Add(
                new SuspensionCalibration { CompanyId = companyId, Folio = "SUSP-1", TrailerNumber = "R-1", Status = "CALIBRADA" }
            );

            db.TrailerNom068Certifications.Add(
                new TrailerNom068Certification { CompanyId = companyId, CertificateFolio = "CERT-1", TrailerNumber = "R-1", IsApproved = true, ExpirationDate = DateTime.UtcNow.AddMonths(4) }
            );

            await db.SaveChangesAsync();

            var kpis = await service.GetKpisAsync(companyId);

            kpis.Should().NotBeNull();
            kpis.TotalActiveTrailers.Should().Be(3);
            kpis.OrdersInProgress.Should().Be(2);
            kpis.BrakeInspectionsMonth.Should().Be(3);
            kpis.Nom068CompliantPercentage.Should().Be(100.0m);
            kpis.CriticalAirLeaksDetected.Should().Be(1);
        }
    }
}
