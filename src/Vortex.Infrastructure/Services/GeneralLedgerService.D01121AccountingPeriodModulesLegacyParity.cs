using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Identity;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    private static readonly Pbkdf2PasswordHasher D01121PasswordHasher = new();

    public async Task<Result<string>> BulkChangeAccountingPeriodModulesStatusLegacyAsync(
        int companyId,
        int periodId,
        bool closeAll,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var period = await _dbContext.AccountingPeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == periodId, ct);
        if (period is null)
            return Result<string>.Failure("Período contable no encontrado.", "NOT_FOUND");

        var modules = await _dbContext.AccountingPeriodModuleStatusRecords
            .Where(m => m.CompanyId == companyId && !m.IsDeleted
                && m.FiscalYear == period.FiscalYear && m.PeriodNumber == period.PeriodNumber)
            .ToListAsync(ct);

        if (modules.Count == 0)
            return Result<string>.Failure("No hay módulos configurados para el período especificado.", "NOT_FOUND");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        string targetStatus = closeAll ? "Cerrado" : "Abierto";
        string justification = closeAll
            ? "SE HA PULSADO CERRAR TODOS LOS MODULOS DESDE ADMINISTRACIÓN DE PERIODOS CONTABLES"
            : "SE HA PULSADO ABRIR TODOS LOS MODULOS DESDE ADMINISTRACIÓN DE PERÍODOS CONTABLES";
        string actionType = closeAll ? "CERRAR_TODOS" : "ABRIR_TODOS";
        var now = DateTime.UtcNow;

        foreach (var mod in modules)
        {
            mod.Status = targetStatus;
            mod.LastJustification = justification;
            mod.ModifiedByUser = actor;
            mod.ModifiedAtUtc = now;
            mod.UpdatedBy = actor;
            mod.UpdatedAtUtc = now;

            _dbContext.AccountingPeriodModuleAuditRecords.Add(new AccountingPeriodModuleAuditRecord
            {
                CompanyId = companyId,
                ModuleStatusId = mod.Id,
                FiscalYear = period.FiscalYear,
                PeriodNumber = period.PeriodNumber,
                ActionType = actionType,
                ModuleName = mod.ModuleName,
                Justification = justification,
                ActorUser = actor,
                CreatedBy = actor
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success(closeAll ? "Se cerraron los modulos." : "Se abrieron los módulos.");
    }

    public async Task<Result<IReadOnlyList<AccountingPeriodModuleStatusRowDto>>> ListAccountingPeriodModulesLegacyAsync(
        int companyId,
        int? fiscalYear,
        int? periodNumber,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AccountingPeriodModuleStatusRowDto>>.Failure("Empresa requerida.");

        var query = _dbContext.AccountingPeriodModuleStatusRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(m => m.FiscalYear == fiscalYear.Value);

        if (periodNumber.HasValue && periodNumber.Value > 0)
            query = query.Where(m => m.PeriodNumber == periodNumber.Value);

        var rows = await query
            .OrderByDescending(m => m.FiscalYear)
            .ThenBy(m => m.PeriodNumber)
            .ThenBy(m => m.ModuleName)
            .Select(m => new AccountingPeriodModuleStatusRowDto(
                m.Id,
                m.CompanyId,
                m.AccountingPeriodControlId,
                m.FiscalYear,
                m.PeriodNumber,
                m.ModuleName,
                m.Status,
                m.LastJustification,
                m.ModifiedByUser,
                m.ModifiedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingPeriodModuleStatusRowDto>>.Success(rows);
    }

    public async Task<Result<AccountingPeriodModuleStatusRowDto>> ToggleAccountingPeriodModuleStatusLegacyAsync(
        int companyId,
        ToggleAccountingPeriodModuleStatusRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingPeriodModuleStatusRowDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Justification))
            return Result<AccountingPeriodModuleStatusRowDto>.Failure("Es necesario agregar una justificación para realizar la modificación.");
        if (string.IsNullOrWhiteSpace(request.PasswordConfirmation))
            return Result<AccountingPeriodModuleStatusRowDto>.Failure("Es necesario validar la contraseña de su usuario para realizar la modificación.");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var matchingUser = await _dbContext.SystemUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.IsActive
                && (u.DefaultCompanyId == companyId || u.IsSuperAdmin)
                && u.Username.ToUpper() == actor.ToUpper(), ct);

        if (matchingUser is null || !D01121PasswordHasher.VerifyPassword(request.PasswordConfirmation, matchingUser.PasswordHash))
            return Result<AccountingPeriodModuleStatusRowDto>.Failure("Contraseña incorrecta, el módulo NO se modificará", "INVALID_CREDENTIALS");

        var module = await _dbContext.AccountingPeriodModuleStatusRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == request.ModulePeriodId && !m.IsDeleted, ct);
        if (module is null)
            return Result<AccountingPeriodModuleStatusRowDto>.Failure("Módulo de período contable no encontrado.", "NOT_FOUND");

        string cleanAction = request.Action.Trim().ToUpperInvariant();
        string nextStatus = cleanAction == "CERRAR" ? "Cerrado" : "Abierto";
        var now = DateTime.UtcNow;

        module.Status = nextStatus;
        module.LastJustification = request.Justification.Trim();
        module.ModifiedByUser = actor;
        module.ModifiedAtUtc = now;
        module.UpdatedBy = actor;
        module.UpdatedAtUtc = now;

        _dbContext.AccountingPeriodModuleAuditRecords.Add(new AccountingPeriodModuleAuditRecord
        {
            CompanyId = companyId,
            ModuleStatusId = module.Id,
            FiscalYear = module.FiscalYear,
            PeriodNumber = module.PeriodNumber,
            ActionType = cleanAction,
            ModuleName = module.ModuleName,
            Justification = request.Justification.Trim(),
            ActorUser = actor,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync(ct);

        return Result<AccountingPeriodModuleStatusRowDto>.Success(new AccountingPeriodModuleStatusRowDto(
            module.Id,
            module.CompanyId,
            module.AccountingPeriodControlId,
            module.FiscalYear,
            module.PeriodNumber,
            module.ModuleName,
            module.Status,
            module.LastJustification,
            module.ModifiedByUser,
            module.ModifiedAtUtc));
    }
}
