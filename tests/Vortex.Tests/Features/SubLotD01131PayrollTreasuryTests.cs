// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01131PayrollTreasuryTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01131PayrollTreasuryTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "SubLotD01131PT_" + Guid.NewGuid().ToString())
            .Options;
        var context = new VortexDbContext(options);

        context.Companies.Add(new Company(1, "Vortex Logistics Uno SA", "Vortex Uno", "VLU010101AAA", "VL1"));
        context.Companies.Add(new Company(2, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
        context.SaveChanges();

        return context;
    }

    private static (PayrollService Service, VortexDbContext Context) CreatePayrollService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);

        var v1 = new Mock<IValidator<CreatePayrollEnginePeriodRequest>>();
        var v2 = new Mock<IValidator<AuthorizePayrollEnginePeriodRequest>>();
        var v3 = new Mock<IValidator<CalculatePayrollEngineReceiptRequest>>();
        var v4 = new Mock<IValidator<CreatePayrollEnginePerceptionRequest>>();
        var v5 = new Mock<IValidator<CreatePayrollEngineDeductionRequest>>();
        var v6 = new Mock<IValidator<PayrollEngineGrossNetSimulationRequest>>();

        var service = new PayrollService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object,
            v5.Object,
            v6.Object);

        return (service, context);
    }

    private static (TreasuryService Service, VortexDbContext Context) CreateTreasuryService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var pacService = new Mock<IPacTimbradoService>();
        var logger = new Mock<ILogger<TreasuryService>>();

        var v1 = new Mock<IValidator<CreateBankAccountRequest>>();
        var v2 = new Mock<IValidator<CreateBankMovementRequest>>();
        var v3 = new Mock<IValidator<ReconcileBankMovementRequest>>();
        var v4 = new Mock<IValidator<CreatePaymentComplementRequest>>();

        var service = new TreasuryService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            pacService.Object,
            logger.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    [Fact]
    public async Task L668_ProfitSharing_AuthorizeAndCancel_FollowsLegacyRules()
    {
        var (service, context) = CreatePayrollService();

        var record1 = new ProfitSharingAuthorizationRecord
        {
            CompanyId = 1,
            PeriodId = 2026,
            EmployeeNumber = "EMP-001",
            EmployeeName = "JUAN PEREZ",
            TaxableProfitAmount = 12000.0000m,
            ExemptProfitAmount = 3000.0000m,
            WithholdingTaxAmount = 1800.0000m,
            NetProfitSharingAmount = 13200.0000m,
            TotalWorkedDays = 365.0000m,
            AccruedSalary = 240000.0000m,
            Status = "PENDIENTE",
            AuthorizationType = "DETALLE"
        };
        var record2 = new ProfitSharingAuthorizationRecord
        {
            CompanyId = 1,
            PeriodId = 2026,
            EmployeeNumber = "EMP-002",
            EmployeeName = "MARIA LOPEZ",
            TaxableProfitAmount = 15000.0000m,
            ExemptProfitAmount = 3000.0000m,
            WithholdingTaxAmount = 2250.0000m,
            NetProfitSharingAmount = 15750.0000m,
            TotalWorkedDays = 365.0000m,
            AccruedSalary = 300000.0000m,
            Status = "PENDIENTE",
            AuthorizationType = "DETALLE"
        };
        context.ProfitSharingAuthorizationRecords.AddRange(record1, record2);
        await context.SaveChangesAsync();

        // 1. Query receipts
        var searchRes = await service.GetProfitSharingReceiptsAsync(new ProfitSharingFilterRequestDto(1, PeriodId: 2026));
        searchRes.IsSuccess.Should().BeTrue();
        searchRes.Value.TotalCount.Should().Be(2);

        // 2. Query summary
        var summaryRes = await service.GetProfitSharingSummaryAsync(new ProfitSharingFilterRequestDto(1, PeriodId: 2026));
        summaryRes.IsSuccess.Should().BeTrue();
        summaryRes.Value.Should().HaveCount(1);
        summaryRes.Value[0].TotalNetProfitAmount.Should().Be(28950.0000m);

        // 3. Authorize
        var authReq = new AuthorizeProfitSharingRequestDto(1, 2026, "DETALLE", new List<int>(), "admin");
        var authRes = await service.AuthorizeProfitSharingAsync(authReq);
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Should().Be(2);

        var record1Db = await context.ProfitSharingAuthorizationRecords.FindAsync(record1.Id);
        record1Db!.Status.Should().Be("AUTORIZADO");
        record1Db.AuthorizedBy.Should().Be("admin");

        // 4. Cancel authorization
        var cancelReq = new CancelProfitSharingAuthorizationRequestDto(1, 2026, "DETALLE", new List<int>(), "supervisor");
        var cancelRes = await service.CancelProfitSharingAuthorizationAsync(cancelReq);
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Should().Be(2);

        var record2Db = await context.ProfitSharingAuthorizationRecords.FindAsync(record2.Id);
        record2Db!.Status.Should().Be("PENDIENTE");
        record2Db.CancelledBy.Should().Be("supervisor");
    }

    [Fact]
    public async Task L669_OperatorPerDiem_BatchAuthorize_Cancel_AndRevert_FollowsLegacyRules()
    {
        var (service, context) = CreateTreasuryService();

        var perDiem1 = new OperatorPerDiemTravelExpenseAuthorizationRecord
        {
            CompanyId = 1,
            VoucherFolio = 5001,
            AdditionalDepositRequestId = 101,
            EmployeeNumber = "OP-101",
            OperatorName = "CARLOS SANCHEZ",
            ExpenseConcept = "VIATICOS DE RUTA MONTERREY-NUEVO LAREDO",
            RequestedAmount = 3500.0000m,
            AuthorizedAmount = 0.0000m,
            Status = "REGISTRADA"
        };
        var perDiem2 = new OperatorPerDiemTravelExpenseAuthorizationRecord
        {
            CompanyId = 1,
            VoucherFolio = 5002,
            AdditionalDepositRequestId = 102,
            EmployeeNumber = "OP-102",
            OperatorName = "ROBERTO GOMEZ",
            ExpenseConcept = "CASETAS Y COMBUSTIBLE EXTRA",
            RequestedAmount = 2200.0000m,
            AuthorizedAmount = 0.0000m,
            Status = "REGISTRADA"
        };
        context.OperatorPerDiemTravelExpenseAuthorizationRecords.AddRange(perDiem1, perDiem2);
        await context.SaveChangesAsync();

        // 1. Search
        var listRes = await service.GetOperatorPerDiemsAsync(new OperatorPerDiemFilterRequestDto(1));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.TotalCount.Should().Be(2);

        // 2. Authorize batch
        var authReq = new AuthorizeOperatorPerDiemBatchRequestDto(
            1,
            new List<OperatorPerDiemBatchActionItemDto>
            {
                new(5001, 101, 3500.0000m),
                new(5002, 102, 2000.0000m)
            },
            "auditor_tesoreria",
            "USER_12"
        );
        var authRes = await service.AuthorizeOperatorPerDiemBatchAsync(authReq);
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Should().Be(2);

        var p2Db = await context.OperatorPerDiemTravelExpenseAuthorizationRecords.FindAsync(perDiem2.Id);
        p2Db!.Status.Should().Be("AUTORIZADA");
        p2Db.AuthorizedAmount.Should().Be(2000.0000m);

        // 3. Revert to registered
        var revertRes = await service.RevertOperatorPerDiemToRegisteredAsync(
            new RevertOperatorPerDiemToRegisteredRequestDto(1, 5001, 101, "admin"));
        revertRes.IsSuccess.Should().BeTrue();
        var p1Db = await context.OperatorPerDiemTravelExpenseAuthorizationRecords.FindAsync(perDiem1.Id);
        p1Db!.Status.Should().Be("REGISTRADA");

        // 4. Cancel
        var cancelReq = new CancelOperatorPerDiemBatchRequestDto(
            1,
            new List<OperatorPerDiemBatchCancelItemDto> { new(5002, 102) },
            "gerente_flota"
        );
        var cancelRes = await service.CancelOperatorPerDiemBatchAsync(cancelReq);
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Should().Be(1);
    }

    [Fact]
    public async Task L671_GeneralLedgerAuxiliary_SearchAndTotals_CalculatesBalanceAccurately()
    {
        var (service, context) = CreateTreasuryService();

        var row1 = new GeneralLedgerAuxiliaryInquiryRecord
        {
            CompanyId = 1,
            AccountNumber = "1101-001",
            AccountName = "CAJA GENERAL",
            VoucherDate = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc),
            VoucherNumber = "POL-001",
            VoucherType = "INGRESO",
            PolicyOrigin = "TESORERIA",
            Reference = "REF-101",
            Concept = "FONDO FIJO APERTURA",
            BeneficiaryName = "CAJERO PRINCIPAL",
            InitialBalance = 10000.0000m,
            DebitAmount = 5000.0000m,
            CreditAmount = 0.0000m,
            RunningBalance = 15000.0000m,
            ReportToken = "TOKEN-AUX-2026",
            HasDetail = true,
            PolicyStatus = "ACTIVA"
        };
        var row2 = new GeneralLedgerAuxiliaryInquiryRecord
        {
            CompanyId = 1,
            AccountNumber = "1101-001",
            AccountName = "CAJA GENERAL",
            VoucherDate = new DateTime(2026, 5, 2, 0, 0, 0, DateTimeKind.Utc),
            VoucherNumber = "POL-002",
            VoucherType = "EGRESO",
            PolicyOrigin = "TESORERIA",
            Reference = "REF-102",
            Concept = "PAGO GASTOS MENORES",
            BeneficiaryName = "PAPELERIA EL NORTE",
            InitialBalance = 15000.0000m,
            DebitAmount = 0.0000m,
            CreditAmount = 1200.0000m,
            RunningBalance = 13800.0000m,
            ReportToken = "TOKEN-AUX-2026",
            HasDetail = true,
            PolicyStatus = "ACTIVA"
        };
        context.GeneralLedgerAuxiliaryInquiryRecords.AddRange(row1, row2);
        await context.SaveChangesAsync();

        var filter = new GeneralLedgerAuxiliaryFilterRequestDto(
            1,
            AccountStart: "1101-000",
            AccountEnd: "1101-999",
            WithDetail: true
        );
        var searchRes = await service.GetGeneralLedgerAuxiliaryAsync(filter);
        searchRes.IsSuccess.Should().BeTrue();
        searchRes.Value.TotalCount.Should().Be(2);

        var totalsRes = await service.GetGeneralLedgerAuxiliaryTotalsAsync("TOKEN-AUX-2026");
        totalsRes.IsSuccess.Should().BeTrue();
        totalsRes.Value.TotalDebits.Should().Be(5000.0000m);
        totalsRes.Value.TotalCredits.Should().Be(1200.0000m);
        totalsRes.Value.NetBalance.Should().Be(3800.0000m);
    }
}
