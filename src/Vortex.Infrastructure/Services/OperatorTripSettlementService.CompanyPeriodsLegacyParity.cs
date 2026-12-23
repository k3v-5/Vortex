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

public partial class OperatorTripSettlementService
{
    public async Task<Result<List<SettlementCompanyPeriodDto>>> ListCompanyPeriodsLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<SettlementCompanyPeriodDto>>.Failure("Empresa requerida.");

        var query = _dbContext.SettlementCompanyPeriodRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        var list = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenByDescending(p => p.PeriodNumber)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(p => new SettlementCompanyPeriodDto(
            p.Id,
            p.CompanyId,
            p.PeriodTypeId,
            p.PeriodTypeName,
            p.FiscalYear,
            p.Month,
            p.PeriodNumber,
            p.StartDate,
            p.EndDate,
            p.IsMonthStart,
            p.IsMonthEnd,
            p.PaymentPeriodicitySatId,
            p.PaymentPeriodicity,
            p.Status,
            p.HasActiveReceipts
        )).ToList();

        return Result<List<SettlementCompanyPeriodDto>>.Success(dtos);
    }

    public async Task<Result<SettlementCompanyPeriodDto>> GetCompanyPeriodByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SettlementCompanyPeriodDto>.Failure("Empresa requerida.");

        var p = await _dbContext.SettlementCompanyPeriodRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, cancellationToken);

        if (p == null)
            return Result<SettlementCompanyPeriodDto>.Failure("El periodo de liquidación no existe.");

        var dto = new SettlementCompanyPeriodDto(
            p.Id,
            p.CompanyId,
            p.PeriodTypeId,
            p.PeriodTypeName,
            p.FiscalYear,
            p.Month,
            p.PeriodNumber,
            p.StartDate,
            p.EndDate,
            p.IsMonthStart,
            p.IsMonthEnd,
            p.PaymentPeriodicitySatId,
            p.PaymentPeriodicity,
            p.Status,
            p.HasActiveReceipts
        );

        return Result<SettlementCompanyPeriodDto>.Success(dto);
    }

    public async Task<Result<SettlementCompanyPeriodDto>> SaveCompanyPeriodLegacyAsync(
        int companyId,
        SaveSettlementCompanyPeriodRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SettlementCompanyPeriodDto>.Failure("Empresa requerida.");

        if (request.FiscalYear < 2000 || request.FiscalYear > 2100)
            return Result<SettlementCompanyPeriodDto>.Failure("El ejercicio fiscal es inválido.");

        if (request.Month < 1 || request.Month > 12)
            return Result<SettlementCompanyPeriodDto>.Failure("El mes debe ser un valor entre 1 y 12.");

        if (request.PeriodNumber < 1)
            return Result<SettlementCompanyPeriodDto>.Failure("El número de periodo debe ser mayor o igual a 1.");

        if (request.EndDate < request.StartDate)
            return Result<SettlementCompanyPeriodDto>.Failure("La fecha final no puede ser anterior a la inicial.");

        SettlementCompanyPeriodRecord entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.SettlementCompanyPeriodRecords
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.Id.Value && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<SettlementCompanyPeriodDto>.Failure("El periodo a modificar no existe.");

            if (existing.HasActiveReceipts)
                return Result<SettlementCompanyPeriodDto>.Failure("No se pueden modificar periodos con recibos activos.");

            existing.PeriodTypeId = request.PeriodTypeId;
            existing.PeriodTypeName = string.IsNullOrWhiteSpace(request.PeriodTypeName) ? existing.PeriodTypeName : request.PeriodTypeName.Trim().ToUpperInvariant();
            existing.FiscalYear = request.FiscalYear;
            existing.Month = request.Month;
            existing.PeriodNumber = request.PeriodNumber;
            existing.StartDate = request.StartDate;
            existing.EndDate = request.EndDate;
            existing.IsMonthStart = request.IsMonthStart;
            existing.IsMonthEnd = request.IsMonthEnd;
            existing.PaymentPeriodicitySatId = request.PaymentPeriodicitySatId;
            existing.PaymentPeriodicity = request.PaymentPeriodicity;
            existing.UpdatedBy = user;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            entity = existing;
        }
        else
        {
            entity = new SettlementCompanyPeriodRecord
            {
                CompanyId = companyId,
                PeriodTypeId = request.PeriodTypeId,
                PeriodTypeName = string.IsNullOrWhiteSpace(request.PeriodTypeName) ? "PERIODO SEMANAL" : request.PeriodTypeName.Trim().ToUpperInvariant(),
                FiscalYear = request.FiscalYear,
                Month = request.Month,
                PeriodNumber = request.PeriodNumber,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsMonthStart = request.IsMonthStart,
                IsMonthEnd = request.IsMonthEnd,
                PaymentPeriodicitySatId = request.PaymentPeriodicitySatId,
                PaymentPeriodicity = request.PaymentPeriodicity,
                Status = "ACTIVO",
                HasActiveReceipts = false,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.SettlementCompanyPeriodRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new SettlementCompanyPeriodDto(
            entity.Id,
            entity.CompanyId,
            entity.PeriodTypeId,
            entity.PeriodTypeName,
            entity.FiscalYear,
            entity.Month,
            entity.PeriodNumber,
            entity.StartDate,
            entity.EndDate,
            entity.IsMonthStart,
            entity.IsMonthEnd,
            entity.PaymentPeriodicitySatId,
            entity.PaymentPeriodicity,
            entity.Status,
            entity.HasActiveReceipts
        );

        return Result<SettlementCompanyPeriodDto>.Success(dto);
    }

    public async Task<Result<bool>> DeleteCompanyPeriodLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<bool>.Failure("Empresa requerida.");

        var existing = await _dbContext.SettlementCompanyPeriodRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<bool>.Failure("El periodo solicitado no existe.");

        if (existing.HasActiveReceipts)
            return Result<bool>.Failure("No se pudo eliminar el periodo porque tiene recibos relacionados.");

        existing.IsDeleted = true;
        existing.DeletedBy = user;
        existing.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
