using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class TravelExpenseWorkflowTests
{
    [Fact]
    public async Task RegisterExpenseVoucher_ValidDeductibleCfdi_CalculatesTaxesAndTotals()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 105,
            EmployeeNumber: "OP-505",
            EmployeeFullName: "David Salgado",
            VehicleUnitCode: "TR-401",
            TrailerNumber: "REM-401",
            TripAssignmentFolio: "ASIG-1003",
            OriginCity: "Monterrey",
            DestinationCity: "Matehuala",
            EstimatedTripDays: 2,
            RequestedAmount: 6000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            Purpose: "Entrega producto terminado",
            Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 6000.00m,
            FirstAuthorizer: "supervisor",
            SecondAuthorizer: null,
            Notes: ""
        ));

        await service.DisburseAdvanceAsync(createResult.Value.Id, new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.SpeiTransfer,
            BankKey: "Santander",
            BankAccountNumber: "123456789012345678",
            DisbursedAmount: 6000.00m,
            TransactionReference: "TX-9988",
            DisbursedBy: "tesorero",
            Notes: ""
        ));

        var voucherRequest = new RegisterTravelExpenseVoucherRequest(
            ExpenseConceptCode: "COMB-01",
            ExpenseConceptName: "Diésel Carretero Gasolinera Matehuala",
            Category: TravelExpenseCategory.Combustible,
            DocumentType: ExpenseDocumentType.CfdiFactura,
            DocumentFolio: "A-58291",
            VendorRfc: "GAS990101XYZ",
            VendorName: "Gasolinera Matehuala SA de CV",
            ExpenseDateUtc: DateTime.UtcNow,
            SubtotalAmount: 2500.00m,
            TaxAmount: 400.00m,
            TotalAmount: 2900.00m,
            IsDeductible: true,
            NonDeductibleReason: null,
            FiscalUuid: "12345678-1234-1234-1234-123456789012",
            Notes: "Carga de 125 litros",
            Taxes: new List<VoucherTaxDetailDto>
            {
                new("IVA_16", 0.16m, 2500.00m, 400.00m)
            }
        );

        var voucherResult = await service.CreateExpenseVoucherAsync(createResult.Value.Id, voucherRequest);

        voucherResult.IsSuccess.Should().BeTrue();
        voucherResult.Value.TotalAmount.Should().Be(2900.00m);
        voucherResult.Value.IsDeductible.Should().BeTrue();
        voucherResult.Value.Taxes.Should().HaveCount(1);

        var advance = await service.GetAdvanceByIdAsync(createResult.Value.Id);
        advance.Value.TotalVoucherExpenses.Should().Be(2900.00m);
        advance.Value.TotalDeductibleAmount.Should().Be(2900.00m);
        advance.Value.TotalNonDeductibleAmount.Should().Be(0m);
        advance.Value.BalanceDifference.Should().Be(3100.00m);
        advance.Value.Status.Should().Be(TravelExpenseStatus.EnComprobacion);
    }

    [Fact]
    public async Task RegisterExpenseVoucher_InvalidRfcOrUuid_FailsValidation()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 106,
            EmployeeNumber: "OP-506",
            EmployeeFullName: "Francisco Ríos",
            VehicleUnitCode: "TR-402",
            TrailerNumber: "REM-402",
            TripAssignmentFolio: "ASIG-1004",
            OriginCity: "Mty",
            DestinationCity: "Saltillo",
            EstimatedTripDays: 1,
            RequestedAmount: 2000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(2),
            Purpose: "Ruta exprés",
            Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 2000m, FirstAuthorizer: "supervisor", SecondAuthorizer: null, Notes: ""
        ));
        await service.DisburseAdvanceAsync(createResult.Value.Id, new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.EfectivoCajaChica, BankKey: "", BankAccountNumber: "",
            DisbursedAmount: 2000m, TransactionReference: "C-1", DisbursedBy: "cajero", Notes: ""
        ));

        var invalidVoucher = new RegisterTravelExpenseVoucherRequest(
            ExpenseConceptCode: "ALIM-01",
            ExpenseConceptName: "Restaurante La Parada",
            Category: TravelExpenseCategory.AlimentosHospedaje,
            DocumentType: ExpenseDocumentType.CfdiFactura,
            DocumentFolio: "FAC-10",
            VendorRfc: "RFC_INVALIDO_123",
            VendorName: "Restaurante",
            ExpenseDateUtc: DateTime.UtcNow,
            SubtotalAmount: 400m,
            TaxAmount: 64m,
            TotalAmount: 464m,
            IsDeductible: true,
            NonDeductibleReason: null,
            FiscalUuid: "uuid-corto",
            Notes: null,
            Taxes: null
        );

        var result = await service.CreateExpenseVoucherAsync(createResult.Value.Id, invalidVoucher);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Match(e => e.Contains("RFC") || e.Contains("UUID"));
    }

    [Fact]
    public async Task RegisterExpenseVoucher_ExceedsNonDeductibleCapE2_FailsStrictCap()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 2);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 203,
            EmployeeNumber: "OP-B1-003",
            EmployeeFullName: "Guillermo Lozano",
            VehicleUnitCode: "T-FAST-03",
            TrailerNumber: "REM-003",
            TripAssignmentFolio: "ASIG-XB-504",
            OriginCity: "Monterrey",
            DestinationCity: "Laredo",
            EstimatedTripDays: 3,
            RequestedAmount: 10000.00m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1),
            EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(4),
            Purpose: "Cruce transfer",
            Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 10000m, FirstAuthorizer: "gerente", SecondAuthorizer: "director", Notes: ""
        ));
        await service.DisburseAdvanceAsync(createResult.Value.Id, new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.SpeiTransfer, BankKey: "BBVA", BankAccountNumber: "012345678901234567",
            DisbursedAmount: 10000m, TransactionReference: "SPEI-01", DisbursedBy: "tesorero", Notes: ""
        ));

        var voucherRequest = new RegisterTravelExpenseVoucherRequest(
            ExpenseConceptCode: "MANI-01",
            ExpenseConceptName: "Maniobra cargadores informales en frontera",
            Category: TravelExpenseCategory.ManiobrasCarga,
            DocumentType: ExpenseDocumentType.ReciboSinComprobante,
            DocumentFolio: "REC-01",
            VendorRfc: "",
            VendorName: "Maniobristas Andén",
            ExpenseDateUtc: DateTime.UtcNow,
            SubtotalAmount: 800.00m,
            TaxAmount: 0m,
            TotalAmount: 800.00m,
            IsDeductible: false,
            NonDeductibleReason: "Comprobante simplificado sin RFC emisor",
            FiscalUuid: null,
            Notes: "",
            Taxes: null
        );

        var result = await service.CreateExpenseVoucherAsync(createResult.Value.Id, voucherRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("NON_DEDUCTIBLE_CAP_EXCEEDED");
    }

    [Fact]
    public async Task ReviewOperationalVoucher_ApprovesSuccessfully()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 107, EmployeeNumber: "OP-507", EmployeeFullName: "Héctor Valdés",
            VehicleUnitCode: "TR-501", TrailerNumber: "REM-501", TripAssignmentFolio: "ASIG-1005",
            OriginCity: "Mty", DestinationCity: "Saltillo", EstimatedTripDays: 2, RequestedAmount: 4000m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1), EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            Purpose: "Ruta", Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 4000m, FirstAuthorizer: "jefe", SecondAuthorizer: null, Notes: ""
        ));
        await service.DisburseAdvanceAsync(createResult.Value.Id, new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.SpeiTransfer, BankKey: "BBVA", BankAccountNumber: "1234",
            DisbursedAmount: 4000m, TransactionReference: "T-1", DisbursedBy: "tesorero", Notes: ""
        ));

        var voucher = await service.CreateExpenseVoucherAsync(createResult.Value.Id, new RegisterTravelExpenseVoucherRequest(
            ExpenseConceptCode: "HOSP-01", ExpenseConceptName: "Hotel Parador", Category: TravelExpenseCategory.AlimentosHospedaje,
            DocumentType: ExpenseDocumentType.CfdiFactura, DocumentFolio: "H-102", VendorRfc: "HOT010101AAA", VendorName: "Hotel",
            ExpenseDateUtc: DateTime.UtcNow, SubtotalAmount: 1000m, TaxAmount: 160m, TotalAmount: 1160m,
            IsDeductible: true, NonDeductibleReason: null, FiscalUuid: "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee", Notes: "", Taxes: null
        ));

        voucher.IsSuccess.Should().BeTrue();
        voucher.Value.OperationalVerificationStatus.Should().Be(VerificationStatus.Pendiente);

        var reviewResult = await service.ReviewOperationalVoucherAsync(voucher.Value.Id, new VerifyVoucherOperationalRequest(
            Approved: true,
            VerifiedBy: "jefe.trafico",
            RejectionReason: null
        ));

        reviewResult.IsSuccess.Should().BeTrue();
        reviewResult.Value.OperationalVerificationStatus.Should().Be(VerificationStatus.Aprobado);
        reviewResult.Value.OperationalVerifiedBy.Should().Be("jefe.trafico");
    }

    [Fact]
    public async Task ReviewAccountingVoucher_ChangesDeductibility_RecalculatesAdvanceTotals()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 108, EmployeeNumber: "OP-508", EmployeeFullName: "Ignacio Soto",
            VehicleUnitCode: "TR-502", TrailerNumber: "REM-502", TripAssignmentFolio: "ASIG-1006",
            OriginCity: "Mty", DestinationCity: "Reynosa", EstimatedTripDays: 2, RequestedAmount: 5000m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1), EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            Purpose: "Ruta frontera", Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 5000m, FirstAuthorizer: "jefe", SecondAuthorizer: null, Notes: ""
        ));
        await service.DisburseAdvanceAsync(createResult.Value.Id, new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.SpeiTransfer, BankKey: "BBVA", BankAccountNumber: "1234",
            DisbursedAmount: 5000m, TransactionReference: "T-2", DisbursedBy: "tesorero", Notes: ""
        ));

        var voucher = await service.CreateExpenseVoucherAsync(createResult.Value.Id, new RegisterTravelExpenseVoucherRequest(
            ExpenseConceptCode: "OTR-01", ExpenseConceptName: "Báscula y pesaje", Category: TravelExpenseCategory.Otros,
            DocumentType: ExpenseDocumentType.TicketFiscal, DocumentFolio: "T-99", VendorRfc: "", VendorName: "Báscula",
            ExpenseDateUtc: DateTime.UtcNow, SubtotalAmount: 300m, TaxAmount: 0m, TotalAmount: 300m,
            IsDeductible: false, NonDeductibleReason: "Ticket de báscula", FiscalUuid: null, Notes: "", Taxes: null
        ));

        var advBefore = await service.GetAdvanceByIdAsync(createResult.Value.Id);
        advBefore.Value.TotalNonDeductibleAmount.Should().Be(300m);
        advBefore.Value.TotalDeductibleAmount.Should().Be(0m);

        var accountingReview = await service.ReviewAccountingVoucherAsync(voucher.Value.Id, new VerifyVoucherAccountingRequest(
            Approved: true,
            VerifiedBy: "contador.general",
            IsDeductibleSat: true,
            NonDeductibleReason: null
        ));

        accountingReview.IsSuccess.Should().BeTrue();
        accountingReview.Value.AccountingVerificationStatus.Should().Be(VerificationStatus.Aprobado);
        accountingReview.Value.IsDeductible.Should().BeTrue();

        var advAfter = await service.GetAdvanceByIdAsync(createResult.Value.Id);
        advAfter.Value.TotalDeductibleAmount.Should().Be(300m);
        advAfter.Value.TotalNonDeductibleAmount.Should().Be(0m);
    }

    [Fact]
    public async Task LiquidateAdvance_ValidRequest_CalculatesFinalBalanceDifference()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 1);

        var createResult = await service.CreateAdvanceAsync(new CreateTravelExpenseAdvanceRequest(
            EmployeeId: 109, EmployeeNumber: "OP-509", EmployeeFullName: "Javier Lara",
            VehicleUnitCode: "TR-503", TrailerNumber: "REM-503", TripAssignmentFolio: "ASIG-1007",
            OriginCity: "Mty", DestinationCity: "Nuevo Laredo", EstimatedTripDays: 2, RequestedAmount: 4000m,
            DepartureDateUtc: DateTime.UtcNow.AddDays(1), EstimatedReturnDateUtc: DateTime.UtcNow.AddDays(3),
            Purpose: "Ruta", Notes: ""
        ));

        await service.AuthorizeAdvanceAsync(createResult.Value.Id, new AuthorizeTravelExpenseAdvanceRequest(
            AuthorizedAmount: 4000m, FirstAuthorizer: "jefe", SecondAuthorizer: null, Notes: ""
        ));
        await service.DisburseAdvanceAsync(createResult.Value.Id, new CreateTravelExpenseDisbursementRequest(
            PaymentMethod: DisbursementMethod.SpeiTransfer, BankKey: "BBVA", BankAccountNumber: "1234",
            DisbursedAmount: 4000m, TransactionReference: "T-3", DisbursedBy: "tesorero", Notes: ""
        ));

        await service.CreateExpenseVoucherAsync(createResult.Value.Id, new RegisterTravelExpenseVoucherRequest(
            ExpenseConceptCode: "COMB-01", ExpenseConceptName: "Diésel", Category: TravelExpenseCategory.Combustible,
            DocumentType: ExpenseDocumentType.CfdiFactura, DocumentFolio: "D-1", VendorRfc: "GAS010101AAA", VendorName: "Gas",
            ExpenseDateUtc: DateTime.UtcNow, SubtotalAmount: 3000m, TaxAmount: 480m, TotalAmount: 3480m,
            IsDeductible: true, NonDeductibleReason: null, FiscalUuid: "11111111-2222-3333-4444-555555555555", Notes: "", Taxes: null
        ));

        var liquidateReq = new LiquidateTravelExpenseAdvanceRequest(
            ActualReturnDateUtc: DateTime.UtcNow,
            LiquidatedBy: "auditor.liquidaciones",
            Notes: "Operador devuelve $520.00 sobrantes en efectivo a tesorería"
        );

        var liquidateResult = await service.LiquidateAdvanceAsync(createResult.Value.Id, liquidateReq);

        liquidateResult.IsSuccess.Should().BeTrue();
        liquidateResult.Value.Status.Should().Be(TravelExpenseStatus.Liquidado);
        liquidateResult.Value.DisbursedAmount.Should().Be(4000m);
        liquidateResult.Value.TotalVoucherExpenses.Should().Be(3480m);
        liquidateResult.Value.BalanceDifference.Should().Be(520m);
    }

    [Fact]
    public async Task GetDashboardSummary_ReturnsExpectedMetricsAndTenantPolicyData()
    {
        var (_, service, _) = TravelExpenseTests.CreateTestEnvironment(companyId: 2);

        var summaryResult = await service.GetDashboardSummaryAsync();

        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.Should().NotBeNull();
        summaryResult.Value.ActivePolicyName.Should().Contain("E2");
        summaryResult.Value.DailyPerDiemCap.Should().Be(1400.00m);
        summaryResult.Value.MaxNonDeductiblePercentage.Should().Be(0.05m);
    }
}
