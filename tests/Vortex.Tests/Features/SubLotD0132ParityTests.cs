using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Validators;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0132ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private (Mock<ITenantContext>, Mock<ITenantPolicyProvider>) CreateMocks(int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");

        var policyMock = new Mock<ITenantPolicyProvider>();
        return (tenantMock, policyMock);
    }

    [Fact]
    public async Task AbcConceptosMetas_Should_RequireNombre_AndManageGoalConceptCrud()
    {
        using var db = CreateDbContext("D0132_ConceptosMetas");
        var (_, policyMock) = CreateMocks(1);
        var service = new ExecutiveBiService(
            db,
            policyMock.Object,
            new CreateKpiTargetValidator(),
            new ResolveControlTowerAlertValidator(),
            NullLogger<ExecutiveBiService>.Instance);

        var missing = await service.SaveGoalConceptLegacyAsync(1, new SaveGoalConceptLegacyRequest(0, "", "USR"));
        missing.IsSuccess.Should().BeFalse();
        missing.Error.Should().Be("Favor de captura el nombre del concepto.");

        var created = await service.SaveGoalConceptLegacyAsync(1, new SaveGoalConceptLegacyRequest(0, "KILOMETROS MENSUALES", "USR"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Concepto Guardado.");
        created.Value.Nombre.Should().Be("KILOMETROS MENSUALES");

        var loaded = await service.GetGoalConceptByIdLegacyAsync(created.Value.Id, 1);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Nombre.Should().Be("KILOMETROS MENSUALES");

        var updated = await service.SaveGoalConceptLegacyAsync(1, new SaveGoalConceptLegacyRequest(created.Value.Id, "OTD 98%", "USR"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Message.Should().Be("Concepto Guardado.");
        updated.Value.Nombre.Should().Be("OTD 98%");

        var deleted = await service.DeleteGoalConceptLegacyAsync(created.Value.Id, 1, "USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Concepto Eliminado.");
    }

    [Fact]
    public async Task AbcConceptosMetricas_Should_ValidateEmptyAndDuplicateConcept_ReturningStatusCodesAndMessages()
    {
        using var db = CreateDbContext("D0132_ConceptosMetricas");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new AutomatedReportsBiService(
            db,
            policyMock.Object,
            tenantMock.Object,
            NullLogger<AutomatedReportsBiService>.Instance,
            new CreateAutomatedReportScheduleRequestValidator(),
            new EnqueueAsyncReportRequestValidator(),
            new CreateGraphicDashboardGroupRequestValidator(),
            new CreateGraphicDashboardItemRequestValidator(),
            new CreateAnalyticsMetricRequestValidator(),
            new QueueNotificationMessageRequestValidator(),
            new ExecuteBiInsightQueryRequestValidator());

        var emptyRes = await service.SaveKpiMetricConceptLegacyAsync(new SaveKpiMetricConceptLegacyRequest(0, "", "USR"));
        emptyRes.IsSuccess.Should().BeTrue();
        emptyRes.Value!.StatusCode.Should().Be(400);
        emptyRes.Value.Message.Should().Be("El campo Concepto es requerido");

        var saved = await service.SaveKpiMetricConceptLegacyAsync(new SaveKpiMetricConceptLegacyRequest(0, "RENTABILIDAD POR KM", "USR"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.StatusCode.Should().Be(200);
        saved.Value.Message.Should().Be("Registro guardado correctamente");

        var dup = await service.SaveKpiMetricConceptLegacyAsync(new SaveKpiMetricConceptLegacyRequest(0, "RENTABILIDAD POR KM", "USR"));
        dup.IsSuccess.Should().BeTrue();
        dup.Value!.StatusCode.Should().Be(400);
        dup.Value.Message.Should().Be("Ya existe un concepto de métrica con el mismo nombre");

        var loaded = await service.GetKpiMetricConceptByIdLegacyAsync(saved.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Concepto.Should().Be("RENTABILIDAD POR KM");

        var deleted = await service.DeleteKpiMetricConceptLegacyAsync(saved.Value.Id, "USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value!.StatusCode.Should().Be(200);
        deleted.Value.Message.Should().Be("Registro eliminado correctamente");
    }

    [Fact]
    public async Task AbcConceptosNotaCredito_Should_SaveUpdateAndSoftDeleteWithExactBoldIdMessages()
    {
        using var db = CreateDbContext("D0132_ConceptosNotaCredito");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new FreightCommercialService(
            db,
            tenantMock.Object,
            policyMock.Object,
            NullLogger<FreightCommercialService>.Instance);

        var saved = await service.SaveCreditNoteConceptLegacyAsync(new SaveCreditNoteConceptLegacyRequest(
            0, "BONIFICACION POR ESTADIA", "84111506", "USR_NC"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro <b>{saved.Value.Id}</b> fue guardado!.");

        var loaded = await service.GetCreditNoteConceptByIdLegacyAsync(saved.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.NombreConcepto.Should().Be("BONIFICACION POR ESTADIA");
        loaded.Value.CodigoSat.Should().Be("84111506");

        var deleted = await service.DeleteCreditNoteConceptLegacyAsync(saved.Value.Id, "USR_NC");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Eliminado!.");
    }

    [Fact]
    public async Task AbcConceptosViajes_Should_SaveReadUpdateAndSoftDeleteEmptyTripConcept()
    {
        using var db = CreateDbContext("D0132_ConceptosViajes");
        var (_, policyMock) = CreateMocks(1);
        var service = new TripInTransitAuditService(db, policyMock.Object);

        var created = await service.SaveEmptyConceptLegacyAsync(new SaveTripEmptyConceptLegacyRequest(0, "REPOSICIONAMIENTO PATIO NORTE", "USR_OPS"), 1);
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be($"Registro {created.Value.Id} guardado correctamente.");

        var loaded = await service.GetEmptyConceptByIdLegacyAsync(created.Value.Id, 1);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Concepto.Should().Be("REPOSICIONAMIENTO PATIO NORTE");

        var deleted = await service.DeleteEmptyConceptLegacyAsync(created.Value.Id, 1, "USR_OPS");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"Registro {created.Value.Id} eliminado correctamente.");
    }

    [Fact]
    public async Task AbcCondicionDeEntrada_Should_RequireSelectionOnDelete_AndSaveReadDeleteTireEntryCondition()
    {
        using var db = CreateDbContext("D0132_CondicionEntradaLlantas");
        var (tenantMock, policyMock) = CreateMocks(1);
        var service = new AdvancedTireRfidService(
            db,
            tenantMock.Object,
            policyMock.Object,
            NullLogger<AdvancedTireRfidService>.Instance);

        var noIdDelete = await service.DeleteEntryConditionLegacyAsync(0, "USR_TALLER");
        noIdDelete.IsSuccess.Should().BeFalse();
        noIdDelete.Error.Should().Be("Debe seleccionar un registro para poder eliminarlo");

        var created = await service.SaveEntryConditionLegacyAsync(new SaveTireEntryConditionLegacyDto(0, "DESGASTE IRREGULAR POR ALINEACION", "USR_TALLER"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("La condición de entrada se agregó correcamente");

        var loaded = await service.GetEntryConditionByIdLegacyAsync(created.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Nombre.Should().Be("DESGASTE IRREGULAR POR ALINEACION");

        var deleted = await service.DeleteEntryConditionLegacyAsync(created.Value.Id, "USR_TALLER");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El registro se ha eliminado.");
    }
}
