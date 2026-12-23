// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01131FleetGovernanceBillingTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01131FleetGovernanceBillingTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "SubLotD01131FGB_" + Guid.NewGuid().ToString())
            .Options;
        var context = new VortexDbContext(options);

        context.Companies.Add(new Company(1, "Vortex Logistics Uno SA", "Vortex Uno", "VLU010101AAA", "VL1"));
        context.Companies.Add(new Company(2, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
        context.SaveChanges();

        return context;
    }

    private static (FleetMasterService Service, VortexDbContext Context) CreateFleetMasterService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var v1 = new Mock<IValidator<CreateUnitRequest>>();
        var v2 = new Mock<IValidator<UpdateUnitRequest>>();
        var v3 = new Mock<IValidator<CreateCompanyRequest>>();
        var v4 = new Mock<IValidator<UpdateCompanyRequest>>();

        var service = new FleetMasterService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            NullLogger<FleetMasterService>.Instance,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    private static (CorporateGovernanceService Service, VortexDbContext Context) CreateCorporateGovernanceService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);

        var service = new CorporateGovernanceService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        return (service, context);
    }

    private static (BillingAndCfdiService Service, VortexDbContext Context) CreateBillingService()
    {
        var context = CreateInMemoryDbContext();
        var service = new BillingAndCfdiService(context, NullLogger<BillingAndCfdiService>.Instance, null);
        return (service, context);
    }

    [Fact]
    public async Task L670_DieselFuelVoucher_GetInfo_Authorize_AndReject_FollowsLegacyRules()
    {
        var (service, context) = CreateFleetMasterService();

        var voucher1 = new DieselFuelVoucherAuthorizationRecord
        {
            CompanyId = 1,
            VoucherId = 8801,
            ProviderName = "ESTACION DE SERVICIO EL NORTE",
            RelatedTripLogFolio = "BIT-2026-90",
            UnitNumber = "TR-301",
            OperatorCode = "OP-10",
            OperatorName = "RODRIGO MARTINEZ",
            RequestingOperatorName = "RODRIGO MARTINEZ",
            HologramCode = "HOLO-9988",
            FuelType = "DIESEL",
            RequestedLiters = 450.0000m,
            VoucherAmount = 11250.0000m,
            IsTankFull = true,
            HasOperatorCharge = false,
            HasCgiDelivery = true,
            Comments = "VALE AUTORIZADO RUTA FORANEA",
            Status = "PENDIENTE",
            VoucherDate = DateTime.UtcNow
        };
        var voucher2 = new DieselFuelVoucherAuthorizationRecord
        {
            CompanyId = 1,
            VoucherId = 8802,
            ProviderName = "ESTACION GASOLINERA REGIO",
            RelatedTripLogFolio = "BIT-2026-91",
            UnitNumber = "TR-302",
            OperatorCode = "OP-11",
            OperatorName = "FERNANDO DIAZ",
            RequestingOperatorName = "FERNANDO DIAZ",
            HologramCode = "HOLO-9989",
            FuelType = "DIESEL",
            RequestedLiters = 200.0000m,
            VoucherAmount = 5000.0000m,
            IsTankFull = false,
            HasOperatorCharge = true,
            HasCgiDelivery = false,
            Comments = "VALE EXCEDENTE",
            Status = "PENDIENTE",
            VoucherDate = DateTime.UtcNow
        };
        context.DieselFuelVoucherAuthorizationRecords.AddRange(voucher1, voucher2);
        await context.SaveChangesAsync();

        // 1. Get info
        var infoRes = await service.GetDieselFuelVoucherInfoAsync(new DieselFuelVoucherInfoRequestDto(1, 8801));
        infoRes.IsSuccess.Should().BeTrue();
        infoRes.Value.CanAuthorizeOrReject.Should().BeTrue();
        infoRes.Value.RequestedLiters.Should().Be(450.0000m);

        // 2. Authorize
        var authRes = await service.AuthorizeDieselFuelVoucherAsync(
            new AuthorizeDieselFuelVoucherRequestDto(1, 8801, "autoriza@vortex.com", "gerente_combustible"));
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Should().BeTrue();

        var v1Db = await context.DieselFuelVoucherAuthorizationRecords.FindAsync(voucher1.Id);
        v1Db!.Status.Should().Be("AUTORIZADO");
        v1Db.AuthorizedBy.Should().Be("gerente_combustible");

        // 3. Reject
        var rejectRes = await service.RejectDieselFuelVoucherAsync(
            new RejectDieselFuelVoucherRequestDto(1, 8802, "rechaza@vortex.com", "gerente_combustible"));
        rejectRes.IsSuccess.Should().BeTrue();
        rejectRes.Value.Should().BeTrue();

        var v2Db = await context.DieselFuelVoucherAuthorizationRecords.FindAsync(voucher2.Id);
        v2Db!.Status.Should().Be("RECHAZADO");
    }

    [Fact]
    public async Task L672_SystemHelpDocumentation_GetSectionsAndAssistantId_FollowsLegacyRules()
    {
        var (service, context) = CreateCorporateGovernanceService();

        var doc1 = new SystemModuleHelpDocumentationRecord
        {
            CompanyId = 1,
            PageReference = "brwAutorizarPTU.aspx",
            SectionTitle = "Guía de Operación PTU",
            ContentType = "TEXTO",
            TextContent = "Este módulo permite autorizar y cancelar el reparto de utilidades en detalle o resumen.",
            FileName = "manual_ptu.pdf",
            FileToken = "TOK-PTU-01",
            AssistantId = "asst_payroll_ptu_specialist",
            SortOrder = 1,
            IsActive = true
        };
        var doc2 = new SystemModuleHelpDocumentationRecord
        {
            CompanyId = 1,
            PageReference = "brwAutorizarPTU.aspx",
            SectionTitle = "Video Tutorial PTU",
            ContentType = "VIDEO",
            TextContent = "https://vortex.internal/videos/ptu-flow.mp4",
            FileName = "video.mp4",
            FileToken = "TOK-PTU-02",
            AssistantId = "asst_payroll_ptu_specialist",
            SortOrder = 2,
            IsActive = true
        };
        context.SystemModuleHelpDocumentationRecords.AddRange(doc1, doc2);
        await context.SaveChangesAsync();

        // 1. Get documentation sections
        var docRes = await service.GetSystemModuleHelpDocumentationAsync(
            new SystemModuleHelpRequestDto(1, "brwAutorizarPTU.aspx"));
        docRes.IsSuccess.Should().BeTrue();
        docRes.Value.Should().HaveCount(2);
        docRes.Value[0].SectionTitle.Should().Be("Guía de Operación PTU");

        // 2. Get assistant id
        var asstRes = await service.GetSystemModuleAssistantIdAsync("brwAutorizarPTU.aspx");
        asstRes.IsSuccess.Should().BeTrue();
        asstRes.Value.AssistantId.Should().Be("asst_payroll_ptu_specialist");
    }

    [Fact]
    public async Task L673_FreightOrderInvoiceAttachment_AttachAndDetach_FollowsLegacyRules()
    {
        var (service, context) = CreateBillingService();

        var attachment = new FreightOrderInvoiceAttachmentRecord
        {
            CompanyId = 1,
            InvoiceId = 7001,
            TransportOrderId = 9001,
            CustomerName = "ACEROS DE MEXICO SA DE CV",
            WaybillFolio = "CP-9001",
            ContainerNumber = "CONT-4411",
            BookingNumber = "BK-7700",
            AgreementFolio = "CNV-01",
            FreightCostAmount = 28000.0000m,
            IsFullTrip = true,
            UnitNumber = "TR-500",
            OperatorName = "MIGUEL TORRES",
            OrderStatus = "DISPONIBLE",
            AttachmentStatus = "ANEXADO",
            AttachedBy = "facturista"
        };
        context.FreightOrderInvoiceAttachmentRecords.Add(attachment);
        await context.SaveChangesAsync();

        // 1. Customer name
        var custRes = await service.GetInvoiceCustomerNameAsync(7001);
        custRes.IsSuccess.Should().BeTrue();
        custRes.Value.CustomerName.Should().Be("ACEROS DE MEXICO SA DE CV");

        // 2. Candidate list
        var candRes = await service.GetFreightOrderCandidatesAsync(
            new FreightOrderInvoiceCandidateFilterRequestDto(1, 7001));
        candRes.IsSuccess.Should().BeTrue();
        candRes.Value.Should().HaveCount(1);
        candRes.Value[0].IsAttached.Should().BeTrue();

        // 3. Detach order
        var detachRes = await service.DetachOrderFromInvoiceAsync(
            new DetachOrderFromInvoiceRequestDto(1, 7001, 9001, "facturista_supervisor"));
        detachRes.IsSuccess.Should().BeTrue();
        detachRes.Value.Should().Contain("desvinculado correctamente");

        var recDb = await context.FreightOrderInvoiceAttachmentRecords.FindAsync(attachment.Id);
        recDb!.AttachmentStatus.Should().Be("DESVINCULADO");

        // 4. Attach order back
        var attachRes = await service.AttachOrderToInvoiceAsync(
            new AttachOrderToInvoiceRequestDto(1, 7001, 9001, "facturista_operador"));
        attachRes.IsSuccess.Should().BeTrue();
        attachRes.Value.Should().Contain("anexado correctamente");

        var recDb2 = await context.FreightOrderInvoiceAttachmentRecords.FindAsync(attachment.Id);
        recDb2!.AttachmentStatus.Should().Be("ANEXADO");
    }
}
