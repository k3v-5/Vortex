using Vortex.Application.Features.SystemCutover.DTOs;
using Vortex.Application.Features.SystemCutover.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public class CutoverService : ICutoverService
{
    private readonly VortexDbContext _dbContext;
    private readonly IValidator<ExecuteCutoverRequest> _executeValidator;
    private readonly IValidator<RollbackCutoverRequest> _rollbackValidator;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<CutoverService> _logger;

    private static volatile bool _inProcessCutoverActive = false;

    public CutoverService(
        VortexDbContext dbContext,
        IValidator<ExecuteCutoverRequest> executeValidator,
        IValidator<RollbackCutoverRequest> rollbackValidator,
        ITenantContext tenantContext,
        ILogger<CutoverService> logger)
    {
        _dbContext = dbContext;
        _executeValidator = executeValidator;
        _rollbackValidator = rollbackValidator;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<Result<CutoverStatusDto>> GetCutoverStatusAsync(CancellationToken ct = default)
    {
        var record = await _dbContext.SystemCutovers
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            record = new SystemCutover(0, "SYSTEM")
            {
                Status = _inProcessCutoverActive ? "STANDALONE_MODERN_ACTIVE" : "DUAL_RUN_YARP_ACTIVE",
                IsCutoverComplete = _inProcessCutoverActive,
                IsYarpDecommissioned = _inProcessCutoverActive,
                IsLegacyMonolithShutdown = _inProcessCutoverActive
            };
            _dbContext.SystemCutovers.Add(record);
            await _dbContext.SaveChangesAsync(ct);
        }
        else if (_inProcessCutoverActive && !record.IsCutoverComplete)
        {
            record.ExecuteCutover("SYSTEM_BOOTSTRAP", "Sincronización automática de corte activo");
            await _dbContext.SaveChangesAsync(ct);
        }

        return Result<CutoverStatusDto>.Success(MapToDto(record));
    }

    public async Task<Result<CutoverStatusDto>> ProcessCutoverAsync(
        ExecuteCutoverRequest request,
        string currentUser,
        CancellationToken ct = default)
    {
        var validation = await _executeValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CutoverStatusDto>.Failure(errors, "VALIDATION_FAILED");
        }

        var record = await _dbContext.SystemCutovers
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            record = new SystemCutover(0, currentUser);
            _dbContext.SystemCutovers.Add(record);
        }

        record.ExecuteCutover(request.ExecutedBy, request.Notes);
        _inProcessCutoverActive = true;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogWarning(
            "CORTE DEFINITIVO EJECUTADO EXITOSAMENTE por {User}. El monolito IIS legacy ha sido apagado y el gateway YARP desacoplado. Sistema operando 100% Standalone.",
            request.ExecutedBy);

        return Result<CutoverStatusDto>.Success(MapToDto(record));
    }

    public async Task<Result<CutoverStatusDto>> RollbackCutoverAsync(
        RollbackCutoverRequest request,
        string currentUser,
        CancellationToken ct = default)
    {
        var validation = await _rollbackValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CutoverStatusDto>.Failure(errors, "VALIDATION_FAILED");
        }

        var record = await _dbContext.SystemCutovers
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync(ct);

        if (record == null)
        {
            record = new SystemCutover(0, currentUser);
            _dbContext.SystemCutovers.Add(record);
        }

        record.RollbackToDualRun(request.ExecutedBy, request.Reason);
        _inProcessCutoverActive = false;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogCritical(
            "ROLLBACK DE CORTE EJECUTADO por {User}. Motivo: {Reason}. Tráfico de fallback reabierto hacia monolito legacy.",
            request.ExecutedBy,
            request.Reason);

        return Result<CutoverStatusDto>.Success(MapToDto(record));
    }

    public async Task<bool> ShouldInterceptLegacyRouteAsync(CancellationToken ct = default)
    {
        if (_inProcessCutoverActive) return true;

        var record = await _dbContext.SystemCutovers
            .OrderByDescending(c => c.Id)
            .Select(c => c.IsCutoverComplete)
            .FirstOrDefaultAsync(ct);

        _inProcessCutoverActive = record;
        return record;
    }

    private static CutoverStatusDto MapToDto(SystemCutover record)
    {
        var modules = new List<DomainModuleStatusDto>
        {
            new("fleet", "Flota, Tráfico y Despacho Operativo", 1, "CERTIFIED_ACTIVE", 11, "AssignmentOrder", "e_ordenAsignacion (314 cols)", "ITripValidationPolicy"),
            new("maintenance", "Talleres, Mantenimiento y Órdenes de Servicio", 2, "CERTIFIED_ACTIVE", 6, "WorkOrder", "e_OrdenServicio (433 cols)", "IWorkshopApprovalPolicy"),
            new("procurement", "Almacenes, Inventarios y Compras", 3, "CERTIFIED_ACTIVE", 8, "PurchaseOrder", "e_OrdenDeCompra (37 cols) & e_Productos (73 cols)", "IPurchaseApprovalPolicy"),
            new("billing", "Facturación Electrónica y Carta Porte SAT 3.1", 4, "CERTIFIED_ACTIVE", 6, "Invoice", "e_Factura (128 cols)", "IBillingPolicy + IPacTimbradoService"),
            new("payroll", "Capital Humano, Operadores y Nómina", 5, "CERTIFIED_ACTIVE", 5, "Employee", "e_Trabajadores (305 cols)", "IPayrollPolicy")
        };

        var godTables = new List<GodTableSummaryDto>
        {
            new("e_ordenAsignacion", 314, "AssignmentOrder", new[] { "Resources", "Schedule", "Tracking" }, "DECOMPOSED_100%"),
            new("e_OrdenServicio", 433, "WorkOrder", new[] { "Costs", "Schedule", "Task", "Part" }, "DECOMPOSED_100%"),
            new("e_OrdenDeCompra", 37, "PurchaseOrder", new[] { "Totals", "Item" }, "DECOMPOSED_100%"),
            new("e_Productos", 73, "PurchaseOrderItem", Array.Empty<string>(), "DECOMPOSED_100%"),
            new("e_Factura", 128, "Invoice", new[] { "Totals", "Item", "CartaPorte", "Timbre" }, "DECOMPOSED_100%"),
            new("e_Trabajadores", 305, "Employee", new[] { "Employment", "SocialSecurity", "DriverProfile", "Incident" }, "DECOMPOSED_100%")
        };

        return new CutoverStatusDto(
            record.Id,
            record.Status,
            record.IsCutoverComplete,
            record.IsYarpDecommissioned,
            record.IsLegacyMonolithShutdown,
            record.CutoverExecutedAtUtc,
            record.ExecutedBy,
            record.Notes,
            TotalScreensMigrated: 36,
            TotalGodTablesDecomposed: 6,
            TotalColumnsNormalized: 1290,
            ActiveArchitecture: record.ActiveArchitecture,
            Modules: modules,
            GodTables: godTables);
    }
}
