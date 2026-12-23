using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01193LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01193_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(),
        Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(),
        Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static EmployeeSavingsService CreateSavingsService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateSavingsFundCycleDto>>(),
        Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
        Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(),
        Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
        Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(),
        Mock.Of<IValidator<CreateSavingsContributionDto>>(),
        Mock.Of<IValidator<RequestSavingsLoanDto>>(),
        Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
        Mock.Of<IValidator<DisburseSavingsLoanDto>>(),
        Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());

    [Fact]
    public async Task L1040_MailInboxReport_ShouldColorRowsMarkReadAndValidateAttachments()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var emailRead = new EmailOutboxDetailAttachmentRecord
        {
            CompanyId = CompanyOne,
            MailBoxId = 1,
            SenderEmail = "envio@vortex.mx",
            RecipientEmail = "cliente1@demo.mx",
            Subject = "Factura 100",
            Body = "Adjunto CFDI completo para revision",
            ReceivedDate = nowUtc.AddHours(-2),
            HasAttachments = true,
            IsRead = true,
            AttachmentFileName = "F100.pdf"
        };
        var emailNoAttach = new EmailOutboxDetailAttachmentRecord
        {
            CompanyId = CompanyOne,
            MailBoxId = 1,
            SenderEmail = "alerta@vortex.mx",
            RecipientEmail = "cliente2@demo.mx",
            Subject = "Sin adjunto",
            Body = "Falta PDF",
            ReceivedDate = nowUtc.AddHours(-3),
            HasAttachments = false,
            IsRead = false
        };
        var emailPendingAttach = new EmailOutboxDetailAttachmentRecord
        {
            CompanyId = CompanyOne,
            MailBoxId = 1,
            SenderEmail = "cfdi@vortex.mx",
            RecipientEmail = "cliente3@demo.mx",
            Subject = "Factura 200 pendiente",
            Body = "Por favor confirmar recepcion de factura y XML",
            ReceivedDate = nowUtc.AddHours(-1),
            HasAttachments = true,
            IsRead = false,
            AttachmentFileName = "F200.pdf",
            AttachmentFileType = "application/pdf",
            AttachmentFileSize = 10240,
            InvoiceId = 200
        };
        ctx.EmailOutboxDetailAttachmentRecords.AddRange(emailRead, emailNoAttach, emailPendingAttach);
        await ctx.SaveChangesAsync();

        var svc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance);

        var report = await svc.QueryMailInboxReportLegacyAsync(CompanyOne);
        report.IsSuccess.Should().BeTrue();
        report.Value!.UnreadCount.Should().Be(2);
        report.Value.WithAttachmentsCount.Should().Be(2);
        report.Value.Items.Should().Contain(i => i.EmailId == emailRead.Id && i.RowColorHex == "#A0D6A7");
        report.Value.Items.Should().Contain(i => i.EmailId == emailNoAttach.Id && i.RowColorHex == "#FFA4A4");
        report.Value.Items.Should().Contain(i => i.EmailId == emailPendingAttach.Id && i.RowColorHex == "#FFFFCC");

        var missingAttach = await svc.SendMailInboxAttachmentsLegacyAsync(CompanyOne, emailNoAttach.Id, "ops");
        missingAttach.IsSuccess.Should().BeFalse();
        missingAttach.ErrorCode.Should().Be("NO_ATTACHMENTS");

        var dispatch = await svc.SendMailInboxAttachmentsLegacyAsync(CompanyOne, emailPendingAttach.Id, "ops");
        dispatch.IsSuccess.Should().BeTrue();
        dispatch.Value!.MarkedAsRead.Should().BeTrue();
        dispatch.Value.AttachmentFileName.Should().Be("F200.pdf");

        var markRead = await svc.MarkMailInboxReportReadLegacyAsync(CompanyOne, emailNoAttach.Id, "ops");
        markRead.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L1041_And_L1042_TripLogsPendingRealEvents_ShouldFilterAndRecordRealTimestamps()
    {
        await using var ctx = CreateDbContext();
        var pendingBoth = new TripLogTrackingHistoryRecord
        {
            CompanyId = CompanyOne,
            BitacoraFolio = "BIT-193-01",
            AssignmentOrderId = 501,
            UnitNumber = "T-501",
            OperatorName = "OP SALIDA",
            CorridorName = "MTY-LAREDO",
            MovementType = "VACIO",
            IsCarrierOwned = true,
            IsLoading = true,
            Status = "PROGRAMADA"
        };
        var hasDepartureNoArrival = new TripLogTrackingHistoryRecord
        {
            CompanyId = CompanyOne,
            BitacoraFolio = "BIT-193-02",
            AssignmentOrderId = 502,
            UnitNumber = "T-502",
            OperatorName = "OP TRANSITO",
            CorridorName = "GDL-MANZANILLO",
            MovementType = "CARGADO",
            RealDepartureUtc = DateTime.UtcNow.AddHours(-4),
            Status = "EN_RUTA"
        };
        var settledLog = new TripLogTrackingHistoryRecord
        {
            CompanyId = CompanyOne,
            BitacoraFolio = "BIT-193-03",
            AssignmentOrderId = 503,
            UnitNumber = "T-503",
            OperatorName = "OP LIQUIDADO",
            IsSettled = true,
            Status = "CERRADA"
        };
        ctx.TripLogTrackingHistoryRecords.AddRange(pendingBoth, hasDepartureNoArrival, settledLog);
        await ctx.SaveChangesAsync();

        var svc = CreateFleetService(ctx);

        var sinLlegada = await svc.QueryTripLogsPendingRealEventLegacyAsync(CompanyOne, "LLEGADA", movementType: "VACIO", carrierOwnedOnly: true);
        sinLlegada.IsSuccess.Should().BeTrue();
        sinLlegada.Value!.Items.Should().ContainSingle(i => i.BitacoraFolio == "BIT-193-01");
        sinLlegada.Value.LoadingCount.Should().Be(1);

        var sinSalida = await svc.QueryTripLogsPendingRealEventLegacyAsync(CompanyOne, "SALIDA");
        sinSalida.IsSuccess.Should().BeTrue();
        sinSalida.Value!.Items.Should().NotContain(i => i.BitacoraFolio == "BIT-193-02");

        var settledBlock = await svc.RecordTripLogRealTimestampLegacyAsync(
            new RecordTripLogRealTimestampLegacyRequest(CompanyOne, settledLog.Id, "LLEGADA", DateTime.UtcNow, 12000m, "ops"));
        settledBlock.IsSuccess.Should().BeFalse();
        settledBlock.ErrorCode.Should().Be("BITACORA_LIQUIDATED");

        var okDep = await svc.RecordTripLogRealTimestampLegacyAsync(
            new RecordTripLogRealTimestampLegacyRequest(CompanyOne, pendingBoth.Id, "SALIDA", DateTime.UtcNow, 4500m, "ops"));
        okDep.IsSuccess.Should().BeTrue();
        okDep.Value!.RealDepartureUtc.Should().NotBeNull();

        var okArr = await svc.RecordTripLogRealTimestampLegacyAsync(
            new RecordTripLogRealTimestampLegacyRequest(CompanyOne, hasDepartureNoArrival.Id, "LLEGADA", DateTime.UtcNow, 5100m, "ops"));
        okArr.IsSuccess.Should().BeTrue();
        okArr.Value!.Status.Should().Be("COMPLETADA");
    }

    [Fact]
    public async Task L1043_And_L1044_SavingsContributionsAndLoansReports_ShouldFilterAndSum()
    {
        await using var ctx = CreateDbContext();
        var account = new EmployeeSavingsAccount
        {
            CompanyId = CompanyOne,
            AccountNumber = "AH-193-01",
            EmployeeId = 71,
            EmployeeFullName = "Carlos Ahorrador",
            EmployeeRfc = "AHO800101AAA",
            SavingsCycleId = 1,
            Status = "ACTIVO"
        };
        ctx.EmployeeSavingsAccounts.Add(account);
        await ctx.SaveChangesAsync();

        ctx.SavingsContributions.AddRange(
            new SavingsContribution
            {
                CompanyId = CompanyOne,
                ContributionFolio = "APO-193-1",
                SavingsAccountId = account.Id,
                EmployeeId = 71,
                ContributionAmount = 750m,
                ContributionDateUtc = DateTime.UtcNow,
                Status = "REGISTRADA"
            },
            new SavingsContribution
            {
                CompanyId = CompanyOne,
                ContributionFolio = "APO-193-2",
                SavingsAccountId = account.Id,
                EmployeeId = 71,
                ContributionAmount = 250m,
                ContributionDateUtc = DateTime.UtcNow,
                Status = "REGISTRADA"
            });

        ctx.SavingsLoans.Add(new SavingsLoan
        {
            CompanyId = CompanyOne,
            LoanFolio = "PRE-193-1",
            SavingsAccountId = account.Id,
            EmployeeId = 71,
            EmployeeFullName = "Carlos Ahorrador",
            PrincipalAmount = 6000m,
            TotalInterestAmount = 600m,
            TotalAmountPayable = 6600m,
            TermInstallmentsCount = 12,
            InstallmentAmount = 550m,
            TotalAmountPaid = 1100m,
            LoanDateUtc = DateTime.UtcNow,
            MaturityDateUtc = DateTime.UtcNow.AddMonths(6),
            Status = "ACTIVO"
        });
        await ctx.SaveChangesAsync();

        var svc = CreateSavingsService(ctx);

        var contribReport = await svc.QuerySavingsContributionsReportLegacyAsync(CompanyOne, employeeSearch: "Carlos", contributionAmount: 750m);
        contribReport.IsSuccess.Should().BeTrue();
        contribReport.Value!.TotalCount.Should().Be(1);
        contribReport.Value.TotalContributionAmount.Should().Be(750m);

        var loanReport = await svc.QuerySavingsLoansReportLegacyAsync(CompanyOne, employeeSearch: "Carlos", installmentAmount: 550m);
        loanReport.IsSuccess.Should().BeTrue();
        loanReport.Value!.TotalCount.Should().Be(1);
        loanReport.Value.TotalPrincipalAmount.Should().Be(6000m);
        loanReport.Value.TotalOutstandingBalance.Should().Be(5500m);
    }

    [Fact]
    public async Task L1045_OperatorAnnualTaxCalculation_ShouldRequireSelectionAndSaveWithToken()
    {
        await using var ctx = CreateDbContext();
        var adj1 = new AnnualTaxAdjustmentRecord
        {
            CompanyId = CompanyOne,
            AdjustmentFolio = "ISR-2021-01",
            FiscalYear = 2021,
            EmployeeId = 801,
            EmployeeNumber = "OP-801",
            EmployeeFullName = "Juan Perez Operador",
            Rfc = "PEJJ800101AAA",
            TotalTaxableEarningsMxn = 180000m,
            TotalIsrWithheldDuringYearMxn = 19500m,
            CalculatedAnnualIsrMxn = 21000m,
            BalancePayableMxn = 1500m,
            Status = "CALCULATED",
            CreatedBy = "seed"
        };
        ctx.AnnualTaxAdjustmentRecords.Add(adj1);
        await ctx.SaveChangesAsync();

        var svc = new ImssFiscalConfrontaService(ctx, Mock.Of<ITenantPolicyProvider>());

        var report = await svc.QueryOperatorAnnualTaxCalculationReportLegacyAsync(CompanyOne, fiscalYear: 2021, operatorSearch: "Perez");
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalCount.Should().Be(1);
        report.Value.TotalBalancePayableMxn.Should().Be(1500m);
        report.Value.QueryToken.Should().NotBeNullOrWhiteSpace();

        var emptySave = await svc.SaveOperatorAnnualTaxCalculationsLegacyAsync(
            new SaveOperatorAnnualTaxCalculationsLegacyRequest(CompanyOne, Array.Empty<int>(), report.Value.QueryToken, "nomina"));
        emptySave.IsSuccess.Should().BeFalse();
        emptySave.ErrorCode.Should().Be("EMPTY_SELECTION");

        var okSave = await svc.SaveOperatorAnnualTaxCalculationsLegacyAsync(
            new SaveOperatorAnnualTaxCalculationsLegacyRequest(CompanyOne, new[] { adj1.Id }, report.Value.QueryToken, "nomina"));
        okSave.IsSuccess.Should().BeTrue();
        okSave.Value!.SavedCount.Should().Be(1);
        okSave.Value.Message.Should().Contain("Total Registros: 1");
    }
}
