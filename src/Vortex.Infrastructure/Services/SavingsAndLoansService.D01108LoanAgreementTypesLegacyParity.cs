using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    public async Task<Result<IReadOnlyList<LoanAccountTypeOptionLegacyDto>>> ListLoanAccountTypeOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LoanAccountTypeOptionLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.AccountingAccountCatalogTypeItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && (x.CompanyId == 0 || x.CompanyId == companyId) && x.Status == "ACTIVO")
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new LoanAccountTypeOptionLegacyDto(x.Id, x.Code, x.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LoanAccountTypeOptionLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<LoanAuthorizerOptionLegacyDto>>> ListLoanAuthorizersLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LoanAuthorizerOptionLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId && e.Status == "ACTIVO")
            .OrderBy(e => e.FullName)
            .Select(e => new LoanAuthorizerOptionLegacyDto(e.Id, e.FullName, e.EmployeeNumber))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LoanAuthorizerOptionLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<LoanAgreementTypeLegacyDto>>> ListLoanAgreementTypesFullLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LoanAgreementTypeLegacyDto>>.Failure("Empresa requerida.");

        var baseTypes = await _dbContext.LoanAgreementTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive)
            .OrderBy(x => x.ConceptName)
            .ToListAsync(ct);

        var profiles = await _dbContext.LoanAgreementTypeLegacyProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId)
            .ToDictionaryAsync(p => p.LoanAgreementTypeId, ct);

        var result = baseTypes.Select(t =>
        {
            profiles.TryGetValue(t.Id, out var profile);
            return MapLoanAgreementTypeFullDto(t, profile, string.Empty);
        }).ToList();

        return Result<IReadOnlyList<LoanAgreementTypeLegacyDto>>.Success(result);
    }

    public async Task<Result<LoanAgreementTypeLegacyDto>> GetLoanAgreementTypeFullLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LoanAgreementTypeLegacyDto>.Failure("Empresa requerida.");

        var baseType = await _dbContext.LoanAgreementTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id && x.IsActive, ct);

        if (baseType is null)
            return Result<LoanAgreementTypeLegacyDto>.Failure("No se encontro el tipo de prestamo o convenio.", "NOT_FOUND");

        var profile = await _dbContext.LoanAgreementTypeLegacyProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.LoanAgreementTypeId == id, ct);

        return Result<LoanAgreementTypeLegacyDto>.Success(MapLoanAgreementTypeFullDto(baseType, profile, string.Empty));
    }

    public async Task<Result<LoanAgreementTypeLegacyDto>> SaveLoanAgreementTypeLegacyAsync(
        int companyId,
        SaveLoanAgreementTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LoanAgreementTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Concept))
            return Result<LoanAgreementTypeLegacyDto>.Failure("El campo Concepto es requerido.");
        if (request.CuentaContableOperador && request.IdTipoCuenta <= 0)
            return Result<LoanAgreementTypeLegacyDto>.Failure("Favor de capturar el tipo de concepto.");
        if (request.IdPersonaAutoriza <= 0)
            return Result<LoanAgreementTypeLegacyDto>.Failure("Favor de capturar la persona que autoriza.");
        if (request.GeneraPoliza && (string.IsNullOrWhiteSpace(request.AccountingExpenseAccountId) || request.AccountingExpenseAccountId.Trim() == "0"))
            return Result<LoanAgreementTypeLegacyDto>.Failure("Debe capturar una cuenta contable antes de guardar.");
        if (request.ParaTimbrado && string.IsNullOrWhiteSpace(request.ClaveReporteCfdi))
            return Result<LoanAgreementTypeLegacyDto>.Failure("Debe capturar la clave CFDI para timbrado.");

        var normalizedConcept = request.Concept.Trim();
        var normalizedCode = string.IsNullOrWhiteSpace(request.Code)
            ? BuildShortLoanCode(normalizedConcept)
            : request.Code.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var authorizer = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == request.IdPersonaAutoriza && e.Status == "ACTIVO", ct);

        var authorizerName = !string.IsNullOrWhiteSpace(authorizer?.FullName)
            ? authorizer.FullName
            : (request.PersonaAutoriza?.Trim() ?? string.Empty);

        var duplicateConcept = await _dbContext.LoanAgreementTypes
            .IgnoreQueryFilters()
            .AnyAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.IsActive
                && (t.ConceptName.ToUpper() == normalizedConcept.ToUpper() || t.Code.ToUpper() == normalizedCode)
                && (request.Id <= 0 || t.Id != request.Id), ct);

        if (duplicateConcept)
            return Result<LoanAgreementTypeLegacyDto>.Failure("El concepto o codigo de prestamo ya existe.", "CONFLICT");

        LoanAgreementType? baseType = null;
        if (request.Id > 0)
        {
            baseType = await _dbContext.LoanAgreementTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == request.Id, ct);

            if (baseType is null)
                return Result<LoanAgreementTypeLegacyDto>.Failure("No se encontro el tipo de prestamo o convenio.", "NOT_FOUND");
        }

        if (baseType is null)
        {
            baseType = new LoanAgreementType
            {
                CompanyId = companyId,
                Code = normalizedCode,
                ConceptName = normalizedConcept,
                Description = request.Description?.Trim(),
                AccountingExpenseAccountId = request.AccountingExpenseAccountId?.Trim(),
                IsFiscalDeductible = request.EsFiscal,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.LoanAgreementTypes.Add(baseType);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            baseType.Code = normalizedCode;
            baseType.ConceptName = normalizedConcept;
            baseType.Description = request.Description?.Trim();
            baseType.AccountingExpenseAccountId = request.AccountingExpenseAccountId?.Trim();
            baseType.IsFiscalDeductible = request.EsFiscal;
            baseType.IsActive = true;
            baseType.UpdatedAtUtc = now;
            baseType.UpdatedBy = actor;
        }

        var profile = await _dbContext.LoanAgreementTypeLegacyProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.LoanAgreementTypeId == baseType.Id, ct);

        if (profile is null)
        {
            profile = new LoanAgreementTypeLegacyProfile
            {
                CompanyId = companyId,
                LoanAgreementTypeId = baseType.Id,
                HasBreakdown = request.ConDesglose,
                AuthorizedEmployeeId = request.IdPersonaAutoriza,
                AuthorizedEmployeeName = authorizerName,
                GeneratePolicy = request.GeneraPoliza,
                DebtorAccountFlag = request.CuentaDeudor,
                ForTimbrado = request.ParaTimbrado,
                CfdiReportKey = request.ParaTimbrado ? request.ClaveReporteCfdi?.Trim() : null,
                OperatorAccountingAccountFlag = request.CuentaContableOperador,
                AccountTypeId = request.CuentaContableOperador ? request.IdTipoCuenta : 0,
                IsFiscal = request.EsFiscal,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.LoanAgreementTypeLegacyProfiles.Add(profile);
        }
        else
        {
            profile.HasBreakdown = request.ConDesglose;
            profile.AuthorizedEmployeeId = request.IdPersonaAutoriza;
            profile.AuthorizedEmployeeName = authorizerName;
            profile.GeneratePolicy = request.GeneraPoliza;
            profile.DebtorAccountFlag = request.CuentaDeudor;
            profile.ForTimbrado = request.ParaTimbrado;
            profile.CfdiReportKey = request.ParaTimbrado ? request.ClaveReporteCfdi?.Trim() : null;
            profile.OperatorAccountingAccountFlag = request.CuentaContableOperador;
            profile.AccountTypeId = request.CuentaContableOperador ? request.IdTipoCuenta : 0;
            profile.IsFiscal = request.EsFiscal;
            profile.Status = "ACTIVO";
            profile.UpdatedAtUtc = now;
            profile.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LoanAgreementTypeLegacyDto>.Success(
            MapLoanAgreementTypeFullDto(baseType, profile, "El Tipo de prestamo fue guardado."));
    }

    public async Task<Result<string>> DeleteLoanAgreementTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var baseType = await _dbContext.LoanAgreementTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == id, ct);

        if (baseType is null)
            return Result<string>.Failure("No se encontro el tipo de prestamo.", "NOT_FOUND");

        var usedInEmployeeLoans = await _dbContext.EmployeePersonalLoans
            .IgnoreQueryFilters()
            .AnyAsync(l => !l.IsDeleted && l.CompanyId == companyId && l.LoanAgreementTypeId == id, ct);

        var usedInOperatorLoans = await _dbContext.OperatorLoanAgreements
            .IgnoreQueryFilters()
            .AnyAsync(l => !l.IsDeleted && l.CompanyId == companyId && l.ConceptTypeId == id, ct);

        if (usedInEmployeeLoans || usedInOperatorLoans)
            return Result<string>.Failure("No se puede eliminar: existen prestamos o convenios activos asociados a este concepto.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        baseType.IsActive = false;
        baseType.IsDeleted = true;
        baseType.DeletedAtUtc = now;
        baseType.DeletedBy = actor;

        var profile = await _dbContext.LoanAgreementTypeLegacyProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.LoanAgreementTypeId == id, ct);
        if (profile is not null)
        {
            profile.Status = "ELIMINADO";
            profile.IsDeleted = true;
            profile.DeletedAtUtc = now;
            profile.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente.");
    }

    private static string BuildShortLoanCode(string concept)
    {
        var clean = new string(concept.Trim().ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        return clean.Length <= 20 ? clean : clean[..20];
    }

    private static LoanAgreementTypeLegacyDto MapLoanAgreementTypeFullDto(
        LoanAgreementType baseType,
        LoanAgreementTypeLegacyProfile? profile,
        string message) =>
        new(
            baseType.Id,
            baseType.CompanyId,
            baseType.Code,
            baseType.ConceptName,
            baseType.Description,
            baseType.AccountingExpenseAccountId,
            profile?.HasBreakdown ?? false,
            profile?.AuthorizedEmployeeId ?? 0,
            profile?.AuthorizedEmployeeName ?? string.Empty,
            profile?.GeneratePolicy ?? false,
            profile?.DebtorAccountFlag ?? false,
            profile?.ForTimbrado ?? false,
            profile?.CfdiReportKey,
            profile?.OperatorAccountingAccountFlag ?? false,
            profile?.AccountTypeId ?? 0,
            profile?.IsFiscal ?? baseType.IsFiscalDeductible,
            baseType.IsActive ? "ACTIVO" : "INACTIVO",
            message);
}
