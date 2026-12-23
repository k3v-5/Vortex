using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01117WarehouseAndTrafficTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Transportes Vortex Norte SA", "Vortex Norte", "TVN010101AAA", "TVN"),
            new Company(CompanyTwo, "Transportes Vortex Sur SA", "Vortex Sur", "TVS020202BBB", "TVS"));
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task AlertaEmpresa_ShouldForceSignOutOnlyWhenTitleIsBloqueado()
    {
        using var db = CreateDb(nameof(AlertaEmpresa_ShouldForceSignOutOnlyWhenTitleIsBloqueado));
        db.TripOperationalAlerts.AddRange(
            new TripOperationalAlert
            {
                CompanyId = CompanyOne,
                AlertCode = "BLOQUEADO",
                TripFolio = "V-100",
                UnitCode = "TR-01",
                AlertCategory = "BLOQUEADO",
                AlertSeverity = "CRITICA",
                Description = "Saldo vencido requiere cierre de sesion.",
                IsResolved = false
            },
            new TripOperationalAlert
            {
                CompanyId = CompanyTwo,
                AlertCode = "DELAY",
                TripFolio = "V-200",
                UnitCode = "TR-99",
                AlertCategory = "RETRASO_VENTANA_CITA",
                AlertSeverity = "ALTA",
                Description = "Retraso menor en ruta.",
                IsResolved = false
            });
        await db.SaveChangesAsync();

        var service = new TrafficControlAndTripTrackingService(
            db, Mock.Of<ITenantPolicyProvider>(), NullLogger<TrafficControlAndTripTrackingService>.Instance);

        var blockedRes = await service.EvaluateCompanyAlertBannerLegacyAsync(
            new EvaluateCompanyAlertBannerLegacyRequest(CompanyOne, null, null));
        blockedRes.IsSuccess.Should().BeTrue();
        blockedRes.Value.Title.Should().Be("BLOQUEADO");
        blockedRes.Value.IsCompanyBlocked.Should().BeTrue();
        blockedRes.Value.ShowContinueAction.Should().BeFalse();
        blockedRes.Value.ShowSignOutAction.Should().BeTrue();
        blockedRes.Value.ForceSessionSignOut.Should().BeTrue();
        blockedRes.Value.ActiveAlerts.Should().ContainSingle(a => a.AlertCode == "BLOQUEADO");

        var warnRes = await service.EvaluateCompanyAlertBannerLegacyAsync(
            new EvaluateCompanyAlertBannerLegacyRequest(CompanyTwo, null, null));
        warnRes.IsSuccess.Should().BeTrue();
        warnRes.Value.Title.Should().Be("ALERTA EMPRESA");
        warnRes.Value.IsCompanyBlocked.Should().BeFalse();
        warnRes.Value.ShowContinueAction.Should().BeTrue();
        warnRes.Value.ShowSignOutAction.Should().BeFalse();
        warnRes.Value.ForceSessionSignOut.Should().BeFalse();
    }

    [Fact]
    public async Task AlmacenesCiclicosAndDetalle_ShouldManageCountLifecycleColorsAndStockClose()
    {
        using var db = CreateDb(nameof(AlmacenesCiclicosAndDetalle_ShouldManageCountLifecycleColorsAndStockClose));
        db.WarehouseStores.Add(new WarehouseStore
        {
            Id = 10,
            CompanyId = CompanyOne,
            Code = "ALM-MTY",
            Name = "Almacen Central"
        });
        db.WarehouseStockItems.AddRange(
            new WarehouseStockItem
            {
                Id = 101,
                CompanyId = CompanyOne,
                WarehouseStoreId = 10,
                ProductId = 501,
                ProductCode = "FIL-01",
                Description = "Filtro Diesel",
                ProductCategory = "FILTROS",
                BinLocation = "A-01",
                CurrentPhysicalStock = 10m,
                ReservedStock = 2m,
                AvailableStock = 8m,
                AverageUnitCost = 250m,
                TotalInventoryValue = 2500m
            },
            new WarehouseStockItem
            {
                Id = 102,
                CompanyId = CompanyOne,
                WarehouseStoreId = 10,
                ProductId = 502,
                ProductCode = "ACE-02",
                Description = "Aceite Sintetico",
                ProductCategory = "LUBRICANTES",
                BinLocation = "B-02",
                CurrentPhysicalStock = 5m,
                ReservedStock = 0m,
                AvailableStock = 5m,
                AverageUnitCost = 100m,
                TotalInventoryValue = 500m
            },
            new WarehouseStockItem
            {
                Id = 103,
                CompanyId = CompanyOne,
                WarehouseStoreId = 10,
                ProductId = 503,
                ProductCode = "BAL-03",
                Description = "Balatas Delanteras",
                ProductCategory = "FRENOS",
                BinLocation = "C-03",
                CurrentPhysicalStock = 4m,
                ReservedStock = 0m,
                AvailableStock = 4m,
                AverageUnitCost = 400m,
                TotalInventoryValue = 1600m
            });
        var audit = new WarehouseCyclicAudit
        {
            CompanyId = CompanyOne,
            AuditFolio = "CIC-2026-001",
            WarehouseId = 10,
            WarehouseCode = "ALM-MTY",
            AuditorEmployeeId = 1,
            AuditorEmployeeName = "Auditor Uno",
            Status = WarehouseCyclicAuditStatus.DraftScheduled
        };
        db.WarehouseCyclicAudits.Add(audit);
        await db.SaveChangesAsync();

        var service = new WarehouseInventoryService(db, Mock.Of<ITenantPolicyProvider>());

        var sessions = await service.GetCyclicAuditSessionsLegacyAsync(CompanyOne);
        sessions.IsSuccess.Should().BeTrue();
        sessions.Value.Should().ContainSingle(s => s.Id == audit.Id && s.StatusText == "GENERADO" && s.CanStartCount);

        var startRes = await service.StartCyclicAuditCountLegacyAsync(
            new StartCyclicAuditCountLegacyRequest(CompanyOne, audit.Id, "almacenista"));
        startRes.IsSuccess.Should().BeTrue();
        startRes.Value.Should().Be("¡Conteo Iniciado!");

        var detailRes = await service.GetCyclicAuditDetailLegacyAsync(CompanyOne, audit.Id);
        detailRes.IsSuccess.Should().BeTrue();
        detailRes.Value.Lines.Should().HaveCount(3);
        var line1 = detailRes.Value.Lines.First(l => l.ProductCode == "FIL-01");
        var line2 = detailRes.Value.Lines.First(l => l.ProductCode == "ACE-02");
        var line3 = detailRes.Value.Lines.First(l => l.ProductCode == "BAL-03");

        var singleRes = await service.UpdateCyclicAuditSingleLineLegacyAsync(
            new UpdateCyclicAuditSingleLineLegacyRequest(CompanyOne, audit.Id, line1.Id, 8m, "almacenista"));
        singleRes.IsSuccess.Should().BeTrue();
        singleRes.Value.Difference.Should().Be(-2m);
        singleRes.Value.DifferenceColorIndicator.Should().Be("TOMATO");

        var bulkRes = await service.BulkImportCyclicAuditCountsLegacyAsync(new BulkImportCyclicAuditCountsLegacyRequest(
            CompanyOne,
            audit.Id,
            new[]
            {
                new BulkImportCyclicAuditCountRowDto(line2.Id, line2.ProductId, 7m, 7m, 0m),
                new BulkImportCyclicAuditCountRowDto(line3.Id, line3.ProductId, 4m, 4m, 4m)
            },
            "almacenista"));
        bulkRes.IsSuccess.Should().BeTrue();
        bulkRes.Value.Lines.First(l => l.ProductCode == "ACE-02").DifferenceColorIndicator.Should().Be("GREEN");
        bulkRes.Value.Lines.First(l => l.ProductCode == "BAL-03").DifferenceColorIndicator.Should().Be("NONE");

        var diffOnly = await service.GetCyclicAuditDetailLegacyAsync(CompanyOne, audit.Id, onlyPending: false, onlyDifferences: true);
        diffOnly.Value.Lines.Should().HaveCount(2);

        var cardsAll = await service.GenerateCyclicAuditProductCardsPdfLegacyAsync(CompanyOne, audit.Id);
        cardsAll.Value.Should().HaveCount(3);
        var cardsOne = await service.GenerateCyclicAuditProductCardsPdfLegacyAsync(CompanyOne, audit.Id, new[] { line1.Id });
        cardsOne.Value.Should().ContainSingle(c => c.ProductCode == "FIL-01");

        var openExportErr = await service.ExportCyclicAuditLinesLegacyAsync(CompanyOne, audit.Id, false, isClosingReport: true);
        openExportErr.IsSuccess.Should().BeFalse();

        var closeRes = await service.CloseCyclicAuditLegacyAsync(
            new CloseCyclicAuditLegacyRequest(CompanyOne, audit.Id, "Cierre OK", "supervisor"));
        closeRes.IsSuccess.Should().BeTrue();
        closeRes.Value.Should().Be("Inventario Generado!");

        var closedDetail = await service.GetCyclicAuditDetailLegacyAsync(CompanyOne, audit.Id);
        closedDetail.Value.StatusText.Should().Be("CERRADO");
        closedDetail.Value.CanEditCounts.Should().BeFalse();
        closedDetail.Value.CanCloseAudit.Should().BeFalse();
        closedDetail.Value.CanExportClosingExcel.Should().BeTrue();

        var stock1 = await db.WarehouseStockItems.FirstAsync(s => s.Id == 101);
        stock1.CurrentPhysicalStock.Should().Be(8m);
        stock1.AvailableStock.Should().Be(6m);
        stock1.TotalInventoryValue.Should().Be(2000m);

        var editLocked = await service.UpdateCyclicAuditSingleLineLegacyAsync(
            new UpdateCyclicAuditSingleLineLegacyRequest(CompanyOne, audit.Id, line1.Id, 9m, "almacenista"));
        editLocked.IsSuccess.Should().BeFalse();
        editLocked.ErrorCode.Should().Be("CONFLICT");

        var closingExport = await service.ExportCyclicAuditLinesLegacyAsync(CompanyOne, audit.Id, false, isClosingReport: true);
        closingExport.IsSuccess.Should().BeTrue();
        closingExport.Value.Should().HaveCount(3);
    }

    [Fact]
    public async Task AnticiposComplementosAutoriza_ShouldEnforceOriginAndLiquidationDepositGuards()
    {
        using var db = CreateDb(nameof(AnticiposComplementosAutoriza_ShouldEnforceOriginAndLiquidationDepositGuards));
        var gcPending = new TrafficExpenseAuthorizationRecord
        {
            CompanyId = CompanyOne,
            OriginCode = "GC",
            ItemNumber = 1,
            OperatorId = 50,
            OperatorName = "Carlos Diaz",
            Amount = 1200m,
            VoucherCode = "V-GC1",
            ConceptName = "MANIOBRAS",
            TripBitacoraFolio = "BIT-900",
            UnitCode = "TR-10",
            CoordinatorName = "COORD NORTE",
            Status = "PENDIENTE",
            CreatedBy = "trafico1"
        };
        var atLocked = new TrafficExpenseAuthorizationRecord
        {
            CompanyId = CompanyOne,
            OriginCode = "AT",
            ItemNumber = 2,
            OperatorId = 50,
            OperatorName = "Carlos Diaz",
            Amount = 800m,
            VoucherCode = "V-AT1",
            ConceptName = "ANTICIPO CASETAS",
            TripBitacoraFolio = "BIT-900",
            UnitCode = "TR-10",
            CoordinatorName = "COORD NORTE",
            Status = "PENDIENTE",
            SettlementReceiptId = 77,
            CreatedBy = "trafico1"
        };
        var aaPending = new TrafficExpenseAuthorizationRecord
        {
            CompanyId = CompanyOne,
            OriginCode = "AA",
            ItemNumber = 3,
            OperatorId = 51,
            OperatorName = "Raul Solis",
            Amount = 500m,
            VoucherCode = "V-AA1",
            ConceptName = "COMPLEMENTO ALIMENTOS",
            TripBitacoraFolio = "BIT-901",
            UnitCode = "TR-11",
            CoordinatorName = "COORD SUR",
            Status = "PENDIENTE",
            CreatedBy = "trafico2"
        };
        db.TrafficExpenseAuthorizationRecords.AddRange(gcPending, atLocked, aaPending);
        await db.SaveChangesAsync();

        var service = new TripAdvanceService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);

        var filtered = await service.GetTrafficExpensesForAuthorizationLegacyAsync(
            new TrafficExpenseAuthorizationFilterLegacyDto(CompanyOne, "BIT-900", null, null, null, "PENDIENTE", null));
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value.Should().HaveCount(2);
        filtered.Value.Should().OnlyContain(r => r.CanEditCritical);

        var authRes = await service.AuthorizeTrafficExpensesLegacyAsync(new AuthorizeOrCancelTrafficExpensesLegacyRequest(
            CompanyOne,
            new[]
            {
                new TrafficExpenseAuthorizationSelectionItemDto(gcPending.Id, "GC", true),
                new TrafficExpenseAuthorizationSelectionItemDto(atLocked.Id, "AT", true),
                new TrafficExpenseAuthorizationSelectionItemDto(aaPending.Id, "AA", false)
            },
            "gerente_trafico"));

        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.ProcessedCount.Should().Be(2);
        authRes.Value.Message.Should().Be("Se Autorizaron <b>2</b>");

        var gcReload = await db.TrafficExpenseAuthorizationRecords.FindAsync(gcPending.Id);
        gcReload!.Status.Should().Be("AUTORIZADO");
        gcReload.IsCritical.Should().BeTrue();
        gcReload.AuthorizedBy.Should().Be("gerente_trafico");

        var atReload = await db.TrafficExpenseAuthorizationRecords.FindAsync(atLocked.Id);
        atReload!.Status.Should().Be("PENDIENTE");

        gcReload.DepositId = 99;
        await db.SaveChangesAsync();

        var cancelRes = await service.CancelTrafficExpensesAuthorizationLegacyAsync(new AuthorizeOrCancelTrafficExpensesLegacyRequest(
            CompanyOne,
            new[]
            {
                new TrafficExpenseAuthorizationSelectionItemDto(gcPending.Id, "GC", false),
                new TrafficExpenseAuthorizationSelectionItemDto(aaPending.Id, "AA", false)
            },
            "gerente_trafico"));

        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.ProcessedCount.Should().Be(1);
        cancelRes.Value.Message.Should().Be("Se Cancelaron <b>1</b>");

        var aaReload = await db.TrafficExpenseAuthorizationRecords.FindAsync(aaPending.Id);
        aaReload!.Status.Should().Be("PENDIENTE");
        aaReload.AuthorizedBy.Should().BeNull();
        aaReload.IsCritical.Should().BeFalse();

        var emptyAuth = await service.AuthorizeTrafficExpensesLegacyAsync(new AuthorizeOrCancelTrafficExpensesLegacyRequest(
            CompanyOne,
            new[] { new TrafficExpenseAuthorizationSelectionItemDto(atLocked.Id, "AT", false) },
            "gerente_trafico"));
        emptyAuth.Value.ProcessedCount.Should().Be(0);
        emptyAuth.Value.Message.Should().Be("No se Autorizó ningún Gasto");
    }
}
