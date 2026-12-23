using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    internal static List<MenuNavigationNode> BuildCanonicalNavigationNodes()
    {
        var nodes = new List<MenuNavigationNode>
        {
            // Module 1: Fleet Operations
            new MenuNavigationNode(100, "MOD_FLEET", null, "Fleet Operations", "Operaciones de Flota", "Truck", null, null, 10, "Fleet"),
            new MenuNavigationNode(110, "SUB_FLEET_DISPATCH", 100, "Active Dispatch & Trips", "Despacho Activo & Viajes", "Navigation", null, null, 11, "Fleet"),
            new MenuNavigationNode(111, "ITM_FLEET_ASSIGNMENT_ORDERS", 110, "Assignment Orders", "Órdenes de Asignación", "FileText", "Fleet.AssignmentOrderBrowser", "/fleet/assignment-orders", 12, "Fleet", "FLEET_DISPATCH_VIEW"),
            new MenuNavigationNode(112, "ITM_FLEET_CONTROL_TOWER", 110, "Traffic Control Tower", "Torre de Control de Tráfico", "Compass", "Fleet.TripLogisticsBrowser", "/fleet/trip-logistics", 13, "Fleet", "FLEET_DISPATCH_VIEW"),
            new MenuNavigationNode(113, "ITM_FLEET_TELEMETRY", 110, "GPS Telemetry & Geofencing", "Telemetría GPS & Geocercas", "MapPin", "Fleet.VehicleTelemetryBrowser", "/fleet/telemetry", 14, "Fleet", "FLEET_DISPATCH_VIEW"),
            new MenuNavigationNode(120, "SUB_FLEET_EQUIPMENT", 100, "Equipment & Fleet Master", "Maestro de Equipos & Flota", "Layers", null, null, 15, "Fleet"),
            new MenuNavigationNode(121, "ITM_FLEET_UNITS", 120, "Tractors & Power Units", "Tractocamiones & Unidades", "Truck", "Fleet.UnitBrowser", "/fleet/units", 16, "Fleet", "FLEET_MASTER_VIEW"),
            new MenuNavigationNode(122, "ITM_FLEET_TRAILERS", 120, "Trailers & Semi-trailers", "Remolques & Cajas", "Box", "Fleet.TrailerBrowser", "/fleet/trailers", 17, "Fleet", "FLEET_MASTER_VIEW"),
            new MenuNavigationNode(123, "ITM_FLEET_ROUTES", 120, "Operating Routes & Tolls", "Rutas Operativas & Casetas", "Milestone", "Fleet.RouteBrowser", "/fleet/routes", 18, "Fleet", "FLEET_MASTER_VIEW"),

            // Module 2: Workshop & Maintenance
            new MenuNavigationNode(200, "MOD_WORKSHOP", null, "Workshop & Maintenance", "Taller & Mantenimiento", "Wrench", null, null, 20, "Workshop"),
            new MenuNavigationNode(210, "SUB_WORKSHOP_ORDERS", 200, "Maintenance Work Orders", "Órdenes de Trabajo", "ClipboardCheck", null, null, 21, "Workshop"),
            new MenuNavigationNode(211, "ITM_WORKSHOP_WORK_ORDERS", 210, "Preventive & Corrective WO", "Órdenes Preventivas y Correctivas", "Wrench", "Workshop.WorkOrderBrowser", "/workshop/work-orders", 22, "Workshop", "WORKSHOP_WO_VIEW"),
            new MenuNavigationNode(220, "SUB_WORKSHOP_INVENTORY", 200, "Spare Parts & Warehouses", "Refacciones & Almacenes", "Package", null, null, 23, "Workshop"),
            new MenuNavigationNode(221, "ITM_WORKSHOP_PURCHASE_ORDERS", 220, "Parts Purchase Orders", "Órdenes de Compra de Refacciones", "ShoppingCart", "Workshop.PurchaseOrderBrowser", "/workshop/purchase-orders", 24, "Workshop", "WORKSHOP_INV_VIEW"),
            new MenuNavigationNode(222, "ITM_WORKSHOP_TIRES", 220, "Tire Lifecycle & Retread", "Ciclo de Vida de Llantas", "Disc", "Workshop.TireAssetBrowser", "/workshop/tires", 25, "Workshop", "WORKSHOP_INV_VIEW"),

            // Module 3: Billing & SAT Tax Compliance
            new MenuNavigationNode(300, "MOD_BILLING", null, "Billing & SAT Compliance", "Facturación & SAT CFDI 4.0", "FileCheck", null, null, 30, "Billing"),
            new MenuNavigationNode(310, "SUB_BILLING_CFDI", 300, "CFDI Invoicing & Stamping", "Emisión CFDI & Timbrado", "Receipt", null, null, 31, "Billing"),
            new MenuNavigationNode(311, "ITM_BILLING_INVOICES", 310, "Freight Invoices & Carta Porte", "Facturas de Flete & Carta Porte 3.1", "FileText", "Billing.CfdiInvoiceBrowser", "/billing/invoices", 32, "Billing", "BILLING_VIEW"),
            new MenuNavigationNode(312, "ITM_BILLING_REP", 310, "Payment Complements REP 2.0", "Complementos de Pago REP 2.0", "CreditCard", "Billing.PaymentComplementBrowser", "/billing/payment-complements", 33, "Billing", "BILLING_VIEW"),
            new MenuNavigationNode(313, "ITM_BILLING_CREDIT_NOTES", 310, "Credit Notes & Adjustments", "Notas de Crédito & Ajustes", "FileMinus", "Billing.CreditNoteBrowser", "/billing/credit-notes", 34, "Billing", "BILLING_VIEW"),

            // Module 4: Fuel & Dispensaries
            new MenuNavigationNode(400, "MOD_FUEL", null, "Fuel & Dispensaries", "Combustible & Patios", "Fuel", null, null, 40, "Fuel"),
            new MenuNavigationNode(410, "SUB_FUEL_STORAGE", 400, "Diesel Storage & Dispatch", "Almacenamiento & Despacho Diésel", "Database", null, null, 41, "Fuel"),
            new MenuNavigationNode(411, "ITM_FUEL_TANKS", 410, "Yard Storage Tanks", "Tanques de Almacenamiento en Patio", "Server", "Fuel.BulkStorageTankBrowser", "/fuel/tanks", 42, "Fuel", "FUEL_VIEW"),
            new MenuNavigationNode(412, "ITM_FUEL_DISPATCH", 410, "Diesel Dispatch & Dispensaries", "Despacho & Dispensarios", "Activity", "Fuel.FuelDispatchBrowser", "/fuel/dispatch", 43, "Fuel", "FUEL_VIEW"),

            // Module 5: Payroll & Human Capital
            new MenuNavigationNode(500, "MOD_PAYROLL", null, "Payroll & Human Capital", "Nómina & Capital Humano", "Users", null, null, 50, "Payroll"),
            new MenuNavigationNode(510, "SUB_PAYROLL_SETTLEMENTS", 500, "Operator Trip Settlements", "Liquidación de Choferes", "DollarSign", null, null, 51, "Payroll"),
            new MenuNavigationNode(511, "ITM_PAYROLL_SETTLEMENTS", 510, "Trip Settlements & Commissions", "Liquidaciones & Comisiones", "FileSpreadsheet", "Payroll.TripSettlementBrowser", "/payroll/settlements", 52, "Payroll", "PAYROLL_SETTLE_VIEW"),
            new MenuNavigationNode(512, "ITM_PAYROLL_LOANS", 510, "Employee Loans & Advances", "Préstamos & Anticipos", "Coins", "Payroll.EmployeePersonalLoanBrowser", "/payroll/loans", 53, "Payroll", "PAYROLL_SETTLE_VIEW"),
            new MenuNavigationNode(520, "SUB_PAYROLL_WORKFORCE", 500, "Workforce & Social Security", "Personal & Seguro Social", "UserCheck", null, null, 54, "Payroll"),
            new MenuNavigationNode(521, "ITM_PAYROLL_EMPLOYEES", 520, "Employee Records & Drivers", "Padrón de Empleados & Choferes", "Users", "Payroll.EmployeeBrowser", "/payroll/employees", 55, "Payroll", "PAYROLL_HR_VIEW"),

            // Module 6: Treasury & Banking
            new MenuNavigationNode(600, "MOD_TREASURY", null, "Treasury & Banking", "Tesorería & Bancos", "Landmark", null, null, 60, "Treasury"),
            new MenuNavigationNode(610, "SUB_TREASURY_ACCOUNTS", 600, "Bank Accounts & Cash Flow", "Cuentas Bancarias & Flujo", "Wallet", null, null, 61, "Treasury"),
            new MenuNavigationNode(611, "ITM_TREASURY_ACCOUNTS", 610, "Bank Accounts & Movements", "Cuentas Bancarias & Movimientos", "Building2", "Treasury.BankAccountBrowser", "/treasury/accounts", 62, "Treasury", "TREASURY_VIEW"),
            new MenuNavigationNode(612, "ITM_TREASURY_RECONCILIATION", 610, "Bank Reconciliation", "Conciliación Bancaria", "CheckCircle2", "Treasury.BankReconciliationBrowser", "/treasury/reconciliation", 63, "Treasury", "TREASURY_VIEW"),
            new MenuNavigationNode(613, "ITM_TREASURY_PETTY_CASH", 610, "Petty Cash & Route Expenses", "Caja Chica & Gastos de Ruta", "Receipt", "Treasury.PettyCashFundBrowser", "/treasury/petty-cash", 64, "Treasury", "TREASURY_VIEW"),

            // Module 7: Commercial & CRM
            new MenuNavigationNode(700, "MOD_COMMERCIAL", null, "Commercial & CRM", "Comercial & Clientes", "Briefcase", null, null, 70, "Commercial"),
            new MenuNavigationNode(710, "SUB_COMMERCIAL_AGREEMENTS", 700, "Pricing Agreements & Tariffs", "Convenios Tarifarios & Acuerdos", "FileSignature", null, null, 71, "Commercial"),
            new MenuNavigationNode(711, "ITM_COMMERCIAL_CUSTOMERS", 710, "Customers & Credit Terms", "Cartera de Clientes & Límites", "Building", "Commercial.CustomerBrowser", "/commercial/customers", 72, "Commercial", "COMMERCIAL_VIEW"),
            new MenuNavigationNode(712, "ITM_COMMERCIAL_AGREEMENTS", 710, "Freight Pricing Agreements", "Convenios Tarifarios de Flete", "Scale", "Commercial.CommercialAgreementBrowser", "/commercial/agreements", 73, "Commercial", "COMMERCIAL_VIEW"),

            // Module 8: Executive BI & Analytics
            new MenuNavigationNode(800, "MOD_EXECUTIVE", null, "Executive BI & Analytics", "Dirección & Analítica", "BarChart3", null, null, 80, "Executive"),
            new MenuNavigationNode(810, "SUB_EXECUTIVE_KPIS", 800, "Strategic Operational KPIs", "Indicadores Estratégicos", "TrendingUp", null, null, 81, "Executive"),
            new MenuNavigationNode(811, "ITM_EXECUTIVE_DASHBOARD", 810, "Enterprise KPI Dashboard", "Tablero Integral de Control", "LayoutDashboard", "Executive.ExecutiveBiDashboard", "/executive/bi-dashboard", 82, "Executive", "EXECUTIVE_VIEW"),

            // Module 9: Master & System Administration
            new MenuNavigationNode(900, "MOD_MASTER", null, "Master & Administration", "Configuración & Seguridad", "Settings", null, null, 90, "Master"),
            new MenuNavigationNode(910, "SUB_MASTER_SYSTEM", 900, "Companies & Multi-Tenancy", "Empresas & Configuración", "Building2", null, null, 91, "Master"),
            new MenuNavigationNode(911, "ITM_MASTER_COMPANIES", 910, "Companies & Legal Entities", "Empresas & Razones Sociales", "Building", "Master.CompanyBrowser", "/master/companies", 92, "Master", "MASTER_ADMIN_VIEW"),
            new MenuNavigationNode(912, "ITM_MASTER_TENANT_RULES", 910, "Active Tenant Business Rules", "Reglas de Negocio del Tenant", "ShieldCheck", "Master.TenantBusinessRuleBrowser", "/master/tenant-rules", 93, "Master", "MASTER_ADMIN_VIEW"),
            new MenuNavigationNode(920, "SUB_MASTER_SECURITY", 900, "Users & Dynamic Menu Permissions", "Usuarios & Permisos de Acceso", "KeyRound", null, null, 94, "Master"),
            new MenuNavigationNode(921, "ITM_MASTER_USERS", 920, "Users & Role Assignments", "Usuarios & Asignación de Roles", "UserCog", "Master.UserBrowser", "/master/users", 95, "Master", "MASTER_ADMIN_VIEW")
        };

        var coreScreenKeys = nodes
            .Where(n => !string.IsNullOrWhiteSpace(n.CanonicalScreenKey))
            .Select(n => n.CanonicalScreenKey!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var validSubmoduleIds = nodes
            .Where(n => n.ParentId.HasValue && string.IsNullOrWhiteSpace(n.CanonicalScreenKey))
            .Select(n => n.Id)
            .ToHashSet();

        var extendedManifests = ScreenControlSeedCatalog.BuildAllActiveManifests()
            .Where(m => !coreScreenKeys.Contains(m.ScreenKey))
            .OrderBy(m => m.MenuNodeId ?? int.MaxValue)
            .ThenBy(m => m.ScreenKey, StringComparer.OrdinalIgnoreCase)
            .ToList();

        int nextId = 1001;
        int displayOrder = 1000;
        foreach (var manifest in extendedManifests)
        {
            string domain = ResolveCanonicalDomain(manifest.ScreenKey);
            int parentId = manifest.MenuNodeId.HasValue ? (manifest.MenuNodeId.Value / 10) * 10 : 110;
            if (!validSubmoduleIds.Contains(parentId))
            {
                parentId = ResolveDefaultSubmoduleId(domain);
            }

            string code = $"SCR_{manifest.ScreenKey.Replace('.', '_').ToUpperInvariant()}";
            nodes.Add(new MenuNavigationNode(
                id: nextId++,
                code: code,
                parentId: parentId,
                titleEn: manifest.TitleEn,
                titleEs: manifest.TitleEs,
                icon: ResolveDomainIcon(domain),
                canonicalScreenKey: manifest.ScreenKey,
                routePath: manifest.RoutePath,
                displayOrder: displayOrder++,
                domain: domain,
                requiredPermission: manifest.RequiredPermission));
        }

        return nodes;
    }

    internal static Dictionary<string, int> BuildCanonicalScreenNodeIdMap() =>
        BuildCanonicalNavigationNodes()
            .Where(n => !string.IsNullOrWhiteSpace(n.CanonicalScreenKey))
            .GroupBy(n => n.CanonicalScreenKey!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

    private static string ResolveCanonicalDomain(string screenKey)
    {
        int dotIdx = screenKey.IndexOf('.');
        return dotIdx > 0 ? screenKey[..dotIdx] : "Master";
    }

    private static int ResolveDefaultSubmoduleId(string domain) => domain switch
    {
        "Fleet" => 110,
        "Workshop" => 210,
        "Billing" => 310,
        "Fuel" => 410,
        "Payroll" => 510,
        "Treasury" => 610,
        "Commercial" => 710,
        "Executive" => 810,
        _ => 910
    };

    private static string ResolveDomainIcon(string domain) => domain switch
    {
        "Fleet" => "Truck",
        "Workshop" => "Wrench",
        "Billing" => "FileText",
        "Fuel" => "Fuel",
        "Payroll" => "Users",
        "Treasury" => "Wallet",
        "Commercial" => "Briefcase",
        "Executive" => "BarChart3",
        _ => "Settings"
    };

    public async Task SeedDynamicNavigationAndRbacAsync(CancellationToken cancellationToken = default)
    {
        // 1. Seed Dynamic Navigation Menu Nodes (48 core hierarchy nodes + 175 extended screens = 223 nodes / 201 leaves)
        var canonicalNodes = BuildCanonicalNavigationNodes();
        var existingNodes = await _context.MenuNavigationNodes.IgnoreQueryFilters().ToListAsync(cancellationToken);
        if (existingNodes.Count == 0)
        {
            _context.MenuNavigationNodes.AddRange(canonicalNodes);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Nodos del menú dinámico sembrados con éxito ({Count} nodos / 201 pantallas canónicas).", canonicalNodes.Count);
        }
        else
        {
            var existingCodes = existingNodes.Select(n => n.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var existingScreenKeys = existingNodes
                .Where(n => !string.IsNullOrWhiteSpace(n.CanonicalScreenKey))
                .Select(n => n.CanonicalScreenKey!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var usedIds = existingNodes.Select(n => n.Id).ToHashSet();
            int nextNodeId = (existingNodes.Max(n => (int?)n.Id) ?? 0) + 1;
            bool addedNode = false;

            foreach (var node in canonicalNodes)
            {
                bool hasScreen = !string.IsNullOrWhiteSpace(node.CanonicalScreenKey) && existingScreenKeys.Contains(node.CanonicalScreenKey);
                if (existingCodes.Contains(node.Code) || hasScreen)
                {
                    continue;
                }

                int assignedId = !usedIds.Contains(node.Id) ? node.Id : nextNodeId++;
                usedIds.Add(assignedId);
                _context.MenuNavigationNodes.Add(new MenuNavigationNode(
                    assignedId,
                    node.Code,
                    node.ParentId,
                    node.TitleEn,
                    node.TitleEs,
                    node.Icon,
                    node.CanonicalScreenKey,
                    node.RoutePath,
                    node.DisplayOrder,
                    node.Domain,
                    node.RequiredPermission,
                    node.IsActive));
                addedNode = true;
            }

            if (addedNode)
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Nodos del menú dinámico sincronizados con las 201 pantallas canónicas.");
            }
        }

        // 3. Seed Security Roles (Canonical 16 Enterprise Roles)
        var canonicalRoles = new List<SecurityRole>
        {
            new SecurityRole(1, "SUPER_ADMIN", "Super Administrator", "Super Administrador", "Acceso irrestricto a todas las empresas y módulos"),
            new SecurityRole(2, "FLEET_MANAGER", "Fleet & Dispatch Manager", "Gerente de Flota & Despacho", "Acceso exclusivo al dominio de Operaciones de Flota"),
            new SecurityRole(3, "WORKSHOP_MANAGER", "Workshop & Maintenance Manager", "Gerente de Taller & Mantenimiento", "Acceso exclusivo al dominio de Taller"),
            new SecurityRole(4, "BILLING_SPECIALIST", "Billing & SAT Specialist", "Especialista de Facturación CFDI", "Acceso exclusivo al dominio de Facturación"),
            new SecurityRole(5, "FUEL_CONTROLLER", "Fuel & Dispensary Controller", "Contralor de Combustible", "Acceso exclusivo al dominio de Combustible"),
            new SecurityRole(6, "PAYROLL_OFFICER", "Payroll & HR Officer", "Oficial de Nómina & RH", "Acceso exclusivo al dominio de Nómina"),
            new SecurityRole(7, "TREASURY_ANALYST", "Treasury & Banking Analyst", "Analista de Tesorería", "Acceso exclusivo al dominio de Tesorería"),
            new SecurityRole(8, "COMMERCIAL_EXECUTIVE", "Commercial & Sales Executive", "Ejecutivo Comercial", "Acceso exclusivo al dominio Comercial"),
            new SecurityRole(9, "EXECUTIVE_VIEWER", "Executive BI Viewer", "Director Ejecutivo / Analítica", "Acceso a tableros ejecutivos y KPIs"),
            new SecurityRole(10, "SECURITY_ADMIN", "Security & System Admin", "Administrador del Sistema", "Gestión de empresas, reglas y usuarios"),
            new SecurityRole(11, "QA_EVALUATOR", "Global QA Evaluator", "Evaluador Universal de Calidad", "Rol para pruebas operativas multi-empresa"),
            new SecurityRole(12, "DIRECTOR_ALL", "Executive Director", "Director General - Acceso Ejecutivo", "Supervisión ejecutiva, aprobación y consulta en todas las áreas"),
            new SecurityRole(13, "OPERADOR", "Operations & Dispatch Specialist", "Operador de Tráfico y Flota", "Acceso operativo al despacho y monitoreo de viajes"),
            new SecurityRole(14, "FACTURACION", "Billing & Invoicing Specialist", "Especialista de Facturación", "Acceso operativo a facturas de flete, cartas porte y complementos"),
            new SecurityRole(15, "TESORERIA", "Treasury Analyst", "Analista de Tesorería y Bancos", "Acceso a cuentas bancarias, conciliaciones y caja chica"),
            new SecurityRole(16, "CONTRALOR", "Comptroller & Auditor", "Contralor y Auditor Interno", "Acceso de supervisión fiscal, financiera y contable")
        };

        var existingRoles = await _context.SecurityRoles.IgnoreQueryFilters().ToListAsync(cancellationToken);
        if (existingRoles.Count == 0)
        {
            _context.SecurityRoles.AddRange(canonicalRoles);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Roles de seguridad sembrados con éxito (16 roles canónicos).");
        }
        else
        {
            var existingCodes = existingRoles.Select(r => r.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var nextRoleId = (existingRoles.Max(r => (int?)r.Id) ?? 0) + 1;
            bool addedRole = false;
            foreach (var r in canonicalRoles)
            {
                if (!existingCodes.Contains(r.Code))
                {
                    _context.SecurityRoles.Add(new SecurityRole(nextRoleId++, r.Code, r.NameEn, r.NameEs, r.Description, r.IsActive));
                    addedRole = true;
                }
            }
            if (addedRole)
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Roles canónicos adicionales sincronizados con éxito.");
            }
        }

        // 4. Seed Role Menu Permissions (16 roles x nodes matrix with 6 flags)
        var canonicalPerms = BuildRoleMenuPermissions();
        var existingPerms = await _context.RoleMenuPermissions.IgnoreQueryFilters().ToListAsync(cancellationToken);
        if (existingPerms.Count == 0)
        {
            _context.RoleMenuPermissions.AddRange(canonicalPerms);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Permisos de menú por rol sembrados con éxito ({Count} permisos con matriz de 6 acciones).", canonicalPerms.Count);
        }
        else
        {
            var existingKeys = existingPerms.Select(p => (p.RoleId, p.MenuNodeId, p.CompanyId)).ToHashSet();
            var nextPermId = (existingPerms.Max(p => (int?)p.Id) ?? 0) + 1;
            bool addedPerm = false;
            foreach (var p in canonicalPerms)
            {
                if (!existingKeys.Contains((p.RoleId, p.MenuNodeId, p.CompanyId)))
                {
                    _context.RoleMenuPermissions.Add(new RoleMenuPermission(
                        nextPermId++, p.RoleId, p.MenuNodeId, p.CanView, p.CanCreate, p.CanUpdate, p.CanDelete, p.CanExport, p.CanExecute, p.CompanyId
                    ));
                    addedPerm = true;
                }
            }
            if (addedPerm)
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Permisos canónicos de roles adicionales sincronizados con éxito.");
            }
        }

        // 7. Seed ApiRoutePermissionMaps (All MapGroup routes)
        var canonicalRouteMaps = BuildApiRoutePermissionMaps();
        var persistedRouteMaps = await _context.ApiRoutePermissionMaps.IgnoreQueryFilters().ToListAsync(cancellationToken);
        if (persistedRouteMaps.Count == 0)
        {
            _context.ApiRoutePermissionMaps.AddRange(canonicalRouteMaps);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Mapeo de rutas de API a nodos de navegación sembrado con éxito ({Count} rutas).", canonicalRouteMaps.Count);
        }
        else
        {
            var routeMapUpdated = false;
            var retiredRoute = persistedRouteMaps.FirstOrDefault(m =>
                m.RoutePrefix.Equals("/api/v1/monolith-completion", StringComparison.OrdinalIgnoreCase));
            if (retiredRoute is not null)
            {
                retiredRoute.RoutePrefix = "/api/v1/operations-compliance";
                retiredRoute.UpdatedAtUtc = DateTime.UtcNow;
                retiredRoute.UpdatedBy = "DATA_SEEDER";
                routeMapUpdated = true;
            }

            var existingByPrefix = persistedRouteMaps
                .GroupBy(m => m.RoutePrefix, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
            var nextRouteMapId = (persistedRouteMaps.Max(m => (int?)m.Id) ?? 0) + 1;
            foreach (var canonical in canonicalRouteMaps)
            {
                if (existingByPrefix.TryGetValue(canonical.RoutePrefix, out var existingMap))
                {
                    if (existingMap.MenuNodeId != canonical.MenuNodeId)
                    {
                        existingMap.MenuNodeId = canonical.MenuNodeId;
                        existingMap.UpdatedAtUtc = DateTime.UtcNow;
                        existingMap.UpdatedBy = "DATA_SEEDER";
                        routeMapUpdated = true;
                    }
                    continue;
                }

                _context.ApiRoutePermissionMaps.Add(new ApiRoutePermissionMap(
                    nextRouteMapId++,
                    canonical.RoutePrefix,
                    canonical.MenuNodeId,
                    canonical.HttpMethod,
                    canonical.RequiredPermission,
                    canonical.IsActive));
                routeMapUpdated = true;
            }

            if (routeMapUpdated)
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Mapeo de rutas de API sincronizado con el catálogo canónico.");
            }
        }

        await ResyncMasterSequencesAsync(cancellationToken);
    }
}
