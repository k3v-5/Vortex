using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class SubLotD0174ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"{name}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options);
        PayrollIncidentsCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        PayrollFiscalCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        return db;
    }

    private static PayrollIncidentsService CreateIncidentsService(VortexDbContext db) =>
        new(db, Array.Empty<IPayrollIncidentsPolicy>());

    private static PayrollFiscalService CreateFiscalService(VortexDbContext db) =>
        new(db, new List<IPayrollFiscalPolicy>
        {
            new PayrollFiscalDefaultPolicy(),
            new PayrollFiscalSpecializedPolicy()
        });

    [Fact]
    public async Task AbcNominaBonosDescuentosIndividuales_ValidatesPeriodDatesWeeksAmount_SavesUpdatesAndDeletes()
    {
        using var db = CreateDb("D0174_IndividualBonusDeductions");
        var service = CreateIncidentsService(db);

        // Tenant guard
        var noTenant = await service.GetIndividualBonusDeductionByIdLegacyAsync(0, 1, 1);
        noTenant.IsSuccess.Should().BeFalse();
        noTenant.Error.Should().Be("Empresa requerida.");

        // Missing period guard
        var missingPeriod = await service.SaveIndividualBonusDeductionLegacyAsync(new SaveIndividualBonusDeductionLegacyRequest(
            0, 1, "NOMINA1", 105, true, 0, 12, "Bono Puntualidad", "Test", 500m, 500m, 1, 1, null, null, null));
        missingPeriod.IsSuccess.Should().BeFalse();
        missingPeriod.Error.Should().Be("Debe seleccionar un periodo para poder continuar.");

        // Missing dates guard
        var missingDates = await service.SaveIndividualBonusDeductionLegacyAsync(new SaveIndividualBonusDeductionLegacyRequest(
            0, 1, "NOMINA1", 105, false, 0, 12, "Bono Puntualidad", "Test", 500m, 1000m, 1, 1, null, null, null));
        missingDates.IsSuccess.Should().BeFalse();
        missingDates.Error.Should().Be("Debe seleccionar fecha inicio y fecha fin para poder continuar.");

        // Mismatched weeks * weekly amount vs total amount (2 weeks * 500 = 1000 != 1250)
        var mismatch = await service.SaveIndividualBonusDeductionLegacyAsync(new SaveIndividualBonusDeductionLegacyRequest(
            0, 1, "NOMINA1", 105, false, 0, 12, "Descuento Caja", "Prestamo", 500m, 1250m, 2, 2,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 15), null));
        mismatch.IsSuccess.Should().BeFalse();
        mismatch.Error.Should().Be("El número de semanas por el importe no corresponde con el importe total registrado, favor de verificarlo");

        // Valid save (2 weeks * 500 = 1000)
        var saved = await service.SaveIndividualBonusDeductionLegacyAsync(new SaveIndividualBonusDeductionLegacyRequest(
            0, 1, "NOMINA1", 105, false, 0, 12, "Descuento Caja", "Prestamo personal", 500m, 1000m, 2, 2,
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 15), 2104));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Se ha guardado el registro.");
        saved.Value.TipoAgregado.Should().Be("MANUAL");
        saved.Value.Estatus.Should().Be("ACTIVO");

        // Cross-tenant isolation check
        var otherCompanyGet = await service.GetIndividualBonusDeductionByIdLegacyAsync(2, saved.Value.Id, 2);
        otherCompanyGet.IsSuccess.Should().BeFalse();

        // Update accounting account
        var accountUpdated = await service.UpdateIndividualBonusAccountLegacyAsync(
            new UpdateIndividualBonusAccountRequest(1, "CONTA1", saved.Value.Id, 2, 4109));
        accountUpdated.IsSuccess.Should().BeTrue();
        accountUpdated.Value.IdCuentaContable.Should().Be(4109);

        // Suspend & reactivate toggle
        var suspended = await service.SuspendOrReactivateIndividualBonusDeductionLegacyAsync(1, saved.Value.Id, 105, "NOMINA1");
        suspended.IsSuccess.Should().BeTrue();
        suspended.Value.Should().Be("Se Suspendió/Reactivo correctamente");
        (await service.GetIndividualBonusDeductionByIdLegacyAsync(1, saved.Value.Id, 2)).Value.Estatus.Should().Be("SUSPENDIDO");

        var reactivated = await service.SuspendOrReactivateIndividualBonusDeductionLegacyAsync(1, saved.Value.Id, 105, "NOMINA1");
        reactivated.IsSuccess.Should().BeTrue();
        (await service.GetIndividualBonusDeductionByIdLegacyAsync(1, saved.Value.Id, 2)).Value.Estatus.Should().Be("ACTIVO");

        // Soft delete
        var deleted = await service.DeleteIndividualBonusDeductionLegacyAsync(1, saved.Value.Id, 2, "NOMINA1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó correctamente");
        (await service.GetIndividualBonusDeductionByIdLegacyAsync(1, saved.Value.Id, 2)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcNominaCalculadoraSueldos_ReturnsSeniorityPeriodInfo_AndSimulatesDirectAndGrossUp()
    {
        using var db = CreateDb("D0174_SalaryCalculator");
        var service = CreateFiscalService(db);

        var seniority = await service.GetSeniorityTableInfoLegacyAsync(
            1, new DateTime(2023, 1, 10), new DateTime(2026, 6, 15));
        seniority.SeniorityYears.Should().Be(3);
        seniority.DiasAguinaldo.Should().Be(15);
        seniority.DiasVacaciones.Should().BeGreaterThanOrEqualTo(12);
        seniority.PorcentajePrimaVacacional.Should().Be(25m);
        seniority.FactorIntegracion.Should().BeGreaterThan(1.04m);
        seniority.PorcentajeIsn.Should().Be(3.00m);

        var periodInfo = await service.GetPeriodTypeInfoLegacyAsync(
            1, "Quincenal", new DateTime(2026, 6, 15));
        periodInfo.PeriodType.Should().Be("Biweekly");
        periodInfo.DiasPeriodo.Should().Be(15);
        periodInfo.UmaDaily.Should().Be(117.89m);
        periodInfo.IngresoLabel.Should().Be("Ingreso QUINCENAL Bruto:");

        var directSim = await service.SimulateSalaryCalculatorLegacyAsync(new SalaryCalculatorLegacyRequest(
            1, "Quincenal", new DateTime(2023, 1, 10), new DateTime(2026, 6, 15), 15000m, false, 0m));
        directSim.GrossAmount.Should().Be(15000m);
        directSim.NetAmount.Should().BeGreaterThan(0m).And.BeLessThan(15000m);
        directSim.DailySalarySd.Should().Be(1000.00m);
        directSim.IntegratedDailySalarySdi.Should().BeGreaterThan(1000.00m);
        directSim.EmployerIsnAmount.Should().Be(450.00m);

        var grossUpSim = await service.SimulateSalaryCalculatorLegacyAsync(new SalaryCalculatorLegacyRequest(
            1, "Quincenal", new DateTime(2023, 1, 10), new DateTime(2026, 6, 15), 0m, true, 12000m));
        grossUpSim.GrossAmount.Should().BeGreaterThan(12000m);
        grossUpSim.NetAmount.Should().BeApproximately(12000m, 5.0m);
    }

    [Fact]
    public async Task AbcNominaCargaLayoutConceptos_ValidatesAndUploads_ListsTogglesAndDeletes()
    {
        using var db = CreateDb("D0174_OrdinaryConceptLayout");
        var service = CreateIncidentsService(db);

        // Missing period & missing dates guards
        var missingPeriod = await service.UploadPayrollConceptLayoutLegacyAsync("ORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "USER1", "PERIODO", 0, 1, null, null, "conceptos.xlsx", []));
        missingPeriod.IsSuccess.Should().BeFalse();
        missingPeriod.Error.Should().Be("Debe seleccionar un periodo para poder subir el layout");

        var missingDates = await service.UploadPayrollConceptLayoutLegacyAsync("ORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "USER1", "FECHA", 0, 1, null, null, "conceptos.xlsx", []));
        missingDates.IsSuccess.Should().BeFalse();
        missingDates.Error.Should().Be("Debe seleccionar fecha inicio y fecha fin para poder subir el layout");

        // Row validation error report (no partial save)
        var invalidRows = await service.UploadPayrollConceptLayoutLegacyAsync("ORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "USER1", "PERIODO", 202612, 1, null, null, "conceptos.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("JUAN PEREZ", 1, "BONO", "PERCEPCION", 850m, null),
                new PayrollLayoutRowInputLegacyDto("", 1, "DESCUENTO", "DEDUCCION", 0m, null)
            ]));
        invalidRows.IsSuccess.Should().BeTrue();
        invalidRows.Value.Success.Should().BeFalse();
        invalidRows.Value.RowErrors.Should().ContainSingle(e => e.RowNumber == 2);

        // Valid upload
        var upload = await service.UploadPayrollConceptLayoutLegacyAsync("ORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "USER1", "PERIODO", 202612, 1, null, null, "conceptos_q12.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("JUAN PEREZ", 1, "BONO", "PERCEPCION", 850m, "REF-1"),
                new PayrollLayoutRowInputLegacyDto("MARIA LOPEZ", 1, "CAJA", "DEDUCCION", 300m, "REF-2")
            ]));
        upload.IsSuccess.Should().BeTrue();
        upload.Value.Success.Should().BeTrue();
        upload.Value.TotalInsertado.Should().Be(2);
        upload.Value.Message.Should().Be("Se registraron 2 conceptos");

        // List details + toggle + delete detail + delete header
        var details = await service.ListPayrollLayoutDetailsLegacyAsync("ORDINARY", 1, upload.Value.LayoutId, "MARIA", null, null);
        details.IsSuccess.Should().BeTrue();
        details.Value.Should().ContainSingle(d => d.Trabajador == "MARIA LOPEZ");

        var toggled = await service.TogglePayrollLayoutDetailEnabledLegacyAsync(1, details.Value[0].Id, false, "USER1");
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value.IsEnabled.Should().BeFalse();

        var delDetail = await service.DeletePayrollLayoutDetailLegacyAsync("ORDINARY", 1, details.Value[0].Id, "USER1");
        delDetail.IsSuccess.Should().BeTrue();
        (await service.ListPayrollLayoutHeadersLegacyAsync("ORDINARY", 1)).Value.Should().ContainSingle();

        var delHeader = await service.DeletePayrollLayoutHeaderLegacyAsync("ORDINARY", 1, upload.Value.LayoutId, "USER1");
        delHeader.IsSuccess.Should().BeTrue();
        delHeader.Value.Should().Be("Se eliminó correctamente la carga Layout");
        (await service.ListPayrollLayoutHeadersLegacyAsync("ORDINARY", 1)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaCargaLayoutExtraOrdinario_PreventsDuplicatePeriod_AndAutoDeletesEmptyHeader()
    {
        using var db = CreateDb("D0174_ExtraordinaryConceptLayout");
        var service = CreateIncidentsService(db);

        var firstUpload = await service.UploadPayrollConceptLayoutLegacyAsync("EXTRAORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "NOMINA1", "PERIODO", 202620, 99, null, null, "extra.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("CARLOS RUIZ", 99, "PTU", "PERCEPCION", 5200m, "EXT-01")
            ]));
        firstUpload.IsSuccess.Should().BeTrue();
        firstUpload.Value.Success.Should().BeTrue();
        firstUpload.Value.Message.Should().Be("Se registraron 1 conceptos");

        // Duplicate period rejected for same company
        var duplicate = await service.UploadPayrollConceptLayoutLegacyAsync("EXTRAORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "NOMINA1", "PERIODO", 202620, 99, null, null, "extra2.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("OTRO EMPLEADO", 99, "PTU", "PERCEPCION", 1000m, "EXT-02")
            ]));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("DUPLICATE_EXTRAORDINARY_PERIOD");
        duplicate.Error.Should().Be("El periodo seleccionado ya cuenta con un layout cargado.");

        // Tenant isolation: another company may still load the same period number
        var company2Upload = await service.UploadPayrollConceptLayoutLegacyAsync("EXTRAORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(2, "NOMINA2", "PERIODO", 202620, 99, null, null, "extra_c2.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("ANA GOMEZ", 99, "PTU", "PERCEPCION", 3100m, "EXT-C2")
            ]));
        company2Upload.IsSuccess.Should().BeTrue();

        // Deleting last remaining detail auto-deletes extraordinary header
        var details = await service.ListPayrollLayoutDetailsLegacyAsync("EXTRAORDINARY", 1, firstUpload.Value.LayoutId, null, 99, null);
        var delLastDetail = await service.DeletePayrollLayoutDetailLegacyAsync("EXTRAORDINARY", 1, details.Value[0].Id, "NOMINA1");
        delLastDetail.IsSuccess.Should().BeTrue();
        delLastDetail.Value.Should().Be("El concepto y el layout fueron eliminados exitosamente al no tener más registros.");
        (await service.ListPayrollLayoutHeadersLegacyAsync("EXTRAORDINARY", 1)).Value.Should().BeEmpty();

        // Period 202620 becomes available again once header was auto-deleted
        var reUpload = await service.UploadPayrollConceptLayoutLegacyAsync("EXTRAORDINARY",
            new UploadPayrollConceptLayoutLegacyRequest(1, "NOMINA1", "PERIODO", 202620, 99, null, null, "extra3.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("CARLOS RUIZ", 99, "PTU", "PERCEPCION", 5400m, "EXT-03")
            ]));
        reUpload.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcNominaCargaLayoutFonacot_RequiresFile_UploadsListsTogglesAndDeletes()
    {
        using var db = CreateDb("D0174_FonacotLayout");
        var service = CreateIncidentsService(db);

        // Missing file name guard
        var missingFile = await service.UploadPayrollConceptLayoutLegacyAsync("FONACOT",
            new UploadPayrollConceptLayoutLegacyRequest(1, "FONACOT_USER", "FONACOT", 202615, null, null, null, "  ",
            [
                new PayrollLayoutRowInputLegacyDto("LUIS VEGA", null, "FONACOT", "DEDUCCION", 420m, "CR-88991")
            ]));
        missingFile.IsSuccess.Should().BeFalse();
        missingFile.Error.Should().Be("Debe seleccionar un archivo para poder hacer la carga");

        // Valid upload
        var upload = await service.UploadPayrollConceptLayoutLegacyAsync("FONACOT",
            new UploadPayrollConceptLayoutLegacyRequest(1, "FONACOT_USER", "FONACOT", 202615, null, null, null, "fonacot_julio.csv",
            [
                new PayrollLayoutRowInputLegacyDto("LUIS VEGA", null, "FONACOT", "DEDUCCION", 420m, "CR-88991"),
                new PayrollLayoutRowInputLegacyDto("ELENA SOTO", null, "FONACOT", "DEDUCCION", 380m, "CR-88992")
            ]));
        upload.IsSuccess.Should().BeTrue();
        upload.Value.Success.Should().BeTrue();
        upload.Value.TotalInsertado.Should().Be(2);
        upload.Value.Message.Should().Be("Se registraron 2 conceptos");

        // Category isolation
        (await service.ListPayrollLayoutHeadersLegacyAsync("ORDINARY", 1)).Value.Should().BeEmpty();
        (await service.ListPayrollLayoutHeadersLegacyAsync("FONACOT", 1)).Value.Should().ContainSingle();

        // Cascade delete
        var deleted = await service.DeletePayrollLayoutHeaderLegacyAsync("FONACOT", 1, upload.Value.LayoutId, "FONACOT_USER");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó correctamente la carga Layout");
        (await service.ListPayrollLayoutHeadersLegacyAsync("FONACOT", 1)).Value.Should().BeEmpty();
    }
}
