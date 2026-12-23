using System;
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
using Xunit;

namespace Vortex.Tests.Features;

public class Wave13LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave13Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2216ToL2348_DispatchYardOrdersCommercialAndWorkshop_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-1301", "FULL", "MTY", "NLD");
        ctx.AssignmentOrders.Add(order);
        var fOrder = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-1301", OriginLocationName = "MTY", DestinationLocationName = "NLD", CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(fOrder);
        var agr = new CommercialAgreement
        {
            CompanyId = CompanyOne,
            AgreementFolio = "CONV-1301",
            CustomerId = 1,
            CustomerName = "Cliente 13",
            CustomerRfc = "CLI130101AAA",
            Currency = "MXN",
            Status = "ACTIVO",
            EffectiveStartDateUtc = now,
            EffectiveEndDateUtc = now.AddYears(1),
            CreatedBy = "seed"
        };
        ctx.CommercialAgreements.Add(agr);
        var appt = new WorkshopAppointment
        {
            CompanyId = CompanyOne,
            AppointmentFolio = "CIT-1301",
            UnitId = 1,
            EconomicNumber = "U-13",
            ScheduledDateTimeUtc = now,
            Status = WorkshopAppointmentStatus.Programada,
            CreatedBy = "seed"
        };
        ctx.WorkshopAppointments.Add(appt);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. AssignmentOrders: trailer/team assign, departures-rev, tracking bitacora & close
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.AssignTrailerOrTeamWave13Async(CompanyOne, new AssignTrailerOrTeamWave13Request(CompanyOne, order.Id, 10, 20, "REM-1", "REM-2", true))).IsSuccess.Should().BeTrue();
        (await aoSvc.GetDeparturesAndRevWave13Async(CompanyOne, "ASIGNADA_PROPIETARIO", "BIT-1301")).Value.Should().ContainSingle(d => d.Folio == "BIT-1301");
        (await aoSvc.ManageTripTrackingBitacoraWave13Async(CompanyOne, new TripTrackingBitacoraWave13Request(CompanyOne, order.Id, "CIERRE", "CP-13", "ENTREGADO", now, true))).IsSuccess.Should().BeTrue();
        (await ctx.AssignmentOrders.FirstAsync(x => x.Id == order.Id)).Status.Should().Be("CERRADA");

        // 2. Yard: relocate VIN and yard services create/delete (plus YardAndGate delegation)
        var ymSvc = new YardManagementService(ctx, policy, tenant, NullLogger<YardManagementService>.Instance);
        (await ymSvc.RelocateVinInYardWave13Async(CompanyOne, new RelocateYardVinWave13Request(CompanyOne, "1VIN1300000000001", "B1", "F2", "C3"))).IsSuccess.Should().BeTrue();
        var ymGateSvc = new YardAndGateManagementService(ctx, policy, tenant, NullLogger<YardAndGateManagementService>.Instance);
        (await ymGateSvc.ManageYardServiceExecutionWave13Async(CompanyOne, new ManageYardServiceWave13Request(CompanyOne, 1, "U-13", "LAV", "Lavado Unidad", 2m, 250m, "Op Patio", "evidencia.jpg"))).IsSuccess.Should().BeTrue();
        var exec = await ctx.YardServiceExecutions.FirstAsync();
        exec.TotalCost.Should().Be(500m);
        (await ymSvc.ManageYardServiceExecutionWave13Async(CompanyOne, new ManageYardServiceWave13Request(CompanyOne, 1, "U-13", "LAV", "Lavado", 1m, 0m, null, null, true, exec.Id))).IsSuccess.Should().BeTrue();

        // 3. FreightOrders: pickup tracking, tariff charges IVA/Ret & delivery support docs
        var foSvc = new FreightOrderService(ctx, policy);
        (await foSvc.TrackFreightPickupWave13Async(CompanyOne, new FreightPickupTrackingWave13Request(CompanyOne, fOrder.Id, "PROGRAMA", now, "recoleccion.pdf", "Pallet", 5m, "OK"))).IsSuccess.Should().BeTrue();
        var tariff = await foSvc.ManageFreightTariffChargeWave13Async(CompanyOne, new ManageFreightTariffChargeWave13Request(CompanyOne, fOrder.Id, "UPSERT", "FLETE", "Flete Base", 10000m, 16m, 4m));
        tariff.Value!.VatAmount.Should().Be(1600m);
        tariff.Value.VatRetentionAmount.Should().Be(400m);
        tariff.Value.TotalAmount.Should().Be(11200m);
        (await foSvc.ManageDeliverySupportDocumentWave13Async(CompanyOne, new ManageDeliverySupportDocWave13Request(CompanyOne, fOrder.Id, "ADD", "POD", "pod.pdf", true, "Golpe menor"))).IsSuccess.Should().BeTrue();

        // 4. Commercial: quote route discount, suspend/reactivate agreement, tariffs & attachment
        var comSvc = new CommercialAgreementsPricingService(ctx, policy, NullLogger<CommercialAgreementsPricingService>.Instance);
        var qt = await comSvc.ManageQuoteRouteWave13Async(CompanyOne, new ManageQuoteRouteWave13Request(CompanyOne, 1, 1, "ADD", "MTY", "GDL", 5000m, 10m));
        qt.Value!.DiscountAmount.Should().Be(500m);
        qt.Value.Total.Should().Be(4500m);
        (await comSvc.SuspendOrReactivateAgreementWave13Async(CompanyOne, new SuspendOrReactivateAgreementWave13Request(CompanyOne, agr.Id, true, "Revision tarifas"))).IsSuccess.Should().BeTrue();
        (await ctx.CommercialAgreements.FirstAsync(a => a.Id == agr.Id)).Status.Should().Be("SUSPENDIDO");
        var agrTariff = await comSvc.ManageAgreementTariffWave13Async(CompanyOne, new ManageAgreementTariffWave13Request(CompanyOne, agr.Id, "R-MTY-GDL", "MTY", "GDL", "SENCILLO", 1000m, 16m, 4m));
        agrTariff.Value!.NetTotal.Should().Be(1120m);
        (await comSvc.AttachAgreementDocumentWave13Async(CompanyOne, new RegisterTypedAttachmentWave13Request(CompanyOne, agr.Id, "CARATULA", "caratula.pdf"))).IsSuccess.Should().BeTrue();

        // 5. Workshop: incident open/close + appointment trip authorization
        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.ManageMaintenanceIncidentWave13Async(CompanyOne, new ManageWorkshopIncidentWave13Request(CompanyOne, null, 1, "U-13", "FRENOS", "Fuga aire"))).IsSuccess.Should().BeTrue();
        var inc = await ctx.WorkshopMaintenanceIncidents.FirstAsync();
        (await wkSvc.ManageMaintenanceIncidentWave13Async(CompanyOne, new ManageWorkshopIncidentWave13Request(CompanyOne, inc.Id, 1, "U-13", "FRENOS", "Fuga", true, "Reparado"))).IsSuccess.Should().BeTrue();
        (await ctx.WorkshopMaintenanceIncidents.FirstAsync(i => i.Id == inc.Id)).Status.Should().Be("CERRADA");
        (await wkSvc.AuthorizeOrUpdateAppointmentTripWave13Async(CompanyOne, new AuthorizeWorkshopTripWave13Request(CompanyOne, appt.Id, true, "Apto"))).IsSuccess.Should().BeTrue();
    }
}
