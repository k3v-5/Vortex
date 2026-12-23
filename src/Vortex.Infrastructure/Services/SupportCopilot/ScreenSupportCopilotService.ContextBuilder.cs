using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class ScreenSupportCopilotService
{
    private async Task<CopilotScreenMetadataDto> ResolveScreenMetadataAsync(
        string screenKey,
        string screenTitle,
        CancellationToken cancellationToken)
    {
        var menuNode = await _context.MenuNavigationNodes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                n => n.IsActive && !n.IsDeleted &&
                     (n.CanonicalScreenKey == screenKey || n.RoutePath == screenKey || n.Code == screenKey),
                cancellationToken);

        MenuNavigationNode? parentNode = null;
        if (menuNode?.ParentId != null)
        {
            parentNode = await _context.MenuNavigationNodes
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.Id == menuNode.ParentId.Value, cancellationToken);
        }

        var resolvedResult = _screenNameResolver.Resolve(screenKey);
        var resolvedScreen = resolvedResult.IsSuccess && resolvedResult.Value?.Found == true
            ? resolvedResult.Value
            : null;

        var domain = menuNode?.Domain
            ?? resolvedScreen?.Domain
            ?? InferDomainFromKey(screenKey);

        var displayEs = menuNode?.TitleEs
            ?? (IsTechnicalScreenTitle(screenTitle, screenKey) ? ResolveFriendlyTitleEs(screenKey, domain) : screenTitle);
        var displayEn = menuNode?.TitleEn
            ?? (IsTechnicalScreenTitle(screenTitle, screenKey) ? resolvedScreen?.StandardName ?? screenKey : screenTitle);

        var (purposeEs, purposeEn, stepsEs, stepsEn) = BuildDomainWorkflowGuide(screenKey, displayEs, displayEn, domain);

        return new CopilotScreenMetadataDto(
            ScreenKey: screenKey,
            DisplayTitleEs: displayEs,
            DisplayTitleEn: displayEn,
            Domain: domain,
            ModuleTitleEs: parentNode?.TitleEs,
            RoutePath: menuNode?.RoutePath,
            LegacyScreen: null,
            StoredProcedure: null,
            PurposeSummaryEs: purposeEs,
            PurposeSummaryEn: purposeEn,
            WorkflowStepsEs: stepsEs,
            WorkflowStepsEn: stepsEn
        );
    }

    private async Task<(IReadOnlyList<string> Permissions, IReadOnlyList<CopilotNavigationSuggestionDto> Modules)> LoadUserPermissionsAndModulesAsync(
        int companyId,
        int userId,
        string language,
        CancellationToken cancellationToken)
    {
        var user = await _context.SystemUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, cancellationToken);

        var isSuperAdmin = user?.IsSuperAdmin ?? false;
        var leafNodes = await _context.MenuNavigationNodes
            .AsNoTracking()
            .Where(n => n.IsActive && !n.IsDeleted && n.CanonicalScreenKey != null && n.RoutePath != null)
            .OrderBy(n => n.DisplayOrder)
            .ToListAsync(cancellationToken);

        if (isSuperAdmin)
        {
            var adminPerms = leafNodes
                .Take(12)
                .Select(n => language == "en"
                    ? $"{n.TitleEn}: View, Create, Update, Delete, Export, Execute"
                    : $"{n.TitleEs}: Ver, Crear, Editar, Eliminar, Exportar, Ejecutar")
                .ToList();

            var adminModules = leafNodes
                .Select(n => new CopilotNavigationSuggestionDto(
                    n.CanonicalScreenKey ?? n.RoutePath ?? n.Code,
                    n.TitleEs,
                    n.TitleEn,
                    n.Domain))
                .ToList();

            return (adminPerms, adminModules);
        }

        var roleIds = await _context.UserRoleAssignments
            .AsNoTracking()
            .Where(r => r.UserId == userId && (!r.CompanyId.HasValue || r.CompanyId == companyId) && !r.IsDeleted)
            .Select(r => r.RoleId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var rolePermissions = await _context.RoleMenuPermissions
            .AsNoTracking()
            .Where(p => roleIds.Contains(p.RoleId) && (!p.CompanyId.HasValue || p.CompanyId == companyId) && !p.IsDeleted && p.CanView)
            .ToListAsync(cancellationToken);

        var overrides = await _context.UserPermissionOverrides
            .AsNoTracking()
            .Where(o => o.UserId == userId && (!o.CompanyId.HasValue || o.CompanyId == companyId) && !o.IsDeleted)
            .ToListAsync(cancellationToken);

        var permByNode = rolePermissions
            .GroupBy(p => p.MenuNodeId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var permissionLines = new List<string>();
        var accessibleModules = new List<CopilotNavigationSuggestionDto>();

        foreach (var node in leafNodes)
        {
            permByNode.TryGetValue(node.Id, out var grants);
            var viewOverrides = overrides
                .Where(o => (o.MenuNodeId == null || o.MenuNodeId == node.Id)
                         && string.Equals(o.Permission, Permissions.View, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var canView = grants != null && grants.Count > 0;
            if (viewOverrides.Any(o => !o.IsGranted)) canView = false;
            else if (viewOverrides.Any(o => o.IsGranted)) canView = true;

            if (!canView)
                continue;

            accessibleModules.Add(new CopilotNavigationSuggestionDto(
                node.CanonicalScreenKey ?? node.RoutePath ?? node.Code,
                node.TitleEs,
                node.TitleEn,
                node.Domain));

            bool IsDenied(string perm) =>
                overrides.Any(o => !o.IsGranted && (o.MenuNodeId == null || o.MenuNodeId == node.Id)
                    && string.Equals(o.Permission, perm, StringComparison.OrdinalIgnoreCase));

            bool IsGrantedByOverride(string perm) =>
                overrides.Any(o => o.IsGranted && (o.MenuNodeId == null || o.MenuNodeId == node.Id)
                    && string.Equals(o.Permission, perm, StringComparison.OrdinalIgnoreCase));

            var grantList = grants ?? new List<RoleMenuPermission>();
            var caps = new List<string> { language == "en" ? "View" : "Ver" };
            if (!IsDenied(Permissions.Create) && (grantList.Any(x => x.CanCreate) || IsGrantedByOverride(Permissions.Create)))
                caps.Add(language == "en" ? "Create" : "Crear");
            if (!IsDenied(Permissions.Update) && (grantList.Any(x => x.CanUpdate) || IsGrantedByOverride(Permissions.Update)))
                caps.Add(language == "en" ? "Update" : "Editar");
            if (!IsDenied(Permissions.Delete) && (grantList.Any(x => x.CanDelete) || IsGrantedByOverride(Permissions.Delete)))
                caps.Add(language == "en" ? "Delete" : "Eliminar");
            if (!IsDenied(Permissions.Export) && (grantList.Any(x => x.CanExport) || IsGrantedByOverride(Permissions.Export)))
                caps.Add(language == "en" ? "Export" : "Exportar");
            if (!IsDenied(Permissions.Execute) && (grantList.Any(x => x.CanExecute) || IsGrantedByOverride(Permissions.Execute)))
                caps.Add(language == "en" ? "Execute" : "Ejecutar");

            var title = language == "en" ? node.TitleEn : node.TitleEs;
            permissionLines.Add($"{title}: {string.Join(", ", caps)}");
        }

        return (permissionLines, accessibleModules);
    }

    private async Task<IReadOnlyList<CopilotOperationalMetricDto>> LoadLiveOperationalMetricsAsync(
        int companyId,
        string domain,
        CancellationToken cancellationToken)
    {
        var metrics = new List<CopilotOperationalMetricDto>();

        switch (domain.ToUpperInvariant())
        {
            case "FLEET":
                var totalUnits = await _context.Units.AsNoTracking().CountAsync(u => u.CompanyId == companyId && !u.IsDeleted, cancellationToken);
                var totalOrders = await _context.AssignmentOrders.AsNoTracking().CountAsync(o => o.CompanyId == companyId && !o.IsDeleted, cancellationToken);
                var openOrders = await _context.AssignmentOrders.AsNoTracking().CountAsync(o => o.CompanyId == companyId && !o.IsDeleted && o.Status != "CANCELADO" && o.Status != "CERRADO" && o.Status != "LIQUIDADO", cancellationToken);
                metrics.Add(new("Unidades registradas", "Registered units", totalUnits.ToString()));
                metrics.Add(new("Órdenes de asignación totales", "Total assignment orders", totalOrders.ToString()));
                metrics.Add(new("Órdenes activas / abiertas", "Open / active orders", openOrders.ToString()));
                break;

            case "WORKSHOP":
                var openWo = await _context.WorkOrders.AsNoTracking().CountAsync(w => w.CompanyId == companyId && !w.IsDeleted && w.Status != "CERRADA" && w.Status != "CANCELADA", cancellationToken);
                var totalPo = await _context.PurchaseOrders.AsNoTracking().CountAsync(p => p.CompanyId == companyId && !p.IsDeleted, cancellationToken);
                var tires = await _context.TireAssets.AsNoTracking().CountAsync(t => t.CompanyId == companyId && !t.IsDeleted, cancellationToken);
                metrics.Add(new("Órdenes de trabajo abiertas", "Open work orders", openWo.ToString()));
                metrics.Add(new("Órdenes de compra de refacciones", "Parts purchase orders", totalPo.ToString()));
                metrics.Add(new("Llantas en inventario/flota", "Tracked tire assets", tires.ToString()));
                break;

            case "BILLING":
                var totalInv = await _context.Invoices.AsNoTracking().CountAsync(i => i.CompanyId == companyId && !i.IsDeleted, cancellationToken);
                var draftInv = await _context.Invoices.AsNoTracking().CountAsync(i => i.CompanyId == companyId && !i.IsDeleted && i.Status == "BORRADOR", cancellationToken);
                var reps = await _context.PaymentComplements.AsNoTracking().CountAsync(p => p.CompanyId == companyId && !p.IsDeleted, cancellationToken);
                metrics.Add(new("Facturas CFDI registradas", "Registered CFDI invoices", totalInv.ToString()));
                metrics.Add(new("Facturas en borrador pendientes de timbrar", "Draft invoices pending stamp", draftInv.ToString()));
                metrics.Add(new("Complementos REP 2.0", "REP 2.0 complements", reps.ToString()));
                break;

            case "FUEL":
                var tanks = await _context.FuelStorageTanks.AsNoTracking().CountAsync(t => t.CompanyId == companyId && !t.IsDeleted, cancellationToken);
                var loads = await _context.FuelLoads.AsNoTracking().CountAsync(l => l.CompanyId == companyId && !l.IsDeleted, cancellationToken);
                metrics.Add(new("Tanques de almacenamiento configurados", "Configured storage tanks", tanks.ToString()));
                metrics.Add(new("Cargas de combustible registradas", "Recorded fuel loads", loads.ToString()));
                break;

            case "PAYROLL":
                var employees = await _context.Employees.AsNoTracking().CountAsync(e => e.CompanyId == companyId && !e.IsDeleted, cancellationToken);
                var settlements = await _context.TripSettlements.AsNoTracking().CountAsync(s => s.CompanyId == companyId && !s.IsDeleted, cancellationToken);
                var loans = await _context.EmployeeLoans.AsNoTracking().CountAsync(l => l.CompanyId == companyId && !l.IsDeleted, cancellationToken);
                metrics.Add(new("Empleados y operadores activos", "Active employees & drivers", employees.ToString()));
                metrics.Add(new("Liquidaciones registradas", "Recorded trip settlements", settlements.ToString()));
                metrics.Add(new("Préstamos y anticipos", "Loans & advances", loans.ToString()));
                break;

            case "TREASURY":
                var accounts = await _context.BankAccounts.AsNoTracking().CountAsync(b => b.CompanyId == companyId && !b.IsDeleted, cancellationToken);
                var movements = await _context.BankMovements.AsNoTracking().CountAsync(m => m.CompanyId == companyId && !m.IsDeleted, cancellationToken);
                metrics.Add(new("Cuentas bancarias", "Bank accounts", accounts.ToString()));
                metrics.Add(new("Movimientos bancarios", "Bank movements", movements.ToString()));
                break;

            case "COMMERCIAL":
                var customers = await _context.Customers.AsNoTracking().CountAsync(c => c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
                var agreements = await _context.CommercialAgreements.AsNoTracking().CountAsync(a => a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
                metrics.Add(new("Clientes registrados", "Registered customers", customers.ToString()));
                metrics.Add(new("Convenios tarifarios", "Pricing agreements", agreements.ToString()));
                break;

            default:
                var units = await _context.Units.AsNoTracking().CountAsync(u => u.CompanyId == companyId && !u.IsDeleted, cancellationToken);
                var staff = await _context.Employees.AsNoTracking().CountAsync(e => e.CompanyId == companyId && !e.IsDeleted, cancellationToken);
                var invoices = await _context.Invoices.AsNoTracking().CountAsync(i => i.CompanyId == companyId && !i.IsDeleted, cancellationToken);
                metrics.Add(new("Unidades en flota", "Fleet units", units.ToString()));
                metrics.Add(new("Personal y operadores", "Staff & drivers", staff.ToString()));
                metrics.Add(new("Facturas CFDI", "CFDI invoices", invoices.ToString()));
                break;
        }

        return metrics;
    }
}
