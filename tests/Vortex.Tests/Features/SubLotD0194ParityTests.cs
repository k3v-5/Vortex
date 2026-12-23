using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Validators;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0194ParityTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static (Mock<ITenantContext> Tenant, Mock<ITenantPolicyProvider> Policy) CreateMocks(int companyId)
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns("TEST_USR");
        return (tenant, new Mock<ITenantPolicyProvider>());
    }

    [Fact]
    public async Task AbcRefaccionesAsociadasOrden_Should_AllowBlankExpiry_UppercaseObs_AndIsolateTenants()
    {
        using var db = CreateDb("D0194_Refacciones");
        var service = new ProcurementSupplierService(
            db, Mock.Of<ITenantPolicyProvider>(), NullLogger<ProcurementSupplierService>.Instance);

        var saved = await service.SaveProductQuotationLegacyAsync(7, new SaveProductSupplierQuotationLegacyRequest(
            0, 15, 204, 1250.75m, "MXN", "Balata freno trasera", "2026-06-01", "", "entrega urgente en taller", "ORD_USR", 7), "ORD_USR");

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Observaciones.Should().Be("ENTREGA URGENTE EN TALLER");
        saved.Value.Message.Should().Be($"Cotizacion {saved.Value.Id} Guardada");

        var list7 = await service.GetProductQuotationsLegacyAsync(7, 204);
        list7.Value.Should().ContainSingle(x => x.IdProveedor == 15 && x.Precio == 1250.75m);

        var list8 = await service.GetProductQuotationsLegacyAsync(8, 204);
        list8.Value.Should().BeEmpty();

        var deleted = await service.DeleteProductQuotationLegacyAsync(7, saved.Value.Id, "ORD_USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue eliminado!.");
    }

    [Fact]
    public async Task AbcRelacionEjecutivos_Should_BlockDuplicates_FilterAndSoftDelete()
    {
        using var db = CreateDb("D0194_RelacionEjecutivos");
        var (tenant, policy) = CreateMocks(11);
        db.Employees.Add(new Employee(101, "EMP-101", "Laura Méndez", "MEML900101AAA", "MEML900101MDFNNN01", "EJECUTIVO", null, 11));
        db.Customers.Add(new Customer(201, 11, "CLI-201", "Logística del Sur S.A.", "LogiSur", "c@logisur.test", "5550001122"));
        db.Customers.Add(new Customer(202, 12, "CLI-202", "Carga Norte S.A.", "CargaNorte", "c@cn.test", "5550003344"));
        db.SystemUsers.Add(new SystemUser(301, "lmendez", "l@vortex.test", "Laura Méndez", "hash", 11));
        db.CommercialAgreementStretches.Add(new CommercialAgreementStretch { Id = 401, CompanyId = 11, CommercialAgreementB1ProfileId = 1, StretchId = 1, StretchName = "MEX-MTY" });
        await db.SaveChangesAsync();

        var service = new CommercialChannelsExecutiveService(db, policy.Object, tenant.Object);

        var stretches = await service.GetExecutiveStretchOptionsAsync(11);
        stretches.Value.Should().ContainSingle(s => s.StretchName == "MEX-MTY");

        var created = await service.SaveExecutiveRelationshipLegacyAsync(11,
            new SaveAccountExecutiveLegacyRequest(0, 11, 101, 301, 201, 401, 8.5m), "ADM");
        created.IsSuccess.Should().BeTrue();
        created.Value!.ExecutiveName.Should().Be("Laura Méndez");
        created.Value.ClientBusinessName.Should().Be("LogiSur");

        var duplicate = await service.SaveExecutiveRelationshipLegacyAsync(11,
            new SaveAccountExecutiveLegacyRequest(0, 11, 101, 301, 201, 401, 10m), "ADM");
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Be("La Relación Trabajador-Cliente que ha elegido ya existe en la base de datos");

        var listOtherTenant = await service.ListExecutiveRelationshipsLegacyAsync(12, null);
        listOtherTenant.Value.Should().BeEmpty();

        var deleted = await service.DeleteExecutiveRelationshipLegacyAsync(11, created.Value.Id, "ADM");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado.");

        var missingDelete = await service.DeleteExecutiveRelationshipLegacyAsync(11, created.Value.Id, "ADM");
        missingDelete.IsSuccess.Should().BeFalse();
        missingDelete.Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
    }

    [Fact]
    public async Task AbcReportarIncidencias_Should_ValidateTypeAttachmentsAndClosingComments()
    {
        using var db = CreateDb("D0194_Incidencias");
        var (tenant, policy) = CreateMocks(15);
        db.Units.Add(new Unit(10, "U-101", "VIN101", "PLK101", "KENWORTH", 2023, "TRACTO", 15));
        db.Employees.Add(new Employee(20, "OP-20", "Carlos Ruiz", "RUIC850101AAA", "RUIC850101HDFNNN02", "OPERADOR", "LIC20", 15));
        var order = new AssignmentOrder(30, 15, "OA", "OA-0030", "SENCILLO", "CDMX", "QRO");
        order.AssignResources(10, 20);
        db.AssignmentOrders.Add(order);
        db.OperationsIncidentCatalogItems.Add(new OperationsIncidentCatalogItem { CompanyId = 15, Name = "Retraso Carga" });
        db.IncidentAgreementCatalogs.Add(new IncidentAgreementCatalog { CompanyId = 15, Name = "Sin Penalización" });
        db.TripIncidentTypeCatalogs.Add(new TripIncidentTypeCatalog { Id = 3, CompanyId = 15, TypeCode = "DEM", TypeName = "Demora en Patio" });
        await db.SaveChangesAsync();

        var service = new TripOperationalIncidentService(db, tenant.Object, policy.Object, NullLogger<TripOperationalIncidentService>.Instance);

        var catalogs = await service.GetLegacyIncidentCatalogsAsync(15);
        catalogs.Value!.TrafficIncidentTypes.Should().ContainSingle(x => x.Name == "Demora en Patio");

        var bitacora = await service.GetBitacoraSummaryForIncidentAsync(15, 30, true, "MON1");
        bitacora.Value!.UnitEconomicNumber.Should().Be("U-101");
        bitacora.Value.OperatorFullName.Should().Be("Carlos Ruiz");
        bitacora.Value.FollowUpNote.Should().Contain("MON1");

        var missingType = await service.SaveLegacyIncidentAsync(15,
            new SaveLegacyTripIncidentRequest(0, 15, 30, 30, 20, null, 10, "U-101", "TRACTO", 20, "Carlos Ruiz", 1, "Motor", 2, "Banda", "Obs", "RH", 1, "Retraso Carga", 2, 0, "Patio QRO", "Desc", null), "MON1");
        missingType.IsSuccess.Should().BeFalse();
        missingType.Error.Should().Be("Es necesario seleccionar un Tipo de Incidencia");

        var saved = await service.SaveLegacyIncidentAsync(15,
            new SaveLegacyTripIncidentRequest(0, 15, 30, 30, 20, null, 10, "U-101", "TRACTO", 20, "Carlos Ruiz", 1, "Motor", 2, "Banda", "Obs", "RH", 1, "Retraso Carga", 2, 3, "Patio QRO", "Demora documentada", null), "MON1");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("El registro fue guardado exitosamente!.");

        var badExt = await service.UploadLegacyIncidentAttachmentAsync(15, saved.Value.Id,
            new UploadIncidentDocumentAttachmentRequest(15, "script.exe", "application/octet-stream", 1024), "MON1");
        badExt.IsSuccess.Should().BeFalse();
        badExt.Error.Should().Be("Solo se permiten archivos PDF o imágenes (JPG, JPEG, PNG).");

        var okDoc = await service.UploadLegacyIncidentAttachmentAsync(15, saved.Value.Id,
            new UploadIncidentDocumentAttachmentRequest(15, "evidencia.pdf", "application/pdf", 2048), "MON1");
        okDoc.IsSuccess.Should().BeTrue();
        okDoc.Value!.Message.Should().Be("Archivo cargado correctamente.");
        okDoc.Value.ContentSha256.Should().NotBeNullOrWhiteSpace();

        var delDoc = await service.DeleteLegacyIncidentAttachmentAsync(15, saved.Value.Id, okDoc.Value.Id, "MON1");
        delDoc.Value.Should().Be("Archivo eliminado correctamente.");

        var emptyClose = await service.SaveIncidentClosingCommentsAsync(15, saved.Value.Id, new SaveIncidentClosingCommentRequest(15, "   "), "MON1");
        emptyClose.IsSuccess.Should().BeFalse();
        emptyClose.Error.Should().Be("Favor de capturar el comentario.");

        var closed = await service.SaveIncidentClosingCommentsAsync(15, saved.Value.Id, new SaveIncidentClosingCommentRequest(15, "Solución liberada en sitio"), "MON1");
        closed.IsSuccess.Should().BeTrue();
        closed.Value!.Message.Should().Be("Comentarios Guardados.");

        var closingStatus = await service.GetIncidentClosingCommentsAsync(15, saved.Value.Id);
        closingStatus.Value!.AlreadyHasComment.Should().BeTrue();
        closingStatus.Value.Message.Should().Be("La incidencia seleccionada ya tiene comentarios de cierre.");

        var delInc = await service.DeleteLegacyIncidentAsync(15, saved.Value.Id, "MON1");
        delInc.Value.Should().Be("El registro fue eliminado exitosamente!.");
    }

    [Fact]
    public async Task AbcReportarIncidenciasCliente_Should_Validate24HourBoundAndManageCrud()
    {
        using var db = CreateDb("D0194_IncidenciasCliente");
        var (tenant, policy) = CreateMocks(21);
        var clientIncidentType = new ClientOperationalIncidentTypeRecord { CompanyId = 21, Code = "C5", Description = "Falta de Sello" };
        db.ClientOperationalIncidentTypes.Add(clientIncidentType);
        db.Employees.Add(new Employee(11, "E11", "Ana Torres", "TORA910101AAA", "TORA910101MDFNNN01", "OPERADOR", null, 21));
        db.Customers.Add(new Customer(31, 21, "C31", "Industrias Alfa", "Alfa", "a@alfa.test", "5551112233"));
        db.Units.Add(new Unit(41, "U-410", "VIN41", "PLK41", "FREIGHTLINER", 2024, "TRACTO", 21));
        await db.SaveChangesAsync();

        var service = new TripOperationalIncidentService(db, tenant.Object, policy.Object, NullLogger<TripOperationalIncidentService>.Instance);

        var badHour = await service.SaveClientIncidentReportLegacyAsync(21,
            new SaveClientIncidentReportLegacyRequest(0, 21, 11, null, DateTime.UtcNow, 24, 15, 11, null, 31, null, 41, null, "Obs", "Inc", clientIncidentType.Id), "USR");
        badHour.IsSuccess.Should().BeFalse();
        badHour.Error.Should().Be("La hora no puede ser mayor a 23:59");

        var saved = await service.SaveClientIncidentReportLegacyAsync(21,
            new SaveClientIncidentReportLegacyRequest(0, 21, 11, null, DateTime.UtcNow, 23, 59, 11, null, 31, null, 41, null, "Sin novedad", "Sello roto en andén", clientIncidentType.Id), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Incidencia guardada correctamente.");
        saved.Value.ClientName.Should().Be("Alfa");
        saved.Value.UnitCode.Should().Be("U-410");

        var types = await service.GetClientIncidentTypesLegacyAsync(21);
        types.Value.Should().ContainSingle(t => t.Description == "Falta de Sello");

        var del = await service.DeleteClientIncidentReportLegacyAsync(21, saved.Value.Id, "USR");
        del.Value.Should().Be("Incidencia eliminada correctamente.");
    }

    [Fact]
    public async Task AbcReporteadorGenerico_Should_ValidateProcAndPreserveOrderedParameters()
    {
        using var db = CreateDb("D0194_Reporteador");
        var (tenant, policy) = CreateMocks(33);
        var service = new AutomatedReportsBiService(
            db, policy.Object, tenant.Object, NullLogger<AutomatedReportsBiService>.Instance,
            new CreateAutomatedReportScheduleRequestValidator(), new EnqueueAsyncReportRequestValidator(),
            new CreateGraphicDashboardGroupRequestValidator(), new CreateGraphicDashboardItemRequestValidator(),
            new CreateAnalyticsMetricRequestValidator(), new QueueNotificationMessageRequestValidator(),
            new ExecuteBiInsightQueryRequestValidator());

        var badProc = await service.SaveGenericReportLegacyAsync(33,
            new SaveGenericReportLegacyRequest(0, 33, "Hack", "Hack", "stp_Ok; DROP TABLE e_Empresa"), "BI_USR");
        badProc.IsSuccess.Should().BeFalse();

        var created = await service.SaveGenericReportLegacyAsync(33,
            new SaveGenericReportLegacyRequest(0, 33, "Utilidad Ruta", "Reporte de Utilidad por Ruta", "usp_Rep_UtilidadRuta", null, true, false), "BI_USR");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Reporte generado correctamente.");

        var updatedParams = await service.UpdateGenericReportParamsLegacyAsync(33, created.Value.Id,
            new UpdateGenericReportParamsRequest(33, "@FechaFin, @FechaInicio, @FechaFin, @IdEmpresa", "ImporteTotal, Kilometros", "SaldoInicial", "", true, "InternalId"), "BI_USR");
        updatedParams.IsSuccess.Should().BeTrue();
        updatedParams.Value!.ParametersList.Should().Be("@FechaFin,@FechaInicio,@IdEmpresa");
        updatedParams.Value.SumEndFields.Should().Be("ImporteTotal,Kilometros");

        var meta = await service.InspectProcedureSignatureSafeAsync(33, "usp_Rep_UtilidadRuta");
        meta.IsSuccess.Should().BeTrue();
        meta.Value!.ExistsInCatalog.Should().BeTrue();
        meta.Value.DetectedParameters.Should().ContainInOrder("@FechaFin", "@FechaInicio", "@IdEmpresa");

        var del = await service.DeleteGenericReportLegacyAsync(33, created.Value.Id, "BI_USR");
        del.Value.Should().Be("Reporte eliminado correctamente.");
    }

    [Fact]
    public async Task AbcReporteColocacionDeEquipo_Should_ValidateOriginDestLookupUnitAndCalculateTariff()
    {
        using var db = CreateDb("D0194_Colocacion");
        var (_, policy) = CreateMocks(45);
        var baseMex = new OperatingBase { CompanyId = 45, Code = "MEX", Name = "Base México" };
        db.OperatingBases.Add(baseMex);
        db.GeographicLocalityLegacyRecords.Add(new GeographicLocalityLegacyRecord { Id = 2, CompanyId = 45, LocalityName = "Monterrey" });
        db.Customers.Add(new Customer(50, 45, "C50", "Femsa Logística", "FEMSA", "ops@femsa.test", "5552223344"));
        db.Units.Add(new Unit(60, "E-900", "VIN900", "PLK900", "VOLVO", 2024, "TRACTO", 45));
        db.Employees.Add(new Employee(70, "OP-70", "Jorge Vega", "VEGJ880101AAA", "VEGJ880101HDFNNN01", "OPERADOR", "LIC70", 45));
        var oa = new AssignmentOrder(80, 45, "OA", "OA-80", "SENCILLO", "Base México", "Monterrey");
        oa.AssignResources(60, 70);
        db.AssignmentOrders.Add(oa);
        db.CommercialAgreementPricings.Add(new CommercialAgreementPricing
        {
            CompanyId = 45, ClientBeneficiaryId = 50, ClientName = "FEMSA", RouteDescription = "Base México - Monterrey", AgreedBaseRateMxn = 18500m, IsActive = true
        });
        await db.SaveChangesAsync();

        var service = new TrafficControlAndTripTrackingService(db, policy.Object, NullLogger<TrafficControlAndTripTrackingService>.Instance);

        var lookups = await service.GetPlacementLookupsLegacyAsync(45, 50);
        lookups.Value!.CustomerName.Should().Be("FEMSA");
        lookups.Value.Origins.Should().ContainSingle(o => o.Name == "Base México");
        lookups.Value.Destinations.Should().ContainSingle(d => d.Name == "Monterrey");

        var unitFound = await service.FindUnitForPlacementLegacyAsync(45, "E-900");
        unitFound.Value!.Found.Should().BeTrue();
        unitFound.Value.OperatorName.Should().Be("Jorge Vega");

        var unitMissing = await service.FindUnitForPlacementLegacyAsync(45, "NO-EXISTE");
        unitMissing.Value!.Found.Should().BeFalse();

        var badOrigin = await service.SavePlacementLegacyAsync(45,
            new SaveEquipmentPlacementLegacyRequest(0, 45, 50, null, 0, null, 2, null, 60, "E-900", "REM-1", 70, null, null, null, null, "MXN", "Obs"), "TRAF");
        badOrigin.IsSuccess.Should().BeFalse();
        badOrigin.Error.Should().Be("Por favor seleccione un Origen válido.");

        var badDest = await service.SavePlacementLegacyAsync(45,
            new SaveEquipmentPlacementLegacyRequest(0, 45, 50, null, baseMex.Id, null, 0, null, 60, "E-900", "REM-1", 70, null, null, null, null, "MXN", "Obs"), "TRAF");
        badDest.IsSuccess.Should().BeFalse();
        badDest.Error.Should().Be("Por favor seleccione un Destino válido.");

        var saved = await service.SavePlacementLegacyAsync(45,
            new SaveEquipmentPlacementLegacyRequest(0, 45, 50, null, baseMex.Id, null, 2, null, 60, "E-900", "REM-1", 70, "Jorge Vega", null, null, null, "MXN", "Colocación patio cliente"), "TRAF");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.TariffAmount.Should().Be(18500m);
        saved.Value.Message.Should().Be("El registro fue guardado con éxito.");

        var deleted = await service.DeletePlacementLegacyAsync(45, saved.Value.Id, "TRAF");
        deleted.Value.Should().Be("Registro Eliminado Correctamente.");
    }
}
