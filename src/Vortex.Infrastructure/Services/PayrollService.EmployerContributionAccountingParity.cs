using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Payroll;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    private const string BlankEmployerAccountCode = "000-00-000";

    public async Task<Result<IReadOnlyList<EmployerObligationCatalogItemDto>>> GetEmployerObligationCatalogAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<EmployerObligationCatalogItemDto>>.Failure("Empresa requerida.");
        await EnsureDefaultEmployerObligationsAsync(ct);

        var items = await _dbContext.EmployerObligationCatalogs
            .AsNoTracking()
            .Where(o => (o.CompanyId == companyId || o.CompanyId == 0) && o.Status == "ACTIVO" && !o.IsDeleted)
            .OrderBy(o => o.ConceptName)
            .Select(o => new EmployerObligationCatalogItemDto(o.Id, o.PayrollCode, o.ConceptName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployerObligationCatalogItemDto>>.Success(items);
    }

    public async Task<Result<ResolveEmployerContributionAccountResultDto>> ResolveEmployerContributionAccountAsync(
        int companyId,
        string accountNumber,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ResolveEmployerContributionAccountResultDto>.Failure("Empresa requerida.");

        var normalized = accountNumber?.Trim() ?? string.Empty;
        if (normalized == BlankEmployerAccountCode)
        {
            return Result<ResolveEmployerContributionAccountResultDto>.Success(
                new ResolveEmployerContributionAccountResultDto(0, BlankEmployerAccountCode, "CUENTA NO APLICA"));
        }

        var match = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.AccountNumber == normalized && a.Status != "CANCELADA", ct);

        if (match == null)
            return Result<ResolveEmployerContributionAccountResultDto>.Failure(
                "Cuenta no Existe!. De Doble Click para buscar una cuenta contable válida");

        return Result<ResolveEmployerContributionAccountResultDto>.Success(
            new ResolveEmployerContributionAccountResultDto(match.Id, match.AccountNumber, match.AccountName));
    }

    public async Task<Result<IReadOnlyList<EmployerContributionAccountMapDto>>> ListEmployerContributionAccountMapsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<EmployerContributionAccountMapDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.EmployerContributionAccountMaps
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO")
            .OrderBy(x => x.PayrollCode)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployerContributionAccountMapDto>>.Success(
            rows.Select(r => MapEmployerContributionDto(r, string.Empty)).ToList());
    }

    public async Task<Result<EmployerContributionAccountMapDto>> GetEmployerContributionAccountMapByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<EmployerContributionAccountMapDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.EmployerContributionAccountMaps
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO", ct);

        return entity == null
            ? Result<EmployerContributionAccountMapDto>.Failure(
                "Ocurrió un error al obtener la informacion de las cuentas contables, por favor contacte a soporte.")
            : Result<EmployerContributionAccountMapDto>.Success(MapEmployerContributionDto(entity, string.Empty));
    }

    public async Task<Result<EmployerContributionAccountMapDto>> SaveEmployerContributionAccountMapAsync(
        int companyId,
        SaveEmployerContributionAccountMapRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<EmployerContributionAccountMapDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.PayrollCode) || request.PayrollCode.Trim() == "0")
            return Result<EmployerContributionAccountMapDto>.Failure("Seleccione un tipo");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<EmployerContributionAccountMapDto>.Failure("Nombre es requerido.");
        if (string.IsNullOrWhiteSpace(request.DebitAccountNumber))
            return Result<EmployerContributionAccountMapDto>.Failure("Cuenta Contable Cargo es requerido.");
        if (string.IsNullOrWhiteSpace(request.CreditAccountNumber))
            return Result<EmployerContributionAccountMapDto>.Failure("Cuenta Contable Abono es requerido.");

        var debitCheck = await ResolveAccountForSaveAsync(companyId, request.DebitAccountNumber, request.DebitAccountId, ct);
        if (!debitCheck.IsSuccess) return Result<EmployerContributionAccountMapDto>.Failure(debitCheck.Error);

        var creditCheck = await ResolveAccountForSaveAsync(companyId, request.CreditAccountNumber, request.CreditAccountId, ct);
        if (!creditCheck.IsSuccess) return Result<EmployerContributionAccountMapDto>.Failure(creditCheck.Error);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        EmployerContributionAccountMap? entity = request.Id > 0
            ? await _dbContext.EmployerContributionAccountMaps.FirstOrDefaultAsync(
                x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct)
            : null;

        if (request.Id > 0 && entity == null)
            return Result<EmployerContributionAccountMapDto>.Failure("Ocurrió un error, contacte a soporte");

        if (entity == null)
        {
            entity = new EmployerContributionAccountMap { CompanyId = companyId, CreatedBy = actor, Status = "ACTIVO" };
            _dbContext.EmployerContributionAccountMaps.Add(entity);
        }

        entity.PayrollCode = request.PayrollCode.Trim();
        entity.Name = request.Name.Trim();
        entity.DebitAccountNumber = debitCheck.Value!.AccountNumber;
        entity.DebitAccountId = debitCheck.Value.AccountId;
        entity.CreditAccountNumber = creditCheck.Value!.AccountNumber;
        entity.CreditAccountId = creditCheck.Value.AccountId;
        entity.Status = "ACTIVO";
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<EmployerContributionAccountMapDto>.Success(
            MapEmployerContributionDto(entity, "Se guardaron las cuentas contables"));
    }

    public async Task<Result<string>> DeleteEmployerContributionAccountMapAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var entity = await _dbContext.EmployerContributionAccountMaps
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Ocurrió un error, contacte a soporte");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Se eliminaron las cuentas contables");
    }

    private async Task<Result<ResolveEmployerContributionAccountResultDto>> ResolveAccountForSaveAsync(
        int companyId, string accountNumber, int? explicitId, CancellationToken ct)
    {
        var resolved = await ResolveEmployerContributionAccountAsync(companyId, accountNumber, ct);
        if (!resolved.IsSuccess) return resolved;

        if (resolved.Value!.AccountNumber == BlankEmployerAccountCode)
            return resolved;

        int id = explicitId.HasValue && explicitId.Value > 0 ? explicitId.Value : resolved.Value.AccountId;
        return Result<ResolveEmployerContributionAccountResultDto>.Success(
            resolved.Value with { AccountId = id });
    }

    private async Task EnsureDefaultEmployerObligationsAsync(CancellationToken ct)
    {
        if (await _dbContext.EmployerObligationCatalogs.AnyAsync(o => !o.IsDeleted, ct))
            return;

        _dbContext.EmployerObligationCatalogs.AddRange(
            new EmployerObligationCatalog { CompanyId = 0, PayrollCode = "IMSS_PATRONAL", ConceptName = "CUOTAS IMSS PATRONAL", Status = "ACTIVO" },
            new EmployerObligationCatalog { CompanyId = 0, PayrollCode = "RCV_PATRONAL", ConceptName = "RETIRO CESANTÍA Y VEJEZ PATRONAL", Status = "ACTIVO" },
            new EmployerObligationCatalog { CompanyId = 0, PayrollCode = "INFONAVIT_PATRONAL", ConceptName = "APORTACIÓN INFONAVIT 5%", Status = "ACTIVO" },
            new EmployerObligationCatalog { CompanyId = 0, PayrollCode = "ISN_ESTATAL", ConceptName = "IMPUESTO SOBRE NÓMINAS ESTATAL", Status = "ACTIVO" }
        );
        await _dbContext.SaveChangesAsync(ct);
    }

    private static EmployerContributionAccountMapDto MapEmployerContributionDto(
        EmployerContributionAccountMap e, string message) => new(
        e.Id, e.CompanyId, e.PayrollCode, e.Name,
        e.DebitAccountNumber, e.DebitAccountId,
        e.CreditAccountNumber, e.CreditAccountId,
        e.Status, message);
}
