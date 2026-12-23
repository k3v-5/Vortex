using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01158TreasuryEmailsCostCentersAndIncomeTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01158Tr_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new TreasuryService(
            db, policyMock.Object, tenantMock.Object, new Mock<IPacTimbradoService>().Object,
            NullLogger<TreasuryService>.Instance,
            new Vortex.Application.Features.Treasury.Validators.CreateBankAccountValidator(),
            new Vortex.Application.Features.Treasury.Validators.CreateBankMovementValidator(),
            new Vortex.Application.Features.Treasury.Validators.ReconcileBankMovementValidator(),
            new Vortex.Application.Features.Treasury.Validators.CreatePaymentComplementValidator());
    }

    [Fact]
    public async Task L832_SettlementReceiptEmails_ShouldDispatchOnlyWithValidEmailAndGeneratedPdf()
    {
        await using var db = CreateDb();
        var svc = CreateTreasuryService(db);

        await svc.UpsertSettlementReceiptEmailLegacyAsync(new UpsertSettlementReceiptEmailLegacyRequest(
            1, 301, "LIQ-301", 10, 5, "Juan Perez", "juan@vortex.mx", DateTime.UtcNow, null, true, "admin"));
        await svc.UpsertSettlementReceiptEmailLegacyAsync(new UpsertSettlementReceiptEmailLegacyRequest(
            1, 302, "LIQ-302", 11, 5, "Sin Correo", null, DateTime.UtcNow, null, true, "admin"));

        var sent = await svc.SendSettlementReceiptsEmailLegacyAsync(
            new SendSettlementReceiptsEmailLegacyRequest(1, [301, 302], "admin"));
        sent.IsSuccess.Should().BeTrue();
        sent.Value.Should().Be(1);

        var sentQueue = await svc.ListSettlementReceiptEmailQueueLegacyAsync(1, emailSent: true);
        sentQueue.Value.Should().ContainSingle(x => x.SettlementId == 301 && x.PdfAttachmentName == "Recibo_Liquidacion_301.pdf");
    }

    [Fact]
    public async Task L834AndL835_CostCenterSpecsAndIncomeStatement_ShouldPartitionCategoriesAndComputeBudgetPerKm()
    {
        await using var db = CreateDb();
        var svc = CreateTreasuryService(db);

        await svc.UpsertCostCenterSpecificationLegacyAsync(new UpsertCostCenterSpecificationLegacyRequest(
            1, "BASE", 1, "Aguascalientes", "CC-AGS", 30.00m, true, "admin"));
        await svc.UpsertCostCenterSpecificationLegacyAsync(new UpsertCostCenterSpecificationLegacyRequest(
            1, "MADRINA", 1, "M020", "CC-AGS", 43.10m, true, "admin"));
        await svc.UpsertCostCenterSpecificationLegacyAsync(new UpsertCostCenterSpecificationLegacyRequest(
            1, "TRABAJADOR", 1, "HECTOR VALDIVIA", "CC-AGS", 30.55m, true, "admin"));

        var specs = await svc.QueryCostCenterSpecificationsLegacyAsync(1, "CC-AGS");
        specs.IsSuccess.Should().BeTrue();
        specs.Value!.BaseTotal.Should().Be(30.00m);
        specs.Value.CarrierRackTotal.Should().Be(43.10m);
        specs.Value.WorkerTotal.Should().Be(30.55m);

        await svc.UpsertIncomeStatementLineLegacyAsync(new UpsertIncomeStatementLineLegacyRequest(
            1, 1, 0, 2026, 11, 10, "4001", "Ingresos Operativos", "INGRESOS", "BALANCE GENERAL",
            250000m, 220000m, 10000m, "TOK-ING", "admin"));

        var stmt = await svc.QueryIncomeStatementReportLegacyAsync(1, 1, 2026, 11, compareAgainstBudget: true);
        stmt.IsSuccess.Should().BeTrue();
        stmt.Value!.ShowReportFormatSwitch.Should().BeTrue();
        stmt.Value.TotalVarianceAmount.Should().Be(30000m);
        stmt.Value.Lines[0].CostPerKm.Should().Be(25.0000m);
        stmt.Value.Lines[0].BudgetCostPerKm.Should().Be(22.0000m);
    }
}
