using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0198SeriesWorkshopSecurityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static ITenantContext CreateTenant(int companyId, string user = "AUDITOR_D0198")
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        mock.Setup(t => t.CurrentUser).Returns(user);
        return mock.Object;
    }

    private static WorkshopExternalServicesService CreateWorkshopService(VortexDbContext db, int companyId) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            CreateTenant(companyId),
            NullLogger<WorkshopExternalServicesService>.Instance,
            new CreateExternalRepairWorkOrderValidator(),
            new AuthorizeExternalWorkOrderValidator(),
            new CompleteExternalWorkOrderValidator(),
            new CreateShopBayAppointmentValidator(),
            new ConfirmShopBayAppointmentValidator(),
            new ReceiveUnitAtShopBayValidator(),
            new CreatePreventativeScheduleValidator(),
            new CreateMaintenanceTaskStandardValidator(),
            new CreateTaskRequiredSupplyValidator());

    [Fact]
    public async Task AbcSeries_Should_ValidateCfdiStampEligibility_DuplicateCode_RelatedCsv_LogoLifecycle_AndCascadeSoftDelete()
    {
        using var db = CreateDb("D0198_Series");
        var service = new BillingAndCfdiService(db, NullLogger<BillingAndCfdiService>.Instance);

        var templates = await service.GetDocumentSeriesTemplatesLegacyAsync();
        templates.IsSuccess.Should().BeTrue();
        templates.Value!.Should().Contain(t => t.SeriesType == "FACTURA" && t.SupportsDisableFiscalStamp);
        templates.Value!.Should().Contain(t => t.SeriesType == "NOMINA" && !t.SupportsDisableFiscalStamp);

        (await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "", "A", 1, null, 0, "", 1, false, false, false, false, 0, false, null, false, "U")))
            .Error.Should().Be("Debes seleccionar un tipo de serie.");

        (await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "FACTURA", "  ", 1, null, 0, "", 1, false, false, false, false, 0, false, null, false, "U")))
            .Error.Should().Be("Debes ingresar una serie valida.");

        (await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "FACTURA", "FA", -5, null, 0, "", 1, false, false, false, false, 0, false, null, false, "U")))
            .Error.Should().Be("Debes ingresar un valor numerico valido y positivo en Inicial.");

        (await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "NOMINA", "NM", 1, null, 0, "", 1, false, false, true, false, 0, false, null, false, "U")))
            .IsSuccess.Should().BeFalse();

        (await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "FACTURA", "FA", 1, null, 0, "", 1, false, false, false, false, 0, true, "  ", false, "U")))
            .Error.Should().Be("Debes ingresar las series relacionadas.");

        var saved = await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "factura", " fa ", 100, null, 1, "", 2, true, false, true, false, 1, true, " f1 , f2, F1 ", true, "USR_CFDI"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("El registro se guardo correctamente.");
        saved.Value.Series.SeriesType.Should().Be("FACTURA");
        saved.Value.Series.SeriesCode.Should().Be("FA");
        saved.Value.Series.CurrentNumber.Should().Be(100);
        saved.Value.Series.RelatedSeriesCsv.Should().Be("F1,F2");
        saved.Value.Series.DisableFiscalStamp.Should().BeTrue();
        saved.Value.Series.ExternalMaintenanceService.Should().BeTrue();

        var duplicate = await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 10, "FACTURA", "fa", 200, null, 1, "", 3, false, false, false, false, 0, false, null, false, "U"));
        duplicate.IsSuccess.Should().BeFalse();

        var otherTenant = await service.SaveDocumentSeriesLegacyAsync(new SaveDocumentFolioSeriesLegacyRequest(
            0, 20, "FACTURA", "fa", 1, null, 0, "", 1, false, false, false, false, 0, false, null, false, "U"));
        otherTenant.IsSuccess.Should().BeTrue();

        var badBase64 = await service.SaveDocumentSeriesLogoLegacyAsync(saved.Value.Id, new SaveDocumentFolioSeriesLogoLegacyRequest(10, "bad.png", "image/png", "%%%not-base64%%%", "U"));
        badBase64.IsSuccess.Should().BeFalse();

        var rawLogo = Convert.ToBase64String(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D });
        var logo = await service.SaveDocumentSeriesLogoLegacyAsync(saved.Value.Id, new SaveDocumentFolioSeriesLogoLegacyRequest(10, "cfdi.png", "image/png", rawLogo, "U"));
        logo.IsSuccess.Should().BeTrue();
        logo.Value!.FileSizeBytes.Should().Be(5);
        logo.Value.LogoBase64.Should().Be(rawLogo);

        var fetched = await service.GetDocumentSeriesLegacyByIdAsync(10, saved.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.HasLogo.Should().BeTrue();

        var deleted = await service.DeleteDocumentSeriesLegacyAsync(10, saved.Value.Id, "DEL_USR");
        deleted.IsSuccess.Should().BeTrue();

        (await service.ListDocumentSeriesLegacyAsync(10)).Value!.Should().BeEmpty();
        (await service.GetDocumentSeriesLogoLegacyAsync(10, saved.Value.Id)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcServicioExterno_Should_RejectEmptyDescriptionAndDuplicates_PersistAndSoftDelete()
    {
        using var db = CreateDb("D0198_ExternalService");
        var service = CreateWorkshopService(db, 10);

        (await service.SaveExternalServiceCatalogLegacyAsync(new SaveExternalMaintenanceServiceCatalogRequest(0, 10, "   ", "U")))
            .Error.Should().Be("Ingresar una Descripción!.");

        var created = await service.SaveExternalServiceCatalogLegacyAsync(new SaveExternalMaintenanceServiceCatalogRequest(0, 10, "Alineacion y Balanceo", "MTTO"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("El registro se guardo correctamente.");

        var dup = await service.SaveExternalServiceCatalogLegacyAsync(new SaveExternalMaintenanceServiceCatalogRequest(0, 10, "alineacion y balanceo", "MTTO"));
        dup.IsSuccess.Should().BeFalse();

        var otherTenant = await service.SaveExternalServiceCatalogLegacyAsync(new SaveExternalMaintenanceServiceCatalogRequest(0, 20, "alineacion y balanceo", "MTTO"));
        otherTenant.IsSuccess.Should().BeTrue();

        var updated = await service.SaveExternalServiceCatalogLegacyAsync(new SaveExternalMaintenanceServiceCatalogRequest(created.Value.Id, 10, "Alineacion Laser", "MTTO"));
        updated.IsSuccess.Should().BeTrue();

        var listed = await service.ListExternalServiceCatalogLegacyAsync(10, "laser");
        listed.Value!.Should().ContainSingle(x => x.Id == created.Value.Id && x.Description == "Alineacion Laser");

        (await service.DeleteExternalServiceCatalogLegacyAsync(10, 0, "MTTO"))
            .Error.Should().Be("Debe Seleccionar un registro a eliminar!.");

        var deleted = await service.DeleteExternalServiceCatalogLegacyAsync(10, created.Value.Id, "MTTO");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Servicio eliminado correctamente");
        (await service.ListExternalServiceCatalogLegacyAsync(10)).Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcSiniestroDetalle_Should_EnforcePermissionAndResourceLocalityValidations_AndSyncLinkedAccidentClaim()
    {
        using var db = CreateDb("D0198_SiniestroDetalle");
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ISecurityEscortAndRiskPolicy>(It.IsAny<int>())).Returns(new DefaultSecurityEscortPolicy());
        var service = new SecurityEscortService(db, pp.Object);

        var claim = await service.CreateAccidentClaimAsync(10, new CreateAccidentClaimRequest(
            "SIN-472", "Qualitas", 5001, "OA-5001", 81, "TR-81", "RM-81", 91, "Luis Perez",
            DateTime.UtcNow, "Km 42", 25.4, -100.9, "COLISION", "MODERADO", false, false, false,
            0m, 0m, 0m, 0m, "Ajustador", "8100000000", "Alta inicial"));
        claim.IsSuccess.Should().BeTrue();

        var noPerm = await service.SaveTripRouteSiniestroStatusLegacyAsync(new SaveTripRouteSiniestroStatusLegacyRequest(
            10, claim.Value!.Id, 5001, "S", false, null, null, null, null, null, null, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null, null, null, null, null, 7, null, 100m, 20m, "Obs", null, "SEC"));
        noPerm.IsSuccess.Should().BeFalse();

        var badMode = await service.SaveTripRouteSiniestroStatusLegacyAsync(new SaveTripRouteSiniestroStatusLegacyRequest(
            10, claim.Value.Id, 5001, "X", true, null, null, null, null, null, null, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null, null, null, null, null, 7, null, 100m, 20m, "Obs", null, "SEC"));
        badMode.IsSuccess.Should().BeFalse();

        var badUnitStatus = await service.SaveTripRouteSiniestroStatusLegacyAsync(new SaveTripRouteSiniestroStatusLegacyRequest(
            10, claim.Value.Id, 5001, "S", true, 81, "-- Selecciona --", 7, null, null, null, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null, null, null, null, null, 7, null, 100m, 20m, "Obs", null, "SEC"));
        badUnitStatus.Error.Should().Be("Es necesario seleccionar los estatus");

        var missingLocality = await service.SaveTripRouteSiniestroStatusLegacyAsync(new SaveTripRouteSiniestroStatusLegacyRequest(
            10, claim.Value.Id, 5001, "S", true, 81, "TALLER", 0, null, null, null, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null, null, null, null, null, 7, null, 100m, 20m, "Obs", null, "SEC"));
        missingLocality.Error.Should().Be("Es necesario seleccionar todas las localidades");

        var crossTenant = await service.SaveTripRouteSiniestroStatusLegacyAsync(new SaveTripRouteSiniestroStatusLegacyRequest(
            99, claim.Value.Id, 5001, "S", true, 81, "TALLER", 7, null, null, null, null, null, null, null, null, null,
            null, null, null, null, null, null, null, null, null, null, null, null, 7, null, 100m, 20m, "Obs", null, "SEC"));
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        var orders = new List<TripRouteSiniestroResourceStatusInput>
        {
            new("ORDER", 9001, "SINIESTRADO", 7, "Orden 1"),
            new("ORDER", 9002, "SINIESTRADO", 8, "Orden 2")
        };

        var ok = await service.SaveTripRouteSiniestroStatusLegacyAsync(new SaveTripRouteSiniestroStatusLegacyRequest(
            10, claim.Value.Id, 5001, "S", true,
            81, "CORRALON", 7, "Unidad asegurada",
            82, "DISPONIBLE", 7, null,
            83, "SINIESTRADA", 8, "Caja golpeada",
            null, null, null, null,
            91, "INCAPACITADO", 7, "Revision medica",
            null, null, null, null,
            7, new DateTime(2026, 4, 2, 10, 30, 0, DateTimeKind.Utc), 312.5m, 95.4m, "Corte por siniestro", orders, "SEC_OP"));

        ok.IsSuccess.Should().BeTrue();
        ok.Value!.TargetAssignmentStatus.Should().Be("SINIESTRADO");
        ok.Value.OrdersUpdatedCount.Should().Be(2);
        ok.Value.Resources.Should().HaveCount(6);

        var updatedClaim = await service.GetAccidentClaimByIdAsync(10, claim.Value.Id);
        updatedClaim.Value!.Status.Should().Be("SINIESTRADO");
        updatedClaim.Value.StatusTractorEquipment.Should().Be("CORRALON");
        updatedClaim.Value.StatusTrailerEquipment.Should().Be("SINIESTRADA");

        (await service.ListTripRouteSiniestroLogsLegacyAsync(99)).Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcSiniestrosReclamacionesSeguro_Should_ComputePolicyDeductible_EnforceLftCapAndCtpatZero_AndIsolateTenants()
    {
        using var db = CreateDb("D0198_InsuranceReclamation");
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ICargoInsurancePolicy>(10)).Returns(new DefaultCargoInsurancePolicy { CompanyId = 10 });
        pp.Setup(p => p.GetPolicy<ICargoInsurancePolicy>(20)).Returns(new StrictProfileCargoInsurancePolicy { CompanyId = 20 });

        var service = new CargoInsuranceService(db, pp.Object, NullLogger<CargoInsuranceService>.Instance);

        var policy10 = await service.CreatePolicyAsync(new CreateVehicleCargoInsurancePolicyDto(
            "POL-10", "Qualitas", "CARGA", 1, "T-1", null, null, DateTime.UtcNow, DateTime.UtcNow.AddYears(1),
            1000000m, 5m, 10m, 15m, 25000m, "MXN", "800", "Broker", "Test"), 10, "ADM");
        policy10.IsSuccess.Should().BeTrue();

        var defaultCalc = await service.SaveReclamationLegacyAsync(new SaveCargoInsuranceReclamationLegacyRequest(
            0, 10, null, null, null, 701, "OA-701", 1, "CLIENTE ALFA", "ACERO", "VIN1",
            "TRANSITO", "COSTADO", "GOLPE", "MAYOR", 10000m, true, 15000m, "REC-10", "ABIERTO", "EN_REVISION", "Nota", "INS_USR"));
        defaultCalc.IsSuccess.Should().BeTrue();
        defaultCalc.Value!.DeductiblePercentApplied.Should().Be(10m);
        defaultCalc.Value.DeductibleApplicableAmount.Should().Be(1000m);
        defaultCalc.Value.InsuranceCoveredAmount.Should().Be(9000m);
        defaultCalc.Value.OperatorLiabilityAmount.Should().Be(500m);
        defaultCalc.Value.CompanyAbsorbedAmount.Should().Be(500m);

        var cappedLft = await service.SaveReclamationLegacyAsync(new SaveCargoInsuranceReclamationLegacyRequest(
            0, 10, null, policy10.Value!.Id, null, 702, "OA-702", 1, "CLIENTE ALFA", "ELECTRONICA", null,
            "PATIO", "TECHO", "ROBO", "GRAVE", 10000m, true, 300m, "REC-11", null, null, "Topado LFT 110", "INS_USR"));
        cappedLft.IsSuccess.Should().BeTrue();
        cappedLft.Value!.DeductiblePercentApplied.Should().Be(15m);
        cappedLft.Value.DeductibleApplicableAmount.Should().Be(1500m);
        cappedLft.Value.InsuranceCoveredAmount.Should().Be(8500m);
        cappedLft.Value.OperatorLiabilityAmount.Should().Be(300m);
        cappedLft.Value.CompanyAbsorbedAmount.Should().Be(1200m);

        var ctpat = await service.SaveReclamationLegacyAsync(new SaveCargoInsuranceReclamationLegacyRequest(
            0, 20, null, null, null, 801, "OA-801", 2, "CLIENTE CTPAT", "EXPORTACION", null,
            "CRUCE", "SELLOS", "INTRUSION", "LEVE", 10000m, true, 20000m, "REC-20", "CERRADA", "INDEMNIZADO", "C-TPAT $0", "INS_USR"));
        ctpat.IsSuccess.Should().BeTrue();
        ctpat.Value!.DeductibleApplicableAmount.Should().Be(0m);
        ctpat.Value.OperatorLiabilityAmount.Should().Be(0m);
        ctpat.Value.InsuranceCoveredAmount.Should().Be(10000m);

        var wrongTenantPolicy = await service.SaveReclamationLegacyAsync(new SaveCargoInsuranceReclamationLegacyRequest(
            0, 20, null, policy10.Value.Id, null, 802, "OA-802", 2, "CLIENTE", "CARGA", null,
            "CRUCE", "PUERTA", "DAÑO", "LEVE", 5000m, false, 12000m, null, null, null, null, "U"));
        wrongTenantPolicy.ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await service.DeleteReclamationLegacyAsync(10, defaultCalc.Value.Id, "DEL");
        deleted.IsSuccess.Should().BeTrue();
        (await service.ListReclamationsLegacyAsync(10)).Value!.Should().ContainSingle(r => r.Id == cappedLft.Value.Id);
    }
}
