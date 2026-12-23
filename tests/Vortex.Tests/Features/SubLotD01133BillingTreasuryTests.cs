using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01133BillingTreasuryTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_SubLotD01133_BT_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static (BillingAndCfdiService Service, VortexDbContext Context) CreateBillingService()
    {
        var context = CreateInMemoryDbContext();
        var logger = new Mock<ILogger<BillingAndCfdiService>>();

        var service = new BillingAndCfdiService(
            context,
            logger.Object);

        return (service, context);
    }

    private static (TreasuryService Service, VortexDbContext Context) CreateTreasuryService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var pacService = new Mock<IPacTimbradoService>();
        var logger = new Mock<ILogger<TreasuryService>>();

        var v1 = new Mock<IValidator<CreateBankAccountRequest>>();
        var v2 = new Mock<IValidator<CreateBankMovementRequest>>();
        var v3 = new Mock<IValidator<ReconcileBankMovementRequest>>();
        var v4 = new Mock<IValidator<CreatePaymentComplementRequest>>();

        var service = new TreasuryService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            pacService.Object,
            logger.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    [Fact]
    public async Task L680_EmailOutbox_AttachFileAndMarkAsRead_WorksCorrectly()
    {
        var (service, context) = CreateBillingService();

        var email = new EmailOutboxDetailAttachmentRecord
        {
            CompanyId = 1,
            MailBoxId = 101,
            SenderEmail = "facturacion@proveedor.com",
            RecipientEmail = "cuentasporpagar@vortex.com",
            Subject = "Factura F-9901 CFDI XML y PDF",
            Body = "Adjuntamos comprobante fiscal digital",
            ReceivedDate = DateTime.UtcNow,
            HasAttachments = false,
            IsRead = false
        };
        context.EmailOutboxDetailAttachmentRecords.Add(email);
        await context.SaveChangesAsync();

        // 1. Adjuntar PDF
        var attachReq = new AttachFileToEmailRequest(1, email.Id, "F9901.pdf", "application/pdf", 145020, 501);
        var attachRes = await service.AttachFileToEmailAsync(attachReq);
        attachRes.IsSuccess.Should().BeTrue();

        // 2. Marcar como leído
        var readReq = new MarkEmailAsReadRequest(1, email.Id, "AuditorFiscal");
        var readRes = await service.MarkEmailAsReadAsync(readReq);
        readRes.IsSuccess.Should().BeTrue();

        // 3. Consultar y verificar estado
        var filterReq = new EmailOutboxFilterRequest(1, 101, null, true, true);
        var listRes = await service.GetEmailOutboxDetailsAsync(filterReq);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].AttachmentFileName.Should().Be("F9901.pdf");
        listRes.Value[0].IsRead.Should().BeTrue();
        listRes.Value[0].ReadBy.Should().Be("AuditorFiscal");
    }

    [Fact]
    public async Task L681_BeneficiaryCustomerPortfolio_QueryAndUpdateCreditTerms_WorksCorrectly()
    {
        var (service, context) = CreateTreasuryService();

        var beneficiary = new BeneficiaryCustomerPortfolioRecord
        {
            CompanyId = 1,
            BeneficiaryCode = "BEN-0045",
            BeneficiaryName = "Distribuidora de Lubricantes Vortex",
            TaxId = "DLV010101XYZ",
            BeneficiaryType = "PROVEEDOR",
            CreditLimit = 250000m,
            CreditDays = 30,
            CurrentBalance = 120000m,
            OverdueBalance = 0m,
            PaymentTerms = "CREDITO 30 DIAS",
            Status = "ACTIVO"
        };
        context.BeneficiaryCustomerPortfolioRecords.Add(beneficiary);
        await context.SaveChangesAsync();

        // Actualizar términos de crédito
        var updateReq = new UpdateBeneficiaryCreditTermsRequest(1, beneficiary.Id, 500000m, 45, "CREDITO 45 DIAS");
        var updateRes = await service.UpdateBeneficiaryCreditTermsAsync(updateReq);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.CreditLimit.Should().Be(500000m);
        updateRes.Value.CreditDays.Should().Be(45);
        updateRes.Value.PaymentTerms.Should().Be("CREDITO 45 DIAS");

        // Consultar cartera
        var listRes = await service.GetBeneficiaryCustomerPortfolioAsync(new BeneficiaryPortfolioFilterRequest(1, "PROVEEDOR"));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task L682_BeneficiaryAttachment_UploadAndVerify_WorksCorrectly()
    {
        var (service, context) = CreateTreasuryService();

        var uploadReq = new UploadBeneficiaryAttachmentRequest(
            1, 10, "CONSTANCIA_SITUACION_FISCAL", "CSF Oficial SAT 2026",
            "csf_ben10.pdf", "pdf", 256000, "/storage/beneficiarios/10/csf.pdf",
            "GestorCompras", new DateTime(2027, 1, 1));

        var uploadRes = await service.UploadBeneficiaryAttachmentAsync(uploadReq);
        uploadRes.IsSuccess.Should().BeTrue();
        uploadRes.Value.Status.Should().Be("ACTIVO");
        uploadRes.Value.IsVerified.Should().BeFalse();

        // Verificar y aprobar adjunto
        var verifyReq = new VerifyBeneficiaryAttachmentRequest(1, uploadRes.Value.Id, true, "CSF vigente con CIF legible", "AuditorCumplimiento");
        var verifyRes = await service.VerifyBeneficiaryAttachmentAsync(verifyReq);
        verifyRes.IsSuccess.Should().BeTrue();

        var listRes = await service.GetBeneficiaryAttachmentsAsync(new BeneficiaryAttachmentFilterRequest(1, 10, "CONSTANCIA_SITUACION_FISCAL", true));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].Status.Should().Be("VERIFICADO");
        listRes.Value[0].VerifiedBy.Should().Be("AuditorCumplimiento");
    }
}
