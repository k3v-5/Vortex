using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01184VendorSavingsAndPricingTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01184_{Guid.NewGuid():N}")
            .Options);

    private static VendorPortalService CreateVendorService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateVendorPortalAccountRequest>>(),
        Mock.Of<IValidator<UploadComplianceDocumentRequest>>(),
        Mock.Of<IValidator<ScheduleDockAppointmentRequest>>(),
        Mock.Of<IValidator<SubmitPreInvoiceRequest>>(),
        Mock.Of<IValidator<AddSubmissionObservationRequest>>());

    private static EmployeeSavingsService CreateSavingsService(VortexDbContext ctx)
    {
        var polMock = new Mock<ITenantPolicyProvider>();
        polMock.Setup(p => p.GetPolicy<IEmployeeSavingsPolicy>(It.IsAny<int>()))
            .Returns(new DefaultEmployeeSavingsPolicy());

        return new(
            ctx,
            polMock.Object,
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
    }

    private static CommercialAgreementsPricingService CreatePricingService(VortexDbContext ctx) => new(
        ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);

    [Fact]
    public async Task L986_L987_VendorPreInvoicesAndExtraordinaryLoans_ShouldEnforceReviewsAndCommitteeSignatures()
    {
        await using var ctx = CreateDbContext();
        var vendorSvc = CreateVendorService(ctx);
        var savingsSvc = CreateSavingsService(ctx);
        var today = DateTime.UtcNow.Date;

        var account = new VendorPortalAccount { CompanyId = 1, VendorId = 55, UserName = "diesel_norte", ContactName = "Diesel del Norte SA", ContactEmail = "cxp@diesel.mx" };
        ctx.VendorPortalAccounts.Add(account);
        await ctx.SaveChangesAsync();

        var sub = new VendorPreInvoiceSubmission
        {
            CompanyId = 1, VendorId = 55, VendorPortalAccountId = account.Id, Folio = "PRE-55", Uuid = Guid.NewGuid().ToString(),
            Serie = "A", FolioFactura = "550", InvoiceDateUtc = today, Subtotal = 2000m, TaxAmount = 320m, Total = 2320m, Status = "CARGADA"
        };
        ctx.VendorPreInvoiceSubmissions.Add(sub);

        // > 15,000 requires all 3 committee signatures under DefaultEmployeeSavingsPolicy
        var loan = new SavingsLoan
        {
            CompanyId = 1, LoanFolio = "PR-EXT-20", SavingsAccountId = 10, EmployeeId = 77, EmployeeFullName = "Carlos Chofer",
            LoanType = "EXTRAORDINARIO", PrincipalAmount = 20000m, TotalAmountPayable = 22400m, TermInstallmentsCount = 12,
            InstallmentAmount = 1866.67m, LoanDateUtc = today, MaturityDateUtc = today.AddMonths(6), Status = "SOLICITADO"
        };
        ctx.SavingsLoans.Add(loan);
        await ctx.SaveChangesAsync();

        var browsed = await vendorSvc.QueryVendorPortalPreInvoicesBrowseLegacyAsync(1, vendorName: "Diesel del Norte", folio: "PRE-55");
        browsed.Value!.Should().ContainSingle(x => x.VendorBusinessName == "Diesel del Norte SA");

        (await vendorSvc.ReviewVendorPreInvoiceLegacyAsync(new(1, sub.Id, "AUTORIZAR", null, "cxp"))).ErrorCode.Should().Be("INVALID_STATUS_TRANSITION");
        (await vendorSvc.ReviewVendorPreInvoiceLegacyAsync(new(1, sub.Id, "RECHAZAR", "", "cxp"))).ErrorCode.Should().Be("MISSING_REJECTION_REASON");
        await vendorSvc.ReviewVendorPreInvoiceLegacyAsync(new(1, sub.Id, "PRE_VALIDAR", null, "validador"));
        var auth = await vendorSvc.ReviewVendorPreInvoiceLegacyAsync(new(1, sub.Id, "AUTORIZAR", null, "cxp_mgr"));
        auth.Value!.Status.Should().Be("APROBADA_CXP");

        var p1 = await savingsSvc.DecideExtraordinarySavingsLoanLegacyAsync(new(1, loan.Id, "PRESIDENTE", true, null, "pres"));
        p1.Value!.Status.Should().Be("SOLICITADO");
        var t1 = await savingsSvc.DecideExtraordinarySavingsLoanLegacyAsync(new(1, loan.Id, "TESORERO", true, null, "tes"));
        t1.Value!.Status.Should().Be("SOLICITADO");
        var c1 = await savingsSvc.DecideExtraordinarySavingsLoanLegacyAsync(new(1, loan.Id, "COMISARIO", true, null, "com"));
        c1.Value!.Status.Should().Be("AUTORIZADO_COMITE");

        var cancel = await savingsSvc.DecideExtraordinarySavingsLoanLegacyAsync(new(1, loan.Id, "COMISARIO", false, "Ajuste de saldo", "com"));
        cancel.Value!.Status.Should().Be("CANCELADO_COMITE");
        cancel.Value.CommissionerApprovalUserId.Should().BeNull();
    }

    [Fact]
    public async Task L988_To_L991_PricingAuthorizationsMailNotesAndSystemParams_ShouldEnforceAllLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var pricing = CreatePricingService(ctx);
        var today = DateTime.UtcNow.Date;

        var badDates = await pricing.QueryPricingQuoteRouteAuthorizationsLegacyAsync(1, startDateUtc: today, endDateUtc: today.AddDays(-2));
        badDates.ErrorCode.Should().Be("INVALID_DATE_RANGE");

        var route = await pricing.SavePricingQuoteRouteAuthorizationLegacyAsync(new(
            null, 1, 501, "COT-501", "R-MTY-NLD", "Cliente Pricing", "MTY", "NLD", 9000m, 12000m, 25m, "Ana", "ana@cliente.mx", "PENDIENTE", "pricing"));
        route.Value!.ProfitAmount.Should().Be(3000m);
        route.Value.ProfitMarginPct.Should().Be(0.25m);

        var defaultWin = await pricing.QueryPricingQuoteRouteAuthorizationsLegacyAsync(1, includePending: true, includeAuthorized: false);
        defaultWin.Value!.EffectiveStartDateUtc.Should().Be(today.AddDays(-30));
        defaultWin.Value.Routes.Should().ContainSingle(r => r.QuoteFolio == "COT-501");

        // Reject sending email until outbound mail is configured (L988 + L989)
        var missingMail = await pricing.SendPricingQuoteRouteEmailLegacyAsync(new(1, route.Value.Id, "ana@cliente.mx", null, "Adjunto", "pricing"));
        missingMail.ErrorCode.Should().Be("MAIL_CONFIG_MISSING");

        await pricing.SavePricingMailConfigLegacyAsync(1, new(
            0, 1, "pricing@vortex.mx", "pricing", "Pass123!", "smtp.vortex.mx", "587", "SALIDA", true, "Cuerpo", "<b>Firma</b>", false, "admin"), "admin");
        var sentOk = await pricing.SendPricingQuoteRouteEmailLegacyAsync(new(1, route.Value.Id, "ana@cliente.mx", null, "Adjunto", "pricing"));
        sentOk.IsSuccess.Should().BeTrue();
        sentOk.Value!.EmailSentCount.Should().Be(1);

        var dec = await pricing.DecidePricingQuoteRouteAuthorizationLegacyAsync(new(1, route.Value.Id, "AUTORIZAR", "dir"));
        dec.Value!.RouteStatus.Should().Be("AUTORIZADA");

        var note = await pricing.SavePricingNoteLegacyAsync(1, new(0, 1, "Nota operativa", "admin"), "admin");
        (await pricing.ListPricingNotesLegacyAsync(1, null)).Value!.Should().ContainSingle(n => n.Id == note.Value!.Id);

        var sysParams = await pricing.ListPricingSystemParametersExtendedLegacyAsync(1);
        sysParams.Value!.Should().NotBeEmpty();
    }
}
