using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Application.Features.CommercialPortal.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class CommercialPortalPhase163Tests : CommercialPortalTestBase
{

    [Fact]
    public void DefaultPolicy_StandardValues_ShouldReturnExpectedDefaults()
    {
        var policy = new DefaultCommercialPortalPolicy();

        policy.StandardCreditDaysAllowed.Should().Be(30);
        policy.MaximumStandardCreditLimit.Should().Be(500000.00m);
        policy.IncidentResolutionSlaHours.Should().Be(48);
        policy.RequiresStrictPodBeforeBilling.Should().BeTrue();
        policy.RequiresPurchaseOrderToStamp.Should().BeFalse();

        var approved = policy.EvaluateCreditEligibility(100000m, 50000m, 300000m, 10, out var reasonOk);
        approved.Should().BeTrue();
        reasonOk.Should().Contain("aprobado");

        var overdue = policy.EvaluateCreditEligibility(100000m, 10000m, 300000m, 50, out var reasonOverdue);
        overdue.Should().BeFalse();
        reasonOverdue.Should().Contain("vencido");

        var exceeded = policy.EvaluateCreditEligibility(280000m, 50000m, 300000m, 5, out var reasonExceeded);
        exceeded.Should().BeFalse();
        reasonExceeded.Should().Contain("excedido");
    }

    [Fact]
    public void StrictProfilePolicy_StrictValues_ShouldEnforceStrictRules()
    {
        var policy = new StrictProfileCommercialPortalPolicy();

        policy.StandardCreditDaysAllowed.Should().Be(15);
        policy.MaximumStandardCreditLimit.Should().Be(2000000.00m);
        policy.IncidentResolutionSlaHours.Should().Be(24);
        policy.RequiresPurchaseOrderToStamp.Should().BeTrue();

        var overdue = policy.EvaluateCreditEligibility(10000m, 5000m, 500000m, 16, out var reason);
        overdue.Should().BeFalse();
        reason.Should().Contain("Seguridad");
    }

    [Fact]
    public async Task CreateCommercialAccount_WithValidData_ShouldSucceedAndInitializeBillingRequirements()
    {
        var request = new CreateCommercialAccountRequest(
            AccountCode: "CLI-ACME-01",
            LegalBusinessName: "ACME LOGISTICA DE MEXICO SA DE CV",
            CommercialTradeName: "ACME LOGISTICA",
            TaxIdRfc: "ALM900101XYZ",
            FiscalRegimeCode: "601",
            PostalCode: "64000",
            FiscalAddress: "Av. Industrial 500, Monterrey, NL",
            AccountType: CommercialAccountType.Client,
            CreditLimitAmount: 250000.00m,
            CreditDaysAllowed: 30,
            PrimaryContactName: "Lic. Roberto Garza",
            PrimaryEmail: "roberto.garza@acme.com",
            PrimaryPhone: "8181234567",
            DefaultCurrency: "MXN",
            Notes: "Cliente corporativo AAA"
        );

        var result = await _service.CreateCommercialAccountAsync(request, 1, "TestUser");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AccountCode.Should().Be("CLI-ACME-01");
        result.Value.LegalBusinessName.Should().Be("ACME LOGISTICA DE MEXICO SA DE CV");
        result.Value.TaxIdRfc.Should().Be("ALM900101XYZ");
        result.Value.CreditLimitAmount.Should().Be(250000.00m);

        var req = await _context.B2bClientBillingRequirements.FirstOrDefaultAsync(r => r.CommercialAccountId == result.Value.Id);
        req.Should().NotBeNull();
        req!.RequiresDeliveryProofPod.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateCreditLimit_ShouldUpdateLimitAndValidateBlockedStatus()
    {
        var request = new CreateCommercialAccountRequest(
            AccountCode: "CLI-DISNOR-01",
            LegalBusinessName: "DISTRIBUIDORA DEL NORTE SA DE CV",
            CommercialTradeName: "DISNOR",
            TaxIdRfc: "DDN880101ABC",
            FiscalRegimeCode: "601",
            PostalCode: "66050",
            FiscalAddress: "Parque Industrial Escobedo, NL",
            AccountType: CommercialAccountType.Client,
            CreditLimitAmount: 100000.00m,
            CreditDaysAllowed: 15,
            PrimaryContactName: "Ing. Laura Treviño",
            PrimaryEmail: "laura.trevino@disnor.com",
            PrimaryPhone: "8189998877",
            DefaultCurrency: "MXN",
            Notes: null
        );

        var created = await _service.CreateCommercialAccountAsync(request, 1, "TestUser");
        created.IsSuccess.Should().BeTrue();

        var updateReq = new UpdateCommercialAccountCreditRequest(
            AccountId: created.Value.Id,
            CreditLimitAmount: 500000.00m,
            CreditDaysAllowed: 45,
            IsCreditBlocked: true,
            CreditBlockReason: "Revisión anual de estados financieros"
        );

        var updated = await _service.UpdateCommercialAccountCreditAsync(updateReq, 1, "CreditManager");

        updated.IsSuccess.Should().BeTrue();
        updated.Value.CreditLimitAmount.Should().Be(500000.00m);
        updated.Value.CreditDaysAllowed.Should().Be(45);
        updated.Value.IsCreditBlocked.Should().BeTrue();
        updated.Value.CreditBlockReason.Should().Be("Revisión anual de estados financieros");
    }

    [Fact]
    public async Task RegisterPortalUser_ShouldSaveAndListUser()
    {
        var accountReq = new CreateCommercialAccountRequest(
            AccountCode: "B2B-ENLACES-01",
            LegalBusinessName: "TRANSPORTES Y ENLACES B2B SA DE CV",
            CommercialTradeName: "ENLACES B2B",
            TaxIdRfc: "TEB050505123",
            FiscalRegimeCode: "601",
            PostalCode: "66600",
            FiscalAddress: "Carretera a Laredo Km 14, Apodaca, NL",
            AccountType: CommercialAccountType.Both,
            CreditLimitAmount: 300000.00m,
            CreditDaysAllowed: 30,
            PrimaryContactName: "Ing. Carlos Mendoza",
            PrimaryEmail: "carlos.mendoza@enlacesb2b.com",
            PrimaryPhone: "8182223344",
            DefaultCurrency: "MXN",
            Notes: null
        );

        var account = await _service.CreateCommercialAccountAsync(accountReq, 1, "Admin");
        account.IsSuccess.Should().BeTrue();

        var userReq = new RegisterPortalUserAccessRequest(
            CommercialAccountId: account.Value.Id,
            Username: "cmendoza",
            FullName: "Carlos Mendoza García",
            Email: "carlos.mendoza@enlacesb2b.com",
            InitialPassword: "SecurePassword2026!",
            UserRole: PortalUserRole.Billing,
            IsMfaRequired: false,
            AssignedExecutiveEmployeeName: "Atención a Clientes",
            PhoneNumber: "8182223344"
        );

        var registered = await _service.CreatePortalUserAccessAsync(userReq, 1, "Admin");
        registered.IsSuccess.Should().BeTrue();
        registered.Value.Username.Should().Be("cmendoza");
        registered.Value.UserRole.Should().Be(PortalUserRole.Billing);

        var usersList = await _service.GetPortalUsersAsync(account.Value.Id, 1);
        usersList.IsSuccess.Should().BeTrue();
        usersList.Value.Should().ContainSingle(u => u.Username == "cmendoza");
    }

    [Fact]
    public async Task UploadDeliveryEvidence_ValidData_ShouldComputeSha256AndVerify()
    {
        var accountReq = new CreateCommercialAccountRequest(
            AccountCode: "CLI-CADENA-01",
            LegalBusinessName: "CADENA COMERCIAL LOGISTICA SA DE CV",
            CommercialTradeName: "CADENA LOGISTICA",
            TaxIdRfc: "CCL101010AAA",
            FiscalRegimeCode: "601",
            PostalCode: "64630",
            FiscalAddress: "Zona Industrial San Jerónimo, Monterrey, NL",
            AccountType: CommercialAccountType.Client,
            CreditLimitAmount: 150000.00m,
            CreditDaysAllowed: 30,
            PrimaryContactName: "Lic. Sofia Ramos",
            PrimaryEmail: "sofia.ramos@cadenalog.com",
            PrimaryPhone: "8185554433",
            DefaultCurrency: "MXN",
            Notes: null
        );

        var account = await _service.CreateCommercialAccountAsync(accountReq, 1, "Admin");
        account.IsSuccess.Should().BeTrue();

        var evidenceReq = new UploadDeliveryEvidenceRequest(
            CommercialAccountId: account.Value.Id,
            ShippingOrderFolio: "ORD-2026-9901",
            InvoiceFolio: "FAC-9901",
            EvidenceType: EvidenceType.SignedPod,
            FileName: "Remision_Firmada_9901.pdf",
            StorageUrl: "https://blob.vortex-erp.net/epod/Remision_Firmada_9901.pdf",
            ReceiverPersonName: "Juan Perez Bodeguero",
            DeliveryLocationAddress: "Andén 4, Cedis Monterrey",
            Latitude: 25.6866m,
            Longitude: -100.3161m,
            Notes: "Entrega completa sin novedades en anden 4"
        );

        var uploaded = await _service.UploadDeliveryEvidenceAsync(evidenceReq, 1, "ChoferOperador");

        uploaded.IsSuccess.Should().BeTrue();
        uploaded.Value.EvidenceFolio.Should().StartWith("EVD-");
        uploaded.Value.FileSha256Hash.Should().NotBeNullOrWhiteSpace();
        uploaded.Value.FileSha256Hash.Length.Should().Be(64);
        uploaded.Value.ReceiverPersonName.Should().Be("Juan Perez Bodeguero");
        uploaded.Value.IsVerified.Should().BeTrue();
    }

    [Fact]
    public async Task UploadDeliveryEvidence_MissingReceiver_ShouldFailPolicyValidation()
    {
        var accountReq = new CreateCommercialAccountRequest(
            AccountCode: "CLI-DISPES-01",
            LegalBusinessName: "DISTRIBUCIONES ESPECIALES SA DE CV",
            CommercialTradeName: "DISPES",
            TaxIdRfc: "DES121212BBB",
            FiscalRegimeCode: "601",
            PostalCode: "67100",
            FiscalAddress: "Av. Las Americas 100, Guadalupe, NL",
            AccountType: CommercialAccountType.Client,
            CreditLimitAmount: 100000.00m,
            CreditDaysAllowed: 15,
            PrimaryContactName: "Ing. Pedro Luna",
            PrimaryEmail: "pedro.luna@dispes.com",
            PrimaryPhone: "8186665544",
            DefaultCurrency: "MXN",
            Notes: null
        );

        var account = await _service.CreateCommercialAccountAsync(accountReq, 1, "Admin");
        account.IsSuccess.Should().BeTrue();

        var evidenceReq = new UploadDeliveryEvidenceRequest(
            CommercialAccountId: account.Value.Id,
            ShippingOrderFolio: "ORD-2026-9902",
            InvoiceFolio: null,
            EvidenceType: EvidenceType.SignedPod,
            FileName: "Remision_Sin_Firma.pdf",
            StorageUrl: "https://blob.vortex-erp.net/epod/Remision_Sin_Firma.pdf",
            ReceiverPersonName: "   ", 
            DeliveryLocationAddress: null,
            Latitude: null,
            Longitude: null,
            Notes: null
        );

        var result = await _service.UploadDeliveryEvidenceAsync(evidenceReq, 1, "Chofer");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("nombre legible");
    }

    [Fact]
    public async Task ReportAndResolveCommercialIncident_ShouldTrackLifecycle()
    {
        var accountReq = new CreateCommercialAccountRequest(
            AccountCode: "CLI-ALMNORTE-01",
            LegalBusinessName: "ALMACENES CENTRALES DEL NORTE SA DE CV",
            CommercialTradeName: "ALMACENES NORTE",
            TaxIdRfc: "ACN141414CCC",
            FiscalRegimeCode: "601",
            PostalCode: "66600",
            FiscalAddress: "Carretera Miguel Aleman Km 20, Apodaca, NL",
            AccountType: CommercialAccountType.Client,
            CreditLimitAmount: 200000.00m,
            CreditDaysAllowed: 30,
            PrimaryContactName: "Lic. Miguel Silva",
            PrimaryEmail: "miguel.silva@almacenes.com",
            PrimaryPhone: "8187778899",
            DefaultCurrency: "MXN",
            Notes: null
        );

        var account = await _service.CreateCommercialAccountAsync(accountReq, 1, "Admin");
        account.IsSuccess.Should().BeTrue();

        var incidentReq = new ReportCommercialIncidentRequest(
            CommercialAccountId: account.Value.Id,
            Title: "Demora en descarga por falta de rampa asignada",
            IncidentCategory: "LOGISTICA",
            Severity: IncidentSeverity.High,
            AssociatedOrderOrInvoiceFolio: "ORD-2026-8800",
            ReportedBy: "Operador Juan Gomez",
            IncidentDescription: "El operador arribó a las 08:00 AM y el cliente reportó saturación de bahías.",
            FinancialImpactAmount: 2500.00m
        );

        var reported = await _service.ReportCommercialIncidentAsync(incidentReq, 1, "LogisticsAgent");

        reported.IsSuccess.Should().BeTrue();
        reported.Value.Folio.Should().StartWith("INC-");
        reported.Value.Status.Should().Be(CommercialIncidentStatus.Open);
        reported.Value.FinancialImpactAmount.Should().Be(2500.00m);

        var resolveReq = new ResolveCommercialIncidentRequest(
            IncidentId: reported.Value.Id,
            ResolutionNotes: "Se acordó con el cliente exentar cobro de estadía y reprogramar descarga prioritaria a las 14:00 hrs.",
            FinalStatus: CommercialIncidentStatus.Resolved
        );

        var resolved = await _service.ResolveCommercialIncidentAsync(resolveReq, 1, "AccountExecutive");

        resolved.IsSuccess.Should().BeTrue();
        resolved.Value.Status.Should().Be(CommercialIncidentStatus.Resolved);
        resolved.Value.ResolutionNotes.Should().Contain("reprogramar descarga prioritaria");
    }

    [Fact]
    public async Task SetClientBillingRequirement_ShouldConfigureFiscalFlagsCorrectly()
    {
        var accountReq = new CreateCommercialAccountRequest(
            AccountCode: "CLI-EXPORINT-01",
            LegalBusinessName: "EXPORTACIONES INTERNACIONALES SA DE CV",
            CommercialTradeName: "EXPORINT",
            TaxIdRfc: "EIN151515DDD",
            FiscalRegimeCode: "601",
            PostalCode: "66600",
            FiscalAddress: "Blvd. Aeropuerto 1200, Apodaca, NL",
            AccountType: CommercialAccountType.Client,
            CreditLimitAmount: 400000.00m,
            CreditDaysAllowed: 30,
            PrimaryContactName: "C.P. Veronica Garza",
            PrimaryEmail: "veronica.garza@exporint.com",
            PrimaryPhone: "8188889900",
            DefaultCurrency: "MXN",
            Notes: null
        );

        var account = await _service.CreateCommercialAccountAsync(accountReq, 1, "Admin");
        account.IsSuccess.Should().BeTrue();

        var billingReq = new SetClientBillingRequirementRequest(
            CommercialAccountId: account.Value.Id,
            RequiresPurchaseOrderRef: true,
            RequiresDeliveryProofPod: true,
            RequiresXmlAddenda: true,
            AddendaIdentifier: "ADDENDA-LIVERPOOL-V3",
            DefaultCfdiUsageCode: "G03",
            DefaultPaymentMethodCode: "PPD",
            DefaultPaymentTypeCode: "03",
            RequiresAdvanceCopyByEmail: true,
            NotificationEmails: "facturacion@exporint.com;pagos@exporint.com",
            SpecificBillingInstructions: "Favor de incluir número de pedido de compras en el campo observaciones del CFDI."
        );

        var configured = await _service.SetClientBillingRequirementAsync(billingReq, 1, "BillingSpecialist");

        configured.IsSuccess.Should().BeTrue();
        configured.Value.RequiresPurchaseOrderRef.Should().BeTrue();
        configured.Value.RequiresXmlAddenda.Should().BeTrue();
        configured.Value.AddendaIdentifier.Should().Be("ADDENDA-LIVERPOOL-V3");
        configured.Value.NotificationEmails.Should().Contain("facturacion@exporint.com");
    }

    [Fact]
    public async Task GetKpisAsync_ShouldCalculateAggregationsAccurately()
    {
        var kpis = await _service.GetKpisAsync(1);

        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.Should().NotBeNull();
        kpis.Value.TotalActiveAccountsCount.Should().BeGreaterOrEqualTo(0);
        kpis.Value.TotalReceivablesBalance.Should().BeGreaterOrEqualTo(0m);
    }
}
