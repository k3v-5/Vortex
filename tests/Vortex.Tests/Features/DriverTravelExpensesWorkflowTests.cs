using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class DriverTravelExpensesWorkflowTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task LiquidateAdvanceAsync_ShouldMarkAsLiquidatedAndRecordReimbursementOrDiscount()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var createPayload = new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 104,
            OperatorName: "Mario Delgado",
            UnitId: 20,
            UnitEconomicNumber: "TR-404",
            AssignmentOrderId: null,
            RouteName: "MTY-GDL",
            OriginCity: "Monterrey",
            DestinationCity: "Guadalajara",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(1),
            RequestedAmount: 2000.00m,
            Comments: null
        );
        var advance = await service.CreateAdvanceAsync(createPayload, companyId: 1);
        await service.AuthorizeAdvanceAsync(advance.Id, new AuthorizeDriverAdvancePayload(2000m, "gerente"), companyId: 1);
        await service.DisburseAdvanceAsync(advance.Id, new DisburseDriverAdvancePayload(2000m, "REF-2000", null, "tesoreria"), companyId: 1);

        var proofPayload = new RegisterExpenseProofPayload(
            Category: "CASETAS_PEAJE",
            DocumentType: "CFDI_FACTURA",
            DocumentFolio: "CAP-1029",
            DocumentDateUtc: DateTime.UtcNow,
            SupplierRfc: "CAP850101ABC",
            SupplierName: "Casetas Autopistas SA",
            Subtotal: 1896.55m,
            IvaAmount: 303.45m,
            IvaRetentionAmount: 0m,
            OtherTaxesAmount: 0m,
            TotalAmount: 2200.00m,
            FiscalUuid: "11111111-2222-3333-4444-555555555555",
            Observations: "Casetas autopista Guadalajara",
            User: "operador.delgado"
        );
        var proof = await service.RegisterExpenseProofAsync(advance.Id, proofPayload, companyId: 1);
        await service.AuditExpenseProofAsync(proof.Id, new AuditExpenseProofPayload(2200.00m, true, null, "auditor.fiscal"), companyId: 1);

        var liquidatePayload = new LiquidateAdvancePayload(
            User: "liquidaciones.mty",
            SettlementNotes: "Liquidación con saldo a favor de operador a reembolsar por nómina"
        );
        var liquidated = await service.LiquidateAdvanceAsync(advance.Id, liquidatePayload, companyId: 1);

        liquidated.Status.Should().Be(DriverAdvanceStatus.LIQUIDADO.ToString());
        liquidated.BalanceAmount.Should().Be(-200.00m);
    }

    [Fact]
    public async Task ConsolidateAdvancesAsync_ShouldMergeMultipleAdvancesIntoSingleRecord()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var adv1 = await service.CreateAdvanceAsync(new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 105,
            OperatorName: "Luis Torres",
            UnitId: 30,
            UnitEconomicNumber: "TR-505",
            AssignmentOrderId: null,
            RouteName: "MTY-NLD",
            OriginCity: "Monterrey",
            DestinationCity: "Nuevo Laredo",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(1),
            RequestedAmount: 1500m,
            Comments: "Tramo 1"
        ), companyId: 1);

        var adv2 = await service.CreateAdvanceAsync(new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 105,
            OperatorName: "Luis Torres",
            UnitId: 30,
            UnitEconomicNumber: "TR-505",
            AssignmentOrderId: null,
            RouteName: "NLD-QRO",
            OriginCity: "Nuevo Laredo",
            DestinationCity: "Querétaro",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(2),
            RequestedAmount: 2500m,
            Comments: "Tramo 2"
        ), companyId: 1);

        var consolidatePayload = new ConsolidateAdvancesPayload(
            AdvanceIdsToConsolidate: new List<int> { adv1.Id, adv2.Id },
            User: "coordinador.viajes"
        );

        var consolidated = await service.ConsolidateAdvancesAsync(consolidatePayload, companyId: 1);

        consolidated.Should().NotBeNull();
        consolidated.RequestedAmount.Should().Be(4000m);
        consolidated.IsConsolidated.Should().BeTrue();
    }

    [Fact]
    public async Task PartnerExpenseDeduction_ShouldRecordDeductionForOwnerOperator()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        var adv = await service.CreateAdvanceAsync(new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 106,
            OperatorName: "Aliado Autotransportes SA",
            UnitId: 40,
            UnitEconomicNumber: "SOC-101",
            AssignmentOrderId: null,
            RouteName: "MTY-SALTILLO",
            OriginCity: "Monterrey",
            DestinationCity: "Saltillo",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(2),
            RequestedAmount: 3000m,
            Comments: null
        ), companyId: 1);

        var deductionPayload = new CreatePartnerDeductionPayload(
            PartnerOwnerId: 99,
            PartnerName: "Aliado Autotransportes SA",
            TravelExpenseProofId: null,
            DeductionAmount: 1800.00m,
            DeductionReason: "Deducción por casetas anticipadas en ruta",
            User: "auditor.socios"
        );

        var deduction = await service.CreatePartnerDeductionAsync(adv.Id, deductionPayload, companyId: 1);

        deduction.Should().NotBeNull();
        deduction.Id.Should().BeGreaterThan(0);
        deduction.DeductionAmount.Should().Be(1800.00m);
        deduction.DeductionReason.Should().Contain("Deducción por casetas");
    }

    [Fact]
    public async Task GetSummaryAndLookups_ShouldReturnPopulatedData()
    {
        var context = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IDriverTravelExpensePolicy>(It.IsAny<int>()))
            .Returns(new DefaultDriverTravelExpensePolicy());

        var service = new DriverTravelExpenseService(
            context,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        await service.CreateAdvanceAsync(new CreateDriverAdvancePayload(
            CompanyId: 1,
            OperatorEmployeeId: 107,
            OperatorName: "Pedro Sánchez",
            UnitId: 50,
            UnitEconomicNumber: "TR-707",
            AssignmentOrderId: null,
            RouteName: "MTY-SLP",
            OriginCity: "Monterrey",
            DestinationCity: "San Luis Potosí",
            DepartureDateUtc: DateTime.UtcNow,
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(2),
            RequestedAmount: 3500m,
            Comments: null
        ), companyId: 1);

        var summary = await service.GetSummaryAsync(companyId: 1);
        summary.Should().NotBeNull();
        summary.TotalAdvances.Should().BeGreaterThanOrEqualTo(1);

        var concepts = await service.GetLookupsAsync("conceptos", companyId: 1);
        concepts.Should().NotBeNull();
        concepts.Should().NotBeEmpty();

        var categories = await service.GetLookupsAsync("categorias", companyId: 1);
        categories.Should().NotBeNull();
        categories.Should().Contain(c => c.Code == "COMBUSTIBLE_DIESEL");
    }
}
