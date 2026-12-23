using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave26LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave26Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task Missing7BrwAndWave26BillingPricingAssignmentAndGovernance_ShouldPersistCleanly()
    {
        await using var ctx = CreateDbContext();

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        (await invSvc.SaveCxpMassPostingOrVendorMatchingWave26Async(
            new InvoiceCxpMassPostingMatchingWave26Request(CompanyOne, "CONTABILIZAR_CXP_MASIVO", "CXP-MAS-26", 18500m, "UUID-26")))
            .IsSuccess.Should().BeTrue();
        (await invSvc.SaveCxpMassPostingOrVendorMatchingWave26Async(
            new InvoiceCxpMassPostingMatchingWave26Request(CompanyOne, "PROCESAR_FACTURAS_PROVEEDOR", "FPRV-26", 9400m)))
            .IsSuccess.Should().BeTrue();

        var prcSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        (await prcSvc.SavePricingQuotesOrTariffCatalogWave26Async(
            new CommercialPricingQuotesTariffsWave26Request(CompanyOne, "PRICING_TARIFA_KM", "TAR-26", 24.50m)))
            .IsSuccess.Should().BeTrue();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.SaveVinsRoutesFuelOrDeliveryLinksWave26Async(
            new AssignmentVinsRoutesFuelDeliveryWave26Request(CompanyOne, "LIGAR_VINES_MADRINA", "VIN-26", 1)))
            .IsSuccess.Should().BeTrue();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.SaveSatMetadataClaimsOrAuditLogsWave26Async(
            new GovernanceSatMetadataClaimsAuditWave26Request(CompanyOne, "METADATOS_SAT", "SAT-26", "Comprobantes SAT")))
            .IsSuccess.Should().BeTrue();

        new InvoiceCxpMassPostingMatchingWave26RequestValidator()
            .Validate(new InvoiceCxpMassPostingMatchingWave26Request(CompanyOne, "CXP", "", 10m)).IsValid.Should().BeFalse();
        new CommercialPricingQuotesTariffsWave26RequestValidator()
            .Validate(new CommercialPricingQuotesTariffsWave26Request(CompanyOne, "QUOTE", "Q1", -5m)).IsValid.Should().BeFalse();
    }
}
