using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private static List<RoleMenuPermission> BuildRoleMenuPermissions()
    {
        var permissions = new List<RoleMenuPermission>();
        int id = 1;

        var allNodes = BuildCanonicalNavigationNodes();

        static bool IsLeaf(MenuNavigationNode node) =>
            !string.IsNullOrWhiteSpace(node.CanonicalScreenKey) || !string.IsNullOrWhiteSpace(node.RoutePath);

        void AddDomainRolePermissions(int roleId, string domain, bool allowDeleteOnLeaf = false)
        {
            foreach (var node in allNodes.Where(n => string.Equals(n.Domain, domain, StringComparison.OrdinalIgnoreCase)))
            {
                bool isLeaf = IsLeaf(node);
                permissions.Add(new RoleMenuPermission(
                    id++,
                    roleId,
                    node.Id,
                    canView: true,
                    canCreate: isLeaf,
                    canUpdate: isLeaf,
                    canDelete: isLeaf && allowDeleteOnLeaf,
                    canExport: isLeaf,
                    canExecute: isLeaf));
            }
        }

        // Role 1: SUPER_ADMIN (all nodes, all 6 flags true)
        foreach (var node in allNodes)
        {
            permissions.Add(new RoleMenuPermission(id++, 1, node.Id, canView: true, canCreate: true, canUpdate: true, canDelete: true, canExport: true, canExecute: true));
        }

        // Role 2: FLEET_MANAGER (all Fleet nodes, including extended tracking/dispatch screens)
        AddDomainRolePermissions(2, "Fleet");

        // Role 3: WORKSHOP_MANAGER (all Workshop nodes)
        AddDomainRolePermissions(3, "Workshop");

        // Role 4: BILLING_SPECIALIST (all Billing nodes)
        AddDomainRolePermissions(4, "Billing");

        // Role 5: FUEL_CONTROLLER (all Fuel nodes)
        AddDomainRolePermissions(5, "Fuel");

        // Role 6: PAYROLL_OFFICER (all Payroll nodes)
        AddDomainRolePermissions(6, "Payroll");

        // Role 7: TREASURY_ANALYST (all Treasury nodes)
        AddDomainRolePermissions(7, "Treasury");

        // Role 8: COMMERCIAL_EXECUTIVE (all Commercial nodes)
        AddDomainRolePermissions(8, "Commercial");

        // Role 9: EXECUTIVE_VIEWER (all nodes, View & Export only)
        foreach (var node in allNodes)
        {
            permissions.Add(new RoleMenuPermission(id++, 9, node.Id, canView: true, canCreate: false, canUpdate: false, canDelete: false, canExport: true, canExecute: false));
        }

        // Role 10: SECURITY_ADMIN (all Master nodes, full CRUD on leaves)
        AddDomainRolePermissions(10, "Master", allowDeleteOnLeaf: true);

        // Role 11: QA_EVALUATOR (all nodes, all permissions except Delete per Decision D8 — real DB-seeded matrix)
        foreach (var node in allNodes)
        {
            permissions.Add(new RoleMenuPermission(id++, 11, node.Id, canView: true, canCreate: true, canUpdate: true, canDelete: false, canExport: true, canExecute: true));
        }

        // Role 12: DIRECTOR_ALL (Executive Director - all nodes with View, Export and Executive Authorization)
        foreach (var node in allNodes)
        {
            permissions.Add(new RoleMenuPermission(id++, 12, node.Id, canView: true, canCreate: false, canUpdate: false, canDelete: false, canExport: true, canExecute: true));
        }

        // Role 13: OPERADOR (Dispatch and Traffic Operator - all Fleet nodes)
        AddDomainRolePermissions(13, "Fleet");

        // Role 14: FACTURACION (Billing and Tax Specialist - all Billing nodes)
        AddDomainRolePermissions(14, "Billing");

        // Role 15: TESORERIA (Treasury & Cash Flow Specialist - all Treasury nodes)
        AddDomainRolePermissions(15, "Treasury");

        // Role 16: CONTRALOR (Financial Controller & Audit - Billing, Treasury & Executive BI)
        foreach (var node in allNodes.Where(n =>
            string.Equals(n.Domain, "Billing", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(n.Domain, "Treasury", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(n.Domain, "Executive", StringComparison.OrdinalIgnoreCase)))
        {
            permissions.Add(new RoleMenuPermission(id++, 16, node.Id, canView: true, canCreate: false, canUpdate: true, canDelete: false, canExport: true, canExecute: true));
        }

        return permissions;
    }
}
