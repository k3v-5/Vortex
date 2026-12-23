using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class TollAndTagTests
{
    private static (VortexDbContext context, TollAndTagService service) CreateTestContext(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTollAndTagPolicy>();
        services.AddTransient<StrictProfileTollAndTagPolicy>();
        var sp = services.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);

        var service = new TollAndTagService(
            context,
            policyProvider,
            new CreateHighwayTollBoothValidator(),
            new UpdateHighwayTollBoothValidator(),
            new CreateElectronicTollTagValidator(),
            new UpdateElectronicTollTagValidator(),
            new CreateTollRouteConfigValidator(),
            new UpdateTollRouteConfigValidator(),
            new CreateTollCrossRecordValidator(),
            new ReconcileTollCrossValidator(),
            new AssociateSatInvoiceUuidValidator(),
            new CreateTollDisputeClaimValidator(),
            new ResolveTollDisputeClaimValidator()
        );

        return (context, service);
    }

    [Fact]
    public void DefaultPolicy_ShouldHaveStandardToleranceAndC5Axle()
    {
        var policy = new DefaultTollAndTagPolicy();

        policy.IsTollValidationMandatoryBeforeSettlement().Should().BeFalse();
        policy.GetAllowedCostToleranceVariance().Should().Be(200.0m);
        policy.IsOffRouteCrossRestricted().Should().BeFalse();
        policy.GetMaxDaysToDisputeClaim().Should().Be(30);
        policy.GetDefaultAxleConfiguration().Should().Be("C5");
        policy.RequiresCfdiInvoiceUuidForDeduction().Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceZeroToleranceAndC9Axle()
    {
        var policy = new StrictProfileTollAndTagPolicy();

        policy.IsTollValidationMandatoryBeforeSettlement().Should().BeTrue();
        policy.GetAllowedCostToleranceVariance().Should().Be(0.0m);
        policy.IsOffRouteCrossRestricted().Should().BeTrue();
        policy.GetMaxDaysToDisputeClaim().Should().Be(15);
        policy.GetDefaultAxleConfiguration().Should().Be("C9");
        policy.RequiresCfdiInvoiceUuidForDeduction().Should().BeTrue();
    }

    [Fact]
    public async Task CreateTollBooth_ShouldPersistSuccessfully()
    {
        var (context, service) = CreateTestContext(1);

        var dto = new CreateHighwayTollBoothDto(
            BoothCode: "CAS-TEST-01",
            BoothName: "Plaza de Cobro Prueba Huinalá",
            HighwaySection: "Autopista Monterrey - Aeropuerto Km 12",
            ConcessionaireName: "Red Estatal de Autopistas",
            State: "Nuevo León",
            Municipality: "Apodaca",
            Latitude: 25.7500,
            Longitude: -100.1500,
            RateC2: 55.0m,
            RateC3: 85.0m,
            RateC4: 110.0m,
            RateC5: 165.0m,
            RateC6: 195.0m,
            RateC7: 220.0m,
            RateC8: 260.0m,
            RateC9: 310.0m,
            Notes: "Caseta de prueba"
        );

        var created = await service.CreateTollBoothAsync(dto, 1);

        created.Id.Should().BeGreaterThan(0);
        created.BoothCode.Should().Be("CAS-TEST-01");
        created.RateC5.Should().Be(165.0m);
        created.RateC9.Should().Be(310.0m);
        created.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task CreateElectronicTollTag_ShouldPersistSuccessfully()
    {
        var (context, service) = CreateTestContext(1);

        var dto = new CreateElectronicTollTagDto(
            TagNumber: "IAVE-11223344",
            TagProvider: "IAVE",
            AssignedVehicleEconomicNumber: "T-501",
            AssignedDriverFullName: "Pedro Martínez",
            BalanceAmount: 3000.0m,
            Notes: "Tag asignado a tracto nuevo"
        );

        var created = await service.CreateElectronicTollTagAsync(dto, 1);

        created.Id.Should().BeGreaterThan(0);
        created.TagNumber.Should().Be("IAVE-11223344");
        created.BalanceAmount.Should().Be(3000.0m);
        created.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task CreateTollCrossRecord_ShouldDeductBalanceAndAssignFolio()
    {
        var (context, service) = CreateTestContext(1);

        await service.CreateElectronicTollTagAsync(new CreateElectronicTollTagDto(
            TagNumber: "TAG-DEDUCT-01",
            TagProvider: "IAVE",
            AssignedVehicleEconomicNumber: "T-101",
            AssignedDriverFullName: "Juan Pérez",
            BalanceAmount: 2000.0m,
            Notes: null
        ), 1);

        var crossDto = new CreateTollCrossRecordDto(
            TagNumber: "TAG-DEDUCT-01",
            TollBoothId: null,
            TollBoothName: "Caseta Palmillas",
            HighwayName: "México - Querétaro",
            VehicleEconomicNumber: "T-101",
            DriverFullName: "Juan Pérez",
            TripAssignmentFolio: null,
            CrossDateUtc: DateTime.UtcNow,
            AxleConfigurationKey: "C5",
            DebitedAmount: 510.0m,
            Notes: "Cruce automático"
        );

        var createdCross = await service.CreateTollCrossRecordAsync(crossDto, 1);

        createdCross.CrossFolio.Should().StartWith("TX-");
        createdCross.DebitedAmount.Should().Be(510.0m);
        createdCross.MatchedStatus.Should().Be("PENDIENTE_CONCILIAR");

        var tag = await context.ElectronicTollTags.FirstAsync(t => t.TagNumber == "TAG-DEDUCT-01");
        tag.BalanceAmount.Should().Be(1490.0m); 
    }

    [Fact]
    public async Task ReconcileTollCross_ShouldUpdateStatusAndApproveSettlement()
    {
        var (context, service) = CreateTestContext(1);

        var cross = await service.CreateTollCrossRecordAsync(new CreateTollCrossRecordDto(
            TagNumber: "TAG-REC-01",
            TollBoothId: null,
            TollBoothName: "Caseta Tepotzotlán",
            HighwayName: "México - Querétaro",
            VehicleEconomicNumber: "T-101",
            DriverFullName: "Juan Pérez",
            TripAssignmentFolio: null,
            CrossDateUtc: DateTime.UtcNow,
            AxleConfigurationKey: "C5",
            DebitedAmount: 480.0m,
            Notes: null
        ), 1);

        var reconciled = await service.ReconcileTollCrossAsync(cross.Id, new ReconcileTollCrossDto(
            TripAssignmentFolio: "ASIG-VIAJE-99",
            Notes: "Match confirmado con bitácora"
        ), 1);

        reconciled.MatchedStatus.Should().Be("CONCILIADO_VIAJE");
        reconciled.TripAssignmentFolio.Should().Be("ASIG-VIAJE-99");
        reconciled.IsApprovedForSettlement.Should().BeTrue();
    }

    [Fact]
    public async Task AssociateSatInvoiceUuid_ShouldPersistUuid()
    {
        var (context, service) = CreateTestContext(1);

        var cross = await service.CreateTollCrossRecordAsync(new CreateTollCrossRecordDto(
            TagNumber: "TAG-SAT-01",
            TollBoothId: null,
            TollBoothName: "Caseta Tepotzotlán",
            HighwayName: "México - Querétaro",
            VehicleEconomicNumber: "T-101",
            DriverFullName: "Juan Pérez",
            TripAssignmentFolio: null,
            CrossDateUtc: DateTime.UtcNow,
            AxleConfigurationKey: "C5",
            DebitedAmount: 480.0m,
            Notes: null
        ), 1);

        var uuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890";
        var updated = await service.AssociateSatInvoiceUuidAsync(cross.Id, new AssociateSatInvoiceUuidDto(uuid, "Factura CAPUFE"), 1);

        updated.SatInvoiceUuid.Should().Be(uuid);
    }

    [Fact]
    public async Task CreateTollDisputeClaim_ShouldMarkCrossInDispute()
    {
        var (context, service) = CreateTestContext(1);

        var cross = await service.CreateTollCrossRecordAsync(new CreateTollCrossRecordDto(
            TagNumber: "TAG-DISP-01",
            TollBoothId: null,
            TollBoothName: "Caseta Tepotzotlán",
            HighwayName: "México - Querétaro",
            VehicleEconomicNumber: "T-101",
            DriverFullName: "Juan Pérez",
            TripAssignmentFolio: null,
            CrossDateUtc: DateTime.UtcNow,
            AxleConfigurationKey: "C5",
            DebitedAmount: 480.0m,
            Notes: null
        ), 1);

        var dispute = await service.CreateTollDisputeClaimAsync(new CreateTollDisputeClaimDto(
            CrossRecordId: cross.Id,
            DisputeReason: "DOBLE_CARGO",
            ClaimAmount: 480.0m,
            ConcessionaireTicketNumber: "TKT-CAPUFE-12345",
            ResolutionNotes: "Cobro duplicado por paso en carril 2"
        ), 1);

        dispute.ClaimFolio.Should().StartWith("ACL-");
        dispute.ClaimStatus.Should().Be("REPORTADO");

        var updatedCross = await service.GetTollCrossRecordByIdAsync(cross.Id, 1);
        updatedCross!.MatchedStatus.Should().Be("EN_DISPUTA");
        updatedCross.DisputedReason.Should().Be("DOBLE_CARGO");
    }

    [Fact]
    public async Task ResolveTollDisputeClaim_ShouldRefundBalanceWhenApproved()
    {
        var (context, service) = CreateTestContext(1);

        await service.CreateElectronicTollTagAsync(new CreateElectronicTollTagDto(
            TagNumber: "TAG-REFUND-01",
            TagProvider: "IAVE",
            AssignedVehicleEconomicNumber: "T-101",
            AssignedDriverFullName: "Juan Pérez",
            BalanceAmount: 1000.0m,
            Notes: null
        ), 1);

        var cross = await service.CreateTollCrossRecordAsync(new CreateTollCrossRecordDto(
            TagNumber: "TAG-REFUND-01",
            TollBoothId: null,
            TollBoothName: "Caseta Tepotzotlán",
            HighwayName: "México - Querétaro",
            VehicleEconomicNumber: "T-101",
            DriverFullName: "Juan Pérez",
            TripAssignmentFolio: null,
            CrossDateUtc: DateTime.UtcNow,
            AxleConfigurationKey: "C5",
            DebitedAmount: 400.0m,
            Notes: null
        ), 1);

        var dispute = await service.CreateTollDisputeClaimAsync(new CreateTollDisputeClaimDto(
            CrossRecordId: cross.Id,
            DisputeReason: "DOBLE_CARGO",
            ClaimAmount: 400.0m,
            ConcessionaireTicketNumber: "TKT-REF-99",
            ResolutionNotes: "Reporte ingresado"
        ), 1);

        var resolved = await service.ResolveTollDisputeClaimAsync(dispute.Id, new ResolveTollDisputeClaimDto(
            ClaimStatus: "BONIFICADO_FAVOR",
            RefundAmount: 400.0m,
            ConcessionaireTicketNumber: "TKT-REF-99",
            ResolutionNotes: "Bonificación autorizada por CAPUFE"
        ), 1);

        resolved.ClaimStatus.Should().Be("BONIFICADO_FAVOR");
        resolved.RefundAmount.Should().Be(400.0m);

        var tag = await context.ElectronicTollTags.FirstAsync(t => t.TagNumber == "TAG-REFUND-01");
        tag.BalanceAmount.Should().Be(1000.0m);
    }

    [Fact]
    public async Task DashboardSummary_ShouldCalculateMetricsAccurately()
    {
        var (context, service) = CreateTestContext(1);

        await service.CreateTollBoothAsync(new CreateHighwayTollBoothDto("B1", "Booth 1", "Sec 1", "CAPUFE", "NL", "Mty", 0, 0, 10, 20, 30, 40, 50, 60, 70, 80, null), 1);
        await service.CreateElectronicTollTagAsync(new CreateElectronicTollTagDto("TAG-1", "IAVE", "T-101", "Chofer 1", 5000, null), 1);

        await service.CreateTollCrossRecordAsync(new CreateTollCrossRecordDto(
            TagNumber: "TAG-1",
            TollBoothId: null,
            TollBoothName: "Booth 1",
            HighwayName: "Hwy 1",
            VehicleEconomicNumber: "T-101",
            DriverFullName: "Chofer 1",
            TripAssignmentFolio: null,
            CrossDateUtc: DateTime.UtcNow,
            AxleConfigurationKey: "C5",
            DebitedAmount: 300m,
            Notes: null
        ), 1);

        var summary = await service.GetDashboardSummaryAsync(1);

        summary.TotalActiveBooths.Should().Be(1);
        summary.TotalActiveTags.Should().Be(1);
        summary.TotalCrossesToday.Should().Be(1);
        summary.TotalTollAmountToday.Should().Be(300m);
        summary.PendingReconciliationCount.Should().Be(1);
        summary.ReconciledCrossesCount.Should().Be(0);
    }
}
