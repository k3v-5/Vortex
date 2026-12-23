using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features
{
    public class OperatorTripSettlementsPhase126Tests
    {
        private static (OperatorTripSettlementService service, VortexDbContext dbContext) CreateService(int activeCompanyId = 1)
        {
            var tenantMock = new Mock<ITenantContext>();
            tenantMock.Setup(t => t.CurrentCompanyId).Returns(activeCompanyId);
            tenantMock.Setup(t => t.CurrentUser).Returns("AUDITOR_LIQUIDACIONES");

            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase($"Phase126_Settlements_{Guid.NewGuid()}")
                .Options;

            var dbContext = new VortexDbContext(options, tenantMock.Object);

            var policyProviderMock = new Mock<ITenantPolicyProvider>();
            policyProviderMock
                .Setup(p => p.GetPolicy<IOperatorTripSettlementPolicy>(1))
                .Returns(new OperatorTripSettlementDefaultPolicy());
            policyProviderMock
                .Setup(p => p.GetPolicy<IOperatorTripSettlementPolicy>(2))
                .Returns(new OperatorTripSettlementStrictPolicy());

            var loggerMock = new Mock<ILogger<OperatorTripSettlementService>>();

            var service = new OperatorTripSettlementService(dbContext, policyProviderMock.Object, tenantMock.Object, loggerMock.Object);
            return (service, dbContext);
        }

        [Fact]
        public void Policy_Standard_CalculatesDriverSalary_StandardRatesAndBonuses()
        {
            var policy = new OperatorTripSettlementDefaultPolicy();

            policy.TenantCode.Should().Be("STANDARD");

            var (baseSalary, safetyBonus, crossBorderBonus) = policy.CalculateDriverSalary(
                loadedKm: 850m,
                emptyKm: 120m,
                baseFreightAmount: 32000m,
                isB1CrossBorder: true);

            baseSalary.Should().Be(1534.50m);
            safetyBonus.Should().Be(500.00m);
            crossBorderBonus.Should().Be(900.00m);
        }

        [Fact]
        public void Policy_Specialized_CalculatesDriverSalary_PremiumRatesAndBonuses()
        {
            var policy = new OperatorTripSettlementStrictPolicy();

            policy.TenantCode.Should().Be("SPECIALIZED");

            var (baseSalary, safetyBonus, crossBorderBonus) = policy.CalculateDriverSalary(
                loadedKm: 1100m,
                emptyKm: 80m,
                baseFreightAmount: 48000m,
                isB1CrossBorder: true);

            baseSalary.Should().Be(2418.00m);
            safetyBonus.Should().Be(1000.00m);
            crossBorderBonus.Should().Be(1600.00m);
        }

        [Fact]
        public void Policy_FuelExcessDeduction_Standard_Allows5PercentTolerance()
        {
            var policy = new OperatorTripSettlementDefaultPolicy();

            var withinTol = policy.CalculateFuelExcessDeduction(
                actualFuelLiters: 415m,
                standardFuelLiters: 400m,
                dieselPricePerLiter: 24.50m);

            withinTol.ExceededTolerance.Should().BeFalse();
            withinTol.DeductionAmount.Should().Be(0m);
            withinTol.VariancePercentage.Should().Be(3.75m);

            var exceeded = policy.CalculateFuelExcessDeduction(
                actualFuelLiters: 450m,
                standardFuelLiters: 400m,
                dieselPricePerLiter: 24.50m);

            exceeded.ExceededTolerance.Should().BeTrue();
            exceeded.DeductionAmount.Should().Be(735.00m);
            exceeded.VariancePercentage.Should().Be(12.50m);
        }

        [Fact]
        public void Policy_FuelExcessDeduction_Specialized_Allows2PercentTolerance_Strict()
        {
            var policy = new OperatorTripSettlementStrictPolicy();

            var withinTol = policy.CalculateFuelExcessDeduction(
                actualFuelLiters: 508m,
                standardFuelLiters: 500m,
                dieselPricePerLiter: 24.50m);

            withinTol.ExceededTolerance.Should().BeFalse();
            withinTol.DeductionAmount.Should().Be(0m);
            withinTol.VariancePercentage.Should().Be(1.60m);

            var exceeded = policy.CalculateFuelExcessDeduction(
                actualFuelLiters: 530m,
                standardFuelLiters: 500m,
                dieselPricePerLiter: 24.50m);

            exceeded.ExceededTolerance.Should().BeTrue();
            exceeded.DeductionAmount.Should().Be(490.00m);
            exceeded.VariancePercentage.Should().Be(6.00m);
        }

        [Fact]
        public void Policy_DocumentHoldAmount_StandardAndStrict_Differences()
        {
            var defaultPolicy = new OperatorTripSettlementDefaultPolicy();
            var strictPolicy = new OperatorTripSettlementStrictPolicy();

            defaultPolicy.CalculateDocumentHoldAmount("POD_ORIGINAL", 35000m).Should().Be(1500.00m);
            defaultPolicy.CalculateDocumentHoldAmount("CARTA_PORTE_COPIA", 60000m).Should().Be(1500.00m);

            strictPolicy.CalculateDocumentHoldAmount("POD_ORIGINAL", 20000m).Should().Be(3500.00m);
            strictPolicy.CalculateDocumentHoldAmount("POD_ORIGINAL", 50000m).Should().Be(7500.00m);
        }

        [Fact]
        public void Policy_ValidateSettlementAuthorization_Standard_AllowsIfNoNegativeWithoutToken()
        {
            var defaultPolicy = new OperatorTripSettlementDefaultPolicy();

            var normalSettlement = new OperatorTripSettlement
            {
                CompanyId = 1,
                Status = "BORRADOR",
                NetPayableAmount = 4500.00m
            };

            var (isValid1, err1) = defaultPolicy.ValidateSettlementAuthorization(normalSettlement, false, null);
            isValid1.Should().BeTrue();
            err1.Should().BeNull();

            var negativeSettlement = new OperatorTripSettlement
            {
                CompanyId = 1,
                Status = "BORRADOR",
                NetPayableAmount = -350.00m
            };

            var (isValid2, err2) = defaultPolicy.ValidateSettlementAuthorization(negativeSettlement, false, null);
            isValid2.Should().BeFalse();
            err2.Should().Contain("saldo negativo");

            var (isValid3, err3) = defaultPolicy.ValidateSettlementAuthorization(negativeSettlement, false, "TOKEN-MGR-OK-8841");
            isValid3.Should().BeTrue();
            err3.Should().BeNull();
        }

        [Fact]
        public void Policy_ValidateSettlementAuthorization_Specialized_EnforcesZeroPodRule()
        {
            var strictPolicy = new OperatorTripSettlementStrictPolicy();

            var settlementWithPodHold = new OperatorTripSettlement
            {
                CompanyId = 2,
                Status = "BORRADOR",
                NetPayableAmount = 8500.00m,
                HasDocumentHold = true,
                PendingDocumentHoldCount = 1
            };

            var (isValid1, err1) = strictPolicy.ValidateSettlementAuthorization(settlementWithPodHold, hasPendingPodHold: true, null);
            isValid1.Should().BeFalse();
            err1.Should().Contain("papelería pendiente");

            var cleanSettlement = new OperatorTripSettlement
            {
                CompanyId = 2,
                Status = "BORRADOR",
                NetPayableAmount = 8500.00m,
                HasDocumentHold = false,
                PendingDocumentHoldCount = 0
            };

            var (isValid2, err2) = strictPolicy.ValidateSettlementAuthorization(cleanSettlement, hasPendingPodHold: false, null);
            isValid2.Should().BeTrue();
            err2.Should().BeNull();
        }

        [Fact]
        public void Policy_DigitalStamp_GeneratesValidSignatures_ForBothTenants()
        {
            var defaultPolicy = new OperatorTripSettlementDefaultPolicy();
            var strictPolicy = new OperatorTripSettlementStrictPolicy();

            var settlementTcu = new OperatorTripSettlement
            {
                CompanyId = 1,
                SettlementFolio = "LIQ-202610-00101",
                NetPayableAmount = 5600.00m,
                Currency = "MXN"
            };

            var stampTcu = defaultPolicy.GenerateSettlementDigitalStamp(settlementTcu, "auditor_std");
            stampTcu.Should().NotBeNullOrWhiteSpace();
            stampTcu.Length.Should().Be(64);

            var settlementRlo = new OperatorTripSettlement
            {
                CompanyId = 2,
                SettlementFolio = "LIQ-202610-00202",
                OperatorId = 88,
                NetPayableAmount = 9400.00m,
                Currency = "MXN"
            };

            var stampRlo = strictPolicy.GenerateSettlementDigitalStamp(settlementRlo, "auditor_spec");
            stampRlo.Should().NotBeNullOrWhiteSpace();
            stampRlo.Length.Should().Be(64);
        }
    }
}
