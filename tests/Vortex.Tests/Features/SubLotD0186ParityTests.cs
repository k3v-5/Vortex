using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Validators;
using Vortex.Application.Features.Workshop.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0186ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1, string user = "ADMIN")
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITreasuryPolicy>(It.IsAny<int>())).Returns(new DefaultTreasuryPolicy());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns(user);

        return new TreasuryService(
            db, pp.Object, tenantMock.Object, new PacTimbradoEmulatorService(),
            NullLogger<TreasuryService>.Instance,
            new CreateBankAccountValidator(), new CreateBankMovementValidator(),
            new ReconcileBankMovementValidator(), new CreatePaymentComplementValidator());
    }

    [Fact]
    public async Task AbcOrdenServicio_CanonicalWorkOrderLifecycle_ValidatesDuplicateFolioAndIsolation()
    {
        using var db = CreateDb("D0186_WorkOrder_Lifecycle");
        var service = new WorkOrderService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<WorkOrderService>.Instance);

        var req = new CreateWorkOrderRequest
        {
            CompanyId = 1,
            Folio = "OT-D0186-001",
            OrderType = "CORRECTIVO",
            UnitId = 10,
            UnitEconomicNumber = "TR-10",
            WorkshopId = 1,
            WorkshopName = "TALLER CENTRAL",
            Mileage = 125000,
            FailureReported = "Falla en frenos",
            Comments = "Revisión prioritaria"
        };

        var createRes = await service.CreateAsync(req, "MECANICO_01");
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.Should().BeGreaterThan(0);

        var dupRes = await service.CreateAsync(req, "MECANICO_01");
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.ErrorCode.Should().Be("DUPLICATE_FOLIO");

        var listComp1 = await service.ListAsync(1);
        listComp1.Value.Should().HaveCount(1);

        var listComp2 = await service.ListAsync(2);
        listComp2.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcOrigenesDestinosMovPatio_SaveAndDelete_ValidatesPostalCodeAndSatCatalog()
    {
        using var db = CreateDb("D0186_YardOriginDest");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        var service = new YardAndGateManagementService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantMock.Object, NullLogger<YardAndGateManagementService>.Instance);

        var emptyCpReq = new SaveYardOriginDestinationLegacyRequest(
            0, 1, "PATIO NORTE", true, true, "", 1, "MEXICO", 19, "NUEVO LEON", 39, "MONTERREY", 25.68m, -100.31m, "OBS");
        var emptyCpRes = await service.SaveYardOriginDestinationLegacyAsync(emptyCpReq);
        emptyCpRes.IsSuccess.Should().BeFalse();
        emptyCpRes.ErrorCode.Should().Be("-1");
        emptyCpRes.Error.Should().Be("Capture un codigo postal válido para el catálogo del SAT.");

        var unknownCpRes = await service.SaveYardOriginDestinationLegacyAsync(emptyCpReq with { PostalCode = "99999" });
        unknownCpRes.IsSuccess.Should().BeFalse();
        unknownCpRes.ErrorCode.Should().Be("-3");
        unknownCpRes.Error.Should().Be("El codigo postal no se encuentra en el catálogo del SAT.");

        db.PostalCodeSettlements.Add(new PostalCodeSettlementRecord
        {
            CompanyId = 1,
            MunicipalityId = 39,
            StateProvinceCode = "NL",
            PostalCode = "64000",
            SettlementName = "CENTRO",
            SatColoniaCode = "0001"
        });
        await db.SaveChangesAsync();

        var saveRes = await service.SaveYardOriginDestinationLegacyAsync(emptyCpReq with { PostalCode = "64000", User = "YARD_ADMIN" });
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Message.Should().Be($"El registro <b>{saveRes.Value.Id}</b> fue Actualizado!.");

        var crossTenantDelete = await service.DeleteYardOriginDestinationLegacyAsync(2, saveRes.Value.Id, "OTRO");
        crossTenantDelete.IsSuccess.Should().BeFalse();

        var deleteRes = await service.DeleteYardOriginDestinationLegacyAsync(1, saveRes.Value.Id, "YARD_ADMIN");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($"El registro <b>{saveRes.Value.Id}</b> fue Eliminado!.");
    }

    [Fact]
    public async Task AbcPagoCategoriaUnidadConvenio_Save_ValidatesConfigSelectionSalaryCurrencyAndDuplicates()
    {
        using var db = CreateDb("D0186_CategoryPay");
        var service = new SavingsAndLoansService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        var disabledRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(
            new SaveAgreementUnitCategoryPayLegacyRequest(0, 1, false, 10, "CONV", 2, "TRACTO", 500m, "MXN", 1m));
        disabledRes.IsSuccess.Should().BeFalse();

        var noAgreementRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(
            new SaveAgreementUnitCategoryPayLegacyRequest(0, 1, true, 0, "", 2, "TRACTO", 500m, "MXN", 1m));
        noAgreementRes.IsSuccess.Should().BeFalse();
        noAgreementRes.Error.Should().Be("Debe seleccionar un Convenio de Venta");

        var noCategoryRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(
            new SaveAgreementUnitCategoryPayLegacyRequest(0, 1, true, 10, "CONV", 0, "", 500m, "MXN", 1m));
        noCategoryRes.IsSuccess.Should().BeFalse();
        noCategoryRes.Error.Should().Be("Debe seleccionar una categoria de unidad.");

        var noSalaryRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(
            new SaveAgreementUnitCategoryPayLegacyRequest(0, 1, true, 10, "CONV", 2, "TRACTO", 0m, "MXN", 1m));
        noSalaryRes.IsSuccess.Should().BeFalse();
        noSalaryRes.Error.Should().Be("Sueldo pago operador es requerido.");

        var noFxRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(
            new SaveAgreementUnitCategoryPayLegacyRequest(0, 1, true, 10, "CONV", 2, "TRACTO", 500m, "USD", 0m));
        noFxRes.IsSuccess.Should().BeFalse();

        var validReq = new SaveAgreementUnitCategoryPayLegacyRequest(
            0, 1, true, 10, "CONVENIO BAJIO", 2, "QUINTA RUEDA", 850m, "USD", 19.50m, 100m, 150m, true, "ADMIN");
        var saveRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Message.Should().Be("Pago Guardado Correctamente.");

        var dupRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(validReq);
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.ErrorCode.Should().Be("-2");
        dupRes.Error.Should().Be("Ya existe un pago para esa categoria.");

        var otherCompanyRes = await service.SaveAgreementUnitCategoryPayLegacyAsync(validReq with { CompanyId = 2 });
        otherCompanyRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcPagosPrestamoCajaAhorro_ManualPaymentAndDelete_ValidatesTotalsAndLifecycle()
    {
        using var db = CreateDb("D0186_LoanManualPayment");
        var service = new SavingsAndLoansService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        var invalidRes = await service.SaveSavingsLoanManualPaymentLegacyAsync(
            new SaveSavingsLoanManualPaymentLegacyRequest(0, 1, 55, 0m, 0m, DateTime.UtcNow, DateTime.UtcNow, "CTA-BANCO"));
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var saveRes = await service.SaveSavingsLoanManualPaymentLegacyAsync(
            new SaveSavingsLoanManualPaymentLegacyRequest(0, 1, 55, 1200m, 150m, DateTime.UtcNow, DateTime.UtcNow, "CTA-BANCO", null, "ABONO", "CAJERO"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.TotalPaymentAmount.Should().Be(1350m);
        saveRes.Value.PaymentModule.Should().Be("MANUAL");
        saveRes.Value.Message.Should().Be($" Pago Prestamo {saveRes.Value.Id} Guardado.");

        var wrongCoDelete = await service.DeleteSavingsLoanManualPaymentLegacyAsync(2, saveRes.Value.Id, "OTRO");
        wrongCoDelete.IsSuccess.Should().BeFalse();

        var deleteRes = await service.DeleteSavingsLoanManualPaymentLegacyAsync(1, saveRes.Value.Id, "CAJERO");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be($" Pago Prestamo {saveRes.Value.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcPagosProveedorLayOut_ReferencePeriodAndAdvanceMargin_EnforcesLegacyRules()
    {
        using var db = CreateDb("D0186_SupplierLayout");
        var service = CreateTreasuryService(db);
        var today = DateTime.UtcNow.Date;

        var noBankRes = await service.SaveSupplierPaymentReferenceLegacyAsync(new SaveSupplierPaymentReferenceLegacyRequest(
            0, 1, 10, "PESOS", 99, false, "", "MXN", 1m, today, today, today, true, true, "REF-1", "POL-1", 1000m));
        noBankRes.IsSuccess.Should().BeFalse();
        noBankRes.Error.Should().Be("Falta capturar cuenta Banco en Beneficiarios, apartado Cuentas banco.");

        var noFxRes = await service.SaveSupplierPaymentReferenceLegacyAsync(new SaveSupplierPaymentReferenceLegacyRequest(
            0, 1, 10, "DOLARES", 99, true, "0123456789", "USD", 0m, today, today, today, true, true, "REF-1", "POL-1", 1000m));
        noFxRes.IsSuccess.Should().BeFalse();
        noFxRes.Error.Should().Be("El tipo de cambio es requerido.");

        var priorDateRes = await service.SaveSupplierPaymentReferenceLegacyAsync(new SaveSupplierPaymentReferenceLegacyRequest(
            0, 1, 10, "MXN", 99, true, "0123456789", "MXN", 1m, today.AddDays(-2), today, today, true, true, "REF-1", "POL-1", 1000m));
        priorDateRes.IsSuccess.Should().BeFalse();
        priorDateRes.Error.Should().Be("La fecha del depósito no puede ser menor a la fecha del movimiento bancario");

        var dateMismatchRes = await service.SaveSupplierPaymentReferenceLegacyAsync(new SaveSupplierPaymentReferenceLegacyRequest(
            0, 1, 10, "MXN", 99, true, "0123456789", "MXN", 1m, today.AddDays(1), today, today, true, true, "REF-1", "POL-1", 1000m));
        dateMismatchRes.IsSuccess.Should().BeFalse();
        dateMismatchRes.Error.Should().Be("¡No es posible registrar Referencia, ya que la fecha del depósito no concuerda con la del Anticipo o Factura!");

        var validRes = await service.SaveSupplierPaymentReferenceLegacyAsync(new SaveSupplierPaymentReferenceLegacyRequest(
            0, 1, 10, "MXN", 99, true, "0123456789", "MXN", 1m, today, today, today, true, true, "REF-OK", "POL-OK", 1000m, "TESORERO"));
        validRes.IsSuccess.Should().BeTrue();
        validRes.Value!.Message.Should().Be("Referencia Generada");

        var marginFail = await service.ApplySupplierAdvanceReferenceLegacyAsync(
            new ApplySupplierAdvanceReferenceLegacyRequest(validRes.Value.Id, 1, 1000m, 980m, 5m, true, "TESORERO"));
        marginFail.IsSuccess.Should().BeFalse();
        marginFail.Error.Should().Be("La diferencia es mayor al margen configurado");

        var marginOk = await service.ApplySupplierAdvanceReferenceLegacyAsync(
            new ApplySupplierAdvanceReferenceLegacyRequest(validRes.Value.Id, 1, 1000m, 997m, 5m, true, "TESORERO"));
        marginOk.IsSuccess.Should().BeTrue();
        marginOk.Value!.IsAdvanceApplied.Should().BeTrue();
        marginOk.Value.Message.Should().Be("Anticipo aplicado correctamente.");

        var closedDelete = await service.DeleteSupplierPaymentReferenceLegacyAsync(
            new DeleteSupplierPaymentReferenceLegacyRequest(validRes.Value.Id, 1, true, "TESORERO"));
        closedDelete.IsSuccess.Should().BeFalse();
        closedDelete.Error.Should().Be("No se puede rliminar la referencia debido a que la póliza esta en periodo cerrado.");

        var openDelete = await service.DeleteSupplierPaymentReferenceLegacyAsync(
            new DeleteSupplierPaymentReferenceLegacyRequest(validRes.Value.Id, 1, false, "TESORERO"));
        openDelete.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcPais_SaveContinentsAndDelete_EnforcesCompanyOwnership()
    {
        using var db = CreateDb("D0186_CountryCatalog");
        var service = new GeographicTerritoryService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<GeographicTerritoryService>.Instance);

        var continentsRes = await service.GetContinentsLegacyAsync(1);
        continentsRes.IsSuccess.Should().BeTrue();
        continentsRes.Value.Should().Contain(new[] { "AFRICA", "AMERICA", "ASIA", "EUROPA", "OCEANIA" });

        var saveRes = await service.SaveCountryLegacyAsync(new SaveLegacyCountryRequest(0, 1, "MEXICO", "AMERICA", "MEX", "ADMIN"));
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value!.Message.Should().Be($"El registro <b>{saveRes.Value.Id}</b> fue guardado!.");

        var crossDelete = await service.DeleteCountryLegacyAsync(saveRes.Value.Id, 2, "INTRUSO");
        crossDelete.IsSuccess.Should().BeFalse();
        crossDelete.Error.Should().Be("Solo se pueden eliminar regstros creados por la empresa!");

        var ownerDelete = await service.DeleteCountryLegacyAsync(saveRes.Value.Id, 1, "ADMIN");
        ownerDelete.IsSuccess.Should().BeTrue();
        ownerDelete.Value.Should().Be($"El registro <b>{saveRes.Value.Id}</b> fue Eliminado!.");
    }
}
