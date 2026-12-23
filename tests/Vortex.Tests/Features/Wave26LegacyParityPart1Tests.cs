using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave26LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave26Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L856ToL1033_PreTripInspectionsPartsInvoicesDriverSettlementsAndPtu_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

        (await woSvc.SavePreTripInspectionOrPartsInvoiceWave26Async(
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "INSPECCION_PREVIA", "INSP-0", 1, IsPreTripInspection: true, InspectionActivityCount: 0)))
            .Error.Should().Be("No se creo la orden de mtto ya que no existen actividades de inspección");

        (await woSvc.SavePreTripInspectionOrPartsInvoiceWave26Async(
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "REFACCIONES_FAC", "REF-NULL", 1, IsPartInvoiceAssociation: true, RequestedQuantity: null)))
            .Error.Should().Be("La cantidad no debe estar vacia.");

        (await woSvc.SavePreTripInspectionOrPartsInvoiceWave26Async(
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "REFACCIONES_FAC", "REF-ZERO", 1, IsPartInvoiceAssociation: true, RequestedQuantity: 0m)))
            .Error.Should().Be("La cantidad debe ser mayor a cero.");

        (await woSvc.SavePreTripInspectionOrPartsInvoiceWave26Async(
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "REFACCIONES_FAC", "REF-OVER", 1, IsPartInvoiceAssociation: true, RequestedQuantity: 5m, AvailableStock: 3m)))
            .Error.Should().Be("La cantidad debe ser menor o igual a la existencia.");

        (await woSvc.SavePreTripInspectionOrPartsInvoiceWave26Async(
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "REFACCIONES_FAC", "REF-OK", 1, IsPartInvoiceAssociation: true, RequestedQuantity: 2m, AvailableStock: 3m)))
            .IsSuccess.Should().BeTrue();

        var setSvc = new DriverSettlementPayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<AuthorizeDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<RevokeDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<CancelDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<AddSettlementBonusDto>>(),
            Mock.Of<IValidator<AddSettlementExpenseDto>>(),
            Mock.Of<IValidator<AuditSettlementDocumentDto>>(),
            Mock.Of<IValidator<GenerateBankBatchDto>>());

        (await setSvc.SaveSettlementOrFuelBonusWave26Async(
            new DriverSettlementFuelBonusTripWave26Request(CompanyOne, "LIQUIDACION", "LIQ-0", SelectedTripCount: 0)))
            .Error.Should().Be("Seleccione un viaje pendiente de pago");

        (await setSvc.SaveSettlementOrFuelBonusWave26Async(
            new DriverSettlementFuelBonusTripWave26Request(CompanyOne, "LIQUIDACION", "LIQ-EXP", SelectedTripCount: 1, IsPaymentPeriodExpired: true)))
            .Error.Should().Be("El periodo de Pago Expiro.");

        var setOk = await setSvc.SaveSettlementOrFuelBonusWave26Async(
            new DriverSettlementFuelBonusTripWave26Request(CompanyOne, "LIQUIDACION", "LIQ-OK", SelectedTripCount: 2, IsPaymentPeriodExpired: false, TotalAmount: 4200m));
        setOk.IsSuccess.Should().BeTrue();
        setOk.Value!.Message.Should().Be("Liquidación Generada Correctamente");

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

        (await paySvc.SavePtuOvertimeHomeOfficeOrAmarradoresWave26Async(
            new PayrollPtuOvertimeHomeOfficeWave26Request(CompanyOne, "PTU_TIMBRADO", "PTU-0", IsCancelAction: true, SelectedSettlementCount: 0)))
            .Error.Should().Be("Seleccione al menos una liquidación para cancelar");

        var cancelOk = await paySvc.SavePtuOvertimeHomeOfficeOrAmarradoresWave26Async(
            new PayrollPtuOvertimeHomeOfficeWave26Request(CompanyOne, "PTU_TIMBRADO", "PTU-OK", IsCancelAction: true, SelectedSettlementCount: 1));
        cancelOk.IsSuccess.Should().BeTrue();
        cancelOk.Value!.Message.Should().Be("Proceso de Cancelación Completado");

        new WorkshopPreTripInspectionPartsWave26RequestValidator()
            .Validate(new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "REF", "F1", 1, IsPartInvoiceAssociation: true, RequestedQuantity: 5m, AvailableStock: 2m))
            .IsValid.Should().BeFalse();
    }
}
