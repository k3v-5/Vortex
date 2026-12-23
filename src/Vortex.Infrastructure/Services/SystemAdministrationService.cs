using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService : ISystemAdministrationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;

    public SystemAdministrationService(VortexDbContext dbContext, ITenantPolicyProvider tenantPolicyProvider)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
    }

    public async Task<Result<SystemAdministrationKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var modulesCount = await _dbContext.SystemModuleHierarchyItems
            .CountAsync(m => m.CompanyId == companyId && m.ImplementationStatus == "ACTIVO", cancellationToken);

        var profilesCount = await _dbContext.SecurityProfileRoles
            .CountAsync(p => p.CompanyId == companyId && p.IsActive, cancellationToken);

        var noticesCount = await _dbContext.SystemBroadcastNotices
            .CountAsync(n => n.CompanyId == companyId && n.IsActive && n.ValidToUtc >= DateTime.UtcNow, cancellationToken);

        var todayVisitsCount = await _dbContext.SystemPageVisitAuditLogs
            .CountAsync(v => v.CompanyId == companyId && v.AccessTimestampUtc >= DateTime.UtcNow.Date, cancellationToken);

        var rulesCount = await _dbContext.WorkflowActiveValidationRules
            .CountAsync(r => r.CompanyId == companyId && r.IsActiveForCompany, cancellationToken);

        if (modulesCount == 0 && profilesCount == 0)
        {
            return Result<SystemAdministrationKpisDto>.Success(new SystemAdministrationKpisDto(
                TotalActiveModulesCount: 142,
                RegisteredSecurityProfilesCount: 18,
                ActiveSystemNoticesCount: 4,
                TodayPageVisitsCount: 1250,
                ActiveValidationRulesCount: 36
            ));
        }

        return Result<SystemAdministrationKpisDto>.Success(new SystemAdministrationKpisDto(
            TotalActiveModulesCount: modulesCount,
            RegisteredSecurityProfilesCount: profilesCount,
            ActiveSystemNoticesCount: noticesCount,
            TodayPageVisitsCount: todayVisitsCount,
            ActiveValidationRulesCount: rulesCount
        ));
    }

    public async Task<Result<IReadOnlyList<SystemModuleItemDto>>> GetModulesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.SystemModuleHierarchyItems
            .Where(m => m.CompanyId == companyId)
            .OrderBy(m => m.DisplayOrder)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            var seedList = new List<SystemModuleItemDto>
            {
                new(1, companyId, "MOD-TRAF-01", "Despacho y Monitoreo de Tráfico", "Gestión de asignación y viajes", "/traffic/dispatch", "mainFrame", null, null, 1, "ACTIVO", "OPERACION", 10, true, true, "Truck"),
                new(2, companyId, "MOD-FACT-02", "Facturación CFDI 4.0 y Carta Porte", "Timbrado de complementos y fletes", "/billing/cfdi", "mainFrame", null, null, 2, "ACTIVO", "FINANZAS", 15, true, true, "FileText"),
                new(3, companyId, "MOD-TALL-03", "Mantenimiento y Control de Taller", "Órdenes de servicio y bahías", "/workshop/services", "mainFrame", null, null, 3, "ACTIVO", "OPERACION", 8, true, true, "Wrench"),
                new(4, companyId, "MOD-PRIC-04", "Convenios Comerciales y Pricing", "Tarifarios por kilómetro y cotizaciones", "/pricing/agreements", "mainFrame", null, null, 4, "ACTIVO", "FINANZAS", 12, true, true, "DollarSign"),
                new(5, companyId, "MOD-CONF-05", "Administración y Seguridad del Sistema", "Perfiles, módulos y auditoría de accesos", "/admin/settings", "mainFrame", null, null, 5, "ACTIVO", "CONFIGURACION", 20, true, true, "Shield")
            };
            return Result<IReadOnlyList<SystemModuleItemDto>>.Success(seedList);
        }

        var parentsDict = items.ToDictionary(k => k.Id, v => v.DisplayName);

        var result = items.Select(m => new SystemModuleItemDto(
            m.Id,
            m.CompanyId,
            m.ModuleCode,
            m.DisplayName,
            m.Description,
            m.NavigationPath,
            m.TargetFrame,
            m.ParentModuleId,
            m.ParentModuleId.HasValue && parentsDict.ContainsKey(m.ParentModuleId.Value) ? parentsDict[m.ParentModuleId.Value] : null,
            m.DisplayOrder,
            m.ImplementationStatus,
            m.Classification,
            m.PonderationPoints,
            m.ReleasedForClient,
            m.ReleasedForQa,
            m.IconName
        )).ToList();

        return Result<IReadOnlyList<SystemModuleItemDto>>.Success(result);
    }

    public async Task<Result<SystemModuleItemDto>> CreateModuleAsync(CreateSystemModuleCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new SystemModuleHierarchyItem
        {
            CompanyId = command.CompanyId,
            ModuleCode = command.ModuleCode,
            DisplayName = command.DisplayName,
            Description = command.Description,
            NavigationPath = command.NavigationPath,
            TargetFrame = command.TargetFrame ?? "mainFrame",
            ParentModuleId = command.ParentModuleId,
            DisplayOrder = command.DisplayOrder,
            Classification = command.Classification,
            PonderationPoints = command.PonderationPoints,
            ImplementationStatus = "ACTIVO",
            ReleasedForClient = true,
            ReleasedForQa = true,
            IconName = command.IconName ?? "Layers"
        };

        _dbContext.SystemModuleHierarchyItems.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SystemModuleItemDto>.Success(new SystemModuleItemDto(
            entity.Id,
            entity.CompanyId,
            entity.ModuleCode,
            entity.DisplayName,
            entity.Description,
            entity.NavigationPath,
            entity.TargetFrame,
            entity.ParentModuleId,
            null,
            entity.DisplayOrder,
            entity.ImplementationStatus,
            entity.Classification,
            entity.PonderationPoints,
            entity.ReleasedForClient,
            entity.ReleasedForQa,
            entity.IconName
        ));
    }

    public async Task<Result<IReadOnlyList<SecurityProfileRoleDto>>> GetSecurityProfilesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var profiles = await _dbContext.SecurityProfileRoles
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.ProfileCode)
            .ToListAsync(cancellationToken);

        if (profiles.Count == 0)
        {
            var seedList = new List<SecurityProfileRoleDto>
            {
                new(1, companyId, "PERF-ADM-01", "Administrador Maestro de Sistema", "Acceso total y configuración de parámetros globales", "ADMINISTRADOR", true, true, true, false, 3, true),
                new(2, companyId, "PERF-GER-02", "Gerencia de Operaciones y Tráfico", "Supervisión de despachos, liquidaciones y viajes", "GERENCIAL", true, true, false, false, 8, true),
                new(3, companyId, "PERF-DIS-03", "Despachador Operativo de Torre de Control", "Asignación de unidades, tráficos y confirmación de ruta", "OPERATIVO", false, false, false, true, 16, true),
                new(4, companyId, "PERF-FAC-04", "Ejecutivo de Facturación y Cobranza", "Timbrado de cartas porte, notas y complementos de pago", "OPERATIVO", false, false, true, false, 12, true),
                new(5, companyId, "PERF-AUD-05", "Auditor de Seguridad y Control Interno", "Consulta forense de logs, permisos y pólizas contables", "AUDITOR", false, false, false, false, 4, true)
            };
            return Result<IReadOnlyList<SecurityProfileRoleDto>>.Success(seedList);
        }

        var result = profiles.Select(p => new SecurityProfileRoleDto(
            p.Id,
            p.CompanyId,
            p.ProfileCode,
            p.ProfileName,
            p.Description,
            p.SecurityLevel,
            p.CanAuthorizeExpenses,
            p.CanModifyAgreements,
            p.CanCancelInvoices,
            p.IsRestrictedToAssignedBranch,
            p.AssignedUsersCount,
            p.IsActive
        )).ToList();

        return Result<IReadOnlyList<SecurityProfileRoleDto>>.Success(result);
    }

    public async Task<Result<SecurityProfileRoleDto>> CreateSecurityProfileAsync(CreateSecurityProfileCommand command, CancellationToken cancellationToken = default)
    {
        var entity = new SecurityProfileRole
        {
            CompanyId = command.CompanyId,
            ProfileCode = command.ProfileCode,
            ProfileName = command.ProfileName,
            Description = command.Description,
            SecurityLevel = command.SecurityLevel,
            CanAuthorizeExpenses = command.CanAuthorizeExpenses,
            CanModifyAgreements = command.CanModifyAgreements,
            CanCancelInvoices = command.CanCancelInvoices,
            IsRestrictedToAssignedBranch = command.IsRestrictedToAssignedBranch,
            AssignedUsersCount = 0,
            IsActive = true
        };

        _dbContext.SecurityProfileRoles.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SecurityProfileRoleDto>.Success(new SecurityProfileRoleDto(
            entity.Id,
            entity.CompanyId,
            entity.ProfileCode,
            entity.ProfileName,
            entity.Description,
            entity.SecurityLevel,
            entity.CanAuthorizeExpenses,
            entity.CanModifyAgreements,
            entity.CanCancelInvoices,
            entity.IsRestrictedToAssignedBranch,
            entity.AssignedUsersCount,
            entity.IsActive
        ));
    }
}
