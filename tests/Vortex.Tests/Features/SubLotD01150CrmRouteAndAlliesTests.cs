using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01150CrmRouteAndAlliesTests
{
    private static (VortexDbContext Db, CommercialAgreementsPricingService Service) CreateSut()
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01150_Comm_{Guid.NewGuid():N}")
            .Options);

        var service = new CommercialAgreementsPricingService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<CommercialAgreementsPricingService>.Instance);

        return (db, service);
    }

    [Fact]
    public async Task L783_CrmContacts_ShouldSaveContactManageTasksNotesAndSoftDelete()
    {
        var (_, service) = CreateSut();

        var contact = await service.SaveCrmContactLegacyAsync(
            new SaveCrmContactDirectoryLegacyRequest(1, null, 10, "Aceros Norte", 2, "Planta 1", "Ana Torres", "COMERCIAL", "ana@aceros.test", "8180001122", "Ejecutivo 1", "FTL", "vendedor"));
        contact.IsSuccess.Should().BeTrue();

        var task = await service.CreateCrmContactTaskOrNoteLegacyAsync(
            new CreateCrmContactTaskOrNoteLegacyRequest(1, contact.Value!.Id, "TAREA", "Cotizar ruta MTY-LAREDO", DateTime.UtcNow.AddDays(1), "Zoom", "vendedor"));
        task.IsSuccess.Should().BeTrue();
        task.Value!.Status.Should().Be("ACTIVO");

        var closed = await service.CloseCrmContactTaskLegacyAsync(
            new CloseCrmContactTaskLegacyRequest(1, task.Value.Id, 45, "Propuesta enviada", 2, "vendedor"));
        closed.IsSuccess.Should().BeTrue();
        closed.Value!.Status.Should().Be("CERRADA");
        closed.Value.AttachmentCount.Should().Be(2);

        var note = await service.CreateCrmContactTaskOrNoteLegacyAsync(
            new CreateCrmContactTaskOrNoteLegacyRequest(1, contact.Value.Id, "NOTA", "Cliente solicita tarifa 53 pies", null, null, "vendedor"));
        note.IsSuccess.Should().BeTrue();

        var deleted = await service.DeleteCrmContactLegacyAsync(1, contact.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L786_AgreementRouteDetails_ShouldEnforceUnstampedLockEvidenceRuleReorderAndCashTolls()
    {
        var (_, service) = CreateSut();

        // Blocked when unstamped orders exist
        var locked = await service.AddAgreementRouteSegmentLegacyAsync(
            new AddAgreementRouteSegmentLegacyRequest(1, 500, null, 10, "MTY", "SLW", "CARGADO", "SENCILLO", null, 85m, 120m, false, false, false, 0, true, false, "tester"));
        locked.IsSuccess.Should().BeFalse();
        locked.ErrorCode.Should().Be("UNSTAMPED_ORDERS_LOCK");
        locked.Error.Should().Be("No es posible modificar los tramos del convenio ya que tiene pedidos sin timbrar");

        // Blocked when confirmed empty segment lacks evidence
        var noEvidence = await service.AddAgreementRouteSegmentLegacyAsync(
            new AddAgreementRouteSegmentLegacyRequest(1, 500, null, 10, "MTY", "SLW", "VACIO", "SENCILLO", null, 85m, 120m, false, false, true, 0, false, false, "tester"));
        noEvidence.IsSuccess.Should().BeFalse();
        noEvidence.ErrorCode.Should().Be("EVIDENCE_REQUIRED");
        noEvidence.Error.Should().Be("Evidencias son obligatorias para Tramos confirmados");

        // Add segment 1 (toll with agreement = true) & segment 2 at beginning (toll without agreement = false -> CashTolls)
        var s1 = await service.AddAgreementRouteSegmentLegacyAsync(
            new AddAgreementRouteSegmentLegacyRequest(1, 500, null, 10, "MTY", "SLW", "CARGADO", "SENCILLO", null, 100m, 200m, true, false, false, 0, false, false, "tester"));
        s1.IsSuccess.Should().BeTrue();

        var s2 = await service.AddAgreementRouteSegmentLegacyAsync(
            new AddAgreementRouteSegmentLegacyRequest(1, 500, null, 20, "NLD", "MTY", "VACIO", "SENCILLO", null, 220m, 350m, false, false, true, 1, false, true, "tester"));
        s2.IsSuccess.Should().BeTrue();
        s2.Value!.Segments.Should().HaveCount(2);
        s2.Value.Segments[0].SegmentId.Should().Be(20);
        s2.Value.TotalKilometers.Should().Be(320m);
        s2.Value.TotalTollsAmount.Should().Be(550m);
        s2.Value.CashTollsAmount.Should().Be(350m);

        // Move second segment UP
        var reordered = await service.ReorderAgreementRouteSegmentLegacyAsync(
            new ReorderAgreementRouteSegmentLegacyRequest(1, s2.Value.Segments[1].Id, "UP", "tester"));
        reordered.IsSuccess.Should().BeTrue();
        reordered.Value!.Segments[0].SegmentId.Should().Be(10);
    }

    [Fact]
    public async Task L787_AllyCarrierAgreements_ShouldUpsertAndFilterActive()
    {
        var (_, service) = CreateSut();

        var created = await service.UpsertAllyCarrierAgreementLegacyAsync(
            new UpsertAllyCarrierAgreementLegacyRequest(1, "ALI-001", "Transportes Aliado Sur", "CDMX", "GDL", "Caja Seca 53", 18500m, "MXN", DateTime.UtcNow, null, true, "comercial"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Status.Should().Be("VIGENTE");

        var list = await service.ListAllyCarrierAgreementsLegacyAsync(1, "Aliado", true);
        list.Value.Should().ContainSingle(x => x.AgreementCode == "ALI-001" && x.AgreedFreightRate == 18500m);
    }
}
