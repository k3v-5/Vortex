using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Vortex.Tests.Features;

public class FiscalAuditReconciliationAndPolicyTests : FiscalAuditTestBase
{
    private readonly DefaultFiscalAuditPolicy _defaultPolicy = new();
    private readonly StrictProfileFiscalAuditPolicy _specializedPolicy = new();

    [Fact]
    public async Task RunReconciliation_WithMatchingInvoices_ShouldMarkConciliadoOk()
    {
        var (context, service, _) = CreateTestEnvironment(1);
        var uuid = Guid.NewGuid().ToString();

        context.SatMetadataRecords.Add(new SatMetadataRecord
        {
            CompanyId = 1,
            Uuid = uuid,
            IssuerRfc = "CPE010515XX1",
            IssuerName = "COMBUTEC SA DE CV",
            ReceiverRfc = "VTX901201XX1",
            IssueDateUtc = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 45000.00m,
            VoucherType = "I",
            SatStatus = "VIGENTE"
        });

        context.VendorInvoices.Add(new VendorInvoice
        {
            CompanyId = 1,
            Uuid = uuid,
            VendorRfc = "CPE010515XX1",
            VendorLegalName = "COMBUTEC SA DE CV",
            IssueDateUtc = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 45000.00m,
            Status = "VIGENTE"
        });

        await context.SaveChangesAsync();

        var result = await service.ProcessReconciliationAsync(new RunFiscalReconciliationCommand(1, 2026, 10, "RECIBIDOS", "AUDITOR"));

        result.IsSuccess.Should().BeTrue();
        var recon = result.Value;
        recon.MatchedRecordsCount.Should().Be(1);
        recon.DiscrepanciesCount.Should().Be(0);
        recon.CriticalRiskCount.Should().Be(0);
        recon.OverallRiskLevel.Should().Be("BAJO");
        recon.Items.Should().ContainSingle();
        recon.Items[0].DiscrepancyType.Should().Be("CONCILIADO_OK");
        recon.Items[0].RiskLevel.Should().Be("BAJO");
    }

