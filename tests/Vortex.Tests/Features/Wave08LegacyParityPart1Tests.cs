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
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave08LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave08Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1534_L1540_L1556_L1570_L1577_L1587_L1589_HrSavingsBeneficiariesPettyCashAndSatCancels_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var emp = new Employee(0, CompanyOne, "EMP-801", "Mario", null, "Ruiz", null, "RUIM850101AAA", "RUIM850101HMNL", "OPERADOR", "m@vortex.mx", "8110000001");
        ctx.Employees.Add(emp);
        var cause = new EmployeeTerminationCause { CompanyId = CompanyOne, Code = "REN", Description = "Renuncia voluntaria", LegalBasisLft = "Art 53", CreatedBy = "seed" };
        ctx.EmployeeTerminationCauses.Add(cause);
        var course = new TrainingCourse { CompanyId = CompanyOne, CourseCode = "CUR-8", CourseName = "Seguridad Vial", TotalDurationHours = 4m, InstructorName = "Inst", Status = TrainingCourseStatus.EnCurso, CreatedBy = "seed" };
        ctx.TrainingCourses.Add(course);
        var cycle = new SavingsFundCycle { CompanyId = CompanyOne, CycleCode = "CA-2026", CycleName = "Ciclo 2026", StartDateUtc = now.AddDays(-10), EndDateUtc = now.AddDays(300), SettlementDateUtc = now.AddDays(310), Status = "ACTIVO", CreatedBy = "seed" };
        ctx.SavingsFundCycles.Add(cycle);
        var ben = new BeneficiaryMaster { CompanyId = CompanyOne, BeneficiaryCode = "B-801", LegalName = "Transportes Regio SA", CommercialName = "Regio", TaxId = "TREG850101AAA", IsVendor = true, CreatedBy = "seed" };
        ctx.BeneficiaryMasters.Add(ben);
        var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = "CC-01", FundName = "Caja MTY", CustodianFullName = "Laura", AssignedLimitAmount = 10000m, CurrentBalance = 5000m, CreatedBy = "seed" };
        ctx.PettyCashFunds.Add(fund);
        var nc = new CreditNote { CompanyId = CompanyOne, Folio = "NC-801", CustomerId = 1, CustomerName = "Cliente", Subtotal = 100m, VatAmount = 16m, TotalAmount = 116m, AvailableBalance = 116m, Status = CreditNoteStatus.Stamped, CreatedBy = "seed" };
        ctx.CreditNotes.Add(nc);
        var cfdi = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "A", Folio = "801", RfcEmisor = "VTX010101AAA", RazonSocialEmisor = "Vortex", RfcReceptor = "CLI010101AAA", RazonSocialReceptor = "Cliente", Subtotal = 1000m, Total = 1160m, EstadoTimbrado = "Timbrado", CreatedBy = "seed" };
        ctx.CfdiBillingDocuments.Add(cfdi);
        await ctx.SaveChangesAsync();

        ctx.CourseEnrollments.Add(new CourseEnrollment { CompanyId = CompanyOne, TrainingCourseId = course.Id, EmployeeId = emp.Id, EmployeeNumber = emp.EmployeeNumber, EmployeeName = emp.FullName, Status = EnrollmentStatus.Inscrito, CreatedBy = "seed" });
        ctx.PettyCashTransactions.Add(new PettyCashTransaction { CompanyId = CompanyOne, PettyCashFundId = fund.Id, TransactionFolio = "TX-801", BeneficiaryName = "Laura", ConceptDescription = "Caseta", Subtotal = 100m, TotalAmount = 100m, CreatedBy = "seed" });
        ctx.CreditNoteApplications.Add(new CreditNoteApplication { CompanyId = CompanyOne, CreditNoteId = nc.Id, FreightInvoiceId = 55, InvoiceFolio = "F-55", AppliedAmount = 50m, RemainingInvoiceBalance = 100m, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();

        // 1. Savings bulk enroll + worker periods
        var savSvc = new EmployeeSavingsService(ctx, policy,
            Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(),
            Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
            Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        var bulk1 = await savSvc.BulkEnrollActiveWorkersWave08Async(CompanyOne, new BulkEnrollSavingsWorkersWave08Request(CompanyOne, cycle.Id, 200m));
        bulk1.IsSuccess.Should().BeTrue();
        bulk1.Value!.EnrolledCount.Should().Be(1);
        var bulk2 = await savSvc.BulkEnrollActiveWorkersWave08Async(CompanyOne, new BulkEnrollSavingsWorkersWave08Request(CompanyOne, cycle.Id, 200m));
        bulk2.Value!.SkippedAlreadyEnrolledCount.Should().Be(1);

        // 2. Termination guards (subordinates + training cancellation)
        var sevSvc = new EmployeeSeveranceService(ctx, policy,
            Mock.Of<IValidator<CalculateSeveranceSettlementDto>>(), Mock.Of<IValidator<ApproveSeveranceSettlementDto>>(),
            Mock.Of<IValidator<DisburseSeveranceSettlementDto>>(), Mock.Of<IValidator<AddSeveranceDeductionDto>>(),
            Mock.Of<IValidator<ScheduleCfcrlAgreementDto>>(), Mock.Of<IValidator<UpdateCfcrlAgreementStatusDto>>());
        var blockedSub = await sevSvc.TerminateWorkerWave08Async(CompanyOne, new TerminateWorkerWave08Request(CompanyOne, emp.Id, cause.Id, now, true));
        blockedSub.IsSuccess.Should().BeFalse();
        blockedSub.Error.Should().Contain("personal a su cargo");

        var termOk = await sevSvc.TerminateWorkerWave08Async(CompanyOne, new TerminateWorkerWave08Request(CompanyOne, emp.Id, cause.Id, now, false));
        termOk.IsSuccess.Should().BeTrue();
        termOk.Value!.CancelledCourseEnrollmentsCount.Should().Be(1);
        termOk.Value.EmployeeStatus.Should().Be("BAJA");

        // 3. Beneficiaries search + quick create + attachments
        var benSvc = new BeneficiaryMasterService(ctx, policy);
        var searchBen = await benSvc.SearchBeneficiariesByRoleWave08Async(CompanyOne, "PROVEEDORES", "Regio");
        searchBen.Value.Should().ContainSingle(x => x.Id == ben.Id);
        var quickBen = await benSvc.QuickCreateBillingBeneficiaryWave08Async(CompanyOne, new QuickCreateBillingBeneficiaryWave08Request(CompanyOne, "Dallas Freight LLC", "Dallas", "USA990101AA1", true));
        quickBen.IsSuccess.Should().BeTrue();
        var benAtt = await benSvc.ManageBeneficiaryAttachmentWave08Async(CompanyOne, new ManageBeneficiaryAttachmentWave08Request(CompanyOne, ben.Id, "CSF", "F-1", "csf.pdf", "/docs/csf.pdf"));
        benAtt.IsSuccess.Should().BeTrue();

        // 4. Petty cash taxes & replenishment
        var pcSvc = new PettyCashService(ctx, policy);
        var txId = (await ctx.PettyCashTransactions.FirstAsync()).Id;
        var taxRes = await pcSvc.ComputeOrClearTaxesWave08Async(CompanyOne, new PettyCashTaxesComputeWave08Request(CompanyOne, txId, 100m, 0.16m));
        taxRes.IsSuccess.Should().BeTrue();
        taxRes.Value!.TotalAmount.Should().Be(116m);
        var repRes = await pcSvc.RequestOrAuthorizeReplenishmentWave08Async(CompanyOne, new PettyCashReplenishmentAuthWave08Request(CompanyOne, fund.Id, 500m, "Reposicion", false));
        repRes.IsSuccess.Should().BeTrue();
        repRes.Value!.FundPendingReplenishmentAmount.Should().Be(500m);

        // 5. SAT guards on Credit Note & CFDI cancellation
        var cnSvc = new CreditNoteAndRepService(ctx, policy, NullLogger<CreditNoteAndRepService>.Instance);
        var ncBlocked = await cnSvc.CancelCreditNoteWithSatGuardsWave08Async(CompanyOne, new CancelCreditNoteWave08Request(CompanyOne, nc.Id, "02", "Error"));
        ncBlocked.IsSuccess.Should().BeFalse();
        ncBlocked.Error.Should().Contain("tiene aplicadas Facturas");

        var invSvc = new InvoiceService(ctx, policy, Mock.Of<IPacTimbradoService>());
        var cfdiMissingSub = await invSvc.CancelCfdiWithGuardsWave08Async(CompanyOne, new CancelCfdiWave08Request(CompanyOne, cfdi.Id, "01", null));
        cfdiMissingSub.IsSuccess.Should().BeFalse();
        var cfdiOk = await invSvc.CancelCfdiWithGuardsWave08Async(CompanyOne, new CancelCfdiWave08Request(CompanyOne, cfdi.Id, "02", null));
        cfdiOk.IsSuccess.Should().BeTrue();
        cfdiOk.Value!.EstadoTimbrado.Should().Be("Cancelado");
    }
}
