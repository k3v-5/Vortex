using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDrayageService
{
    public async Task<PagedResult<InterchangeContractTirDto>> GetInterchangesAsync(
        string? filter,
        string? boxOwner,
        int page = 1,
        int pageSize = 15,
        CancellationToken cancellationToken = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _context.InterchangeContractTirs
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(i =>
                i.ContractFolio.ToLower().Contains(f) ||
                i.TrailerEconomicNumber.ToLower().Contains(f) ||
                i.CtpatSecuritySealNumber1.ToLower().Contains(f) ||
                i.DriverFullName.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(boxOwner))
        {
            query = query.Where(i => i.BoxOwnerName == boxOwner);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new InterchangeContractTirDto(
                i.Id,
                i.CompanyId,
                i.ContractFolio,
                i.DrayageTransferTripId,
                i.InterchangeType,
                i.BoxOwnerName,
                i.TrailerId,
                i.TrailerEconomicNumber,
                i.BoxType,
                i.TractorId,
                i.TractorEconomicNumber,
                i.DriverId,
                i.DriverFullName,
                i.InterchangeDateTimeUtc,
                i.InterchangeYardLocation,
                i.CtpatSecuritySealNumber1,
                i.CtpatSecuritySealNumber2,
                i.PhysicalConditionAssessment,
                i.HasDamagesReported,
                i.DamagesDescription,
                i.DamagesEstimatedRepairCostUsd,
                i.TiresWearCondition,
                i.FreeDaysAllowed,
                i.DailyDemurrageChargeUsd,
                i.DemurrageDaysIncurred,
                i.DemurrageTotalChargedUsd,
                i.InspectorFullName,
                i.ReceiverSignatureName,
                i.Notes,
                i.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<InterchangeContractTirDto>(items, total, page, pageSize);
    }

    public async Task<Result<InterchangeContractTirDto>> CreateInterchangeTirAsync(CreateInterchangeContractTirDto dto, string user, CancellationToken cancellationToken = default)
    {
        var valResult = await _createTirValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<InterchangeContractTirDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IInternationalDrayagePolicy>(companyId);

        var countToday = await _context.InterchangeContractTirs.CountAsync(x => x.CompanyId == companyId, cancellationToken);
        var folio = $"TIR-{DateTime.UtcNow:yyyy}-{countToday + 1:D5}";

        var freeDays = dto.FreeDaysAllowed > 0 ? dto.FreeDaysAllowed : policy.DefaultInterchangeFreeDaysAllowed;
        var dailyRate = dto.DailyDemurrageChargeUsd > 0 ? dto.DailyDemurrageChargeUsd : policy.DefaultDailyDemurrageChargeUsd;
        var demurrageTotal = policy.CalculateDemurragePenalty(dto.DemurrageDaysIncurred, freeDays, dailyRate);

        var entity = new InterchangeContractTir
        {
            CompanyId = companyId,
            ContractFolio = folio,
            DrayageTransferTripId = dto.DrayageTransferTripId,
            InterchangeType = dto.InterchangeType,
            BoxOwnerName = dto.BoxOwnerName,
            TrailerId = dto.TrailerId,
            TrailerEconomicNumber = dto.TrailerEconomicNumber,
            BoxType = dto.BoxType,
            TractorId = dto.TractorId,
            TractorEconomicNumber = dto.TractorEconomicNumber,
            DriverId = dto.DriverId,
            DriverFullName = dto.DriverFullName,
            InterchangeDateTimeUtc = dto.InterchangeDateTimeUtc,
            InterchangeYardLocation = dto.InterchangeYardLocation,
            CtpatSecuritySealNumber1 = dto.CtpatSecuritySealNumber1,
            CtpatSecuritySealNumber2 = dto.CtpatSecuritySealNumber2,
            PhysicalConditionAssessment = dto.PhysicalConditionAssessment,
            HasDamagesReported = dto.HasDamagesReported,
            DamagesDescription = dto.DamagesDescription,
            DamagesEstimatedRepairCostUsd = dto.DamagesEstimatedRepairCostUsd,
            TiresWearCondition = dto.TiresWearCondition,
            FreeDaysAllowed = freeDays,
            DailyDemurrageChargeUsd = dailyRate,
            DemurrageDaysIncurred = dto.DemurrageDaysIncurred,
            DemurrageTotalChargedUsd = demurrageTotal,
            InspectorFullName = dto.InspectorFullName,
            ReceiverSignatureName = dto.ReceiverSignatureName,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.InterchangeContractTirs.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        var resultDto = new InterchangeContractTirDto(
            entity.Id,
            entity.CompanyId,
            entity.ContractFolio,
            entity.DrayageTransferTripId,
            entity.InterchangeType,
            entity.BoxOwnerName,
            entity.TrailerId,
            entity.TrailerEconomicNumber,
            entity.BoxType,
            entity.TractorId,
            entity.TractorEconomicNumber,
            entity.DriverId,
            entity.DriverFullName,
            entity.InterchangeDateTimeUtc,
            entity.InterchangeYardLocation,
            entity.CtpatSecuritySealNumber1,
            entity.CtpatSecuritySealNumber2,
            entity.PhysicalConditionAssessment,
            entity.HasDamagesReported,
            entity.DamagesDescription,
            entity.DamagesEstimatedRepairCostUsd,
            entity.TiresWearCondition,
            entity.FreeDaysAllowed,
            entity.DailyDemurrageChargeUsd,
            entity.DemurrageDaysIncurred,
            entity.DemurrageTotalChargedUsd,
            entity.InspectorFullName,
            entity.ReceiverSignatureName,
            entity.Notes,
            entity.CreatedAtUtc
        );

        return Result<InterchangeContractTirDto>.Success(resultDto);
    }

}
