using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class PodControlTests
{
    [Fact]
    public async Task CreatePodDossierAsync_ValidRequest_CreatesDossierWithFolioAndPendingReception()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var request = new CreatePodTripMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 801,
            AssignmentOrderFolio: "ORD-2026-00801",
            TripTrackingFolio: "TRK-202610-00001",
            CustomerId: 50,
            CustomerCode: "CLI-0050",
            CustomerName: "Walmart de México S. de R.L. de C.V.",
            DeliveryDestinationCity: "Cuautitlán Izcalli, EDOMEX",
            DeliveryAddress: "Cedis San Martín Obispo Nave 3",
            PlannedDeliveryUtc: DateTime.UtcNow.AddHours(4),
            ActualDeliveryUtc: DateTime.UtcNow.AddHours(4).AddMinutes(15),
            Notes: "Entrega de abarrotes secos 24 pallets"
        );

        var result = await service.CreatePodDossierAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith($"POD-{DateTime.UtcNow:yyyyMM}-");
        result.Value.Folio.Should().EndWith("00001");
        result.Value.Status.Should().Be(PodAuditStatus.PendienteRecepcion);
        result.Value.IsLiberatedForBilling.Should().BeFalse();
        result.Value.HasDiscrepancy.Should().BeFalse();
        result.Value.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task CreatePodDossierAsync_ValidationFails_WhenCustomerNameEmpty()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var invalidRequest = new CreatePodTripMasterRequest(
            CompanyId: 1,
            AssignmentOrderId: 802,
            AssignmentOrderFolio: "ORD-2026-00802",
            TripTrackingFolio: "TRK-202610-00002",
            CustomerId: 51,
            CustomerCode: "CLI-0051",
            CustomerName: "", 
            DeliveryDestinationCity: "Guadalajara",
            DeliveryAddress: "Parque Industrial El Salto",
            PlannedDeliveryUtc: DateTime.UtcNow,
            ActualDeliveryUtc: null,
            Notes: ""
        );

        var result = await service.CreatePodDossierAsync(invalidRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("nombre o razón social del cliente");
    }

    [Fact]
    public async Task UploadDocumentAsync_ValidFile_AttachesToMasterAndTransitionsToEnAuditoriaCalidad()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 803, "ORD-2026-00803", "TRK-202610-00003", 52, "CLI-0052", "Soriana Corporativo",
            "Monterrey, N.L.", "Cedis Salinas Victoria", DateTime.UtcNow, DateTime.UtcNow, "Carga perecederos"));

        dossier.IsSuccess.Should().BeTrue();

        var uploadResult = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(
            PodTripMasterId: dossier.Value!.Id,
            DocumentType: PodDocumentType.RemisionSelladaCliente,
            FileName: "Remision_Firmada_ORD00803.pdf",
            FileExtension: ".pdf",
            FileStorageUri: "https://storage.vortex.com/pod/2026/10/remision_803.pdf",
            FileSizeBytes: 1450230,
            FileHashSha256: "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
            RecipientFullName: "Ing. Roberto Garza Villarreal",
            RecipientIdNumber: "INE-1928374650",
            UploadedByUsername: "operador_app_movil"
        ));

        uploadResult.IsSuccess.Should().BeTrue();
        uploadResult.Value!.AuditStatus.Should().Be(PodAuditStatus.RecibidoDigital);

        var updatedDossier = await service.GetByIdAsync(dossier.Value.Id);
        updatedDossier.Value!.Status.Should().Be(PodAuditStatus.EnAuditoriaCalidad);
        updatedDossier.Value.Files.Should().HaveCount(1);
    }

    [Fact]
    public async Task AuditDocumentAsync_ApprovesLegibleDocumentWithStampAndSignature()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 804, "ORD-2026-00804", "TRK-202610-00004", 53, "CLI-0053", "Liverpool Logística",
            "Tultitlán", "Arco Norte Km 20", DateTime.UtcNow, DateTime.UtcNow, "Línea blanca"));

        var uploaded = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(
            dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "remision_liverpool.jpg", ".jpg",
            "https://storage.vortex.com/pod/rem_liv.jpg", 850000, "hash123", "Lic. Mónica Trejo", "INE-5544332211", "controlador_patio"));

        int fileId = uploaded.Value!.Id;

        var auditResult = await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(
            DocumentFileId: fileId,
            IsApproved: true,
            IsLegible: true,
            HasOfficialStamp: true,
            HasRecipientSignature: true,
            AuditNotes: "Sello de almacén y firma completamente legibles con fecha y hora",
            AuditedByUsername: "auditor_documental_1"
        ));

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value!.AuditStatus.Should().Be(PodAuditStatus.AprobadoParaFacturacion);
        auditResult.Value.IsLegible.Should().BeTrue();
        auditResult.Value.HasOfficialStamp.Should().BeTrue();
    }

    [Fact]
    public async Task AuditDocumentAsync_RejectsIllegibleDocument_SetsDossierRechazadoPorIlegible()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 805, "ORD-2026-00805", "TRK-202610-00005", 54, "CLI-0054", "Costco México",
            "Naucalpan", "Circuito Metalúrgico", DateTime.UtcNow, DateTime.UtcNow, "Electrónica"));

        var uploaded = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(
            dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "remision_borrosa.jpg", ".jpg",
            "https://storage.vortex.com/pod/rem_borrosa.jpg", 400000, "hash456", "Desconocido", "", "operador_app"));

        var auditResult = await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(
            DocumentFileId: uploaded.Value!.Id,
            IsApproved: false,
            IsLegible: false,
            HasOfficialStamp: false,
            HasRecipientSignature: false,
            AuditNotes: "Fotografía completamente desenfocada, no es posible leer el sello ni la fecha de recibido",
            AuditedByUsername: "auditor_documental_1"
        ));

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value!.AuditStatus.Should().Be(PodAuditStatus.RechazadoPorIlegible);

        var master = await service.GetByIdAsync(dossier.Value.Id);
        master.Value!.Status.Should().Be(PodAuditStatus.RechazadoPorIlegible);
        master.Value.RejectionReason.Should().Contain("desenfocada");
    }

    [Fact]
    public async Task RegisterDiscrepancyAsync_RecordsProductShortageAndSetsEnAclaracionDiscrepancia()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 806, "ORD-2026-00806", "TRK-202610-00006", 55, "CLI-0055", "Femsa Coca-Cola",
            "Toluca", "Parque Toluca 2000", DateTime.UtcNow, DateTime.UtcNow, "Bebidas embotelladas"));

        var discResult = await service.CreateDiscrepancyAsync(new RegisterPodDiscrepancyRequest(
            PodTripMasterId: dossier.Value!.Id,
            DiscrepancyType: DeliveryDiscrepancyType.FaltanteMercancia,
            ProductSku: "SKU-BEB-600ML",
            ProductDescription: "Refresco 600ml pet caja 24 pzas",
            ExpectedQuantity: 1200m,
            DeliveredQuantity: 1180m, 
            EstimatedLossAmount: 4800.00m,
            UnitOfMeasure: "CAJA",
            DiscrepancyNotes: "Se detectaron 20 cajas faltantes al momento de desestibar el remolque",
            ReportedByUsername: "supervisor_recibo_femsa"
        ));

        discResult.IsSuccess.Should().BeTrue();
        discResult.Value!.ShortageQuantity.Should().Be(20m);
        discResult.Value.EstimatedLossAmount.Should().Be(4800.00m);

        var master = await service.GetByIdAsync(dossier.Value.Id);
        master.Value!.HasDiscrepancy.Should().BeTrue();
        master.Value.Status.Should().Be(PodAuditStatus.EnAclaracionDiscrepancia);
    }

    [Fact]
    public async Task ResolveDiscrepancyAsync_ResolvesDiscrepancy_ClearsDiscrepancyFlagWhenAllResolved()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 807, "ORD-2026-00807", "TRK-202610-00007", 56, "CLI-0056", "PepsiCo Alimentos",
            "Celaya", "Zona Industrial", DateTime.UtcNow, DateTime.UtcNow, "Snacks"));

        var disc = await service.CreateDiscrepancyAsync(new RegisterPodDiscrepancyRequest(
            dossier.Value!.Id, DeliveryDiscrepancyType.DanoOMercanciaRota, "SKU-SNACK-100G",
            "Papas fritas caja", 500m, 495m, 1500m, "CAJA", "5 cajas aplastadas en último pallet", "auditor_calidad"));

        var resolveResult = await service.ResolveDiscrepancyAsync(new ResolvePodDiscrepancyRequest(
            DiscrepancyId: disc.Value!.Id,
            ResolutionNotes: "Cliente acepta nota de crédito por las 5 cajas aplastadas. Remisión firmada de conformidad con descuento.",
            ResolvedByUsername: "mesa_control_jefe"
        ));

        resolveResult.IsSuccess.Should().BeTrue();

        var master = await service.GetByIdAsync(dossier.Value.Id);
        master.Value!.HasDiscrepancy.Should().BeFalse();
    }
}
