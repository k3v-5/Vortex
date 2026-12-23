using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

public class PartnerSettlementWorkflowTests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PartnerSettlementWorkflowTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IPartnerSettlementPolicy>(1))
            .Returns(new DefaultPartnerSettlementPolicy());
        mock.Setup(p => p.GetPolicy<IPartnerSettlementPolicy>(2))
            .Returns(new StrictProfilePartnerSettlementPolicy());
        return mock;
    }

    private PartnerSettlementService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        return new PartnerSettlementService(context, policyMock.Object);
    }

    [Fact]
    public async Task AddDeductibleExpense_AddsExpenseAndRecalculatesNet()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 70,
            PartnerName: "Transportistas Unidos del Centro",
            PartnerRfc: "TUC101010AB1",
            TractorId: 501,
            TractorEconomicNumber: "T-501",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 20000m,
            FuelDeductionsAmount: 4000m,
            TollDeductionsAmount: 1000m,
            MaintenanceDeductionsAmount: 0m,
            OtherExpensesAmount: 0m
        );

        var created = await service.CreatePartnerSettlementAsync(createReq, "Admin");

        var addExpenseReq = new AddPartnerExpenseItemRequest(
            SettlementId: created.Value.Id,
            ExpenseConceptCode: "SEGURO",
            ConceptDescription: "Póliza de seguro de carga cobertura amplia",
            ExpenseAmount: 1500m,
            DeductionType: "CARGO",
            ReceiptFolio: "POL-7711",
            InvoiceUuid: null,
            Notes: "Seguros Qualitas"
        );

        var expenseResult = await service.CreateDeductibleExpenseAsync(addExpenseReq, "Admin");

        expenseResult.IsSuccess.Should().BeTrue();
        expenseResult.Value.ExpenseAmount.Should().Be(1500m);

        var updatedSettlement = await service.GetPartnerSettlementByIdAsync(created.Value.Id);
        updatedSettlement.Value.OtherExpensesAmount.Should().Be(1500m);

        updatedSettlement.Value.NetPayableAmount.Should().Be(11900m);
    }

    [Fact]
    public async Task CreateAllyCarrierSettlement_Applies4PercentVatWithholding()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateAllyCarrierSettlementRequest(
            CompanyId: 1,
            AllyCarrierId: 80,
            CarrierName: "Fletera Aliada del Golfo S.A. de C.V.",
            CarrierRfc: "FAG050505QQ1",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-15),
            PeriodEndUtc: DateTime.UtcNow,
            TotalTripsCompleted: 4,
            TotalAgreedFreight: 100000m,
            AdvanceDeductionsAmount: 5000m,
            ManeuverExpensesAmount: 2000m
        );

        var result = await service.CreateAllyCarrierSettlementAsync(request, "LiquidadorAliados");

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("LIQ-ALI-");
        result.Value.TotalAgreedFreight.Should().Be(100000m);

        result.Value.RetentionTaxAmount.Should().Be(4000m);

        result.Value.NetDisbursementAmount.Should().Be(89000m);
        result.Value.SettlementStatus.Should().Be("AUTORIZADA");
    }

    [Fact]
    public async Task CreateYardMovementSettlement_CalculatesTotalBasedOnMovementsAndRate()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateYardMovementSettlementRequest(
            CompanyId: 1,
            YardFacilityId: 3,
            YardFacilityName: "Terminal Intermodal Salinas Victoria",
            MovementDateUtc: DateTime.UtcNow,
            TractorCode: "SH-01",
            TrailerCode: "REM-88",
            MovementTypeCode: "INTERMODAL_RAMP",
            ShunterOperatorId: 44,
            ShunterOperatorName: "Juan Pérez Maniobras",
            RatePerMovement: 80.00m,
            MovementsCount: 25,
            ReceiptNumber: "REC-PAT-0044"
        );

        var result = await service.CreateYardMovementSettlementAsync(request, "JefeDePatio");

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("MOV-PAT-");
        result.Value.MovementsCount.Should().Be(25);
        result.Value.RatePerMovement.Should().Be(80.00m);

        result.Value.TotalAmountPayable.Should().Be(2000m);
        result.Value.SettlementStatus.Should().Be("PAGADO");
    }

    [Fact]
    public async Task CreateTieDownCrewSettlement_CalculatesTariffAndGeneratesReceipt()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateTieDownCrewSettlementRequest(
            CompanyId: 1,
            CrewLeaderId: 88,
            CrewLeaderName: "Cuadrilla Amarradores Plataformas Mty",
            ServiceDateUtc: DateTime.UtcNow,
            TractorCode: "TR-55",
            TrailerCode: "PL-09",
            WaybillNumber: "CP-9901",
            TieDownType: "ENLONADO_Y_CADENAS",
            RateAmount: 1800.00m,
            ReceiptNumber: "REC-AMARR-088"
        );

        var result = await service.CreateTieDownCrewSettlementAsync(request, "SupervisorPatio");

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("REC-AMARR-");
        result.Value.RateAmount.Should().Be(1800.00m);
        result.Value.SettlementStatus.Should().Be("PAGADO");
    }

    [Fact]
    public async Task GenerateTreasuryLayout_FormatsMultiBankLayoutsCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 90,
            PartnerName: "Trans Express Monterrey",
            PartnerRfc: "TEM080808ABC",
            TractorId: 601,
            TractorEconomicNumber: "T-601",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 50000m,
            FuelDeductionsAmount: 10000m,
            TollDeductionsAmount: 0m,
            MaintenanceDeductionsAmount: 0m,
            OtherExpensesAmount: 0m
        );

        var created = await service.CreatePartnerSettlementAsync(createReq, "Admin");
        await service.AuthorizePartnerSettlementAsync(new AuthorizeSpecializedPartnerSettlementRequest(created.Value.Id, true, "Tesorero"));

        var layoutReq = new GeneratePartnerTreasuryLayoutRequest(
            CompanyId: 1,
            SettlementIds: new List<int> { created.Value.Id },
            BankCode: "BBVA",
            PerformedBy: "Tesorero"
        );

        var layoutResult = await service.GenerateTreasuryLayoutAsync(layoutReq);

        layoutResult.IsSuccess.Should().BeTrue();
        layoutResult.Value.FileName.Should().Contain("BBVA");
        layoutResult.Value.TotalRecords.Should().Be(1);
        layoutResult.Value.TotalAmountMxn.Should().Be(36000m); 
        var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(layoutResult.Value.LayoutContentBase64));
        decoded.Should().Contain("TEM080808ABC");
        layoutResult.Value.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetSummaryKpis_ReturnsAggregatedMetricsAcrossSettlementTypes()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var pReq = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 91,
            PartnerName: "Socio KPI Test",
            PartnerRfc: "SKT990101XX1",
            TractorId: 701,
            TractorEconomicNumber: "T-701",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 20000m,
            FuelDeductionsAmount: 2000m,
            TollDeductionsAmount: 0m,
            MaintenanceDeductionsAmount: 0m,
            OtherExpensesAmount: 0m
        );
        var createdPartner = await service.CreatePartnerSettlementAsync(pReq, "Admin");
        await service.AuthorizePartnerSettlementAsync(new AuthorizeSpecializedPartnerSettlementRequest(createdPartner.Value.Id, true, "Boss"));

        await service.CreateAllyCarrierSettlementAsync(new CreateAllyCarrierSettlementRequest(
            CompanyId: 1,
            AllyCarrierId: 81,
            CarrierName: "Aliado KPI Test",
            CarrierRfc: "AKT010101ZZ2",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndUtc: DateTime.UtcNow,
            TotalTripsCompleted: 2,
            TotalAgreedFreight: 40000m,
            AdvanceDeductionsAmount: 0m,
            ManeuverExpensesAmount: 0m
        ), "Admin");

        await service.CreateYardMovementSettlementAsync(new CreateYardMovementSettlementRequest(
            CompanyId: 1,
            YardFacilityId: 1,
            YardFacilityName: "Patio Monterrey",
            MovementDateUtc: DateTime.UtcNow,
            TractorCode: "SH-01",
            TrailerCode: "REM-01",
            MovementTypeCode: "MOV",
            ShunterOperatorId: 12,
            ShunterOperatorName: "Operador Patio",
            RatePerMovement: 75m,
            MovementsCount: 10,
            ReceiptNumber: "REC-01"
        ), "Admin");

        await service.CreateTieDownCrewSettlementAsync(new CreateTieDownCrewSettlementRequest(
            CompanyId: 1,
            CrewLeaderId: 33,
            CrewLeaderName: "Amarrador KPI",
            ServiceDateUtc: DateTime.UtcNow,
            TractorCode: "TR-01",
            TrailerCode: "PL-01",
            WaybillNumber: "CP-01",
            TieDownType: "AMARRE",
            RateAmount: 750m,
            ReceiptNumber: "REC-AM-01"
        ), "Admin");

        var kpiResult = await service.GetSummaryKpisAsync(1);

        kpiResult.IsSuccess.Should().BeTrue();
        kpiResult.Value.TotalSettlementsCount.Should().Be(1);
        kpiResult.Value.AuthorizedCount.Should().Be(1);
        kpiResult.Value.AllySettlementsCount.Should().Be(1);
        kpiResult.Value.YardMovementsCount.Should().Be(1);
        kpiResult.Value.TieDownServicesCount.Should().Be(1);
        kpiResult.Value.TotalNetDisbursedMxn.Should().BeGreaterThan(0m);
    }
}
