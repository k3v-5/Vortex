using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    private static readonly string[] ReservedReportWords =
    [
        "@FechaInicial", "@FechaFinal", "@IdEmpresa", "@FechaHoy", "@AnioActual", "@MesActual"
    ];

    public async Task<Result<AutomaticReportV2CatalogsDto>> GetAutomaticReportV2CatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportV2CatalogsDto>.Failure("Empresa requerida.");

        var genericReports = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters().AsNoTracking()
            .Where(g => !g.IsDeleted && g.CompanyId == companyId)
            .OrderBy(g => g.Name)
            .Select(g => new AutomaticReportCatalogItemDto(g.Id.ToString(), g.Name))
            .ToListAsync(ct);

        var statuses = new[]
        {
            new AutomaticReportCatalogItemDto("ACTIVO", "ACTIVO"),
            new AutomaticReportCatalogItemDto("INACTIVO", "INACTIVO"),
            new AutomaticReportCatalogItemDto("SUSPENDIDO", "SUSPENDIDO")
        };

        var types = new[]
        {
            new AutomaticReportCatalogItemDto("OPERATIVO", "OPERATIVO"),
            new AutomaticReportCatalogItemDto("FACTURACION", "FACTURACION"),
            new AutomaticReportCatalogItemDto("UNIDADES", "UNIDADES"),
            new AutomaticReportCatalogItemDto("TRAFICO", "TRAFICO"),
            new AutomaticReportCatalogItemDto("GENERICO", "GENERICO")
        };

        return Result<AutomaticReportV2CatalogsDto>.Success(
            new AutomaticReportV2CatalogsDto(statuses, types, genericReports, ReservedReportWords));
    }

    public async Task<Result<AutomaticReportScheduleLegacyDto>> GetAutomaticReportV2LegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Empresa requerida.");

        var schedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == id, ct);

        if (schedule is null)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Reporte automático no encontrado.");

        return await BuildAutomaticReportLegacyDtoAsync(companyId, schedule, string.Empty, ct);
    }

    public async Task<Result<AutomaticReportScheduleLegacyDto>> SaveAutomaticReportV2LegacyAsync(
        int companyId,
        SaveAutomaticReportV2Request request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ReportName))
            return Result<AutomaticReportScheduleLegacyDto>.Failure("El nombre del reporte es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.ReportViewType))
            return Result<AutomaticReportScheduleLegacyDto>.Failure("El tipo de reporte es obligatorio.");

        var name = request.ReportName.Trim();
        var currentId = request.Id ?? 0;
        var duplicateName = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .AnyAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id != currentId
                && s.ReportName.ToLower() == name.ToLower(), ct);
        if (duplicateName)
            return Result<AutomaticReportScheduleLegacyDto>.Failure($"Ya existe un reporte con el nombre <b>{name}</b>.");

        var viewType = request.ReportViewType.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(request.SubReportType) || request.SubReportType.Trim().Equals("NO_CONFIGURADO", StringComparison.OrdinalIgnoreCase))
            return Result<AutomaticReportScheduleLegacyDto>.Failure($"Subtipo reporte no configurado para el tipo de reporte: <b>{viewType}</b>.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var schedule = currentId > 0
            ? await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == currentId, ct)
            : null;

        if (currentId > 0 && schedule is null)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Reporte automático no encontrado.");

        if (schedule is null)
        {
            schedule = new AutomatedReportSchedule
            {
                CompanyId = companyId,
                ScheduleCode = $"RPT-V2-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
                ExecutionTime = "06:00",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AutomatedReportSchedules.Add(schedule);
        }

        schedule.ReportName = name;
        schedule.ReportType = viewType;
        schedule.Frequency = string.IsNullOrWhiteSpace(request.Frequency) ? "DIARIO" : request.Frequency.Trim().ToUpperInvariant();
        schedule.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        schedule.IsActive = schedule.Status == "ACTIVO";
        schedule.UpdatedBy = actor;
        schedule.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.AutomatedReportScheduleLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AutomatedReportScheduleId == schedule.Id, ct);

        if (ext is null)
        {
            ext = new AutomatedReportScheduleLegacyExtension
            {
                CompanyId = companyId,
                AutomatedReportScheduleId = schedule.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AutomatedReportScheduleLegacyExtensions.Add(ext);
        }

        ext.VersionTag = "V2";
        ext.ReportViewType = viewType;
        ext.SubReportType = request.SubReportType.Trim().ToUpperInvariant();
        ext.SenderEmail = request.SenderEmail?.Trim() ?? string.Empty;
        ext.MailServerHost = request.MailServerHost?.Trim() ?? string.Empty;
        ext.MailServerPort = request.MailServerPort ?? 587;
        ext.MailUsername = request.MailUsername?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(request.MailPassword))
            ext.MailPasswordSha256 = SecurityHelper.ComputeSha256Hash(request.MailPassword.Trim());
        ext.InternetAccessEnabled = request.InternetAccessEnabled;
        ext.PortalUsername = request.PortalUsername?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(request.PortalPassword))
            ext.PortalPasswordSha256 = SecurityHelper.ComputeSha256Hash(request.PortalPassword.Trim());
        ext.NotifyByWhatsApp = request.NotifyByWhatsApp;
        ext.DayMaskFlags = request.DayMaskFlags?.Trim() ?? string.Empty;
        ext.GenericReportDefinitionId = request.GenericReportDefinitionId;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await EnsureDefaultColumnsAsync(companyId, schedule.Id, viewType, actor, ct);
        await _dbContext.SaveChangesAsync(ct);

        return await BuildAutomaticReportLegacyDtoAsync(companyId, schedule, "Reporte guardado correctamente.", ct);
    }

    private async Task<Result<AutomaticReportScheduleLegacyDto>> BuildAutomaticReportLegacyDtoAsync(
        int companyId,
        AutomatedReportSchedule schedule,
        string message,
        CancellationToken ct)
    {
        var ext = await _dbContext.AutomatedReportScheduleLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AutomatedReportScheduleId == schedule.Id, ct);

        var recipients = await _dbContext.AutomatedReportRecipients.IgnoreQueryFilters().AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.ScheduleId == schedule.Id)
            .OrderBy(r => r.Id)
            .ToListAsync(ct);

        var relations = recipients
            .Where(r => r.RecipientType == "CONVENIO" || r.RecipientType == "BENEFICIARIO")
            .Select(r =>
            {
                var table = r.RecipientType == "CONVENIO" ? "e_convenio_venta" : "e_Beneficiarios";
                var refId = 0;
                if (!string.IsNullOrWhiteSpace(r.ClientOrDepartmentReference) && r.ClientOrDepartmentReference.Contains(':'))
                    _ = int.TryParse(r.ClientOrDepartmentReference.Split(':').Last(), out refId);
                return new AutomaticReportRelationDto(r.Id, table, refId, r.RecipientName, r.EmailAddress);
            }).ToList();

        var slots = await _dbContext.AutomatedReportScheduleSlots.IgnoreQueryFilters().AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && s.ScheduleId == schedule.Id)
            .OrderBy(s => s.Id)
            .Select(s => new AutomaticReportScheduleSlotDto(s.Id, s.DayOfWeekName, s.ExecutionHour, s.ExecutionMinute))
            .ToListAsync(ct);

        var columns = await _dbContext.AutomatedReportColumnSettings.IgnoreQueryFilters().AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.ScheduleId == schedule.Id)
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id)
            .Select(c => new AutomaticReportColumnSettingDto(c.Id, c.ReportType, c.ColumnName, c.ColumnAlias, c.DisplayOrder, c.ShowColumn))
            .ToListAsync(ct);

        var parameters = await _dbContext.AutomatedReportFilterParameters.IgnoreQueryFilters().AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId && p.ScheduleId == schedule.Id)
            .OrderBy(p => p.Id)
            .Select(p => new AutomaticReportGenericParamValueDto(p.ParameterKey, p.DataType, p.ParameterValue))
            .ToListAsync(ct);

        return Result<AutomaticReportScheduleLegacyDto>.Success(new AutomaticReportScheduleLegacyDto(
            schedule.Id,
            schedule.CompanyId,
            ext?.VersionTag ?? "V2",
            schedule.ReportName,
            ext?.ReportViewType ?? schedule.ReportType,
            ext?.SubReportType ?? string.Empty,
            schedule.Frequency,
            schedule.Status,
            ext?.SenderEmail ?? string.Empty,
            ext?.MailServerHost ?? string.Empty,
            ext?.MailServerPort ?? 587,
            ext?.MailUsername ?? string.Empty,
            ext?.InternetAccessEnabled ?? false,
            ext?.PortalUsername ?? string.Empty,
            ext?.NotifyByWhatsApp ?? false,
            ext?.IntervalDays,
            ext?.ReportByStatus ?? false,
            ext?.IncludeUnassigned ?? false,
            ext?.DayMaskFlags ?? string.Empty,
            schedule.NextExecutionUtc,
            ext?.GenericReportDefinitionId,
            message,
            relations,
            slots,
            columns,
            parameters));
    }
}
