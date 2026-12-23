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

public class FuelDieselAuditTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly IFuelDieselAuditService _service;

    public FuelDieselAuditTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FuelDieselAuditDb_{Guid.NewGuid()}")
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
    public async Task GetDashboardSummary_ReturnsCorrectAggregatedMetrics()
    {
        var voucher1 = new FuelVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-COMB-202610-00001",
            AuthorizedLiters = 450m,
            EstimatedPricePerLiter = 24.50m,
            Status = "EMITIDO"
        };
        var voucher2 = new FuelVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-COMB-202610-00002",
            AuthorizedLiters = 900m,
            EstimatedPricePerLiter = 24.50m,
            Status = "PENDIENTE_AUTORIZACION",
            RequiresDualApproval = true,
            DualApprovalGranted = false
        };
        var dispensation = new FuelDispensation
        {
            CompanyId = 1,
            FuelVoucherId = 1,
            DispensationTicketFolio = "TCK-88192",
            DispensedLiters = 440m,
            PricePerLiter = 24.50m,
            TotalAmountMxn = 10780m,
            CalculatedKmPerLiter = 2.85m,
            Status = "SURTIDO",
            IsReconciledWithVendorInvoice = false
        };
        var audit = new FuelEcmPerformanceAudit
        {
            CompanyId = 1,
            AnomalyDetected = true,
            AnomalyClassification = "ALERTA_CRITICA_ORDENA",
            FuelTheftSuspectedLiters = 75m
        };

        _dbContext.FuelVouchers.AddRange(voucher1, voucher2);
        _dbContext.FuelDispensations.Add(dispensation);
        _dbContext.FuelEcmPerformanceAudits.Add(audit);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetDashboardSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalActiveVouchersCount.Should().Be(2);
        result.Value.TotalAuthorizedLiters.Should().Be(1350m);
        result.Value.TotalDispensedLiters.Should().Be(440m);
        result.Value.TotalFuelExpenditureMxn.Should().Be(10780m);
        result.Value.PendingDualApprovalVouchersCount.Should().Be(1);
        result.Value.CriticalTheftAnomaliesCount.Should().Be(1);
        result.Value.UnreconciledDispensationsWithCxpCount.Should().Be(1);
        result.Value.AverageKmPerLiter.Should().Be(2.85m);
    }

    [Fact]
    public async Task CreateFuelVoucher_Company1_AllowsUpTo800Liters_WithoutDualApproval()
    {
        var request = new CreateFuelVoucherRequest(
            CompanyId: 1,
            UnitTractorId: 101,
            TractorEconomicNumber: "T-101",
            TractorPlate: "55-AA-1A",
            DriverEmployeeId: 5,
            DriverFullName: "Carlos Méndez Soto",
            DriverLicenseNumber: "LIC-NL-9921",
            AssignmentOrderId: 10,
            AssignmentOrderFolio: "OA-2026-0010",
            RouteName: "Monterrey - Laredo TX",
            FuelStationId: 1,
            FuelStationName: "Dispensario Patio Central",
            StationType: "INTERNA",
            FuelType: "DIESEL_UBA",
            AuthorizedLiters: 650m,
            EstimatedPricePerLiter: 24.50m,
            PreviousOdometerKm: 145000,
            EstimatedTargetOdometerKm: 146600,
            ExpectedKmPerLiter: 2.60m,
            DualApprovalGranted: false,
            AuthorizedByUsername: "DISPATCHER"
        );

        var result = await _service.CreateFuelVoucherAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.VoucherFolio.Should().StartWith("VAL-COMB-");
        result.Value.Status.Should().Be("EMITIDO");
        result.Value.RequiresDualApproval.Should().BeFalse();
        result.Value.DualApprovalGranted.Should().BeTrue();
    }

    [Fact]
    public async Task CreateFuelVoucher_Company1_Over800Liters_RequiresDualApproval()
    {
        var request = new CreateFuelVoucherRequest(
            CompanyId: 1,
            UnitTractorId: 102,
            TractorEconomicNumber: "T-102",
            TractorPlate: "55-BB-2B",
            DriverEmployeeId: 6,
            DriverFullName: "Roberto Garza Cantú",
            DriverLicenseNumber: "LIC-NL-8844",
            AssignmentOrderId: 11,
            AssignmentOrderFolio: "OA-2026-0011",
            RouteName: "Monterrey - Villahermosa",
            FuelStationId: 2,
            FuelStationName: "Estación Foránea Matehuala",
            StationType: "FORANEA_CONVENIO",
            FuelType: "DIESEL_UBA",
            AuthorizedLiters: 950m,
            EstimatedPricePerLiter: 24.80m,
            PreviousOdometerKm: 180000,
            EstimatedTargetOdometerKm: 182500,
            ExpectedKmPerLiter: 2.50m,
            DualApprovalGranted: false,
            AuthorizedByUsername: null
        );

        var result = await _service.CreateFuelVoucherAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Cargas superiores a 800 Litros exigen autorización dual");
    }

    [Fact]
    public async Task CreateFuelVoucher_Company1_Over800Liters_Succeeds_WhenDualApprovalGranted()
    {
        var request = new CreateFuelVoucherRequest(
            CompanyId: 1,
            UnitTractorId: 102,
            TractorEconomicNumber: "T-102",
            TractorPlate: "55-BB-2B",
            DriverEmployeeId: 6,
            DriverFullName: "Roberto Garza Cantú",
            DriverLicenseNumber: "LIC-NL-8844",
            AssignmentOrderId: 11,
            AssignmentOrderFolio: "OA-2026-0011",
            RouteName: "Monterrey - Villahermosa",
            FuelStationId: 2,
            FuelStationName: "Estación Foránea Matehuala",
            StationType: "FORANEA_CONVENIO",
            FuelType: "DIESEL_UBA",
            AuthorizedLiters: 950m,
            EstimatedPricePerLiter: 24.80m,
            PreviousOdometerKm: 180000,
            EstimatedTargetOdometerKm: 182500,
            ExpectedKmPerLiter: 2.50m,
            DualApprovalGranted: true,
            AuthorizedByUsername: "GERENTE_TRAFICO"
        );

        var result = await _service.CreateFuelVoucherAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.RequiresDualApproval.Should().BeTrue();
        result.Value.DualApprovalGranted.Should().BeTrue();
        result.Value.Status.Should().Be("EMITIDO");
    }

    [Fact]
    public async Task CreateFuelVoucher_Company2_Over400Liters_RequiresDualApproval_CtpatRule()
    {
        var request = new CreateFuelVoucherRequest(
            CompanyId: 2,
            UnitTractorId: 201,
            TractorEconomicNumber: "RL-201",
            TractorPlate: "66-CC-3C",
            DriverEmployeeId: 8,
            DriverFullName: "Javier Hernández Balcázar",
            DriverLicenseNumber: "LIC-JAL-1001",
            AssignmentOrderId: 20,
            AssignmentOrderFolio: "OA-2026-0020",
            RouteName: "Guadalajara - Nogales Frontera",
            FuelStationId: 3,
            FuelStationName: "Estación Shell Hermosillo",
            StationType: "FORANEA_CONVENIO",
            FuelType: "DIESEL_UBA",
            AuthorizedLiters: 500m,
            EstimatedPricePerLiter: 25.10m,
            PreviousOdometerKm: 95000,
            EstimatedTargetOdometerKm: 96300,
            ExpectedKmPerLiter: 2.65m,
            DualApprovalGranted: false,
            AuthorizedByUsername: "AUDITOR"
        );

        var result = await _service.CreateFuelVoucherAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Cargas superiores a 400 Litros exigen doble aprobación obligatoria");
    }

    [Fact]
    public async Task CreateFuelVoucher_GeneratesValidQrCodeVerificationPayload()
    {
        var request = new CreateFuelVoucherRequest(
            CompanyId: 1,
            UnitTractorId: 103,
            TractorEconomicNumber: "T-103",
            TractorPlate: "77-DD-4D",
            DriverEmployeeId: 9,
            DriverFullName: "Andrés Silva Morales",
            DriverLicenseNumber: "LIC-NL-3311",
            AssignmentOrderId: 15,
            AssignmentOrderFolio: "OA-2026-0015",
            RouteName: "Monterrey - Saltillo",
            FuelStationId: 1,
            FuelStationName: "Dispensario Patio Central",
            StationType: "INTERNA",
            FuelType: "DIESEL_UBA",
            AuthorizedLiters: 300m,
            EstimatedPricePerLiter: 24.50m,
            PreviousOdometerKm: 210000,
            EstimatedTargetOdometerKm: 210800,
            ExpectedKmPerLiter: 2.70m,
            DualApprovalGranted: false,
            AuthorizedByUsername: "DISPATCHER"
        );

        var result = await _service.CreateFuelVoucherAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.QrCodeVerificationPayload.Should().Contain("VOUCHER:");
        result.Value.QrCodeVerificationPayload.Should().Contain("PLATE:77-DD-4D");
        result.Value.QrCodeVerificationPayload.Should().Contain("LIT:300");
        result.Value.QrCodeVerificationPayload.Should().Contain("HASH:");
        result.Value.ExpiryDateUtc.Should().BeAfter(DateTime.UtcNow.AddHours(40));
    }
}
