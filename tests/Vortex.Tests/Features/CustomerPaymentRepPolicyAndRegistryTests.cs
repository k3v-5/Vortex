using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class CustomerPaymentRepPolicyAndRegistryTests : CustomerPaymentRepTestBase
{
    [Fact]
    public void StandardPolicy_ValidatesDepositIntegrity_WithinCentTolerance()
    {
        var isValid = StandardPolicy.ValidateDepositIntegrity(100000m, 500m, 200m, 300m, 101000.50m);
        isValid.Should().BeTrue();

        StandardPolicy.AllowCancelWhenStamped.Should().BeFalse();
        StandardPolicy.RequiresStrictSpeiTracking.Should().BeFalse();
        StandardPolicy.MaximumDaysToStampRep.Should().Be(10);
    }

    [Fact]
    public void SpecializedPolicy_EnforcesStrictSpeiTracking_AndNarrowTolerance()
    {
        var isValid = SpecializedPolicy.ValidateDepositIntegrity(50000m, 100m, 50m, 0m, 50150.02m);
        isValid.Should().BeTrue();

        var isInvalidTolerance = SpecializedPolicy.ValidateDepositIntegrity(50000m, 100m, 50m, 0m, 50150.20m);
        isInvalidTolerance.Should().BeFalse();

        SpecializedPolicy.RequiresStrictSpeiTracking.Should().BeTrue();
        SpecializedPolicy.MaximumDaysToStampRep.Should().Be(3);
    }

    [Fact]
    public void Policy_CalculatesProportionalTaxes_ForFreightServices()
    {
        var (baseIva16, impIva16, retIva4) = StandardPolicy.CalculateProportionalTaxes(11200m);

        baseIva16.Should().Be(10000m);
        impIva16.Should().Be(1600m);
        retIva4.Should().Be(400m);
    }

    [Fact]
    public void Policy_CanApplyPayment_PreventsOverapplyingDeposit()
    {
        var canApply = StandardPolicy.CanApplyPayment(50000m, 45000m);
        canApply.Should().BeTrue();

        var cannotApply = StandardPolicy.CanApplyPayment(50000m, 55000m);
        cannotApply.Should().BeFalse();
    }

    [Fact]
    public void DynamicLookupService_RegistersAllPhase110Lookups()
    {
        var executorMock = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(executorMock.Object);

        var lookupsToVerify = new[]
        {
            "pick-beneficiario-depositos",
            "pick-beneficiario-depositos-directos",
            "pick-complemento-pagos",
            "pick-deposito-cliente-saldo",
            "pick-deposito-terceros-convenio",
            "pick-depositos-a-bitacora",
            "pick-detalle-pagos-factura",
            "pick-forma-pago-sat",
            "pick-metodo-pago-sat",
            "pick-metodos-pago-abc"
        };

        var available = lookupService.GetAvailableLookupKeys();
        foreach (var key in lookupsToVerify)
        {
            available.Should().Contain(key, $"Lookup {key} must be registered in DynamicLookupService");
        }
    }

    [Fact]
    public async Task DynamicBrowserService_RegistersAllPhase110Browsers()
    {
        var executorMock = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(executorMock.Object);

        var browsersToVerify = new[]
        {
            "brw-aplicaciones-pago",
            "brw-depositos-clientes",
            "brw-complementos-pago-rep"
        };

        foreach (var key in browsersToVerify)
        {
            var res = await browserService.GetMetadataAsync(key);
            res.IsSuccess.Should().BeTrue($"Browser {key} must be registered in DynamicBrowserService");
            res.Value!.Columns.Should().NotBeEmpty();
        }
    }
}
