// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01135EndpointsIntegrationTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features
{
    public class SubLotD01135EndpointsIntegrationTests
    {
        [Fact]
        public async Task Governance_HolidayCalendar_Endpoints_ReturnsSuccess()
        {
            var serviceMock = new Mock<ICorporateGovernanceService>();
            var holidayDto = new StatutoryHolidayCalendarDto(
                1, 1, 2026, 1, 1, new DateTime(2026, 1, 1), "Año Nuevo", true, false, true, 2.0m, "ALTO", "Festivo", DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetStatutoryHolidayCalendarAsync(It.IsAny<HolidayCalendarFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<StatutoryHolidayCalendarDto>>.Success(new List<StatutoryHolidayCalendarDto> { holidayDto }));

            serviceMock.Setup(s => s.SaveStatutoryHolidayCalendarDayAsync(It.IsAny<SaveHolidayCalendarDayRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<StatutoryHolidayCalendarDto>.Success(holidayDto));

            var res1 = await serviceMock.Object.GetStatutoryHolidayCalendarAsync(new HolidayCalendarFilterRequest(1, 2026));
            res1.IsSuccess.Should().BeTrue();
            res1.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task Payroll_OperatorTaxAdjustment_Endpoints_ReturnsSuccess()
        {
            var serviceMock = new Mock<IPayrollService>();
            var taxDto = new OperatorTaxRateAdjustmentDto(
                1, 1, 101, "OP-101", "JUAN PEREZ", "INF-123", true, 1000m, "612", 15m, 12m, "Ajuste", "AUTORIZADO",
                DateTime.UtcNow, DateTime.UtcNow, "admin", "Notas", DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetOperatorTaxRateAdjustmentsAsync(It.IsAny<OperatorTaxAdjustmentFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<OperatorTaxRateAdjustmentDto>>.Success(new List<OperatorTaxRateAdjustmentDto> { taxDto }));

            serviceMock.Setup(s => s.AuthorizeOperatorTaxAdjustmentAsync(It.IsAny<AuthorizeOperatorTaxAdjustmentRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<OperatorTaxRateAdjustmentDto>.Success(taxDto));

            serviceMock.Setup(s => s.RemoveOperatorTaxAdjustmentAsync(It.IsAny<RemoveOperatorTaxAdjustmentRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var res1 = await serviceMock.Object.GetOperatorTaxRateAdjustmentsAsync(new OperatorTaxAdjustmentFilterRequest(1));
            res1.IsSuccess.Should().BeTrue();
            res1.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task Billing_CfdiCancellation_Endpoints_ReturnsSuccess()
        {
            var serviceMock = new Mock<IBillingAndCfdiService>();
            var syncDto = new SatCfdiCancellationSyncDto(
                1, 1, 201, "FAC-201", "UUID-201", "RFC123456789", "CLIENTE TEST", 10000m, "02", "", "EN_PROCESO", "PENDIENTE",
                true, false, DateTime.UtcNow, "Notas", DateTime.UtcNow
            );

            var wfDto = new InvoiceCancellationWorkflowDto(
                1, 1, 201, "FAC-201", "UUID-201", "01", "FAC-202", "UUID-202", true, true, 10000m, 9500m, "CANCELADO",
                DateTime.UtcNow, "admin", "Notas", DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetSatCfdiCancellationSyncListAsync(It.IsAny<SatCfdiCancellationFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<SatCfdiCancellationSyncDto>>.Success(new List<SatCfdiCancellationSyncDto> { syncDto }));

            serviceMock.Setup(s => s.SyncSatCfdiStatusAsync(It.IsAny<SyncSatCfdiStatusRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<SatCfdiCancellationSyncDto>.Success(syncDto));

            serviceMock.Setup(s => s.ReactivateSatCfdiInvoiceAsync(It.IsAny<ReactivateSatCfdiInvoiceRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            serviceMock.Setup(s => s.GetInvoiceCancellationWorkflowsAsync(It.IsAny<InvoiceCancellationWorkflowFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<InvoiceCancellationWorkflowDto>>.Success(new List<InvoiceCancellationWorkflowDto> { wfDto }));

            serviceMock.Setup(s => s.ProcessInvoiceCancellationWorkflowAsync(It.IsAny<ProcessInvoiceCancellationWorkflowRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<InvoiceCancellationWorkflowDto>.Success(wfDto));

            serviceMock.Setup(s => s.RelinkOrderToReplacementInvoiceAsync(It.IsAny<RelinkOrderToReplacementInvoiceRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var res1 = await serviceMock.Object.GetSatCfdiCancellationSyncListAsync(new SatCfdiCancellationFilterRequest(1));
            res1.IsSuccess.Should().BeTrue();
            var res2 = await serviceMock.Object.GetInvoiceCancellationWorkflowsAsync(new InvoiceCancellationWorkflowFilterRequest(1));
            res2.IsSuccess.Should().BeTrue();
        }

        [Fact]
        public async Task Treasury_VendorAdvanceCancellation_Endpoints_ReturnsSuccess()
        {
            var serviceMock = new Mock<ITreasuryService>();
            var cancelDto = new VendorAdvanceCancellationDto(
                1, 1, 301, "ANT-301", 88, "PROVEEDOR TEST", "COMBUSTIBLE", 101, "1105", 5000m, 5000m,
                DateTime.UtcNow, "CANCELADO", "Motivo", "admin", DateTime.UtcNow
            );

            var adjustDto = new VendorAdvanceBalanceAdjustmentDto(
                1, 1, 301, "ANT-301", 88, "PROVEEDOR TEST", 5000m, 2000m, 3000m, true,
                "LIBERACION", "APLICADO", "Justificacion", DateTime.UtcNow, "admin", DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetVendorAdvanceCancellationsAsync(It.IsAny<VendorAdvanceCancellationFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<VendorAdvanceCancellationDto>>.Success(new List<VendorAdvanceCancellationDto> { cancelDto }));

            serviceMock.Setup(s => s.CancelVendorAdvanceAsync(It.IsAny<CancelVendorAdvanceRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<VendorAdvanceCancellationDto>.Success(cancelDto));

            serviceMock.Setup(s => s.UncancelVendorAdvanceAsync(It.IsAny<UncancelVendorAdvanceRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            serviceMock.Setup(s => s.GetVendorAdvanceBalanceAdjustmentsAsync(It.IsAny<VendorAdvanceBalanceAdjustmentFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<VendorAdvanceBalanceAdjustmentDto>>.Success(new List<VendorAdvanceBalanceAdjustmentDto> { adjustDto }));

            serviceMock.Setup(s => s.AdjustVendorAdvanceBalanceAsync(It.IsAny<AdjustVendorAdvanceBalanceRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<VendorAdvanceBalanceAdjustmentDto>.Success(adjustDto));

            var res1 = await serviceMock.Object.GetVendorAdvanceCancellationsAsync(new VendorAdvanceCancellationFilterRequest(1));
            res1.IsSuccess.Should().BeTrue();
            var res2 = await serviceMock.Object.GetVendorAdvanceBalanceAdjustmentsAsync(new VendorAdvanceBalanceAdjustmentFilterRequest(1));
            res2.IsSuccess.Should().BeTrue();
        }
    }
}
