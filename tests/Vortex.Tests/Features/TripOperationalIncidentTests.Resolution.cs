using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public partial class TripOperationalIncidentTests
{
    [Fact]
    public async Task UpdateIncidentStatusAsync_WhenStatusChanges_ShouldUpdate()
    {
        var incident = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-2026-TEST",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-1",
            UnitId = 1,
            UnitEconomicNumber = "T-1",
            OperatorId = 1,
            OperatorFullName = "Op 1",
            CustomerId = 1,
            CustomerName = "Cust 1",
            IncidentLocation = "Loc 1",
            IncidentTypeId = 1,
            IncidentTypeCode = "MEC",
            SeverityLevel = "MEDIA",
            Status = "ABIERTA"
        };
        _dbContext.TripOperationalIncidents.Add(incident);
        await _dbContext.SaveChangesAsync();

        var updateDto = new UpdateTripOperationalIncidentStatusDto(
            IncidentId: incident.Id,
            NewStatus: "EN_INVESTIGACION",
            Notes: "Se solicitó peritaje a aseguradora"
        );

        var result = await _service.UpdateIncidentStatusAsync(updateDto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("EN_INVESTIGACION");
    }

    [Fact]
    public async Task ResolveIncidentAsync_WhenValid_ShouldMarkAsResolved()
    {
        var incident = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-2026-RES",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-1",
            UnitId = 1,
            UnitEconomicNumber = "T-1",
            OperatorId = 1,
            OperatorFullName = "Op 1",
            CustomerId = 1,
            CustomerName = "Cust 1",
            IncidentLocation = "Loc 1",
            IncidentTypeId = 1,
            IncidentTypeCode = "MEC",
            SeverityLevel = "MEDIA",
            Status = "EN_INVESTIGACION"
        };
        _dbContext.TripOperationalIncidents.Add(incident);
        await _dbContext.SaveChangesAsync();

        var resolveDto = new ResolveTripOperationalIncidentDto(
            IncidentId: incident.Id,
            ResolutionSummary: "Reparación concluida y unidad reanudó trayecto",
            RootCauseCategory: "EQUIPO_VEHICULAR"
        );

        var result = await _service.ResolveIncidentAsync(resolveDto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("RESUELTA");
        result.Value.IsResolved.Should().BeTrue();
        result.Value.ResolvedDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task CalculateIncidentPenaltyAsync_WhenUnderGracePeriod_ShouldBeZero()
    {
        var sla = new CustomerServiceLevelAgreementIncident
        {
            CompanyId = 1,
            AgreementFolio = "SLA-001",
            CustomerId = 101,
            CustomerName = "Walmart",
            AllowedGracePeriodMinutes = 60,
            PenaltyPerHourExcessAmount = 500m,
            MaxPenaltyCapAmount = 10000m,
            IsActive = true
        };
        _dbContext.CustomerServiceLevelAgreementIncidents.Add(sla);

        var incident = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-SLA-1",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-1",
            UnitId = 1,
            UnitEconomicNumber = "T-1",
            OperatorId = 1,
            OperatorFullName = "Op 1",
            CustomerId = 101,
            CustomerName = "Walmart",
            IncidentLocation = "Loc 1",
            IncidentTypeId = 1,
            IncidentTypeCode = "MEC",
            EstimatedDelayMinutes = 45, 
            SeverityLevel = "BAJA"
        };
        _dbContext.TripOperationalIncidents.Add(incident);
        await _dbContext.SaveChangesAsync();

        var result = await _service.CalculateIncidentPenaltyAsync(incident.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(0m);
    }

    [Fact]
    public async Task CalculateIncidentPenaltyAsync_WhenExceedsGracePeriod_ShouldCalculateHourlyPenalty()
    {
        var sla = new CustomerServiceLevelAgreementIncident
        {
            CompanyId = 1,
            AgreementFolio = "SLA-002",
            CustomerId = 102,
            CustomerName = "Costco",
            IncidentTypeCode = "VIAL",
            AllowedGracePeriodMinutes = 30,
            PenaltyPerHourExcessAmount = 600m,
            MaxPenaltyCapAmount = 5000m,
            IsActive = true
        };
        _dbContext.CustomerServiceLevelAgreementIncidents.Add(sla);

        var incident = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-SLA-2",
            AssignmentOrderId = 2,
            AssignmentOrderFolio = "OA-2",
            UnitId = 2,
            UnitEconomicNumber = "T-2",
            OperatorId = 2,
            OperatorFullName = "Op 2",
            CustomerId = 102,
            CustomerName = "Costco",
            IncidentLocation = "Loc 2",
            IncidentTypeId = 2,
            IncidentTypeCode = "VIAL",
            EstimatedDelayMinutes = 150, 
            SeverityLevel = "MEDIA"
        };
        _dbContext.TripOperationalIncidents.Add(incident);
        await _dbContext.SaveChangesAsync();

        var result = await _service.CalculateIncidentPenaltyAsync(incident.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(1200m);
    }

    [Fact]
    public async Task CreateCustomerNotificationAsync_WhenValid_ShouldPersistNotification()
    {
        var incident = new TripOperationalIncident
        {
            CompanyId = 1,
            IncidentFolio = "INC-NOTIF-1",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-1",
            UnitId = 1,
            UnitEconomicNumber = "T-1",
            OperatorId = 1,
            OperatorFullName = "Op 1",
            CustomerId = 50,
            CustomerName = "Liverpool CEDIS",
            IncidentLocation = "Loc 1",
            IncidentTypeId = 1,
            IncidentTypeCode = "MEC",
            SeverityLevel = "MEDIA"
        };
        _dbContext.TripOperationalIncidents.Add(incident);
        await _dbContext.SaveChangesAsync();

        var dto = new CreateCustomerIncidentNotificationDto(
            IncidentId: incident.Id,
            IncidentFolio: "INC-NOTIF-1",
            CustomerId: 50,
            CustomerName: "Liverpool CEDIS",
            CustomerContactName: "Lic. Andrea Garza",
            CustomerContactEmail: "andrea.garza@liverpool.com.mx",
            NotificationMethod: "CORREO_AUTOMATICO",
            OriginalDeliveryEtaUtc: DateTime.UtcNow.AddHours(2),
            RescheduledDeliveryEtaUtc: DateTime.UtcNow.AddHours(4),
            DelayImpactMinutes: 120,
            JustificationReason: "Retraso por ponchadura en tramo autopista"
        );

        var result = await _service.SendCustomerNotificationAsync(dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.NotificationFolio.Should().StartWith("NOT-");
        result.Value.ClientAcknowledgmentStatus.Should().Be("PENDIENTE_ACUSE");
    }

    [Fact]
    public async Task AcknowledgeCustomerNotificationAsync_WhenValid_ShouldSetStatus()
    {
        var notif = new CustomerIncidentNotification
        {
            CompanyId = 1,
            NotificationFolio = "NOT-2026-TEST",
            IncidentId = 1,
            IncidentFolio = "INC-1",
            CustomerId = 1,
            CustomerName = "Cust 1",
            CustomerContactName = "Contact 1",
            CustomerContactEmail = "c@test.com",
            NotificationMethod = "PORTAL",
            ClientAcknowledgmentStatus = "PENDIENTE_ACUSE"
        };
        _dbContext.CustomerIncidentNotifications.Add(notif);
        await _dbContext.SaveChangesAsync();

        var ackDto = new AcknowledgeCustomerNotificationDto(
            NotificationId: notif.Id,
            AcknowledgmentStatus: "EXCEPCION_ACEPTADA_SIN_PENALIZACION",
            AcknowledgedByContact: "Lic. Laura Benítez",
            Notes: "Aceptado sin penalización por fuerza mayor"
        );

        var result = await _service.AcknowledgeCustomerNotificationAsync(ackDto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.ClientAcknowledgmentStatus.Should().Be("EXCEPCION_ACEPTADA_SIN_PENALIZACION");
        result.Value.AcknowledgedDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldReturnValidKpis()
    {
        var summary = await _service.GetDashboardSummaryAsync(CancellationToken.None);

        summary.IsSuccess.Should().BeTrue();
        summary.Value.Should().NotBeNull();
        summary.Value.ActiveOpenIncidents.Should().BeGreaterThanOrEqualTo(0);
    }
}
