using System.Text;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para confirmación con código de autorización y tipo de cambio DOF en salidas express
/// (<c>stp_Confirmar_Codigo</c>, <c>stp_UpdateSalidaAlmacen_TipoCambioDOF_v1</c>,
/// <c>stp_ProductosConfirmarRecepcion_SalidaExpress</c>, <c>VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN</c>).
/// </summary>
public partial class WarehousePartsRequisitionService
{
    public async Task<Vortex.Common.Results.Result<string>> RegisterExpressAuthCodeLegacyAsync(
        int companyId,
        RegisterExpressAuthCodeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Vortex.Common.Results.Result<string>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.AuthorizationCode))
            return Vortex.Common.Results.Result<string>.Failure("Codigo de autorizacion requerido.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var targetUser = string.IsNullOrWhiteSpace(request.TargetUserName) ? normalizedUser : request.TargetUserName.Trim().ToUpperInvariant();
        var codeHash = ComputeAuthCodeSha256(request.AuthorizationCode);

        var existing = await _dbContext.WarehouseExpressAuthCodeLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserName == targetUser && x.CodeSha256Hash == codeHash && !x.IsDeleted, ct);

        if (existing is null)
        {
            _dbContext.WarehouseExpressAuthCodeLegacyRecords.Add(new WarehouseExpressAuthCodeLegacyRecord
            {
                CompanyId = companyId,
                UserName = targetUser,
                CodeSha256Hash = codeHash,
                IsActive = true,
                Description = request.Description?.Trim() ?? "Codigo de autorizacion de salida express",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            });
        }
        else
        {
            existing.IsActive = true;
            existing.Description = request.Description?.Trim() ?? existing.Description;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = normalizedUser;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Vortex.Common.Results.Result<string>.Success("Codigo de autorizacion registrado.");
    }

    public async Task<Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>> ConfirmExpressIssuesLegacyAsync(
        int companyId,
        ConfirmExpressIssuesLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.AuthorizationCode))
            return Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>.Failure("Codigo de Autorizacion No Valido.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var targetUserUpper = normalizedUser.ToUpperInvariant();
        var codeHash = ComputeAuthCodeSha256(request.AuthorizationCode);

        var authValid = await _dbContext.WarehouseExpressAuthCodeLegacyRecords
            .AsNoTracking()
            .AnyAsync(a =>
                a.CompanyId == companyId &&
                !a.IsDeleted &&
                a.IsActive &&
                a.CodeSha256Hash == codeHash &&
                (a.UserName == targetUserUpper || a.UserName == "*"), ct);

        if (!authValid)
            return Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>.Failure("Codigo de Autorizacion No Valido.");

        if (request.RecipientId <= 0 && string.IsNullOrWhiteSpace(request.RecipientName))
            return Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>.Failure("Nombre o identificador de quien recibe requerido.");

        var query = _dbContext.WarehouseExpressIssueLegacyRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && !x.IsConfirmed && x.Status == "PENDIENTE");

        if (request.WarehouseId.HasValue && request.WarehouseId.Value > 0)
            query = query.Where(x => x.WarehouseId == request.WarehouseId.Value);

        if (request.IssueIds is { Count: > 0 })
        {
            var idSet = request.IssueIds.Where(id => id > 0).Distinct().ToList();
            query = query.Where(x => idSet.Contains(x.Id));
        }

        var issues = await query.OrderBy(x => x.Id).ToListAsync(ct);
        if (issues.Count == 0)
            return Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>.Failure("No hay salidas pendientes seleccionadas para confirmar.");

        decimal? dofRate = null;
        var applyDofRate = await GetBooleanCompanyParameterAsync(companyId, "VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN", ct);
        if (applyDofRate)
        {
            var rate = await _dbContext.CanonicalExchangeRates
                .AsNoTracking()
                .Where(r => (r.CompanyId == companyId || r.CompanyId == 0) && !r.IsDeleted && r.StatusId == 1)
                .OrderByDescending(r => r.RateDate)
                .ThenByDescending(r => r.Id)
                .FirstOrDefaultAsync(ct);

            if (rate is not null)
                dofRate = rate.SellRate > 0m ? rate.SellRate : rate.BuyRate;
        }

        var now = DateTime.UtcNow;
        var recipientName = request.RecipientName?.Trim() ?? string.Empty;

        foreach (var issue in issues)
        {
            issue.IsConfirmed = true;
            issue.Status = "CONFIRMADA";
            issue.RecipientId = request.RecipientId > 0 ? request.RecipientId : issue.RecipientId;
            issue.RecipientName = recipientName;
            issue.ConfirmedAtUtc = now;
            if (dofRate.HasValue)
                issue.ExchangeRateDofApplied = dofRate.Value;
            issue.UpdatedAtUtc = now;
            issue.UpdatedBy = normalizedUser;
        }

        await _dbContext.SaveChangesAsync(ct);

        var whIds = issues.Select(i => i.WarehouseId).Distinct().ToList();
        var partIds = issues.Select(i => i.PartItemId).Distinct().ToList();
        var whNames = await _dbContext.WarehouseLocations.AsNoTracking().Where(w => whIds.Contains(w.Id)).ToDictionaryAsync(w => w.Id, w => w.WarehouseName, ct);
        var parts = await _dbContext.WarehousePartItems.AsNoTracking().Where(p => partIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        var confirmedDtos = issues.Select(i =>
        {
            parts.TryGetValue(i.PartItemId, out var part);
            whNames.TryGetValue(i.WarehouseId, out var whName);
            return MapExpressIssueDto(i, whName ?? string.Empty, part?.PartNumber ?? string.Empty, part?.Description ?? string.Empty);
        }).ToList();

        return Vortex.Common.Results.Result<ConfirmExpressIssuesResultDto>.Success(
            new ConfirmExpressIssuesResultDto("Confirmacion de Articulos Terminada", confirmedDtos.Count, dofRate, confirmedDtos));
    }

    private async Task<bool> GetBooleanCompanyParameterAsync(int companyId, string key, CancellationToken ct)
    {
        var param = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.ParameterKey == key && !p.IsDeleted, ct);

        if (param is null || string.IsNullOrWhiteSpace(param.ParameterValue))
            return false;

        var v = param.ParameterValue.Trim().ToUpperInvariant();
        return v is "TRUE" or "1" or "SI" or "S" or "YES";
    }

    private static string ComputeAuthCodeSha256(string plainCode)
    {
        var bytes = Encoding.UTF8.GetBytes(plainCode.Trim());
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(bytes);
    }
}
