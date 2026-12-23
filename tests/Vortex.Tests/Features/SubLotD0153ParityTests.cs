using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0153ParityTests
{
    private const int TenantAlpha = 1;

    private static VortexDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static EmployeeSeveranceService CreateSeveranceService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ISeverancePolicy>(It.IsAny<int>())).Returns(new DefaultSeverancePolicy());
        return new EmployeeSeveranceService(
            db, policyMock.Object,
            new CalculateSeveranceSettlementDtoValidator(), new ApproveSeveranceSettlementDtoValidator(),
            new DisburseSeveranceSettlementDtoValidator(), new AddSeveranceDeductionDtoValidator(),
            new ScheduleCfcrlAgreementDtoValidator(), new UpdateCfcrlAgreementStatusDtoValidator());
    }

    private static BillingAndSatPaymentService CreateBillingSatService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<BillingAndSatPaymentService>.Instance);

    private static IndustrialFormulasWarehouseService CreateWarehouseService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IIndustrialFormulasWarehousePolicy>(It.IsAny<int>()))
            .Returns(new DefaultIndustrialFormulasWarehousePolicy());
        return new IndustrialFormulasWarehouseService(db, policyMock.Object);
    }

    [Fact]
    public async Task FiniquitoNoFiscalLegacy_AbcFiniquito2_EnforcesZeroIsrOvertimePendingGuardAndAuthLock()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var emp = new Employee(201, "EMP-201", "Luis Hernandez", "HERL880303AAA", "HERL880303HDF01", "OPERADOR", null, TenantAlpha);
        db.Employees.Add(emp);
        await db.SaveChangesAsync(ct);

        var service = CreateSeveranceService(db);
        var now = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);

        var missingHire = await service.SaveFiniquitoNoFiscalLegacyAsync(
            new SaveFiniquitoReceiptLegacyRequest(0, TenantAlpha, 201, now, now, 2, 2, 365, 120, false, 4m, "TABLA", "No fiscal", "RH_ADMIN"), ct);
        missingHire.IsSuccess.Should().BeFalse();
        missingHire.Error.Should().Be("El trabajador no contiene Fecha de ingreso, favor de actualizar la información");

        emp.SetEmployment(new EmployeeEmployment(201, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), "TRAFICO", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 1200m, 36000m, 8400m, 0m, "BBVA", "1", "1"));
        await db.SaveChangesAsync(ct);

        var saved = await service.SaveFiniquitoNoFiscalLegacyAsync(
            new SaveFiniquitoReceiptLegacyRequest(0, TenantAlpha, 201, now, now, 2, 2, 365, 120, true, 4m, "NINGUNO", "Liquidación no fiscal", "RH_ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.IsFiscal.Should().BeFalse();
        saved.Value.IsrAmount.Should().Be(0m);
        saved.Value.GrossAmount.Should().BeGreaterThan(0m);
        saved.Value.NetPayAmount.Should().Be(saved.Value.GrossAmount);

        var addedExtra = await service.AddFiniquitoConceptLegacyAsync(
            saved.Value.ReceiptId,
            new AddFiniquitoConceptLegacyRequest(TenantAlpha, "P", "P_102", "Tiempo extra doble", 4m, "RH_ADMIN"),
            ct);
        addedExtra.IsSuccess.Should().BeTrue();
        addedExtra.Value!.IsrAmount.Should().Be(0m);
        addedExtra.Value.NetPayAmount.Should().Be(addedExtra.Value.GrossAmount);

        var badRecalc = await service.RecalculateFiniquitoNoFiscalLegacyAsync(
            saved.Value.ReceiptId, new RecalculateFiniquitoLegacyRequest(TenantAlpha, 6m, "RH_ADMIN"), ct);
        badRecalc.IsSuccess.Should().BeFalse();
        badRecalc.Error.Should().Be("Se modifico los dias pendientes de pago; Se debe guardar el recibo antes de recalcular");

        var regen = await service.RegenerateFiniquitoNoFiscalAmountsLegacyAsync(
            saved.Value.ReceiptId, new AuthorizeFiniquitoLegacyRequest(TenantAlpha, "RH_ADMIN"), ct);
        regen.IsSuccess.Should().BeTrue();
        regen.Value!.IsFiscal.Should().BeFalse();
        regen.Value.IsrAmount.Should().Be(0m);

        var auth = await service.AuthorizeFiniquitoNoFiscalLegacyAsync(
            saved.Value.ReceiptId, new AuthorizeFiniquitoLegacyRequest(TenantAlpha, "RH_DIR"), ct);
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.SubStatus.Should().Be("AUTORIZADO");
        auth.Value.AuthorizationPolicyFolio.Should().StartWith("POL-FIN-NF-");
        auth.Value.Message.Should().Be("Finiquito autorizado");

        var delBlocked = await service.DeleteFiniquitoReceiptLegacyAsync(saved.Value.ReceiptId, TenantAlpha, "RH_DIR", ct);
        delBlocked.IsSuccess.Should().BeFalse();

        var unauth = await service.UnauthorizeFiniquitoNoFiscalLegacyAsync(
            saved.Value.ReceiptId, new AuthorizeFiniquitoLegacyRequest(TenantAlpha, "RH_DIR"), ct);
        unauth.IsSuccess.Should().BeTrue();
        unauth.Value!.SubStatus.Should().Be("PENDIENTE");
        unauth.Value.Message.Should().Be("Finiquito desautorizado");
    }

    [Fact]
    public async Task PaymentMethodLegacy_AbcFormaPago_ValidatesVigenciasDuplicatesAndExactMessages()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var service = CreateBillingSatService(db);

        var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var invalidEnd = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc);
        var validEnd = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc);

        var badDates = await service.SavePaymentMethodLegacyAsync(
            new SavePaymentMethodLegacyRequest(0, TenantAlpha, "Transferencia electrónica", "03", start, invalidEnd, "ADMIN"), ct);
        badDates.IsSuccess.Should().BeFalse();
        badDates.Error.Should().Be("La fecha fin de vigencia no puede ser menor a la fecha inicio de vigencia.");

        var saved = await service.SavePaymentMethodLegacyAsync(
            new SavePaymentMethodLegacyRequest(0, TenantAlpha, "Transferencia electrónica de fondos", "03", start, validEnd, "ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue guardado!.");
        saved.Value.EffectiveStartDateUtc.Should().Be(start);
        saved.Value.EffectiveEndDateUtc.Should().Be(validEnd);

        var dup = await service.SavePaymentMethodLegacyAsync(
            new SavePaymentMethodLegacyRequest(0, TenantAlpha, "Duplicada", "03", start, validEnd, "ADMIN"), ct);
        dup.IsSuccess.Should().BeFalse();

        var delMissing = await service.DeletePaymentMethodLegacyAsync(TenantAlpha, 9999, "ADMIN", ct);
        delMissing.IsSuccess.Should().BeFalse();
        delMissing.Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var delOk = await service.DeletePaymentMethodLegacyAsync(TenantAlpha, saved.Value.Id, "ADMIN", ct);
        delOk.IsSuccess.Should().BeTrue();
        delOk.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Eliminado!.");
    }

    [Fact]
    public async Task LabelTemplateLegacy_AbcFormatoEtiqueta_HandlesDefaultToggleIndentationAndBatchCount()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var service = CreateWarehouseService(db);

        var t1 = await service.SaveLabelTemplateLegacyAsync(
            new SaveLabelTemplateLegacyRequest(0, TenantAlpha, "ZEBRA-GK420", "ACTIVO", true, "ALMACEN_1"), ct);
        t1.IsSuccess.Should().BeTrue();
        t1.Value!.IsDefault.Should().BeTrue();

        var t2 = await service.SaveLabelTemplateLegacyAsync(
            new SaveLabelTemplateLegacyRequest(0, TenantAlpha, "ZEBRA-ZT411", "ACTIVO", true, "ALMACEN_1"), ct);
        t2.IsSuccess.Should().BeTrue();
        t2.Value!.IsDefault.Should().BeTrue();

        var t1Reloaded = await service.GetLabelTemplateLegacyByIdAsync(TenantAlpha, t1.Value.Id, ct);
        t1Reloaded.IsSuccess.Should().BeTrue();
        t1Reloaded.Value!.IsDefault.Should().BeFalse();

        var emptyBatch = await service.SaveLabelTemplateFieldsBatchLegacyAsync(
            t2.Value.Id, new SaveLabelTemplateFieldsBatchLegacyRequest(TenantAlpha, Array.Empty<SaveLabelTemplateFieldItemRequest>(), "ALMACEN_1"), ct);
        emptyBatch.IsSuccess.Should().BeFalse();
        emptyBatch.Error.Should().Be("Ocurrio un problema al guardar, contacte a soporte");

        var batch = await service.SaveLabelTemplateFieldsBatchLegacyAsync(
            t2.Value.Id,
            new SaveLabelTemplateFieldsBatchLegacyRequest(
                TenantAlpha,
                new[]
                {
                    new SaveLabelTemplateFieldItemRequest(0, "FolioPedido", 10m, 15m, "MM", 80m, 12m, "LEFT", true, 3.5m, 1.2m, 14m),
                    new SaveLabelTemplateFieldItemRequest(0, "CodigoBarras", 10m, 35m, "MM", 90m, 25m, "CENTER", true, 1.0m, 1.0m, 12m)
                },
                "ALMACEN_1"),
            ct);
        batch.IsSuccess.Should().BeTrue();
        batch.Value!.Message.Should().Be("Se actualizaron 2 registros.");
        batch.Value.Fields.Should().HaveCount(2);
        batch.Value.Fields.First(f => f.Name == "FolioPedido").Indentation.Should().Be(3.5m);
    }

    [Fact]
    public async Task FormulaLegacy_AbcFormulas_EnforcesHeaderDetailsMathConversionDeleteAndMessages()
    {
        using var db = CreateDb();
        var ct = CancellationToken.None;
        var service = CreateWarehouseService(db);
        var createdDt = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc);

        var conv = await service.SaveUnitConversionLegacyAsync(
            new SaveUnitConversionLegacyRequest(0, TenantAlpha, 10, "GAL", "Galón", 20, "LTR", "Litro", 3.7854m, "PROD_USER"), ct);
        conv.IsSuccess.Should().BeTrue();

        var convList = await service.GetUnitConversionsLegacyAsync(TenantAlpha, 20, ct);
        convList.IsSuccess.Should().BeTrue();
        convList.Value.Should().ContainSingle(c => c.ConversionFactor == 3.7854m);

        var header = await service.SaveFormulaHeaderLegacyAsync(
            new SaveFormulaHeaderLegacyRequest(0, TenantAlpha, 500, "Aditivo Anticongelante", "FRM-001", "Mezcla Anticongelante", 10m, 20, "LTR", createdDt, "VIGENTE", 12m, "PROD_USER"), ct);
        header.IsSuccess.Should().BeTrue();
        header.Value!.Message.Should().Be($"El registro {header.Value.Id} fue actualizado!.");

        var d1 = await service.SaveFormulaDetailLegacyAsync(
            new SaveFormulaDetailLegacyRequest(TenantAlpha, header.Value.Id, 601, "ING-01", "Etilenglicol", 5m, 120m, 10, "GAL", "PROD_USER"), ct);
        d1.IsSuccess.Should().BeTrue();
        d1.Value!.TotalAmount.Should().Be(600m);
        d1.Value.AverageCost.Should().Be(60m);
        d1.Value.Details.Single().ConversionFactor.Should().Be(3.7854m);

        var d2 = await service.SaveFormulaDetailLegacyAsync(
            new SaveFormulaDetailLegacyRequest(TenantAlpha, header.Value.Id, 602, "ING-02", "Agua desmineralizada", 10m, 15m, 20, "LTR", "PROD_USER"), ct);
        d2.IsSuccess.Should().BeTrue();
        d2.Value!.TotalAmount.Should().Be(750m);
        d2.Value.AverageCost.Should().Be(75m);

        var firstDetailId = d2.Value.Details.First(x => x.IngredientProductId == 601).Id;
        var updatedDetail = await service.SaveFormulaDetailLegacyAsync(
            new SaveFormulaDetailLegacyRequest(TenantAlpha, header.Value.Id, 601, "ING-01", "Etilenglicol", 6m, 120m, 10, "GAL", "PROD_USER", firstDetailId), ct);
        updatedDetail.IsSuccess.Should().BeTrue();
        updatedDetail.Value!.TotalAmount.Should().Be(870m);
        updatedDetail.Value.AverageCost.Should().Be(87m);

        var delDetail = await service.DeleteFormulaDetailLegacyAsync(TenantAlpha, header.Value.Id, firstDetailId, "PROD_USER", ct);
        delDetail.IsSuccess.Should().BeTrue();
        delDetail.Value.Should().Be("Detalle Eliminado!");

        var afterDelDetail = await service.GetFormulaLegacyByIdAsync(TenantAlpha, header.Value.Id, ct);
        afterDelDetail.IsSuccess.Should().BeTrue();
        afterDelDetail.Value!.TotalAmount.Should().Be(150m);
        afterDelDetail.Value.AverageCost.Should().Be(15m);
        afterDelDetail.Value.Details.Should().ContainSingle(x => x.IngredientProductId == 602);

        var delMissing = await service.DeleteFormulaHeaderLegacyAsync(TenantAlpha, 99999, "PROD_USER", ct);
        delMissing.IsSuccess.Should().BeFalse();
        delMissing.Error.Should().Be("El registro no fue eliminado! intente mas tarde o llame a soporte por favor.");

        var delHeader = await service.DeleteFormulaHeaderLegacyAsync(TenantAlpha, header.Value.Id, "PROD_USER", ct);
        delHeader.IsSuccess.Should().BeTrue();
        delHeader.Value.Should().Be($"El registro {header.Value.Id} fue eliminado!.");
    }
}
