using System;
using System.Threading.Tasks;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Application.Features.FinalMonolithCompletion.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class FinalMonolithCompletionPhase201Tests
{
    private class MockTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }

    private (IFinalMonolithCompletionService service, VortexDbContext db, MockTenantContext tenantContext) CreateTestSetup(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultFinalMonolithCompletionPolicy>();
        services.AddTransient<StrictProfileFinalMonolithCompletionPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);
        var tenantContext = new MockTenantContext { CurrentCompanyId = companyId };

        var dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Vortex_Phase201_TestDb_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(dbOptions, tenantContext);
        var service = new FinalMonolithCompletionService(db, policyProvider, tenantContext);

        return (service, db, tenantContext);
    }

    [Fact]
    public async Task CreateIncident_NormalDamage_ShouldKeepStandardSeverity()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateIncidentReportRequest(
            "INC-2026-001",
            "MECANICA",
            "MEDIA",
            "Falla en alternador auxiliar",
            "Reemplazo de banda en taller de zona",
            "T-101",
            "R-201",
            "Juan Pérez",
            "MÉXICO - QUERÉTARO",
            4500.00m
        );

        var result = await service.CreateIncidentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.SeverityLevel.Should().Be("MEDIA");
        result.Value.IncidentFolio.Should().Be("INC-2026-001");
    }

    [Fact]
    public async Task CreateIncident_ExceedingDamageThreshold_ShouldEscalateToCritica()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateIncidentReportRequest(
            "INC-2026-002",
            "ACCIDENTE",
            "MEDIA",
            "Impacto lateral contra barrera de contención",
            "Aseguramiento de unidad y grúa de arrastre",
            "T-102",
            "R-202",
            "Carlos López",
            "MÉXICO - PUEBLA",
            25000.00m
        );

        var result = await service.CreateIncidentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.SeverityLevel.Should().Be("CRITICA");
    }

    [Fact]
    public async Task CreateIncident_Company2SpecializedThreshold_ShouldEscalateAtLowerAmount()
    {
        var (service, _, _) = CreateTestSetup(companyId: 2);

        var request = new CreateIncidentReportRequest(
            "INC-2026-003",
            "MECANICA",
            "MEDIA",
            "Fuga en turbo compresor",
            "Detención preventiva",
            "T-103",
            "R-203",
            "Pedro Ramírez",
            "MONTERREY - LAREDO",
            9500.00m 
        );

        var result = await service.CreateIncidentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.SeverityLevel.Should().Be("CRITICA");
    }

    [Fact]
    public async Task CreateInspectionChecklist_NoCriticalDefects_ShouldApprove()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateInspectionChecklistRequest(
            "CHK-2026-001",
            "PRE_VIAJE",
            "T-104",
            "Ing. Fernando Torres",
            145200m,
            true,
            true,
            true,
            true,
            0,
            "APROBADO",
            "Unidad en excelentes condiciones mecánicas"
        );

        var result = await service.CreateChecklistAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.OverallAssessment.Should().Be("APROBADO");
        result.Value.CriticalDefectsCount.Should().Be(0);
    }

    [Fact]
    public async Task CreateInspectionChecklist_WithCriticalDefects_ShouldReject()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateInspectionChecklistRequest(
            "CHK-2026-002",
            "C_TPAT",
            "T-105",
            "Auditor Seguridad",
            230000m,
            false,
            false,
            true,
            true,
            2,
            "APROBADO", 
            "Falla en balatas traseras y neumático con cuerda expuesta"
        );

        var result = await service.CreateChecklistAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.OverallAssessment.Should().Be("RECHAZADO_CORRECTIVO");
    }

    [Fact]
    public async Task UploadEvidence_ExceedingSizeLimit_ShouldFail()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new UploadEvidenceAttachmentRequest(
            "SINIESTROS",
            "INC-2026-002",
            "video_accidente_completo.mp4",
            ".mp4",
            15 * 1024 * 1024, 
            "video/mp4",
            "evidence/siniestros/2026/002.mp4",
            "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3",
            "VIDEO_PERITAJE"
        );

        var result = await service.UploadEvidenceAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("excede el límite permitido");
    }

    [Fact]
    public async Task UploadEvidence_WithinSizeLimit_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new UploadEvidenceAttachmentRequest(
            "CARTA_PORTE",
            "CP-2026-0881",
            "acuse_recibido_sellado.pdf",
            ".pdf",
            2 * 1024 * 1024, 
            "application/pdf",
            "evidence/carta_porte/2026/0881.pdf",
            "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
            "ACUSE_CLIENTE"
        );

        var result = await service.UploadEvidenceAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.FileName.Should().Be("acuse_recibido_sellado.pdf");
        result.Value.Status.Should().Be("VIGENTE");
    }

    [Fact]
    public async Task EnrollEmployeeSavingsFund_WithValidData_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new EnrollEmployeeSavingsFundRequest(
            2026,
            142,
            "Guillermo Salinas Cruz",
            "SACG850614XY1",
            1200.00m,
            100.00m
        );

        var result = await service.EnrollEmployeeSavingsFundAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.EmployeeFullName.Should().Be("Guillermo Salinas Cruz");
        result.Value.TotalAccumulatedBalanceMxn.Should().Be(1200.00m);
    }

    [Fact]
    public async Task ConsolidateTravelAdvances_ExceedingLimit_ShouldFail()
    {
        var (service, _, _) = CreateTestSetup(companyId: 2); 

        var request = new ConsolidateTravelAdvancesRequest(
            "ADV-UNIF-2026-01",
            88,
            "Roberto Garza",
            5,
            65000.00m, 
            "012180001234567890"
        );

        var result = await service.ConsolidateTravelAdvancesAsync(request);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("excede el límite máximo por consolidación");
    }

    [Fact]
    public async Task ConsolidateTravelAdvances_WithinLimit_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1); 

        var request = new ConsolidateTravelAdvancesRequest(
            "ADV-UNIF-2026-02",
            88,
            "Roberto Garza",
            3,
            42000.00m,
            "012180001234567890"
        );

        var result = await service.ConsolidateTravelAdvancesAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ConsolidationFolio.Should().Be("ADV-UNIF-2026-02");
        result.Value.Status.Should().Be("CONSOLIDADO");
    }

    [Fact]
    public async Task CreateAgreementSupplement_WithValidData_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateAgreementSupplementRequest(
            15,
            "SUP-2026-004",
            "Cervecería Modelo de México S. de R.L. de C.V.",
            "ADENDA_TARIFA",
            34500.00m,
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(12),
            "Ajuste trimestral por variación de índice diésel SCT"
        );

        var result = await service.CreateAgreementSupplementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.SupplementFolio.Should().Be("SUP-2026-004");
        result.Value.Status.Should().Be("VIGENTE");
    }

    [Fact]
    public async Task CreateHelpArticle_WithValidData_ShouldSucceed()
    {
        var (service, _, _) = CreateTestSetup(companyId: 1);

        var request = new CreateHelpArticleRequest(
            "ART-099",
            "Manual de Inspección Pre-Viaje y Seguridad",
            "LOGISTICA",
            "<p>Instrucciones de revisión físico-mecánica de 17 puntos...</p>",
            "2.0.0",
            false,
            "OPERADORES"
        );

        var result = await service.CreateHelpArticleAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ArticleCode.Should().Be("ART-099");
        result.Value.Status.Should().Be("PUBLICADO");
    }

    [Fact]
    public async Task TenantIsolation_ShouldOnlyReturnCurrentCompanyIncidents()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultFinalMonolithCompletionPolicy>();
        services.AddTransient<StrictProfileFinalMonolithCompletionPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp);

        var dbName = $"Vortex_Phase201_IsolationTest_{Guid.NewGuid()}";
        var dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        var tenantContext1 = new MockTenantContext { CurrentCompanyId = 1 };
        var db1 = new VortexDbContext(dbOptions, tenantContext1);
        var service1 = new FinalMonolithCompletionService(db1, policyProvider, tenantContext1);

        var tenantContext2 = new MockTenantContext { CurrentCompanyId = 2 };
        var db2 = new VortexDbContext(dbOptions, tenantContext2);
        var service2 = new FinalMonolithCompletionService(db2, policyProvider, tenantContext2);

        await service1.CreateIncidentAsync(new CreateIncidentReportRequest(
            "INC-C1", "MECANICA", "BAJA", "Falla menor", "Atendido", "T-10", "R-10", "Op 1", "Ruta 1", 1000m));

        await service2.CreateIncidentAsync(new CreateIncidentReportRequest(
            "INC-C2", "MECANICA", "BAJA", "Falla menor C2", "Atendido", "T-20", "R-20", "Op 2", "Ruta 2", 1500m));

        var incidentsC1 = await service1.GetIncidentsAsync();
        var incidentsC2 = await service2.GetIncidentsAsync();

        incidentsC1.Should().ContainSingle(x => x.IncidentFolio == "INC-C1");
        incidentsC2.Should().ContainSingle(x => x.IncidentFolio == "INC-C2");
    }
}
