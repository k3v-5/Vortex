using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave15LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave15Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1262ToL1297_CartaPortePettyCashTripViaticosWorkshopFleet_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var cp = new CartaPorte31Comprobante { CompanyId = CompanyOne, Folio = "CP-15", CustomerId = 1, CustomerRfc = "CLI850101AAA", CustomerLegalName = "Cliente 15", CreatedBy = "seed" };
        ctx.CartaPorteComprobantes.Add(cp);
        var pcTx = new PettyCashTransaction { CompanyId = CompanyOne, PettyCashFundId = 1, TransactionFolio = "CC-15", BeneficiaryName = "Juan", ConceptDescription = "Peaje", Subtotal = 200m, CreatedBy = "seed" };
        ctx.PettyCashTransactions.Add(pcTx);
        var adv = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = "VIA-15", EmployeeId = 1, EmployeeFullName = "Pedro", RequestedAmount = 1000m, CreatedBy = "seed" };
        ctx.TravelExpenseAdvances.Add(adv);
        ctx.WorkshopAppointments.Add(new WorkshopAppointment { CompanyId = CompanyOne, AppointmentFolio = "CIT-15", UnitId = 1, EconomicNumber = "U-15", ScheduledDateTimeUtc = DateTime.UtcNow, CreatedBy = "seed" });
        ctx.Units.Add(new Unit(0, "U-15", "1VIN1500000000001", "P-15", "KENWORTH", 2025, "PROPIA", CompanyOne));
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Carta Porte manage (download format + cancel SAT reason)
        var cpSvc = new CfdiCartaPorteService(ctx, policy);
        (await cpSvc.ManageCartaPorteWave15Async(CompanyOne, new CartaPorteManageWave15Request(CompanyOne, cp.Id, "DOWNLOAD_PDF"))).Value!.DownloadFormat.Should().Be("PDF");
        (await cpSvc.ManageCartaPorteWave15Async(CompanyOne, new CartaPorteManageWave15Request(CompanyOne, cp.Id, "CANCEL", "02"))).Value!.Status.Should().Be("Cancelado");

        // 2. Petty cash voucher & close
        var pcSvc = new PettyCashService(ctx, policy);
        (await pcSvc.AttachPettyCashVoucherOrCloseWave15Async(CompanyOne, new PettyCashVoucherAttachWave15Request(CompanyOne, pcTx.Id, "ticket15.pdf", "F-15", true, "Cierre"))).IsSuccess.Should().BeTrue();
        (await ctx.PettyCashEvidenceAttachments.FirstAsync()).Status.Should().Be("CERRADA");

        // 3. Trip advance viatico voucher tax math
        var taSvc = new TripAdvanceService(ctx, policy, Microsoft.Extensions.Logging.Abstractions.NullLogger<TripAdvanceService>.Instance);
        (await taSvc.AttachViaticoVoucherWave15Async(CompanyOne, new ViaticoVoucherAttachWave15Request(CompanyOne, adv.Id, "HOSPEDAJE", "H-15", 1000m, 16m))).IsSuccess.Should().BeTrue();
        (await ctx.TravelExpenseAdvances.FirstAsync(a => a.Id == adv.Id)).TotalVoucherExpenses.Should().Be(1160m);

        // 4. Workshop appointments dashboard & Fleet yard summary
        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.GetWorkshopAppointmentsDashboardWave15Async(CompanyOne)).Value!.OpenAppointmentsCount.Should().Be(1);

        var flSvc = new FleetMasterService(ctx, policy, tenant, Microsoft.Extensions.Logging.Abstractions.NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.CreateUnitRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.UpdateUnitRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.CreateCompanyRequest>>(),
            Mock.Of<IValidator<Vortex.Application.Features.FleetMaster.DTOs.UpdateCompanyRequest>>());
        (await flSvc.GetYardPortalSummaryWave15Async(CompanyOne)).Value!.TotalUnits.Should().Be(1);
    }
}
