using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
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

public class Wave17LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave17Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1358ToL1391_WarehouseAuditsPortalLoginDriverPartnerYardAndMasterOrders_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var drvSet = new DriverPayrollSettlement { CompanyId = CompanyOne, SettlementFolio = "LIQ-17", DriverEmployeeId = 1, DriverFullName = "Raul Perez", TotalDistanceKm = 0m, CreatedBy = "seed" };
        ctx.DriverPayrollSettlements.Add(drvSet);
        var ally = new AllyCarrierSettlement { CompanyId = CompanyOne, Folio = "AL-17", AllyCarrierId = 1, CarrierName = "Aliado 17", CarrierRfc = "ALI170101AAA", TotalAgreedFreight = 10000m, CreatedBy = "seed" };
        ctx.AllyCarrierSettlements.Add(ally);
        var yExec = new YardServiceExecution { CompanyId = CompanyOne, TerminalId = 1, ServiceCatalogId = 1, ServiceCode = "MAN", ServiceName = "Maniobra", TotalCost = 500m, CreatedBy = "seed" };
        ctx.YardServiceExecutions.Add(yExec);
        ctx.CustomerFreightOrders.Add(new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-17", CustomerName = "Cli 17", OriginLocationName = "MTY", DestinationLocationName = "VER", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Warehouse physical/cyclic audit negative count guard + create
        var whSvc = new WarehouseInventoryService(ctx, policy);
        (await whSvc.UpsertPhysicalOrCyclicAuditWave17Async(CompanyOne, new PhysicalCyclicAuditWave17Request(CompanyOne, 1, "ALM-1", "INV-17", null, -5m))).Error.Should().Be("Ingrese una cantidad Correcta!");
        (await whSvc.UpsertPhysicalOrCyclicAuditWave17Async(CompanyOne, new PhysicalCyclicAuditWave17Request(CompanyOne, 1, "ALM-1", "INV-17", null, 12m))).IsSuccess.Should().BeTrue();

        // 2. ExecutiveBi portal login captcha/password guards
        var exSvc = new ExecutiveBiService(ctx, policy, Mock.Of<IValidator<CreateKpiTargetRequest>>(), Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(), NullLogger<ExecutiveBiService>.Instance);
        (await exSvc.ValidatePortalLoginAndKpiAuditWave17Async(CompanyOne, new PortalLoginKpiAuditWave17Request(CompanyOne, "admin", false, true))).Error.Should().Be("El captcha falló, por favor inténtelo de nuevo.");
        (await exSvc.ValidatePortalLoginAndKpiAuditWave17Async(CompanyOne, new PortalLoginKpiAuditWave17Request(CompanyOne, "admin", true, false))).Error.Should().Be("Usuario o contraseña incorrectos, por favor intentelo de nuevo.");
        (await exSvc.ValidatePortalLoginAndKpiAuditWave17Async(CompanyOne, new PortalLoginKpiAuditWave17Request(CompanyOne, "admin", true, true))).IsSuccess.Should().BeTrue();

        // 3. DriverSettlement policy selection, real KM and pending savings loan guards
        var drSvc = new DriverSettlementPayrollService(ctx, policy,
            Mock.Of<IValidator<CreateDriverPayrollSettlementDto>>(), Mock.Of<IValidator<AuthorizeDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<RevokeDriverPayrollSettlementDto>>(), Mock.Of<IValidator<CancelDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<AddSettlementBonusDto>>(), Mock.Of<IValidator<AddSettlementExpenseDto>>(),
            Mock.Of<IValidator<AuditSettlementDocumentDto>>(), Mock.Of<IValidator<GenerateBankBatchDto>>());
        (await drSvc.ValidateDriverLiquidationAndPrintWave17Async(CompanyOne, new DriverLiquidationGuardWave17Request(CompanyOne, drvSet.Id, 500m, false, Array.Empty<int>()))).Error.Should().Be("Debe seleccionar al menos una poliza para mandar imprimir");
        (await drSvc.ValidateDriverLiquidationAndPrintWave17Async(CompanyOne, new DriverLiquidationGuardWave17Request(CompanyOne, drvSet.Id, 0m, false, new[] { 1 }))).Error.Should().Be("No se tiene Capturados KMS Reales de la(s) bitacora(s) a liquidar.");
        (await drSvc.ValidateDriverLiquidationAndPrintWave17Async(CompanyOne, new DriverLiquidationGuardWave17Request(CompanyOne, drvSet.Id, 820m, true, new[] { 1 }))).Error.Should().Be("Hay una Solicitud de Autorización de Aportación Caja de Ahorro pendiente.");
        (await drSvc.ValidateDriverLiquidationAndPrintWave17Async(CompanyOne, new DriverLiquidationGuardWave17Request(CompanyOne, drvSet.Id, 820m, false, new[] { 1, 2 }))).IsSuccess.Should().BeTrue();

        // 4. Partner/Ally settle, Yard movement settle (via YardAndGate), FreightOrder master report
        var pSvc = new PartnerSettlementService(ctx, policy);
        (await pSvc.SettlePartnerOrAllyWave17Async(CompanyOne, new PartnerOrAllySettleWave17Request(CompanyOne, true, ally.Id, 12000m, 2000m, "Liquidacion aliado"))).Value.Should().Be(10000m);

        var ymGate = new YardAndGateManagementService(ctx, policy, tenant, NullLogger<YardAndGateManagementService>.Instance);
        (await ymGate.SettleYardMovementWave17Async(CompanyOne, new YardMovementSettleWave17Request(CompanyOne, yExec.Id, "REC-PAT-17"))).IsSuccess.Should().BeTrue();
        (await ctx.YardServiceExecutions.FirstAsync(x => x.Id == yExec.Id)).Status.Should().Be("LIQUIDADO");

        var foSvc = new FreightOrderService(ctx, policy);
        (await foSvc.GetMasterFreightOrdersReportWave17Async(CompanyOne, null, "PED-17")).Value.Should().ContainSingle();
    }
}
