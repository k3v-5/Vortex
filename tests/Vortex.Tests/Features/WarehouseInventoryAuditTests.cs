using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class WarehouseInventoryAuditTests
{
    private static (VortexDbContext Context, WarehouseInventoryService Service) CreateTestEnvironment(string dbName)
    {
        var services = new ServiceCollection();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddTransient<DefaultWarehouseInventoryPolicy>();
        services.AddTransient<StrictProfileWarehouseInventoryPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var service = new WarehouseInventoryService(context, policyProvider);
        return (context, service);
    }

    [Fact]
    public async Task PhysicalInventoryAudit_Reconciliation_ShouldAdjustStockAndRecordKardex()
    {
        var (context, service) = CreateTestEnvironment(nameof(PhysicalInventoryAudit_Reconciliation_ShouldAdjustStockAndRecordKardex));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-01",
            Name = "Bodega Principal"
        };
        var stock = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "SKU-TORNILLO-HEX",
            Description = "Tornillo Grado 8",
            CurrentPhysicalStock = 100m,
            AvailableStock = 100m,
            AverageUnitCost = 15m,
            TotalInventoryValue = 1500m
        };
        context.WarehouseStores.Add(store);
        context.WarehouseStockItems.Add(stock);
        await context.SaveChangesAsync();

        var auditRequest = new CreatePhysicalInventoryAuditDto(
            CompanyId: 1,
            WarehouseStoreId: 1,
            AuditFolio: "AUD-TEST-01",
            AuditType: PhysicalAuditType.CiclicoPorFamilia,
            ScheduledDateUtc: DateTime.UtcNow,
            AuditorEmployeeName: "Auditor Externo",
            Notes: "Conteo cíclico de tornillería"
        );

        var createdAudit = await service.CreatePhysicalAuditAsync(auditRequest);

        var reconcileRequest = new ReconcilePhysicalAuditDto(
            PhysicalInventoryAuditId: createdAudit.Id,
            IsAuthorizedBySupervisor: true,
            AuthorizedByUser: "Gerente de Planta",
            CountedItems: new List<RecordAuditCountItemDto>
            {
                new("SKU-TORNILLO-HEX", 95m)
            }
        );

        var reconciled = await service.ReconcilePhysicalAuditAsync(reconcileRequest);

        reconciled.Status.Should().Be(PhysicalAuditStatus.ConciliadoAjustado);
        reconciled.DiscrepantItemsCount.Should().Be(1);
        reconciled.TotalNetCostAdjustment.Should().Be(-75m);

        var updatedStock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        updatedStock.CurrentPhysicalStock.Should().Be(95m);
        updatedStock.TotalInventoryValue.Should().Be(1425m);

        var kardex = await context.InventoryKardexMovements
            .FirstOrDefaultAsync(k => k.MovementFolio == "AUD-TEST-01");
        kardex.Should().NotBeNull();
        kardex!.QuantityChange.Should().Be(-5m);
        kardex.BalanceQuantity.Should().Be(95m);
    }

    [Fact]
    public async Task PhysicalInventoryAudit_ExceedingThresholdWithoutSupervisor_ShouldBeRejected()
    {
        var (context, service) = CreateTestEnvironment(nameof(PhysicalInventoryAudit_ExceedingThresholdWithoutSupervisor_ShouldBeRejected));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 2,
            Code = "ALM-02",
            Name = "Bodega Vortex Seguridad"
        };
        var stock = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 2,
            WarehouseStoreId = 1,
            ProductCode = "SKU-COMPUTADORA-ECM",
            Description = "Módulo ECM Motor Cummins",
            CurrentPhysicalStock = 2m,
            AvailableStock = 2m,
            AverageUnitCost = 45000m,
            TotalInventoryValue = 90000m
        };
        context.WarehouseStores.Add(store);
        context.WarehouseStockItems.Add(stock);
        await context.SaveChangesAsync();

        var audit = new PhysicalInventoryAudit
        {
            Id = 1,
            CompanyId = 2,
            WarehouseStoreId = 1,
            AuditFolio = "AUD-ECM-01",
            AuditType = PhysicalAuditType.TotalAnual,
            ScheduledDateUtc = DateTime.UtcNow,
            AuditorEmployeeName = "Auditor Seguridad",
            Status = PhysicalAuditStatus.Programado
        };
        audit.Items.Add(new PhysicalInventoryAuditItem
        {
            ProductCode = "SKU-COMPUTADORA-ECM",
            Description = "Módulo ECM",
            TheoreticalStock = 2m,
            CountedPhysicalStock = 2m,
            UnitCost = 45000m
        });
        context.PhysicalInventoryAudits.Add(audit);
        await context.SaveChangesAsync();

        var reconcileRequest = new ReconcilePhysicalAuditDto(
            PhysicalInventoryAuditId: 1,
            IsAuthorizedBySupervisor: false,
            AuthorizedByUser: "Almacenista Turno",
            CountedItems: new List<RecordAuditCountItemDto>
            {
                new("SKU-COMPUTADORA-ECM", 1m)
            }
        );

        var act = async () => await service.ReconcilePhysicalAuditAsync(reconcileRequest);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*requiere firma dual del Gerente de Operaciones*");
    }
}
