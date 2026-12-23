// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01135BillingTreasuryTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features
{
    public class SubLotD01135BillingTreasuryTests
    {
        private static (VortexDbContext db, BillingAndCfdiService billingService, TreasuryService treasuryService) CreateHarness()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"SubLotD01135BillTreas_{Guid.NewGuid()}")
                .Options;

            var db = new VortexDbContext(options);
            var tenantCtxMock = new Mock<ITenantContext>();
            tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
            tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
            var tenantCtx = tenantCtxMock.Object;

            var billingService = new BillingAndCfdiService(
                db,
                NullLogger<BillingAndCfdiService>.Instance,
                Mock.Of<ITenantPolicyProvider>()
            );

            var treasuryService = new TreasuryService(
                db,
                Mock.Of<ITenantPolicyProvider>(),
                tenantCtx,
                Mock.Of<IPacTimbradoService>(),
                NullLogger<TreasuryService>.Instance,
                Mock.Of<IValidator<CreateBankAccountRequest>>(),
                Mock.Of<IValidator<CreateBankMovementRequest>>(),
                Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
                Mock.Of<IValidator<CreatePaymentComplementRequest>>()
            );

            return (db, billingService, treasuryService);
        }

        [Fact]
        public async Task L694_SatCfdiCancellationSync_SyncAndReactivate_WorksCorrectly()
        {
            var (db, billingService, _) = CreateHarness();

            var syncReq = new SyncSatCfdiStatusRequest(
                CompanyId: 1,
                InvoiceId: 5001,
                InvoiceFolio: "FACT-5001",
                FiscalUuid: "AAAA-BBBB-CCCC-DDDD",
                ReceptorRfc: "XAXX010101000",
                CustomerName: "CLIENTE LOGISTICA S.A.",
                InvoiceTotalAmount: 45000.0000m,
                CancellationMotiveCode: "02",
                ReplacementUuid: null,
                SatCancellationStatus: "EN_PROCESO",
                SatAcceptanceStatus: "PLAZO_VENCIDO",
                RouteLockVerified: true,
                AssetPolicyCancelled: false,
                SyncNotes: "Solicitud enviada al SAT"
            );

            var syncRes = await billingService.SyncSatCfdiStatusAsync(syncReq);
            syncRes.IsSuccess.Should().BeTrue();
            syncRes.Value!.SatCancellationStatus.Should().Be("EN_PROCESO");

            var listReq = new SatCfdiCancellationFilterRequest(CompanyId: 1, InvoiceFolio: "FACT-5001");
            var listRes = await billingService.GetSatCfdiCancellationSyncListAsync(listReq);
            listRes.IsSuccess.Should().BeTrue();
            listRes.Value.Should().HaveCount(1);

            var reactReq = new ReactivateSatCfdiInvoiceRequest(CompanyId: 1, InvoiceId: 5001, JustificationNotes: "Rechazado por receptor formal");
            var reactRes = await billingService.ReactivateSatCfdiInvoiceAsync(reactReq);
            reactRes.IsSuccess.Should().BeTrue();

            var listAfter = await billingService.GetSatCfdiCancellationSyncListAsync(new SatCfdiCancellationFilterRequest(CompanyId: 1, SatCancellationStatus: "REACTIVADA"));
            listAfter.IsSuccess.Should().BeTrue();
            listAfter.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task L695_VendorAdvanceCancellation_CancelAndUncancel_WorksCorrectly()
        {
            var (db, _, treasuryService) = CreateHarness();

            var cancelReq = new CancelVendorAdvanceRequest(
                CompanyId: 1,
                AdvanceId: 301,
                AdvanceFolio: "ANT-301",
                VendorId: 88,
                VendorName: "DIESEL Y SERVICIOS DEL NORTE",
                ExpenseConcept: "ANTICIPO COMBUSTIBLE",
                AccountingAccountId: 101,
                AccountingAccountNumber: "1105-001-002",
                AdvanceOriginalAmount: 15000.0000m,
                AdvanceCancelledAmount: 15000.0000m,
                CancellationReason: "Ruta cancelada por cliente"
            );

            var cancelRes = await treasuryService.CancelVendorAdvanceAsync(cancelReq);
            cancelRes.IsSuccess.Should().BeTrue();
            cancelRes.Value!.CancellationStatus.Should().Be("CANCELADO");

            var listReq = new VendorAdvanceCancellationFilterRequest(CompanyId: 1, VendorName: "DIESEL");
            var listRes = await treasuryService.GetVendorAdvanceCancellationsAsync(listReq);
            listRes.IsSuccess.Should().BeTrue();
            listRes.Value.Should().HaveCount(1);

            var uncancelReq = new UncancelVendorAdvanceRequest(CompanyId: 1, AdvanceCancellationRecordId: cancelRes.Value.Id, UncancelReason: "Reactivación de viaje");
            var uncancelRes = await treasuryService.UncancelVendorAdvanceAsync(uncancelReq);
            uncancelRes.IsSuccess.Should().BeTrue();

            var listAfter = await treasuryService.GetVendorAdvanceCancellationsAsync(new VendorAdvanceCancellationFilterRequest(CompanyId: 1, CancellationStatus: "REACTIVADO"));
            listAfter.IsSuccess.Should().BeTrue();
            listAfter.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task L696_VendorAdvanceBalanceAdjustment_Adjust_WorksCorrectly()
        {
            var (db, _, treasuryService) = CreateHarness();

            var adjustReq = new AdjustVendorAdvanceBalanceRequest(
                CompanyId: 1,
                AdvanceId: 402,
                AdvanceFolio: "ANT-402",
                VendorId: 99,
                VendorName: "REFACCIONARIA DIESEL TOTAL",
                OriginalBalanceAmount: 8500.0000m,
                AdjustedBalanceAmount: 2000.0000m,
                ReleasedAmount: 6500.0000m,
                IsWithoutPolicy: true,
                AdjustmentType: "LIBERACION_SALDO",
                JustificationNotes: "Ajuste sin póliza por conciliación de facturas proveedor"
            );

            var adjustRes = await treasuryService.AdjustVendorAdvanceBalanceAsync(adjustReq);
            adjustRes.IsSuccess.Should().BeTrue();
            adjustRes.Value!.ReleasedAmount.Should().Be(6500.0000m);
            adjustRes.Value.IsWithoutPolicy.Should().BeTrue();

            var listRes = await treasuryService.GetVendorAdvanceBalanceAdjustmentsAsync(new VendorAdvanceBalanceAdjustmentFilterRequest(CompanyId: 1, OnlyWithoutPolicy: true));
            listRes.IsSuccess.Should().BeTrue();
            listRes.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task L697_InvoiceCancellationWorkflow_ProcessAndRelink_WorksCorrectly()
        {
            var (db, billingService, _) = CreateHarness();

            var processReq = new ProcessInvoiceCancellationWorkflowRequest(
                CompanyId: 1,
                InvoiceId: 6001,
                InvoiceFolio: "FAC-6001",
                FiscalUuid: "UUID-ORIGINAL-6001",
                CancellationReasonCode: "01",
                ReplacementInvoiceFolio: null,
                ReplacementFiscalUuid: null,
                RouteLockValidated: true,
                ActiveOrdersRelinked: false,
                OriginalInvoiceAmount: 32000.0000m,
                RecalculatedTripAmount: 28500.0000m,
                CancellationNotes: "Error con relación 01; requiere factura sustituta"
            );

            var processRes = await billingService.ProcessInvoiceCancellationWorkflowAsync(processReq);
            processRes.IsSuccess.Should().BeTrue();
            processRes.Value!.WorkflowStatus.Should().Be("CANCELADO");

            var relinkReq = new RelinkOrderToReplacementInvoiceRequest(
                CompanyId: 1,
                WorkflowRecordId: processRes.Value.Id,
                ReplacementInvoiceFolio: "FAC-6002",
                ReplacementFiscalUuid: "UUID-NUEVA-6002"
            );

            var relinkRes = await billingService.RelinkOrderToReplacementInvoiceAsync(relinkReq);
            relinkRes.IsSuccess.Should().BeTrue();

            var listRes = await billingService.GetInvoiceCancellationWorkflowsAsync(new InvoiceCancellationWorkflowFilterRequest(CompanyId: 1, WorkflowStatus: "SUSTITUIDO"));
            listRes.IsSuccess.Should().BeTrue();
            listRes.Value.Should().HaveCount(1);
            listRes.Value![0].ReplacementInvoiceFolio.Should().Be("FAC-6002");
        }
    }
}
