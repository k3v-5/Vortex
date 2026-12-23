using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0130ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private (Mock<ITenantContext>, Mock<ITenantPolicyProvider>) CreateMocks(int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");

        var policyMock = new Mock<ITenantPolicyProvider>();
        return (tenantMock, policyMock);
    }

    [Fact]
    public async Task AbcClientesTraslados_Should_SaveUpdateReadAndSoftDeleteCustomerTransfer()
    {
        using var db = CreateDbContext("D0130_CustomerTransfers");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new FreightCommercialService(
            db,
            tenantMock.Object,
            policyMock.Object,
            NullLogger<FreightCommercialService>.Instance);

        var created = await service.SaveCustomerTransferClientAsync(new SaveCustomerTransferClientRequest(
            0,
            "TRAS-001",
            "Cliente Automotriz Traslados",
            14,
            "CAT850101XYZ",
            "USR_ADMIN"));

        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Guardado Correctamente");
        created.Value.Codigo.Should().Be("TRAS-001");
        created.Value.IdFabricante.Should().Be(14);

        var loaded = await service.GetCustomerTransferClientByIdAsync(created.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Nombre.Should().Be("Cliente Automotriz Traslados");
        loaded.Value.Rfc.Should().Be("CAT850101XYZ");

        var updated = await service.SaveCustomerTransferClientAsync(new SaveCustomerTransferClientRequest(
            created.Value.Id,
            "TRAS-001B",
            "Cliente Traslados Editado",
            22,
            "CTE900202ABC",
            "USR_EDIT"));

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Message.Should().Be("Guardado Correctamente");
        updated.Value.Codigo.Should().Be("TRAS-001B");

        var deleted = await service.DeleteCustomerTransferClientAsync(created.Value.Id, "USR_DEL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado Correctamente");

        var afterDelete = await service.GetCustomerTransferClientByIdAsync(created.Value.Id);
        afterDelete.IsSuccess.Should().BeFalse();

        var failDelete = await service.DeleteCustomerTransferClientAsync(0, "USR_DEL");
        failDelete.IsSuccess.Should().BeFalse();
        failDelete.Error.Should().Be("No se pudo eliminar, por favor contacte a soporte");
    }

    [Fact]
    public async Task AbcCobroAnticiposTeamB1_Should_BlockWithoutSecondOperator_AndSplitAdvancePreservingOriginalAmount()
    {
        using var db = CreateDbContext("D0130_TeamAdvanceSplit");
        var (_, policyMock) = CreateMocks(1);
        var service = new DriverTravelExpenseService(
            db,
            policyMock.Object,
            NullLogger<DriverTravelExpenseService>.Instance);

        db.Employees.AddRange(
            new Employee(101, 1, "OP-101", "JUAN", null, "TITULAR", null, "TITJ800101XYZ", "TITJ800101HDFR01", "OPERADOR", "juan@vortex.mx", "8180000101", "ACTIVO"),
            new Employee(102, 1, "OP-102", "PEDRO", null, "TEAM", null, "TEAP820202XYZ", "TEAP820202HDFR02", "OPERADOR", "pedro@vortex.mx", "8180000102", "ACTIVO"));

        var advance = new DriverTravelAdvance
        {
            Id = 500,
            CompanyId = 1,
            Folio = "VIAT-500",
            OperatorEmployeeId = 101,
            OperatorName = "JUAN TITULAR",
            UnitId = 10,
            UnitEconomicNumber = "TR-10",
            AssignmentOrderId = 9001,
            RequestedAmount = 5000m,
            AuthorizedAmount = 5000m,
            DisbursedAmount = 5000m,
            BalanceAmount = 5000m,
            Status = DriverAdvanceStatus.DISPERSADO
        };
        db.DriverTravelAdvances.Add(advance);
        await db.SaveChangesAsync();

        var blocked = await service.SplitTeamAdvanceAsync(new SplitTeamAdvancePayload(
            101,
            null,
            "USR_OPS",
            new List<SplitTeamAdvanceItemPayload> { new(500, "ANTICIPO_VIAJE", 3000m, 2000m) }), 1);

        blocked.Success.Should().BeFalse();
        blocked.Message.Should().Be("No se puede dividir el anticipo sin un segundo operador");

        var details = await service.GetTeamAdvanceSplitDetailsAsync(1, 101, 102, "9001", 1);
        details.Operator1Name.Should().Be("JUAN TITULAR");
        details.Operator2Name.Should().Be("PEDRO TEAM");
        details.Items.Should().ContainSingle(x => x.Id == 500 && x.MontoOriginal == 5000m);

        var splitResult = await service.SplitTeamAdvanceAsync(new SplitTeamAdvancePayload(
            101,
            102,
            "USR_OPS",
            new List<SplitTeamAdvanceItemPayload> { new(500, "ANTICIPO_VIAJE", 3000m, 2000m) }), 1);

        splitResult.Success.Should().BeTrue();
        splitResult.Message.Should().Be("Guardado correctamente.");
        splitResult.UpdatedCount.Should().Be(1);

        var reloadedOriginal = await db.DriverTravelAdvances.FirstAsync(a => a.Id == 500);
        reloadedOriginal.AuthorizedAmount.Should().Be(3000m);
        reloadedOriginal.OriginalAmountBeforeSplit.Should().Be(5000m);

        var childAdvance = await db.DriverTravelAdvances.FirstOrDefaultAsync(a => a.ParentAdvanceId == 500);
        childAdvance.Should().NotBeNull();
        childAdvance!.OperatorEmployeeId.Should().Be(102);
        childAdvance.OperatorName.Should().Be("PEDRO TEAM");
        childAdvance.AuthorizedAmount.Should().Be(2000m);
        childAdvance.OriginalAmountBeforeSplit.Should().Be(5000m);
    }

    [Fact]
    public async Task AbcCodigoProducto_Should_ValidateZeroPaddingDigitsInitialValueAndSeries_AndManageCodigoAndNumSerie()
    {
        using var db = CreateDbContext("D0130_ProductCodeSequences");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new FreightCommercialService(
            db,
            tenantMock.Object,
            policyMock.Object,
            NullLogger<FreightCommercialService>.Instance);

        var missingDigits = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "CODIGO", "PRD-", true, "", "1", null, "USR"));
        missingDigits.IsSuccess.Should().BeFalse();
        missingDigits.Error.Should().Be("Capture una cantidad de digitos a aplicar a la izquierda");

        var zeroDigits = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "CODIGO", "PRD-", true, "0", "1", null, "USR"));
        zeroDigits.IsSuccess.Should().BeFalse();
        zeroDigits.Error.Should().Be("Sólo se permiten números mayores a cero.");

        var missingInitial = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "CODIGO", "PRD-", true, "5", "", null, "USR"));
        missingInitial.IsSuccess.Should().BeFalse();
        missingInitial.Error.Should().Be("Capture un valor inicial.");

        var negativeInitial = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "CODIGO", "PRD-", true, "5", "-10", null, "USR"));
        negativeInitial.IsSuccess.Should().BeFalse();
        negativeInitial.Error.Should().Be("Sólo se permiten números positivos.");

        var missingSeries = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "CODIGO", "", true, "5", "1", null, "USR"));
        missingSeries.IsSuccess.Should().BeFalse();
        missingSeries.Error.Should().Be("Capture una serie.");

        var savedCode = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "CODIGO", "PRD-", true, "6", "100", "3", "USR"));
        savedCode.IsSuccess.Should().BeTrue();
        savedCode.Value!.Message.Should().Be("La configuración fue agregada exitosamente.");
        savedCode.Value.CantidadDigitos.Should().Be(6);

        var savedSerial = await service.SaveProductCodeSequenceConfigAsync(
            new SaveProductCodeConfigRequest(0, "NUM_SERIE", "SER-", false, "0", "1", "4", "USR"));
        savedSerial.IsSuccess.Should().BeTrue();

        var deletedSerial = await service.DeleteProductCodeSequenceConfigAsync(savedSerial.Value!.Id, "NUM_SERIE", "USR");
        deletedSerial.IsSuccess.Should().BeTrue();
        deletedSerial.Value.Should().Be("La configuración fue eliminada.");

        var remainingCode = await service.GetProductCodeSequenceConfigAsync("CODIGO");
        remainingCode.IsSuccess.Should().BeTrue();
        remainingCode.Value!.SerieCapturada.Should().Be("PRD-");
    }

    [Fact]
    public async Task AbcCodigoUnidad_Should_GenerateDefaultUnits_SaveUpdateWithBoldIdMessage_AndSoftDelete()
    {
        using var db = CreateDbContext("D0130_SatUnits");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new FinalMonolithCompletionService(db, policyMock.Object, tenantMock.Object);

        var gen = await service.GenerateDefaultSatUnitsAsync();
        gen.IsSuccess.Should().BeTrue();
        gen.Value.Should().BeGreaterThan(0);

        var saved = await service.SaveSatUnitOfMeasurementAsync(new SaveUnitOfMeasurementSatRequest(
            0,
            "XBX",
            "Caja",
            "CJA",
            "Caja logística SAT",
            new DateTime(2024, 1, 1),
            new DateTime(2030, 12, 31),
            "USR_SAT"));

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue guardado!.");
        saved.Value.Clave.Should().Be("XBX");

        var loaded = await service.GetSatUnitOfMeasurementByIdAsync(saved.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.NombreCorto.Should().Be("CJA");

        var deleted = await service.DeleteSatUnitOfMeasurementAsync(saved.Value.Id, "USR_SAT");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Eliminado!.");
    }

    [Fact]
    public async Task AbcComedorTicket_Should_IssueTicketWithTokenAndQr_AndSoftDeleteForInternalAndExternalGuests()
    {
        using var db = CreateDbContext("D0130_CafeteriaTickets");
        var (tenantMock, _) = CreateMocks(1);
        var service = new EmployeeSavingsAndCafeteriaService(
            db,
            tenantMock.Object,
            NullLogger<EmployeeSavingsAndCafeteriaService>.Instance,
            new CreateSavingsContributionRequestValidator(),
            new CreateSavingsPeriodCycleValidator(),
            new RequestSavingsLoanApplicationValidator(),
            new TripartiteApproveLoanValidator(),
            new CreateCafeteriaMenuItemValidator(),
            new IssueMealTicketValidator(),
            new CalculateOperatorAnnualDeductionValidator());

        var issued = await service.IssueMealTicketLegacyAsync(new IssueCafeteriaMealTicketLegacyRequest(
            true,
            "PROVEEDOR VISITANTE",
            null,
            0,
            "USR_COMEDOR"));

        issued.Message.Should().Be("Se guardó correctamente");
        issued.Token.Should().StartWith("TKT-");
        issued.QrCodeBase64.Should().NotBeNullOrWhiteSpace();
        issued.EsExterno.Should().BeTrue();
        issued.TrabajadorExterno.Should().Be("PROVEEDOR VISITANTE");

        var loaded = await service.GetMealTicketByIdLegacyAsync(issued.Id);
        loaded.Should().NotBeNull();
        loaded!.Token.Should().Be(issued.Token);

        var deleteMsg = await service.DeleteMealTicketLegacyAsync(issued.Id, "USR_COMEDOR");
        deleteMsg.Should().Be("Se eliminó correctamente");

        var afterDelete = await service.GetMealTicketByIdLegacyAsync(issued.Id);
        afterDelete.Should().BeNull();

        var failDelete = await service.DeleteMealTicketLegacyAsync(0, "USR_COMEDOR");
        failDelete.Should().Be("Ocurrió un error al guardar, contacte a soporte");
    }
}
