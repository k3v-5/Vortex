using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FuelDieselAuditWorkflowTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly IFuelDieselAuditService _service;

    public FuelDieselAuditWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FuelDieselAuditWorkflowDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(0);
        _tenantContextMock.Setup(t => t.CurrentUser).Returns("AUDITOR_COMBUSTIBLE");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock
            .Setup(p => p.GetPolicy<IFuelDieselAuditPolicy>(1))
            .Returns(new DefaultFuelDieselAuditPolicy());
        _policyProviderMock
            .Setup(p => p.GetPolicy<IFuelDieselAuditPolicy>(2))
            .Returns(new StrictProfileFuelDieselAuditPolicy());

        var createVoucherValidator = new CreateFuelVoucherRequestValidator();
        var dispensationValidator = new RegisterFuelDispensationRequestValidator();
        var ecmAuditValidator = new AuditEcmPerformanceRequestValidator();
        var anomalyValidator = new InvestigateFuelAnomalyRequestValidator();
        var reconcileValidator = new ReconcileFuelWithVendorInvoiceRequestValidator();
        var externalCardValidator = new ImportExternalCardBatchRequestValidator();
        var upsertPricingValidator = new UpsertFuelPricingRequestValidator();

        _service = new FuelDieselAuditService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            createVoucherValidator,
            dispensationValidator,
            ecmAuditValidator,
            anomalyValidator,
            reconcileValidator,
            externalCardValidator,
            upsertPricingValidator
        );
    }

    [Fact]
    public async Task RegisterFuelDispensation_Company1_Within1_5KmGeofence_Succeeds()
    {
        var voucher = new FuelVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-COMB-202610-00050",
            UnitTractorId = 101,
            TractorPlate = "55-AA-1A",
            DriverEmployeeId = 5,
            DriverLicenseNumber = "LIC-NL-9921",
            AuthorizedLiters = 400m,
            EstimatedPricePerLiter = 24.50m,
            PreviousOdometerKm = 145000,
            StationLatitude = 25.6866,
            StationLongitude = -100.3161,
            Status = "EMITIDO"
        };
        _dbContext.FuelVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        var request = new RegisterFuelDispensationRequest(
            CompanyId: 1,
            FuelVoucherId: voucher.Id,
            DispensationTicketFolio: "BOMBA-TICKET-00192",
            DispensedLiters: 395m,
            PricePerLiter: 24.50m,
            DispensedAtUtc: DateTime.UtcNow,
            PumpDispenserNumber: 2,
            CurrentOdometerKm: 146050,
            DispensationLatitude: 25.6880,
            DispensationLongitude: -100.3170,
            OdometerPhotoUrl: "https://storage.vortex.com/fuel/odo_101.jpg",
            PumpTicketPhotoUrl: "https://storage.vortex.com/fuel/ticket_101.jpg",
            RegisteredByUsername: "DESPACHADOR_PATIO"
        );

        var result = await _service.CreateFuelDispensationAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.DispensationTicketFolio.Should().Be("BOMBA-TICKET-00192");
        result.Value.DispensedLiters.Should().Be(395m);
        result.Value.OdometerDistanceTraveledKm.Should().Be(1050);
        result.Value.CalculatedKmPerLiter.Should().Be(2.66m);
        result.Value.Status.Should().Be("SURTIDO");
        result.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();

        var updatedVoucher = await _dbContext.FuelVouchers.FindAsync(voucher.Id);
        updatedVoucher!.Status.Should().Be("DESPACHADO");
    }

    [Fact]
    public async Task RegisterFuelDispensation_Company2_Exceeding500mGeofence_Fails_CtpatStrict()
    {
        var voucher = new FuelVoucher
        {
            CompanyId = 2,
            VoucherFolio = "VAL-COMB-202610-00060",
            UnitTractorId = 201,
            TractorPlate = "66-CC-3C",
            DriverEmployeeId = 8,
            DriverLicenseNumber = "LIC-JAL-1001",
            AuthorizedLiters = 350m,
            EstimatedPricePerLiter = 25.00m,
            PreviousOdometerKm = 95000,
            StationLatitude = 20.6597,
            StationLongitude = -103.3496,
            Status = "EMITIDO"
        };
        _dbContext.FuelVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        var request = new RegisterFuelDispensationRequest(
            CompanyId: 2,
            FuelVoucherId: voucher.Id,
            DispensationTicketFolio: "TCK-FORANEO-99",
            DispensedLiters: 340m,
            PricePerLiter: 25.00m,
            DispensedAtUtc: DateTime.UtcNow,
            PumpDispenserNumber: 1,
            CurrentOdometerKm: 95900,
            DispensationLatitude: 20.6800,
            DispensationLongitude: -103.3600,
            OdometerPhotoUrl: null,
            PumpTicketPhotoUrl: null,
            RegisteredByUsername: "DESPACHADOR_EXTERNO"
        );

        var result = await _service.CreateFuelDispensationAsync(request);

        result.IsSuccess.Should().BeFalse();
        
        result.Error.Should().Contain("fuera de la geocerca de la estación autorizada");
    }

    [Fact]
    public async Task RegisterFuelDispensation_PreventsDoubleDispensation_OnSameVoucher()
    {
        var voucher = new FuelVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-COMB-202610-00070",
            UnitTractorId = 101,
            TractorPlate = "55-AA-1A",
            DriverEmployeeId = 5,
            DriverLicenseNumber = "LIC-NL-9921",
            AuthorizedLiters = 300m,
            EstimatedPricePerLiter = 24.50m,
            PreviousOdometerKm = 100000,
            Status = "DESPACHADO"
        };
        _dbContext.FuelVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        var request = new RegisterFuelDispensationRequest(
            CompanyId: 1,
            FuelVoucherId: voucher.Id,
            DispensationTicketFolio: "TCK-DUPLICATE",
            DispensedLiters: 300m,
            PricePerLiter: 24.50m,
            DispensedAtUtc: DateTime.UtcNow,
            PumpDispenserNumber: 1,
            CurrentOdometerKm: 100800,
            DispensationLatitude: 0,
            DispensationLongitude: 0,
            OdometerPhotoUrl: null,
            PumpTicketPhotoUrl: null,
            RegisteredByUsername: "DESPACHADOR"
        );

        var result = await _service.CreateFuelDispensationAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ya fue surtido o conciliado previamente");
    }

    [Fact]
    public async Task AuditEcmPerformance_Company1_NormalVarianceWithin5Percent_ReportsNormal()
    {
        var request = new AuditEcmPerformanceRequest(
            CompanyId: 1,
            UnitTractorId: 101,
            DriverEmployeeId: 5,
            AssignmentOrderId: 10,
            TargetKmPerLiter: 2.60m,
            EcmMeasuredKmPerLiter: 2.55m,
            TotalDistanceKm: 1020m,
            DispensedLiters: 400m,
            PerformedByUsername: "AUDITOR_ECM"
        );

        var result = await _service.AuditEcmPerformanceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AnomalyDetected.Should().BeFalse();
        result.Value.AnomalyClassification.Should().Be("NORMAL");
        result.Value.FuelTheftSuspectedLiters.Should().Be(0m);
        result.Value.IsInvestigated.Should().BeTrue();
    }

    [Fact]
    public async Task AuditEcmPerformance_Company1_SevereDrop_TriggersCriticalTheftAnomaly()
    {
        var request = new AuditEcmPerformanceRequest(
            CompanyId: 1,
            UnitTractorId: 101,
            DriverEmployeeId: 5,
            AssignmentOrderId: 10,
            TargetKmPerLiter: 2.60m,
            EcmMeasuredKmPerLiter: 2.10m,
            TotalDistanceKm: 1020m,
            DispensedLiters: 485m,
            PerformedByUsername: "AUDITOR_ECM"
        );

        var result = await _service.AuditEcmPerformanceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AnomalyDetected.Should().BeTrue();
        result.Value.AnomalyClassification.Should().Be("ALERTA_CRITICA_ORDENA");
        result.Value.FuelTheftSuspectedLiters.Should().BeGreaterThan(90m);
        result.Value.IsInvestigated.Should().BeFalse();
    }

    [Fact]
    public async Task AuditEcmPerformance_Company2_CtpatStrict_VarianceOver2Percent_TriggersTheftAlert()
    {
        var request = new AuditEcmPerformanceRequest(
            CompanyId: 2,
            UnitTractorId: 201,
            DriverEmployeeId: 8,
            AssignmentOrderId: 20,
            TargetKmPerLiter: 2.50m,
            EcmMeasuredKmPerLiter: 2.42m,
            TotalDistanceKm: 1000m,
            DispensedLiters: 413m,
            PerformedByUsername: "AUDITOR_VTXSEC"
        );

        var result = await _service.AuditEcmPerformanceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.AnomalyDetected.Should().BeTrue();
        result.Value.AnomalyClassification.Should().Be("ALERTA_CRITICA_ORDENA");
        result.Value.InvestigationNotes.Should().Contain("Alerta de combustible");
    }

    [Fact]
    public async Task InvestigateFuelAnomaly_UpdatesAuditStatus_AndAppendsInvestigationNotes()
    {
        var audit = new FuelEcmPerformanceAudit
        {
            CompanyId = 1,
            UnitTractorId = 101,
            RouteTargetKmPerLiter = 2.60m,
            EcmMeasuredKmPerLiter = 2.15m,
            VariancePercentage = -17.31m,
            FuelTheftSuspectedLiters = 82m,
            AnomalyDetected = true,
            AnomalyClassification = "ALERTA_CRITICA_ORDENA",
            InvestigationNotes = "Caída severa de rendimiento",
            IsInvestigated = false
        };
        _dbContext.FuelEcmPerformanceAudits.Add(audit);
        await _dbContext.SaveChangesAsync();

        var request = new InvestigateFuelAnomalyRequest(
            AuditRecordId: audit.Id,
            InvestigationNotes: "Se revisó telemetría y tacógrafo. Hubo falla de turbo-cargador y fuga en manguera de retorno de combustible comprobada en taller.",
            NewClassification: "SOBRECONSUMO_MECANICO",
            InvestigatedByUsername: "ING_MANTENIMIENTO"
        );

        var result = await _service.InvestigateFuelAnomalyAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsInvestigated.Should().BeTrue();
        result.Value.AnomalyClassification.Should().Be("SOBRECONSUMO_MECANICO");
        result.Value.InvestigatedByUsername.Should().Be("ING_MANTENIMIENTO");
        result.Value.InvestigationNotes.Should().Contain("Dictamen de investigación: Se revisó telemetría");
    }
}
