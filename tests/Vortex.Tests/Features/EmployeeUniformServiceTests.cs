using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class EmployeeUniformServiceTests : EmployeeUniformTestBase
{
    [Fact]
    public async Task EmployeeUniformService_GetCatalogItems_ReturnsItemsForCompany()
    {
        using var context = CreateInMemoryDbContext(nameof(EmployeeUniformService_GetCatalogItems_ReturnsItemsForCompany));
        var policyProvider = CreateTestPolicyProvider();

        context.UniformPpeItems.Add(new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "TEST-01",
            Name = "Camisola Prueba",
            Category = UniformItemCategory.Camisa,
            StandardNorm = "NOM-017",
            UnitCost = 350.0m,
            StockQuantity = 50,
            YardLocation = "Patio MTY",
            IsActive = true
        });
        context.UniformPpeItems.Add(new UniformPpeItemCatalog
        {
            CompanyId = 2,
            ItemCode = "TEST-02",
            Name = "Chamarra Seguridad",
            Category = UniformItemCategory.ChamarraTermica,
            StandardNorm = "Seguridad",
            UnitCost = 1500.0m,
            StockQuantity = 10,
            YardLocation = "Patio NVO LAREDO",
            IsActive = true
        });
        await context.SaveChangesAsync();

        var service = new EmployeeUniformService(
            context, policyProvider, NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(), new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(), new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        var result1 = await service.GetCatalogItemsAsync(1);
        var result2 = await service.GetCatalogItemsAsync(2);

        result1.IsSuccess.Should().BeTrue();
        result1.Value.Should().HaveCount(1);
        result1.Value[0].ItemCode.Should().Be("TEST-01");

        result2.IsSuccess.Should().BeTrue();
        result2.Value.Should().HaveCount(1);
        result2.Value[0].ItemCode.Should().Be("TEST-02");
    }

    [Fact]
    public async Task EmployeeUniformService_CreateCatalogItem_DeduplicatesCode()
    {
        using var context = CreateInMemoryDbContext(nameof(EmployeeUniformService_CreateCatalogItem_DeduplicatesCode));
        var policyProvider = CreateTestPolicyProvider();

        var service = new EmployeeUniformService(
            context, policyProvider, NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(), new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(), new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        var req = new CreateUniformPpeItemRequest(
            "COD-DUP-01", "Pantalón Denim", UniformItemCategory.Pantalon, "NOM-017",
            400.00m, 6, true, 20, 5, "Patio 1", 1);

        var first = await service.CreateCatalogItemAsync(req);
        var second = await service.CreateCatalogItemAsync(req);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeFalse();
        second.Error.Should().Contain("Ya existe una prenda");
    }

    [Fact]
    public async Task EmployeeUniformService_SaveProfile_UpdatesAntropometricSizes()
    {
        using var context = CreateInMemoryDbContext(nameof(EmployeeUniformService_SaveProfile_UpdatesAntropometricSizes));
        var policyProvider = CreateTestPolicyProvider();

        var service = new EmployeeUniformService(
            context, policyProvider, NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(), new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(), new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        var req1 = new SaveEmployeeUniformProfileRequest(
            101, "EMP-0101", "Juan Pérez", "Operaciones", "M", "32", "27.0", "M", "M", "Perfil inicial", 1);

        var reqUpdate = new SaveEmployeeUniformProfileRequest(
            101, "EMP-0101", "Juan Pérez", "Operaciones", "G", "34", "27.5", "G", "L", "Cambio de complexión", 1);

        var res1 = await service.UpdateEmployeeProfileAsync(req1);
        var res2 = await service.UpdateEmployeeProfileAsync(reqUpdate);

        res1.IsSuccess.Should().BeTrue();
        res1.Value.ShirtSize.Should().Be("M");

        res2.IsSuccess.Should().BeTrue();
        res2.Value.ShirtSize.Should().Be("G");
        res2.Value.PantsSize.Should().Be("34");
        res2.Value.ShoeSize.Should().Be("27.5");

        var profileInDb = await context.EmployeeUniformProfiles.FirstAsync(x => x.EmployeeId == 101);
        profileInDb.ShirtSize.Should().Be("G");
    }

    [Fact]
    public async Task EmployeeUniformService_CreateIssuanceOrder_DeductsStockAndUpdatesProfile()
    {
        using var context = CreateInMemoryDbContext(nameof(EmployeeUniformService_CreateIssuanceOrder_DeductsStockAndUpdatesProfile));
        var policyProvider = CreateTestPolicyProvider();

        var item = new UniformPpeItemCatalog
        {
            Id = 1,
            CompanyId = 1,
            ItemCode = "CAM-01",
            Name = "Camisola",
            Category = UniformItemCategory.Camisa,
            StandardNorm = "NOM-017",
            UnitCost = 300.00m,
            StockQuantity = 20,
            ReorderPoint = 5,
            YardLocation = "Patio MTY",
            IsActive = true
        };
        context.UniformPpeItems.Add(item);

        var profile = new EmployeeUniformProfile
        {
            CompanyId = 1,
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeName = "Juan Pérez",
            Department = "Operaciones",
            ShirtSize = "G",
            PantsSize = "34",
            ShoeSize = "27.0",
            ReflectiveVestSize = "G",
            JacketSize = "G"
        };
        context.EmployeeUniformProfiles.Add(profile);
        await context.SaveChangesAsync();

        var service = new EmployeeUniformService(
            context, policyProvider, NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(), new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(), new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        var orderReq = new CreateUniformIssuanceOrderRequest(
            101, "EMP-0101", "Juan Pérez", UniformIssuanceType.PeriodicaProgramada,
            "Patio MTY", "SUPERVISOR1", "Entrega programada",
            new List<CreateUniformIssuanceItemRequest>
            {
                new CreateUniformIssuanceItemRequest(1, "G", 3, null)
            }, 1);

        var result = await service.CreateIssuanceOrderAsync(orderReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().Be("DOT-2026-0001");
        result.Value.TotalPieces.Should().Be(3);
        result.Value.TotalValue.Should().Be(900.00m);
        result.Value.EmployeeSignatureAcuse.Should().StartWith("ACUSE-");

        var updatedItem = await context.UniformPpeItems.FindAsync(1);
        updatedItem!.StockQuantity.Should().Be(17);

        var updatedProfile = await context.EmployeeUniformProfiles.FirstAsync(x => x.EmployeeId == 101);
        updatedProfile.LastIssuanceDate.Should().NotBeNull();
        updatedProfile.NextScheduledIssuanceDate.Should().NotBeNull();
    }

    [Fact]
    public async Task EmployeeUniformService_CreateReturnRecord_AppliesTenantPenaltyRate()
    {
        using var context = CreateInMemoryDbContext(nameof(EmployeeUniformService_CreateReturnRecord_AppliesTenantPenaltyRate));
        var policyProvider = CreateTestPolicyProvider();

        var service = new EmployeeUniformService(
            context, policyProvider, NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(), new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(), new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        var returnReqEmpresa1 = new CreateUniformReturnRecordRequest(
            101, "EMP-0101", "Juan Pérez", UniformReturnReason.BajaLaboralFiniquito,
            4, 2, 2, 1000.00m, true, "INSPECTOR1", UniformSecurityDisposition.DestruccionInsignias, "Baja voluntaria", 1);

        var returnReqEmpresa2 = new CreateUniformReturnRecordRequest(
            201, "EMP-0201", "Carlos Mendoza", UniformReturnReason.BajaLaboralFiniquito,
            4, 2, 2, 1000.00m, true, "INSPECTOR2", UniformSecurityDisposition.DestruccionInsignias, "Baja voluntaria", 2);

        var res1 = await service.CreateReturnRecordAsync(returnReqEmpresa1);
        var res2 = await service.CreateReturnRecordAsync(returnReqEmpresa2);

        res1.IsSuccess.Should().BeTrue();
        res1.Value.PenaltyDeductionAmount.Should().Be(500.00m, "Empresa 1 aplica el 50% de deducción en finiquito");

        res2.IsSuccess.Should().BeTrue();
        res2.Value.PenaltyDeductionAmount.Should().Be(1000.00m, "Empresa 2 (Seguridad) aplica el 100% de penalización por seguridad patrimonial");
    }

    [Fact]
    public async Task EmployeeUniformService_GetYardInventory_FlagsNeedsReorder()
    {
        using var context = CreateInMemoryDbContext(nameof(EmployeeUniformService_GetYardInventory_FlagsNeedsReorder));
        var policyProvider = CreateTestPolicyProvider();

        context.UniformPpeItems.Add(new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "BOTAS-01",
            Name = "Botas Dieléctricas",
            Category = UniformItemCategory.Calzado,
            StandardNorm = "NOM-113",
            UnitCost = 1000.00m,
            StockQuantity = 4, 
            ReorderPoint = 10,
            YardLocation = "Patio Central",
            IsActive = true
        });

        context.UniformPpeItems.Add(new UniformPpeItemCatalog
        {
            CompanyId = 1,
            ItemCode = "CHALECO-01",
            Name = "Chaleco Reflectante",
            Category = UniformItemCategory.ChalecoReflejante,
            StandardNorm = "Horas de Servicio",
            UnitCost = 200.00m,
            StockQuantity = 50, 
            ReorderPoint = 15,
            YardLocation = "Patio Central",
            IsActive = true
        });
        await context.SaveChangesAsync();

        var service = new EmployeeUniformService(
            context, policyProvider, NullLogger<EmployeeUniformService>.Instance,
            new CreateUniformPpeItemValidator(), new UpdateUniformPpeItemValidator(),
            new SaveEmployeeUniformProfileValidator(), new CreateUniformIssuanceOrderValidator(),
            new CreateUniformReturnRecordValidator());

        var inventory = await service.GetYardInventoryAsync(1);

        inventory.IsSuccess.Should().BeTrue();
        inventory.Value.Should().HaveCount(2);

        var lowStockItem = inventory.Value.First(x => x.ItemCode == "BOTAS-01");
        lowStockItem.NeedsReorder.Should().BeTrue();
        lowStockItem.TotalValuation.Should().Be(4000.00m);

        var normalItem = inventory.Value.First(x => x.ItemCode == "CHALECO-01");
        normalItem.NeedsReorder.Should().BeFalse();
        normalItem.TotalValuation.Should().Be(10000.00m);
    }
}
