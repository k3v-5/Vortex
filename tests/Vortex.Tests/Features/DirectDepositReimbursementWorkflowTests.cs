using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class DirectDepositReimbursementWorkflowTests : DirectDepositReimbursementTestBase
{
    [Fact]
    public async Task Service_CreateAndReviewRouteExpenseReimbursement_ShouldSucceed()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createDto = new CreateRouteExpenseReimbursementDto(
            OperatorId: 701,
            OperatorName: "Guillermo Treviño Chofer",
            OperatorRfc: "TREG750404AAA",
            TripAssignmentId: 8812,
            WaybillFolio: "CP-2026-8812",
            UnitCode: "TR-305",
            ExpenseDateUtc: DateTime.UtcNow.AddDays(-1),
            ReimbursementCategory: "REPARACION_MENOR",
            Description: "Cambio de manguera de frenos y conexión rápida",
            ClaimedAmount: 1850.00m,
            HasFiscalInvoice: true,
            InvoiceFolioOrReceiptNumber: "FAC-MEC-9912",
            FiscalUuid: "4A5B6C7D-8E9F-0123-4567-89ABCDEF0123",
            SupplierName: "Refaccionaria Diesel Saltillo",
            SupplierRfc: "RDS950101XYZ"
        );

        var result = await service.CreateRouteExpenseReimbursementAsync(createDto, companyId: 2, createdBy: "Guillermo Treviño");
        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("REB-");
        result.Value.Status.Should().Be("SOLICITADO");

        var reviewResult = await service.ReviewRouteExpenseReimbursementAsync(
            new ReviewRouteExpenseReimbursementDto(result.Value.Id, true, 1850.00m, "Comprobante verificado ante SAT"),
            companyId: 2,
            reviewedBy: "ExpenseAuditor"
        );
        reviewResult.IsSuccess.Should().BeTrue();
        reviewResult.Value.Status.Should().Be("APROBADO");
        reviewResult.Value.ApprovedAmount.Should().Be(1850.00m);
        reviewResult.Value.ApprovedBy.Should().Be("ExpenseAuditor");
    }

    [Fact]
    public async Task Service_PurgeUnfundedExpenses_ShouldSoftDeleteExpenses()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var r1 = new RouteExpenseReimbursement
        {
            CompanyId = 1,
            Folio = "REB-UNF-001",
            OperatorId = 801,
            OperatorName = "Chofer Prueba 1",
            ClaimedAmount = 500m,
            Description = "Comida en ruta",
            Status = "SOLICITADO",
            DirectDepositRequestId = null,
            CreatedBy = "Driver1"
        };
        var r2 = new RouteExpenseReimbursement
        {
            CompanyId = 1,
            Folio = "REB-UNF-002",
            OperatorId = 802,
            OperatorName = "Chofer Prueba 2",
            ClaimedAmount = 750m,
            Description = "Estacionamiento nocturno",
            Status = "SOLICITADO",
            DirectDepositRequestId = null,
            CreatedBy = "Driver2"
        };
        context.RouteExpenseReimbursements.AddRange(r1, r2);
        await context.SaveChangesAsync();

        var purgeResult = await service.DeleteUnfundedExpensesAsync(
            new List<int> { r1.Id, r2.Id },
            companyId: 1,
            user: "AuditSupervisor"
        );

        purgeResult.IsSuccess.Should().BeTrue();
        purgeResult.Value.Should().Be(2);

        var remaining = await context.RouteExpenseReimbursements.Where(r => !r.IsDeleted).ToListAsync();
        remaining.Should().BeEmpty();
    }

    [Fact]
    public async Task Service_AdditionalViaticoDeposit_ShouldRespectLimitsAndAuthorize()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var validDto = new CreateAdditionalViaticoDepositDto(
            TripAssignmentId: 99101,
            WaybillNumber: "CP-99101",
            OperatorId: 902,
            OperatorName: "Roberto Vargas",
            TractorUnitCode: "TR-401",
            ContingencyReason: "DESVIO_RUTA",
            Justification: "Cierre temporal de autopista por nevada",
            RequestedAmount: 4500.00m
        );

        var validResult = await service.CreateAdditionalViaticoDepositAsync(validDto, companyId: 1, createdBy: "TrafficCoord");
        validResult.IsSuccess.Should().BeTrue();
        validResult.Value.Status.Should().Be("PENDIENTE_AUTORIZACION");

        var authResult = await service.AuthorizeAdditionalViaticoDepositAsync(
            new AuthorizeAdditionalViaticoDepositDto(validResult.Value.Id, true, 4500.00m, "Autorizado desvío"),
            companyId: 1,
            authorizedBy: "OperationsDirector"
        );
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADO");
        authResult.Value.AuthorizedAmount.Should().Be(4500.00m);

        var invalidDto = new CreateAdditionalViaticoDepositDto(
            TripAssignmentId: 99102,
            WaybillNumber: "CP-99102",
            OperatorId: 903,
            OperatorName: "Luis Morales",
            TractorUnitCode: "TR-402",
            ContingencyReason: "FALLA_MECANICA",
            Justification: "Reparación mayor de motor",
            RequestedAmount: 15000.00m
        );

        var invalidResult = await service.CreateAdditionalViaticoDepositAsync(invalidDto, companyId: 1, createdBy: "TrafficCoord");
        invalidResult.IsSuccess.Should().BeFalse();
        invalidResult.Error.Should().Contain("supera el límite normativo");
    }

    [Fact]
    public async Task Service_PettyCashTreasuryDisbursement_ShouldRequireDualTokenInRLO()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var createDto = new CreatePettyCashTreasuryDisbursementDto(
            PettyCashBoxId: 1,
            PettyCashBoxName: "Caja Chica Patio Laredo",
            CustodianUserId: 401,
            CustodianName: "Custodio Patio",
            DisbursementAmount: 12000.00m,
            PaymentMethod: "LAYOUT_BANCARIO",
            BankId: 2,
            BankName: "Banorte",
            BankAccountNumber: "072180009911223344",
            BankLayoutFormat: "BANORTE_EMPRESARIAL"
        );

        var result = await service.CreatePettyCashTreasuryDisbursementAsync(createDto, companyId: 2, createdBy: "Custodian");
        result.IsSuccess.Should().BeTrue();
        var disburId = result.Value.Id;

        var failLayout = await service.GeneratePettyCashLayoutAsync(
            new GeneratePettyCashLayoutDto(disburId, "SEC-TOKEN-1", null),
            companyId: 2,
            generatedBy: "TreasurySpec"
        );
        failLayout.IsSuccess.Should().BeFalse();
        failLayout.Error.Should().Contain("doble token bancario");

        var okLayout = await service.GeneratePettyCashLayoutAsync(
            new GeneratePettyCashLayoutDto(disburId, "SEC-TOKEN-1", "DUAL-SIG-TOKEN-7788"),
            companyId: 2,
            generatedBy: "TreasurySpec"
        );
        okLayout.IsSuccess.Should().BeTrue();
        okLayout.Value.Status.Should().Be("LAYOUT_GENERADO");
        okLayout.Value.BankLayoutToken.Should().Be("SEC-TOKEN-1");
    }

    [Fact]
    public async Task Service_GetSummaryMetrics_ShouldAggregateAccurately()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        context.DirectDepositRequests.AddRange(
            new DirectDepositRequest { CompanyId = 1, Folio = "D1", Amount = 5000m, Status = "SOLICITADO", BeneficiaryName = "B1", Concept = "C1", SecurityHash = "H1", CreatedBy = "U1" },
            new DirectDepositRequest { CompanyId = 1, Folio = "D2", Amount = 8000m, Status = "DISPERSADO", BeneficiaryName = "B2", Concept = "C2", SecurityHash = "H2", CreatedBy = "U2" }
        );

        context.RouteExpenseReimbursements.Add(
            new RouteExpenseReimbursement { CompanyId = 1, Folio = "R1", OperatorName = "O1", ClaimedAmount = 2500m, Status = "SOLICITADO", Description = "Desc1", CreatedBy = "U1" }
        );

        context.AdditionalViaticoDeposits.Add(
            new AdditionalViaticoDeposit { CompanyId = 1, Folio = "V1", WaybillNumber = "W1", OperatorName = "O1", TractorUnitCode = "T1", ContingencyReason = "C1", Justification = "J1", RequestedAmount = 3000m, Status = "PENDIENTE_AUTORIZACION", CreatedBy = "U1" }
        );

        context.PettyCashTreasuryDisbursements.Add(
            new PettyCashTreasuryDisbursement { CompanyId = 1, Folio = "C1", PettyCashBoxName = "Box1", CustodianName = "Cust1", DisbursementAmount = 10000m, BankName = "B1", BankAccountNumber = "A1", BankLayoutFormat = "F1", Status = "SOLICITADO", CreatedBy = "U1" }
        );

        await context.SaveChangesAsync();

        var metricsResult = await service.GetSummaryMetricsAsync(companyId: 1);
        metricsResult.IsSuccess.Should().BeTrue();
        var m = metricsResult.Value;

        m.TotalDirectDepositsCount.Should().Be(2);
        m.TotalDirectDepositsAmount.Should().Be(13000m);
        m.PendingDirectDepositsCount.Should().Be(1);
        m.PendingDirectDepositsAmount.Should().Be(5000m);

        m.TotalReimbursementsCount.Should().Be(1);
        m.TotalReimbursementsAmount.Should().Be(2500m);
        m.PendingReimbursementsCount.Should().Be(1);

        m.AdditionalViaticosCount.Should().Be(1);
        m.AdditionalViaticosAmount.Should().Be(3000m);

        m.PettyCashDisbursementsCount.Should().Be(1);
        m.PettyCashDisbursementsAmount.Should().Be(10000m);
    }
}
