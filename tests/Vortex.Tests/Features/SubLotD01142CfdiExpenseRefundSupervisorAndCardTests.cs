using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01142CfdiExpenseRefundSupervisorAndCardTests
{
    private static (VortexDbContext db, TreasuryService service) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01142Treas_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtx.Setup(c => c.CurrentUser).Returns("auditor_tesoreria");

        var service = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx.Object,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        return (db, service);
    }

    [Fact]
    public async Task L734_CfdiExpenseReconciliation_ShouldEnforceVendorToleranceAndLinkLifecycle()
    {
        var (_, service) = CreateHarness();

        var emptySearch = await service.SearchCfdiExpenseReconciliationsLegacyAsync(
            new CfdiExpenseInvoiceSearchLegacyRequest(1, null, null, null, null, null, null, null));
        emptySearch.IsSuccess.Should().BeFalse();

        var missingVendor = await service.ReconcileCfdiWithExpensesLegacyAsync(
            new ReconcileCfdiWithExpensesLegacyRequest(
                1, "FAC-100", "UUID-100", 862, "XAXX010101000", "SIN PROVEEDOR", DateTime.UtcNow, 1000m, true, 5m,
                new List<ExpenseLiquidationLinkItemLegacyDto> { new("LIQ-1", "VJ-1", "Op Uno", "Caseta", 1000m) }, null, "user1"));
        missingVendor.IsSuccess.Should().BeFalse();
        missingVendor.Error.Should().Contain("falta proveedor");

        var exceedsNet = await service.ReconcileCfdiWithExpensesLegacyAsync(
            new ReconcileCfdiWithExpensesLegacyRequest(
                1, "FAC-101", "UUID-101", 25, "PRO010101AAA", "CASETAS NORTE", DateTime.UtcNow, 1000m, true, 5m,
                new List<ExpenseLiquidationLinkItemLegacyDto> { new("LIQ-2", "VJ-2", "Op Uno", "Caseta", 1050m) }, null, "user1"));
        exceedsNet.IsSuccess.Should().BeFalse();

        var exceedsTolerance = await service.ReconcileCfdiWithExpensesLegacyAsync(
            new ReconcileCfdiWithExpensesLegacyRequest(
                1, "FAC-101", "UUID-101", 25, "PRO010101AAA", "CASETAS NORTE", DateTime.UtcNow, 1000m, true, 2m,
                new List<ExpenseLiquidationLinkItemLegacyDto> { new("LIQ-2", "VJ-2", "Op Uno", "Caseta", 950m) }, null, "user1"));
        exceedsTolerance.IsSuccess.Should().BeFalse();

        var valid = await service.ReconcileCfdiWithExpensesLegacyAsync(
            new ReconcileCfdiWithExpensesLegacyRequest(
                1, "FAC-102", "uuid-102", 25, "pro010101aaa", "CASETAS NORTE", DateTime.UtcNow, 1000m, true, 5m,
                new List<ExpenseLiquidationLinkItemLegacyDto>
                {
                    new("LIQ-10", "VJ-10", "Juan Perez", "Caseta Palmillas", 590m),
                    new("LIQ-11", "VJ-10", "Juan Perez", "Caseta Queretaro", 400m)
                }, "cfdi_102.xml", "user1"));

        valid.IsSuccess.Should().BeTrue();
        valid.Value!.LinksSaved.Should().Be(2);
        valid.Value.VarianceAmount.Should().Be(10m);

        var dup = await service.ReconcileCfdiWithExpensesLegacyAsync(
            new ReconcileCfdiWithExpensesLegacyRequest(
                1, "FAC-102", "UUID-102", 25, "PRO010101AAA", "CASETAS NORTE", DateTime.UtcNow, 1000m, false, 0m,
                new List<ExpenseLiquidationLinkItemLegacyDto> { new("LIQ-10", "VJ-10", "Juan Perez", "Caseta", 590m) }, null, "user1"));
        dup.IsSuccess.Should().BeFalse();

        var found = await service.SearchCfdiExpenseReconciliationsLegacyAsync(
            new CfdiExpenseInvoiceSearchLegacyRequest(1, null, "UUID-102", null, null, null, null, null));
        found.IsSuccess.Should().BeTrue();
        found.Value.Should().HaveCount(2);

        var deleted = await service.DeleteCfdiExpenseReconciliationLegacyAsync(
            new DeleteCfdiExpenseReconciliationLegacyRequest(1, null, "UUID-102", true, "user1"));
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be(2);
    }

    [Fact]
    public async Task L737_CreditNotePayableApplication_ShouldEnforceClosedPeriodBalanceAndAging()
    {
        var (db, service) = CreateHarness();

        db.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = 1,
            FiscalYear = 2025,
            PeriodNumber = 1,
            StartDateUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2025, 1, 31, 23, 59, 59, DateTimeKind.Utc),
            Status = "CERRADO"
        });

        var nc = new VendorCreditNoteLegacyRecord
        {
            CompanyId = 1,
            SupplierId = 77,
            SupplierName = "REFACCIONES SA",
            Folio = "NC-770",
            TotalAmount = 3000m,
            Status = "Emitida"
        };
        db.VendorCreditNoteLegacyRecords.Add(nc);

        var invVigente = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 77,
            VendorRfc = "REF010101AAA",
            VendorLegalName = "REFACCIONES SA",
            Folio = "FP-100",
            Uuid = "UUID-FP-100",
            IssueDateUtc = DateTime.UtcNow.AddDays(-5),
            DueDateUtc = DateTime.UtcNow.AddDays(15),
            TotalAmount = 2000m,
            CurrentBalance = 2000m
        };
        var invVencida = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 77,
            VendorRfc = "REF010101AAA",
            VendorLegalName = "REFACCIONES SA",
            Folio = "FP-101",
            Uuid = "UUID-FP-101",
            IssueDateUtc = DateTime.UtcNow.AddDays(-40),
            DueDateUtc = DateTime.UtcNow.AddDays(-10),
            TotalAmount = 1500m,
            CurrentBalance = 1500m
        };
        db.VendorInvoices.AddRange(invVigente, invVencida);
        await db.SaveChangesAsync();

        var aging = await service.GetCreditNotePayableAgingSummaryLegacyAsync(1, nc.Id);
        aging.IsSuccess.Should().BeTrue();
        aging.Value!.VigentesCount.Should().Be(1);
        aging.Value.VencidasCount.Should().Be(1);
        aging.Value.CreditNoteRemainingBalance.Should().Be(3000m);

        var closedPeriod = await service.ApplyCreditNoteToPayableInvoiceLegacyAsync(
            new ApplyCreditNoteToPayableInvoiceRequest(1, nc.Id, nc.Folio, 77, nc.SupplierName, invVigente.Id, invVigente.Folio,
                new DateTime(2025, 1, 15, 12, 0, 0, DateTimeKind.Utc), 500m, null, null, "usr"));
        closedPeriod.IsSuccess.Should().BeFalse();
        closedPeriod.Error.Should().Contain("cerrado");

        var overpay = await service.ApplyCreditNoteToPayableInvoiceLegacyAsync(
            new ApplyCreditNoteToPayableInvoiceRequest(1, nc.Id, nc.Folio, 77, nc.SupplierName, invVigente.Id, invVigente.Folio,
                DateTime.UtcNow, 2500m, null, null, "usr"));
        overpay.IsSuccess.Should().BeFalse();
        overpay.Error.Should().Be("El pago es mayor al saldo");

        var applied = await service.ApplyCreditNoteToPayableInvoiceLegacyAsync(
            new ApplyCreditNoteToPayableInvoiceRequest(1, nc.Id, nc.Folio, 77, nc.SupplierName, invVencida.Id, invVencida.Folio,
                DateTime.UtcNow, 900m, "SPEI-NC-900", "Devolucion aprobada", "usr"));
        applied.IsSuccess.Should().BeTrue();
        applied.Value!.AgingBucket.Should().Be("VENCIDA");
        applied.Value.InvoiceBalanceAfter.Should().Be(600m);

        var rev = await service.DeleteCreditNotePayableApplicationLegacyAsync(
            new DeleteCreditNotePayableApplicationRequest(1, applied.Value.Id, DateTime.UtcNow, "usr"));
        rev.IsSuccess.Should().BeTrue();
        (await db.VendorInvoices.FindAsync(invVencida.Id))!.CurrentBalance.Should().Be(1500m);
    }

    [Fact]
    public async Task L738_SupervisorTractorsCell_ShouldListUniverseBlockDuplicatesAndRemove()
    {
        var (db, service) = CreateHarness();

        var u1 = new Unit(101, "T-101", "VIN101", "PLACA101", "KENWORTH", 2024, "TRACTOCAMION", 1);
        var u2 = new Unit(102, "T-102", "VIN102", "PLACA102", "KENWORTH", 2024, "TRACTOCAMION", 1);
        db.Units.AddRange(u1, u2);
        await db.SaveChangesAsync();

        var assigned = await service.AssignTractorToSupervisorCellLegacyAsync(
            new AssignSupervisorTractorCellRequest(1, 5, "Carlos Ruiz", "CEL-NORTE", u1.Id, u1.EconomicNumber, u1.Plate, "TRACTOCAMION", "admin"));
        assigned.IsSuccess.Should().BeTrue();

        var dup = await service.AssignTractorToSupervisorCellLegacyAsync(
            new AssignSupervisorTractorCellRequest(1, 5, "Carlos Ruiz", "CEL-NORTE", u1.Id, u1.EconomicNumber, u1.Plate, "TRACTOCAMION", "admin"));
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Be("Esta Unidad ya forma parte de este Supervisor.");

        var universe = await service.GetSupervisorUnassignedTractorsLegacyAsync(
            new SupervisorUnitsUniverseFilterRequest(1, 5, null, null, null));
        universe.IsSuccess.Should().BeTrue();
        universe.Value.Should().ContainSingle(u => u.EconomicNumber == "T-102");

        var removed = await service.RemoveTractorFromSupervisorCellLegacyAsync(
            new RemoveSupervisorTractorCellRequest(1, assigned.Value!.AssignmentId, "admin"));
        removed.IsSuccess.Should().BeTrue();

        var universeAfter = await service.GetSupervisorUnassignedTractorsLegacyAsync(
            new SupervisorUnitsUniverseFilterRequest(1, 5, null, null, null));
        universeAfter.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task L739_CorporateCreditCardStatement_ShouldRegisterReconcileAndUnmatch()
    {
        var (db, service) = CreateHarness();

        var card = new CorporateExpenseCard
        {
            CompanyId = 1,
            CardNumberMasked = "****-4821",
            BankOrVendorName = "BBVA CORPORATIVA",
            CreditLimitMxn = 50000m,
            CurrentBalanceMxn = 1000m,
            Status = "ACTIVA"
        };
        db.CorporateExpenseCards.Add(card);
        await db.SaveChangesAsync();

        var reg = await service.RegisterCorporateCardStatementLineLegacyAsync(
            new RegisterCorporateCardStatementLineRequest(1, card.Id, "2026-11", DateTime.UtcNow, "GASOLINERA DEL BAJIO", "AUTH-8821", 500m, "MXN", "admin"));
        reg.IsSuccess.Should().BeTrue();
        (await db.CorporateExpenseCards.FindAsync(card.Id))!.CurrentBalanceMxn.Should().Be(1500m);

        var withVariance = await service.ReconcileCorporateCardStatementLineLegacyAsync(
            new ReconcileCorporateCardStatementLineRequest(1, reg.Value!.Id, "GAS-01", 480m, "Propina en aclaracion", "admin"));
        withVariance.IsSuccess.Should().BeTrue();
        withVariance.Value!.ReconciliationStatus.Should().Be("ACLARACION");
        withVariance.Value.VarianceAmount.Should().Be(20m);

        var unmatched = await service.UnreconcileCorporateCardStatementLineLegacyAsync(1, reg.Value.Id, "admin");
        unmatched.IsSuccess.Should().BeTrue();
        unmatched.Value!.ReconciliationStatus.Should().Be("PENDIENTE");

        var exact = await service.ReconcileCorporateCardStatementLineLegacyAsync(
            new ReconcileCorporateCardStatementLineRequest(1, reg.Value.Id, "GAS-01", 500m, "Conciliado exacto", "admin"));
        exact.IsSuccess.Should().BeTrue();
        exact.Value!.ReconciliationStatus.Should().Be("CONCILIADO");
    }
}
