using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedBillingService
{
    public async Task<List<BillingConceptGroupDto>> GetConceptGroupsAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BillingConceptGroups.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(g => g.GroupCode.ToLower().Contains(term) || g.Name.ToLower().Contains(term));
        }

        var list = await query.OrderBy(g => g.GroupCode).ToListAsync(cancellationToken);

        return list.Select(g => new BillingConceptGroupDto(
            g.Id,
            g.CompanyId,
            g.GroupCode,
            g.Name,
            g.DefaultSatProductCode,
            g.DefaultSatUnitCode,
            g.AppliesVatRetention4Pct,
            g.AppliesIsrRetention,
            g.IsActive,
            g.CreatedAtUtc
        )).ToList();
    }

    public async Task<Result<BillingConceptGroupDto>> GetConceptGroupByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var group = await _context.BillingConceptGroups.AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == CurrentCompanyId && !g.IsDeleted, cancellationToken);

        if (group == null)
        {
            return Result<BillingConceptGroupDto>.Failure($"Agrupación de facturación {id} no encontrada.", "NOT_FOUND");
        }

        return Result<BillingConceptGroupDto>.Success(new BillingConceptGroupDto(
            group.Id,
            group.CompanyId,
            group.GroupCode,
            group.Name,
            group.DefaultSatProductCode,
            group.DefaultSatUnitCode,
            group.AppliesVatRetention4Pct,
            group.AppliesIsrRetention,
            group.IsActive,
            group.CreatedAtUtc
        ));
    }

    public async Task<Result<BillingConceptGroupDto>> CreateConceptGroupAsync(
        CreateConceptGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<BillingConceptGroupDto>.Failure("Debes escribir un nombre para poder guardar", "NAME_REQUIRED");
        }

        var normalizedCode = request.GroupCode.Trim().ToUpperInvariant();
        var duplicate = await _context.BillingConceptGroups
            .AnyAsync(g => g.CompanyId == CurrentCompanyId && (g.GroupCode == normalizedCode || g.Name.ToLower() == request.Name.Trim().ToLower()) && !g.IsDeleted, cancellationToken);

        if (duplicate)
        {
            return Result<BillingConceptGroupDto>.Failure("Ya existe una agrupación de conceptos de facturación con el mismo código o nombre.", "DUPLICATE_GROUP");
        }

        var group = new BillingConceptGroup
        {
            CompanyId = CurrentCompanyId,
            GroupCode = normalizedCode,
            Name = request.Name.Trim(),
            DefaultSatProductCode = request.DefaultSatProductCode.Trim(),
            DefaultSatUnitCode = request.DefaultSatUnitCode.Trim(),
            AppliesVatRetention4Pct = request.AppliesVatRetention4Pct,
            AppliesIsrRetention = request.AppliesIsrRetention,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext.CurrentUser ?? "admin"
        };

        _context.BillingConceptGroups.Add(group);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingConceptGroupDto>.Success(new BillingConceptGroupDto(
            group.Id,
            group.CompanyId,
            group.GroupCode,
            group.Name,
            group.DefaultSatProductCode,
            group.DefaultSatUnitCode,
            group.AppliesVatRetention4Pct,
            group.AppliesIsrRetention,
            group.IsActive,
            group.CreatedAtUtc
        ));
    }

    public async Task<Result<BillingConceptGroupDto>> UpdateConceptGroupAsync(
        int id,
        UpdateConceptGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<BillingConceptGroupDto>.Failure("Debes escribir un nombre para poder guardar", "NAME_REQUIRED");
        }

        var group = await _context.BillingConceptGroups
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == CurrentCompanyId && !g.IsDeleted, cancellationToken);

        if (group == null)
        {
            return Result<BillingConceptGroupDto>.Failure($"Agrupación de facturación {id} no encontrada.", "NOT_FOUND");
        }

        var normalizedCode = request.GroupCode.Trim().ToUpperInvariant();
        var duplicate = await _context.BillingConceptGroups
            .AnyAsync(g => g.CompanyId == CurrentCompanyId && g.Id != id && (g.GroupCode == normalizedCode || g.Name.ToLower() == request.Name.Trim().ToLower()) && !g.IsDeleted, cancellationToken);

        if (duplicate)
        {
            return Result<BillingConceptGroupDto>.Failure("Ya existe una agrupación de conceptos de facturación con el mismo código o nombre.", "DUPLICATE_GROUP");
        }

        group.GroupCode = normalizedCode;
        group.Name = request.Name.Trim();
        group.DefaultSatProductCode = request.DefaultSatProductCode.Trim();
        group.DefaultSatUnitCode = request.DefaultSatUnitCode.Trim();
        group.AppliesVatRetention4Pct = request.AppliesVatRetention4Pct;
        group.AppliesIsrRetention = request.AppliesIsrRetention;
        group.IsActive = request.IsActive;
        group.UpdatedAtUtc = DateTime.UtcNow;
        group.UpdatedBy = _tenantContext.CurrentUser ?? "admin";

        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingConceptGroupDto>.Success(new BillingConceptGroupDto(
            group.Id,
            group.CompanyId,
            group.GroupCode,
            group.Name,
            group.DefaultSatProductCode,
            group.DefaultSatUnitCode,
            group.AppliesVatRetention4Pct,
            group.AppliesIsrRetention,
            group.IsActive,
            group.CreatedAtUtc
        ));
    }

    public async Task<Result<bool>> DeleteConceptGroupAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var group = await _context.BillingConceptGroups
            .FirstOrDefaultAsync(g => g.Id == id && g.CompanyId == CurrentCompanyId && !g.IsDeleted, cancellationToken);

        if (group == null)
        {
            return Result<bool>.Failure($"Agrupación de facturación {id} no encontrada.", "NOT_FOUND");
        }

        group.IsDeleted = true;
        group.IsActive = false;
        group.DeletedAtUtc = DateTime.UtcNow;
        group.DeletedBy = _tenantContext.CurrentUser ?? "admin";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<List<BillingClientFrequencyConfigDto>> GetClientFrequenciesAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.BillingClientFrequencyConfigs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.ClientBusinessName.ToLower().Contains(term) || c.FrequencyType.ToLower().Contains(term));
        }

        var list = await query.OrderBy(c => c.ClientBusinessName).ToListAsync(cancellationToken);

        return list.Select(c => new BillingClientFrequencyConfigDto(
            c.Id,
            c.CompanyId,
            c.ClientId,
            c.ClientBusinessName,
            c.FrequencyType,
            c.CutoffDay,
            c.CreditDaysAllowed,
            c.MaxCreditAmount,
            c.RequiresProofOfDeliveryPod,
            c.RequiresPurchaseOrderRef,
            c.IsActive,
            c.CreatedAtUtc
        )).ToList();
    }

    public async Task<Result<BillingClientFrequencyConfigDto>> SetClientFrequencyAsync(
        SetClientFrequencyRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.BillingClientFrequencyConfigs
            .FirstOrDefaultAsync(c => c.ClientId == request.ClientId, cancellationToken);

        if (existing != null)
        {
            existing.ClientBusinessName = request.ClientBusinessName.Trim();
            existing.FrequencyType = request.FrequencyType.Trim().ToUpperInvariant();
            existing.CutoffDay = request.CutoffDay;
            existing.CreditDaysAllowed = request.CreditDaysAllowed;
            existing.MaxCreditAmount = request.MaxCreditAmount;
            existing.RequiresProofOfDeliveryPod = request.RequiresProofOfDeliveryPod;
            existing.RequiresPurchaseOrderRef = request.RequiresPurchaseOrderRef;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = "SYSTEM";
        }
        else
        {
            existing = new BillingClientFrequencyConfig
            {
                CompanyId = CurrentCompanyId,
                ClientId = request.ClientId,
                ClientBusinessName = request.ClientBusinessName.Trim(),
                FrequencyType = request.FrequencyType.Trim().ToUpperInvariant(),
                CutoffDay = request.CutoffDay,
                CreditDaysAllowed = request.CreditDaysAllowed,
                MaxCreditAmount = request.MaxCreditAmount,
                RequiresProofOfDeliveryPod = request.RequiresProofOfDeliveryPod,
                RequiresPurchaseOrderRef = request.RequiresPurchaseOrderRef,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _context.BillingClientFrequencyConfigs.Add(existing);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<BillingClientFrequencyConfigDto>.Success(new BillingClientFrequencyConfigDto(
            existing.Id,
            existing.CompanyId,
            existing.ClientId,
            existing.ClientBusinessName,
            existing.FrequencyType,
            existing.CutoffDay,
            existing.CreditDaysAllowed,
            existing.MaxCreditAmount,
            existing.RequiresProofOfDeliveryPod,
            existing.RequiresPurchaseOrderRef,
            existing.IsActive,
            existing.CreatedAtUtc
        ));
    }
}
