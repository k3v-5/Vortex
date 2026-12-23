using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoUsersAsync(CancellationToken cancellationToken)
    {
        // 5. Seed Users (1 Admin for VorTest + 9 module specialists + 1 universal QA tester)
        if (!await _context.SystemUsers.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            var defaultPassword = _configuration?["Seed:DefaultPassword"];
            if (string.IsNullOrWhiteSpace(defaultPassword))
            {
                throw new InvalidOperationException("Configuration 'Seed:DefaultPassword' is required for database seeding.");
            }

            var users = BuildSystemUsers(defaultPassword);
            _context.SystemUsers.AddRange(users);
            await _context.SaveChangesAsync(cancellationToken);

            // User Company Access
            var companyAccesses = new List<UserCompanyAccess>
            {
                new UserCompanyAccess(1, 1, 3),  // admin -> VorTest
                new UserCompanyAccess(2, 2, 3),  // fleet -> VorTest
                new UserCompanyAccess(3, 3, 3),  // workshop -> VorTest
                new UserCompanyAccess(4, 4, 3),  // billing -> VorTest
                new UserCompanyAccess(5, 5, 3),  // fuel -> VorTest
                new UserCompanyAccess(6, 6, 3),  // payroll -> VorTest
                new UserCompanyAccess(7, 7, 3),  // treasury -> VorTest
                new UserCompanyAccess(8, 8, 3),  // commercial -> VorTest
                new UserCompanyAccess(9, 9, 3),  // bi -> VorTest
                new UserCompanyAccess(10, 10, 3), // master -> VorTest
                new UserCompanyAccess(11, 11, 1), // qa.tester -> Company 1
                new UserCompanyAccess(12, 11, 2), // qa.tester -> Company 2
                new UserCompanyAccess(13, 11, 3)  // qa.tester -> VorTest (Company 3)
            };
            _context.UserCompanyAccesses.AddRange(companyAccesses);

            // Role Assignments
            var roleAssignments = new List<UserRoleAssignment>
            {
                new UserRoleAssignment(1, 1, 1, 3),    // admin -> SUPER_ADMIN
                new UserRoleAssignment(2, 2, 2, 3),    // fleet -> FLEET_MANAGER
                new UserRoleAssignment(3, 3, 3, 3),    // workshop -> WORKSHOP_MANAGER
                new UserRoleAssignment(4, 4, 4, 3),    // billing -> BILLING_SPECIALIST
                new UserRoleAssignment(5, 5, 5, 3),    // fuel -> FUEL_CONTROLLER
                new UserRoleAssignment(6, 6, 6, 3),    // payroll -> PAYROLL_OFFICER
                new UserRoleAssignment(7, 7, 7, 3),    // treasury -> TREASURY_ANALYST
                new UserRoleAssignment(8, 8, 8, 3),    // commercial -> COMMERCIAL_EXECUTIVE
                new UserRoleAssignment(9, 9, 9, 3),    // bi -> EXECUTIVE_VIEWER
                new UserRoleAssignment(10, 10, 10, 3), // master -> SECURITY_ADMIN
                new UserRoleAssignment(11, 11, 11, null) // qa.tester -> QA_EVALUATOR (global across all companies per D8)
            };
            _context.UserRoleAssignments.AddRange(roleAssignments);

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Usuarios corporativos iniciales, accesos y asignaciones de roles sembrados con éxito.");
        }
        else
        {
            var existingUsers = await _context.SystemUsers.IgnoreQueryFilters().ToListAsync(cancellationToken);
            bool updated = false;
            var legacyUsernames = new Dictionary<string, (string Username, string Email)>(StringComparer.OrdinalIgnoreCase)
            {
                ["admin.vortest"] = ("admin", "admin@vortex.local"),
                ["fleet.vortest"] = ("trafico", "trafico@vortex.local"),
                ["workshop.vortest"] = ("taller", "taller@vortex.local"),
                ["billing.vortest"] = ("facturacion", "facturacion@vortex.local"),
                ["fuel.vortest"] = ("combustible", "combustible@vortex.local"),
                ["payroll.vortest"] = ("nomina", "nomina@vortex.local"),
                ["treasury.vortest"] = ("tesoreria", "tesoreria@vortex.local"),
                ["commercial.vortest"] = ("comercial", "comercial@vortex.local"),
                ["bi.vortest"] = ("bi", "bi@vortex.local"),
                ["master.vortest"] = ("seguridad", "seguridad@vortex.local")
            };
            foreach (var user in existingUsers)
            {
                if (legacyUsernames.TryGetValue(user.Username, out var canonical))
                {
                    user.Username = canonical.Username;
                    user.Email = canonical.Email;
                    updated = true;
                }
                if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase) &&
                    user.FullName.Contains("Vortex Transportes", StringComparison.OrdinalIgnoreCase))
                {
                    user.FullName = "Administrador General Corporativo";
                    updated = true;
                }
                if (string.IsNullOrEmpty(user.PasswordHash) || !user.PasswordHash.Contains(':'))
                {
                    var defaultPassword = _configuration?["Seed:DefaultPassword"];
                    if (string.IsNullOrWhiteSpace(defaultPassword))
                    {
                        throw new InvalidOperationException("Configuration 'Seed:DefaultPassword' is required for database seeding.");
                    }
                    user.PasswordHash = HashPassword(defaultPassword);
                    updated = true;
                }
                if (user.Username == "qa.tester" && user.IsSuperAdmin)
                {
                    user.IsSuperAdmin = false;
                    updated = true;
                }
            }

            var qaRoleAssignment = await _context.UserRoleAssignments
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(ura => ura.UserId == 11, cancellationToken);
            if (qaRoleAssignment != null && qaRoleAssignment.RoleId != 11)
            {
                qaRoleAssignment.RoleId = 11;
                qaRoleAssignment.CompanyId = null;
                updated = true;
            }

            var qaAccesses = await _context.UserCompanyAccesses
                .IgnoreQueryFilters()
                .Where(uca => uca.UserId == 11)
                .ToListAsync(cancellationToken);
            var existingCompIds = qaAccesses.Select(a => a.CompanyId).ToHashSet();
            int nextAccessId = (await _context.UserCompanyAccesses.IgnoreQueryFilters().MaxAsync(a => (int?)a.Id, cancellationToken) ?? 0) + 1;
            foreach (var compId in new[] { 1, 2, 3 })
            {
                if (!existingCompIds.Contains(compId))
                {
                    _context.UserCompanyAccesses.Add(new UserCompanyAccess(nextAccessId++, 11, compId));
                    updated = true;
                }
            }

            if (updated)
            {
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Usuarios existentes actualizados con PBKDF2 y qa.tester alineado a Decisión D8.");
            }
        }

        // 6. Seed User Permission Overrides (Decision D8: Deny Delete for qa.tester)
        if (!await _context.UserPermissionOverrides.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            var overrides = new List<UserPermissionOverride>
            {
                new UserPermissionOverride(1, 11, null, null, Permissions.Delete, isGranted: false)
            };
            _context.UserPermissionOverrides.AddRange(overrides);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Sobrescrituras de permisos de usuario sembradas con éxito (Deny Delete para qa.tester).");
        }

    }

    private async Task ResyncMasterSequencesAsync(CancellationToken cancellationToken = default)
    {
        if (_context.Database.IsRelational() && _context.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true)
        {
            try
            {
                const string resyncSql = @"
DO $$
DECLARE
    rec RECORD;
    seq_name text;
    max_val bigint;
BEGIN
    FOR rec IN
        SELECT n.nspname AS schema_name,
               c.relname AS table_name,
               a.attname AS column_name
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        JOIN pg_attribute a ON a.attrelid = c.oid
        WHERE c.relkind IN ('r', 'p')
          AND n.nspname NOT IN ('pg_catalog', 'information_schema')
          AND n.nspname NOT LIKE 'pg_%'
          AND a.attnum > 0
          AND NOT a.attisdropped
          AND a.atttypid IN ('int2'::regtype, 'int4'::regtype, 'int8'::regtype)
    LOOP
        seq_name := pg_get_serial_sequence(quote_ident(rec.schema_name) || '.' || quote_ident(rec.table_name), rec.column_name);
        IF seq_name IS NOT NULL THEN
            BEGIN
                EXECUTE format('SELECT MAX(%I)::bigint FROM %I.%I', rec.column_name, rec.schema_name, rec.table_name) INTO max_val;
                IF max_val IS NULL OR max_val < 1 THEN
                    PERFORM setval(seq_name::regclass, 1, false);
                ELSE
                    PERFORM setval(seq_name::regclass, max_val, true);
                END IF;
            EXCEPTION WHEN OTHERS THEN
                RAISE NOTICE 'No se pudo resincronizar la secuencia de %.%: %', rec.schema_name, rec.table_name, SQLERRM;
            END;
        END IF;
    END LOOP;
END $$;";
                await _context.Database.ExecuteSqlRawAsync(resyncSql, cancellationToken);
                _logger.LogInformation("Secuencias de PostgreSQL para todos los esquemas activos resincronizadas con éxito.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Advertencia al resincronizar secuencias de PostgreSQL.");
            }
        }
    }
    private static List<SystemUser> BuildSystemUsers(string defaultPassword)
    {
        return new List<SystemUser>
        {
            new SystemUser(1, "admin", "admin@vortex.local", "Administrador General Corporativo", HashPassword(defaultPassword), 3, isSuperAdmin: true),
            new SystemUser(2, "trafico", "trafico@vortex.local", "Operador de Tráfico y Flota", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(3, "taller", "taller@vortex.local", "Jefe de Taller Mecánico", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(4, "facturacion", "facturacion@vortex.local", "Especialista Fiscal CFDI", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(5, "combustible", "combustible@vortex.local", "Despachador de Combustible", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(6, "nomina", "nomina@vortex.local", "Liquidador de Choferes", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(7, "tesoreria", "tesoreria@vortex.local", "Analista de Tesorería y Bancos", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(8, "comercial", "comercial@vortex.local", "Ejecutivo de Cuentas y Tarifas", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(9, "bi", "bi@vortex.local", "Director de Operaciones", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(10, "seguridad", "seguridad@vortex.local", "Administrador de Seguridad", HashPassword(defaultPassword), 3, isSuperAdmin: false),
            new SystemUser(11, "qa.tester", "qa.tester@vortex.local", "Evaluador de Calidad Universal", HashPassword(defaultPassword), 1, isSuperAdmin: false)
        };
    }
}
