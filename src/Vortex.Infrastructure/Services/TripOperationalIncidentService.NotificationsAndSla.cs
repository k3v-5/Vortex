using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripOperationalIncidentService
{
    public async Task<Result<IReadOnlyList<CustomerIncidentNotificationDto>>> GetCustomerNotificationsAsync(
        int? incidentId = null,
        int? customerId = null,
        CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.CustomerIncidentNotifications
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (incidentId.HasValue && incidentId.Value > 0)
            query = query.Where(x => x.IncidentId == incidentId.Value);

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        var list = await query
            .OrderByDescending(x => x.NotificationDateUtc)
            .Select(x => new CustomerIncidentNotificationDto(
                x.Id,
                x.CompanyId,
                x.NotificationFolio,
                x.IncidentId,
                x.IncidentFolio,
                x.CustomerId,
                x.CustomerName,
                x.CustomerContactName,
                x.CustomerContactEmail,
                x.NotificationDateUtc,
                x.NotificationMethod,
                x.OriginalDeliveryEtaUtc,
                x.RescheduledDeliveryEtaUtc,
                x.DelayImpactMinutes,
                x.JustificationReason,
                x.ClientAcknowledgmentStatus,
                x.ClientAcknowledgmentNotes,
                x.AcknowledgedDateUtc,
                x.AcknowledgedByContact,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CustomerIncidentNotificationDto>>.Success(list);
    }

    public async Task<Result<CustomerIncidentNotificationDto>> SendCustomerNotificationAsync(CreateCustomerIncidentNotificationDto dto, CancellationToken ct = default)
    {
        var validator = new CreateCustomerIncidentNotificationValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<CustomerIncidentNotificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var year = DateTime.UtcNow.Year;
        var nextCount = await _dbContext.CustomerIncidentNotifications.CountAsync(x => x.CompanyId == companyId, ct) + 1;
        var folio = $"NOT-{year}-{nextCount:D4}";

        var notification = new CustomerIncidentNotification
        {
            CompanyId = companyId,
            NotificationFolio = folio,
            IncidentId = dto.IncidentId,
            IncidentFolio = dto.IncidentFolio,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            CustomerContactName = dto.CustomerContactName,
            CustomerContactEmail = dto.CustomerContactEmail,
            NotificationDateUtc = DateTime.UtcNow,
            NotificationMethod = dto.NotificationMethod,
            OriginalDeliveryEtaUtc = dto.OriginalDeliveryEtaUtc,
            RescheduledDeliveryEtaUtc = dto.RescheduledDeliveryEtaUtc,
            DelayImpactMinutes = dto.DelayImpactMinutes,
            JustificationReason = dto.JustificationReason,
            ClientAcknowledgmentStatus = "PENDIENTE_ACUSE",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CustomerIncidentNotifications.Add(notification);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Notificación a cliente {Folio} enviada a {Email} por incidencia {IncFolio}.",
            folio, dto.CustomerContactEmail, dto.IncidentFolio);

        var resultDto = new CustomerIncidentNotificationDto(
            notification.Id,
            notification.CompanyId,
            notification.NotificationFolio,
            notification.IncidentId,
            notification.IncidentFolio,
            notification.CustomerId,
            notification.CustomerName,
            notification.CustomerContactName,
            notification.CustomerContactEmail,
            notification.NotificationDateUtc,
            notification.NotificationMethod,
            notification.OriginalDeliveryEtaUtc,
            notification.RescheduledDeliveryEtaUtc,
            notification.DelayImpactMinutes,
            notification.JustificationReason,
            notification.ClientAcknowledgmentStatus,
            notification.ClientAcknowledgmentNotes,
            notification.AcknowledgedDateUtc,
            notification.AcknowledgedByContact,
            notification.CreatedAtUtc
        );

        return Result<CustomerIncidentNotificationDto>.Success(resultDto);
    }

    public async Task<Result<CustomerIncidentNotificationDto>> AcknowledgeCustomerNotificationAsync(AcknowledgeCustomerNotificationDto dto, CancellationToken ct = default)
    {
        var validator = new AcknowledgeCustomerNotificationValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<CustomerIncidentNotificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var notification = await _dbContext.CustomerIncidentNotifications
            .FirstOrDefaultAsync(x => x.Id == dto.NotificationId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (notification == null)
            return Result<CustomerIncidentNotificationDto>.Failure($"Notificación #{dto.NotificationId} no encontrada.");

        notification.ClientAcknowledgmentStatus = dto.AcknowledgmentStatus;
        notification.AcknowledgedByContact = dto.AcknowledgedByContact;
        notification.ClientAcknowledgmentNotes = dto.Notes;
        notification.AcknowledgedDateUtc = DateTime.UtcNow;
        notification.UpdatedAtUtc = DateTime.UtcNow;
        notification.UpdatedBy = _tenantContext.CurrentUser;

        await _dbContext.SaveChangesAsync(ct);

        var resultDto = new CustomerIncidentNotificationDto(
            notification.Id,
            notification.CompanyId,
            notification.NotificationFolio,
            notification.IncidentId,
            notification.IncidentFolio,
            notification.CustomerId,
            notification.CustomerName,
            notification.CustomerContactName,
            notification.CustomerContactEmail,
            notification.NotificationDateUtc,
            notification.NotificationMethod,
            notification.OriginalDeliveryEtaUtc,
            notification.RescheduledDeliveryEtaUtc,
            notification.DelayImpactMinutes,
            notification.JustificationReason,
            notification.ClientAcknowledgmentStatus,
            notification.ClientAcknowledgmentNotes,
            notification.AcknowledgedDateUtc,
            notification.AcknowledgedByContact,
            notification.CreatedAtUtc
        );

        return Result<CustomerIncidentNotificationDto>.Success(resultDto);
    }

    public async Task<Result<IReadOnlyList<CustomerSlaIncidentDto>>> GetCustomerSlasAsync(int? customerId = null, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.CustomerServiceLevelAgreementIncidents
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        var list = await query
            .OrderBy(x => x.CustomerName)
            .Select(x => new CustomerSlaIncidentDto(
                x.Id,
                x.CompanyId,
                x.AgreementFolio,
                x.CustomerId,
                x.CustomerName,
                x.IncidentTypeCode,
                x.AllowedGracePeriodMinutes,
                x.PenaltyPerHourExcessAmount,
                x.MaxPenaltyCapAmount,
                x.RequiresPoliceReportForForceMajeure,
                x.AllowDeductionFromFreightInvoice,
                x.IsActive,
                x.Description,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CustomerSlaIncidentDto>>.Success(list);
    }

    public async Task<Result<CustomerSlaIncidentDto>> CreateCustomerSlaAsync(CreateCustomerSlaIncidentDto dto, CancellationToken ct = default)
    {
        var validator = new CreateCustomerSlaIncidentValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<CustomerSlaIncidentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var year = DateTime.UtcNow.Year;
        var nextCount = await _dbContext.CustomerServiceLevelAgreementIncidents.CountAsync(x => x.CompanyId == companyId, ct) + 1;
        var folio = $"SLA-{year}-{nextCount:D3}";

        var sla = new CustomerServiceLevelAgreementIncident
        {
            CompanyId = companyId,
            AgreementFolio = folio,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            IncidentTypeCode = dto.IncidentTypeCode,
            AllowedGracePeriodMinutes = dto.AllowedGracePeriodMinutes,
            PenaltyPerHourExcessAmount = dto.PenaltyPerHourExcessAmount,
            MaxPenaltyCapAmount = dto.MaxPenaltyCapAmount,
            RequiresPoliceReportForForceMajeure = dto.RequiresPoliceReportForForceMajeure,
            AllowDeductionFromFreightInvoice = dto.AllowDeductionFromFreightInvoice,
            IsActive = true,
            Description = dto.Description,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CustomerServiceLevelAgreementIncidents.Add(sla);
        await _dbContext.SaveChangesAsync(ct);

        var resultDto = new CustomerSlaIncidentDto(
            sla.Id,
            sla.CompanyId,
            sla.AgreementFolio,
            sla.CustomerId,
            sla.CustomerName,
            sla.IncidentTypeCode,
            sla.AllowedGracePeriodMinutes,
            sla.PenaltyPerHourExcessAmount,
            sla.MaxPenaltyCapAmount,
            sla.RequiresPoliceReportForForceMajeure,
            sla.AllowDeductionFromFreightInvoice,
            sla.IsActive,
            sla.Description,
            sla.CreatedAtUtc
        );

        return Result<CustomerSlaIncidentDto>.Success(resultDto);
    }

    public async Task<Result<decimal>> CalculateIncidentPenaltyAsync(int incidentId, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var incident = await _dbContext.TripOperationalIncidents
            .FirstOrDefaultAsync(x => x.Id == incidentId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (incident == null)
            return Result<decimal>.Failure($"Incidencia #{incidentId} no encontrada.");

        var policy = _policyProvider.GetPolicy<ITripOperationalIncidentPolicy>(companyId);

        var sla = await _dbContext.CustomerServiceLevelAgreementIncidents
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.CustomerId == incident.CustomerId && 
                (x.IncidentTypeCode == incident.IncidentTypeCode || x.IncidentTypeCode == "TODAS" || string.IsNullOrEmpty(x.IncidentTypeCode)) && 
                x.IsActive && !x.IsDeleted, ct);

        var grace = sla?.AllowedGracePeriodMinutes ?? 60;
        var penaltyPerHour = sla?.PenaltyPerHourExcessAmount ?? 500.00m;
        var maxCap = sla?.MaxPenaltyCapAmount ?? 10000.00m;

        var isExempt = incident.RootCauseCategory == "CLIMA_FUERZA_MAYOR";
        var penalty = policy.CalculateSlaDelayPenalty(
            incident.EstimatedDelayMinutes,
            grace,
            penaltyPerHour,
            maxCap,
            isExempt
        );

        return Result<decimal>.Success(penalty);
    }

    public async Task<Result<IReadOnlyList<TripIncidentTypeCatalogDto>>> GetIncidentTypesCatalogAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TripIncidentTypeCatalogs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Category)
            .ThenBy(x => x.TypeName)
            .Select(x => new TripIncidentTypeCatalogDto(
                x.Id,
                x.CompanyId,
                x.TypeCode,
                x.TypeName,
                x.Category,
                x.DefaultSeverityLevel,
                x.RequiresImmediateCustomerAlert,
                x.RequiresSupervisorIntervention,
                x.Description
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripIncidentTypeCatalogDto>>.Success(list);
    }

    public async Task<Result<TripIncidentTypeCatalogDto>> CreateIncidentTypeCatalogAsync(CreateTripIncidentTypeCatalogDto dto, CancellationToken ct = default)
    {
        var validator = new CreateTripIncidentTypeCatalogValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TripIncidentTypeCatalogDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var type = new TripIncidentTypeCatalog
        {
            CompanyId = companyId,
            TypeCode = dto.TypeCode,
            TypeName = dto.TypeName,
            Category = dto.Category,
            DefaultSeverityLevel = dto.DefaultSeverityLevel,
            RequiresImmediateCustomerAlert = dto.RequiresImmediateCustomerAlert,
            RequiresSupervisorIntervention = dto.RequiresSupervisorIntervention,
            Description = dto.Description,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripIncidentTypeCatalogs.Add(type);
        await _dbContext.SaveChangesAsync(ct);

        var resultDto = new TripIncidentTypeCatalogDto(
            type.Id,
            type.CompanyId,
            type.TypeCode,
            type.TypeName,
            type.Category,
            type.DefaultSeverityLevel,
            type.RequiresImmediateCustomerAlert,
            type.RequiresSupervisorIntervention,
            type.Description
        );

        return Result<TripIncidentTypeCatalogDto>.Success(resultDto);
    }
}
