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

public partial class BillingAndSatPaymentService
{
    public async Task<Result<BillingConceptAccountLookupDto>> LookupConceptAccountingAccountLegacyAsync(
        int companyId,
        string accountQuery,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accountQuery))
            return Result<BillingConceptAccountLookupDto>.Failure("Cuenta no Existe!.");

        var normalized = accountQuery.Trim();
        var account = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.AccountNumber == normalized, cancellationToken);

        if (account == null)
            return Result<BillingConceptAccountLookupDto>.Failure("Cuenta no Existe!.");

        return Result<BillingConceptAccountLookupDto>.Success(
            new BillingConceptAccountLookupDto(account.Id, account.AccountNumber, account.AccountName));
    }

    public async Task<Result<IReadOnlyList<BillingConceptCatalogV3Dto>>> GetBillingConceptCatalogV3Async(
        int companyId,
        int? id = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BillingConceptCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (id.HasValue && id.Value > 0)
            query = query.Where(x => x.Id == id.Value);

        var items = await query.OrderBy(x => x.ConceptName).ToListAsync(cancellationToken);
        var ids = items.Select(x => x.Id).ToList();
        var extensions = await _dbContext.BillingConceptEquipmentAccountsExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && ids.Contains(e.BillingConceptCatalogItemId) && !e.IsDeleted)
            .ToDictionaryAsync(e => e.BillingConceptCatalogItemId, cancellationToken);

        var list = items.Select(item =>
        {
            extensions.TryGetValue(item.Id, out var ext);
            return MapCatalogV3Dto(item, ext, string.Empty);
        }).ToList();

        return Result<IReadOnlyList<BillingConceptCatalogV3Dto>>.Success(list);
    }

    public async Task<Result<BillingConceptCatalogV3Dto>> SaveBillingConceptCatalogV3Async(
        SaveBillingConceptCatalogV3Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<BillingConceptCatalogV3Dto>.Failure("Debe especificar una empresa válida.");
        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<BillingConceptCatalogV3Dto>.Failure("El nombre del concepto es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "System" : request.User.Trim();
        BillingConceptCatalogItem item;
        if (request.Id > 0)
        {
            var existing = await _dbContext.BillingConceptCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing == null)
                return Result<BillingConceptCatalogV3Dto>.Failure("Concepto no encontrado.");
            item = existing;
        }
        else
        {
            var codeSuffix = (await _dbContext.BillingConceptCatalogItems.CountAsync(x => x.CompanyId == request.CompanyId, cancellationToken)) + 1;
            item = new BillingConceptCatalogItem
            {
                CompanyId = request.CompanyId,
                ConceptCode = $"CPT-{codeSuffix:D4}",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _dbContext.BillingConceptCatalogItems.AddAsync(item, cancellationToken);
        }

        item.ConceptName = request.ConceptName.Trim().ToUpperInvariant();
        item.SatProductServiceCode = string.IsNullOrWhiteSpace(request.SatProductServiceCode) ? "78101802" : request.SatProductServiceCode.Trim().ToUpperInvariant();
        item.VatRate = request.VatRate;
        item.VatRetentionRate = request.VatRetentionRate;
        item.AccountingAccountId = request.MoralAccountId ?? request.PhysicalAccountId;
        item.IsActive = !string.Equals(request.Status, "INACTIVO", StringComparison.OrdinalIgnoreCase);
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var accountIds = new[]
        {
            request.MoralAccountId, request.PhysicalAccountId, request.BoxAccountId,
            request.CraneAccountId, request.AutoCarrierAccountId, request.MiniCarrierAccountId,
            request.FlatbedAccountId
        }.Where(i => i is > 0).Select(i => i!.Value).Distinct().ToList();

        var accountMap = accountIds.Count > 0
            ? await _dbContext.AccountingAccounts.AsNoTracking()
                .Where(a => a.CompanyId == request.CompanyId && accountIds.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id, a => a.AccountNumber, cancellationToken)
            : new Dictionary<int, string>();

        string? ResolveCode(int? accId) => accId is > 0 && accountMap.TryGetValue(accId.Value, out var code) ? code : null;

        var ext = await _dbContext.BillingConceptEquipmentAccountsExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.BillingConceptCatalogItemId == item.Id && !e.IsDeleted, cancellationToken);
        if (ext == null)
        {
            ext = new BillingConceptEquipmentAccountsExtension
            {
                CompanyId = request.CompanyId,
                BillingConceptCatalogItemId = item.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _dbContext.BillingConceptEquipmentAccountsExtensions.AddAsync(ext, cancellationToken);
        }

        ext.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        ext.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        ext.MoralAccountId = request.MoralAccountId;
        ext.MoralAccountCode = ResolveCode(request.MoralAccountId);
        ext.PhysicalAccountId = request.PhysicalAccountId;
        ext.PhysicalAccountCode = ResolveCode(request.PhysicalAccountId);
        ext.BoxAccountId = request.BoxAccountId;
        ext.BoxAccountCode = ResolveCode(request.BoxAccountId);
        ext.CraneAccountId = request.CraneAccountId;
        ext.CraneAccountCode = ResolveCode(request.CraneAccountId);
        ext.AutoCarrierAccountId = request.AutoCarrierAccountId;
        ext.AutoCarrierAccountCode = ResolveCode(request.AutoCarrierAccountId);
        ext.MiniCarrierAccountId = request.MiniCarrierAccountId;
        ext.MiniCarrierAccountCode = ResolveCode(request.MiniCarrierAccountId);
        ext.FlatbedAccountId = request.FlatbedAccountId;
        ext.FlatbedAccountCode = ResolveCode(request.FlatbedAccountId);
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BillingConceptCatalogV3Dto>.Success(MapCatalogV3Dto(item, ext, "Concepto Actualizado."));
    }

    private static BillingConceptCatalogV3Dto MapCatalogV3Dto(
        BillingConceptCatalogItem item,
        BillingConceptEquipmentAccountsExtension? ext,
        string message) =>
        new(
            item.Id,
            item.CompanyId,
            item.ConceptName,
            ext?.Currency ?? "MXN",
            ext?.Status ?? (item.IsActive ? "ACTIVO" : "INACTIVO"),
            item.VatRate,
            item.VatRetentionRate,
            item.SatProductServiceCode,
            ext?.MoralAccountId,
            ext?.MoralAccountCode,
            ext?.PhysicalAccountId,
            ext?.PhysicalAccountCode,
            ext?.BoxAccountId,
            ext?.BoxAccountCode,
            ext?.CraneAccountId,
            ext?.CraneAccountCode,
            ext?.AutoCarrierAccountId,
            ext?.AutoCarrierAccountCode,
            ext?.MiniCarrierAccountId,
            ext?.MiniCarrierAccountCode,
            ext?.FlatbedAccountId,
            ext?.FlatbedAccountCode,
            message);
}
