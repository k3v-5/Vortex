using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01159VendorComplianceAndCashFlowTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01159_GovCash_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L836_VendorCompliance_ShouldVerifyStatusAndFilterExpiringDocuments()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var expired = await service.UpsertVendorComplianceDocumentLegacyAsync(new UpsertVendorComplianceDocumentLegacyRequest(
            0, 1, 701, "Llantas Norte SA", "LNO010203ABC", "OPINION_32D", "32D-2026-01",
            "32d_llantas.pdf", "ABC123", DateTime.UtcNow.AddMonths(-6), DateTime.UtcNow.AddDays(-5), null, "AUDITOR"));
        expired.IsSuccess.Should().BeTrue();
        expired.Value!.IsExpired.Should().BeTrue();

        var valid = await service.UpsertVendorComplianceDocumentLegacyAsync(new UpsertVendorComplianceDocumentLegacyRequest(
            0, 1, 702, "Combustibles Bajío SA", "CBA050607XYZ", "CSF", "CSF-2026-99",
            "csf_bajio.pdf", "DEF456", DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(180), null, "AUDITOR"));
        valid.IsSuccess.Should().BeTrue();

        var verified = await service.VerifyVendorComplianceDocumentLegacyAsync(
            new VerifyVendorComplianceDocumentLegacyRequest(1, valid.Value!.Id, true, "Aprobado SAT vigente", "COMPLIANCE_ADMIN"));
        verified.IsSuccess.Should().BeTrue();
        verified.Value!.VerificationStatus.Should().Be("VALIDADO");

        var expiringOnly = await service.ListVendorComplianceDocumentsLegacyAsync(1, onlyExpiringOrExpired: true);
        expiringOnly.IsSuccess.Should().BeTrue();
        expiringOnly.Value.Should().ContainSingle(x => x.VendorId == 701);
    }

    [Fact]
    public async Task L841_WeeklyCashFlowForecast_ShouldComputeVarianceAndWeeklyNetTotals()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var inflow = await service.UpsertWeeklyCashFlowForecastLegacyAsync(new UpsertWeeklyCashFlowForecastLegacyRequest(
            0, 1, DateTime.UtcNow, 2026, 48, "INGRESO", "Cobranza Fletes", 120000m, 125000m, "ALTO", "CONFIRMADO", "Cobro cliente Nissan", "treasurer"));
        inflow.IsSuccess.Should().BeTrue();
        inflow.Value!.Variance.Should().Be(5000m);

        var outflow = await service.UpsertWeeklyCashFlowForecastLegacyAsync(new UpsertWeeklyCashFlowForecastLegacyRequest(
            0, 1, DateTime.UtcNow, 2026, 48, "EGRESO", "Diesel Flota", 50000m, 48000m, "ALTO", "PROYECTADO", "Consumo semanal diesel", "treasurer"));
        outflow.IsSuccess.Should().BeTrue();
        outflow.Value!.Variance.Should().Be(-2000m);

        var summary = await service.QueryWeeklyCashFlowForecastLegacyAsync(1, weekYear: 2026, weekNumber: 48);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalProjectedInflow.Should().Be(120000m);
        summary.Value.TotalProjectedOutflow.Should().Be(50000m);
        summary.Value.NetProjectedFlow.Should().Be(70000m);
        summary.Value.NetRealizedFlow.Should().Be(77000m);
        summary.Value.TotalVariance.Should().Be(7000m);
    }
}
