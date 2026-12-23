using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Features.PodDocumentControl.Dtos;
using Vortex.Application.Features.PodDocumentControl.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class PodDocumentControlPhase145Tests
{
    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "tester";
        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }

    private class TestTenantPolicyProvider : ITenantPolicyProvider
    {
        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            if (typeof(TPolicy) == typeof(IPodDocumentControlPolicy))
            {
                return (companyId == TenantPolicyDefaults.SpecializedProfileId
                    ? new StrictProfilePodDocumentControlPolicy() as TPolicy
                    : new DefaultPodDocumentControlPolicy() as TPolicy)!;
            }
            throw new NotSupportedException();
        }
    }

    private static (VortexDbContext db, PodDocumentControlService service, TestTenantContext tenant) CreateService(string dbName, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenant = new TestTenantContext { CurrentCompanyId = companyId };
        var db = new VortexDbContext(options, tenant);
        var policyProvider = new TestTenantPolicyProvider();

        var service = new PodDocumentControlService(
            db,
            tenant,
            policyProvider,
            new CreateOrUpdatePackagePayloadValidator(),
            new UploadProofDocumentPayloadValidator(),
            new ValidateProofDocumentPayloadValidator(),
            new ReleasePackageForBillingPayloadValidator(),
            new ConfigureClientRequirementPayloadValidator(),
            new ManageAttachmentGroupPayloadValidator()
        );

        return (db, service, tenant);
    }

    [Fact]
    public async Task CreateOrUpdatePackage_ValidPayload_CreatesPackageWithFolioAndAuditTrail()
    {
        var (db, service, _) = CreateService(nameof(CreateOrUpdatePackage_ValidPayload_CreatesPackageWithFolioAndAuditTrail), 1);

        var payload = new CreateOrUpdatePackagePayload(
            TripFolio: "BIT-2026-14501",
            AssignmentOrderFolio: "ORD-9901",
            ClientId: 101,
            ClientName: "ACME LOGISTICS CORP",
            Origin: "MONTERREY, NL",
            Destination: "NUEVO LAREDO, TAMPS",
            DriverName: "JUAN PEREZ",
            TractorNumber: "ECO-501",
            DeliveryDateUtc: DateTime.UtcNow,
            Notes: "Expediente con entrega de carga prioritaria"
        );

        var result = await service.CreateOrUpdatePackageAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("EXP-");
        result.Value.TripFolio.Should().Be("BIT-2026-14501");
        result.Value.Status.Should().Be(DocumentPackageStatus.PENDIENTE);
        result.Value.TotalRequiredDocuments.Should().Be(2);

        var audit = await db.DocumentAuditRecords.FirstOrDefaultAsync(a => a.TripDocumentPackageId == result.Value.Id);
        audit.Should().NotBeNull();
        audit!.Action.Should().Be("APERTURA_EXPEDIENTE");
    }

    [Fact]
    public async Task UploadProofDocument_ValidPayload_SavesProofAndUpdatesPackageCounters()
    {
        var (db, service, _) = CreateService(nameof(UploadProofDocument_ValidPayload_SavesProofAndUpdatesPackageCounters), 1);

        var package = (await service.CreateOrUpdatePackageAsync(new CreateOrUpdatePackagePayload(
            "BIT-2026-14502", "ORD-9902", 102, "WALMART MEXICO", "CDMX", "GUADALAJARA", "ROBERTO GOMEZ", "ECO-502", DateTime.UtcNow, null
        ))).Value;

        var sha256 = new string('a', 64);
        var uploadPayload = new UploadProofDocumentPayload(
            DocumentType: DeliveryProofType.CARTA_PORTE_FIRMADA,
            CustomDocumentTypeName: "Carta Porte Fiscal",
            FileName: "CartaPorte_Firmada_BIT14502.pdf",
            FileExtension: ".pdf",
            FileSizeBytes: 1024500,
            StorageUri: "https://storage.vortex.com/pods/2026/cp14502.pdf",
            Sha256Checksum: sha256,
            HasCustomerStamp: true,
            HasCustomerSignature: true,
            HasPhysicalDocumentReceived: true
        );

        var result = await service.UploadProofDocumentAsync(package.Id, uploadPayload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(DocumentValidationStatus.PENDIENTE);
        result.Value.Sha256Checksum.Should().Be(sha256);

        var updatedPackage = await db.TripDocumentPackages.FindAsync(package.Id);
        updatedPackage!.UploadedDocumentsCount.Should().Be(1);
        updatedPackage.Status.Should().Be(DocumentPackageStatus.EN_REVISION);
    }

    [Fact]
    public async Task ValidateProofDocument_Approved_UpdatesPackageStatusToApproved()
    {
        var (db, service, _) = CreateService(nameof(ValidateProofDocument_Approved_UpdatesPackageStatusToApproved), 1);

        var package = (await service.CreateOrUpdatePackageAsync(new CreateOrUpdatePackagePayload(
            "BIT-2026-14503", "ORD-9903", 103, "LIVERPOOL", "TOLUCA", "MONTERREY", "CARLOS VAZQUEZ", "ECO-503", DateTime.UtcNow, null
        ))).Value;

        var proof1 = (await service.UploadProofDocumentAsync(package.Id, new UploadProofDocumentPayload(
            DeliveryProofType.CARTA_PORTE_FIRMADA, "Carta Porte", "cp.pdf", ".pdf", 500000, "https://url.com/cp.pdf", new string('1', 64), true, true, true
        ))).Value;

        var proof2 = (await service.UploadProofDocumentAsync(package.Id, new UploadProofDocumentPayload(
            DeliveryProofType.REMISION_SELLADA_CLIENTE, "Remisión", "rem.pdf", ".pdf", 400000, "https://url.com/rem.pdf", new string('2', 64), true, true, true
        ))).Value;

        await service.ValidateProofDocumentAsync(proof1.Id, new ValidateProofDocumentPayload(
            DocumentValidationStatus.VALIDADO, true, true, true, null, "AUDITOR_MESA_1"
        ));

        var val2Result = await service.ValidateProofDocumentAsync(proof2.Id, new ValidateProofDocumentPayload(
            DocumentValidationStatus.VALIDADO, true, true, true, null, "AUDITOR_MESA_1"
        ));

        val2Result.IsSuccess.Should().BeTrue();
        var updatedPackage = await db.TripDocumentPackages.FindAsync(package.Id);
        updatedPackage!.Status.Should().Be(DocumentPackageStatus.APROBADO_PARA_FACTURAR);
        updatedPackage.ValidatedDocumentsCount.Should().Be(2);
    }

    [Fact]
    public async Task ValidateProofDocument_Rejected_SetsPackageStatusToRejectedWithReason()
    {
        var (db, service, _) = CreateService(nameof(ValidateProofDocument_Rejected_SetsPackageStatusToRejectedWithReason), 1);

        var package = (await service.CreateOrUpdatePackageAsync(new CreateOrUpdatePackagePayload(
            "BIT-2026-14504", "ORD-9904", 104, "CHEDRAUI", "VERACRUZ", "PUEBLA", "MIGUEL SANCHEZ", "ECO-504", DateTime.UtcNow, null
        ))).Value;

        var proof = (await service.UploadProofDocumentAsync(package.Id, new UploadProofDocumentPayload(
            DeliveryProofType.CARTA_PORTE_FIRMADA, "Carta Porte", "cp_borrosa.pdf", ".pdf", 500000, "https://url.com/cp_b.pdf", new string('3', 64), false, false, false
        ))).Value;

        var result = await service.ValidateProofDocumentAsync(proof.Id, new ValidateProofDocumentPayload(
            DocumentValidationStatus.RECHAZADO, false, false, false, "Documento ilegible sin sello de recibido en andén", "AUDITOR_CONTROL"
        ));

        result.IsSuccess.Should().BeTrue();
        var updatedPackage = await db.TripDocumentPackages.FindAsync(package.Id);
        updatedPackage!.Status.Should().Be(DocumentPackageStatus.RECHAZADO);
        updatedPackage.RejectionReason.Should().Contain("ilegible");
    }

    [Fact]
    public void DefaultPolicy_AllowsRelease_WithCoreDocumentAndMinorDiscrepancy()
    {
        var policy = new DefaultPodDocumentControlPolicy();
        var package = new TripDocumentPackage { Folio = "EXP-01", TotalRequiredDocuments = 2 };
        var proofs = new List<DeliveryProofDocument>
        {
            new() { DocumentType = DeliveryProofType.CARTA_PORTE_FIRMADA, Status = DocumentValidationStatus.VALIDADO }
        };
        var requirements = new List<ClientDocumentRequirement>();

        var evaluation = policy.CanReleaseForBilling(package, proofs, requirements);

        evaluation.CanRelease.Should().BeTrue();
        policy.AllowBillingWithPartialDocuments.Should().BeTrue();
    }

    [Fact]
    public void StrictProfilePolicy_RejectsRelease_WhenCustomerStampOrSignatureMissing()
    {
        var policy = new StrictProfilePodDocumentControlPolicy();
        var package = new TripDocumentPackage { Folio = "EXP-02", TotalRequiredDocuments = 1 };
        var proofs = new List<DeliveryProofDocument>
        {
            new()
            {
                DocumentType = DeliveryProofType.CARTA_PORTE_FIRMADA,
                Status = DocumentValidationStatus.VALIDADO,
                HasCustomerStamp = false, 
                HasCustomerSignature = true
            }
        };
        var requirements = new List<ClientDocumentRequirement>
        {
            new()
            {
                DocumentType = DeliveryProofType.CARTA_PORTE_FIRMADA,
                RequirementName = "Carta Porte Sellada",
                IsMandatoryForBilling = true,
                RequiresCustomerSeal = true,
                RequiresSignature = true,
                IsActive = true
            }
        };

        var evaluation = policy.CanReleaseForBilling(package, proofs, requirements);

        evaluation.CanRelease.Should().BeFalse();
        evaluation.Reason.Should().Contain("sello legible");
    }

    [Fact]
    public void StrictProfilePolicy_RejectsRelease_WhenDocumentPendingOrRejected()
    {
        var policy = new StrictProfilePodDocumentControlPolicy();
        var package = new TripDocumentPackage { Folio = "EXP-03" };
        var proofs = new List<DeliveryProofDocument>
        {
            new()
            {
                DocumentType = DeliveryProofType.CARTA_PORTE_FIRMADA,
                Status = DocumentValidationStatus.PENDIENTE,
                HasCustomerStamp = true,
                HasCustomerSignature = true
            }
        };
        var requirements = new List<ClientDocumentRequirement>
        {
            new()
            {
                DocumentType = DeliveryProofType.CARTA_PORTE_FIRMADA,
                RequirementName = "Carta Porte",
                IsMandatoryForBilling = true,
                RequiresCustomerSeal = true,
                RequiresSignature = true,
                IsActive = true
            }
        };

        var evaluation = policy.CanReleaseForBilling(package, proofs, requirements);

        evaluation.CanRelease.Should().BeFalse();
        evaluation.Reason.Should().Contain("PENDIENTE");
    }

    [Fact]
    public async Task StrictProfilePolicy_ApprovesRelease_WhenAllClientRequirementsSatisfied()
    {
        var (_, service, _) = CreateService(nameof(StrictProfilePolicy_ApprovesRelease_WhenAllClientRequirementsSatisfied), companyId: 2); 

        await service.ConfigureClientRequirementAsync(new ConfigureClientRequirementPayload(
            ClientId: 201,
            ClientName: "FORD MOTOR COMPANY",
            AgreementFolio: "AGR-FORD-2026",
            DocumentType: DeliveryProofType.CARTA_PORTE_FIRMADA,
            RequirementName: "Carta Porte Sellada",
            IsMandatoryForBilling: true,
            RequiresOriginalPhysicalCopy: true,
            PhysicalCopiesCount: 2,
            MaxDeliveryWindowHours: 48,
            RequiresCustomerSeal: true,
            RequiresSignature: true,
            IsActive: true
        ));

        var package = (await service.CreateOrUpdatePackageAsync(new CreateOrUpdatePackagePayload(
            "BIT-FORD-01", "ORD-FORD-01", 201, "FORD MOTOR COMPANY", "HERMOSILLO", "DETROIT", "ALONSO MENDEZ", "ECO-901", DateTime.UtcNow, null
        ))).Value;

        var proof = (await service.UploadProofDocumentAsync(package.Id, new UploadProofDocumentPayload(
            DeliveryProofType.CARTA_PORTE_FIRMADA, "Carta Porte", "ford_cp.pdf", ".pdf", 800000, "https://url.com/ford.pdf", new string('4', 64), true, true, true
        ))).Value;

        await service.ValidateProofDocumentAsync(proof.Id, new ValidateProofDocumentPayload(
            DocumentValidationStatus.VALIDADO, true, true, true, null, "AUDITOR_FORD"
        ));

        var releaseResult = await service.ReleasePackageForBillingAsync(package.Id, new ReleasePackageForBillingPayload(
            ReleasedBy: "JEFE_MESA_CONTROL",
            BillingFolio: "FACT-FORD-145",
            Notes: "Liberado con POD verificado"
        ));

        releaseResult.IsSuccess.Should().BeTrue();
        releaseResult.Value.Status.Should().Be(DocumentPackageStatus.LIBERADO_MESA_CONTROL);
        releaseResult.Value.IsReleasedForBilling.Should().BeTrue();
        releaseResult.Value.BillingFolio.Should().Be("FACT-FORD-145");
    }

    [Fact]
    public async Task ConfigureClientRequirement_PersistsRequirementAndMatrix()
    {
        var (_, service, _) = CreateService(nameof(ConfigureClientRequirement_PersistsRequirementAndMatrix), 1);

        var payload = new ConfigureClientRequirementPayload(
            ClientId: 301,
            ClientName: "SORIANA MERCADO",
            AgreementFolio: "CONV-SOR-01",
            DocumentType: DeliveryProofType.TICKET_BASCULA,
            RequirementName: "Ticket de Báscula de Descarga",
            IsMandatoryForBilling: true,
            RequiresOriginalPhysicalCopy: false,
            PhysicalCopiesCount: 1,
            MaxDeliveryWindowHours: 72,
            RequiresCustomerSeal: false,
            RequiresSignature: true,
            IsActive: true
        );

        var result = await service.ConfigureClientRequirementAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.ClientName.Should().Be("SORIANA MERCADO");
        result.Value.DocumentType.Should().Be(DeliveryProofType.TICKET_BASCULA);

        var list = await service.GetClientRequirementsAsync(301);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetSummary_CalculatesAccurateKpisAndComplianceRate()
    {
        var (_, service, _) = CreateService(nameof(GetSummary_CalculatesAccurateKpisAndComplianceRate), 1);

        var pkg1 = (await service.CreateOrUpdatePackageAsync(new CreateOrUpdatePackagePayload(
            "BIT-KPI-1", "ORD-1", 401, "NESTLE", "QUERETARO", "CDMX", "PEDRO RUIZ", "ECO-10", DateTime.UtcNow, null
        ))).Value;

        var pkg2 = (await service.CreateOrUpdatePackageAsync(new CreateOrUpdatePackagePayload(
            "BIT-KPI-2", "ORD-2", 402, "DANONE", "IRAPUATO", "MONTERREY", "LUIS VEGA", "ECO-20", DateTime.UtcNow, null
        ))).Value;

        var proof = (await service.UploadProofDocumentAsync(pkg1.Id, new UploadProofDocumentPayload(
            DeliveryProofType.CARTA_PORTE_FIRMADA, "CP", "cp.pdf", ".pdf", 500000, "https://url.com/kpi.pdf", new string('5', 64), true, true, true
        ))).Value;

        await service.ValidateProofDocumentAsync(proof.Id, new ValidateProofDocumentPayload(
            DocumentValidationStatus.VALIDADO, true, true, true, null, "AUDITOR_KPI"
        ));

        await service.ReleasePackageForBillingAsync(pkg1.Id, new ReleasePackageForBillingPayload(
            "MESA_CONTROL", "FACT-KPI-01", null
        ));

        var summary = (await service.GetSummaryAsync()).Value;

        summary.TotalPackages.Should().Be(2);
        summary.ReleasedForBillingPackages.Should().Be(1);
        summary.PendingValidationPackages.Should().Be(1);
        summary.TotalUploadedProofs.Should().Be(1);
        summary.ComplianceRatePercentage.Should().Be(50.0m);
    }
}
