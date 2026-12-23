using System;
using System.Collections.Generic;
using System.Linq;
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

public class PartnerSettlementTests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PartnerSettlementTestDb_{Guid.NewGuid()}")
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
    public void Policy_Standard_Company1_ShouldApplyFlexiblePartnerSettlementRules()
    {
        var policy = new DefaultPartnerSettlementPolicy();

        policy.PolicyCode.Should().Be("VTX-PARTNER-SETTLEMENT-STANDARD");
        policy.DefaultManagementFeePercentage.Should().Be(8.0m);
        policy.AllowNegativeSettlementBalance.Should().BeTrue();
        policy.RequireTaxInvoiceProofForDisbursement.Should().BeFalse();
        policy.StandardTieDownRate.Should().Be(150.0m);
        policy.StandardYardMovementRate.Should().Be(75.0m);
    }

    [Fact]
    public void Policy_Specialized_Company2_ShouldEnforceStrictCTPATAndTaxWithholdingRules()
    {
        var policy = new StrictProfilePartnerSettlementPolicy();

        policy.PolicyCode.Should().Be("VTX-PARTNER-SETTLEMENT-SPECIALIZED");
        policy.DefaultManagementFeePercentage.Should().Be(12.0m);
        policy.AllowNegativeSettlementBalance.Should().BeFalse();
        policy.RequireTaxInvoiceProofForDisbursement.Should().BeTrue();
        policy.StandardTieDownRate.Should().Be(250.0m);
        policy.StandardYardMovementRate.Should().Be(120.0m);
    }

    [Fact]
    public async Task CreatePartnerSettlement_CalculatesNetAmountsAndCommissionAccurately()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 50,
            PartnerName: "Transportes Hermanos Ruiz S.A. de C.V.",
            PartnerRfc: "THR980415AA1",
            TractorId: 101,
            TractorEconomicNumber: "T-101",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 50000m,
            FuelDeductionsAmount: 8000m,
            TollDeductionsAmount: 4200m,
            MaintenanceDeductionsAmount: 1800m,
            OtherExpensesAmount: 0m,
            Trips: new List<CreatePartnerTripItemRequest>
            {
                new(5001, "CP-5001", "Monterrey - Nuevo Laredo", DateTime.UtcNow.AddDays(-5), 230m, 30000m, 5000m, 2500m, 3000m),
                new(5002, "CP-5002", "Nuevo Laredo - Saltillo", DateTime.UtcNow.AddDays(-3), 320m, 20000m, 3000m, 1700m, 2000m)
            },
            Expenses: new List<CreatePartnerExpenseItemRequest>
            {
                new("CASETAS", "Casetas vía NL", 4200m, "CARGO", "FACT-8821", null, "Verificado"),
                new("MANTENIMIENTO", "Cambio de llanta", 1800m, "CARGO", "FACT-9901", null, "Ponchadura")
            }
        );

        var result = await service.CreatePartnerSettlementAsync(request, "LiquidadorAdmin");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().StartWith("LIQ-SOC-");
        result.Value.SettlementStatus.Should().Be("PENDIENTE_AUTORIZAR");

        result.Value.TotalFreightRevenue.Should().Be(50000m);
        result.Value.ManagementFeeAmount.Should().Be(4000m);
        result.Value.NetPayableAmount.Should().Be(32000m);
        result.Value.TripDetails.Should().HaveCount(2);
        result.Value.DeductibleExpenses.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreatePartnerSettlement_Company2_WhenNetIsNegative_ShouldFailWithPolicyViolation()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 2,
            PartnerId: 51,
            PartnerName: "Permisionario Fronterizo Express",
            PartnerRfc: "PFE020101XYZ",
            TractorId: 102,
            TractorEconomicNumber: "T-102",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 10000m,
            FuelDeductionsAmount: 8000m,
            TollDeductionsAmount: 2000m,
            MaintenanceDeductionsAmount: 15000m,
            OtherExpensesAmount: 0m,
            Trips: new List<CreatePartnerTripItemRequest>
            {
                new(5003, "CP-5003", "Monterrey - Laredo", DateTime.UtcNow.AddDays(-2), 230m, 10000m, 4000m, 1000m, 1500m)
            },
            Expenses: new List<CreatePartnerExpenseItemRequest>()
        );

        var result = await service.CreatePartnerSettlementAsync(request, "LiquidadorAdmin");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("saldo neto negativo");
    }

    [Fact]
    public async Task AuthorizePartnerSettlement_TransitionsStatusAndGeneratesSHA256Signature()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 55,
            PartnerName: "Vortex Autotransportes",
            PartnerRfc: "ATN120304TT1",
            TractorId: 201,
            TractorEconomicNumber: "T-201",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-5),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 30000m,
            FuelDeductionsAmount: 5000m,
            TollDeductionsAmount: 2000m,
            MaintenanceDeductionsAmount: 0m,
            OtherExpensesAmount: 0m
        );

        var created = await service.CreatePartnerSettlementAsync(createReq, "OperadorCaptura");
        created.IsSuccess.Should().BeTrue();

        var authReq = new AuthorizeSpecializedPartnerSettlementRequest(
            SettlementId: created.Value.Id,
            Approve: true,
            PerformedBy: "DirectorOperaciones"
        );

        var authResult = await service.AuthorizePartnerSettlementAsync(authReq);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.SettlementStatus.Should().Be("AUTORIZADA");
        authResult.Value.IsAuthorized.Should().BeTrue();
        authResult.Value.AuthorizedBy.Should().Be("DirectorOperaciones");
        authResult.Value.AuthorizedAtUtc.Should().NotBeNull();
        authResult.Value.AuditDigestSha256.Should().NotBeNullOrWhiteSpace();

        var auditLogs = await service.GetAuditLogsAsync(1, created.Value.Id);
        auditLogs.IsSuccess.Should().BeTrue();
        auditLogs.Value.Should().Contain(a => a.ActionType == "AUTORIZADA");
    }

    [Fact]
    public async Task DeauthorizePartnerSettlement_WhenAuthorized_TransitionsToPendingAndAudits()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 60,
            PartnerName: "Logística Especializada García",
            PartnerRfc: "LEG090909A12",
            TractorId: 301,
            TractorEconomicNumber: "T-301",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-3),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 15000m,
            FuelDeductionsAmount: 2000m,
            TollDeductionsAmount: 500m,
            MaintenanceDeductionsAmount: 0m,
            OtherExpensesAmount: 0m
        );

        var created = await service.CreatePartnerSettlementAsync(createReq, "Capturista");
        await service.AuthorizePartnerSettlementAsync(new AuthorizeSpecializedPartnerSettlementRequest(created.Value.Id, true, "Gerente"));

        var deauthReq = new DeauthorizePartnerSettlementRequest(
            SettlementId: created.Value.Id,
            PerformedBy: "AuditorInterno",
            DeauthorizationReason: "Falta aplicar deducción por llanta dañada"
        );

        var deauthResult = await service.DeauthorizePartnerSettlementAsync(deauthReq);

        deauthResult.IsSuccess.Should().BeTrue();
        deauthResult.Value.SettlementStatus.Should().Be("PENDIENTE_AUTORIZAR");
        deauthResult.Value.IsAuthorized.Should().BeFalse();
        deauthResult.Value.DeauthorizationReason.Should().Contain("llanta dañada");

        var auditLogs = await service.GetAuditLogsAsync(1, created.Value.Id);
        auditLogs.IsSuccess.Should().BeTrue();
        auditLogs.Value.Should().Contain(a => a.ActionType == "DESAUTORIZADA");
    }

    [Fact]
    public async Task ExcludeTripFromSettlement_UpdatesItemAndRecalculatesTotals()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createReq = new CreateSpecializedPartnerSettlementRequest(
            CompanyId: 1,
            PartnerId: 65,
            PartnerName: "Flotas del Bajío S.A.",
            PartnerRfc: "FDB110505KK8",
            TractorId: 401,
            TractorEconomicNumber: "T-401",
            PeriodStartUtc: DateTime.UtcNow.AddDays(-10),
            PeriodEndUtc: DateTime.UtcNow,
            TotalFreightRevenue: 22000m,
            FuelDeductionsAmount: 3000m,
            TollDeductionsAmount: 0m,
            MaintenanceDeductionsAmount: 0m,
            OtherExpensesAmount: 0m,
            Trips: new List<CreatePartnerTripItemRequest>
            {
                new(8001, "CP-8001", "León - Silao", DateTime.UtcNow.AddDays(-4), 50m, 10000m, 1000m, 200m, 800m),
                new(8002, "CP-8002", "Silao - Irapuato", DateTime.UtcNow.AddDays(-2), 60m, 12000m, 1200m, 300m, 1000m)
            }
        );

        var created = await service.CreatePartnerSettlementAsync(createReq, "Admin");
        var tripToExclude = created.Value.TripDetails!.First(t => t.TripAssignmentId == 8001);

        var excludeReq = new ExcludeTripFromSettlementRequest(
            TripItemId: tripToExclude.Id,
            ExcludedBy: "MesaDeControl",
            ExclusionReason: "Carta Porte en aclaración por merma de carga"
        );

        var excludeResult = await service.ExcludeTripFromSettlementAsync(excludeReq);

        excludeResult.IsSuccess.Should().BeTrue();
        excludeResult.Value.IsExcludedFromSettlement.Should().BeTrue();
        excludeResult.Value.ExclusionReason.Should().Contain("aclaración");

        var updatedSettlement = await service.GetPartnerSettlementByIdAsync(created.Value.Id);
        updatedSettlement.IsSuccess.Should().BeTrue();
        updatedSettlement.Value.TotalFreightRevenue.Should().Be(12000m);
        updatedSettlement.Value.ManagementFeeAmount.Should().Be(960m);
        updatedSettlement.Value.NetPayableAmount.Should().Be(8040m);
    }
}
