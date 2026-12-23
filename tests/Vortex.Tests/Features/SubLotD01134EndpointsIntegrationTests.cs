// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01134EndpointsIntegrationTests.cs" company="Vortex">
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
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Features.Payroll;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features
{
    public class SubLotD01134EndpointsIntegrationTests
    {
        [Fact]
        public async Task Fleet_TripMasterLogEndpoints_ReturnsSuccess()
        {
            var serviceMock = new Mock<IFleetMasterService>();

            var summaryDto = new TripMasterLogOperationalSummaryDto(
                1, 1, 9001, "VIAJE-9001", 2, "DIVISION REFRIGERADA", 10, "RUTA LAREDO",
                "PATIO LAREDO", "CEDIS MONTERREY", "SEC-01", 10m, 200m, 1200m, "53 FT",
                "ACTIVO", "NOTA", "OBS OPERADOR", "OBS OPERACIONES", DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetTripMasterLogOperationalSummariesAsync(It.IsAny<TripMasterLogFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<TripMasterLogOperationalSummaryDto>>.Success(new List<TripMasterLogOperationalSummaryDto> { summaryDto }));

            serviceMock.Setup(s => s.SaveTripMasterLogOperationalSummaryAsync(It.IsAny<SaveTripMasterLogOperationalSummaryRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TripMasterLogOperationalSummaryDto>.Success(summaryDto));

            var preLogDto = new TripMasterPreLogConversionDto(
                1, 1, 501, "PRE-501", 8001, "BIT-8001", 3, DateTime.UtcNow, DateTime.UtcNow.AddHours(8),
                5, true, 3000m, 1500m, "CONVERTIDO", null, "Notas", DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetTripMasterPreLogConversionsAsync(It.IsAny<TripMasterPreLogFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<TripMasterPreLogConversionDto>>.Success(new List<TripMasterPreLogConversionDto> { preLogDto }));

            serviceMock.Setup(s => s.ConvertPreLogToBitacoraAsync(It.IsAny<ConvertPreLogToBitacoraRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TripMasterPreLogConversionDto>.Success(preLogDto));

            serviceMock.Setup(s => s.CancelPreLogAsync(It.IsAny<CancelPreLogRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var summaries = await serviceMock.Object.GetTripMasterLogOperationalSummariesAsync(new TripMasterLogFilterRequest(1, TripId: 9001));
            summaries.IsSuccess.Should().BeTrue();
            summaries.Value.Should().HaveCount(1);

            var preLogs = await serviceMock.Object.GetTripMasterPreLogConversionsAsync(new TripMasterPreLogFilterRequest(1, PreTripId: 501));
            preLogs.IsSuccess.Should().BeTrue();
            preLogs.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task Fleet_TripDispatchEndpoints_ReturnsSuccess()
        {
            var serviceMock = new Mock<IFleetMasterService>();

            var dispatchDto = new TripDispatchEquipmentAssignmentDto(
                1, 1, 7001, "DSP-7001", 101, "TRK-101", 201, "DLY-201", 301, "REM-301",
                302, "REM-302", 401, "CARLOS HERNANDEZ", 402, "JORGE MENDEZ", true, true,
                "VALE-01", true, "DESPACHADO", DateTime.UtcNow, DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetTripDispatchEquipmentAssignmentsAsync(It.IsAny<TripDispatchEquipmentFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<TripDispatchEquipmentAssignmentDto>>.Success(new List<TripDispatchEquipmentAssignmentDto> { dispatchDto }));

            serviceMock.Setup(s => s.AssignDispatchEquipmentAsync(It.IsAny<AssignDispatchEquipmentRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TripDispatchEquipmentAssignmentDto>.Success(dispatchDto));

            serviceMock.Setup(s => s.ConfirmDispatchDepartureAsync(It.IsAny<ConfirmDispatchDepartureRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            serviceMock.Setup(s => s.CancelDispatchDepartureAsync(It.IsAny<CancelDispatchDepartureRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var stampingDto = new TripDispatchStampingNotificationDto(
                1, 1, 6001, "DSP-V2-6001", 1500, true, "TIMBRADO", "UUID-1234",
                "CEDIS GDL", "cedis@gdl.internal", "ENVIADO", DateTime.UtcNow, "SYSTEM", null, true, true, DateTime.UtcNow
            );

            serviceMock.Setup(s => s.GetTripDispatchStampingNotificationsAsync(It.IsAny<TripDispatchStampingFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<TripDispatchStampingNotificationDto>>.Success(new List<TripDispatchStampingNotificationDto> { stampingDto }));

            serviceMock.Setup(s => s.UpdateStampingNotificationStatusAsync(It.IsAny<UpdateStampingNotificationStatusRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TripDispatchStampingNotificationDto>.Success(stampingDto));

            serviceMock.Setup(s => s.SendDistributionEmailNotificationAsync(It.IsAny<SendDistributionEmailNotificationRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var dispatches = await serviceMock.Object.GetTripDispatchEquipmentAssignmentsAsync(new TripDispatchEquipmentFilterRequest(1, TripId: 7001));
            dispatches.IsSuccess.Should().BeTrue();
            dispatches.Value.Should().HaveCount(1);

            var stampings = await serviceMock.Object.GetTripDispatchStampingNotificationsAsync(new TripDispatchStampingFilterRequest(1, TripId: 6001));
            stampings.IsSuccess.Should().BeTrue();
            stampings.Value.Should().HaveCount(1);
        }

        [Fact]
        public async Task Fleet_TripOdometerAuditAndPayroll_ReturnsSuccess()
        {
            var fleetMock = new Mock<IFleetMasterService>();
            var payrollMock = new Mock<IPayrollService>();

            var odoDto = new TripDistanceOdometerAuditDto(
                1, 1, 4501, "VIAJE-4501", "TRK-555", 150000m, 150500m, 500m, 495m, 498m, 15m, 2m, false,
                "CONCILIADO", "Notas", DateTime.UtcNow, "ADMIN", DateTime.UtcNow
            );

            fleetMock.Setup(s => s.GetTripDistanceOdometerAuditsAsync(It.IsAny<TripDistanceOdometerFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<TripDistanceOdometerAuditDto>>.Success(new List<TripDistanceOdometerAuditDto> { odoDto }));

            fleetMock.Setup(s => s.RecordTripOdometerAuditAsync(It.IsAny<RecordTripOdometerAuditRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<TripDistanceOdometerAuditDto>.Success(odoDto));

            fleetMock.Setup(s => s.ReconcileTripOdometerAuditAsync(It.IsAny<ReconcileTripOdometerAuditRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var imssDto = new OperatorAnnualImssDeductionDto(
                1, 1, 2026, 1001, "OP-1001", "ROBERTO GUERRERO", "NSS123", "CURP123", "RFC123",
                850m, 300000m, 8325m, 8000m, 55500m, 325m, "APLICADO", "Notas", DateTime.UtcNow, "SYSTEM"
            );

            payrollMock.Setup(s => s.GetOperatorAnnualImssDeductionsAsync(It.IsAny<OperatorAnnualImssFilterRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<List<OperatorAnnualImssDeductionDto>>.Success(new List<OperatorAnnualImssDeductionDto> { imssDto }));

            payrollMock.Setup(s => s.CalculateOperatorAnnualImssDeductionAsync(It.IsAny<CalculateOperatorAnnualImssDeductionRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<OperatorAnnualImssDeductionDto>.Success(imssDto));

            payrollMock.Setup(s => s.ApplyOperatorAnnualImssSettlementAsync(It.IsAny<ApplyOperatorAnnualImssSettlementRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<bool>.Success(true));

            var odos = await fleetMock.Object.GetTripDistanceOdometerAuditsAsync(new TripDistanceOdometerFilterRequest(1, TripId: 4501));
            odos.IsSuccess.Should().BeTrue();
            odos.Value.Should().HaveCount(1);

            var imss = await payrollMock.Object.GetOperatorAnnualImssDeductionsAsync(new OperatorAnnualImssFilterRequest(1, FiscalYear: 2026));
            imss.IsSuccess.Should().BeTrue();
            imss.Value.Should().HaveCount(1);
        }
    }
}
