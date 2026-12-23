using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0189ParityTests
{
    private const int TenantA = 101;
    private const int TenantB = 202;

    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static SystemAdministrationService CreateSysAdminService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static SavingsAndLoansService CreateSavingsService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

    private static SpecializedOperationsPayrollService CreateSpecPayrollService(VortexDbContext db) =>
        new(db);

    private static GeneralLedgerService CreateGeneralLedgerService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateJournalEntryCommand>>(),
            Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(),
            Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(),
            Mock.Of<IValidator<GenerateDiotLayoutCommand>>());

    [Fact]
    public async Task AbcPerfiles_PasswordPolicyValidation_BranchPermissionsReplace_AndTenantIsolation()
    {
        await using var db = CreateDb("d0189_perfiles");
        var service = CreateSysAdminService(db);

        var invalidCompany = await service.GetLegacyProfilesAsync(0, null);
        invalidCompany.IsSuccess.Should().BeFalse();

        var tooComplex = await service.SaveLegacyProfileAsync(new SaveSecurityProfileLegacyRequest(
            0, TenantA, "PRF01", "Tráfico Supervisor", "Control de despacho", "GERENCIAL",
            6, 3, 2, 2, 1, 30, false, Array.Empty<SaveSecurityProfilePermissionItemRequest>(), "ADMIN"));
        tooComplex.IsSuccess.Should().BeFalse();

        var created = await service.SaveLegacyProfileAsync(new SaveSecurityProfileLegacyRequest(
            0, TenantA, "PRF01", "Tráfico Supervisor", "Control de despacho", "GERENCIAL",
            8, 1, 1, 1, 1, 45, true,
            new[]
            {
                new SaveSecurityProfilePermissionItemRequest(10, 1, "Orden de Servicio", true, true, false),
                new SaveSecurityProfilePermissionItemRequest(11, 1, "Liquidación", true, false, false)
            },
            "ADMIN"));

        created.IsSuccess.Should().BeTrue();
        created.Value.LegacyMessage.Should().Be("El Perfil Tráfico Supervisor fue Agregado!.");
        created.Value.MinPasswordLength.Should().Be(8);
        created.Value.PasswordExpiryDays.Should().Be(45);
        created.Value.Permissions.Should().HaveCount(2);

        var updated = await service.SaveLegacyProfileAsync(new SaveSecurityProfileLegacyRequest(
            created.Value.Id, TenantA, "PRF01", "Tráfico Supervisor", "Actualizado", "GERENCIAL",
            10, 2, 2, 2, 1, 60, true,
            new[] { new SaveSecurityProfilePermissionItemRequest(12, 1, "Facturación", true, true, true) },
            "ADMIN"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value.LegacyMessage.Should().Be("El Perfil Tráfico Supervisor fue Actualizado!.");
        updated.Value.Permissions.Should().ContainSingle(p => p.ModuleNodeId == 12 && p.CanDelete);

        var assigned = await service.AssignProfileBranchPermissionsLegacyAsync(new AssignProfileBranchPermissionsLegacyRequest(
            TenantA, created.Value.Id, 20, 2, true, true, false,
            new[] { new SaveSecurityProfilePermissionItemRequest(21, 2, "Taller Preventivo", true, true, false) },
            "ADMIN"));
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value.Permissions.Should().HaveCount(2);

        var tenantBIsolation = await service.GetLegacyProfilesAsync(TenantB, null);
        tenantBIsolation.Value.Should().BeEmpty();

        var deleted = await service.DeleteLegacyProfileAsync(TenantA, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        (await service.GetLegacyProfilesAsync(TenantA, null)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcPeriodoCajaAhorro_DefaultCerrada_SingleOpenLock_AndModificableLock()
    {
        await using var db = CreateDb("d0189_caja");
        var service = CreateSavingsService(db);

        var missingCommittee = await service.SaveSavingsPeriodLegacyAsync(new SaveSavingsPeriodLegacyRequest(
            0, TenantA, "CA-2026", "Caja 2026",
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
            5000m, 12m, "", "TES01", "COM01", null, "RH"));
        missingCommittee.IsSuccess.Should().BeFalse();

        var p1 = await service.SaveSavingsPeriodLegacyAsync(new SaveSavingsPeriodLegacyRequest(
            0, TenantA, "CA-2026-A", "Caja 2026 A",
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 5, 0, 0, 0, DateTimeKind.Utc),
            4000m, 10m, "PRES01", "TES01", "COM01", null, "RH"));
        p1.IsSuccess.Should().BeTrue();
        p1.Value.Status.Should().Be("CERRADA");
        p1.Value.LegacyMessage.Should().Contain("fue Agregado!.");

        var opened1 = await service.UpdateSavingsPeriodStatusLegacyAsync(
            new UpdateSavingsPeriodStatusLegacyRequest(p1.Value.Id, TenantA, "ABIERTA", "RH"));
        opened1.IsSuccess.Should().BeTrue();
        opened1.Value.Status.Should().Be("ABIERTA");
        opened1.Value.LegacyMessage.Should().Be("Cambio de estatus exitoso.");

        var p2 = await service.SaveSavingsPeriodLegacyAsync(new SaveSavingsPeriodLegacyRequest(
            0, TenantA, "CA-2026-B", "Caja 2026 B",
            new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            4500m, 12m, "PRES01", "TES01", "COM01", null, "RH"));
        p2.IsSuccess.Should().BeTrue();

        var blockedOpen = await service.UpdateSavingsPeriodStatusLegacyAsync(
            new UpdateSavingsPeriodStatusLegacyRequest(p2.Value.Id, TenantA, "ABIERTA", "RH"));
        blockedOpen.IsSuccess.Should().BeFalse();
        blockedOpen.Error.Should().Be("Para abrir la caja debe cerrar la anterior.");

        // Tenant B is unaffected by Tenant A open cycle
        var pTenantB = await service.SaveSavingsPeriodLegacyAsync(new SaveSavingsPeriodLegacyRequest(
            0, TenantB, "CA-2026-B1", "Caja B1",
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            3000m, 9m, "PRESB", "TESB", "COMB", null, "RHB"));
        var openTenantB = await service.UpdateSavingsPeriodStatusLegacyAsync(
            new UpdateSavingsPeriodStatusLegacyRequest(pTenantB.Value.Id, TenantB, "ABIERTA", "RHB"));
        openTenantB.IsSuccess.Should().BeTrue();

        // Enroll worker in P1 => locks financial fields (Modificable = false) and prevents delete
        db.EmployeeSavingsAccounts.Add(new EmployeeSavingsAccount
        {
            CompanyId = TenantA,
            AccountNumber = "AH-001",
            EmployeeId = 77,
            EmployeeFullName = "Operador Prueba",
            SavingsCycleId = p1.Value.Id
        });
        await db.SaveChangesAsync();

        var lockedEdit = await service.SaveSavingsPeriodLegacyAsync(new SaveSavingsPeriodLegacyRequest(
            p1.Value.Id, TenantA, "CA-2026-A", "Caja 2026 A",
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 7, 5, 0, 0, 0, DateTimeKind.Utc),
            6500m, 10m, "PRES01", "TES01", "COM01", "Cambio monto", "RH"));
        lockedEdit.IsSuccess.Should().BeFalse();

        var blockedDelete = await service.DeleteSavingsPeriodLegacyAsync(TenantA, p1.Value.Id, "RH");
        blockedDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcPeriodoNominaAmarradores_CrudDuplicateAndReceiptDeleteGuard()
    {
        await using var db = CreateDb("d0189_amarradores");
        var service = CreateSpecPayrollService(db);

        var created = await service.SaveCargoLashingPeriodLegacyAsync(new SaveSpecializedPayrollPeriodLegacyRequest(
            0, TenantA, "Semana 15 Amarradores", 15, 2026,
            new DateTime(2026, 4, 6), new DateTime(2026, 4, 12), "ABIERTO", "NOMINA"));
        created.IsSuccess.Should().BeTrue();
        created.Value.LegacyMessage.Should().Be($"El registro {created.Value.Id} fue actualizado!.");

        var dup = await service.SaveCargoLashingPeriodLegacyAsync(new SaveSpecializedPayrollPeriodLegacyRequest(
            0, TenantA, "Semana 15 Dup", 15, 2026,
            new DateTime(2026, 4, 6), new DateTime(2026, 4, 12), "ABIERTO", "NOMINA"));
        dup.IsSuccess.Should().BeFalse();

        db.CargoLashingPayrollReceipts.Add(new CargoLashingPayrollReceipt
        {
            CompanyId = TenantA,
            PeriodId = created.Value.Id,
            WorkerId = 501,
            WorkerName = "Amarrador Uno",
            EmployeeNumber = "E501",
            ReceiptDate = new DateTime(2026, 4, 12)
        });
        await db.SaveChangesAsync();

        var blockedDelete = await service.DeleteCargoLashingPeriodLegacyAsync(TenantA, created.Value.Id, "NOMINA");
        blockedDelete.IsSuccess.Should().BeFalse();

        var p2 = await service.SaveCargoLashingPeriodLegacyAsync(new SaveSpecializedPayrollPeriodLegacyRequest(
            0, TenantA, "Semana 16 Amarradores", 16, 2026,
            new DateTime(2026, 4, 13), new DateTime(2026, 4, 19), "CERRADO", "NOMINA"));
        p2.IsSuccess.Should().BeTrue();

        var del = await service.DeleteCargoLashingPeriodLegacyAsync(TenantA, p2.Value.Id, "NOMINA");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Registro Eliminado.");
    }

    [Fact]
    public async Task AbcPeriodoNominaEscuelita_CrudDateValidationAndTenantIsolation()
    {
        await using var db = CreateDb("d0189_escuelita");
        var service = CreateSpecPayrollService(db);

        var badDates = await service.SaveOperatorSchoolPeriodLegacyAsync(new SaveSpecializedPayrollPeriodLegacyRequest(
            0, TenantA, "Invalido", 1, 2026,
            new DateTime(2026, 5, 10), new DateTime(2026, 5, 1), "ABIERTO", "ACAD"));
        badDates.IsSuccess.Should().BeFalse();

        var saved = await service.SaveOperatorSchoolPeriodLegacyAsync(new SaveSpecializedPayrollPeriodLegacyRequest(
            0, TenantA, "Semana 19 Escuelita", 19, 2026,
            new DateTime(2026, 5, 4), new DateTime(2026, 5, 10), "ABIERTO", "ACAD"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.PeriodFolio.Should().Be("ESC-2026-P19");

        var listB = await service.GetOperatorSchoolPeriodsLegacyAsync(TenantB, 2026);
        listB.Value.Should().BeEmpty();

        var closed = await service.SaveOperatorSchoolPeriodLegacyAsync(new SaveSpecializedPayrollPeriodLegacyRequest(
            saved.Value.Id, TenantA, "Semana 19 Escuelita Cerrada", 19, 2026,
            new DateTime(2026, 5, 4), new DateTime(2026, 5, 10), "CERRADO", "ACAD"));
        closed.IsSuccess.Should().BeTrue();
        closed.Value.Status.Should().Be("CERRADO");

        var del = await service.DeleteOperatorSchoolPeriodLegacyAsync(TenantA, saved.Value.Id, "ACAD");
        del.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcPeriodosContabilidadAndContables_LegacyValidations_Extraordinary13_AndTop13Query()
    {
        await using var db = CreateDb("d0189_contabilidad");
        var service = CreateGeneralLedgerService(db);

        var badDates = await service.SaveAccountingPeriodControlLegacyAsync(new SaveAccountingPeriodControlLegacyRequest(
            0, TenantA, 4, 2026,
            new DateTime(2026, 4, 30, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            true, false, "Abrir", DateTime.UtcNow, null, true, true, true, false, false, "CONTADOR"));
        badDates.IsSuccess.Should().BeFalse();
        badDates.Error.Should().Be("La Fecha Fin debe ser mayor a la Fecha Inicio del periodo");

        var missingOpenDate = await service.SaveAccountingPeriodControlLegacyAsync(new SaveAccountingPeriodControlLegacyRequest(
            0, TenantA, 4, 2026,
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 30, 0, 0, 0, DateTimeKind.Utc),
            true, false, "Abrir", null, null, true, true, true, false, false, "CONTADOR"));
        missingOpenDate.IsSuccess.Should().BeFalse();
        missingOpenDate.Error.Should().Be("Debe seleccionar la fecha Abierto del periodo");

        var opened = await service.SaveAccountingPeriodControlLegacyAsync(new SaveAccountingPeriodControlLegacyRequest(
            0, TenantA, 4, 2026,
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 30, 0, 0, 0, DateTimeKind.Utc),
            true, true, "Abrir", new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc), null,
            true, true, false, false, false, "CONTADOR"));
        opened.IsSuccess.Should().BeTrue();
        opened.Value.Status.Should().Be("ABIERTO");
        opened.Value.RecalculateRequested.Should().BeTrue();
        opened.Value.RecalculatedBy.Should().Be("CONTADOR");
        opened.Value.AllowIncomeVouchers.Should().BeFalse();

        // Closing period requires ClosedAtUtc
        var missingCloseDate = await service.SaveAccountingPeriodControlLegacyAsync(new SaveAccountingPeriodControlLegacyRequest(
            opened.Value.Id, TenantA, 4, 2026,
            new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2026, 4, 30, 0, 0, 0, DateTimeKind.Utc),
            true, false, "Cerrar", new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc), null,
            true, true, false, false, false, "CONTADOR"));
        missingCloseDate.IsSuccess.Should().BeFalse();
        missingCloseDate.Error.Should().Be("Debe seleccionar la fecha Cerrado del periodo");

        // Extraordinary period 13 works even with null dates and locks Recalculate reset when false
        var extra = await service.SaveAccountingPeriodControlLegacyAsync(new SaveAccountingPeriodControlLegacyRequest(
            0, TenantA, 1, 2026, null, null,
            true, false, "Cerrar", null, new DateTime(2026, 12, 31, 23, 0, 0, DateTimeKind.Utc),
            true, true, true, true, true, "AUDITOR"));
        extra.IsSuccess.Should().BeTrue();
        extra.Value.PeriodNumber.Should().Be(13);
        extra.Value.IsExtraordinaryPeriod.Should().BeTrue();
        extra.Value.Status.Should().Be("CERRADO");

        // Seed extra year > current year to verify usp_Master_ContabilidadElectronicaPeriodoContabilidad_List filter (ejercicio <= current year & top 13)
        db.AccountingPeriods.Add(new AccountingPeriod
        {
            CompanyId = TenantA,
            FiscalYear = DateTime.UtcNow.Year + 2,
            PeriodNumber = 1,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow,
            Status = "ABIERTO"
        });
        await db.SaveChangesAsync();

        var electronic = await service.GetElectronicAccountingPeriodsLegacyAsync(TenantA, null, null);
        electronic.IsSuccess.Should().BeTrue();
        electronic.Value.Should().HaveCount(2);
        electronic.Value.Should().OnlyContain(p => p.FiscalYear <= DateTime.UtcNow.Year);

        var deleted = await service.DeleteAccountingPeriodControlLegacyAsync(TenantA, extra.Value.Id, "AUDITOR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro Eliminado");
        (await service.GetAccountingPeriodsControlLegacyAsync(TenantA, 2026, 13)).Value.Should().BeEmpty();
    }
}
