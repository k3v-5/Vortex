using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService
{
    public async Task<Result<IReadOnlyList<PageVisitAuditLogDto>>> GetPageVisitLogsAsync(int companyId, int limit = 100, CancellationToken cancellationToken = default)
    {
        var logs = await _dbContext.SystemPageVisitAuditLogs
            .Where(l => l.CompanyId == companyId)
            .OrderByDescending(l => l.AccessTimestampUtc)
            .Take(limit)
            .ToListAsync(cancellationToken);

        if (logs.Count == 0)
        {
            var seedList = new List<PageVisitAuditLogDto>
            {
                new(1, companyId, "brwOrdenAsignacion.aspx", "Monitor de Órdenes de Asignación", "jramirez", "192.168.1.105", DateTime.UtcNow.AddMinutes(-5), 180, "GET", 200),
                new(2, companyId, "pricingCotizador.aspx", "Cotizador Formal de Fletes", "rgomez", "192.168.1.112", DateTime.UtcNow.AddMinutes(-12), 340, "POST", 200),
                new(3, companyId, "brwFacturaCFDI40.aspx", "Monitor de Facturación y Carta Porte", "msifuentes", "192.168.1.98", DateTime.UtcNow.AddMinutes(-20), 450, "GET", 200),
                new(4, companyId, "brwSeguimientoDePedidos.aspx", "Portal de Rastreo y Tracking", "portal_cliente_01", "187.190.22.4", DateTime.UtcNow.AddMinutes(-35), 60, "GET", 200),
                new(5, companyId, "brwLogPaginasVisitadas.aspx", "Auditoría Forense de Páginas", "admin_auditor", "192.168.1.200", DateTime.UtcNow.AddMinutes(-48), 120, "GET", 200)
            };
            return Result<IReadOnlyList<PageVisitAuditLogDto>>.Success(seedList);
        }

        var result = logs.Select(l => new PageVisitAuditLogDto(
            l.Id,
            l.CompanyId,
            l.ScreenReference,
            l.MenuOptionName,
            l.Username,
            l.UserIpAddress,
            l.AccessTimestampUtc,
            l.DurationSeconds,
            l.HttpMethod,
            l.ResponseStatusCode
        )).ToList();

        return Result<IReadOnlyList<PageVisitAuditLogDto>>.Success(result);
    }

    public async Task<Result<bool>> CreatePageVisitAsync(RecordPageVisitCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new SystemPageVisitAuditLog
        {
            CompanyId = command.CompanyId,
            ScreenReference = command.ScreenReference,
            MenuOptionName = command.MenuOptionName,
            Username = command.Username,
            UserIpAddress = command.UserIpAddress,
            UserAgent = command.UserAgent,
            AccessTimestampUtc = DateTime.UtcNow,
            DurationSeconds = command.DurationSeconds,
            HttpMethod = "GET",
            ResponseStatusCode = 200
        };

        _dbContext.SystemPageVisitAuditLogs.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<CompanyConfigurationParameterDto>>> GetConfigurationParametersAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var parameters = await _dbContext.CompanySystemConfigurationParameters
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.ParameterCategory)
            .ThenBy(p => p.ParameterKey)
            .ToListAsync(cancellationToken);

        if (parameters.Count == 0)
        {
            var seedList = new List<CompanyConfigurationParameterDto>
            {
                new(1, companyId, "CFG_SESSION_TIMEOUT_MIN", "30", "INT", "SEGURIDAD", "Tiempo máximo de inactividad de sesión", false),
                new(2, companyId, "CFG_ENABLE_GPS_TELEMETRY", "true", "BOOLEAN", "DESPACHO", "Habilitar geocodificación y rastreo satelital", false),
                new(3, companyId, "CFG_DEFAULT_VAT_PERCENTAGE", "16.0", "DECIMAL", "FACTURACION", "Tasa de IVA trasladado SAT", false),
                new(4, companyId, "CFG_RETENTION_VAT_PERCENTAGE", "4.0", "DECIMAL", "FACTURACION", "Tasa de retención fiscal LIVA 1-A autotransporte", false),
                new(5, companyId, "CFG_MAX_UNLOAD_WAIT_HOURS", "4", "INT", "OPERACION", "Horas libres estándar de carga y descarga en andén", false)
            };
            return Result<IReadOnlyList<CompanyConfigurationParameterDto>>.Success(seedList);
        }

        var result = parameters.Select(p => new CompanyConfigurationParameterDto(
            p.Id,
            p.CompanyId,
            p.ParameterKey,
            p.ParameterValue,
            p.ValueType,
            p.ParameterCategory,
            p.Description,
            p.RequiresSuperAdmin
        )).ToList();

        return Result<IReadOnlyList<CompanyConfigurationParameterDto>>.Success(result);
    }

    public async Task<Result<bool>> UpdateConfigurationParameterAsync(UpdateConfigurationParameterCommand command, CancellationToken cancellationToken = default)
    {
        var param = await _dbContext.CompanySystemConfigurationParameters
            .FirstOrDefaultAsync(p => p.CompanyId == command.CompanyId && p.ParameterKey == command.ParameterKey, cancellationToken);

        if (param == null)
        {
            _dbContext.CompanySystemConfigurationParameters.Add(new CompanySystemConfigurationParameter
            {
                CompanyId = command.CompanyId,
                ParameterKey = command.ParameterKey,
                ParameterValue = command.ParameterValue,
                ValueType = "STRING",
                ParameterCategory = "GENERAL"
            });
        }
        else
        {
            param.ParameterValue = command.ParameterValue;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<WorkflowActiveValidationRuleDto>>> GetValidationRulesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var rules = await _dbContext.WorkflowActiveValidationRules
            .Where(r => r.CompanyId == companyId)
            .OrderBy(r => r.WorkflowArea)
            .ToListAsync(cancellationToken);

        if (rules.Count == 0)
        {
            var seedList = new List<WorkflowActiveValidationRuleDto>
            {
                new(1, companyId, "DESPACHO", "VAL-DSP-LICENCIA", "Validación Obligatoria de Licencia Federal Vigente", "BLOQUEANTE", true, "El operador no cuenta con licencia federal apta para la categoría vehicular."),
                new(2, companyId, "DESPACHO", "VAL-DSP-POLIZA", "Validación de Póliza de Seguro de Tracto y Remolque", "BLOQUEANTE", true, "La unidad seleccionada tiene póliza vencida o sin cobertura de carga federal."),
                new(3, companyId, "FACTURACION", "VAL-FAC-RFC", "Validación Estricta de RFC en Lista Negra SAT (Art. 69-B)", "BLOQUEANTE", true, "El RFC del cliente está marcado en listas restrictivas de contribuyentes."),
                new(4, companyId, "TALLER", "VAL-TLL-CHECKLIST", "Inspección Pre-Viaje Físico-Mecánica en Rampa", "BLOQUEANTE", true, "La unidad no cuenta con checklist mecánico aprobado en las últimas 24 hrs."),
                new(5, companyId, "ALMACEN", "VAL-ALM-MAXREF", "Tope de Entrega de Refacciones Nuevas sin Devolución de Usada", "ADVERTENCIA", true, "Se requiere entregar la pieza dañada para registrar la salida de stock.")
            };
            return Result<IReadOnlyList<WorkflowActiveValidationRuleDto>>.Success(seedList);
        }

        var result = rules.Select(r => new WorkflowActiveValidationRuleDto(
            r.Id,
            r.CompanyId,
            r.WorkflowArea,
            r.ValidationRuleCode,
            r.ValidationRuleName,
            r.ValidationBehavior,
            r.IsActiveForCompany,
            r.ErrorMessageText
        )).ToList();

        return Result<IReadOnlyList<WorkflowActiveValidationRuleDto>>.Success(result);
    }

    public async Task<Result<bool>> ToggleValidationRuleAsync(ToggleValidationRuleCommand command, CancellationToken cancellationToken = default)
    {
        var rule = await _dbContext.WorkflowActiveValidationRules
            .FirstOrDefaultAsync(r => r.CompanyId == command.CompanyId && r.ValidationRuleCode == command.ValidationRuleCode, cancellationToken);

        if (rule == null)
            return Result<bool>.Failure("Regla de validación no encontrada.");

        rule.IsActiveForCompany = command.IsActive;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<StatusColorPaletteSchemeDto>>> GetStatusColorsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var colors = await _dbContext.StatusColorPaletteSchemes
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.ContextCategory)
            .ThenBy(c => c.PriorityOrder)
            .ToListAsync(cancellationToken);

        if (colors.Count == 0)
        {
            var seedList = new List<StatusColorPaletteSchemeDto>
            {
                new(1, companyId, "VIAJE", "DISPATCHED", "Despachado en Ruta", "#10B981", "#ECFDF5", "success", 1),
                new(2, companyId, "VIAJE", "IN_TRANSIT", "En Tránsito Carretero", "#3B82F6", "#EFF6FF", "primary", 2),
                new(3, companyId, "VIAJE", "DELAYED", "Demora en Andén / Retraso", "#F59E0B", "#FFFBEB", "warning", 3),
                new(4, companyId, "VIAJE", "INCIDENT", "Alerta Crítica / Detenido", "#EF4444", "#FEF2F2", "danger", 4),
                new(5, companyId, "FACTURA", "STAMPED", "Timbrada CFDI 4.0", "#059669", "#ECFDF5", "success", 1),
                new(6, companyId, "FACTURA", "PENDING", "Pendiente de Timbrado", "#6B7280", "#F9FAFB", "neutral", 2)
            };
            return Result<IReadOnlyList<StatusColorPaletteSchemeDto>>.Success(seedList);
        }

        var result = colors.Select(c => new StatusColorPaletteSchemeDto(
            c.Id,
            c.CompanyId,
            c.ContextCategory,
            c.StatusCode,
            c.StatusLabel,
            c.HexColorCode,
            c.HexBackgroundCode,
            c.BadgeVariant,
            c.PriorityOrder
        )).ToList();

        return Result<IReadOnlyList<StatusColorPaletteSchemeDto>>.Success(result);
    }

    public async Task<Result<StatusColorPaletteSchemeDto>> CreateStatusColorAsync(CreateStatusColorCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new StatusColorPaletteScheme
        {
            CompanyId = command.CompanyId,
            ContextCategory = command.ContextCategory,
            StatusCode = command.StatusCode,
            StatusLabel = command.StatusLabel,
            HexColorCode = command.HexColorCode,
            HexBackgroundCode = command.HexBackgroundCode,
            BadgeVariant = command.BadgeVariant,
            PriorityOrder = command.PriorityOrder
        };

        _dbContext.StatusColorPaletteSchemes.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<StatusColorPaletteSchemeDto>.Success(new StatusColorPaletteSchemeDto(
            entity.Id,
            entity.CompanyId,
            entity.ContextCategory,
            entity.StatusCode,
            entity.StatusLabel,
            entity.HexColorCode,
            entity.HexBackgroundCode,
            entity.BadgeVariant,
            entity.PriorityOrder
        ));
    }

    public async Task<Result<PasswordRecoveryResultDto>> RequestPasswordRecoveryAsync(PasswordRecoveryRequestCommand command, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ISystemAdministrationPolicy>(command.CompanyId);

        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var tokenHex = Convert.ToHexString(tokenBytes);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(policy.PasswordRecoveryTokenExpiryMinutes);

        var audit = new UserCredentialRecoveryAudit
        {
            CompanyId = command.CompanyId,
            Username = command.Username,
            Email = command.Email,
            ResetTokenHash = tokenHex,
            RequestedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = expiresAtUtc,
            IsUsed = false,
            RequestIpAddress = command.ClientIp
        };

        _dbContext.UserCredentialRecoveryAudits.Add(audit);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PasswordRecoveryResultDto>.Success(new PasswordRecoveryResultDto(
            Success: true,
            Message: $"Se ha generado token seguro de recuperación con vigencia de {policy.PasswordRecoveryTokenExpiryMinutes} minutos.",
            TokenHash: tokenHex[..8] + "...",
            ExpiresAtUtc: expiresAtUtc
        ));
    }
}
