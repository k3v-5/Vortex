using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave11LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave11Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1888ToL1936_VendorApXmlPdfGuardAddendaDatesSeverance_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var vInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 1, VendorRfc = "PROV110101AAA", VendorName = "Arrendadora", InvoiceSeries = "A", InvoiceFolio = "1101", IssueDate = now, DueDate = now.AddDays(30), ReceptionDate = now, Subtotal = 1000m, TotalAmount = 1160m, CurrentBalance = 1160m, CreatedBy = "seed" };
        ctx.VendorPayableInvoices.Add(vInv);
        var fInv = new FreightInvoice { CompanyId = CompanyOne, Folio = "F-1101", Serie = "A", CustomerId = 1, CustomerName = "KuehneNagel", CustomerRfc = "KNM850101AAA", TotalAmount = 3000m, CreatedBy = "seed" };
        ctx.FreightInvoices.Add(fInv);
        var cfdi = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "A", Folio = "C1101", RfcEmisor = "VTX010101AAA", RazonSocialEmisor = "Vortex", RfcReceptor = "CLI010101AAA", RazonSocialReceptor = "Cliente", Subtotal = 100m, Total = 116m, EstadoTimbrado = "Timbrado", CreatedBy = "seed" };
        ctx.CfdiBillingDocuments.Add(cfdi);
        var course = new TrainingCourse { CompanyId = CompanyOne, CourseCode = "C-11", CourseName = "Norma 012", InstructorName = "Inst", CreatedBy = "seed" };
        ctx.TrainingCourses.Add(course);
        var po = new PurchaseOrder(CompanyOne, "OC-11", 1, "Prov", 1, "Sol", 1, "Alm", "MTY", "MXN", "Test", "seed");
        ctx.PurchaseOrders.Add(po);
        var wo = new WorkOrder(CompanyOne, "OT-11", "EXTERNO", 1, "U-11", 1, "Taller Ext", 10000, "Siniestro", "Obs", "seed");
        ctx.WorkOrders.Add(wo);
        ctx.EmployeeSeveranceSettlements.Add(new EmployeeSeveranceSettlement { CompanyId = CompanyOne, EmployeeId = 1, EmployeeNumber = "E-11", EmployeeFullName = "Pedro", SettlementFolio = "FIN-11", HireDateUtc = now.AddYears(-2), TerminationDateUtc = now, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Vendor AP trip link + XML/PDF guard
        var apSvc = new VendorAccountsPayableMatchingService(ctx, policy);
        var xmlMissing = await apSvc.AssociateVendorInvoiceToTripWave11Async(CompanyOne, new AssociateVendorInvoiceTripWave11Request(CompanyOne, vInv.Id, 10, "OA-11", "EXTERNO", 1160m, false, true, true));
        xmlMissing.IsSuccess.Should().BeFalse();
        xmlMissing.Error.Should().Contain("XML y su correspondiente PDF");

        var assocOk = await apSvc.AssociateVendorInvoiceToTripWave11Async(CompanyOne, new AssociateVendorInvoiceTripWave11Request(CompanyOne, vInv.Id, 10, "OA-11", "DIESEL", 1160m, true, true, true, "ASOCIADA"));
        assocOk.IsSuccess.Should().BeTrue();
        (await apSvc.UnlinkVendorInvoiceTripWave11Async(CompanyOne, new UnlinkVendorInvoiceTripWave11Request(CompanyOne, assocOk.Value!.Id))).IsSuccess.Should().BeTrue();

        // 2. Invoice SAT cancel date & batch addenda
        var invSvc = new InvoiceService(ctx, policy, Mock.Of<IPacTimbradoService>());
        (await invSvc.UpdateCfdiSatCancelledDateWave11Async(CompanyOne, new UpdateCfdiSatCancellationDateWave11Request(CompanyOne, cfdi.Id, now))).IsSuccess.Should().BeTrue();
        var addRes = await invSvc.GenerateOrDeleteBatchAddendaWave11Async(CompanyOne, new BatchGenerateAddendaWave11Request(CompanyOne, new List<int> { fInv.Id }, "KuehneNagel", "PO-11"));
        addRes.Value!.Message.Should().Be("Addenda guardada correctamente.");

        // 3. Training dates, PO/Quality dates, External Maint reception & Severance finiquito lookup
        var trSvc = new EmployeeTrainingService(ctx, policy, NullLogger<EmployeeTrainingService>.Instance);
        (await trSvc.UpdateTrainingCourseScheduledDatesWave11Async(CompanyOne, new UpdateCourseScheduledDateWave11Request(CompanyOne, course.Id, now, now.AddDays(2)))).IsSuccess.Should().BeTrue();

        var poSvc = new PurchaseOrderService(ctx, policy, NullLogger<PurchaseOrderService>.Instance);
        (await poSvc.UpdatePurchaseOrQualityDeliveryDateWave11Async(CompanyOne, new UpdatePurchaseDateWave11Request(CompanyOne, po.Id, now.AddDays(5), "ORDEN_COMPRA"))).IsSuccess.Should().BeTrue();

        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.RecordExternalMaintReceptionDateWave11Async(CompanyOne, wo.Id, now)).IsSuccess.Should().BeTrue();

        var sevSvc = new EmployeeSeveranceService(ctx, policy,
            Mock.Of<IValidator<CalculateSeveranceSettlementDto>>(), Mock.Of<IValidator<ApproveSeveranceSettlementDto>>(),
            Mock.Of<IValidator<DisburseSeveranceSettlementDto>>(), Mock.Of<IValidator<AddSeveranceDeductionDto>>(),
            Mock.Of<IValidator<ScheduleCfcrlAgreementDto>>(), Mock.Of<IValidator<UpdateCfcrlAgreementStatusDto>>());
        (await sevSvc.GetSeveranceSettlementsPickWave11Async(CompanyOne, "FIN-11")).Value.Should().ContainSingle(s => s.SettlementFolio == "FIN-11");
    }
}
