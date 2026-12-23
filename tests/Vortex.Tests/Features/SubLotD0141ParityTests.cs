using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0141ParityTests
{
    private static VortexDbContext CreateDb(string scope) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{scope}_{Guid.NewGuid()}")
            .Options);

    private static PayrollCompensationService CreatePayrollService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new PayrollCompensationService(
            db,
            pp.Object,
            NullLogger<PayrollCompensationService>.Instance);
    }

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = 1)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);

        return new CorporateGovernanceService(
            db,
            pp.Object,
            tenant.Object,
            NullLogger<CorporateGovernanceService>.Instance);
    }

    [Fact]
    public async Task AbcDeduccionesPorGrupo_EnforcesDuplicateCheckAnd100PercentCap()
    {
        using var db = CreateDb("AbcDeduccionesPorGrupo");
        var service = CreatePayrollService(db);

        var grp = new PayrollDeductionGroupCatalog
        {
            CompanyId = 1,
            GroupName = "PRESTAMOS_GPO",
            SortOrder = 1,
            Status = "ACTIVO"
        };
        db.PayrollDeductionGroupCatalogs.Add(grp);
        await db.SaveChangesAsync();

        // 1. Add first 60%
        var res1 = await service.SaveDeductionByGroupAsync(new SaveDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 101,
            SortOrder: 1,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 60m
        ));
        res1.IsSuccess.Should().BeTrue();

        // 2. Duplicate deduction concept in group
        var resDup = await service.SaveDeductionByGroupAsync(new SaveDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 101,
            SortOrder: 2,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 20m
        ));
        resDup.IsSuccess.Should().BeFalse();
        resDup.Error.Should().Be("La Deduccion ya Existe.");

        // 3. Exceeds 100% cap (60 + 45 = 105)
        var resCap = await service.SaveDeductionByGroupAsync(new SaveDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 102,
            SortOrder: 2,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 45m
        ));
        resCap.IsSuccess.Should().BeFalse();
        resCap.Error.Should().Be("Favor de Revisar el Porcentaje Excede el 100% ");

        // 4. Valid second addition (60 + 40 = 100)
        var res2 = await service.SaveDeductionByGroupAsync(new SaveDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 102,
            SortOrder: 2,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 40m
        ));
        res2.IsSuccess.Should().BeTrue();

        // 5. Delete deduction by group
        var delRes = await service.DeleteDeductionByGroupAsync(res2.Value!.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Porcentaje de Deduccion {res2.Value.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcDeduccionesPorGrupoOper_EnforcesOperatorExistenceDuplicateAnd100PercentCap()
    {
        using var db = CreateDb("AbcDeduccionesPorGrupoOper");
        var service = CreatePayrollService(db);

        var emp = new Employee(
            1, 1, "EMP-101", "Roberto", null, "Gomez", null,
            "GOMR850101AA1", "GOMR850101HDFRBN01", "OPERADOR", "roberto@test.com", "5551234567", "ACTIVO");
        db.Employees.Add(emp);

        var grp = new PayrollDeductionGroupCatalog
        {
            CompanyId = 1,
            GroupName = "DESCUENTOS_OPERADOR",
            SortOrder = 1,
            Status = "ACTIVO"
        };
        db.PayrollDeductionGroupCatalogs.Add(grp);
        await db.SaveChangesAsync();

        // 1. Non-existent operator
        var resBadEmp = await service.SaveOperatorDeductionByGroupAsync(new SaveOperatorDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: 99999,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 201,
            SortOrder: 1,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 30m
        ));
        resBadEmp.IsSuccess.Should().BeFalse();
        resBadEmp.Error.Should().Be("El operador no existe o no pertenece a la empresa especificada.");

        // 2. Add first 70%
        var res1 = await service.SaveOperatorDeductionByGroupAsync(new SaveOperatorDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 201,
            SortOrder: 1,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 70m
        ));
        res1.IsSuccess.Should().BeTrue();

        // 3. Duplicate check for operator in group
        var resDup = await service.SaveOperatorDeductionByGroupAsync(new SaveOperatorDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 201,
            SortOrder: 2,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 10m
        ));
        resDup.IsSuccess.Should().BeFalse();
        resDup.Error.Should().Be("La Deduccion ya Existe.");

        // 4. 100% cap exceed check (70 + 35 = 105)
        var resCap = await service.SaveOperatorDeductionByGroupAsync(new SaveOperatorDeductionByGroupRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionGroupId: grp.Id,
            DeductionConceptId: 202,
            SortOrder: 2,
            CapAmount: 0m,
            DeductionType: "PORCENTAJE",
            Percentage: 35m
        ));
        resCap.IsSuccess.Should().BeFalse();
        resCap.Error.Should().Be("Favor de Revisar el Porcentaje Excede el 100% ");

        // 5. Delete operator deduction by group
        var delRes = await service.DeleteOperatorDeductionByGroupAsync(res1.Value!.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Porcentaje de Deduccion {res1.Value.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcDeduccionesRecaudacionAnual_CalculatesDailyDiscountAndEnforcesPeriodOverlap()
    {
        using var db = CreateDb("AbcDeduccionesRecaudacionAnual");
        var service = CreatePayrollService(db);

        // 1. Add annual collection: Jan 1 to Jan 31 (31 days), $3,100 -> daily discount $100.00
        var res1 = await service.SaveAnnualCollectionGlobalAsync(new SaveAnnualCollectionGlobalRequest(
            Id: null,
            CompanyId: 1,
            DeductionConceptId: 301,
            WorkerSubTypeId: 1,
            WorkerSubTypeDescription: "FORANEO",
            StartDate: new DateTime(2026, 1, 1),
            EndDate: new DateTime(2026, 1, 31),
            TotalAmount: 3100m
        ));
        res1.IsSuccess.Should().BeTrue();
        res1.Value!.Days.Should().Be(31);
        res1.Value.DailyDiscount.Should().Be(100.00m);

        // 2. Overlapping period check (Jan 15 to Feb 15 overlaps Jan 1-31)
        var resOverlap = await service.SaveAnnualCollectionGlobalAsync(new SaveAnnualCollectionGlobalRequest(
            Id: null,
            CompanyId: 1,
            DeductionConceptId: 301,
            WorkerSubTypeId: 1,
            WorkerSubTypeDescription: "FORANEO",
            StartDate: new DateTime(2026, 1, 15),
            EndDate: new DateTime(2026, 2, 15),
            TotalAmount: 2000m
        ));
        resOverlap.IsSuccess.Should().BeFalse();
        resOverlap.Error.Should().Be("Ya existe un rango un periodo que contiene alguno de los días seleccionados.");

        // 3. Non-overlapping period: Feb 1 to Feb 28 (28 days), $2,800 -> daily discount $100.00
        var res2 = await service.SaveAnnualCollectionGlobalAsync(new SaveAnnualCollectionGlobalRequest(
            Id: null,
            CompanyId: 1,
            DeductionConceptId: 301,
            WorkerSubTypeId: 1,
            WorkerSubTypeDescription: "FORANEO",
            StartDate: new DateTime(2026, 2, 1),
            EndDate: new DateTime(2026, 2, 28),
            TotalAmount: 2800m
        ));
        res2.IsSuccess.Should().BeTrue();
        res2.Value!.Days.Should().Be(28);
        res2.Value.DailyDiscount.Should().Be(100.00m);

        // 4. Delete annual collection
        var delRes = await service.DeleteAnnualCollectionGlobalAsync(res1.Value!.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Recaudacion Anual {res1.Value.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcDeduccionesRecaudacionAnualOper_CalculatesDailyDiscountAndEnforcesOperatorPeriodOverlap()
    {
        using var db = CreateDb("AbcDeduccionesRecaudacionAnualOper");
        var service = CreatePayrollService(db);

        var emp = new Employee(
            2, 1, "EMP-102", "Carlos", null, "Solis", null,
            "SOLC850101AA1", "SOLC850101HDFRBN01", "OPERADOR", "carlos@test.com", "5551234567", "ACTIVO");
        db.Employees.Add(emp);
        await db.SaveChangesAsync();

        // 1. Add operator annual collection: Mar 1 to Mar 10 (10 days), $500 -> daily discount $50.00
        var res1 = await service.SaveAnnualCollectionOperatorAsync(new SaveAnnualCollectionOperatorRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionConceptId: 401,
            StartDate: new DateTime(2026, 3, 1),
            EndDate: new DateTime(2026, 3, 10),
            TotalAmount: 500m
        ));
        res1.IsSuccess.Should().BeTrue();
        res1.Value!.Days.Should().Be(10);
        res1.Value.DailyDiscount.Should().Be(50.00m);
        res1.Value.OperatorName.Should().Be("Carlos Solis");

        // 2. Overlapping check for same operator
        var resOverlap = await service.SaveAnnualCollectionOperatorAsync(new SaveAnnualCollectionOperatorRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionConceptId: 401,
            StartDate: new DateTime(2026, 3, 5),
            EndDate: new DateTime(2026, 3, 20),
            TotalAmount: 1000m
        ));
        resOverlap.IsSuccess.Should().BeFalse();
        resOverlap.Error.Should().Be("Ya existe un rango un periodo que contiene alguno de los días seleccionados.");

        // 3. Delete operator annual collection
        var delRes = await service.DeleteAnnualCollectionOperatorAsync(res1.Value!.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Recaudacion Anual Operador {res1.Value.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcDepartamentos_EnforcesRequiredNameUpsertAndSoftDeleteWithLegacySemantics()
    {
        using var db = CreateDb("AbcDepartamentos");
        var service = CreateGovernanceService(db, 1);

        // 1. Missing name validation
        var resMissing = await service.SaveDepartmentLegacyAsync(new SaveCorporateDepartmentLegacyRequest(
            Id: null,
            CompanyId: 1,
            Name: "",
            Order: 10
        ));
        resMissing.IsSuccess.Should().BeFalse();
        resMissing.Error.Should().Be("Nombre es requerido.");

        // 2. Valid create
        var resCreate = await service.SaveDepartmentLegacyAsync(new SaveCorporateDepartmentLegacyRequest(
            Id: null,
            CompanyId: 1,
            Name: "MANTENIMIENTO",
            Order: 20,
            Description: "Taller y mantenimiento de flota",
            Status: "ACTIVO"
        ));
        resCreate.IsSuccess.Should().BeTrue();
        resCreate.Value!.Id.Should().BeGreaterThan(0);
        resCreate.Value.Name.Should().Be("MANTENIMIENTO");

        // 3. Update existing
        var resUpdate = await service.SaveDepartmentLegacyAsync(new SaveCorporateDepartmentLegacyRequest(
            Id: resCreate.Value.Id,
            CompanyId: 1,
            Name: "MANTENIMIENTO GENERAL",
            Order: 25,
            Description: "Actualizado",
            Status: "ACTIVO"
        ));
        resUpdate.IsSuccess.Should().BeTrue();
        resUpdate.Value!.Name.Should().Be("MANTENIMIENTO GENERAL");
        resUpdate.Value.Order.Should().Be(25);

        // 4. Soft delete returning legacy message
        var delRes = await service.DeleteDepartmentLegacyAsync(resCreate.Value.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Inventario Eliminado.");

        // 5. Verify deleted in pick lookup
        var pick = await service.PickDepartmentsLegacyAsync("MANTENIMIENTO", 1);
        pick.Items.Should().BeEmpty();
    }
}
