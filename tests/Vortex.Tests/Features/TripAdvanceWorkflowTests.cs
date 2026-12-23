using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class TripAdvanceWorkflowTests
{
    private static (TripAdvanceService Service, VortexDbContext Context) CreateService(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TripAdvanceWorkflowDb_{Guid.NewGuid()}")
            .Options;
        var context = new VortexDbContext(options);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock
            .Setup(p => p.GetPolicy<ITripAdvancePolicy>(It.Is<int>(c => c == 2)))
            .Returns(new StrictProfileTripAdvancePolicy());

        policyProviderMock
            .Setup(p => p.GetPolicy<ITripAdvancePolicy>(It.Is<int>(c => c != 2)))
            .Returns(new DefaultTripAdvancePolicy());

        var loggerMock = new Mock<ILogger<TripAdvanceService>>();

        var service = new TripAdvanceService(context, policyProviderMock.Object, loggerMock.Object);
        return (service, context);
    }

    [Fact]
    public async Task TripAdvanceService_CreateAdvanceRequest_GeneratesFolioAndCalculatesTotal()
    {
        var (service, _) = CreateService(companyId: 1);
        var dto = new CreateTripAdvanceRequestDto(
            AssignmentOrderId: 10,
            AssignmentOrderFolio: "OA-2026-1010",
            OperatorEmployeeId: 5,
            OperatorName: "Carlos Méndez Soto",
            UnitEconomicNumber: "TR-205",
            RouteName: "Monterrey - Querétaro",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            TollCashAmount: 1200.0m,
            EmergencyFuelAmount: 500.0m,
            MealsAndLodgingAmount: 800.0m,
            MinorManeuversAmount: 300.0m,
            MechanicalTireRepairAmount: 0.0m,
            CityTransitPermitsAmount: 200.0m,
            Observations: "Viaje urgente de autopartes"
        );

        var result = await service.CreateAdvanceRequestAsync(1, dto, "operaciones@vortex.com");

        result.IsSuccess.Should().BeTrue();
        result.Value.AdvanceFolio.Should().StartWith("ANT-");
        result.Value.TotalRequestedAmount.Should().Be(3000.0m);
        result.Value.Status.Should().Be("SOLICITADO");
        result.Value.RequiresDualAuthorization.Should().BeFalse();
    }

    [Fact]
    public async Task TripAdvanceService_AuthorizeAdvanceRequest_SingleAuth_SetsAuthorized()
    {
        var (service, _) = CreateService(companyId: 1);
        var createResult = await service.CreateAdvanceRequestAsync(1, new CreateTripAdvanceRequestDto(
            11, "OA-2026-1011", 6, "Pedro Vargas", "TR-206", "MTY-SLP", "MXN", 1.0m,
            500m, 0m, 500m, 0m, 0m, 0m, null), "OPERADOR");

        var authDto = new AuthorizeTripAdvanceRequestDto(
            AuthorizedAmount: 1000m,
            AuthorizedBy: "jefe.trafico@vortex.com",
            Comments: "Autorizado completo"
        );

        var authResult = await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 1, authDto);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADO");
        authResult.Value.TotalAuthorizedAmount.Should().Be(1000m);
        authResult.Value.FirstAuthorizedBy.Should().Be("jefe.trafico@vortex.com");
    }

    [Fact]
    public async Task TripAdvanceService_AuthorizeAdvanceRequest_DualAuth_SetsPartialThenAuthorized()
    {
        var (service, _) = CreateService(companyId: 1);
        var createResult = await service.CreateAdvanceRequestAsync(1, new CreateTripAdvanceRequestDto(
            12, "OA-2026-1012", 7, "Luis Morales", "TR-207", "MTY-CANCUN", "MXN", 1.0m,
            4000m, 2000m, 2000m, 0m, 0m, 0m, null), "OPERADOR");

        createResult.Value.RequiresDualAuthorization.Should().BeTrue();

        var step1 = await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 1, new AuthorizeTripAdvanceRequestDto(
            8000m, "jefe.trafico@vortex.com", "Visto bueno"));

        step1.IsSuccess.Should().BeTrue();
        step1.Value.Status.Should().Be("AUTORIZACION_PARCIAL");
        step1.Value.FirstAuthorizedBy.Should().Be("jefe.trafico@vortex.com");

        var step2 = await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 1, new AuthorizeTripAdvanceRequestDto(
            8000m, "gerente.operaciones@vortex.com", "Aprobación definitiva"));

        step2.IsSuccess.Should().BeTrue();
        step2.Value.Status.Should().Be("AUTORIZADO");
        step2.Value.SecondAuthorizedBy.Should().Be("gerente.operaciones@vortex.com");
    }

    [Fact]
    public async Task TripAdvanceService_DisburseAdvance_UpdatesDisbursedAmountAndStatus()
    {
        var (service, _) = CreateService(companyId: 1);
        var createResult = await service.CreateAdvanceRequestAsync(1, new CreateTripAdvanceRequestDto(
            13, "OA-2026-1013", 8, "Andrés López", "TR-208", "MTY-NLD", "MXN", 1.0m,
            1000m, 0m, 500m, 0m, 0m, 0m, null), "OPERADOR");

        await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 1, new AuthorizeTripAdvanceRequestDto(1500m, "TRAFICO", null));

        var disburseDto = new RegisterElectronicDisbursementDto(
            TripAdvanceRequestId: createResult.Value.Id,
            DisbursementMethod: "TARJETA_VIATICOS",
            ProviderOrBankName: "EDENRED",
            RecipientClabeOrCard: "**** **** **** 9912",
            DisbursedAmount: 1500m,
            Currency: "MXN",
            TransactionTrackingFolio: "EDN-882200",
            DisbursedBy: "tesoreria@vortex.com"
        );

        var disburseResult = await service.DisburseAdvanceAsync(1, disburseDto);

        disburseResult.IsSuccess.Should().BeTrue();
        disburseResult.Value.DisbursementFolio.Should().StartWith("DISP-");

        var updatedAdvance = await service.GetAdvanceRequestByIdAsync(createResult.Value.Id, 1);
        updatedAdvance.Value.TotalDisbursedAmount.Should().Be(1500m);
        updatedAdvance.Value.Status.Should().Be("DISPERSADO_PAGADO");
    }

    [Fact]
    public async Task TripAdvanceService_DisburseAdvance_RejectsCashWhenProhibited()
    {
        var (service, _) = CreateService(companyId: 2);
        var createResult = await service.CreateAdvanceRequestAsync(2, new CreateTripAdvanceRequestDto(
            14, "OA-2026-1014", 9, "Marcos Ruiz", "TR-209", "SILAO-NLD", "MXN", 1.0m,
            2000m, 0m, 500m, 0m, 0m, 0m, null), "OPERADOR");

        await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 2, new AuthorizeTripAdvanceRequestDto(2500m, "TRAFICO", null));

        var cashDto = new RegisterElectronicDisbursementDto(
            createResult.Value.Id, "EFECTIVO_CAJA", "CAJA_CHICA", "MANO_OPERADOR", 2500m, "MXN", null, "CAJERO");

        var result = await service.DisburseAdvanceAsync(2, cashDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("prohíbe desembolsos en efectivo");
    }

    [Fact]
    public async Task TripAdvanceService_RegisterExpenseVoucher_UpdatesVouchedTotalAndDifference()
    {
        var (service, _) = CreateService(companyId: 1);
        var createResult = await service.CreateAdvanceRequestAsync(1, new CreateTripAdvanceRequestDto(
            15, "OA-2026-1015", 10, "Raúl Santos", "TR-210", "MTY-GDL", "MXN", 1.0m,
            1000m, 0m, 500m, 0m, 0m, 0m, null), "OPERADOR");

        await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 1, new AuthorizeTripAdvanceRequestDto(1500m, "TRAFICO", null));
        await service.DisburseAdvanceAsync(1, new RegisterElectronicDisbursementDto(
            createResult.Value.Id, "TARJETA_VIATICOS", "EDENRED", "**** 1122", 1500m, "MXN", null, "TESORERIA"));

        var voucherDto = new RegisterExpenseVoucherDto(
            TripAdvanceRequestId: createResult.Value.Id,
            ExpenseCategory: "CASETAS_EFECTIVO",
            IsFiscalCfdi: true,
            CfdiUuid: "11112222-3333-4444-5555-666677778888",
            VendorRfc: "CPF6307036N0",
            VendorBusinessName: "CAPUFE",
            InvoiceFolio: "C-99120",
            ExpenseDateUtc: DateTime.UtcNow,
            SubtotalAmount: 862.07m,
            VatAmount: 137.93m,
            IepsAmount: 0m,
            RetentionAmount: 0m,
            TotalAmount: 1000m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            IsFacilidadesAdministrativasRmf: false,
            AttachmentFileName: "factura_capufe.xml",
            AttachmentUrl: "/storage/vouchers/capufe.xml",
            Notes: "Cruce peaje Caseta Huinalá"
        );

        var voucherResult = await service.CreateExpenseVoucherAsync(1, voucherDto, "OPERADOR");

        voucherResult.IsSuccess.Should().BeTrue();
        voucherResult.Value.ReviewStatus.Should().Be("PENDIENTE_REVISION");

        var updatedAdvance = await service.GetAdvanceRequestByIdAsync(createResult.Value.Id, 1);
        updatedAdvance.Value.TotalVouchedAmount.Should().Be(1000m);
        updatedAdvance.Value.BalanceDifferenceAmount.Should().Be(500m);
        updatedAdvance.Value.Status.Should().Be("EN_COMPROBACION");
    }

    [Fact]
    public async Task TripAdvanceService_GenerateLiquidationBalance_SquareBalanced()
    {
        var (service, _) = CreateService(companyId: 1);
        var createResult = await service.CreateAdvanceRequestAsync(1, new CreateTripAdvanceRequestDto(
            16, "OA-2026-1016", 11, "Hugo Díaz", "TR-211", "MTY-SALTILLO", "MXN", 1.0m,
            500m, 0m, 500m, 0m, 0m, 0m, null), "OPERADOR");

        await service.AuthorizeAdvanceRequestAsync(createResult.Value.Id, 1, new AuthorizeTripAdvanceRequestDto(1000m, "TRAFICO", null));
        await service.DisburseAdvanceAsync(1, new RegisterElectronicDisbursementDto(
            createResult.Value.Id, "TARJETA_VIATICOS", "EDENRED", "**** 3344", 1000m, "MXN", null, "TESORERIA"));

        await service.CreateExpenseVoucherAsync(1, new RegisterExpenseVoucherDto(
            createResult.Value.Id, "ALIMENTOS", true, "AAAABBBB-CCCC-DDDD-EEEE-FFFF00001111",
            "REST123456789", "Restaurante El Parador", "A-100", DateTime.UtcNow, 862.07m, 137.93m, 0m, 0m, 1000m, "MXN", 1.0m, false, null, null, null), "OPERADOR");

        var balanceResult = await service.GenerateLiquidationBalanceAsync(createResult.Value.Id, 1, "auditor@vortex.com", "SALDADO_EXACTO", "Liquidado en ceros");

        balanceResult.IsSuccess.Should().BeTrue();
        balanceResult.Value.NetBalanceDifference.Should().Be(0m);
        balanceResult.Value.BalanceResolutionType.Should().Be("SQUARE_BALANCED");
        balanceResult.Value.Status.Should().Be("CONCILIADO_CERRADO");

        var updatedAdvance = await service.GetAdvanceRequestByIdAsync(createResult.Value.Id, 1);
        updatedAdvance.Value.Status.Should().Be("COMPROBADO_CUADRADO");
    }
}
