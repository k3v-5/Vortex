using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class CorporateGovernancePhase188Tests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var db = new VortexDbContext(options, tenantMock.Object);
        CorporateGovernanceCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        return db;
    }

    [Fact]
    public void CorporateGovernancePolicy_DefaultVsSpecialized_EnforcesCorrectRules()
    {
        var defaultPolicy = new DefaultCorporateGovernancePolicy();
        var specializedPolicy = new StrictProfileCorporateGovernancePolicy();

        defaultPolicy.RequiresDualDirectorApprovalForExecutivePositions("OPERATIVO", 35000m).Should().BeFalse();
        defaultPolicy.RequiresDualDirectorApprovalForExecutivePositions("OPERATIVO", 50000m).Should().BeTrue();
        defaultPolicy.RequiresDualDirectorApprovalForExecutivePositions("DIRECTIVO", 25000m).Should().BeTrue();

        specializedPolicy.RequiresDualDirectorApprovalForExecutivePositions("OPERATIVO", 32000m).Should().BeTrue();
        specializedPolicy.RequiresDualDirectorApprovalForExecutivePositions("ADMINISTRATIVO", 15000m).Should().BeTrue();

        defaultPolicy.GetMaxRequisitionSalaryWithoutBoardApproval().Should().Be(80000m);
        specializedPolicy.GetMaxRequisitionSalaryWithoutBoardApproval().Should().Be(50000m);

        defaultPolicy.GetMaxPersonnelPerRequisition().Should().Be(10);
        specializedPolicy.GetMaxPersonnelPerRequisition().Should().Be(5);
    }

    [Fact]
    public async Task GetKpisAsync_ReturnsCalculatedMetricsAndInitialSeeds()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultCorporateGovernancePolicy());

        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        var result = await service.GetKpisAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalShareholders.Should().BeGreaterOrEqualTo(3);
        result.Value.TotalShareholdingPercentageRepresented.Should().Be(100.0m);
        result.Value.TotalCompanyGroups.Should().BeGreaterOrEqualTo(2);
        result.Value.ActiveOperatingBasesCount.Should().BeGreaterOrEqualTo(3);
        result.Value.TotalDepartmentsCount.Should().BeGreaterOrEqualTo(3);
    }

    [Fact]
    public async Task CreateShareholder_WhenExceeds100Percent_ReturnsFailure()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        await service.GetShareholdersAsync();

        var request = new CreateCorporateShareholderRequest(
            "Accionista Nuevo S.A.",
            "ANS2001019A1",
            "64000",
            "MEXICANA",
            5.0m,
            50000,
            5.0m,
            "VOCAL"
        );

        var result = await service.CreateShareholderAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el 100%");
    }

    [Fact]
    public async Task SaveCompanyParameter_WhenNotEditable_ReturnsFailure()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        await service.GetCompanyParametersAsync();

        var request = new SaveCompanyParameterSettingRequest(
            "HR_MANDATORY_MEDICAL_FIT_CHECK",
            "Intento de Modificación",
            "FALSE",
            "BOOLEAN",
            "RH",
            "Cambio no autorizado",
            false
        );

        var result = await service.UpdateCompanyParameterAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("bloqueado para edición");
    }

    [Fact]
    public async Task CreateOperatingBase_And_CorporateDepartment_Succeeds()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        var baseReq = new CreateOperatingBaseRequest(
            "BASE-GDL",
            "Terminal Occidente Guadalajara",
            "Periférico Sur Km 14, San Pedro Tlaquepaque",
            "Guadalajara",
            "Jalisco",
            40.0m,
            true,
            "04-GDL"
        );

        var baseResult = await service.CreateOperatingBaseAsync(baseReq);
        baseResult.IsSuccess.Should().BeTrue();
        baseResult.Value!.Code.Should().Be("BASE-GDL");

        var deptReq = new CreateCorporateDepartmentRequest(
            "DEP-SEG",
            "Seguridad Patrimonial y Prevención de Riesgos",
            "Custodia satelital y escoltas",
            "Lic. Gerardo Medina",
            "CC-SEG-400",
            4
        );

        var deptResult = await service.CreateDepartmentAsync(deptReq);
        deptResult.IsSuccess.Should().BeTrue();
        deptResult.Value!.Code.Should().Be("DEP-SEG");
    }

    [Fact]
    public async Task CreateRequisition_WhenExceedsMaxVacancies_ReturnsFailure()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(1))
            .Returns(new DefaultCorporateGovernancePolicy());

        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        await service.GetRequisitionsAsync();

        var depts = await service.GetDepartmentsAsync();
        var positions = await service.GetJobPositionsAsync();
        var bases = await service.GetOperatingBasesAsync();

        var request = new CreatePersonnelRequisitionRequest(
            depts.Value![0].Id,
            positions.Value![0].Id,
            bases.Value![0].Id,
            "Ing. Supervisor",
            15, 
            "PERMANENTE",
            "INCREMENTO_TEMPORAL",
            25000m,
            35000m,
            "Lic. Reclutador",
            false,
            "Expansión urgente"
        );

        var result = await service.CreateRequisitionAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("supera el límite permitido");
    }

    [Fact]
    public async Task RequisitionWorkflow_FullApprovalHierarchy_Success()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(1))
            .Returns(new DefaultCorporateGovernancePolicy());

        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        await service.GetRequisitionsAsync();
        var depts = await service.GetDepartmentsAsync();
        var positions = await service.GetJobPositionsAsync();
        var bases = await service.GetOperatingBasesAsync();

        var createReq = new CreatePersonnelRequisitionRequest(
            depts.Value![0].Id,
            positions.Value![0].Id,
            bases.Value![0].Id,
            "Ing. Roberto Cantú",
            2,
            "PERMANENTE",
            "NUEVA_CREACION",
            30000m,
            42000m,
            "Lic. Andrea González",
            false,
            "Puesto de relevo"
        );

        var createResult = await service.CreateRequisitionAsync(createReq);
        createResult.IsSuccess.Should().BeTrue();
        var reqId = createResult.Value!.Id;
        createResult.Value.Status.Should().Be("PENDIENTE");

        var dirEarlyReq = new ApproveRequisitionByDirectorRequest("Lic. Carlos Garza");
        var dirEarlyResult = await service.ApproveByDirectorAsync(reqId, dirEarlyReq);
        dirEarlyResult.IsSuccess.Should().BeFalse();
        dirEarlyResult.Error.Should().Contain("requiere validación previa de Capital Humano");

        var hrReq = new ApproveRequisitionByHrRequest("Lic. Sofía Villaseñor");
        var hrResult = await service.ApproveByHrAsync(reqId, hrReq);
        hrResult.IsSuccess.Should().BeTrue();
        hrResult.Value!.Status.Should().Be("APROBADA_RH");
        hrResult.Value.HrApproverName.Should().Be("Lic. Sofía Villaseñor");

        var dirResult = await service.ApproveByDirectorAsync(reqId, dirEarlyReq);
        dirResult.IsSuccess.Should().BeTrue();
        dirResult.Value!.Status.Should().Be("APROBADA_DIR");
        dirResult.Value.DirectorApproverName.Should().Be("Lic. Carlos Garza");
    }

    [Fact]
    public async Task RequisitionWorkflow_RejectRequisition_Success()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(1))
            .Returns(new DefaultCorporateGovernancePolicy());

        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        await service.GetRequisitionsAsync();
        var depts = await service.GetDepartmentsAsync();
        var positions = await service.GetJobPositionsAsync();
        var bases = await service.GetOperatingBasesAsync();

        var createReq = new CreatePersonnelRequisitionRequest(
            depts.Value![0].Id,
            positions.Value![0].Id,
            bases.Value![0].Id,
            "Ing. Jefe",
            1,
            "TEMPORAL",
            "REPOSICION",
            20000m,
            25000m,
            "Lic. Andrea",
            true,
            "Temporal de verano"
        );

        var createResult = await service.CreateRequisitionAsync(createReq);
        var reqId = createResult.Value!.Id;

        var rejectReq = new RejectRequisitionRequest("Lic. Dirección", "Presupuesto anual no aprobado para esta partida.");
        var rejectResult = await service.RejectRequisitionAsync(reqId, rejectReq);

        rejectResult.IsSuccess.Should().BeTrue();
        rejectResult.Value!.Status.Should().Be("RECHAZADA");
        rejectResult.Value.RejectionReason.Should().Be("Presupuesto anual no aprobado para esta partida.");
    }

    [Fact]
    public async Task ChecklistAndEvidence_AttachmentAndQuery_Success()
    {
        var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(1))
            .Returns(new DefaultCorporateGovernancePolicy());

        var service = new CorporateGovernanceService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        var sections = await service.GetChecklistSectionsAsync();
        sections.IsSuccess.Should().BeTrue();
        sections.Value!.Count.Should().BeGreaterOrEqualTo(2);

        var secId = sections.Value![0].Id;
        var itemReq = new CreatePersonnelChecklistItemRequest(
            secId,
            "DOC-COMP-DOM",
            "Comprobante de Domicilio Reciente (CFE / Agua)",
            "COMPROBANTE_DOMICILIO",
            true,
            true,
            false,
            3
        );

        var itemResult = await service.CreateChecklistItemAsync(itemReq);
        itemResult.IsSuccess.Should().BeTrue();
        itemResult.Value!.ItemCode.Should().Be("DOC-COMP-DOM");

        var reqs = await service.GetRequisitionsAsync();
        var reqId = reqs.Value![0].Id;

        var attachReq = new AttachRequisitionEvidenceRequest(
            itemResult.Value.Id,
            "Pedro Ramírez Lozano",
            "recibo_cfe_domicilio.pdf",
            "https://cdn.vortexerp.com/evidences/domicilio_prl.pdf",
            null,
            "Validado con recibo bimestral de luz"
        );

        var attachResult = await service.AttachRequisitionEvidenceAsync(reqId, attachReq);
        attachResult.IsSuccess.Should().BeTrue();
        attachResult.Value!.VerificationStatus.Should().Be("VALIDADO");
        attachResult.Value.CandidateName.Should().Be("Pedro Ramírez Lozano");
    }
}
