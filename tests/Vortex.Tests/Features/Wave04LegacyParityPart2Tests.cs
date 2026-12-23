using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave04LegacyParityPart2Tests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave04Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1217_L1233_L1232_L1218ToL1220_L1240_L1223_VacationsUniformsCrmAndGlTransfer_ShouldEnforceRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var emp1 = new Employee(0, CompanyOne, "EMP-1", "Ana", null, "Ruiz", "Gil", "RUGA900101AAA", "RUGA900101MDFNZL01", "OP", "ana@vortex.mx", "5551110001");
        var emp2 = new Employee(0, CompanyTwo, "EMP-2", "Carlos", null, "Solis", "Vega", "SOVC900101AAA", "SOVC900101HDFNZL02", "OP", "carlos@vortex.mx", "5551110002");
        ctx.Employees.AddRange(emp1, emp2);
        await ctx.SaveChangesAsync();

        var vacReq = new VacationLeaveRequest
        {
            CompanyId = CompanyOne, Folio = "VAC-1", EmployeeId = emp1.Id, EmployeeNumber = emp1.EmployeeNumber,
            EmployeeFullName = emp1.FullName, StartDate = now.AddDays(5), EndDate = now.AddDays(8),
            ReturnToWorkDate = now.AddDays(9), RequestedDays = 3, Status = VacationLeaveStatus.PendienteJefe,
            Notes = "TIMEOFF", CreatedBy = "seed"
        };
        ctx.VacationLeaveRequests.Add(vacReq);
        ctx.UniformIssuanceOrders.AddRange(
            new UniformIssuanceOrder { CompanyId = CompanyOne, Folio = "UNI-1", EmployeeId = emp1.Id, EmployeeNumber = emp1.EmployeeNumber, EmployeeName = emp1.FullName, TotalPieces = 3, TotalValue = 900m, CreatedBy = "seed" },
            new UniformIssuanceOrder { CompanyId = CompanyTwo, Folio = "UNI-2", EmployeeId = emp2.Id, EmployeeNumber = emp2.EmployeeNumber, EmployeeName = emp2.FullName, TotalPieces = 2, TotalValue = 600m, CreatedBy = "seed" });
        ctx.CrmCompanyAccounts.Add(new CrmCompanyAccount { CompanyId = CompanyOne, AccountCode = "CRM-1", TaxIdRfc = "XAXX010101000", LegalName = "Automotriz SA", TradeName = "Auto", IndustryGiro = "AUTOMOTRIZ", AccountStatus = "ACTIVO", CreatedBy = "seed" });
        ctx.CrmContactDirectoryRecords.Add(new CrmContactDirectoryRecord { CompanyId = CompanyOne, CrmCompanyId = 1, CrmCompanyName = "Auto", ContactName = "Laura", ContactType = "LOGISTICA", ServiceType = "DEDICADO", IsActive = true, CreatedBy = "seed" });
        ctx.CrmExecutiveDirectoryRecords.Add(new CrmExecutiveDirectoryRecord { CompanyId = CompanyOne, ExecutiveName = "Roberto Ventas", Status = "ACTIVO", CreatedBy = "seed" });

        var openEntry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = "POL-OPEN", Series = "DR", EntryDateUtc = new DateTime(2026, 3, 10), FiscalYear = 2026, FiscalMonth = 3, Concept = "Traspaso", Status = JournalEntryStatus.Draft, CreatedBy = "seed" };
        var closedEntry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = "POL-CLSD", Series = "DR", EntryDateUtc = new DateTime(2026, 1, 10), FiscalYear = 2026, FiscalMonth = 1, Concept = "Cerrado", Status = JournalEntryStatus.Applied, CreatedBy = "seed" };
        ctx.AccountingJournalEntries.AddRange(openEntry, closedEntry);
        ctx.GeneralLedgerPeriods.Add(new GeneralLedgerPeriod { CompanyId = CompanyOne, FiscalYear = 2026, FiscalMonth = 1, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 1, 31), Status = GeneralLedgerPeriodStatus.Closed, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var itemOpen = new AccountingJournalEntryItem { AccountingJournalEntryId = openEntry.Id, LineNumber = 1, AccountCode = "1010", AccountName = "Caja", Debit = 500m, LineConcept = "Cargo", CreatedBy = "seed" };
        var itemClosed = new AccountingJournalEntryItem { AccountingJournalEntryId = closedEntry.Id, LineNumber = 1, AccountCode = "1010", AccountName = "Caja", Debit = 200m, LineConcept = "Cargo", CreatedBy = "seed" };
        ctx.AccountingJournalEntryItems.AddRange(itemOpen, itemClosed);
        await ctx.SaveChangesAsync();

        var vacSvc = new EmployeeVacationIncidentService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<EmployeeVacationIncidentService>.Instance, Mock.Of<IValidator<CreateOrUpdateVacationLeaveBalanceRequest>>(), Mock.Of<IValidator<CreateVacationLeaveRequestDto>>(), Mock.Of<IValidator<ApproveVacationLeaveRequestDto>>(), Mock.Of<IValidator<RejectVacationLeaveRequestDto>>(), Mock.Of<IValidator<CreateVacationNonTakenSettlementRequest>>(), Mock.Of<IValidator<CreateWorkIncidentTypeRequest>>(), Mock.Of<IValidator<CreateEmployeeWorkIncidentRequest>>(), Mock.Of<IValidator<CreateOfficialHolidayRequest>>());
        (await vacSvc.ProcessLeaveAuthorizationWave04Async(CompanyOne, new LeaveAuthorizationActionWave04Request([vacReq.Id], "RH", "AUTHORIZE")))
            .Error.Should().Be("No se pudo autorizar la incidencia, por favor contacte a soporte");
        (await vacSvc.ProcessLeaveAuthorizationWave04Async(CompanyOne, new LeaveAuthorizationActionWave04Request([vacReq.Id], "JEFE", "AUTHORIZE")))
            .IsSuccess.Should().BeTrue();
        (await vacSvc.ProcessLeaveAuthorizationWave04Async(CompanyOne, new LeaveAuthorizationActionWave04Request([vacReq.Id], "RH", "AUTHORIZE")))
            .IsSuccess.Should().BeTrue();
        (await vacSvc.ProcessLeaveAuthorizationWave04Async(CompanyOne, new LeaveAuthorizationActionWave04Request([vacReq.Id], "RH", "DEAUTHORIZE")))
            .IsSuccess.Should().BeTrue();

        var paySvc = new PayrollService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(), Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        var uniforms = await paySvc.GetUniformsPayrollCostBrowserWave04Async(CompanyOne);
        uniforms.Value!.TotalCount.Should().Be(1);
        uniforms.Value.TotalCost.Should().Be(900m);

        var crmSvc = new CommercialCrmService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialCrmService>.Instance);
        (await crmSvc.GetCrmCatalogBrowserWave04Async(CompanyOne, "COMPANY_TYPES")).Value!.TotalCount.Should().Be(1);
        (await crmSvc.GetCrmCatalogBrowserWave04Async(CompanyOne, "CONTACT_TYPES")).Value!.TotalCount.Should().Be(1);
        (await crmSvc.GetCrmCatalogBrowserWave04Async(CompanyOne, "SERVICE_TYPES")).Value!.TotalCount.Should().Be(1);
        (await crmSvc.GetCrmCatalogBrowserWave04Async(CompanyOne, "SALES_AGENTS")).Value!.TotalCount.Should().Be(1);

        var glSvc = new GeneralLedgerService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(), Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(), Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        (await glSvc.TransferAccountMovementsWave04Async(CompanyOne, new TransferAccountMovementsWave04Request([], "1020", "Bancos"))).Error
            .Should().Be("Debes seleccionar por lo menos un movimiento");
        (await glSvc.TransferAccountMovementsWave04Async(CompanyOne, new TransferAccountMovementsWave04Request([itemClosed.Id], "1020", "Bancos"))).Error
            .Should().Be("No fue posible cambiar la cuenta. Contacte a soporte por favor");
        (await glSvc.TransferAccountMovementsWave04Async(CompanyOne, new TransferAccountMovementsWave04Request([itemOpen.Id], "1020", "Bancos"))).Value!.Message
            .Should().Be("Cuenta actualizada correctamente");
    }

    [Fact]
    public async Task L1227ToL1231_L1235_L1237_L1239_L1242ToL1250_FleetVinsApQuotesAndViaticos_ShouldEnforceRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var unit = new Unit(0, "TR-400", "VIN400", "PL400", "Freightliner", 2025, "TRACTO", CompanyOne);
        ctx.Units.Add(unit);
        var obase = new OperatingBase { CompanyId = CompanyOne, Code = "MTY", Name = "Base Monterrey", Address = "Km 10", LocationCity = "Monterrey", State = "NL", Status = "ACTIVA", CreatedBy = "seed" };
        ctx.OperatingBases.Add(obase);
        ctx.UnitClientRetentionHolds.Add(new UnitClientRetentionHold { CompanyId = CompanyOne, UnitId = 1, UnitEconomicNumber = "TR-400", CustomerId = 1, CustomerName = "OEM", DestinationFacility = "Planta", HoursOnSite = 12m, MaxAllowedFreeHours = 4m, HasDemurrageCharge = true, DemurrageAmountEstimated = 1800m, ReleaseStatus = "RETENIDA", CreatedBy = "seed" });
        ctx.UnitAdditionalInsurances.Add(new UnitAdditionalInsuranceRecord { CompanyId = CompanyOne, UnitId = 1, InsuranceCompanyId = 1, InsuranceCompanyName = "GNP", PolicyNumber = "POL-99", CoverageType = "AMPLIA", PolicyValueAmount = 50000m, Status = "VIGENTE", CreatedBy = "seed" });
        ctx.VehicleTollTags.Add(new VehicleTollTag { CompanyId = CompanyOne, UnitId = 1, EconomicNumber = "TR-400", TagProvider = "IAVE", TagCardNumber = "IAVE-999", TagModality = "POSPAGO", CurrentBalanceAmount = 1500m, Status = "ACTIVO", CreatedBy = "seed" });
        ctx.ManeuverVouchers.Add(new ManeuverVoucher { CompanyId = CompanyOne, Folio = "MAN-1", VendorId = 1, VendorName = "Patio Intermodal", DriverFullName = "Jose", Amount = 750m, Status = ExtraordinaryManeuverVoucherStatus.Emitido, CreatedBy = "seed" });
        var vinLink = new CarrierRigVinBitacoraLinkRecord { CompanyId = CompanyOne, CustomerId = 1, CustomerName = "Nissan", VinCode = "3N1AB8CV0RY000001", ReferenceCode = "REF-1", BitacoraId = 500, IsLinked = true, Status = "LIGADO", CreatedBy = "seed" };
        ctx.CarrierRigVinBitacoraLinkRecords.Add(vinLink);
        var vinBilled = new VehicleVinMaster { CompanyId = CompanyOne, Vin = "VIN-BILLED", OemManufacturer = "Ford", VehicleModel = "Bronco", ModelYear = 2025, WeightKg = 2100m, IsBilled = true, DestinationDealershipName = "Ford Norte", DestinationCity = "Saltillo", DestinationState = "Coahuila", CreatedBy = "seed" };
        var vinFree = new VehicleVinMaster { CompanyId = CompanyOne, Vin = "VIN-FREE", OemManufacturer = "Ford", VehicleModel = "Maverick", ModelYear = 2025, WeightKg = 1900m, IsBilled = false, DestinationDealershipName = "Ford Sur", DestinationCity = "Leon", DestinationState = "Gto", CreatedBy = "seed" };
        ctx.VehicleVinMasters.AddRange(vinBilled, vinFree);
        ctx.PendingVinBillingQueueRecords.AddRange(
            new PendingVinBillingQueueRecord { CompanyId = CompanyOne, ClienteId = 1, ClienteFactura = "Ford", FolioBitacora = "B-10", Vin = "VIN-P1", LocalidadOrigen = "HMO", LocalidadDestino = "MTY", Importe = 0m, PreInvoiceFolio = null, CreatedBy = "seed" },
            new PendingVinBillingQueueRecord { CompanyId = CompanyOne, ClienteId = 1, ClienteFactura = "Ford", FolioBitacora = "B-11", Vin = "VIN-P2", LocalidadOrigen = "HMO", LocalidadDestino = "MTY", Importe = 4200m, PreInvoiceFolio = null, CreatedBy = "seed" });
        var apInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 1, VendorRfc = "PROV900101AAA", VendorName = "Refacciones MX", InvoiceSeries = "F", InvoiceFolio = "901", UuidFiscal = "UUID-AP-1", IssueDate = now, DueDate = now.AddDays(30), TotalAmount = 2500m, CurrentBalance = 2500m, Status = "PENDIENTE", CreatedBy = "seed" };
        ctx.VendorPayableInvoices.Add(apInv);
        var pReq = new PurchaseRequisition { CompanyId = CompanyOne, Folio = "COT-1", RequestedByEmployeeName = "Taller", Department = "MTTO", RequiredDateUtc = now.AddDays(2), Status = RequisitionStatus.Solicitada, EstimatedTotal = 8000m, CreatedBy = "seed" };
        ctx.PurchaseRequisitions.Add(pReq);
        var adv1 = new TripAdvanceRequest { CompanyId = CompanyOne, AdvanceFolio = "VIA-1", AssignmentOrderFolio = "BIT-1", OperatorName = "Mario", UnitEconomicNumber = "TR-400", TotalRequestedAmount = 3000m, TotalDisbursedAmount = 3000m, TotalVouchedAmount = 2200m, Status = "PENDIENTE", CreatedBy = "seed" };
        var adv2 = new TripAdvanceRequest { CompanyId = CompanyOne, AdvanceFolio = "VIA-2", AssignmentOrderFolio = "BIT-2", OperatorName = "Mario", UnitEconomicNumber = "TR-400", TotalRequestedAmount = 1500m, TotalDisbursedAmount = 1500m, TotalVouchedAmount = 1000m, Status = "PENDIENTE", CreatedBy = "seed" };
        ctx.TripAdvanceRequests.AddRange(adv1, adv2);
        await ctx.SaveChangesAsync();

        var fleetSvc = new FleetMasterService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance, Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(), Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await fleetSvc.ReassignUnitBaseWave04Async(CompanyOne, new ReassignUnitBaseWave04Request(unit.Id, null))).Error
            .Should().Be("Primero debe seleccionar una base.");
        (await fleetSvc.ReassignUnitBaseWave04Async(CompanyOne, new ReassignUnitBaseWave04Request(unit.Id, obase.Id))).Value!.Message
            .Should().Be("Se ha reasignado la unidad");
        (await fleetSvc.GetUnitsMasterBrowserWave04Async(CompanyOne)).Value!.Should().HaveCount(1);
        (await fleetSvc.GetUnreleasedUnitsHoldsWave04Async(CompanyOne)).Value!.Should().HaveCount(1);
        (await fleetSvc.GetUnitAdditionalInsurancesWave04Async(CompanyOne)).Value!.Should().HaveCount(1);
        (await fleetSvc.GetUnitTollTagsWave04Async(CompanyOne)).Value!.Should().HaveCount(1);
        (await fleetSvc.GetIntermodalManeuverVouchersWave04Async(CompanyOne)).Value!.Should().HaveCount(1);

        (await fleetSvc.ToggleVinBitacoraLinkWave04Async(CompanyOne, new ToggleVinBitacoraLinkWave04Request(vinLink.Id, false, null))).Value!.Status.Should().Be("DESLIGADO");
        (await fleetSvc.ToggleVinBitacoraLinkWave04Async(CompanyOne, new ToggleVinBitacoraLinkWave04Request(vinLink.Id, true, 505))).Value!.BitacoraId.Should().Be(505);
        (await fleetSvc.UpdatePreBitacoraVinWave04Async(CompanyOne, new UpdatePreBitacoraVinWave04Request(vinBilled.Id, null, null, MarkDeleted: true))).Error
            .Should().Be("El VIN ya se encuentra facturado y no puede ser eliminado.");
        (await fleetSvc.UpdatePreBitacoraVinWave04Async(CompanyOne, new UpdatePreBitacoraVinWave04Request(vinFree.Id, 1950m, 77, MarkDeleted: false))).Value!.WeightKg.Should().Be(1950m);
        (await fleetSvc.GetVinDistributorAddressesWave04Async(CompanyOne, "Leon")).Value!.Should().HaveCount(1);
        var vinCounters = await fleetSvc.GetPendingVinBillingCountersWave04Async(CompanyOne);
        vinCounters.Value!.PendingBillingCount.Should().Be(2);
        vinCounters.Value.PendingTariffCount.Should().Be(1);

        var apSvc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await apSvc.DecideVendorInvoiceValidationWave04Async(CompanyOne, new DecideVendorInvoiceValidationWave04Request(apInv.Id, "AUTHORIZE", ""))).Error
            .Should().Be("Favor de registrar comentarios antes de realizar una acción.");
        (await apSvc.DecideVendorInvoiceValidationWave04Async(CompanyOne, new DecideVendorInvoiceValidationWave04Request(apInv.Id, "AUTHORIZE", "XML verificado"))).Value!.NewStatus.Should().Be("AUTORIZADA");

        var poSvc = new PurchaseOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<PurchaseOrderService>.Instance);
        (await poSvc.DecideQuoteExpirationWave04Async(CompanyOne, new DecideQuoteExpirationWave04Request(pReq.Id, "AUTHORIZE"))).Value!.Message.Should().Be("Autorizado.");

        var tripSvc = new TripAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);
        (await tripSvc.ProcessViaticosBulkActionWave04Async(CompanyOne, new ViaticosBulkActionWave04Request([], "AUTHORIZE"))).Error
            .Should().Be("No hay Registros Seleccionados.");
        (await tripSvc.MergeViaticosRequestsWave04Async(CompanyOne, new MergeViaticosRequestsWave04Request(adv1.Id, [adv2.Id]))).IsSuccess.Should().BeTrue();
        (await tripSvc.GetViaticosBrowserWave04Async(CompanyOne, "PENDING_VOUCHING")).Value!.NetBalance.Should().Be(1300m);
    }
}
