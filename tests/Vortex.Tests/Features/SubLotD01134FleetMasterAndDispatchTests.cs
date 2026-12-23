// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01134FleetMasterAndDispatchTests.cs" company="Vortex">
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
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features
{
    public class SubLotD01134FleetMasterAndDispatchTests
    {
        private static (VortexDbContext db, FleetMasterService service) CreateHarness()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"SubLotD01134Fleet_{Guid.NewGuid()}")
                .Options;

            var db = new VortexDbContext(options);
            var tenantCtxMock = new Mock<ITenantContext>();
            tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
            tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
            var tenantCtx = tenantCtxMock.Object;

            var service = new FleetMasterService(
                db,
                Mock.Of<ITenantPolicyProvider>(),
                tenantCtx,
                NullLogger<FleetMasterService>.Instance,
                Mock.Of<IValidator<CreateUnitRequest>>(),
                Mock.Of<IValidator<UpdateUnitRequest>>(),
                Mock.Of<IValidator<CreateCompanyRequest>>(),
                Mock.Of<IValidator<UpdateCompanyRequest>>()
            );

            return (db, service);
        }

        [Fact]
        public async Task L686_TripMasterLogOperationalSummary_SaveAndQuery_WorksCorrectly()
        {
            var (db, service) = CreateHarness();

            var request = new SaveTripMasterLogOperationalSummaryRequest(
                CompanyId: 1,
                TripId: 9001,
                TripFolio: "VIAJE-9001",
                BusinessUnitId: 2,
                BusinessUnitName: "DIVISION REFRIGERADA",
                RouteId: 10,
                RouteName: "NUEVO LAREDO - MONTERREY",
                OriginLocation: "PATIO LAREDO",
                DestinationLocation: "CEDIS MONTERREY",
                FinalSectionId: "SEC-FINAL-01",
                EmptyDistanceKm: 25.5000m,
                LoadedDistanceKm: 220.0000m,
                TotalTollCost: 1450.0000m,
                ContainerSize: "53 FT",
                AssignmentStatus: "ACTIVO",
                SpecialConsiderations: "CARGA DELICADA TEMPERATURA CONTROLADA",
                OperatorObservations: "CHECKLIST OK",
                OperationsObservations: "DESPACHADO EN TIEMPO"
            );

            var saveRes = await service.SaveTripMasterLogOperationalSummaryAsync(request);
            saveRes.IsSuccess.Should().BeTrue();
            saveRes.Value.Should().NotBeNull();
            saveRes.Value!.TripFolio.Should().Be("VIAJE-9001");
            saveRes.Value.TotalTollCost.Should().Be(1450.0000m);

            var filter = new TripMasterLogFilterRequest(CompanyId: 1, TripId: 9001);
            var queryRes = await service.GetTripMasterLogOperationalSummariesAsync(filter);
            queryRes.IsSuccess.Should().BeTrue();
            queryRes.Value.Should().HaveCount(1);
            queryRes.Value![0].DestinationLocation.Should().Be("CEDIS MONTERREY");
        }

        [Fact]
        public async Task L687_TripMasterPreLog_ConvertAndCancel_MaintainsAuditTrail()
        {
            var (db, service) = CreateHarness();

            var convertRequest = new ConvertPreLogToBitacoraRequest(
                CompanyId: 1,
                PreTripId: 501,
                PreTripFolio: "PRE-501",
                ConvertedTripId: 8001,
                ConvertedTripFolio: "BIT-8001",
                TeamId: 3,
                ScheduledDepartureUtc: DateTime.UtcNow.AddHours(2),
                ScheduledArrivalUtc: DateTime.UtcNow.AddHours(14),
                AlternateRouteId: 7,
                IsFullCarHauler: true,
                RecalculatedExpensesAmount: 3500.0000m,
                RecalculatedAdvancesAmount: 2000.0000m,
                ConversionNotes: "Convertido exitosamente con madrina completa"
            );

            var convRes = await service.ConvertPreLogToBitacoraAsync(convertRequest);
            convRes.IsSuccess.Should().BeTrue();
            convRes.Value!.ConversionStatus.Should().Be("CONVERTIDO");
            convRes.Value.IsFullCarHauler.Should().BeTrue();

            var cancelRequest = new CancelPreLogRequest(CompanyId: 1, PreTripId: 502, CancellationReason: "Cliente canceló embarque");
            var cancelRes = await service.CancelPreLogAsync(cancelRequest);
            cancelRes.IsSuccess.Should().BeTrue();

            var listRes = await service.GetTripMasterPreLogConversionsAsync(new TripMasterPreLogFilterRequest(CompanyId: 1));
            listRes.IsSuccess.Should().BeTrue();
            listRes.Value.Should().HaveCount(2);
        }

        [Fact]
        public async Task L688_TripDispatch_AssignAndConfirmDeparture_ValidatesRequiredFields()
        {
            var (db, service) = CreateHarness();

            var assignRequest = new AssignDispatchEquipmentRequest(
                CompanyId: 1,
                TripId: 7001,
                TripFolio: "DSP-7001",
                TractorUnitId: 101,
                TractorUnitNumber: "TRK-101",
                DollyId: 201,
                DollyNumber: "DLY-201",
                Trailer1Id: 301,
                Trailer1Number: "REM-301",
                Trailer2Id: 302,
                Trailer2Number: "REM-302",
                LeadOperatorId: 401,
                LeadOperatorName: "CARLOS HERNANDEZ",
                ReliefOperatorId: 402,
                ReliefOperatorName: "JORGE MENDEZ",
                HasLashingManeuver: true,
                HasAccessoryDelivery: true,
                FuelVoucherFolio: "VALE-DSL-99",
                WorkshopAppointmentVerified: true
            );

            var assignRes = await service.AssignDispatchEquipmentAsync(assignRequest);
            assignRes.IsSuccess.Should().BeTrue();
            assignRes.Value!.TractorUnitNumber.Should().Be("TRK-101");
            assignRes.Value.LeadOperatorName.Should().Be("CARLOS HERNANDEZ");

            var confirmRes = await service.ConfirmDispatchDepartureAsync(new ConfirmDispatchDepartureRequest(1, 7001));
            confirmRes.IsSuccess.Should().BeTrue();

            var queryRes = await service.GetTripDispatchEquipmentAssignmentsAsync(new TripDispatchEquipmentFilterRequest(1, TripId: 7001));
            queryRes.IsSuccess.Should().BeTrue();
            queryRes.Value.Should().HaveCount(1);
            queryRes.Value![0].DispatchStatus.Should().Be("DESPACHADO");
        }

        [Fact]
        public async Task L689_TripDispatchStampingNotification_UpdateAndSendEmail_TracksDistribution()
        {
            var (db, service) = CreateHarness();

            var updateReq = new UpdateStampingNotificationStatusRequest(
                CompanyId: 1,
                TripId: 6001,
                TripFolio: "DSP-V2-6001",
                CartaPorteDocumentId: 1500,
                RequiresElectronicStamping: true,
                StampingStatus: "TIMBRADO",
                FiscalUuid: "550e8400-e29b-41d4-a716-446655440000",
                DistributionCenterName: "CEDIS GUADALAJARA",
                DistributionCenterEmail: "cedis.gdl@distribuidor.internal"
            );

            var updateRes = await service.UpdateStampingNotificationStatusAsync(updateReq);
            updateRes.IsSuccess.Should().BeTrue();
            updateRes.Value!.StampingStatus.Should().Be("TIMBRADO");

            var emailReq = new SendDistributionEmailNotificationRequest(
                CompanyId: 1,
                TripId: 6001,
                DistributionCenterEmail: "cedis.gdl@distribuidor.internal",
                DistributionCenterName: "CEDIS GUADALAJARA",
                AttachPdf: true,
                AttachXml: true
            );

            var sendRes = await service.SendDistributionEmailNotificationAsync(emailReq);
            sendRes.IsSuccess.Should().BeTrue();

            var queryRes = await service.GetTripDispatchStampingNotificationsAsync(new TripDispatchStampingFilterRequest(1, TripId: 6001));
            queryRes.IsSuccess.Should().BeTrue();
            queryRes.Value.Should().HaveCount(1);
            queryRes.Value![0].NotificationStatus.Should().Be("ENVIADO");
            queryRes.Value[0].PdfAttached.Should().BeTrue();
            queryRes.Value[0].XmlAttached.Should().BeTrue();
        }
    }
}
