using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TrafficControlAndTripTrackingService
{
    public async Task<Result<CompanyOperationalAlertBannerLegacyDto>> EvaluateCompanyAlertBannerLegacyAsync(
        EvaluateCompanyAlertBannerLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<CompanyOperationalAlertBannerLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var alerts = await _dbContext.TripOperationalAlerts
            .AsNoTracking()
            .Where(a => a.CompanyId == request.CompanyId && !a.IsDeleted && !a.IsResolved)
            .OrderByDescending(a => a.AlertSeverity == "CRITICA")
            .ThenByDescending(a => a.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        string title;
        if (!string.IsNullOrWhiteSpace(request.TitleOverride))
        {
            title = request.TitleOverride.Trim();
        }
        else if (alerts.Any(a =>
            string.Equals(a.AlertCategory, "BLOQUEADO", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(a.AlertCode, "BLOQUEADO", StringComparison.OrdinalIgnoreCase)))
        {
            title = "BLOQUEADO";
        }
        else if (alerts.Count > 0)
        {
            title = "ALERTA EMPRESA";
        }
        else
        {
            title = "OPERACION NORMAL";
        }

        string redAlertMessage = !string.IsNullOrWhiteSpace(request.RedAlertMessageOverride)
            ? request.RedAlertMessageOverride.Trim()
            : string.Join(" | ", alerts.Select(a => a.Description).Where(d => !string.IsNullOrWhiteSpace(d)));

        bool isCompanyBlocked = string.Equals(title, "BLOQUEADO", StringComparison.OrdinalIgnoreCase);

        var items = alerts.Select(a => new CompanyOperationalAlertItemLegacyDto(
            a.Id,
            a.AlertCode,
            a.TripFolio,
            a.UnitCode,
            a.AlertCategory,
            a.AlertSeverity,
            a.Description,
            a.CreatedAtUtc)).ToList();

        return Result<CompanyOperationalAlertBannerLegacyDto>.Success(new CompanyOperationalAlertBannerLegacyDto(
            CompanyId: request.CompanyId,
            Title: title,
            RedAlertMessage: redAlertMessage,
            IsCompanyBlocked: isCompanyBlocked,
            ShowContinueAction: !isCompanyBlocked,
            ShowSignOutAction: isCompanyBlocked,
            ForceSessionSignOut: isCompanyBlocked,
            ActiveAlerts: items));
    }
}
