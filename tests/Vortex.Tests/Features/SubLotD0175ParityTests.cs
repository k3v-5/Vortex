using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class SubLotD0175ParityTests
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

    private static PayrollCompensationService CreateCompensationService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcNominaCargaLayoutUSA_ValidatesExchangeRate_UploadsListsTogglesAndDeletes()
    {
        using var db = CreateDb("D0175_UsaLayout");
        var service = CreateIncidentsService(db);

        var noFx = await service.UploadPayrollUsaLayoutLegacyAsync(new UploadPayrollUsaLayoutLegacyRequest(
            1, "USAUSER", 0m, "nomina_usa.xlsx",
            [new PayrollLayoutRowInputLegacyDto("JOHN DOE", 10, "BONUS USD", "PERCEPCION", 120m, "USD-1")]));
        noFx.IsSuccess.Should().BeFalse();
        noFx.Error.Should().Be("Debe ingresar un Tipo de Cambio");

        var invalidRow = await service.UploadPayrollUsaLayoutLegacyAsync(new UploadPayrollUsaLayoutLegacyRequest(
            1, "USAUSER", 20.15m, "nomina_usa.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("JOHN DOE", 10, "BONUS USD", "PERCEPCION", 120m, "USD-1"),
                new PayrollLayoutRowInputLegacyDto("", 10, "INVALID", "PERCEPCION", -5m, null)
            ]));
        invalidRow.IsSuccess.Should().BeTrue();
        invalidRow.Value.Success.Should().BeFalse();
        invalidRow.Value.RowErrors.Should().ContainSingle(e => e.RowNumber == 2);

        var ok = await service.UploadPayrollUsaLayoutLegacyAsync(new UploadPayrollUsaLayoutLegacyRequest(
            1, "USAUSER", 20.15m, "nomina_usa_sem46.xlsx",
            [
                new PayrollLayoutRowInputLegacyDto("JOHN DOE", 10, "MILES USD", "PERCEPCION", 350m, "USD-1"),
                new PayrollLayoutRowInputLegacyDto("JANE SMITH", 10, "ADVANCE", "DEDUCCION", 80m, "USD-2")
            ]));
        ok.IsSuccess.Should().BeTrue();
        ok.Value.Success.Should().BeTrue();
        ok.Value.TotalInsertado.Should().Be(2);
        ok.Value.Message.Should().Be("Se registraron 2 conceptos");

        var headers = await service.ListPayrollUsaLayoutHeadersLegacyAsync(1, "USAUSER");
        headers.IsSuccess.Should().BeTrue();
        headers.Value.Should().ContainSingle(h => h.TipoCambio == 20.15m && h.LayoutCategory == "USA");

        var details = await service.ListPayrollLayoutDetailsLegacyAsync("USA", 1, ok.Value.LayoutId, "JANE", 10, null);
        details.IsSuccess.Should().BeTrue();
        details.Value.Should().ContainSingle(d => d.Trabajador == "JANE SMITH");

        var toggled = await service.TogglePayrollLayoutDetailEnabledLegacyAsync(1, details.Value[0].Id, false, "USAUSER");
        toggled.Value.IsEnabled.Should().BeFalse();

        var deleted = await service.DeletePayrollLayoutHeaderLegacyAsync("USA", 1, ok.Value.LayoutId, "USAUSER");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó correctamente la carga Layout");
        (await service.ListPayrollUsaLayoutHeadersLegacyAsync(1)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaCatalogo_ValidatesSoloNomina2Exclusion_SavesListsAndDeletes()
    {
        using var db = CreateDb("D0175_PayrollCatalog");
        var service = CreateCompensationService(db);

        // SoloNomina2 with Timbrar = true is invalid
        var invalidTimbrar = await service.SavePayrollCatalogLegacyAsync(new SavePayrollCatalogLegacyRequest(
            0, 1, "ADMIN", "NOM2", "Nomina Dos", false, "N/A", 0m, false, true, false, false, false, "", true));
        invalidTimbrar.IsSuccess.Should().BeFalse();
        invalidTimbrar.Error.Should().Be("Al seleccionar la Nómina (2), no se debe seleccionar la opción de Timbrar y el cálculo de ISR debe ser N/A");

        // SoloNomina2 with TipoISR != "N/A" is invalid
        var invalidIsr = await service.SavePayrollCatalogLegacyAsync(new SavePayrollCatalogLegacyRequest(
            0, 1, "ADMIN", "NOM2", "Nomina Dos", false, "Tablas", 0m, false, false, false, false, false, "", true));
        invalidIsr.IsSuccess.Should().BeFalse();
        invalidIsr.Error.Should().Be("Al seleccionar la Nómina (2), no se debe seleccionar la opción de Timbrar y el cálculo de ISR debe ser N/A");

        // Valid SoloNomina2 save
        var saved = await service.SavePayrollCatalogLegacyAsync(new SavePayrollCatalogLegacyRequest(
            0, 1, "ADMIN", "NOM2", "Nomina Operadores Complemento", true, "N/A", 0m, true, false, false, true, true, "AjusteComplementoNeto", true));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Se guardó correctamente el Catalogo");

        // Duplicate code rejected in company 1, allowed in company 2
        var dup = await service.SavePayrollCatalogLegacyAsync(new SavePayrollCatalogLegacyRequest(
            0, 1, "ADMIN", "NOM2", "Duplicada", false, "Tablas", 0m, false, true, false, false, false, "", false));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DUPLICATE_CODE");

        var company2Save = await service.SavePayrollCatalogLegacyAsync(new SavePayrollCatalogLegacyRequest(
            0, 2, "ADMIN2", "NOM2", "Nomina Dos Empresa 2", false, "N/A", 0m, false, false, false, false, false, "", true));
        company2Save.IsSuccess.Should().BeTrue();

        // Update + list + delete
        var updated = await service.SavePayrollCatalogLegacyAsync(new SavePayrollCatalogLegacyRequest(
            saved.Value.Id, 1, "ADMIN", "NOM2", "Nomina Operadores Act.", true, "N/A", 0m, true, false, false, true, true, "AjusteComplementoNeto", true));
        updated.IsSuccess.Should().BeTrue();
        (await service.ListPayrollCatalogsLegacyAsync(1)).Value.Should().ContainSingle(c => c.Nombre == "Nomina Operadores Act.");

        var deleted = await service.DeletePayrollCatalogLegacyAsync(1, saved.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó correctamente el Catalogo");
        (await service.GetPayrollCatalogByIdLegacyAsync(1, saved.Value.Id)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcNominaConfiguraIncidenciaAguinaldo_TogglesAguinaldoAndPtuFlagsIndependently()
    {
        using var db = CreateDb("D0175_AguinaldoPtuIncidence");
        var service = CreateIncidentsService(db);

        var items = await service.ListAguinaldoPtuIncidencesLegacyAsync(1);
        items.IsSuccess.Should().BeTrue();
        items.Value.Should().NotBeEmpty();

        var first = items.Value[0];
        bool initialPtu = first.DeductsFromPtuDays;

        // Toggle Aguinaldo off then on without touching PTU
        var aguinaldoOff = await service.ToggleAguinaldoPtuIncidenceFlagLegacyAsync(1, first.Id, "AGUINALDO", false, "RH1");
        aguinaldoOff.IsSuccess.Should().BeTrue();
        aguinaldoOff.Value.DeductsFromAguinaldoDays.Should().BeFalse();
        aguinaldoOff.Value.DeductsFromPtuDays.Should().Be(initialPtu);

        var aguinaldoOn = await service.ToggleAguinaldoPtuIncidenceFlagLegacyAsync(1, first.Id, "AGUINALDO", true, "RH1");
        aguinaldoOn.Value.DeductsFromAguinaldoDays.Should().BeTrue();

        // Toggle PTU independently
        var ptuToggled = await service.ToggleAguinaldoPtuIncidenceFlagLegacyAsync(1, first.Id, "PTU", !initialPtu, "RH1");
        ptuToggled.IsSuccess.Should().BeTrue();
        ptuToggled.Value.DeductsFromPtuDays.Should().Be(!initialPtu);
        ptuToggled.Value.DeductsFromAguinaldoDays.Should().BeTrue();

        // Cross-tenant isolation + not found message
        var wrongTenant = await service.ToggleAguinaldoPtuIncidenceFlagLegacyAsync(2, first.Id, "PTU", false, "RH2");
        wrongTenant.IsSuccess.Should().BeFalse();
        wrongTenant.Error.Should().Be("No se pudo habilitar el concepto, por favor contacte a soporte.");
    }

    [Fact]
    public async Task AbcNominaDeduccionGlobal_GeneratesConsecutiveCodes_EnforcesUniqueness_AndProtectsDefault()
    {
        using var db = CreateDb("D0175_GlobalDeductions");
        var service = CreateCompensationService(db);

        (await service.GetNextGlobalDeductionCodeLegacyAsync(1, 1)).Value.Should().Be("D-001");

        // Save default global deduction
        var defaultSave = await service.SaveGlobalDeductionConceptLegacyAsync(new SavePayrollGlobalConceptLegacyRequest(
            0, 1, "ADMIN", 1, "D-001", "IMSS Obrero", "2105-01", 50, true, "001", 1, "ACTIVO", false, true, "Concepto ley"));
        defaultSave.IsSuccess.Should().BeTrue();
        defaultSave.Value.Message.Should().Be("Se ha guardado el registro.");

        (await service.GetNextGlobalDeductionCodeLegacyAsync(1, 1)).Value.Should().Be("D-002");

        // Duplicate code rejected
        var dupCode = await service.SaveGlobalDeductionConceptLegacyAsync(new SavePayrollGlobalConceptLegacyRequest(
            0, 1, "ADMIN", 1, "D-001", "Otro Concepto", null, 0, false, null, 0, "ACTIVO", true, false, null));
        dupCode.IsSuccess.Should().BeFalse();
        dupCode.Error.Should().Be("Ya existe el CODIGO_NOMINA que ingresó por favor ingrese uno diferente");

        // Duplicate concept rejected
        var dupConcept = await service.SaveGlobalDeductionConceptLegacyAsync(new SavePayrollGlobalConceptLegacyRequest(
            0, 1, "ADMIN", 1, "D-002", "IMSS Obrero", null, 0, false, null, 0, "ACTIVO", true, false, null));
        dupConcept.IsSuccess.Should().BeFalse();
        dupConcept.Error.Should().Be("Ya existe el Concepto que ingresó por favor ingrese uno diferente");

        // Default concept cannot be deleted
        var deleteDefaultBlocked = await service.DeleteGlobalDeductionConceptLegacyAsync(1, defaultSave.Value.Id, "ADMIN");
        deleteDefaultBlocked.IsSuccess.Should().BeFalse();
        deleteDefaultBlocked.ErrorCode.Should().Be("DEFAULT_CONCEPT_PROTECTED");

        // Non-default concept saves and deletes cleanly
        var customSave = await service.SaveGlobalDeductionConceptLegacyAsync(new SavePayrollGlobalConceptLegacyRequest(
            0, 1, "ADMIN", 1, "D-002", "Caja de Ahorro", "2105-02", 51, false, "004", 4, "ACTIVO", true, false, "Voluntario"));
        customSave.IsSuccess.Should().BeTrue();

        var deleted = await service.DeleteGlobalDeductionConceptLegacyAsync(1, customSave.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se ha eliminado el registro.");
    }

    [Fact]
    public async Task AbcNominaDeduccionEmpresa_FiltersAvailable_AssignsAndBatchMultiCompany_UpdatesAccountAndDeletes()
    {
        using var db = CreateDb("D0175_CompanyDeductions");
        var service = CreateCompensationService(db);

        var ded = await service.SaveGlobalDeductionConceptLegacyAsync(new SavePayrollGlobalConceptLegacyRequest(
            0, 1, "ADMIN", 1, "D-010", "Fondo Ahorro", "2106-00", 60, true, "004", 4, "ACTIVO", true, false, null));
        var perc = await service.SaveGlobalDeductionConceptLegacyAsync(new SavePayrollGlobalConceptLegacyRequest(
            0, 1, "ADMIN", 2, "P-010", "Premio Asistencia", "5101-00", 70, true, "010", 10, "ACTIVO", true, false, null));

        // Available global filtered by Tipo = 1 returns only deduction
        var availableTipo1 = await service.ListAvailableGlobalConceptsForCompanyLegacyAsync(1, 1);
        availableTipo1.Value.Should().ContainSingle(g => g.Id == ded.Value.Id && g.Id != perc.Value.Id);

        // Assign to company 1 and 2 in one call
        var assign = await service.AssignCompanyConceptsLegacyAsync(new AssignPayrollCompanyConceptsLegacyRequest(
            1, 1, ded.Value.Id, null, [1, 2], "ADMIN"));
        assign.IsSuccess.Should().BeTrue();
        assign.Value.Should().Be("Se ha guardado el registro.");

        // Company 1 available list is now empty; assigned lists for companies 1 & 2 contain ded
        (await service.ListAvailableGlobalConceptsForCompanyLegacyAsync(1, 1)).Value.Should().BeEmpty();
        var comp1Assigned = await service.ListCompanyConceptAssignmentsLegacyAsync(1, 1);
        comp1Assigned.Value.Should().ContainSingle(a => a.IdGlobal == ded.Value.Id && a.CuentaContable == "2106-00");
        (await service.ListCompanyConceptAssignmentsLegacyAsync(2, 1)).Value.Should().ContainSingle(a => a.IdGlobal == ded.Value.Id);

        // Update accounting account on company 1
        var accUpd = await service.UpdateCompanyConceptAccountLegacyAsync(
            new UpdateCompanyConceptAccountLegacyRequest(1, ded.Value.Id, 1, "2106-99", 99, "CONTA1"));
        accUpd.IsSuccess.Should().BeTrue();
        accUpd.Value.Should().Be("Se ha Actualizado la Cuenta Contable.");
        (await service.ListCompanyConceptAssignmentsLegacyAsync(1, 1)).Value[0].CuentaContable.Should().Be("2106-99");

        // Delete assignment in company 1 restores availability
        var delAssign = await service.DeleteCompanyConceptAssignmentLegacyAsync(1, comp1Assigned.Value[0].Id, 1, "ADMIN");
        delAssign.IsSuccess.Should().BeTrue();
        delAssign.Value.Should().Be("Se ha eliminado el registro.");
        (await service.ListAvailableGlobalConceptsForCompanyLegacyAsync(1, 1)).Value.Should().ContainSingle(g => g.Id == ded.Value.Id);
    }
}
