// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01134OdometerAndPayrollTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features
{
    public class SubLotD01134OdometerAndPayrollTests
    {
        private static (VortexDbContext db, FleetMasterService fleetService, PayrollService payrollService) CreateHarness()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"SubLotD01134OdoPay_{Guid.NewGuid()}")
                .Options;

            var db = new VortexDbContext(options);
            var tenantCtxMock = new Mock<ITenantContext>();
            tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
            tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
            var tenantCtx = tenantCtxMock.Object;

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

            var payrollService = new PayrollService(
                db,
                Mock.Of<ITenantPolicyProvider>(),
                tenantCtx,
                Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
                Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
                Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
                Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
                Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
                Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>()
            );

            return (db, fleetService, payrollService);
        }

        [Fact]
        public async Task L690_TripDistanceOdometerAudit_WithinTolerance_ReconcilesCleanly()
        {
            var (db, fleetService, _) = CreateHarness();

            var recordReq = new RecordTripOdometerAuditRequest(
                CompanyId: 1,
                TripId: 4501,
                TripFolio: "VIAJE-4501",
                UnitNumber: "TRK-555",
                InitialHubOdometerKm: 150000.0000m,
                FinalHubOdometerKm: 150500.0000m,
                GpsDistanceKm: 495.0000m,
                EcmDistanceKm: 498.0000m,
                ToleranceThresholdKm: 15.0000m,
                AuditNotes: "Lectura normal dentro de tolerancia operativa"
            );

            var recordRes = await fleetService.RecordTripOdometerAuditAsync(recordReq);
            recordRes.IsSuccess.Should().BeTrue();
            recordRes.Value!.HubDistanceKm.Should().Be(500.0000m);
            recordRes.Value.VarianceKm.Should().Be(2.0000m); // Math.Abs(500 - 498)
            recordRes.Value.IsDiscrepancyFlagged.Should().BeFalse();
            recordRes.Value.AuditStatus.Should().Be("CONCILIADO");

            var queryRes = await fleetService.GetTripDistanceOdometerAuditsAsync(new TripDistanceOdometerFilterRequest(1, TripId: 4501));
            queryRes.IsSuccess.Should().BeTrue();
            queryRes.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task L690_TripDistanceOdometerAudit_ExceedingTolerance_FlagsDiscrepancy()
        {
            var (db, fleetService, _) = CreateHarness();

            var recordReq = new RecordTripOdometerAuditRequest(
                CompanyId: 1,
                TripId: 4502,
                TripFolio: "VIAJE-4502",
                UnitNumber: "TRK-777",
                InitialHubOdometerKm: 100000.0000m,
                FinalHubOdometerKm: 100800.0000m, // Hub = 800 km
                GpsDistanceKm: 650.0000m,          // Gps = 650 km
                EcmDistanceKm: 660.0000m,          // MaxRef = 660 km -> Diff = 140 km > 15 km
                ToleranceThresholdKm: 15.0000m,
                AuditNotes: "Posible desvío o falla en odómetro de maza"
            );

            var recordRes = await fleetService.RecordTripOdometerAuditAsync(recordReq);
            recordRes.IsSuccess.Should().BeTrue();
            recordRes.Value!.VarianceKm.Should().Be(140.0000m);
            recordRes.Value.IsDiscrepancyFlagged.Should().BeTrue();
            recordRes.Value.AuditStatus.Should().Be("OBSERVADO");

            var reconcileReq = new ReconcileTripOdometerAuditRequest(1, recordRes.Value.Id, "CONCILIADO", "Justificado por cambio de llanta");
            var recRes = await fleetService.ReconcileTripOdometerAuditAsync(reconcileReq);
            recRes.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task L691_OperatorAnnualImssDeduction_CalculatesAccuratelyAndAppliesSettlement()
        {
            var (db, _, payrollService) = CreateHarness();

            var calcReq = new CalculateOperatorAnnualImssDeductionRequest(
                CompanyId: 1,
                FiscalYear: 2026,
                EmployeeId: 1001,
                EmployeeCode: "OP-1001",
                EmployeeName: "ROBERTO GUERRERO",
                Nss: "12345678901",
                Curp: "GUER800101HNLNNB01",
                Rfc: "GUER800101XYZ",
                DailyIntegratedSalary: 850.5000m,
                TotalAnnualGrossWages: 310432.5000m,
                ImssEmployeeRetainedAmount: 8500.0000m,
                SettlementNotes: "Cálculo de cierre fiscal 2026"
            );

            var calcRes = await payrollService.CalculateOperatorAnnualImssDeductionAsync(calcReq);
            calcRes.IsSuccess.Should().BeTrue();
            calcRes.Value.Should().NotBeNull();
            calcRes.Value!.DailyIntegratedSalary.Should().Be(850.5000m);
            calcRes.Value.ImssEmployeeCalculatedDeduction.Should().BeGreaterThan(0m);
            calcRes.Value.ImssEmployerContributionAmount.Should().BeGreaterThan(0m);
            calcRes.Value.SettlementStatus.Should().Be("CALCULADO");

            var settleReq = new ApplyOperatorAnnualImssSettlementRequest(1, calcRes.Value.Id, "APLICADO", "Retención ajustada en nómina quincenal");
            var settleRes = await payrollService.ApplyOperatorAnnualImssSettlementAsync(settleReq);
            settleRes.IsSuccess.Should().BeTrue();

            var queryRes = await payrollService.GetOperatorAnnualImssDeductionsAsync(new OperatorAnnualImssFilterRequest(1, FiscalYear: 2026));
            queryRes.IsSuccess.Should().BeTrue();
            queryRes.Value.Should().HaveCount(1);
            queryRes.Value![0].SettlementStatus.Should().Be("APLICADO");
        }
    }
}
