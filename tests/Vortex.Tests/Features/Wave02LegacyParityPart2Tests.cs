using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave02LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave02Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1145_L1146_CrmFollowupAndMachineryTracking_ShouldCloseAndBlockReopenWhenStamped()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var acc = new CrmCompanyAccount { CompanyId = CompanyOne, AccountCode = "CRM-1", LegalName = "Grupo Norte SA", TradeName = "Grupo Norte", AccountStatus = "ACTIVA", CreatedBy = "seed" };
        ctx.CrmCompanyAccounts.Add(acc);
        var unit = new IndustrialMachineryUnit { CompanyId = CompanyOne, EconomicNumber = "MAQ-01", MachineryType = "GRUA", HourlyRentalRate = 1000m, CurrentHourMeter = 10m, Status = "ACTIVO", CreatedBy = "seed" };
        ctx.IndustrialMachineryUnits.Add(unit);
        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-MAQ-1", CustomerId = 55, CustomerName = "Obra Civil SA", Status = FreightOrderStatus.EnTransito, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);
        await ctx.SaveChangesAsync();

        ctx.CrmActivitySchedules.Add(new CrmActivitySchedule { CompanyId = CompanyOne, CrmCompanyAccountId = acc.Id, ExecutiveId = 7, ActivityType = "VISITA", Subject = "Cotización grúa", ScheduledStartUtc = now, ScheduledEndUtc = now.AddHours(1), ActivityStatus = "PENDIENTE", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var crmSvc = new CommercialCrmService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialCrmService>.Instance);
        (await crmSvc.QueryCrmFollowupReportWave02Async(CompanyOne, "Norte")).Value!.TotalCount.Should().Be(1);

        var maqSvc = new IndustrialMachineryWeighingService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>());
        var savedTask = await maqSvc.SaveMachineryDayTaskWave02Async(CompanyOne, new SaveMachineryDayTaskWave02Request(unit.Id, order.Id, "EXC", "Excavación", now, 10m, 14m, 1000m, 1, "Operador Maq", PerformedBy: "tester"));
        savedTask.IsSuccess.Should().BeTrue();
        savedTask.Value!.TotalHoursWorked.Should().Be(4m);
        savedTask.Value.SubtotalAmount.Should().Be(4000m);

        var close = await maqSvc.CloseMachineryOrderOperationallyWave02Async(CompanyOne, new MachineryOperationalCloseWave02Request(order.Id, "MAQ", "tester"));
        close.IsSuccess.Should().BeTrue();
        close.Value!.Message.Should().StartWith("Cierre operativo exitoso! Se ha creado la factura: MAQ-");

        var reopened = await maqSvc.ReopenMachineryOrderWave02Async(CompanyOne, new ReopenMachineryOrderWave02Request(order.Id, "tester"));
        reopened.IsSuccess.Should().BeTrue();

        // Now create a stamped invoice and verify exact reopen block
        var close2 = await maqSvc.CloseMachineryOrderOperationallyWave02Async(CompanyOne, new MachineryOperationalCloseWave02Request(order.Id, "MAQ", "tester"));
        var inv = await ctx.FreightInvoices.IgnoreQueryFilters().FirstAsync(i => i.Id == close2.Value!.InvoiceId);
        inv.Status = FreightInvoiceStatus.Stamped;
        inv.FiscalUuid = "UUID-STAMPED-MAQ";
        await ctx.SaveChangesAsync();

        (await maqSvc.ReopenMachineryOrderWave02Async(CompanyOne, new ReopenMachineryOrderWave02Request(order.Id, "tester"))).Error
            .Should().Be("El pedido ha sido timbrado, no es posible reabrirlo.");
    }

    [Fact]
    public async Task L1147_L1148_L1149_GenericReportsAiReportsAndTelephony_ShouldValidateAndScopeByTenant()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var repDef = new GenericReportDefinition { CompanyId = CompanyOne, Name = "REP_OPS", ReportTitle = "Reporte Ops", ProcedureName = "stp_ops", ParametersList = "FechaIni:DATE,Cliente:TEXT", Status = "ACTIVO", CreatedBy = "seed" };
        ctx.GenericReportDefinitions.Add(repDef);
        var corp = new MobileTelephonyCorporateAccount { CompanyId = CompanyOne, AccountNumber = "CTA-999", IsParentAccount = true, CarrierName = "Telcel", CreatedBy = "seed" };
        var dev = new MobileTelephonyDevice { CompanyId = CompanyOne, Brand = "Samsung", Model = "A54", Imei = "3599990001", SerialNumber = "SN1", PurchaseDateUtc = now, Status = "ASIGNADO", CreatedBy = "seed" };
        ctx.MobileTelephonyCorporateAccounts.Add(corp);
        ctx.MobileTelephonyDevices.Add(dev);
        await ctx.SaveChangesAsync();

        var sim = new MobileTelephonySimChip { CompanyId = CompanyOne, PhoneNumber = "5559990001", CorporateAccountId = corp.Id, CorporateAccountNumber = corp.AccountNumber, CarrierCompany = "Telcel", PurchaseDateUtc = now, CreatedBy = "seed" };
        ctx.MobileTelephonySimChips.Add(sim);
        await ctx.SaveChangesAsync();

        ctx.MobileTelephonyAssignments.Add(new MobileTelephonyAssignment { CompanyId = CompanyOne, AssignmentFolio = "TEL-W2-1", EmployeeId = 1, EmployeeFullName = "Pedro Ruiz", SimChipId = sim.Id, SimChipPhoneNumber = sim.PhoneNumber, DeviceId = dev.Id, DeviceModelAndImei = "Samsung A54", AssignmentDateUtc = now, Status = "ACTIVA", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var biSvc = new AutomatedReportsBiService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<AutomatedReportsBiService>.Instance,
            Mock.Of<IValidator<CreateAutomatedReportScheduleRequest>>(), Mock.Of<IValidator<EnqueueAsyncReportRequest>>(),
            Mock.Of<IValidator<CreateGraphicDashboardGroupRequest>>(), Mock.Of<IValidator<CreateGraphicDashboardItemRequest>>(),
            Mock.Of<IValidator<CreateAnalyticsMetricRequest>>(), Mock.Of<IValidator<QueueNotificationMessageRequest>>(),
            Mock.Of<IValidator<ExecuteBiInsightQueryRequest>>());

        (await biSvc.GetGenericReportRunnerConfigWave02Async(CompanyOne, 9999)).Error.Should().Be("No se encontro una configuracion para este reporte");
        (await biSvc.ExecuteGenericReportAndChartWave02Async(CompanyOne, new ExecuteGenericReportChartWave02Request(0, true))).Error.Should().Be("Favor de seleccionar primero el reporte a graficar");
        (await biSvc.ExecuteGenericReportAndChartWave02Async(CompanyOne, new ExecuteGenericReportChartWave02Request(repDef.Id, true))).Error.Should().Be("El reporte no tiene resultados, no es posible graficar un reporte sin resultados");

        var aiEmpty = await biSvc.ExecuteAiReportQueryWave02Async(CompanyOne, new ExecuteAiReportQueryWave02Request("NoExisteXYZ", "ORDERS"));
        aiEmpty.Value!.Commentary.Should().Be("¿No se encontraron registros para esta consulta. Que criterios requieres revisar?");

        var telSvc = new MobileTelephonyService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>(), NullLogger<MobileTelephonyService>.Instance);
        (await telSvc.QueryTelephonyReportWave02Async(CompanyOne, parentAccountOnly: true)).Value!.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task L1150_To_L1159_CartaPorteStampingBillingDocumentsAndWorkersMaster_ShouldEnforceExactRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var orderNoProds = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-CP-1", CustomerId = 5, CustomerName = "Cliente CP", FreightRateAmount = 2000m, TotalAmount = 2240m, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(orderNoProds);
        var doc = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "FA", Folio = "1001", TipoComprobante = "I", RfcReceptor = "XAXX010101000", RazonSocialReceptor = "Cliente Timbrado", FechaEmision = now, Total = 5800m, EstadoTimbrado = "Timbrado" };
        ctx.CfdiBillingDocuments.Add(doc);
        var emp = new Employee(0, CompanyOne, "EMP-W2-1", "Carlos", null, "Mendoza", "Lopez", "MELC880101ABC", "MELC880101HDFNZL01", "OPERADOR", "carlos@vortex.mx", "5551234567");
        ctx.Employees.Add(emp);
        await ctx.SaveChangesAsync();
        ctx.EmployeeEmployments.Add(new EmployeeEmployment(emp.Id, now.AddYears(-1), "OPERACIONES", "OPERADOR", "PLANTA", "DIURNO", "SEMANAL", 500m, 15000m, 3500m, 2m, "BBVA", "1234567890", "012180001234567890"));
        ctx.EmployeeSocialSecurities.Add(new EmployeeSocialSecurity(emp.Id, "12345678901", 522m, 522m, null, 0m, "605", "01000"));
        await ctx.SaveChangesAsync();

        var cpSvc = new CartaPorte31Service(
            ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CartaPorte31Service>.Instance,
            Mock.Of<IValidator<CreateCartaPorteComprobanteDto>>(), Mock.Of<IValidator<UpdateCartaPorteStatusDto>>(),
            Mock.Of<IValidator<AddCartaPorteLocationDto>>(), Mock.Of<IValidator<AddCartaPorteStretchDto>>(),
            Mock.Of<IValidator<AddCartaPorteGoodItemDto>>(), Mock.Of<IValidator<StampCartaPorte31Dto>>(),
            Mock.Of<IValidator<CancelCartaPorte31Dto>>(), Mock.Of<IValidator<ReorderCartaPorteStretchesDto>>());

        (await cpSvc.StampCartaPorteOrdersWave02Async(CompanyOne, new StampCartaPorteOrdersWave02Request([]))).Error
            .Should().Be("¡Es necesario seleccionar un Pedido para Timbrar!");
        (await cpSvc.StampCartaPorteOrdersWave02Async(CompanyOne, new StampCartaPorteOrdersWave02Request([orderNoProds.Id]))).Error
            .Should().Be("El pedido no contiene productos asignados");

        ctx.FreightOrderItemProducts.Add(new FreightOrderItemProduct { FreightOrderId = orderNoProds.Id, Description = "Carga General", Quantity = 10m, WeightKg = 500m, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        (await cpSvc.StampCartaPorteOrdersWave02Async(CompanyOne, new StampCartaPorteOrdersWave02Request([orderNoProds.Id], ExpectedInvoiceTotal: 9999m))).Error
            .Should().Be("NO_PERMITE_TIMBRAR_FACTURA_SI_NO_COINCIDEN_LOS_IMPORTES_CON_EL_PEDIDO");

        var stamped = await cpSvc.StampCartaPorteOrdersWave02Async(CompanyOne, new StampCartaPorteOrdersWave02Request([orderNoProds.Id], ExpectedInvoiceTotal: 2240m));
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value!.Message.Should().Be("Timbrado Correctamente.");

        var cpList = await cpSvc.QueryCartaPorteStampingReportWave02Async(CompanyOne, "CCP_V31");
        var cpId = cpList.Value!.Items[0].ComprobanteId;
        (await cpSvc.CancelOrDeleteCartaPorteWave02Async(CompanyOne, cpId)).Value.Should().Be("Eliminado Correctamente");
        (await cpSvc.BuildBulkDownloadCartaPorteWave02Async(CompanyOne, new BulkDownloadCartaPorteWave02Request([]))).Error.Should().Be("No fue seleccionado ningun archivo!.");

        var billSvc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance, Mock.Of<ITenantPolicyProvider>());
        (await billSvc.QueryStampedBillingDocumentsWave02Async(CompanyOne, "FACTURA")).Value!.TotalCount.Should().Be(1);
        (await billSvc.CancelStampedInvoiceWave02Async(CompanyOne, new CancelStampedInvoiceWave02Request(doc.Id))).Value!.Status.Should().Be("CANCELADO");
        (await billSvc.ExportStampedDocumentsPackageWave02Async(CompanyOne, new ExportStampedDocumentsPackageWave02Request([doc.Id], "ZIP"))).Value!.XmlCount.Should().Be(1);

        var paySvc = new PayrollService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(), Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.QueryWorkersMasterReportWave02Async(CompanyOne, nss: "12345678901", clabe: "012180001234567890")).Value!.TotalCount.Should().Be(1);
    }
}
