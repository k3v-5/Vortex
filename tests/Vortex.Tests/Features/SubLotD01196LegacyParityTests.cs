using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01196LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01196_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1058_And_L1059_PurchaseMasterAndSupplierReports_ShouldApplyExclusionsAndWindow()
    {
        await using var ctx = CreateDbContext();

        var oc1 = new PurchaseOrder(CompanyOne, "OC-196-1", 501, "Refacciones Norte SA", 10, "Juan Perez", 1, "Almacen Central", "Taller", "MXN", "ok", "seed");
        oc1.AddItem(100, "BAL-01", "Balata Delantera", 10m, 500m, 16m, "seed");

        var oc2 = new PurchaseOrder(CompanyOne, "OC-196-2", 502, "Llantas Excluidas SA", 11, "Maria Ruiz", 1, "Almacen Central", "Taller", "MXN", "ok", "seed");
        oc2.AddItem(101, "LLN-01", "Llanta Direccional", 2m, 4000m, 16m, "seed");

        ctx.PurchaseOrders.AddRange(oc1, oc2);
        await ctx.SaveChangesAsync();

        var svc = new PurchaseOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<PurchaseOrderService>.Instance);

        var master = await svc.QueryPurchaseMasterReportLegacyAsync(
            CompanyOne,
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow.AddDays(1),
            timeInterval: "MES",
            groupBy: "PROVEEDOR",
            excludeSupplierFilter: "Excluidas");
        master.IsSuccess.Should().BeTrue();
        master.Value!.TotalGroups.Should().Be(1);
        master.Value.GrandSubtotal.Should().Be(5000m);

        var supplierRep = await svc.QuerySupplierPurchasesReportLegacyAsync(
            CompanyOne,
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow.AddDays(1),
            supplierId: 501);
        supplierRep.IsSuccess.Should().BeTrue();
        supplierRep.Value!.OrderCount.Should().Be(1);
        supplierRep.Value.SumaTotal.Should().Be(5000m);
        supplierRep.Value.GrandTotal.Should().Be(5800m);
    }

    [Fact]
    public async Task L1060_And_L1061_InfonavitAndEmployeesConfronta_ShouldAggregateImssSuaAndExcel()
    {
        await using var ctx = CreateDbContext();

        ctx.PayrollSuaInfonavitConfrontas.Add(new PayrollSuaInfonavitConfronta
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            MonthNumber = 10,
            EmployerRegistrationNumber = "Y601234510",
            EmployeeId = 71,
            EmployeeNumber = "EMP-71",
            EmployeeName = "Roberto Infonavit",
            Nss = "34018812345",
            InfonavitCreditNumber = "INF-998877",
            InternalPayrollAmount = 2100m,
            SuaEmittedAmount = 2400m,
            ImssCedulaAmount = 2400m,
            InfonavitEbaAmount = 2350m,
            NetDifferenceAmount = 250m,
            DifferenceType = ConfrontaDifferenceType.DiferenciaAmortizacionInfonavit,
            ExplanationNotes = "Diferencia EBA vs Nomina"
        });

        ctx.ImssConfrontaDiscrepancies.AddRange(
            new ImssConfrontaDiscrepancy
            {
                CompanyId = CompanyOne,
                BatchId = 1,
                DiscrepancyFolio = "DISC-196-INF",
                EmployeeNumber = "EMP-71",
                SocialSecurityNumber = "34018812345",
                Curp = "CURP71",
                EmployeeFullName = "Roberto Infonavit",
                DiscrepancyType = "INFONAVIT_CREDIT_MISMATCH",
                ErpValue = 2100m,
                ImssValue = 2350m,
                VarianceAmount = 250m,
                Severity = "HIGH",
                Status = "OPEN"
            },
            new ImssConfrontaDiscrepancy
            {
                CompanyId = CompanyOne,
                BatchId = 1,
                DiscrepancyFolio = "DISC-196-SBC",
                EmployeeNumber = "EMP-72",
                SocialSecurityNumber = "34018899999",
                Curp = "CURP72",
                EmployeeFullName = "Ana Empleado",
                DiscrepancyType = "SBC_MISMATCH",
                ErpValue = 500m,
                ImssValue = 550m,
                VarianceAmount = 50m,
                Severity = "MEDIUM",
                Status = "OPEN"
            });
        await ctx.SaveChangesAsync();

        var svc = new ImssFiscalConfrontaService(ctx, Mock.Of<ITenantPolicyProvider>());

        var infonavit = await svc.QueryInfonavitConfrontaReportLegacyAsync(CompanyOne, 2026, 10);
        infonavit.IsSuccess.Should().BeTrue();
        infonavit.Value!.ImssRowsCount.Should().Be(1);
        infonavit.Value.ExcelRowsCount.Should().Be(2);
        infonavit.Value.TotalDifferenceAmount.Should().Be(500m);

        var employees = await svc.QueryEmployeeConfrontaReportLegacyAsync(CompanyOne, employeeSearch: "Roberto");
        employees.IsSuccess.Should().BeTrue();
        employees.Value!.ImssCount.Should().Be(1);
        employees.Value.SuaCount.Should().Be(1);
        employees.Value.ExcelCount.Should().Be(2);
    }

    [Fact]
    public async Task L1062_And_L1063_MovementsConfronta_ShouldReturnGlobalAndDateFilteredMovements()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.ImssAffiliationMovements.AddRange(
            new ImssAffiliationMovement
            {
                CompanyId = CompanyOne,
                EmployeeId = 81,
                EmployeeCode = "EMP-81",
                EmployeeFullName = "Carlos Alta Reciente",
                Nss = "12345678901",
                MovementType = "ALTA",
                MovementDate = nowUtc,
                DailyIntegratedSalary = 450m,
                EmployerRegistration = "Y601234510",
                Status = "ENVIADO"
            },
            new ImssAffiliationMovement
            {
                CompanyId = CompanyOne,
                EmployeeId = 82,
                EmployeeCode = "EMP-82",
                EmployeeFullName = "Luis Baja Antigua",
                Nss = "12345678902",
                MovementType = "BAJA",
                MovementDate = nowUtc.AddDays(-45),
                DailyIntegratedSalary = 400m,
                EmployerRegistration = "Y601234510",
                Status = "ACEPTADO"
            });
        await ctx.SaveChangesAsync();

        var svc = new ImssFiscalConfrontaService(ctx, Mock.Of<ITenantPolicyProvider>());

        var allMovs = await svc.QueryMovementConfrontaReportLegacyAsync(CompanyOne);
        allMovs.IsSuccess.Should().BeTrue();
        allMovs.Value!.ImssMovementsCount.Should().Be(2);

        var byDate = await svc.QueryMovementConfrontaReportLegacyAsync(
            CompanyOne,
            nowUtc.AddDays(-2),
            nowUtc.AddDays(1),
            movementType: "ALTA");
        byDate.IsSuccess.Should().BeTrue();
        byDate.Value!.ImssMovementsCount.Should().Be(1);
        byDate.Value.ImssRows[0].EmployeeCode.Should().Be("EMP-81");
    }
}
