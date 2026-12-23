using System;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class PodControlBillingLiberationTests
{
    [Fact]
    public async Task LiberateForBillingAsync_RejectsLiberation_WhenUnresolvedDiscrepancyExists()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 808, "ORD-2026-00808", "TRK-202610-00008", 57, "CLI-0057", "Kimberly Clark",
            "Querétaro", "Bernardo Quintana", DateTime.UtcNow, DateTime.UtcNow, "Papel higiénico"));

        var uploaded = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(
            dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "remision_kc.pdf", ".pdf",
            "https://storage.vortex.com/kc.pdf", 900000, "hash888", "Carlos Lugo", "INE-12345", "chofer"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(uploaded.Value!.Id, true, true, true, true, "OK", "auditor"));

        await service.CreateDiscrepancyAsync(new RegisterPodDiscrepancyRequest(
            dossier.Value!.Id, DeliveryDiscrepancyType.FaltanteMercancia, "SKU-PAPEL-48",
            "Bulto papel 48 rollos", 200m, 190m, 3200m, "BULTO", "Faltan 10 bultos", "almacenista"));

        var liberateResult = await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(
            PodTripMasterId: dossier.Value.Id,
            AuditorUsername: "auditor_documental",
            SupervisorUsername: null,
            ApprovalNotes: "Intento de liberación anticipada"
        ));

        liberateResult.IsSuccess.Should().BeFalse();
        liberateResult.Error.Should().Contain("discrepancias, faltantes o daños pendientes");
    }

    [Fact]
    public async Task LiberateForBillingAsync_RejectsLiberation_WhenMandatoryDocumentsMissing()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 809, "ORD-2026-00809", "TRK-202610-00009", 58, "CLI-0058", "Colgate Palmolive",
            "San José Iturbide", "Parque Opción", DateTime.UtcNow, DateTime.UtcNow, "Higiene personal"));

        var uploaded = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(
            dossier.Value!.Id, PodDocumentType.FotoRampaManiobras, "foto_rampa.jpg", ".jpg",
            "https://storage.vortex.com/rampa.jpg", 700000, "hash999", "Chofer", "", "chofer"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(uploaded.Value!.Id, true, true, false, false, "Foto clara", "auditor"));

        var liberateResult = await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(
            PodTripMasterId: dossier.Value.Id,
            AuditorUsername: "auditor_documental",
            SupervisorUsername: null,
            ApprovalNotes: "Liberar con solo foto"
        ));

        liberateResult.IsSuccess.Should().BeFalse();
        liberateResult.Error.Should().Contain("Faltan documentos obligatorios");
    }

    [Fact]
    public async Task LiberateForBillingAsync_E1_National_LiberatesWithSingleAuditorApproval()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 810, "ORD-2026-00810", "TRK-202610-00010", 59, "CLI-0059", "Bimbo México",
            "Puebla", "Parque 5 de Mayo", DateTime.UtcNow, DateTime.UtcNow, "Panificación"));

        var uploaded = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(
            dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "remision_bimbo.pdf", ".pdf",
            "https://storage.vortex.com/bimbo.pdf", 1200000, "hashbimbo", "Almacén Puebla", "REC-9988", "chofer"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(uploaded.Value!.Id, true, true, true, true, "Sello y firma completos", "auditor"));

        var liberateResult = await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(
            PodTripMasterId: dossier.Value.Id,
            AuditorUsername: "auditor_documental_pedro",
            SupervisorUsername: null, 
            ApprovalNotes: "Documentación 100% cotejada conforme"
        ));

        liberateResult.IsSuccess.Should().BeTrue();
        liberateResult.Value!.IsLiberatedForBilling.Should().BeTrue();
        liberateResult.Value.Status.Should().Be(PodAuditStatus.AprobadoParaFacturacion);
        liberateResult.Value.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        liberateResult.Value.DigitalSealSha256.Length.Should().Be(64);
    }

    [Fact]
    public async Task LiberateForBillingAsync_E2_Ctpat_RejectsLiberation_WhenSupervisorApprovalMissing()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(2); 

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            2, 811, "ORD-2026-00811", "TRK-202610-00011", 60, "CLI-0060", "General Motors Ramos Arizpe",
            "Ramos Arizpe, COAH", "Complejo GM", DateTime.UtcNow, DateTime.UtcNow, "Motores de exportación Seguridad"));

        var doc1 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "rem.pdf", ".pdf", "uri1", 100, "h1", "GM Recibo", "11", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(doc1.Value!.Id, true, true, true, true, "OK", "a"));

        var doc2 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.CartaPorteOriginalSellada, "cp.pdf", ".pdf", "uri2", 100, "h2", "GM Recibo", "11", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(doc2.Value!.Id, true, true, true, true, "OK", "a"));

        var doc3 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.TicketBasculaDescarga, "bascula.pdf", ".pdf", "uri3", 100, "h3", "Bascula GM", "11", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(doc3.Value!.Id, true, true, true, true, "OK", "a"));

        var liberateResult = await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(
            PodTripMasterId: dossier.Value.Id,
            AuditorUsername: "auditor_ctpat_lucia",
            SupervisorUsername: null, 
            ApprovalNotes: "Aprobación simple"
        ));

        liberateResult.IsSuccess.Should().BeFalse();
        liberateResult.Error.Should().Contain("POD_DUAL_APPROVAL_REQUIRED");
    }

    [Fact]
    public async Task LiberateForBillingAsync_E2_Ctpat_RejectsLiberation_WhenScaleTicketOrCartaPorteMissing()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(2);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            2, 812, "ORD-2026-00812", "TRK-202610-00012", 61, "CLI-0061", "Ternium México",
            "San Nicolás de los Garza", "Planta Churubusco", DateTime.UtcNow, DateTime.UtcNow, "Rollos de acero"));

        var doc1 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "rem_ternium.pdf", ".pdf", "uri1", 100, "h1", "Ternium Recibo", "11", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(doc1.Value!.Id, true, true, true, true, "OK", "a"));

        var liberateResult = await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(
            PodTripMasterId: dossier.Value.Id,
            AuditorUsername: "auditor_ctpat",
            SupervisorUsername: "supervisor_facturacion",
            ApprovalNotes: "Falta bascula y carta porte"
        ));

        liberateResult.IsSuccess.Should().BeFalse();
        liberateResult.Error.Should().Contain("POD_MISSING_MANDATORY_DOCUMENTS");
    }

    [Fact]
    public async Task LiberateForBillingAsync_E2_Ctpat_SuccessfulDualApproval_GeneratesDigitalSealSha256()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(2);

        var dossier = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            2, 813, "ORD-2026-00813", "TRK-202610-00013", 62, "CLI-0062", "Stellantis Saltillo",
            "Derramadero, COAH", "Planta Ensamble", DateTime.UtcNow, DateTime.UtcNow, "Autopartes Seguridad"));

        var d1 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.RemisionSelladaCliente, "r.pdf", ".pdf", "u1", 10, "h1", "Stellantis", "1", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(d1.Value!.Id, true, true, true, true, "OK", "a"));

        var d2 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.CartaPorteOriginalSellada, "cp.pdf", ".pdf", "u2", 10, "h2", "Stellantis", "1", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(d2.Value!.Id, true, true, true, true, "OK", "a"));

        var d3 = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(dossier.Value!.Id, PodDocumentType.TicketBasculaDescarga, "b.pdf", ".pdf", "u3", 10, "h3", "Bascula", "1", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(d3.Value!.Id, true, true, true, true, "OK", "a"));

        var liberateResult = await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(
            PodTripMasterId: dossier.Value.Id,
            AuditorUsername: "auditor_ctpat_lucia",
            SupervisorUsername: "supervisor_facturacion_marco",
            ApprovalNotes: "Expediente Seguridad 100% calificado"
        ));

        liberateResult.IsSuccess.Should().BeTrue();
        liberateResult.Value!.IsLiberatedForBilling.Should().BeTrue();
        liberateResult.Value.DualSupervisorApprover.Should().Be("supervisor_facturacion_marco");
        liberateResult.Value.DigitalSealSha256.Should().HaveLength(64);
    }

    [Fact]
    public void EvaluateUploadSla_E1VsE2_DifferentThresholds()
    {
        var policyE1 = new DefaultPodControlPolicy();
        var policyE2 = new StrictProfilePodControlPolicy();

        var deliveryTime = DateTime.UtcNow.AddHours(-30); 

        var (slaOkE1, hoursE1, _) = policyE1.EvaluateUploadSla(deliveryTime, DateTime.UtcNow);
        slaOkE1.Should().BeTrue();
        hoursE1.Should().Be(30);

        var (slaOkE2, hoursE2, alertMsgE2) = policyE2.EvaluateUploadSla(deliveryTime, DateTime.UtcNow);
        slaOkE2.Should().BeFalse();
        hoursE2.Should().Be(30);
        alertMsgE2.Should().Contain("[POD_SLA_EXCEEDED]");
    }

    [Fact]
    public async Task MultiTenant_DataIsolation_Company1CannotAccessCompany2PodDossiers()
    {
        string sharedDb = Guid.NewGuid().ToString();

        var (_, serviceCompany2, _) = PodControlTestHelper.CreateTestEnvironment(companyId: 2, dbName: sharedDb);
        var created = await serviceCompany2.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            2, 901, "ORD-2026-00901", "TRK-00901", 99, "CLI-0099", "Exclusivo E2",
            "Nuevo Laredo", "Patio Aduana", DateTime.UtcNow, DateTime.UtcNow, "Confidencial"));

        created.IsSuccess.Should().BeTrue();
        int dossierId = created.Value!.Id;

        var (_, serviceCompany1, _) = PodControlTestHelper.CreateTestEnvironment(companyId: 1, dbName: sharedDb);
        var fetchResult = await serviceCompany1.GetByIdAsync(dossierId);

        fetchResult.IsSuccess.Should().BeFalse();
        fetchResult.Error.Should().Contain("No se encontró el expediente POD");
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_CalculatesMetricsAccurately()
    {
        var (_, service, _) = PodControlTestHelper.CreateTestEnvironment(1);

        await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 911, "ORD-00911", "TRK-00911", 71, "CLI-0071", "Cliente A", "CDMX", "Nave 1", DateTime.UtcNow, null, ""));

        var exp2 = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 912, "ORD-00912", "TRK-00912", 72, "CLI-0072", "Cliente B", "GDL", "Nave 2", DateTime.UtcNow, DateTime.UtcNow, ""));
        await service.CreateDiscrepancyAsync(new RegisterPodDiscrepancyRequest(exp2.Value!.Id, DeliveryDiscrepancyType.DanoOMercanciaRota, "SKU1", "Caja", 10, 8, 500, "PZA", "Rotura", "auditor"));

        var exp3 = await service.CreatePodDossierAsync(new CreatePodTripMasterRequest(
            1, 913, "ORD-00913", "TRK-00913", 73, "CLI-0073", "Cliente C", "MTY", "Nave 3", DateTime.UtcNow, DateTime.UtcNow, ""));
        var doc = await service.UploadDocumentAsync(new UploadPodDocumentFileRequest(exp3.Value!.Id, PodDocumentType.RemisionSelladaCliente, "rem.pdf", ".pdf", "u", 100, "h", "Recibo", "1", "c"));
        await service.AuditDocumentAsync(new AuditPodDocumentFileRequest(doc.Value!.Id, true, true, true, true, "OK", "a"));
        await service.LiberateForBillingAsync(new LiberatePodForBillingRequest(exp3.Value!.Id, "auditor", null, "OK"));

        var summary = await service.GetDashboardSummaryAsync();

        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalPendingReception.Should().Be(1);
        summary.Value.TotalWithDiscrepancies.Should().Be(1);
        summary.Value.TotalApprovedForBilling.Should().Be(1);
    }
}
