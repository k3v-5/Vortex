using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FuelCardAndDieselVoucherWorkflowTests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FuelCardWorkflowTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IFuelCardAndDieselVoucherPolicy>(1))
            .Returns(new DefaultFuelCardAndDieselVoucherPolicy());
        mock.Setup(p => p.GetPolicy<IFuelCardAndDieselVoucherPolicy>(2))
            .Returns(new StrictProfileFuelCardAndDieselVoucherPolicy());
        return mock;
    }

    private Mock<ITenantContext> CreateTenantContextMock(int companyId = 1)
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return mock;
    }

    private FuelCardAndDieselVoucherService CreateService(VortexDbContext context, int companyId = 1)
    {
        var policyMock = CreatePolicyProviderMock();
        var tenantMock = CreateTenantContextMock(companyId);

        return new FuelCardAndDieselVoucherService(
            context,
            policyMock.Object,
            tenantMock.Object,
            new CreateElectronicFuelCardValidator(),
            new AssignFuelCardValidator(),
            new CreateDieselFuelVoucherValidator(),
            new CreateFuelDispensationReconciliationValidator(),
            new CreateManeuverYardVoucherValidator()
        );
    }

    [Fact]
    public async Task Service_CreatesElectronicFuelCard_GeneratesToken()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        var request = new CreateElectronicFuelCardRequest(
            CardNumber: "7082-1100-2233-4455",
            CardProvider: "EDENRED",
            CardAlias: "Tarjeta Flota Noreste",
            AssignedOperatorId: 101,
            AssignedOperatorName: "Juan Pérez",
            AssignedUnitCode: "T-204",
            DedicatedAccountName: "Cuenta Corporativa Vortex",
            CreditLimit: 50000m,
            DailyLimit: 15000m,
            ExpirationDateUtc: DateTime.UtcNow.AddYears(2),
            CardNotes: "Tarjeta para viajes foráneos"
        );

        var result = await service.CreateCardAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.CardStatus.Should().Be("ACTIVA");
        result.Value.TokenId.Should().NotBeNullOrEmpty();

        var inDb = await context.ElectronicFuelCards.FirstOrDefaultAsync(c => c.CardNumber == "7082-1100-2233-4455");
        inDb.Should().NotBeNull();
        inDb!.TokenId.Should().Be(result.Value.TokenId);
    }

    [Fact]
    public async Task Service_AssignsCard_ToOperatorAndUnit()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        var card = new ElectronicFuelCard
        {
            CompanyId = 1,
            CardNumber = "7082-9999-8888-7777",
            CardProvider = "SIVALE",
            CardStatus = "SIN_ASIGNAR",
            CreditLimit = 30000m
        };
        context.ElectronicFuelCards.Add(card);
        await context.SaveChangesAsync();

        var assignRequest = new AssignFuelCardRequest(
            AssignedOperatorId: 202,
            AssignedOperatorName: "Roberto Gómez",
            AssignedUnitCode: "T-501",
            DedicatedAccountName: "Flota Refrigerada"
        );

        var result = await service.AssignCardAsync(card.Id, assignRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.CardStatus.Should().Be("ACTIVA");
        result.Value.AssignedOperatorName.Should().Be("Roberto Gómez");
        result.Value.AssignedUnitCode.Should().Be("T-501");
    }

    [Fact]
    public async Task Service_CreatesDieselVoucher_CalculatesYieldAndDigest()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        var request = new CreateDieselFuelVoucherRequest(
            VoucherType: "AUTOCONSUMO_PATIO",
            TripAssignmentId: 5540,
            WaybillNumber: "CP-2026-9901",
            OperatorId: 105,
            OperatorName: "Mario Delgado",
            TractorUnitCode: "T-801",
            ReeferUnitCode: null,
            FuelType: "DIESEL",
            AuthorizedLiters: 800m,
            PricePerLiter: 24.50m,
            CurrentOdometerKm: 152000m,
            PreviousOdometerKm: 150000m,
            FuelAgreementId: 12,
            StationOrVendorName: "Patio Central Vortex",
            StationLocation: "Monterrey, NL",
            AuthorizationToken: null
        );

        var result = await service.CreateVoucherAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("VDI-");
        result.Value.TotalAmount.Should().Be(19600m);
        result.Value.EstimatedYieldKmPerLiter.Should().Be(2.50m);
        result.Value.SecurityVerificationDigest.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Service_DispatchesDieselVoucher_UpdatesStatusAndAmounts()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 1,
            Folio = "VDI-DISP-001",
            OperatorName = "Pedro Infante",
            TractorUnitCode = "T-303",
            AuthorizedLiters = 500m,
            PricePerLiter = 24.00m,
            Status = "AUTORIZADO",
            SecurityVerificationDigest = "TEST-SEAL"
        };
        context.ElectronicDieselVouchers.Add(voucher);
        await context.SaveChangesAsync();

        var dispatchRequest = new DispatchDieselFuelVoucherRequest(
            DispatchedLiters: 495m,
            PricePerLiter: 24.10m,
            StationOrVendorName: "Gasolinera El Parador",
            StationLocation: "Matehuala, SLP"
        );

        var result = await service.DispatchVoucherAsync(voucher.Id, dispatchRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("DESPACHADO");
        result.Value.DispatchedLiters.Should().Be(495m);
        result.Value.PricePerLiter.Should().Be(24.10m);
        result.Value.TotalAmount.Should().Be(11929.50m);
    }

    [Fact]
    public async Task Service_CreatesReconciliation_ReconcilesVoucher()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 1,
            Folio = "VDI-RECON-001",
            OperatorName = "Javier Solís",
            TractorUnitCode = "T-404",
            AuthorizedLiters = 600m,
            DispatchedLiters = 600m,
            PricePerLiter = 24.00m,
            TotalAmount = 14400m,
            Status = "DESPACHADO",
            SecurityVerificationDigest = "TEST-DIGEST"
        };
        context.ElectronicDieselVouchers.Add(voucher);
        await context.SaveChangesAsync();

        var reconRequest = new CreateFuelDispensationReconciliationRequest(
            DieselFuelVoucherId: voucher.Id,
            FuelInvoiceUuid: "UUID-SAT-9988-7766-5544",
            InvoiceSeriesAndFolio: "COMB-1029",
            InvoiceDateUtc: DateTime.UtcNow,
            VendorName: "Servicios Gasolineros del Norte SA de CV",
            VendorRfc: "SGN980101AA1",
            InvoicedLiters: 605m,
            InvoicedUnitPrice: 24.00m,
            InvoicedTotalAmount: 14520m
        );

        var result = await service.CreateReconciliationAsync(reconRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.ReconciliationStatus.Should().Be("CONCILIADO");

        var updatedVoucher = await context.ElectronicDieselVouchers.FindAsync(voucher.Id);
        updatedVoucher!.Status.Should().Be("CONCILIADO");
    }

    [Fact]
    public async Task Service_CreatesAndAuthorizesManeuverVoucher()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        var request = new CreateManeuverYardVoucherRequest(
            TripAssignmentId: 7780,
            WaybillNumber: "CP-MAN-2026",
            YardOrStationLocation: "Terminal Logística Ramos Arizpe",
            OperatorId: 301,
            OperatorName: "Gerardo Ramos",
            CrewLeaderName: "Cuadrilla Amarradores Los Tigres",
            ManeuverCategory: "AMARRE_ESTIBA",
            Description: "Enlonado y aseguramiento de carga de perfiles de acero",
            RateAmount: 1200m,
            TaxAmount: 192m
        );

        var createResult = await service.CreateManeuverVoucherAsync(request);

        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Status.Should().Be("EMITIDO");
        createResult.Value.TotalPayable.Should().Be(1392m);

        var authResult = await service.AuthorizeManeuverVoucherAsync(createResult.Value.Id, new AuthorizeManeuverVoucherRequest("Autorizado por supervisor"));

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADO");
        authResult.Value.AuthorizedBy.Should().Be("SUPERVISOR_PATIO");
    }

    [Fact]
    public async Task Service_SummaryMetrics_ReturnsAggregatedKpis()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context, companyId: 1);

        context.ElectronicFuelCards.Add(new ElectronicFuelCard
        {
            CompanyId = 1,
            CardNumber = "CARD-1",
            CardStatus = "ACTIVA",
            CreditLimit = 20000m
        });
        context.ElectronicDieselVouchers.Add(new ElectronicDieselVoucher
        {
            CompanyId = 1,
            Folio = "VDI-1",
            AuthorizedLiters = 500m,
            TotalAmount = 12000m,
            Status = "CONCILIADO",
            SecurityVerificationDigest = "D-1"
        });
        context.FuelDispensationReconciliations.Add(new FuelDispensationReconciliation
        {
            CompanyId = 1,
            Folio = "REC-1",
            VoucherFolio = "VDI-1",
            ReconciliationStatus = "CONCILIADO",
            FuelInvoiceUuid = "U-1"
        });
        context.ManeuverYardVouchers.Add(new ManeuverYardVoucher
        {
            CompanyId = 1,
            Folio = "VMN-1",
            TotalPayable = 1500m,
            Status = "AUTORIZADO"
        });
        await context.SaveChangesAsync();

        var summaryResult = await service.GetSummaryAsync();

        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.TotalActiveCards.Should().Be(1);
        summaryResult.Value.TotalCreditAssigned.Should().Be(20000m);
        summaryResult.Value.TotalVouchersIssued.Should().Be(1);
        summaryResult.Value.TotalLitersAuthorized.Should().Be(500m);
        summaryResult.Value.TotalFuelExpenseAmount.Should().Be(12000m);
        summaryResult.Value.TotalManeuverVouchersCount.Should().Be(1);
        summaryResult.Value.TotalManeuversAmount.Should().Be(1500m);
        summaryResult.Value.ReconciliationCompliancePercentage.Should().Be(100.0m);
    }
}
