using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Application.Features.IsoQualityAndCompliance.Validators;
using Vortex.Application.Features.IsoQualityAndCompliance.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class IsoQualityAndCompliancePhase169Tests
{
    private static (VortexDbContext db, IIsoQualityAndComplianceService service) CreateContextAndService()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_IsoQuality_{Guid.NewGuid()}")
            .Options;

        var tenantContext = new MockTenantContext(companyId: 0);

        var services = new ServiceCollection();
        services.AddTransient<DefaultIsoQualityAndCompliancePolicy>();
        services.AddTransient<StrictProfileIsoQualityAndCompliancePolicy>();
        var sp = services.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);
        var db = new VortexDbContext(options, tenantContext);
        var service = new IsoQualityAndComplianceService(db, policyProvider);

        return (db, service);
    }

    [Fact]
    public void DefaultPolicy_Should_Return_Expected_Defaults()
    {
        var policy = new DefaultIsoQualityAndCompliancePolicy();
        policy.GetDefaultRetentionYears("MANUAL").Should().Be(10);
        policy.GetDefaultRetentionYears("PROCEDIMIENTO").Should().Be(5);
        policy.GetDefaultRetentionYears("FORMATO").Should().Be(3);
        policy.IsWatermarkMandatoryForUncontrolledCopies(1).Should().BeFalse();
        policy.RequireDualApprovalForDocumentRelease("MANUAL").Should().BeTrue();
        policy.RequireDualApprovalForDocumentRelease("FORMATO").Should().BeFalse();
        policy.GetVolumetricExpansionTolerancePercentage("DIESEL").Should().Be(0.50m);
        policy.ValidateDeliverySlaCompliance(DateTime.UtcNow.AddHours(2), DateTime.UtcNow.AddHours(2.2)).Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_Should_Return_Specialized_Rules()
    {
        var policy = new StrictProfileIsoQualityAndCompliancePolicy();
        policy.GetDefaultRetentionYears("MANUAL").Should().Be(15);
        policy.GetDefaultRetentionYears("PROCEDIMIENTO").Should().Be(10);
        policy.GetDefaultRetentionYears("FORMATO").Should().Be(5);
        policy.IsWatermarkMandatoryForUncontrolledCopies(2).Should().BeTrue();
        policy.RequireDualApprovalForDocumentRelease("MANUAL").Should().BeTrue();
        policy.GetVolumetricExpansionTolerancePercentage("GASOLINA").Should().Be(0.25m);
        var now = DateTime.UtcNow;
        policy.ValidateDeliverySlaCompliance(now.AddHours(2), now.AddHours(2)).Should().BeTrue();
        policy.ValidateDeliverySlaCompliance(now.AddHours(2), now.AddHours(2.1)).Should().BeFalse();
    }

    [Fact]
    public async Task CreateArchiveLocation_Should_Succeed()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var req = new CreateArchiveLocationRequest(
                CompanyId: 1,
                LocationCode: "VAULT-SEC-01",
                LocationName: "Bóveda Central de Seguridad Documental",
                Description: "Bóveda física de alta seguridad para expedientes ISO",
                PhysicalBuilding: "Edificio Central",
                RackOrVaultShelf: "Rack A-01",
                IsCloudStorage: false,
                StorageBucketUrl: ""
            );

            var result = await service.CreateArchiveLocationAsync(req, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.Id.Should().BeGreaterThan(0);
            result.Value.LocationCode.Should().Be("VAULT-SEC-01");
            result.Value.PhysicalBuilding.Should().Be("Edificio Central");

            var paged = await service.GetArchiveLocationsPagedAsync(1, 1, 10, CancellationToken.None);
            paged.IsSuccess.Should().BeTrue();
            paged.Value.TotalCount.Should().Be(1);
        }
    }

    [Fact]
    public async Task GrantPermission_Should_Succeed()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var req = new GrantDocumentPermissionRequest(
                CompanyId: 1,
                DocumentId: 10,
                DocumentCode: "DOC-ISO-001",
                DepartmentId: 3,
                DepartmentName: "Aseguramiento de Calidad",
                UserId: 42,
                UserLogin: "lmendez",
                UserFullName: "Lic. Laura Méndez García",
                CanRead: true,
                CanDownloadPdf: true,
                CanRequestPrintedCopy: true,
                CanApproveOrReview: true,
                HasPricingAccess: true
            );

            var result = await service.GrantDocumentPermissionAsync(req, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.UserLogin.Should().Be("lmendez");
            result.Value.CanApproveOrReview.Should().BeTrue();
            result.Value.HasPricingAccess.Should().BeTrue();

            var paged = await service.GetDocumentPermissionsPagedAsync(1, 42, null, 1, 10, CancellationToken.None);
            paged.IsSuccess.Should().BeTrue();
            paged.Value.Items.Should().HaveCount(1);
        }
    }

    [Fact]
    public async Task EstimateDeliveryDate_Should_Calculate_Confidence_And_SlaCompliance()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var targetCommitment = DateTime.UtcNow.AddHours(20);
            var req = new EstimateDeliveryDateRequest(
                CompanyId: 1,
                OrderId: 1001,
                OrderFolio: "ORD-2026-9081",
                ClientName: "TRANS-MEX LOGISTICS S.A. DE C.V.",
                ContractualScheduledDate: targetCommitment,
                EstimatedDeliveryDateUtc: targetCommitment.AddHours(-2),
                CalculationMethod: "GPS_AI_TRANSIT_ESTIMATE",
                ConfidencePercentage: 95.0m,
                QualityAssuranceNotes: "Ruta validada con monitoreo activo de geocercas y protocolo de inspección."
            );

            var result = await service.EstimateDeliveryDateAsync(req, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.IsSlaCompliant.Should().BeTrue();
            result.Value.ConfidencePercentage.Should().Be(95.0m);
            result.Value.RiskLevel.Should().Be("BAJO");

            var paged = await service.GetDeliveryEstimatesPagedAsync(1, 1001, 1, 10, CancellationToken.None);
            paged.IsSuccess.Should().BeTrue();
            paged.Value.Items.First().OrderFolio.Should().Be("ORD-2026-9081");
        }
    }

    [Fact]
    public async Task CreateVolumetricParameter_Should_Create_And_Validate()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var req = new CreateVolumetricParameterRequest(
                CompanyId: 1,
                ParameterCode: "VOL-TANK-DIESEL-01",
                TankEquipmentType: "Pipa Doble Articulado Grado Alimenticio / Combustible",
                FluidType: "DIESEL_ULSD",
                MaxGrossCapacityLiters: 45000m,
                ExpansionTolerancePercentage: 0.20m,
                VaporRecoverySystemRequired: true,
                CalibrationFrequencyMonths: 12,
                LastCalibrationDate: DateTime.UtcNow.AddMonths(-2),
                CalibrationCertificateFolio: "CERT-CENAM-2026-8812",
                AccreditedLabName: "Laboratorio Metrológico Certificado EMA"
            );

            var result = await service.CreateVolumetricParameterAsync(req, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.MaxGrossCapacityLiters.Should().Be(45000m);
            result.Value.ExpansionTolerancePercentage.Should().Be(0.20m);
            result.Value.VaporRecoverySystemRequired.Should().BeTrue();

            var paged = await service.GetVolumetricParametersPagedAsync(1, 1, 10, CancellationToken.None);
            paged.IsSuccess.Should().BeTrue();
            paged.Value.Items.Should().HaveCount(1);
        }
    }

    [Fact]
    public async Task SaveDynamicControlConfig_Should_Upsert_Properly()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var req = new SaveDynamicControlConfigRequest(
                CompanyId: 1,
                UserId: 42,
                UserLogin: "lmendez",
                ScreenKey: "abcDocumentosISO",
                ControlOrColumnId: "txtCodigoISO",
                CustomDisplayName: "Clave ISO 9001 Homologada",
                IsVisible: true,
                IsReadOnly: false,
                IsMandatory: true,
                DisplayOrder: 1,
                CustomSettingsJson: "{\"width\":180,\"sortable\":true}"
            );

            var result = await service.UpdateDynamicControlConfigAsync(req, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.CustomDisplayName.Should().Be("Clave ISO 9001 Homologada");

            var req2 = req with { CustomDisplayName = "Clave ISO 9001 / ISO 39001" };
            var result2 = await service.UpdateDynamicControlConfigAsync(req2, CancellationToken.None);
            result2.IsSuccess.Should().BeTrue();
            result2.Value.CustomDisplayName.Should().Be("Clave ISO 9001 / ISO 39001");

            var list = await service.GetDynamicControlConfigsAsync(1, 42, "abcDocumentosISO", CancellationToken.None);
            list.IsSuccess.Should().BeTrue();
            list.Value.Should().HaveCount(1);
        }
    }

    [Fact]
    public async Task CreateDeliveryLocationQuality_Should_Succeed()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var req = new CreateDeliveryLocationQualityRequest(
                CompanyId: 1,
                LocationCode: "LOC-CEDIS-GDL",
                LocationName: "CEDIS Guadalajara Central",
                FullAddress: "Calzada González Gallo 1200, Guadalajara, JAL",
                Latitude: 20.6534m,
                Longitude: -103.3412m,
                GeofenceRadiusMeters: 250,
                StandardUnloadingTimeMinutesSla: 90,
                RequiresSafetyPpeGear: true,
                SpecialEntryProtocols: "Protocolo de descarga rápida con verificación de sellos de seguridad."
            );

            var result = await service.CreateDeliveryLocationQualityAsync(req, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.LocationCode.Should().Be("LOC-CEDIS-GDL");
            result.Value.GeofenceRadiusMeters.Should().Be(250);
            result.Value.RequiresSafetyPpeGear.Should().BeTrue();

            var paged = await service.GetDeliveryLocationsQualityPagedAsync(1, 1, 10, CancellationToken.None);
            paged.IsSuccess.Should().BeTrue();
            paged.Value.Items.Should().HaveCount(1);
        }
    }

    [Fact]
    public async Task IssueUncontrolledCopy_Should_Generate_Sha256_And_Watermark()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            var req = new IssueUncontrolledPrintedCopyRequest(
                CompanyId: 1,
                IsoDocumentId: 101,
                DocumentCode: "PR-SGC-001",
                DocumentTitle: "Procedimiento de Auditoría Interna",
                RequesterName: "Ing. Roberto Alarcón",
                DepartmentName: "Operaciones",
                PurposeReason: "Capacitación Operativa en Patio Central",
                CopiesIssued: 2
            );

            var result = await service.IssueUncontrolledCopyAsync(req, "Lic. Laura Méndez García", CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            result.Value.WatermarkText.Should().Contain("COPIA NO CONTROLADA");
            result.Value.DigitalSignatureHash.Should().NotBeNullOrWhiteSpace();
            result.Value.DigitalSignatureHash.Length.Should().Be(64); 

            var paged = await service.GetUncontrolledCopiesPagedAsync(1, 101, 1, 10, CancellationToken.None);
            paged.IsSuccess.Should().BeTrue();
            paged.Value.TotalCount.Should().Be(1);
        }
    }

    [Fact]
    public async Task GetDashboardSummary_Should_Aggregate_Metrics()
    {
        var (db, service) = CreateContextAndService();
        using (db)
        {
            await service.CreateArchiveLocationAsync(new CreateArchiveLocationRequest(
                1, "V-01", "Bóveda 1", "Desc", "Edificio 1", "Shelf 1", false, ""
            ), CancellationToken.None);

            await service.CreateVolumetricParameterAsync(new CreateVolumetricParameterRequest(
                1, "VOL-01", "Tanque 1", "DIESEL", 30000m, 0.20m, true, 12, DateTime.UtcNow, "CERT-1", "Lab"
            ), CancellationToken.None);

            var summary = await service.GetIsoQualitySummaryKpiAsync(1, CancellationToken.None);
            summary.IsSuccess.Should().BeTrue();
            summary.Value.ActiveArchiveLocationsCount.Should().Be(1);
            summary.Value.CalibratedVolumetricTanksCount.Should().Be(1);
        }
    }

    [Fact]
    public void Validators_Should_Fail_On_Invalid_Inputs()
    {
        var vArchive = new CreateArchiveLocationRequestValidator();
        var resArchive = vArchive.Validate(new CreateArchiveLocationRequest(0, "", "", "", "", "", false, ""));
        resArchive.IsValid.Should().BeFalse();
        resArchive.Errors.Should().Contain(e => e.PropertyName == "LocationCode");

        var vPerm = new GrantDocumentPermissionRequestValidator();
        var resPerm = vPerm.Validate(new GrantDocumentPermissionRequest(0, null, null, null, null, 0, "", "", false, false, false, false, false));
        resPerm.IsValid.Should().BeFalse();

        var vDelivery = new EstimateDeliveryDateRequestValidator();
        var resDelivery = vDelivery.Validate(new EstimateDeliveryDateRequest(0, 0, "", "", DateTime.MinValue, DateTime.MinValue, "", 120m, ""));
        resDelivery.IsValid.Should().BeFalse();
        resDelivery.Errors.Should().Contain(e => e.PropertyName == "ConfidencePercentage");

        var vVol = new CreateVolumetricParameterRequestValidator();
        var resVol = vVol.Validate(new CreateVolumetricParameterRequest(0, "", "", "", -5m, -1m, false, 0, null, "", ""));
        resVol.IsValid.Should().BeFalse();
        resVol.Errors.Should().Contain(e => e.PropertyName == "MaxGrossCapacityLiters");
        resVol.Errors.Should().Contain(e => e.PropertyName == "ExpansionTolerancePercentage");
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "qa.auditor@vortex.io";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "qa.auditor@vortex.io";

        public void SetTenant(int companyId, string user = "qa.auditor@vortex.io")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
