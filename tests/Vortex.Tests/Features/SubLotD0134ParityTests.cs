using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0134ParityTests
{
    private static VortexDbContext CreateDbContext(string name, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");
        return new VortexDbContext(options, tenantMock.Object);
    }

    [Fact]
    public async Task AbcConfiguraLogo_Should_EnforceAdminOnlyMimeSizeAndResizeDimensions()
    {
        using var db = CreateDbContext("D0134_Logos", 2);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(2);

        var service = new CorporateSecurityAndUserCredentialsService(
            db, policyMock.Object, NullLogger<CorporateSecurityAndUserCredentialsService>.Instance, null, tenantMock.Object);

        var validBytes = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };

        var nonAdmin = await service.UploadCompanyLogoLegacyAsync(new UploadCompanyLogoLegacyRequest(
            2, 1, "logo.png", "image/png", validBytes, 160, 80, "OPERADOR"));
        nonAdmin.IsSuccess.Should().BeFalse();
        nonAdmin.Error.Should().Contain("ADMIN");

        var tiny = await service.UploadCompanyLogoLegacyAsync(new UploadCompanyLogoLegacyRequest(
            2, 1, "tiny.png", "image/png", new byte[] { 1, 2 }, 160, 80, "ADMIN"));
        tiny.IsSuccess.Should().BeFalse();
        tiny.Error.Should().Be("¡Error no se agrego ningún archivo adjunto, intenta más tarde o llame a Soporte por favor!");

        var badMime = await service.UploadCompanyLogoLegacyAsync(new UploadCompanyLogoLegacyRequest(
            2, 1, "doc.pdf", "application/pdf", validBytes, 160, 80, "ADMIN"));
        badMime.IsSuccess.Should().BeFalse();

        var uploaded = await service.UploadCompanyLogoLegacyAsync(new UploadCompanyLogoLegacyRequest(
            2, 1, "corp.png", "image/png", validBytes, 160, 80, "ADMIN"));
        uploaded.IsSuccess.Should().BeTrue();
        uploaded.Value!.Message.Should().Be("Se ha agregado Correctamente el archivo adjunto");
        uploaded.Value.Logo.ThumbnailWidthPx.Should().Be(80);
        uploaded.Value.Logo.ThumbnailHeightPx.Should().Be(40);
        uploaded.Value.Logo.Sha256Checksum.Should().HaveLength(64);

        var deleted = await service.DeleteCompanyLogoLegacyAsync(2, uploaded.Value.Logo.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("¡Logotipo Empresa Eliminado!.");

        var missingDelete = await service.DeleteCompanyLogoLegacyAsync(2, uploaded.Value.Logo.Id, "ADMIN");
        missingDelete.IsSuccess.Should().BeFalse();
        missingDelete.Error.Should().Be("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");
    }

    [Fact]
    public async Task AbcContactosBeneficiarios_Should_LoadValidateAndSaveMailPreferences()
    {
        using var db = CreateDbContext("D0134_BeneficiarioMail", 1);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new BeneficiaryMasterService(db, policyMock.Object);

        var ben = new BeneficiaryMaster
        {
            CompanyId = 1,
            BeneficiaryCode = "BEN-MAIL-01",
            LegalName = "LOGISTICA DEL NORTE SA",
            TaxId = "LDN200101AB1",
            IsCustomer = true,
            IsVendor = true
        };
        db.BeneficiaryMasters.Add(ben);
        await db.SaveChangesAsync();

        var badEmail = await service.SaveBeneficiaryMailPreferencesLegacyAsync(
            new SaveBeneficiaryMailPreferencesLegacyRequest(1, ben.Id, true, false, "not-an-email", "", "ADMIN"));
        badEmail.IsSuccess.Should().BeFalse();

        var saved = await service.SaveBeneficiaryMailPreferencesLegacyAsync(
            new SaveBeneficiaryMailPreferencesLegacyRequest(
                1, ben.Id, true, true, "facturas@norte.mx; cobranza@norte.mx", "pagos@norte.mx", "ADMIN"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Información registrada correctamente");

        var loaded = await service.GetBeneficiaryMailPreferencesLegacyAsync(1, ben.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.SendInvoiceEmails.Should().BeTrue();
        loaded.Value.SendPaymentEmails.Should().BeTrue();
        loaded.Value.InvoiceEmails.Should().Be("facturas@norte.mx, cobranza@norte.mx");
        loaded.Value.PaymentEmails.Should().Be("pagos@norte.mx");
    }

    [Fact]
    public async Task AbcContraRecibo_Should_EnforceVendorDualCurrencyTotalsDateToggleAndCancel()
    {
        using var db = CreateDbContext("D0134_VendorContraReceipt", 1);
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IVendorContraReceiptPolicy>(1)).Returns(new DefaultVendorContraReceiptPolicy());
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new VendorContraReceiptService(
            db, policyMock.Object, tenantMock.Object, NullLogger<VendorContraReceiptService>.Instance);

        var noVendor = await service.SearchPendingInvoicesForVendorLegacyAsync(1, 0);
        noVendor.IsSuccess.Should().BeFalse();
        noVendor.Error.Should().Be("Selecciona un proveedor.");

        var vendor = new BeneficiaryMaster
        {
            CompanyId = 1,
            BeneficiaryCode = "PROV-CR-1",
            LegalName = "REFACCIONES INDUSTRIALES SA",
            TaxId = "RIN190505XZ2",
            IsVendor = true
        };
        db.BeneficiaryMasters.Add(vendor);
        await db.SaveChangesAsync();

        var invMxn = new VendorPayableInvoice
        {
            CompanyId = 1, BeneficiaryId = vendor.Id, VendorRfc = vendor.TaxId, VendorName = vendor.LegalName,
            InvoiceSeries = "A", InvoiceFolio = "1001", UuidFiscal = "UUID-MXN-1001", Currency = "MXN",
            Subtotal = 1000m, TaxIva = 160m, TaxRetIva = 40m, TaxRetIsr = 10m, TotalAmount = 1110m, CurrentBalance = 1110m,
            IssueDate = DateTime.UtcNow.AddDays(-5), DueDate = DateTime.UtcNow.AddDays(25), ReceptionDate = DateTime.UtcNow
        };
        var invUsd = new VendorPayableInvoice
        {
            CompanyId = 1, BeneficiaryId = vendor.Id, VendorRfc = vendor.TaxId, VendorName = vendor.LegalName,
            InvoiceSeries = "U", InvoiceFolio = "2001", UuidFiscal = "UUID-USD-2001", Currency = "USD",
            Subtotal = 500m, TaxIva = 80m, TaxRetIva = 0m, TaxRetIsr = 0m, TotalAmount = 580m, CurrentBalance = 580m,
            IssueDate = DateTime.UtcNow.AddDays(-2), DueDate = DateTime.UtcNow.AddDays(28), ReceptionDate = DateTime.UtcNow
        };
        db.VendorPayableInvoices.AddRange(invMxn, invUsd);
        await db.SaveChangesAsync();

        var initialDate = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);
        var draft = await service.SaveVendorContraReceiptHeaderLegacyAsync(new SaveVendorContraReceiptHeaderLegacyRequest(
            1, null, vendor.Id, "TOK-D0134", initialDate, initialDate.AddDays(30), "Recepcion inicial", "CAPTURISTA", false));
        draft.IsSuccess.Should().BeTrue();
        draft.Value!.ContraReceipt!.Status.Should().Be(ContraReceiptStatus.Draft);

        var emptyLink = await service.LinkInvoicesToContraReceiptLegacyAsync(
            new BatchInvoicesToContraReceiptLegacyRequest(1, draft.Value.ContraReceipt.Id, "TOK-D0134", new List<int>(), "CAPTURISTA"));
        emptyLink.IsSuccess.Should().BeFalse();
        emptyLink.Error.Should().Be("No se ha seleccionado ninguna factura.");

        var linked = await service.LinkInvoicesToContraReceiptLegacyAsync(
            new BatchInvoicesToContraReceiptLegacyRequest(1, draft.Value.ContraReceipt.Id, "TOK-D0134", new List<int> { invMxn.Id, invUsd.Id }, "CAPTURISTA"));
        linked.IsSuccess.Should().BeTrue();
        linked.Value!.Message.Should().Be("Todas las Facturas fueron relacionadas.");

        var dualTotals = await service.GetDualCurrencyTotalsLegacyAsync(1, draft.Value.ContraReceipt.Id);
        dualTotals.IsSuccess.Should().BeTrue();
        dualTotals.Value!.MxnTotals.TotalAmount.Should().Be(1110m);
        dualTotals.Value.MxnTotals.VatRetainedAmount.Should().Be(40m);
        dualTotals.Value.UsdTotals.TotalAmount.Should().Be(580m);

        var noDateUpdate = await service.UpdateContraReceiptDateIfEnabledLegacyAsync(
            new UpdateContraReceiptDateLegacyRequest(1, draft.Value.ContraReceipt.Id, initialDate.AddDays(10), "CAPTURISTA"));
        noDateUpdate.Value!.DateUpdated.Should().BeFalse();

        db.CompanySystemConfigurationParameters.Add(new CompanySystemConfigurationParameter
        {
            CompanyId = 1, ParameterKey = "ActuFechaContrareciboAlCambio", ParameterValue = "true", ValueType = "BOOL"
        });
        await db.SaveChangesAsync();

        var yesDateUpdate = await service.UpdateContraReceiptDateIfEnabledLegacyAsync(
            new UpdateContraReceiptDateLegacyRequest(1, draft.Value.ContraReceipt.Id, initialDate.AddDays(10), "CAPTURISTA"));
        yesDateUpdate.Value!.DateUpdated.Should().BeTrue();

        var committed = await service.SaveVendorContraReceiptHeaderLegacyAsync(new SaveVendorContraReceiptHeaderLegacyRequest(
            1, draft.Value.ContraReceipt.Id, vendor.Id, "TOK-D0134", initialDate.AddDays(10), initialDate.AddDays(40), "Final", "CAPTURISTA", true));
        committed.Value!.Message.Should().Be($"El contra recibo  <b>{draft.Value.ContraReceipt.Id}</b> fue guardado!.");

        var cancelEmpty = await service.CancelContraReceiptLegacyAsync(1, 0, "CAPTURISTA");
        cancelEmpty.Error.Should().Be("Seleccione Contra Recibo para eliminar!! ");

        var cancelled = await service.CancelContraReceiptLegacyAsync(1, draft.Value.ContraReceipt.Id, "CAPTURISTA");
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value.Should().Be("Contra Recibo Cancelado !! ");
    }

    [Fact]
    public async Task AbcContraReciboFact_Should_CreateLinkPreventConflictUnlinkAndDelete()
    {
        using var db = CreateDbContext("D0134_BillingContraReceipt", 1);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FreightBillingService(db, policyMock.Object, NullLogger<FreightBillingService>.Instance);

        var delZero = await service.DeleteCustomerContraReceiptLegacyAsync(1, 0, "USR");
        delZero.IsSuccess.Should().BeFalse();
        delZero.Error.Should().Be("Seleccione Contra Recibo para eliminar!! ");

        var fi = new FreightInvoice
        {
            CompanyId = 1, CustomerId = 901, CustomerName = "CLIENTE CORPORATIVO", CustomerRfc = "CCO101010AA1",
            Serie = "F", Folio = "F-9001", Subtotal = 2000m, VatAmount = 320m, RetentionVatAmount = 80m, TotalAmount = 2240m,
            Status = FreightInvoiceStatus.Stamped
        };
        db.FreightInvoices.Add(fi);
        await db.SaveChangesAsync();

        var saved = await service.SaveCustomerContraReceiptLegacyAsync(new SaveCustomerContraReceiptLegacyRequest(
            1, null, DateTime.UtcNow, DateTime.UtcNow, DateTime.UtcNow.AddDays(15), "MESA RECEPCION",
            901, "CLIENTE CORPORATIVO", "Revision", new List<int> { fi.Id }, "BILLING_USR"));
        saved.IsSuccess.Should().BeTrue();
        int crId = saved.Value!.ContraReceipt!.Id;
        saved.Value.Message.Should().Be($"El contra recibo  <b>{crId}</b> fue Agregado!.");
        saved.Value.ContraReceipt.LinkedInvoices.Should().HaveCount(1);

        var conflict = await service.SaveCustomerContraReceiptLegacyAsync(new SaveCustomerContraReceiptLegacyRequest(
            1, null, DateTime.UtcNow, null, null, "OTRO RECIBE", 901, "CLIENTE CORPORATIVO", "", new List<int> { fi.Id }, "BILLING_USR"));
        conflict.IsSuccess.Should().BeFalse();

        int linkId = saved.Value.ContraReceipt.LinkedInvoices[0].Id;
        var unlinked = await service.UnlinkCustomerContraReceiptInvoiceLegacyAsync(1, linkId, "BILLING_USR");
        unlinked.IsSuccess.Should().BeTrue();
        unlinked.Value!.Message.Should().Be("Factura Desligada.");
        unlinked.Value.ContraReceipt!.LinkedInvoices.Should().BeEmpty();

        var deleted = await service.DeleteCustomerContraReceiptLegacyAsync(1, crId, "BILLING_USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Contra Recibo Eliminado! ");
    }
}
