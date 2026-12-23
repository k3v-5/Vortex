using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.OperationalExpenseVerification.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0155ParityTests
{
    private const int TenantAlpha = 1;

    private static VortexDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static OperationalExpenseVerificationService CreateVerificationService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IOperationalExpenseVerificationPolicy>(TenantAlpha))
            .Returns(new OperationalExpenseVerificationStandardPolicy());

        return new OperationalExpenseVerificationService(
            db,
            policyMock.Object,
            new CreateExpenseToVerifyVoucherValidator(),
            new RegisterVerifiedExpenseReceiptValidator(),
            new UpsertCfdiAutoKeywordRuleValidator(),
            new CreateYardMovementExpenseTypeValidator(),
            new ConvertPendingBalanceToAgreementValidator());
    }

    private static DriverSettlementPayrollService CreateSettlementService(VortexDbContext db)
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultDriverSettlementPayrollPolicy>();
        services.AddTransient<StrictProfileDriverSettlementPayrollPolicy>();
        var sp = services.BuildServiceProvider();
        return new DriverSettlementPayrollService(
            db,
            new TenantPolicyProvider(sp),
            new CreateDriverPayrollSettlementDtoValidator(),
            new AuthorizeDriverPayrollSettlementDtoValidator(),
            new RevokeDriverPayrollSettlementDtoValidator(),
            new CancelDriverPayrollSettlementDtoValidator(),
            new AddSettlementBonusDtoValidator(),
            new AddSettlementExpenseDtoValidator(),
            new AuditSettlementDocumentDtoValidator(),
            new GenerateBankBatchDtoValidator());
    }

    [Fact]
    public async Task ComprobarB1_EnforcesObservationsTripPromissoryEvidenceAdvanceCapRepetitionDuplicatesAndSummary()
    {
        using var db = CreateDb();
        var service = CreateVerificationService(db);
        var ct = CancellationToken.None;

        var tollPolicy = (await service.SaveExpenseConceptB1PolicyLegacyAsync(
            new SaveExpenseConceptB1PolicyRequest(0, TenantAlpha, "CASETA", "Caseta Autopista", true, false, false, null, 1, "jdoe"), ct)).Value!;
        var promoPolicy = (await service.SaveExpenseConceptB1PolicyLegacyAsync(
            new SaveExpenseConceptB1PolicyRequest(0, TenantAlpha, "PAGARE", "Gasto con Pagaré", false, true, false, null, 2, "jdoe"), ct)).Value!;
        var advPolicy = (await service.SaveExpenseConceptB1PolicyLegacyAsync(
            new SaveExpenseConceptB1PolicyRequest(0, TenantAlpha, "ANTICIPO", "Anticipo Sueldo", false, false, true, 1500m, null, "jdoe"), ct)).Value!;

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, tollPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, 99, "BIT-99", 250m, 250m, 1m, "x y ok?", null, null), ct))
            .Error.Should().Be("Las observaciones deben contener como mínimo 2 palabras completas.");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, tollPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, null, null, 250m, 250m, 1m, "Caseta libramiento norte", null, null), ct))
            .Error.Should().Be("Debe seleccionar un viaje.");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, 50, "BIT-50", 300m, 300m, 1m, "Pago con pagare", "", null), ct))
            .Error.Should().Be("Ingrese la información de los pagarés");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "", 10, "Juan", 1, "EFECTIVO", false, 50, "BIT-50", 300m, 300m, 1m, "Pago con pagare", "PG-01", null), ct))
            .Error.Should().Be("Seleccione la moneda, si no tiene opciones, contacte a sistemas para que le asigne la moneda correspondiente.");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 0, "", 1, "EFECTIVO", false, 50, "BIT-50", 300m, 300m, 1m, "Pago con pagare", "PG-01", null), ct))
            .Error.Should().Be("Seleccione el operador");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 10, "Juan", 0, "", false, 50, "BIT-50", 300m, 300m, 1m, "Pago con pagare", "PG-01", null), ct))
            .Error.Should().Be("Seleccione un metodo de pago.");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 10, "Juan", 2, "TARJETA", true, 50, "BIT-50", 300m, 300m, 1m, "Pago con pagare", "PG-01", ""), ct))
            .Error.Should().Be("El metodo de pago requiere que anexe evidencia para guardar el complemento, favor de anexarla.");

        var advOver = await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, advPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, null, null, 1800m, 1800m, 1m, "Anticipo ruta sur", null, null), ct);
        advOver.IsSuccess.Should().BeFalse();
        advOver.Error.Should().StartWith("El monto sobrepasa lo permitido de: ");

        var advFull = await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, advPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, null, null, 1500m, 1500m, 1m, "Anticipo ruta sur", null, null, Status: "PAGADO"), ct);
        advFull.IsSuccess.Should().BeTrue();
        advFull.Value.Message.Should().Be("Se ha guardado el registro.");

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, advPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, null, null, 100m, 100m, 1m, "Otro anticipo ruta", null, null), ct))
            .Error.Should().Be("El operador alcanzó el limite de ANTICIPO DE SUELDO");

        var toll1 = await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, tollPolicy.Id, "MXN", 10, "Juan", 2, "TARJETA", true, 99, "BIT-99", 450m, 450m, 1m, "Caseta caseta mexiquense", null, "EV-01", CargoOperador: true, GastoCarretera: true), ct);
        toll1.IsSuccess.Should().BeTrue();

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, tollPolicy.Id, "MXN", 10, "Juan", 2, "TARJETA", true, 99, "BIT-99", 300m, 300m, 1m, "Caseta arco norte", null, "EV-02"), ct))
            .Error.Should().Be("No esta permitido mas de un concepto de gasto ya registrado para la bitacora ");

        var p1 = await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, 50, "BIT-50", 200m, 200m, 1m, "Pago pagare uno", "PG-01", null), ct);
        p1.IsSuccess.Should().BeTrue();

        var p2 = await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, 50, "BIT-50", 210m, 210m, 1m, "Pago pagare dos", "PG-02", null), ct);
        p2.IsSuccess.Should().BeTrue();

        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, promoPolicy.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, 50, "BIT-50", 220m, 220m, 1m, "Pago pagare tres", "PG-03", null), ct))
            .Error.Should().Be("Tiene el maximo permitido de conceptos de gastos repetidos para la bitacora");

        var dupFree = await service.SaveExpenseConceptB1PolicyLegacyAsync(
            new SaveExpenseConceptB1PolicyRequest(0, TenantAlpha, "COMIDA", "Viático Comida", false, false, false, null, null), ct);
        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, dupFree.Value!.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, null, null, 180m, 180m, 1m, "Comida operador norte", null, null, Status: "AUTORIZADO"), ct))
            .IsSuccess.Should().BeTrue();
        (await service.SaveExpenseComplementB1LegacyAsync(new SaveExpenseComplementB1LegacyRequest(
            0, TenantAlpha, dupFree.Value.Id, "MXN", 10, "Juan", 1, "EFECTIVO", false, null, null, 180m, 180m, 1m, "Comida operador norte", null, null), ct))
            .Error.Should().Be("No se guardó, por favor revise que no haya otro complemento con los mismos datos.");

        (await service.DeleteExpenseComplementB1LegacyAsync(TenantAlpha, p1.Value.Data.Id, "jdoe", ct))
            .Value.Should().Be("Se elimino el registro.");

        var summary = (await service.GetExpenseComplementsB1SummaryLegacyAsync(TenantAlpha, 10, 5000m, 1200m, ct)).Value!;
        summary.TotalPagado.Should().Be(1500m);
        summary.TotalPendiente.Should().Be(660m);
        summary.TotalAutorizado.Should().Be(180m);
        summary.TotalEliminado.Should().Be(200m);
        summary.TotalNeto.Should().Be(3800m);
    }

    [Fact]
    public async Task CargaMasivaComprobar_EnforcesFileSizeExtensionRowsAndBatchCancels()
    {
        using var db = CreateDb();
        var service = CreateVerificationService(db);
        var ct = CancellationToken.None;

        (await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 0, "", "gastos.xlsx", 1024, null, "jdoe"), ct))
            .Error.Should().Be("Es necesario seleccionar un Gasto!");

        (await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 5, "Casetas", "", 0, null, "jdoe"), ct))
            .Error.Should().Be("Por favor seleccione un archivo.");

        (await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 5, "Casetas", "gastos.xlsx", 0, null, "jdoe"), ct))
            .Error.Should().Be("El archivo seleccionado está vacío.");

        (await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 5, "Casetas", "gastos.xlsx", 6 * 1024 * 1024, null, "jdoe"), ct))
            .Error.Should().Be("El archivo es demasiado grande. Tamaño máximo permitido: 5MB.");

        (await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 5, "Casetas", "gastos.csv", 1024, null, "jdoe"), ct))
            .Error.Should().Be("Formato de archivo no válido. Solo se permiten archivos Excel (.xlsx, .xls).");

        (await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 5, "Casetas", "gastos.xlsx", 1024, [], "jdoe"), ct))
            .Error.Should().Be("Ocurrió un error al momento de leer el archivo.");

        var upload = await service.UploadExpenseComplementsMassLegacyAsync(new UploadExpenseComplementsMassLegacyRequest(
            TenantAlpha, 5, "Casetas", "gastos.xlsx", 2048,
            [
                new(10, "Juan", 101, "BIT-101", 320m, null, "TAG", "Caseta 1"),
                new(11, "Pedro", 102, "BIT-102", 410m, null, "TAG", "Caseta 2"),
                new(0, "Invalido", null, null, 0m, null, "EFECTIVO", "Bad row")
            ], "jdoe"), ct);

        upload.IsSuccess.Should().BeTrue();
        upload.Value.Message.Should().Be("Se insertaron 2 Gastos.");
        upload.Value.BatchToken.Should().StartWith("JDOE");
        upload.Value.Errors.Should().ContainSingle();

        var firstId = upload.Value.Items.First().Id;
        (await service.CancelExpenseComplementMassItemLegacyAsync(TenantAlpha, firstId, "jdoe", ct))
            .Value.Should().Be($"Registro: {firstId} Eliminado.");

        (await service.CancelExpenseComplementsMassBatchLegacyAsync(TenantAlpha, upload.Value.BatchToken, "jdoe", ct))
            .Value.Should().Be($"Gastos eliminados: {upload.Value.BatchToken}.");
    }

    [Fact]
    public async Task ComprobarPatios_EnforcesArticulatedTeamCapsObservationsAuthLockAndLiquidatedHide()
    {
        using var db = CreateDb();
        var service = new TerminalYardControlService(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<TerminalYardControlService>.Instance);
        var ct = CancellationToken.None;

        (await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            0, TenantAlpha, 0, "", 20, "Luis", 5, 100m, 500m, "Maniobra patio", null), ct))
            .Error.Should().Be("Es necesario seleccionar un Gasto!");

        (await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            0, TenantAlpha, 3, "Maniobra", 20, "Luis", 5, 600m, 500m, "Maniobra patio", null), ct))
            .Error.Should().Be("El monto es mayor al Monto Maximo permitido para ese Gasto!");

        (await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            0, TenantAlpha, 3, "Maniobra", 20, "Luis", 5, 250m, 500m, "   ", null), ct))
            .Error.Should().Be("La sección observaciones debe contener 1 palabras como mínimo.");

        (await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            0, TenantAlpha, 3, "Maniobra", 20, "Luis", -2, 250m, 500m, "Enganche remolque", null), ct))
            .Error.Should().Be("¡Es necesario que el Operador este asignado a un Team Articulado!");

        var saved = await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            0, TenantAlpha, 3, "Maniobra", 20, "Luis", 8, 250m, 500m, "Enganche remolque", null), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Gasto Agregado Correctamente");

        (await service.AuthorizeYardExpenseComplementLegacyAsync(TenantAlpha, saved.Value.Data.Id, "sup", ct))
            .IsSuccess.Should().BeTrue();

        (await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            saved.Value.Data.Id, TenantAlpha, 3, "Maniobra", 20, "Luis", 8, 260m, 500m, "Cambio monto", null), ct))
            .Error.Should().Be("No puede modificar el gasto porque ya está autorizado.");

        (await service.DeleteYardExpenseComplementLegacyAsync(TenantAlpha, saved.Value.Data.Id, "sup", ct))
            .Error.Should().Be("No puede cancelar el gasto porque ya está autorizado.");

        var second = await service.SaveYardExpenseComplementLegacyAsync(new SaveYardExpenseComplementLegacyRequest(
            0, TenantAlpha, 4, "Bono", 20, "Luis", 8, 120m, 500m, "Lavado patio", null), ct);
        var dbRec = await db.YardExpenseComplementLegacyRecords.FirstAsync(x => x.Id == second.Value.Data.Id, ct);
        dbRec.IsLiquidated = true;
        await db.SaveChangesAsync(ct);

        var hidden = (await service.GetYardExpenseComplementsLegacyAsync(TenantAlpha, 20, hideLiquidated: true, ct)).Value!;
        hidden.Items.Should().ContainSingle(x => x.Id == saved.Value.Data.Id);

        dbRec.IsLiquidated = false;
        await db.SaveChangesAsync(ct);
        (await service.DeleteYardExpenseComplementLegacyAsync(TenantAlpha, second.Value.Data.Id, "sup", ct))
            .Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task CargaMasivaExtraordinarios_AndGastosLiquidaciones_EnforceLegacyRulesAndMessages()
    {
        using var db = CreateDb();
        var extraService = new ExtraordinaryExpenseService(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<ExtraordinaryExpenseService>.Instance);
        var payrollService = CreateSettlementService(db);
        var ct = CancellationToken.None;

        (await extraService.UploadExtraordinaryExpensesMassLegacyAsync(new UploadExtraordinaryExpensesMassLegacyRequest(
            TenantAlpha, 1, "Bono", "EXTRA", "", true, "LOTE-1", null, "jdoe"), ct))
            .Error.Should().Be("Seleccione el Archivo de Carga");

        (await extraService.UploadExtraordinaryExpensesMassLegacyAsync(new UploadExtraordinaryExpensesMassLegacyRequest(
            TenantAlpha, 1, "Bono", "EXTRA", "archivo.txt", true, "LOTE-1", null, "jdoe"), ct))
            .Error.Should().Be("Archivo Invalido");

        (await extraService.UploadExtraordinaryExpensesMassLegacyAsync(new UploadExtraordinaryExpensesMassLegacyRequest(
            TenantAlpha, 0, "", "EXTRA", "archivo.xlsx", true, "LOTE-1", null, "jdoe"), ct))
            .Error.Should().Be("Antes de Guardar los gastos hay que Seleccionar un Concepto ");

        var extraUpload = await extraService.UploadExtraordinaryExpensesMassLegacyAsync(new UploadExtraordinaryExpensesMassLegacyRequest(
            TenantAlpha, 9, "Maniobra Especial", "PERCEPCION", "carga.xls", true, "SEMANA-45",
            [new(30, "Carlos", 550m, null, "Carga 1"), new(31, "Mario", 650m, null, "Carga 2")], "jdoe"), ct);
        extraUpload.IsSuccess.Should().BeTrue();
        extraUpload.Value.Message.Should().Be("Datos Agregados");

        var itemId = extraUpload.Value.Items.First().Id;
        (await extraService.DeleteExtraordinaryExpenseMassItemLegacyAsync(TenantAlpha, itemId, "jdoe", ct))
            .Value.Should().Be($"Registro: {itemId} Eliminado");
        (await extraService.DeleteExtraordinaryExpenseMassBatchLegacyAsync(TenantAlpha, extraUpload.Value.BatchToken, "jdoe", ct))
            .Value.Should().Be($"Carga eliminada: {extraUpload.Value.BatchToken}");

        (await payrollService.SaveSettlementExpenseConceptLegacyAsync(new SaveSettlementExpenseConceptLegacyRequest(
            0, TenantAlpha, "TOOLONGCODE123", "", null, null, "SI"), ct))
            .Error.Should().Be("No se pudo guardar, por favor contacte a soporte");

        var savedConcept = await payrollService.SaveSettlementExpenseConceptLegacyAsync(new SaveSettlementExpenseConceptLegacyRequest(
            0, TenantAlpha, "bon01", "Bono Kilometros", "5102-01", "Bonificacion Ruta", "SI", "admin"), ct);
        savedConcept.IsSuccess.Should().BeTrue();
        savedConcept.Value.Message.Should().Be("Guardado Correctamente");
        savedConcept.Value.Data.Code.Should().Be("BON01");
        savedConcept.Value.Data.IsPerception.Should().BeTrue();

        (await payrollService.DeleteSettlementExpenseConceptLegacyAsync(TenantAlpha, 99999, "admin", ct))
            .Error.Should().Be("No se pudo eliminar, por favor contacte a soporte");

        (await payrollService.DeleteSettlementExpenseConceptLegacyAsync(TenantAlpha, savedConcept.Value.Data.Id, "admin", ct))
            .Value.Should().Be("Eliminado Correctamente");
    }
}
