using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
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

public class SubLotD0178ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static PayrollCompensationService CreateService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<PayrollCompensationService>.Instance);

    [Fact]
    public async Task AbcNominaPrestaciones_AppendsFiltersAndDeletesPerCompany()
    {
        using var db = CreateDb("D0178_Prestaciones");
        var svc = CreateService(db);

        var invalid = await svc.AppendBenefitLegacyAsync(new AppendPayrollBenefitLegacyRequest(
            0, 1, 0, "", "Fondo", 5m, 10, "Juan Perez", false, "admin"));
        invalid.IsSuccess.Should().BeFalse();

        var added = await svc.AppendBenefitLegacyAsync(new AppendPayrollBenefitLegacyRequest(
            0, 1, 2, "P-010", "Fondo de Ahorro", 8.5m, 10, "Juan Perez", false, "admin"));
        added.IsSuccess.Should().BeTrue();
        added.Value!.CodigoNomina.Should().Be("P-010");

        var filtered = await svc.ListBenefitsLegacyAsync(1, "Juan", "Ahorro");
        filtered.Value.Should().ContainSingle(x => x.Id == added.Value.Id);

        var otherCompany = await svc.ListBenefitsLegacyAsync(2, null, null);
        otherCompany.Value.Should().BeEmpty();

        var deleted = await svc.DeleteBenefitLegacyAsync(1, added.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se elimino correctamente la prestación");
    }

    [Fact]
    public async Task AbcNominaProvisiones_SavesActivatesSuspendsAndClearsAccount()
    {
        using var db = CreateDb("D0178_Provisiones");
        var svc = CreateService(db);

        var saved = await svc.SaveProvisionLegacyAsync(new SavePayrollProvisionLegacyRequest(
            0, 1, "Provisión Aguinaldo", 45, "2105-01-001", "04", "PORCENTAJE", "SUELDO",
            4.16m, "P-015", 0m, "P-AGU", "finanzas"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.CodigoNomina.Should().Be("PRV-001");
        saved.Value.Estatus.Should().Be("ACTIVO");
        saved.Value.Message.Should().Be("Se ha guardado la provisión correctamente.");

        var suspended = await svc.SuspendProvisionLegacyAsync(1, saved.Value.Id, "finanzas");
        suspended.IsSuccess.Should().BeTrue();
        suspended.Value.Should().Be("Se ha suspendido la provisión.");

        var loaded = await svc.GetProvisionByIdLegacyAsync(1, saved.Value.Id);
        loaded.Value!.Estatus.Should().Be("DESHABILITADO");

        var activated = await svc.ActivateProvisionLegacyAsync(1, saved.Value.Id, "finanzas");
        activated.Value.Should().Be("Se ha activado la provisión.");

        var removedAcct = await svc.RemoveProvisionAccountLegacyAsync(1, saved.Value.Id, "finanzas");
        removedAcct.IsSuccess.Should().BeTrue();
        removedAcct.Value.Should().Be("Se ha eliminado la cuenta contable de la provisión.");

        var afterAcct = await svc.GetProvisionByIdLegacyAsync(1, saved.Value.Id);
        afterAcct.Value!.IdCuentaContable.Should().Be(0);
        afterAcct.Value.Cuenta.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaReciboAdministrativo_ManagesDefaultPeriodGuardsGenerationAndLayouts()
    {
        using var db = CreateDb("D0178_ReciboAdmin");
        db.PayrollCompanyPeriodLegacyRecords.Add(new PayrollCompanyPeriodLegacyRecord
        {
            Id = 50, CompanyId = 1, IdNominaTipoPeriodo = 1, TipoPeriodoNombre = "Quincenal",
            Ejercicio = 2026, Mes = 1, Periodo = "2026-Q01",
            FechaInicio = new DateTime(2026, 1, 1), FechaFin = new DateTime(2026, 1, 15), FechaPago = new DateTime(2026, 1, 15)
        });
        db.PayrollCategoryCatalogLegacyRecords.Add(new PayrollCategoryCatalogLegacyRecord
        {
            CompanyId = 1, Nombre = "Auxiliar Admin", IdNominaAsociada = 3, Sdi = 450m, SueldoSemanal = 3000m, SueldoMensual = 12000m
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);

        var setDef = await svc.SetDefaultPeriodLegacyAsync(1, 50, "nomina.admin");
        setDef.IsSuccess.Should().BeTrue();
        setDef.Value!.Periodo.Should().Be("2026-Q01");

        var cats = await svc.ListCategoriesByPayrollLegacyAsync(1, 3);
        cats.Value.Should().ContainSingle(c => c.Nombre == "Auxiliar Admin");

        var unauthBlock = await svc.GenerateReceiptsLegacyAsync("ADMINISTRATIVO", new GenerateLegacyReceiptsRequest(
            1, 50, null, "nomina.admin", true, Array.Empty<PayrollReceiptGenerationWorkerInput>()));
        unauthBlock.IsSuccess.Should().BeFalse();
        unauthBlock.ErrorCode.Should().Be("PERIODS_NOT_AUTHORIZED");

        var noWorkers = await svc.GenerateReceiptsLegacyAsync("ADMINISTRATIVO", new GenerateLegacyReceiptsRequest(
            1, 50, null, "nomina.admin", false, Array.Empty<PayrollReceiptGenerationWorkerInput>()));
        noWorkers.IsSuccess.Should().BeFalse();
        noWorkers.ErrorCode.Should().Be("NO_WORKERS");

        var generated = await svc.GenerateReceiptsLegacyAsync("ADMINISTRATIVO", new GenerateLegacyReceiptsRequest(
            1, 50, "NOM-1", "nomina.admin", false, new[]
            {
                new PayrollReceiptGenerationWorkerInput(101, "NOM-1", "Ana Torres", "TORA900101AA1", "11223344551",
                    new DateTime(2024, 1, 15), "PLANTA", "DIURNA", 3, cats.Value![0].Id, 1, 2, 520m, 520m, 15, 15, 7500m, 650m, 900m)
            }));
        generated.IsSuccess.Should().BeTrue();
        generated.Value.Should().ContainSingle(r => r.Trabajador == "Ana Torres" && r.Neto == 6850m && r.TotalObligacionesPatronales == 900m);

        var layoutMissingPeriod = await svc.UploadAdminPeriodLayoutLegacyAsync("INCIDENCIAS", new UploadAdminPeriodLayoutLegacyRequest(
            1, 0, null, null, "inc.xlsx", "nomina.admin", new[] { new PayrollPeriodLayoutRowInput("Ana", 1, "FALTA", null, 1m, null) }));
        layoutMissingPeriod.IsSuccess.Should().BeFalse();
        layoutMissingPeriod.Error.Should().Be("Debe seleccionar un periodo para poder subir el layout");

        var incUpload = await svc.UploadAdminPeriodLayoutLegacyAsync("INCIDENCIAS", new UploadAdminPeriodLayoutLegacyRequest(
            1, 50, new DateTime(2026, 1, 1), new DateTime(2026, 1, 15), "inc.xlsx", "nomina.admin",
            new[] { new PayrollPeriodLayoutRowInput("Ana Torres", 1, "RET", "INCIDENCIAS", 100m, "OK") }));
        incUpload.IsSuccess.Should().BeTrue();
        incUpload.Value!.Message.Should().Be("Se registraron 1 incidencias");

        var delLayout = await svc.DeleteAdminPeriodLayoutLegacyAsync("INCIDENCIAS", 1, 50, incUpload.Value.LayoutId, "nomina.admin");
        delLayout.IsSuccess.Should().BeTrue();
        delLayout.Value.Should().Be("Se eliminó correctamente la carga Layout");

        var headerEntity = await db.PayrollReceiptLegacyHeaderRecords.FirstAsync(r => r.Id == generated.Value![0].Id);
        headerEntity.IsAutorizado = true;
        await db.SaveChangesAsync();

        var regenBlocked = await svc.GenerateReceiptsLegacyAsync("ADMINISTRATIVO", new GenerateLegacyReceiptsRequest(
            1, 50, "NOM-1", "nomina.admin", false, generated.Value!.Select(_ =>
                new PayrollReceiptGenerationWorkerInput(101, "NOM-1", "Ana Torres", "TORA900101AA1", "11223344551",
                    null, "PLANTA", "DIURNA", 3, 1, 1, 2, 520m, 520m, 15, 15, 7500m, 650m, 900m)).ToList()));
        regenBlocked.IsSuccess.Should().BeFalse();
        regenBlocked.ErrorCode.Should().Be("PERIOD_AUTHORIZED");
    }

    [Fact]
    public async Task AbcNominaReciboEditar_EditsLinesModifiesGravadoManagesIncidencesAndDailyBonuses()
    {
        using var db = CreateDb("D0178_ReciboEditar");
        db.Companies.Add(new Company(1, "Vortex Logistics S.A.", "Vortex", "VLO200101AAA"));
        db.PayrollFixedDailyBonusCatalogRecords.Add(new PayrollFixedDailyBonusCatalogRecord
        {
            CompanyId = 1, Codigo = "BPUN", Nombre = "Bono Puntualidad", ImporteDiario = 120m, IsActive = true
        });
        await db.SaveChangesAsync();

        var svc = CreateService(db);
        var gen = await svc.GenerateReceiptsLegacyAsync("ADMINISTRATIVO", new GenerateLegacyReceiptsRequest(
            1, 70, "NOM-70", "editor", false, new[]
            {
                new PayrollReceiptGenerationWorkerInput(201, "NOM-70", "Carlos Vega", "VEGC880202BB1", "99887766554",
                    new DateTime(2023, 5, 1), "INDETERMINADO", "DIURNA", 1, 1, 1, 1, 600m, 600m, 14, 14, 8400m, 800m, 950m)
            }));
        int receiptId = gen.Value![0].Id;

        var addedP = await svc.AddReceiptConceptLineLegacyAsync(new AddReceiptConceptLineLegacyRequest(
            1, receiptId, "P", 22, "Bono Asistencia", 1000m, 700m, "editor"));
        addedP.Value!.ImporteExento.Should().Be(300m);

        var modPg = await svc.ModifyReceiptConceptAmountLegacyAsync(new ModifyReceiptConceptAmountLegacyRequest(
            1, receiptId, addedP.Value.Id, 850m, "PG", "editor"));
        modPg.Value!.ImporteGravado.Should().Be(850m);
        modPg.Value.ImporteExento.Should().Be(150m);

        var savedInc = await svc.SaveReceiptDayEntryLegacyAsync("INCIDENCIA", new SaveReceiptDayEntryLegacyRequest(
            1, receiptId, 201, 70, new DateTime(2026, 2, 3), "FAL", "Falta injustificada", 8, null, "editor"));
        savedInc.IsSuccess.Should().BeTrue();

        var dupInc = await svc.SaveReceiptDayEntryLegacyAsync("INCIDENCIA", new SaveReceiptDayEntryLegacyRequest(
            1, receiptId, 201, 70, new DateTime(2026, 2, 3), "FAL", "Duplicada", 8, null, "editor"));
        dupInc.IsSuccess.Should().BeFalse();
        dupInc.ErrorCode.Should().Be("DUPLICATE_DAY_ENTRY");

        var savedBono = await svc.SaveReceiptDayEntryLegacyAsync("BONO_DIA", new SaveReceiptDayEntryLegacyRequest(
            1, receiptId, 201, 70, new DateTime(2026, 2, 4), "BPUN", null, 0, null, "editor"));
        savedBono.Value!.Importe.Should().Be(120m);

        var header = await svc.GetReceiptEditorHeaderLegacyAsync(1, receiptId, "ADMINISTRATIVO");
        header.Value!.Incidencias.Should().Be(1);
        header.Value.DiasTrabajados.Should().Be(13);
        header.Value.Empresa.Should().Be("Vortex Logistics S.A.");
        header.Value.VerObligacionesPatronales.Should().BeTrue();

        var aglHidden = await svc.ListReceiptDayEntriesLegacyAsync(1, 201, 70, "INCIDENCIA", "AGL");
        aglHidden.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcNominaReciboAguinaldoYEditarAguinaldo_GeneratesEditsAndSoftDeletesWithReason()
    {
        using var db = CreateDb("D0178_Aguinaldo");
        var svc = CreateService(db);

        var gen = await svc.GenerateReceiptsLegacyAsync("AGUINALDO", new GenerateLegacyReceiptsRequest(
            1, 90, "AGU-1", "agu.user", false, new[]
            {
                new PayrollReceiptGenerationWorkerInput(301, "AGU-1", "Lucia Mora", "MORL910303CC2", "55667788990",
                    new DateTime(2022, 1, 10), "PLANTA", "DIURNA", 1, 1, 1, 1, 700m, 700m, 15, 365, 10500m, 950m, 0m)
            }));
        gen.IsSuccess.Should().BeTrue();
        int receiptId = gen.Value![0].Id;

        var canGen = await svc.CanShowGenerateReceiptButtonLegacyAsync(1, 90, "AGUINALDO");
        canGen.Value.Should().BeTrue();

        var header = await svc.GetReceiptEditorHeaderLegacyAsync(1, receiptId, "AGUINALDO");
        header.Value!.VerObligacionesPatronales.Should().BeFalse();

        var line = await svc.AddReceiptConceptLineLegacyAsync(new AddReceiptConceptLineLegacyRequest(
            1, receiptId, "P", 31, "Gratificación Anual", 2000m, 1500m, "agu.user"));
        var delLine = await svc.DeleteReceiptConceptLineLegacyAsync(1, receiptId, line.Value!.Id, "P", "agu.user");
        delLine.IsSuccess.Should().BeTrue();

        var delReceipt = await svc.DeleteReceiptWithReasonLegacyAsync(new DeleteReceiptWithReasonLegacyRequest(
            1, receiptId, "Recálculo de días trabajados", "agu.user"));
        delReceipt.IsSuccess.Should().BeTrue();
        delReceipt.Value.Should().Be("Recibo Eliminado");

        var afterDel = await svc.ListReceiptsLegacyAsync("AGUINALDO", 1, 90);
        afterDel.Value.Should().BeEmpty();
    }
}
