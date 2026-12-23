using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0154ParityTests
{
    private const int TenantAlpha = 1;

    private static VortexDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task Garantias_AbcGarantiasAndDetalle_EnforcesAgencyRuleMileageWarningPartsAndMessages()
    {
        using var db = CreateDb();
        var service = new FleetWarrantiesAndDealersService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<FleetWarrantiesAndDealersService>.Instance);
        var ct = CancellationToken.None;

        var invalidProduct = await service.SaveProductWarrantyLegacyAsync(
            new SaveProductWarrantyLegacyRequest(0, TenantAlpha, 0, "", 10, "TR-10", null, 1000, null, "Falla", "Cambio", 500m), ct);
        invalidProduct.IsSuccess.Should().BeFalse();
        invalidProduct.Error.Should().Be("No se pudo guardar, por favor contacte a soporte");

        var savedProduct = await service.SaveProductWarrantyLegacyAsync(
            new SaveProductWarrantyLegacyRequest(0, TenantAlpha, 12, "Batería AGM", 10, "TR-10", 5, 120000, null, "Corto interno", "Reemplazo OEM", 2400m, "jdoe"), ct);
        savedProduct.IsSuccess.Should().BeTrue();
        savedProduct.Value.Message.Should().Be("Guardado Correctamente");

        var delProduct = await service.DeleteProductWarrantyLegacyAsync(TenantAlpha, savedProduct.Value.Data.Id, "jdoe", ct);
        delProduct.IsSuccess.Should().BeTrue();
        delProduct.Value.Should().Be("Eliminado Correctamente");

        var noAgency = await service.SaveMaintenanceWarrantyLegacyAsync(
            new SaveMaintenanceWarrantyLegacyRequest(0, TenantAlpha, 10, "tr-10", 501, null, null, null, null, null, "POR REFACCION", 1, "Tren Motriz", 2, "OEM", 15000m, "Falla inyector", 250000, 200000), ct);
        noAgency.IsSuccess.Should().BeFalse();
        noAgency.Error.Should().Be("Debe seleccionar una Agencia");

        var savedMtto = await service.SaveMaintenanceWarrantyLegacyAsync(
            new SaveMaintenanceWarrantyLegacyRequest(0, TenantAlpha, 10, "tr-10", 501, null, 7, "Kenworth Norte", null, null, "por refaccion", 1, "Tren Motriz", 2, "OEM", 15000m, "Falla inyector", 250000, 200000, "jdoe"), ct);
        savedMtto.IsSuccess.Should().BeTrue();
        savedMtto.Value.Message.Should().Be($"Garantia {savedMtto.Value.Data.Id} Guardado.");

        var savedPart = await service.SaveMaintenanceWarrantyPartLegacyAsync(
            new SaveMaintenanceWarrantyPartLegacyRequest(0, TenantAlpha, savedMtto.Value.Data.Id, 77, "  inyector electronico x15 ", 10, 2m, 7500m, "jdoe"), ct);
        savedPart.IsSuccess.Should().BeTrue();
        savedPart.Value.Message.Should().Be($"Articulo {savedPart.Value.Data.Id} Guardada");
        savedPart.Value.Data.ArticleDescription.Should().Be("INYECTOR ELECTRONICO X15");
        savedPart.Value.Data.LineTotal.Should().Be(15000m);

        var alertsOver = await service.GetUnitActiveWarrantiesLegacyAsync(TenantAlpha, 10, "TR-10", 250000, ct);
        alertsOver.IsSuccess.Should().BeTrue();
        alertsOver.Value.Should().ContainSingle(a => a.WarrantyId == savedMtto.Value.Data.Id && a.IsOverMileageLimit && a.HighlightColor == "RED");

        var alertsOk = await service.GetUnitActiveWarrantiesLegacyAsync(TenantAlpha, 10, "TR-10", 180000, ct);
        alertsOk.Value.Should().ContainSingle(a => a.WarrantyId == savedMtto.Value.Data.Id && !a.IsOverMileageLimit && a.HighlightColor == "NONE");

        var delPart = await service.DeleteMaintenanceWarrantyPartLegacyAsync(TenantAlpha, savedPart.Value.Data.Id, "jdoe", ct);
        delPart.IsSuccess.Should().BeTrue();
        delPart.Value.Should().Be($"El registro <b>{savedPart.Value.Data.Id}</b> fue Cancelado!.");

        var delMtto = await service.DeleteMaintenanceWarrantyLegacyAsync(TenantAlpha, savedMtto.Value.Data.Id, "jdoe", ct);
        delMtto.IsSuccess.Should().BeTrue();
        delMtto.Value.Should().Be($"Garantia {savedMtto.Value.Data.Id} Eliminado.");
    }

    [Fact]
    public async Task GastosPatio_AbcGastos_EnforcesTypeIncomeOperatorAccountAndExactMessages()
    {
        using var db = CreateDb();
        var service = new TerminalYardControlService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<TerminalYardControlService>.Instance);
        var ct = CancellationToken.None;

        var missingOpAcct = await service.SaveYardExpenseConceptLegacyAsync(
            new SaveYardExpenseConceptLegacyRequest(0, TenantAlpha, "Maniobra nocturna", "Percepcion", "5100-01", true, null, null, "admin"), ct);
        missingOpAcct.IsSuccess.Should().BeFalse();
        missingOpAcct.Error.Should().Be("Favor de capturar el tipo de cuenta.");

        var percepcion = await service.SaveYardExpenseConceptLegacyAsync(
            new SaveYardExpenseConceptLegacyRequest(0, TenantAlpha, "  bono patio nocturno ", "Percepcion", "5100-01", true, 3, "Bono Operador", "admin"), ct);
        percepcion.IsSuccess.Should().BeTrue();
        percepcion.Value.Message.Should().Be("Gasto De Patio Guardado Gorrectamente");
        percepcion.Value.Data.ConceptName.Should().Be("BONO PATIO NOCTURNO");
        percepcion.Value.Data.IsIncome.Should().BeTrue();
        percepcion.Value.Data.ConceptType.Should().Be("PERCEPCION");

        var gasto = await service.SaveYardExpenseConceptLegacyAsync(
            new SaveYardExpenseConceptLegacyRequest(0, TenantAlpha, "Casetas patio", "Gasto", "6200-02", false, null, null, "admin"), ct);
        gasto.IsSuccess.Should().BeTrue();
        gasto.Value.Data.IsIncome.Should().BeFalse();

        var deleted = await service.DeleteYardExpenseConceptLegacyAsync(TenantAlpha, percepcion.Value.Data.Id, "admin", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Gasto De Patio Eliminado Gorrectamente");

        var list = await service.GetYardExpenseConceptsLegacyAsync(TenantAlpha, null, ct);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.Id == gasto.Value.Data.Id);
    }

    [Fact]
    public async Task CajaChicaCategories_AbcGastosCajaChica_EnforcesUppercaseTruncationCrudAndExactMessages()
    {
        using var db = CreateDb();
        var service = new PettyCashService(db, new Mock<ITenantPolicyProvider>().Object);
        var ct = CancellationToken.None;

        var missingConcept = await service.SaveLegacyExpenseCategoryAsync(
            new SaveLegacyPettyCashCategoryRequest(0, TenantAlpha, "C01", "", "6100", "Gasto"), ct);
        missingConcept.IsSuccess.Should().BeFalse();
        missingConcept.Error.Should().Be("El concepto es requerido.");

        var created = await service.SaveLegacyExpenseCategoryAsync(
            new SaveLegacyPettyCashCategoryRequest(0, TenantAlpha, "cch-001-longcode", "papelería y artículos administrativos", "6100-010-001", "gastos administrativos generales", true, "tester"), ct);
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be($"El registro <b>{created.Value.Data.Id}</b> fue Agregado!.");
        created.Value.Data.Code.Should().Be("CCH-001-LO");
        created.Value.Data.Concept.Length.Should().BeLessThanOrEqualTo(30);
        created.Value.Data.AccountingAccount.Should().Be("6100-010-001");
        created.Value.Data.AccountingConcept.Should().Be("GASTOS ADMINISTRATIVOS GENERALES");

        var duplicateCode = await service.SaveLegacyExpenseCategoryAsync(
            new SaveLegacyPettyCashCategoryRequest(0, TenantAlpha, "CCH-001-LO", "Otro concepto", "6100", "Otro"), ct);
        duplicateCode.IsSuccess.Should().BeFalse();

        var updated = await service.SaveLegacyExpenseCategoryAsync(
            new SaveLegacyPettyCashCategoryRequest(created.Value.Data.Id, TenantAlpha, "CCH-001", "mensajeria urgente", "6100-020", "mensajeria", true, "tester"), ct);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Message.Should().Be($"El registro <b>{created.Value.Data.Id}</b> fue actualizado!.");
        updated.Value.Data.Concept.Should().Be("MENSAJERIA URGENTE");

        var deleted = await service.DeleteLegacyExpenseCategoryAsync(created.Value.Data.Id, TenantAlpha, "tester", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro <b>{created.Value.Data.Id}</b> fue eliminado!.");

        var afterDelete = await service.GetLegacyExpenseCategoriesAsync(TenantAlpha, true, ct);
        afterDelete.IsSuccess.Should().BeTrue();
        afterDelete.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GastosComprobar_AbcGastosComprobar_EnforcesCapsWordsTripTeamChargeAndAuthLock()
    {
        using var db = CreateDb();
        var service = new DriverTravelExpenseService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<DriverTravelExpenseService>.Instance);
        var ct = CancellationToken.None;

        var cap = await service.SaveExpenseConceptCapLegacyAsync(
            new SaveExpenseConceptCapCatalogRequest(0, TenantAlpha, "MANIOBRA", "Maniobra en patio", 500m, 750m, true, true, true, false), ct);
        cap.IsSuccess.Should().BeTrue();

        var missingConcept = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, 0, 9001, "BIT-1", false, false, false, null, 200m, null, "Obs", "Semanal"), ct);
        missingConcept.IsSuccess.Should().BeFalse();
        missingConcept.Error.Should().Be("Es necesario seleccionar un Gasto!");

        var missingObs = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, false, false, null, 200m, null, "   ", "Semanal"), ct);
        missingObs.IsSuccess.Should().BeFalse();
        missingObs.Error.Should().Be("La sección observaciones debe contener 1 palabras como mínimo.");

        var missingTrip = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, null, null, false, false, false, null, 200m, null, "Sin viaje", "Semanal"), ct);
        missingTrip.IsSuccess.Should().BeFalse();
        missingTrip.Error.Should().Be("Debe tener relacionado un viaje y una bitacora de viaje para Guardar");

        var overSingleMax = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, false, false, null, 600m, null, "Excede monto", "Semanal"), ct);
        overSingleMax.IsSuccess.Should().BeFalse();
        overSingleMax.Error.Should().Be("El monto es mayor al Monto Maximo permitido para ese Gasto!");

        var noTeam = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, false, true, null, 100m, null, "Sin team", "Semanal"), ct);
        noTeam.IsSuccess.Should().BeFalse();
        noTeam.Error.Should().Be("¡Es necesario que el Operador este asignado a un Team Articulado!");

        var firstSaved = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, false, false, null, 400m, "DOC-1", "Descarga cliente", "Semanal", "coord"), ct);
        firstSaved.IsSuccess.Should().BeTrue();
        firstSaved.Value.Message.Should().Be("Gasto Agregado Correctamente");
        firstSaved.Value.ChargeToOperator.Should().BeTrue();

        var overConceptCap = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, false, false, null, 400m, "DOC-2", "Excede acumulado", "Semanal"), ct);
        overConceptCap.IsSuccess.Should().BeFalse();
        overConceptCap.Error.Should().Be("El monto supera el tope maximo permitido para ese concepto!");

        var authorized = await service.SetTravelExpenseComplementStatusLegacyAsync(firstSaved.Value.Id, TenantAlpha, "AUTORIZADO", null, "auditor", ct);
        authorized.IsSuccess.Should().BeTrue();

        var blockedEdit = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(firstSaved.Value.Id, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, true, false, null, 350m, "DOC-1", "Intento cambio", "Semanal"), ct);
        blockedEdit.IsSuccess.Should().BeFalse();
        blockedEdit.Error.Should().Be("No puede modificar el gasto porque ya está autorizado.");

        var blockedCancel = await service.CancelTravelExpenseComplementLegacyAsync(firstSaved.Value.Id, TenantAlpha, "auditor", ct);
        blockedCancel.IsSuccess.Should().BeFalse();
        blockedCancel.Error.Should().Be("No puede cancelar el gasto porque ya está autorizado.");

        var toCancel = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, true, false, null, 200m, "DOC-3", "Cancelable", "Semanal"), ct);
        toCancel.IsSuccess.Should().BeTrue();
        var cancelled = await service.CancelTravelExpenseComplementLegacyAsync(toCancel.Value.Id, TenantAlpha, "coord", ct);
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value.Should().Be("Eliminado Correctamente");

        var paidSaved = await service.SaveTravelExpenseComplementLegacyAsync(
            new SaveTravelExpenseComplementLegacyRequest(0, TenantAlpha, 0, 44, cap.Value.Id, 9001, "BIT-1", false, true, false, null, 150m, "DOC-4", "Pagado en cierre", "Semanal"), ct);
        paidSaved.IsSuccess.Should().BeTrue();
        var markedPaid = await service.SetTravelExpenseComplementStatusLegacyAsync(paidSaved.Value.Id, TenantAlpha, "PAGADO", 150m, "pagador", ct);
        markedPaid.IsSuccess.Should().BeTrue();

        var summary = await service.GetTravelExpenseComplementsLegacyAsync(TenantAlpha, 44, 9001, ct);
        summary.IsSuccess.Should().BeTrue();
        summary.Value.AutorizadoTotal.Should().Be(400m);
        summary.Value.EliminadoTotal.Should().Be(200m);
        summary.Value.PagadoTotal.Should().Be(150m);
        summary.Value.PendienteTotal.Should().Be(0m);
    }
}
