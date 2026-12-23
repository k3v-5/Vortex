using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    public async Task<Result<IReadOnlyList<MobileTelephonyCarrierDto>>> GetCarrierCompaniesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MobileTelephonyCarrierDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var list = await _dbContext.MobileTelephonyCarrierCatalogItems.AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.CarrierName)
            .Select(c => new MobileTelephonyCarrierDto(c.Id, c.CompanyId, c.CarrierCode, c.CarrierName, c.IsActive))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MobileTelephonyCarrierDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyCarrierDto>> SaveCarrierCompanyLegacyAsync(
        SaveMobileTelephonyCarrierLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new SaveMobileTelephonyCarrierLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<MobileTelephonyCarrierDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var code = request.CarrierCode.Trim().ToUpperInvariant();
        var entity = request.Id > 0
            ? await _dbContext.MobileTelephonyCarrierCatalogItems.FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken)
            : await _dbContext.MobileTelephonyCarrierCatalogItems.FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.CarrierCode == code && !c.IsDeleted, cancellationToken);

        if (request.Id > 0 && entity is null)
            return Result<MobileTelephonyCarrierDto>.Failure($"Compañía telefónica {request.Id} no encontrada.");

        if (entity is null)
        {
            entity = new MobileTelephonyCarrierCatalogItem
            {
                CompanyId = request.CompanyId,
                CarrierCode = code,
                CarrierName = request.CarrierName.Trim().ToUpperInvariant(),
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.MobileTelephonyCarrierCatalogItems.Add(entity);
        }
        else
        {
            entity.CarrierCode = code;
            entity.CarrierName = request.CarrierName.Trim().ToUpperInvariant();
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyCarrierDto>.Success(new MobileTelephonyCarrierDto(entity.Id, entity.CompanyId, entity.CarrierCode, entity.CarrierName, entity.IsActive));
    }

    public async Task<Result<MobileTelephonySimChipDto>> GetChipByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<MobileTelephonySimChipDto>.Failure("Empresa e identificador de chip son obligatorios.");

        var chip = await _dbContext.MobileTelephonySimChips.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (chip is null)
            return Result<MobileTelephonySimChipDto>.Failure($"Chip SIM {id} no encontrado.");

        string? planName = null;
        if (chip.DataPlanId.HasValue)
        {
            planName = await _dbContext.MobileTelephonyDataPlans.AsNoTracking()
                .Where(p => p.Id == chip.DataPlanId.Value && p.CompanyId == companyId && !p.IsDeleted)
                .Select(p => p.PlanName)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return Result<MobileTelephonySimChipDto>.Success(MapToSimChipDto(chip, planName));
    }

    public async Task<Result<MobileTelephonySimChipDto>> SaveSimChipLegacyAsync(
        SaveMobileTelephonySimChipLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new SaveMobileTelephonySimChipLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<MobileTelephonySimChipDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var iccid = request.SimCardIccid.Trim();
        var phone = request.PhoneNumber.Trim();

        var duplicateExists = await _dbContext.MobileTelephonySimChips.AsNoTracking()
            .AnyAsync(c => c.CompanyId == request.CompanyId && !c.IsDeleted && c.Id != request.Id && (c.SimCardIccid == iccid || c.PhoneNumber == phone), cancellationToken);
        if (duplicateExists)
            return Result<MobileTelephonySimChipDto>.Failure("El ICCID o número telefónico ya se encuentra registrado en otro chip.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        MobileTelephonySimChip entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.MobileTelephonySimChips
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<MobileTelephonySimChipDto>.Failure($"Chip SIM {request.Id} no encontrado.");

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                var requestedStatus = request.Status.Trim().ToUpperInvariant();
                if (requestedStatus == "DISPONIBLE")
                {
                    var attachedActive = await _dbContext.MobileTelephonyAssignments.AsNoTracking()
                        .AnyAsync(a => a.CompanyId == request.CompanyId && a.SimChipId == existing.Id && !a.IsDeleted && a.Status == "ACTIVO", cancellationToken);
                    if (attachedActive)
                        return Result<MobileTelephonySimChipDto>.Failure("No se puede cambiar a DISPONIBLE un chip con asignación activa.");
                }
                existing.Status = requestedStatus;
            }

            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new MobileTelephonySimChip
            {
                CompanyId = request.CompanyId,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "DISPONIBLE" : request.Status.Trim().ToUpperInvariant(),
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.MobileTelephonySimChips.Add(entity);
        }

        entity.DataPlanId = request.DataPlanId;
        entity.SimCardIccid = iccid;
        entity.PhoneNumber = phone;
        entity.NetworkShortNumber = request.NetworkShortNumber?.Trim() ?? string.Empty;
        entity.CarrierCompany = request.CarrierCompany.Trim().ToUpperInvariant();
        entity.BillingCutoffDay = request.BillingCutoffDay;
        entity.CorporateAccountId = request.CorporateAccountId;
        entity.CorporateAccountNumber = request.CorporateAccountNumber?.Trim() ?? string.Empty;
        entity.ParentAccountId = request.ParentAccountId;
        entity.ParentAccountNumber = request.ParentAccountNumber?.Trim() ?? string.Empty;
        entity.PurchaseDateUtc = request.PurchaseDateUtc == default ? now : request.PurchaseDateUtc;
        entity.ContractAddendumDateUtc = request.ContractAddendumDateUtc;
        entity.ApnConfiguration = string.IsNullOrWhiteSpace(request.ApnConfiguration) ? "internet.itelcel.com" : request.ApnConfiguration.Trim();
        entity.RoamingEnabled = request.RoamingEnabled;
        entity.Notes = request.Notes?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetChipByIdLegacyAsync(request.CompanyId, entity.Id, cancellationToken);
    }

    public async Task<Result<string>> DeleteSimChipLegacyAsync(
        int companyId,
        int id,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa e identificador de chip son obligatorios.");

        var entity = await _dbContext.MobileTelephonySimChips
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
        if (entity is null)
            return Result<string>.Failure($"Chip SIM {id} no encontrado.");

        var isAssigned = string.Equals(entity.Status, "ASIGNADO", StringComparison.OrdinalIgnoreCase) ||
            await _dbContext.MobileTelephonyAssignments.AsNoTracking()
                .AnyAsync(a => a.CompanyId == companyId && a.SimChipId == id && !a.IsDeleted && a.Status == "ACTIVO", cancellationToken);
        if (isAssigned)
            return Result<string>.Failure("No es posible eliminar un chip que se encuentra asignado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "CANCELADO_BAJA";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Chip SIM dado de baja correctamente.");
    }
}
