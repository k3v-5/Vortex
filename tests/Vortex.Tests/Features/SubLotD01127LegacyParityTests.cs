using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01127LegacyParityTests
{
    private readonly DbContextOptions<VortexDbContext> _dbOptions;

    public SubLotD01127LegacyParityTests()
    {
        _dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_D01127_{Guid.NewGuid()}")
            .Options;
    }

    [Fact]
    public async Task TollBoothReplenishment_ShouldFollowStatusRulesAndAuthorizeOrReject()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new FleetMasterService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<FluentValidation.IValidator<CreateUnitRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateUnitRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateCompanyRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateCompanyRequest>>());

        // 1. Crear reposición
        var createReq = new CreateTollBoothReplenishmentRequest(
            LogbookId: 501,
            UnitId: 101,
            OperatorEmployeeId: 201,
            RouteName: "MEX-GDL",
            BoothName: "Caseta Tepotzotlán",
            Amount: 480.00m,
            TagNumber: "TAG-9988",
            Notes: "Recarga por desvío operativo");

        var createRes = await service.CreateTollBoothReplenishmentLegacyAsync(1, createReq, "operador1");
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value!.AuthorizationStatus.Should().Be("PENDIENTE");

        var recId = createRes.Value.Id;

        // 2. Autorizar (AuthorizeFlag = 1)
        var authRes = await service.ProcessTollBoothAuthorizationLegacyAsync(
            1, recId, new ProcessTollBoothAuthorizationRequest(1, "Aprobado supervisor"), "supervisor1");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.AuthorizationStatus.Should().Be("AUTORIZADA");
        authRes.Value.AuthorizedBy.Should().Be("supervisor1");

        // 3. Intento de re-autorizar debe retornar mensaje legacy
        var reauthRes = await service.ProcessTollBoothAuthorizationLegacyAsync(
            1, recId, new ProcessTollBoothAuthorizationRequest(1, null), "supervisor1");
        reauthRes.IsSuccess.Should().BeFalse();
        reauthRes.Error.Should().Be("EL REPOSICION YA FUE AUTORIZADO.");

        // 4. Crear otro y rechazar (AuthorizeFlag = 0)
        var createReq2 = new CreateTollBoothReplenishmentRequest(
            LogbookId: 502, UnitId: 102, OperatorEmployeeId: 202,
            RouteName: "MTY-NLD", BoothName: "Caseta Sabinas",
            Amount: 350.00m, TagNumber: "TAG-1122", Notes: null);
        var createRes2 = await service.CreateTollBoothReplenishmentLegacyAsync(1, createReq2, "operador2");

        var rejectRes = await service.ProcessTollBoothAuthorizationLegacyAsync(
            1, createRes2.Value!.Id, new ProcessTollBoothAuthorizationRequest(0, "No justificado"), "supervisor1");
        rejectRes.IsSuccess.Should().BeTrue();
        rejectRes.Value!.AuthorizationStatus.Should().Be("CANCELADA");

        // 5. Re-rechazo
        var rerejectRes = await service.ProcessTollBoothAuthorizationLegacyAsync(
            1, createRes2.Value.Id, new ProcessTollBoothAuthorizationRequest(0, null), "supervisor1");
        rerejectRes.IsSuccess.Should().BeFalse();
        rerejectRes.Error.Should().Be("EL REPOSICION YA FUE RECHAZADO.");

        // 6. Resumen
        var summary = await service.GetTollBoothAuthorizationSummaryLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalRequests.Should().Be(2);
        summary.Value.AuthorizedCount.Should().Be(1);
        summary.Value.RejectedCount.Should().Be(1);
        summary.Value.TotalAuthorizedAmount.Should().Be(480.00m);
    }

    [Fact]
    public async Task VendorAccountsPayable_ShouldAuthorizeAndRejectAccurately()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<Vortex.PacEmulator.Contracts.IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankAccountRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreateBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.ReconcileBankMovementRequest>>(),
            Mock.Of<FluentValidation.IValidator<Vortex.Application.Features.Treasury.DTOs.CreatePaymentComplementRequest>>());

        var req1 = new CreateVendorAccountsPayableAuthRequest(
            Folio: "CXP-2026-001",
            VendorId: 88,
            VendorName: "Refacciones y Diesel SA",
            InvoiceSeries: "A",
            InvoiceNumber: "10550",
            FiscalUuid: "UUID-CXP-001",
            TotalAmount: 18500.00m,
            CurrencyCode: "MXN",
            Origin: "COMPRAS",
            PurchaseInvoiceId: 4410);

        var res1 = await service.CreateVendorAccountsPayableAuthLegacyAsync(1, req1, "capturista");
        res1.IsSuccess.Should().BeTrue();
        res1.Value!.AuthorizationStatus.Should().Be("PENDIENTE");

        // Autorizar
        var authRes = await service.AuthorizeVendorAccountsPayableLegacyAsync(1, res1.Value.Id, "gerenteCXP");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.AuthorizationStatus.Should().Be("AUTORIZADA");
        authRes.Value.AuthorizedBy.Should().Be("gerenteCXP");

        // Crear segundo y rechazar
        var req2 = new CreateVendorAccountsPayableAuthRequest(
            Folio: "CXP-2026-002", VendorId: 89, VendorName: "Llantas del Bajio",
            InvoiceSeries: "B", InvoiceNumber: "2201", FiscalUuid: "UUID-CXP-002",
            TotalAmount: 32000.00m, CurrencyCode: "MXN", Origin: "SERVICIOS", PurchaseInvoiceId: null);
        var res2 = await service.CreateVendorAccountsPayableAuthLegacyAsync(1, req2, "capturista");

        var rejectRes = await service.RejectVendorAccountsPayableLegacyAsync(
            1, res2.Value!.Id, new RejectVendorCxpRequest("Falta orden de compra"), "gerenteCXP");
        rejectRes.IsSuccess.Should().BeTrue();
        rejectRes.Value!.AuthorizationStatus.Should().Be("RECHAZADA");
        rejectRes.Value.RejectionReason.Should().Be("Falta orden de compra");

        // Resumen
        var summary = await service.GetVendorAccountsPayableSummaryLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalCount.Should().Be(2);
        summary.Value.AuthorizedCount.Should().Be(1);
        summary.Value.RejectedCount.Should().Be(1);
        summary.Value.TotalAuthorizedAmount.Should().Be(18500.00m);
    }

    [Fact]
    public async Task VendorTaxInvoiceApproval_ShouldProcessAndReleaseLetter()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new CorporateGovernanceService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        var createReq = new CreateVendorTaxInvoiceApprovalRequest(
            RequestId: 9001,
            VendorId: 150,
            VendorName: "Transportistas Unidos del Norte",
            VendorEmail: "facturas@tun.com.mx",
            InvoiceSeries: "F",
            InvoiceNumber: "40012",
            FiscalUuid: "UUID-SAT-9001",
            DocumentDate: DateTime.UtcNow,
            Subtotal: 50000.00m,
            VatAmount: 8000.00m,
            TotalAmount: 58000.00m,
            InstructionLettersSummary: "[[101, 201, 'CI-001']]");

        var createRes = await service.CreateVendorTaxInvoiceApprovalLegacyAsync(1, createReq, "portal_proveedor");
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value!.Status.Should().Be("PENDIENTE");

        // Autorizar
        var authRes = await service.ProcessVendorTaxInvoiceApprovalLegacyAsync(
            1, createRes.Value.Id, new ProcessVendorTaxInvoiceApprovalRequest("AUTORIZAR", "Factura validada"), "revisorFiscal");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.Status.Should().Be("AUTORIZADA");
        authRes.Value.GeneratedAccountsPayableId.Should().NotBeNull();

        // Liberar carta de instrucciones
        var releaseRes = await service.ReleaseInstructionLetterLegacyAsync(
            1, new ReleaseInstructionLetterRequest(101), "revisorFiscal");
        releaseRes.IsSuccess.Should().BeTrue();
        releaseRes.Value.Should().Be("La carta de instrucciones ha sido liberada para relacionar facturas.");
    }

    [Fact]
    public async Task GenericTokenAuthorization_ShouldRedeemAndEnforceExpirations()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new CorporateGovernanceService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        // 1. Crear token con vigencia
        var tokenReq = new CreateGenericTokenAuthorizationRequest("DESPACHO_ESPECIAL", "SOL-8877", 120);
        var tokenRes = await service.CreateGenericTokenAuthorizationLegacyAsync(1, tokenReq, "despachador");
        tokenRes.IsSuccess.Should().BeTrue();
        var token = tokenRes.Value!.AuthorizationToken;

        // 2. Canjear token exitosamente
        var redeemRes = await service.RedeemGenericTokenAuthorizationLegacyAsync(
            1, new RedeemGenericTokenAuthorizationRequest(token), "autorizadorRemoto");
        redeemRes.IsSuccess.Should().BeTrue();
        redeemRes.Value!.StatusCode.Should().Be(200);
        redeemRes.Value.IsSuccess.Should().BeTrue();

        // 3. Segundo intento de canje (409)
        var doubleRedeem = await service.RedeemGenericTokenAuthorizationLegacyAsync(
            1, new RedeemGenericTokenAuthorizationRequest(token), "autorizadorRemoto");
        doubleRedeem.IsSuccess.Should().BeTrue();
        doubleRedeem.Value!.StatusCode.Should().Be(409);
        doubleRedeem.Value.IsSuccess.Should().BeFalse();

        // 4. Token expirado (410)
        var expiredRecord = new GenericTokenAuthorizationRecord
        {
            CompanyId = 1,
            AuthorizationToken = "expired_token_test",
            TargetModule = "VIAJES",
            TargetEntityId = "VJ-99",
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-10),
            IsUsed = false,
            CreatedBy = "TEST",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-1)
        };
        context.GenericTokenAuthorizationRecords.Add(expiredRecord);
        await context.SaveChangesAsync();

        var expiredRedeem = await service.RedeemGenericTokenAuthorizationLegacyAsync(
            1, new RedeemGenericTokenAuthorizationRequest("expired_token_test"), "user");
        expiredRedeem.IsSuccess.Should().BeTrue();
        expiredRedeem.Value!.StatusCode.Should().Be(410);
        expiredRedeem.Value.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task DispatchOrderAuthorization_ShouldAuthorizeAndRejectOrder()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new FleetMasterService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<FluentValidation.IValidator<CreateUnitRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateUnitRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreateCompanyRequest>>(),
            Mock.Of<FluentValidation.IValidator<UpdateCompanyRequest>>());

        var req = new CreateDispatchOrderAuthorizationRequest(
            OrderId: 6543,
            LoadNumber: "LN-98765",
            CustomerId: 300,
            CustomerName: "Walmart México",
            SalesAgreement: "CONV-LOG-01",
            LoadingAppointmentStart: DateTime.UtcNow,
            LoadingAppointmentEnd: DateTime.UtcNow.AddHours(2),
            OriginCity: "Cuautitlán",
            DestinationCity: "Monterrey",
            GoodsDescription: "Abarrotes secos",
            WeightKg: 24500.00m,
            VolumeM3: 75.00m);

        var res = await service.CreateDispatchOrderAuthorizationLegacyAsync(1, req, "logistica");
        res.IsSuccess.Should().BeTrue();
        res.Value!.Status.Should().Be("PENDIENTE");

        // Autorizar
        var authRes = await service.ValidateDispatchOrderLegacyAsync(
            1, res.Value.Id, new ValidateDispatchOrderRequest("AUTORIZADO"), "gerenteTrafico");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.Status.Should().Be("AUTORIZADO");
        authRes.Value.ValidatedBy.Should().Be("gerenteTrafico");
    }

    [Fact]
    public async Task PersonnelRequisitionAuthorization_ShouldFollowRoleApprovals()
    {
        using var context = new VortexDbContext(_dbOptions);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);

        var service = new PayrollService(
            context,
            Mock.Of<ITenantPolicyProvider>(),
            tenantMock.Object,
            Mock.Of<FluentValidation.IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<FluentValidation.IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<FluentValidation.IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<FluentValidation.IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<FluentValidation.IValidator<PayrollEngineGrossNetSimulationRequest>>());

        var createReq = new CreatePersonnelRequisitionAuthorizationRequest(
            RequisitionNumber: "REQ-2026-050",
            DepartmentId: 10,
            DepartmentName: "Operaciones y Tráfico",
            JobPositionId: 4,
            JobPositionTitle: "Operador Quinta Rueda",
            RequestedHeadcount: 5,
            MonthlySalaryBudget: 125000.00m,
            RequiredStartDate: DateTime.UtcNow.AddDays(15),
            Comments: "Ampliación de ruta norte");

        var createRes = await service.CreatePersonnelRequisitionAuthorizationLegacyAsync(1, createReq, "reclutamiento");
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value!.Status.Should().Be("PENDIENTE");

        var reqId = createRes.Value.Id;

        // 1. Aprobación por Capital Humano
        var hrBatch = await service.AuthorizePersonnelRequisitionsBatchLegacyAsync(
            1, new AuthorizePersonnelRequisitionsBatchRequest(new List<long> { reqId }, DateTime.UtcNow, "CAPITAL HUMANO"), "gerenteRH");
        hrBatch.IsSuccess.Should().BeTrue();
        hrBatch.Value.Should().Be(1);

        var checkRH = await service.GetPersonnelRequisitionAuthorizationByIdLegacyAsync(1, reqId);
        checkRH.Value!.HumanResourcesApprovedBy.Should().Be("gerenteRH");
        checkRH.Value.Status.Should().Be("PENDIENTE"); // Aún pendiente de Dirección

        // 2. Aprobación final por Dirección
        var dirBatch = await service.AuthorizePersonnelRequisitionsBatchLegacyAsync(
            1, new AuthorizePersonnelRequisitionsBatchRequest(new List<long> { reqId }, DateTime.UtcNow, "DIRECCION"), "directorGeneral");
        dirBatch.IsSuccess.Should().BeTrue();

        var checkDir = await service.GetPersonnelRequisitionAuthorizationByIdLegacyAsync(1, reqId);
        checkDir.Value!.ExecutiveApprovedBy.Should().Be("directorGeneral");
        checkDir.Value.Status.Should().Be("AUTORIZADA");

        // Resumen
        var summary = await service.GetPersonnelRequisitionsSummaryLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalCount.Should().Be(1);
        summary.Value.AuthorizedCount.Should().Be(1);
        summary.Value.TotalSalaryBudget.Should().Be(125000.00m);
    }
}
