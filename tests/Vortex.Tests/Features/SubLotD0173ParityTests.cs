using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0173ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = 1)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("ADMIN");

        return new WorkshopService(
            db,
            pp.Object,
            tenantMock.Object,
            new Mock<IValidator<CreateMaintenanceRoutinePlanRequest>>().Object,
            new Mock<IValidator<CreateWorkshopStandardTaskRequest>>().Object,
            new Mock<IValidator<CreateWorkshopAppointmentRequest>>().Object,
            new Mock<IValidator<CreateExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<AuthorizeExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<StartWorkshopTaskTimeLogRequest>>().Object);
    }

    private static GeographicTerritoryService CreateGeoService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<GeographicTerritoryService>.Instance);

    private static PayrollCompensationService CreatePayrollService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcMttoTareaPreventivo_SavesTask_ManagesActionDetailsUppercase_DeletesAndReopensOrder()
    {
        using var db = CreateDb("D0173_MttoTareaPreventivo_Tests");
        var service = CreateWorkshopService(db);

        // Save preventive task
        var saveRes = await service.SaveWorkshopPreventiveTaskLegacyAsync(new SaveWorkshopPreventiveTaskLegacyDto(
            0, 1, "TALLER1", "Cambio de Aceite 15W40", "Preventivo motor", "ACTIVO",
            5000, 200, 15000, 600, 1000, 40, 500, 20, true, true, 10, 4, "PRE-01", 2, "KM"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Message.Should().Contain($"<b>{saveRes.Value.Id}</b> fue Agregado!.");

        // Add action detail -> Observaciones must be uppercased
        var detRes = await service.AddWorkshopTaskActionDetailLegacyAsync(new SaveWorkshopTaskActionDetailLegacyDto(
            1, "TALLER1", saveRes.Value.Id, 10, 4, "drenar carter y cambiar filtro", 1.5m, 2.0m));
        detRes.IsSuccess.Should().BeTrue();
        detRes.Value.Observaciones.Should().Be("DRENAR CARTER Y CAMBIAR FILTRO");

        var listDet = await service.ListWorkshopTaskActionDetailsLegacyAsync(1, saveRes.Value.Id);
        listDet.Value.Should().HaveCount(1);

        // Delete detail & reopen order rules
        var delDet = await service.DeleteWorkshopTaskActionDetailLegacyAsync(1, detRes.Value.Id, "TALLER1");
        delDet.IsSuccess.Should().BeTrue();

        var reopenBlocked = await service.ReopenWorkshopOrderLegacyAsync(new ReopenWorkshopOrderLegacyDto(1, "TALLER1", 900, true));
        reopenBlocked.IsSuccess.Should().BeFalse();
        reopenBlocked.Error.Should().Be("No pudo Ser Cancelado Revise no Tenga Tareas Iniciadas");

        var reopenOk = await service.ReopenWorkshopOrderLegacyAsync(new ReopenWorkshopOrderLegacyDto(1, "TALLER1", 900, false));
        reopenOk.IsSuccess.Should().BeTrue();
        reopenOk.Value.Message.Should().Be("la orden fue abierta Correctamente.");

        var delTask = await service.DeleteWorkshopPreventiveTaskLegacyAsync(1, saveRes.Value.Id, "TALLER1");
        delTask.Value.Should().Be("Registro Eliminado Correctamente.");
    }

    [Fact]
    public async Task AbcMunicipios_UppercasesName_SavesUpdatesAndDeletesMunicipality()
    {
        using var db = CreateDb("D0173_Municipios_Tests");
        db.StateProvinces.Add(new StateProvinceRecord
        {
            Id = 19,
            CompanyId = 1,
            CountryId = 1,
            CountryCode = "MEX",
            Name = "NUEVO LEON",
            SatStateCode = "NLE",
            IsActive = true
        });
        await db.SaveChangesAsync();

        var service = CreateGeoService(db);

        var statesRes = await service.GetLegacyStateOptionsAsync(1);
        statesRes.IsSuccess.Should().BeTrue();
        statesRes.Value.Should().ContainSingle(s => s.Id == 19 && s.Name == "NUEVO LEON");

        var saveRes = await service.SaveLegacyMunicipalityAsync(new SaveLegacyMunicipalityRequest(
            0, 1, 19, "039", "Monterrey Centro", "ADMIN"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Name.Should().Be("MONTERREY CENTRO");
        saveRes.Value.Message.Should().Be("El registro fue guardado!.");

        var updMissing = await service.SaveLegacyMunicipalityAsync(new SaveLegacyMunicipalityRequest(
            9999, 1, 19, "039", "Apodaca", "ADMIN"));
        updMissing.IsSuccess.Should().BeFalse();
        updMissing.Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var delRes = await service.DeleteLegacyMunicipalityAsync(saveRes.Value.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("El registro fue Eliminado!.");
    }

    [Fact]
    public async Task AbcNominaAguinaldoTesoreriaFiscal_EnforcesFiniquitoBajioAndReferenceRules_GeneratesLayoutAndPolicy()
    {
        using var db = CreateDb("D0173_AguinaldoFiscal_Tests");
        db.PayrollAguinaldoTreasuryDepositLegacyRecords.AddRange(
            new PayrollAguinaldoTreasuryDepositLegacyRecord
            {
                Id = 1, CompanyId = 1, IdRecibo = 101, Trabajador = "JUAN PEREZ",
                IdBanco = 30, BancoNombre = "BANBAJIO", Periodo = "AG-2026", NoNomina = 1,
                ImporteNeto = 5400.00m, FechaAplicacion = DateTime.UtcNow.Date, EsFiniquito = true, EsFiscal = true
            },
            new PayrollAguinaldoTreasuryDepositLegacyRecord
            {
                Id = 2, CompanyId = 1, IdRecibo = 102, Trabajador = "ANA LOPEZ",
                IdBanco = 12, BancoNombre = "BBVA", Periodo = "AG-2026", NoNomina = 1,
                ImporteNeto = 6200.00m, FechaAplicacion = DateTime.UtcNow.Date, EsFiniquito = true, EsFiscal = true
            });
        await db.SaveChangesAsync();

        var service = CreatePayrollService(db);

        // Multiple finiquitos blocked (-4)
        var twoFiniquitos = await service.GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(true,
            new GenerateAguinaldoTreasuryDepositLegacyRequest(1, "TES1", 5, null, null, new[] { 101, 102 }));
        twoFiniquitos.IsSuccess.Should().BeFalse();
        twoFiniquitos.ErrorCode.Should().Be("-4");

        // Bajio requires consecutive (-5)
        var bajioNoConsec = await service.GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(true,
            new GenerateAguinaldoTreasuryDepositLegacyRequest(1, "TES1", 5, null, null, new[] { 101 }));
        bajioNoConsec.IsSuccess.Should().BeFalse();
        bajioNoConsec.ErrorCode.Should().Be("-5");

        // Success layout archives AGUINALDO
        var layoutOk = await service.GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(true,
            new GenerateAguinaldoTreasuryDepositLegacyRequest(1, "TES1", 5, "01", null, new[] { 101 }));
        layoutOk.IsSuccess.Should().BeTrue();
        layoutOk.Value.TipoTesoreria.Should().Be("AGUINALDO");
        (await db.PayrollTreasuryLayoutHistoryLegacyRecords.CountAsync()).Should().Be(1);

        // Assign reference generates policy, second assign updates reference (-3)
        var refRes = await service.SaveAguinaldoTreasuryReferenceLegacyAsync(true,
            new SaveAguinaldoTreasuryReferenceLegacyRequest(1, "TES1", "REF-FISCAL-01", new[] { 1 }));
        refRes.IsSuccess.Should().BeTrue();
        refRes.Value.Message.Should().Contain("Se generó la poliza con ID:");

        var updRef = await service.SaveAguinaldoTreasuryReferenceLegacyAsync(true,
            new SaveAguinaldoTreasuryReferenceLegacyRequest(1, "TES1", "REF-FISCAL-02", new[] { 1 }));
        updRef.Value.ResultCode.Should().Be(-3);
        updRef.Value.Message.Should().Be("Se actualizó la referencia");
    }

    [Fact]
    public async Task AbcNominaAguinaldoTesoreriaNoFiscal_GeneratesLayout_UpdatesReferencesAndBlocksStampedReferenceDeletion()
    {
        using var db = CreateDb("D0173_AguinaldoNoFiscal_Tests");
        db.PayrollAguinaldoTreasuryDepositLegacyRecords.AddRange(
            new PayrollAguinaldoTreasuryDepositLegacyRecord
            {
                Id = 10, CompanyId = 1, IdRecibo = 201, Trabajador = "CARLOS RUIZ",
                IdBanco = 12, BancoNombre = "BBVA", Periodo = "AG-NF-2026", NoNomina = 2,
                ImporteNeto = 3800.00m, FechaAplicacion = DateTime.UtcNow.Date, EsFiscal = false, EsTimbrado = true
            },
            new PayrollAguinaldoTreasuryDepositLegacyRecord
            {
                Id = 11, CompanyId = 1, IdRecibo = 202, Trabajador = "SOFIA DIAZ",
                IdBanco = 12, BancoNombre = "BBVA", Periodo = "AG-NF-2026", NoNomina = 2,
                ImporteNeto = 4100.00m, FechaAplicacion = DateTime.UtcNow.Date, EsFiscal = false, EsTimbrado = false
            });
        await db.SaveChangesAsync();

        var service = CreatePayrollService(db);

        var layoutOk = await service.GenerateAguinaldoTreasuryDepositLayoutLegacyAsync(false,
            new GenerateAguinaldoTreasuryDepositLegacyRequest(1, "TES2", 8, null, null, new[] { 201, 202 }));
        layoutOk.IsSuccess.Should().BeTrue();
        layoutOk.Value.TipoTesoreria.Should().Be("AGUINALDONOFISCAL");

        var refRes = await service.SaveAguinaldoTreasuryReferenceLegacyAsync(false,
            new SaveAguinaldoTreasuryReferenceLegacyRequest(1, "TES2", "REF-NF-01", new[] { 10, 11 }));
        refRes.IsSuccess.Should().BeTrue();
        refRes.Value.Message.Should().Be("Se generó la poliza.");

        // Stamped deposit blocks reference deletion (-1)
        var delStampedRef = await service.DeleteAguinaldoTreasuryReferenceLegacyAsync(false, 1, 10, "TES2");
        delStampedRef.IsSuccess.Should().BeFalse();
        delStampedRef.ErrorCode.Should().Be("-1");
        delStampedRef.Error.Should().Be("No se puede eliminar una referencia para un pago timbrado.");

        // Non-stamped allows reference deletion then deposit deletion
        var delRefOk = await service.DeleteAguinaldoTreasuryReferenceLegacyAsync(false, 1, 11, "TES2");
        delRefOk.IsSuccess.Should().BeTrue();

        var delDepositOk = await service.DeleteAguinaldoTreasuryDepositLegacyAsync(false, 1, 11, "TES2");
        delDepositOk.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcNominaBono_ManagesCategoriesAndPositionBonuses()
    {
        using var db = CreateDb("D0173_NominaBono_Tests");
        var service = CreatePayrollService(db);

        var catSave = await service.SavePayrollCategoryLegacyAsync(new SavePayrollCategoryLegacyRequest(
            0, 1, "RH1", "OPERADOR TRACTOCAMION", 2, 485.5000m, 3400.00m, 14500.00m));
        catSave.IsSuccess.Should().BeTrue();
        catSave.Value.Message.Should().Be("Se ha guardado el registro.");

        var bonusSave = await service.SavePayrollCategoryBonusLegacyAsync(new SavePayrollCategoryBonusLegacyRequest(
            0, 1, "RH1", catSave.Value.Id, 15, "BONO DE PRODUCTIVIDAD", 750.00m));
        bonusSave.IsSuccess.Should().BeTrue();
        bonusSave.Value.Message.Should().Be("Se ha guardado el registro.");

        var bonuses = await service.ListPayrollCategoryBonusesLegacyAsync(1, catSave.Value.Id);
        bonuses.Value.Should().ContainSingle(b => b.Importe == 750.00m && b.ConceptoNombre == "BONO DE PRODUCTIVIDAD");

        var delBonus = await service.DeletePayrollCategoryBonusLegacyAsync(1, bonusSave.Value.Id, "RH1");
        delBonus.IsSuccess.Should().BeTrue();
        delBonus.Value.Should().Be("Se ha eliminado el registro.");

        var delCat = await service.DeletePayrollCategoryLegacyAsync(1, catSave.Value.Id, "RH1");
        delCat.IsSuccess.Should().BeTrue();
    }
}
