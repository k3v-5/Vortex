using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class ExtraordinaryExpenseTests
{
    private (VortexDbContext dbContext, ExtraordinaryExpenseService service) CreateContextAndService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var dbContext = new VortexDbContext(options);

        var serviceProviderMock = new Microsoft.Extensions.DependencyInjection.ServiceCollection()
            .AddTransient<DefaultExtraordinaryExpensePolicy>()
            .AddTransient<StrictProfileExtraordinaryExpensePolicy>()
            .BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProviderMock, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        var service = new ExtraordinaryExpenseService(dbContext, policyProvider, NullLogger<ExtraordinaryExpenseService>.Instance);

        return (dbContext, service);
    }

    [Fact]
    public async Task CreateExpense_WhenWithinAutoApprovalLimit_InCompany1_ShouldBeAutoAuthorized()
    {
        var (context, service) = CreateContextAndService(nameof(CreateExpense_WhenWithinAutoApprovalLimit_InCompany1_ShouldBeAutoAuthorized));

        var dto = new CreateExtraordinaryExpenseDto(
            CompanyId: 1,
            ConceptId: 1,
            ConceptName: "Bascula",
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            TractorUnitCode: "TR-101",
            TripFolio: "VIAJE-2026-0001",
            Amount: 220.00m,
            ExpenseDateUtc: DateTime.UtcNow,
            Notes: "Pesaje en báscula federal"
        );

        var result = await service.CreateExpenseAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(ExtraordinaryExpenseStatus.Autorizado);
        result.Value.AuthorizedBy.Should().Be("SISTEMA_AUTO_APROBACION");
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateExpense_InCompany2_ShouldAlwaysRequireManualSupervisorApproval()
    {
        var (context, service) = CreateContextAndService(nameof(CreateExpense_InCompany2_ShouldAlwaysRequireManualSupervisorApproval));

        var dto = new CreateExtraordinaryExpenseDto(
            CompanyId: 2,
            ConceptId: 1,
            ConceptName: "Bascula",
            DriverEmployeeId: 20,
            DriverFullName: "Carlos Delgado",
            TractorUnitCode: "TR-202",
            TripFolio: "VIAJE-2026-0002",
            Amount: 220.00m,
            ExpenseDateUtc: DateTime.UtcNow,
            Notes: "Pesaje báscula frontera"
        );

        var result = await service.CreateExpenseAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(ExtraordinaryExpenseStatus.PendienteAutorizar);
        result.Value.AuthorizedBy.Should().BeNull();
    }

    [Fact]
    public async Task AuthorizeExpense_Approved_ShouldUpdateStatusAndGenerateSignature()
    {
        var (context, service) = CreateContextAndService(nameof(AuthorizeExpense_Approved_ShouldUpdateStatusAndGenerateSignature));

        var createDto = new CreateExtraordinaryExpenseDto(
            CompanyId: 1,
            ConceptId: 5,
            ConceptName: "Maniobras",
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            TractorUnitCode: "TR-101",
            TripFolio: "VIAJE-2026-0001",
            Amount: 2500.00m,
            ExpenseDateUtc: DateTime.UtcNow,
            Notes: "Descarga pesada con cuadrilla"
        );

        var created = await service.CreateExpenseAsync(createDto);
        created.Value.Status.Should().Be(ExtraordinaryExpenseStatus.PendienteAutorizar);

        var authDto = new AuthorizeExtraordinaryExpenseDto(
            ExpenseId: created.Value.Id,
            AuthorizerUser: "supervisor_ops",
            Notes: "Autorizado conforme a bitácora de ruta",
            Approved: true
        );

        var authorized = await service.AuthorizeExpenseAsync(authDto);

        authorized.IsSuccess.Should().BeTrue();
        authorized.Value.Status.Should().Be(ExtraordinaryExpenseStatus.Autorizado);
        authorized.Value.AuthorizedBy.Should().Be("supervisor_ops");
        authorized.Value.AuthorizedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task AuthorizeExpense_Rejected_ShouldUpdateStatusToRejectedWithReason()
    {
        var (context, service) = CreateContextAndService(nameof(AuthorizeExpense_Rejected_ShouldUpdateStatusToRejectedWithReason));

        var createDto = new CreateExtraordinaryExpenseDto(
            CompanyId: 1,
            ConceptId: 5,
            ConceptName: "Maniobras",
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            TractorUnitCode: "TR-101",
            TripFolio: "VIAJE-2026-0001",
            Amount: 4500.00m,
            ExpenseDateUtc: DateTime.UtcNow,
            Notes: "Costo excesivo no reportado a tiempo"
        );

        var created = await service.CreateExpenseAsync(createDto);

        var authDto = new AuthorizeExtraordinaryExpenseDto(
            ExpenseId: created.Value.Id,
            AuthorizerUser: "gerente_trafico",
            Notes: "Monto no autorizado por exceder presupuesto sin aviso previo.",
            Approved: false
        );

        var result = await service.AuthorizeExpenseAsync(authDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(ExtraordinaryExpenseStatus.Rechazado);
        result.Value.RejectionReason.Should().Contain("Monto no autorizado");
    }

    [Fact]
    public async Task BatchAuthorizeExpenses_ShouldAuthorizeAllSelected()
    {
        var (context, service) = CreateContextAndService(nameof(BatchAuthorizeExpenses_ShouldAuthorizeAllSelected));

        var dto1 = new CreateExtraordinaryExpenseDto(1, 2, "Pension", 10, "Juan Pérez", "TR-101", "V-1", 2500m, DateTime.UtcNow, "P1");
        var dto2 = new CreateExtraordinaryExpenseDto(1, 2, "Pension", 10, "Juan Pérez", "TR-101", "V-2", 2500m, DateTime.UtcNow, "P2");

        var exp1 = await service.CreateExpenseAsync(dto1);
        var exp2 = await service.CreateExpenseAsync(dto2);

        var batchDto = new BatchAuthorizeExpensesDto(
            ExpenseIds: new List<int> { exp1.Value.Id, exp2.Value.Id },
            AuthorizerUser: "jefe_trafico",
            Notes: "Lote autorizado de pensiones"
        );

        var batchResult = await service.ProcessAuthorizeExpensesAsync(batchDto);

        batchResult.IsSuccess.Should().BeTrue();
        batchResult.Value.Should().Be(2);

        var list = await service.GetExpensesAsync(1, ExtraordinaryExpenseStatus.Autorizado);
        list.Value.Count.Should().Be(2);
    }

    [Fact]
    public async Task DeleteExpense_WhenAlreadyInReceipt_ShouldFail()
    {
        var (context, service) = CreateContextAndService(nameof(DeleteExpense_WhenAlreadyInReceipt_ShouldFail));

        var dto = new CreateExtraordinaryExpenseDto(1, 1, "Bascula", 10, "Juan Pérez", "TR-101", "V-1", 200m, DateTime.UtcNow, "Ticket");
        var created = await service.CreateExpenseAsync(dto);

        var receiptDto = new GenerateExpenseReceiptDto(
            CompanyId: 1,
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            ExpenseIds: new List<int> { created.Value.Id },
            GeneratedByUser: "liquidador",
            Comments: "Recibo quincenal"
        );

        await service.GenerateExpenseReceiptAsync(receiptDto);

        var deleteResult = await service.DeleteExpenseAsync(created.Value.Id, "admin");
        deleteResult.IsSuccess.Should().BeFalse();
        deleteResult.Error.Should().Contain("recibo de liquidación");
    }

    [Fact]
    public async Task CreateManeuverVoucher_InCompany2_WithoutTripFolio_ShouldFailValidation()
    {
        var (context, service) = CreateContextAndService(nameof(CreateManeuverVoucher_InCompany2_WithoutTripFolio_ShouldFailValidation));

        var dto = new CreateManeuverVoucherDto(
            CompanyId: 2,
            VendorId: 105,
            VendorName: "Maniobras Rápidas S.A.",
            RelatedToTrip: false,
            TripAssignmentOrderId: null,
            TripFolio: "", 
            TractorUnitId: 2,
            TractorUnitCode: "TR-202",
            DriverEmployeeId: 20,
            DriverFullName: "Carlos Delgado",
            RequestingDriverId: null,
            RequestingDriverFullName: null,
            VoucherDateUtc: DateTime.UtcNow,
            Amount: 1800m,
            Comments: "Maniobra sin viaje"
        );

        var result = await service.CreateManeuverVoucherAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("es obligatorio vincular el vale de maniobra a un folio de viaje");
    }

    [Fact]
    public async Task CreateManeuverVoucher_Valid_ShouldGenerateFolioAndSignature()
    {
        var (context, service) = CreateContextAndService(nameof(CreateManeuverVoucher_Valid_ShouldGenerateFolioAndSignature));

        var dto = new CreateManeuverVoucherDto(
            CompanyId: 1,
            VendorId: 105,
            VendorName: "Maniobras y Cuadrillas S.A.",
            RelatedToTrip: true,
            TripAssignmentOrderId: 1,
            TripFolio: "VIAJE-2026-0001",
            TractorUnitId: 1,
            TractorUnitCode: "TR-101",
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            RequestingDriverId: null,
            RequestingDriverFullName: null,
            VoucherDateUtc: DateTime.UtcNow,
            Amount: 2200m,
            Comments: "Carga de tarimas",
            BaseLocationCode: "MTY"
        );

        var result = await service.CreateManeuverVoucherAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("VMN-");
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrEmpty();
        result.Value.Status.Should().Be(ExtraordinaryManeuverVoucherStatus.Emitido);
    }

    [Fact]
    public async Task ReconcileManeuverWithInvoice_WhenVarianceExceedsTolerance_ShouldFail()
    {
        var (context, service) = CreateContextAndService(nameof(ReconcileManeuverWithInvoice_WhenVarianceExceedsTolerance_ShouldFail));

        var voucherDto = new CreateManeuverVoucherDto(
            CompanyId: 1,
            VendorId: 105,
            VendorName: "Maniobras y Cuadrillas S.A.",
            RelatedToTrip: true,
            TripAssignmentOrderId: 1,
            TripFolio: "VIAJE-2026-0001",
            TractorUnitId: 1,
            TractorUnitCode: "TR-101",
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            RequestingDriverId: null,
            RequestingDriverFullName: null,
            VoucherDateUtc: DateTime.UtcNow,
            Amount: 1000m,
            Comments: "Tarifa pactada $1000"
        );

        var voucher = await service.CreateManeuverVoucherAsync(voucherDto);

        var recDto = new CreateManeuverReconciliationDto(
            CompanyId: 1,
            VendorInvoiceId: 9901,
            InvoiceFolio: "FAC-9901",
            InvoiceFiscalUuid: "UUID-TEST",
            VendorId: 105,
            VendorName: "Maniobras y Cuadrillas S.A.",
            ManeuverVoucherId: voucher.Value.Id,
            ManeuverVoucherFolio: voucher.Value.Folio,
            InvoiceTotalAmount: 1500m, 
            VoucherAmount: 1000m,
            ReconciledAmount: 1000m,
            ReconciledByUser: "auditor_cxp",
            Notes: "Diferencia de precio no autorizada"
        );

        var result = await service.ReconcileManeuverWithInvoiceAsync(recDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede la tolerancia permitida");
    }

    [Fact]
    public async Task GenerateExpenseReceipt_ShouldCalculatePerceptionsAndDeductionsCorrectly()
    {
        var (context, service) = CreateContextAndService(nameof(GenerateExpenseReceipt_ShouldCalculatePerceptionsAndDeductionsCorrectly));

        var exp1 = await service.CreateExpenseAsync(new CreateExtraordinaryExpenseDto(1, 1, "Bascula", 10, "Juan Pérez", "TR-101", "V-1", 300m, DateTime.UtcNow, "Ticket", 1));
        var exp2 = await service.CreateExpenseAsync(new CreateExtraordinaryExpenseDto(1, 2, "Pension", 10, "Juan Pérez", "TR-101", "V-1", 500m, DateTime.UtcNow, "Pensión", 1));
        var exp3 = await service.CreateExpenseAsync(new CreateExtraordinaryExpenseDto(1, 3, "Descuento", 10, "Juan Pérez", "TR-101", "V-1", 150m, DateTime.UtcNow, "Deducción daño menor", -1));

        var receiptDto = new GenerateExpenseReceiptDto(
            CompanyId: 1,
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez",
            ExpenseIds: new List<int> { exp1.Value.Id, exp2.Value.Id, exp3.Value.Id },
            GeneratedByUser: "liquidador",
            Comments: "Liquidación quincenal conforme"
        );

        var result = await service.GenerateExpenseReceiptAsync(receiptDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalExpensesPerception.Should().Be(800m);
        result.Value.TotalDeductions.Should().Be(150m);
        result.Value.NetSettlementAmount.Should().Be(650m);
        result.Value.ReceiptFolio.Should().StartWith("REC-GEX-");
        result.Value.ReceiptHashSha256.Should().NotBeNullOrEmpty();
    }
}