    [Fact]
    public async Task RunReconciliation_WithCancelledInSatActiveInErp_ShouldMarkCriticalRisk()
    {
        var (context, service, _) = CreateTestEnvironment(1);
        var uuid = Guid.NewGuid().ToString();

        context.SatMetadataRecords.Add(new SatMetadataRecord
        {
            CompanyId = 1,
            Uuid = uuid,
            IssuerRfc = "REF120405YY2",
            IssuerName = "REFACCIONES DIESEL MONTERREY",
            ReceiverRfc = "VTX901201XX1",
            IssueDateUtc = new DateTime(2026, 10, 6, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 18500.00m,
            VoucherType = "I",
            SatStatus = "CANCELADO",
            CancellationDateUtc = DateTime.UtcNow.AddDays(-2)
        });

        context.VendorInvoices.Add(new VendorInvoice
        {
            CompanyId = 1,
            Uuid = uuid,
            VendorRfc = "REF120405YY2",
            VendorLegalName = "REFACCIONES DIESEL MONTERREY",
            IssueDateUtc = new DateTime(2026, 10, 6, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 18500.00m,
            Status = "VIGENTE"
        });

        await context.SaveChangesAsync();

        var result = await service.ProcessReconciliationAsync(new RunFiscalReconciliationCommand(1, 2026, 10, "RECIBIDOS", "AUDITOR"));

        result.IsSuccess.Should().BeTrue();
        var recon = result.Value;
        recon.CriticalRiskCount.Should().Be(1);
        recon.OverallRiskLevel.Should().Be("CRITICO");
        recon.Items.Should().ContainSingle(i => i.DiscrepancyType == "CANCELADO_SAT_ACTIVO_ERP");
        recon.Items[0].RiskLevel.Should().Be("CRITICO");
        recon.Items[0].RemediationRecommendation.Should().Contain("CANCELADO EN EL SAT");
    }

    [Fact]
    public async Task RunReconciliation_WithBlacklistEfosDefinitive_ShouldMarkCriticalRisk()
    {
        var (context, service, _) = CreateTestEnvironment(1);
        var uuid = Guid.NewGuid().ToString();
        var efosRfc = "MCO1508209F2";

        context.SatBlacklistRecords.Add(new SatBlacklistRecord
        {
            Rfc = efosRfc,
            LegalName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            ListType = "ART_69B_EFOS",
            TaxpayerSituation = "DEFINITIVO",
            DofPublicationDateUtc = DateTime.UtcNow.AddMonths(-6),
            IsActiveRisk = true
        });

        context.SatMetadataRecords.Add(new SatMetadataRecord
        {
            CompanyId = 1,
            Uuid = uuid,
            IssuerRfc = efosRfc,
            IssuerName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            ReceiverRfc = "VTX901201XX1",
            IssueDateUtc = new DateTime(2026, 10, 10, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 35000.00m,
            VoucherType = "I",
            SatStatus = "VIGENTE"
        });

        context.VendorInvoices.Add(new VendorInvoice
        {
            CompanyId = 1,
            Uuid = uuid,
            VendorRfc = efosRfc,
            VendorLegalName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            IssueDateUtc = new DateTime(2026, 10, 10, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 35000.00m,
            Status = "VIGENTE"
        });

        await context.SaveChangesAsync();

        var result = await service.ProcessReconciliationAsync(new RunFiscalReconciliationCommand(1, 2026, 10, "RECIBIDOS", "AUDITOR"));

        result.IsSuccess.Should().BeTrue();
        var recon = result.Value;
        recon.CriticalRiskCount.Should().Be(1);
        recon.Items.Should().ContainSingle(i => i.DiscrepancyType == "EMISOR_LISTA_NEGRA_69B");
        recon.Items[0].RiskLevel.Should().Be("CRITICO");
        recon.Items[0].BlacklistSituation.Should().Be("DEFINITIVO");
    }

    [Fact]
    public void Policy_DefaultPolicy_PresumedEfos_ShouldNotBlockAndSetRiskAlto()
    {
        var blacklist = new SatBlacklistRecord
        {
            Rfc = "CON1704128A3",
            LegalName = "CONSULTORIA SIMULADA",
            ListType = "ART_69B_EFOS",
            TaxpayerSituation = "PRESUNTO",
            IsActiveRisk = true
        };

        var eval = _defaultPolicy.EvaluateDiscrepancy(1000m, 1000m, "VIGENTE", "VIGENTE", blacklist);
        var vendorRisk = _defaultPolicy.EvaluateVendorRisk("CON1704128A3", blacklist, 0, 0);

        eval.RiskLevel.Should().Be("ALTO");
        eval.Recommendation.Should().Contain("estatus PRESUNTO");
        vendorRisk.IsBlocked.Should().BeFalse();
        vendorRisk.RiskLevel.Should().Be("ALTO");
    }

    [Fact]
    public void Policy_SpecializedPolicy_PresumedEfos_ShouldBlockImmediatelyAndSetRiskCritico()
    {
        var blacklist = new SatBlacklistRecord
        {
            Rfc = "CON1704128A3",
            LegalName = "CONSULTORIA SIMULADA",
            ListType = "ART_69B_EFOS",
            TaxpayerSituation = "PRESUNTO",
            IsActiveRisk = true
        };

        var eval = _specializedPolicy.EvaluateDiscrepancy(1000m, 1000m, "VIGENTE", "VIGENTE", blacklist);
        var vendorRisk = _specializedPolicy.EvaluateVendorRisk("CON1704128A3", blacklist, 0, 0);

        eval.RiskLevel.Should().Be("CRITICO");
        eval.Recommendation.Should().Contain("BLOQUEO PREVENTIVO");
        vendorRisk.IsBlocked.Should().BeTrue();
        vendorRisk.RiskLevel.Should().Be("CRITICO");
        vendorRisk.BlockingReason.Should().Contain("BLOQUEO PREVENTIVO INMEDIATO");
    }

    [Fact]
    public void Policy_CentTolerance_DefaultPolicyAllowsUpToTenCents()
    {
        var eval = _defaultPolicy.EvaluateDiscrepancy(1000.05m, 1000.00m, "VIGENTE", "VIGENTE", null);
        eval.DiscrepancyType.Should().Be("CONCILIADO_OK");
        eval.RiskLevel.Should().Be("BAJO");
    }

    [Fact]
    public void Policy_CentTolerance_SpecializedPolicyHasZeroTolerance()
    {
        var eval = _specializedPolicy.EvaluateDiscrepancy(1000.05m, 1000.00m, "VIGENTE", "VIGENTE", null);
        eval.DiscrepancyType.Should().Be("DIFERENCIA_IMPORTE");
        eval.RiskLevel.Should().Be("ALTO");
    }

    [Fact]
    public async Task AuditVendorRisk_WithCancelledSatInvoices_SpecializedPolicy_ShouldBlockVendor()
    {
        var (context, service, _) = CreateTestEnvironment(2);
        var vendorRfc = "CAN900101AA1";

        context.SatMetadataRecords.Add(new SatMetadataRecord
        {
            CompanyId = 2,
            Uuid = "CANC-1111-2222-3333-444455556666",
            IssuerRfc = vendorRfc,
            IssuerName = "PROVEEDOR CON CFDI CANCELADO",
            ReceiverRfc = "RAI901201XX2",
            TotalAmount = 50000m,
            SatStatus = "CANCELADO"
        });

        context.VendorInvoices.Add(new VendorInvoice
        {
            CompanyId = 2,
            Uuid = "CANC-1111-2222-3333-444455556666",
            VendorRfc = vendorRfc,
            VendorLegalName = "PROVEEDOR CON CFDI CANCELADO",
            TotalAmount = 50000m,
            Status = "VIGENTE"
        });

        await context.SaveChangesAsync();

        var result = await service.AuditVendorRiskAsync(new AuditVendorRequestDto(2, vendorRfc, "PROVEEDOR CON CFDI CANCELADO", "OFICIAL_CUMPLIMIENTO"));

        result.IsSuccess.Should().BeTrue();
        var audit = result.Value;
        audit.IsBlocked.Should().BeTrue();
        audit.RiskLevel.Should().Be("CRITICO");
        audit.ActiveSatCancelledInvoices.Should().Be(1);
        audit.FiscalExposureAmount.Should().Be(50000m);
        audit.BlockingReason.Should().Contain("BLOQUEO OPERATIVO");

        const int specializedTenantId = 2;
        var log = await context.FiscalRiskAuditLogs.FirstOrDefaultAsync(l => l.CompanyId == specializedTenantId && l.TaxId == vendorRfc);
        log.Should().NotBeNull();
        log!.IsBlockedForOperations.Should().BeTrue();
    }

    [Fact]
    public async Task AuditVendorRisk_WithCleanVendor_ShouldNotBlock()
    {
        var (_, service, _) = CreateTestEnvironment(1);

        var result = await service.AuditVendorRiskAsync(new AuditVendorRequestDto(1, "CLE991231ZZ9", "PROVEEDOR LIMPIO SA", "AUDITOR"));

        result.IsSuccess.Should().BeTrue();
        var audit = result.Value;
        audit.IsBlocked.Should().BeFalse();
        audit.RiskLevel.Should().Be("BAJO");
        audit.ActiveSatCancelledInvoices.Should().Be(0);
        audit.FiscalExposureAmount.Should().Be(0m);
    }
}
