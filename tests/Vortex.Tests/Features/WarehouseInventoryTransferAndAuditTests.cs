using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Moq;
using Xunit;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class WarehouseInventoryTransferAndAuditTests : WarehouseInventoryTestBase
{
    [Fact]
    public async Task InterWarehouseTransfer_TwoStepWorkflow_ShouldTransferStockBetweenWarehouses()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(InterWarehouseTransfer_TwoStepWorkflow_ShouldTransferStockBetweenWarehouses));

        context.WarehouseMasters.Add(new WarehouseMaster { Id = 1, CompanyId = 1, WarehouseCode = "ALM-CENTRAL", Name = "Bodega Central Matriz" });
        context.WarehouseMasters.Add(new WarehouseMaster { Id = 2, CompanyId = 1, WarehouseCode = "ALM-SATELITE", Name = "Bodega Satélite Norte" });

        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-CENTRAL",
            ProductId = 601,
            ProductCode = "SKU-ANTICONGELANTE",
            ProductName = "Anticongelante Concentrado 50/50",
            CurrentStock = 50m,
            AvailableStock = 50m,
            AverageCostMxn = 80m
        });

        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 2,
            CompanyId = 1,
            WarehouseId = 2,
            WarehouseCode = "ALM-SATELITE",
            ProductId = 601,
            ProductCode = "SKU-ANTICONGELANTE",
            ProductName = "Anticongelante Concentrado 50/50",
            CurrentStock = 10m,
            AvailableStock = 10m,
            AverageCostMxn = 80m
        });
        await context.SaveChangesAsync();

        var transferReq = new CreateInterWarehouseTransferRequest(
            CompanyId: 1,
            SourceWarehouseId: 1,
            SourceWarehouseCode: "ALM-CENTRAL",
            TargetWarehouseId: 2,
            TargetWarehouseCode: "ALM-SATELITE",
            DispatcherEmployeeId: 11,
            DispatcherEmployeeName: "Almacenista Central",
            Notes: "Reabastecimiento de patio norte para ruta invernal",
            Items: new List<MovementItemInputDto>
            {
                new(601, "SKU-ANTICONGELANTE", "Anticongelante Concentrado 50/50", 20m, 80m, "", "LOT-ANT-01", "P-01", "Transferencia")
            }
        );

        var step1Res = await service.CreateInterWarehouseTransferAsync(transferReq);
        step1Res.IsSuccess.Should().BeTrue();
        var transferDoc = step1Res.Value;
        transferDoc.Status.Should().Be(WarehouseMovementStatus.DispatchedInTransit);

        var originStock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        originStock.CurrentStock.Should().Be(30m);

        var destinationStockBefore = await context.WarehouseStockItems.FirstAsync(s => s.Id == 2);
        destinationStockBefore.CurrentStock.Should().Be(10m);

        var confirmReq = new ConfirmTransferReceiptRequest(
            MovementDocumentId: transferDoc.Id,
            ReceiverEmployeeId: 22,
            ReceiverEmployeeName: "Almacenista Patio Norte",
            ReceptionNotes: "Recibido íntegro conforme a remisión"
        );
        var step2Res = await service.ConfirmTransferReceiptAsync(confirmReq);
        step2Res.IsSuccess.Should().BeTrue();
        step2Res.Value.Status.Should().Be(WarehouseMovementStatus.CompletedReceived);

        var destinationStockAfter = await context.WarehouseStockItems.FirstAsync(s => s.Id == 2);
        destinationStockAfter.CurrentStock.Should().Be(30m);
    }

    [Fact]
    public async Task InterWarehouseTransfer_ConfirmAlreadyReceived_ShouldFail()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(InterWarehouseTransfer_ConfirmAlreadyReceived_ShouldFail));

        context.WarehouseMovementDocuments.Add(new WarehouseMovementDocument
        {
            Id = 99,
            CompanyId = 1,
            SourceWarehouseId = 1,
            SourceWarehouseCode = "ALM-01",
            TargetWarehouseId = 2,
            TargetWarehouseCode = "ALM-02",
            DocumentType = WarehouseMovementDocumentType.InterWarehouseTransferOut,
            Folio = "TRASP-99",
            Status = WarehouseMovementStatus.CompletedReceived
        });
        await context.SaveChangesAsync();

        var confirmReq = new ConfirmTransferReceiptRequest(
            MovementDocumentId: 99,
            ReceiverEmployeeId: 22,
            ReceiverEmployeeName: "Almacenista Pedro",
            ReceptionNotes: "Intento de duplicar recepción"
        );

        var result = await service.ConfirmTransferReceiptAsync(confirmReq);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("tránsito");
    }

    [Fact]
    public async Task CyclicAudit_FullWorkflow_ScheduleCountClose()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(CyclicAudit_FullWorkflow_ScheduleCountClose));

        context.WarehouseMasters.Add(new WarehouseMaster { Id = 1, CompanyId = 1, WarehouseCode = "ALM-01", Name = "Bodega Central" });
        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 701,
            ProductCode = "SKU-DISCO-FRENO",
            ProductName = "Disco de Freno Ventilado",
            Aisle = "PAS-01",
            CurrentStock = 10m,
            AverageCostMxn = 2000m
        });
        await context.SaveChangesAsync();

        var scheduleReq = new ScheduleCyclicAuditRequest(
            CompanyId: 1,
            WarehouseId: 1,
            WarehouseCode: "ALM-01",
            AbcClassificationFilter: WarehouseAbcClassificationFilter.All,
            ScheduledDateUtc: DateTime.UtcNow,
            AuditorEmployeeId: 30,
            AuditorEmployeeName: "Auditor Interno Ramírez"
        );
        var schedRes = await service.ScheduleCyclicAuditAsync(scheduleReq);
        schedRes.IsSuccess.Should().BeTrue();
        var audit = schedRes.Value;
        audit.Status.Should().Be(WarehouseCyclicAuditStatus.DraftScheduled);

        var countReq = new RecordCyclicAuditCountsRequest(
            CyclicAuditId: audit.Id,
            AuditorEmployeeId: 30,
            AuditorEmployeeName: "Auditor Ramírez",
            CountedLines: new List<CyclicAuditLineInputDto>
            {
                new(701, "SKU-DISCO-FRENO", "Disco de Freno Ventilado", 9m, "Físico 9 piezas encontradas en bahía", "PAS-01")
            }
        );
        var countRes = await service.CreateCyclicAuditCountsAsync(countReq);
        countRes.IsSuccess.Should().BeTrue();
        var auditCounted = countRes.Value;
        auditCounted.Status.Should().Be(WarehouseCyclicAuditStatus.UnderSupervisionReview);
        auditCounted.Lines.Should().HaveCount(1);
        auditCounted.Lines[0].TheoreticalStock.Should().Be(10m);
        auditCounted.Lines[0].CountedPhysicalStock.Should().Be(9m);
        auditCounted.Lines[0].DiscrepancyQuantity.Should().Be(-1m);
        auditCounted.Lines[0].DiscrepancyAmountMxn.Should().Be(-2000m);

        var closeReq = new CloseCyclicAuditRequest(
            CyclicAuditId: audit.Id,
            SupervisorEmployeeId: 5,
            SupervisorEmployeeName: "Gerente de Logística Morales",
            SupervisorNotes: "Aprobado ajuste por faltante justificado"
        );
        var closeRes = await service.CloseCyclicAuditAsync(closeReq);
        closeRes.IsSuccess.Should().BeTrue();
        closeRes.Value.Status.Should().Be(WarehouseCyclicAuditStatus.ReconciledClosed);

        var stockAfter = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        stockAfter.CurrentStock.Should().Be(9m);
    }

    [Fact]
    public async Task DynamicLookups_WarehouseAndDispatches_ShouldBeRegisteredInLookupService()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?> { ["idAlmacen"] = 1, ["codigo"] = "ALM-01", ["nombre"] = "Almacén Central" }
        };
        mockSql.Setup(x => x.QueryDynamicListAsync(
            It.IsAny<string>(),
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var lookupService = new DynamicLookupService(mockSql.Object);

        var keysToTest = new[]
        {
            "pick-almacen",
            "pick-almacen-herramienta",
            "pick-entrada-almacen",
            "pick-entrada-almacen-num-serie",
            "pick-entrada-cambio-almacen",
            "pick-facturas-proveedor-almacen",
            "pick-facturas-proveedor-salidas-almacen",
            "pick-folio-salida-almacen",
            "pick-destino-traspaso-almacen",
            "pick-responsable-entrega-almacen"
        };

        foreach (var key in keysToTest)
        {
            var res = await lookupService.SearchAsync(new LookupQueryRequest
            {
                LookupKey = key,
                CompanyId = 1,
                Filter = "Test"
            });
            res.IsSuccess.Should().BeTrue($"Lookup key '{key}' should be registered and return success.");
        }
    }

    [Fact]
    public async Task DynamicBrowsers_WarehouseAndDispatches_ShouldBeRegisteredInBrowserService()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?> { ["folio"] = "MOV-001", ["tipo"] = "Salida", ["total"] = 1000m }
        };
        mockSql.Setup(x => x.QueryDynamicListAsync(
            It.IsAny<string>(),
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var browserService = new DynamicBrowserService(mockSql.Object);

        var keysToTest = new[]
        {
            "brw-salida-almacen",
            "brw-entrada-almacen",
            "brw-traspasos-almacen"
        };

        foreach (var key in keysToTest)
        {
            var metaRes = await browserService.GetMetadataAsync(key);
            metaRes.IsSuccess.Should().BeTrue($"Browser key '{key}' should have registered metadata.");
            metaRes.Value.Columns.Should().NotBeEmpty();

            var queryRes = await browserService.QueryAsync(new BrowserQueryRequest
            {
                BrowserKey = key,
                CompanyId = 1
            });
            queryRes.IsSuccess.Should().BeTrue($"Browser key '{key}' query should succeed.");
        }
    }
}
