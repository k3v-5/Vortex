using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<IReadOnlyList<TravelExpenseConceptOptionLegacyDto>>> ListTravelExpenseConceptsForUserAuthLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TravelExpenseConceptOptionLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var catalogConcepts = await _dbContext.TravelExpenseConcepts
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.ConceptName)
            .Select(c => new TravelExpenseConceptOptionLegacyDto(c.Id, c.ConceptName, c.IsActive))
            .ToListAsync(ct);

        var knownNames = catalogConcepts
            .Select(c => c.Name.Trim().ToUpperInvariant())
            .ToHashSet();

        var recordConcepts = await _dbContext.TrafficExpenseAuthorizationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.ConceptName != string.Empty)
            .Select(r => r.ConceptName)
            .Distinct()
            .OrderBy(n => n)
            .ToListAsync(ct);

        int syntheticId = -1;
        foreach (var name in recordConcepts)
        {
            if (knownNames.Add(name.Trim().ToUpperInvariant()))
            {
                catalogConcepts.Add(new TravelExpenseConceptOptionLegacyDto(syntheticId--, name.Trim(), true));
            }
        }

        var ordered = catalogConcepts.OrderBy(c => c.Name).ToList();
        return Result<IReadOnlyList<TravelExpenseConceptOptionLegacyDto>>.Success(ordered);
    }

    public async Task<Result<IReadOnlyList<UserTrafficExpenseAuthorizationRowLegacyDto>>> GetUserTrafficExpensesForAuthorizationLegacyAsync(
        UserTrafficExpenseAuthorizationFilterLegacyDto filter, CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<UserTrafficExpenseAuthorizationRowLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        DateTime fromUtc = filter.FromDateUtc?.ToUniversalTime() ?? DateTime.UtcNow.Date.AddDays(-30);
        DateTime toUtc = filter.ToDateUtc?.ToUniversalTime() ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);

        var query = _dbContext.TrafficExpenseAuthorizationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == filter.CompanyId && !r.IsDeleted && r.ExpenseDateUtc >= fromUtc && r.ExpenseDateUtc <= toUtc);

        if (!string.IsNullOrWhiteSpace(filter.ExpenseConcept) &&
            !string.Equals(filter.ExpenseConcept.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string concept = filter.ExpenseConcept.Trim();
            query = query.Where(r => r.ConceptName.Contains(concept));
        }

        if (!string.IsNullOrWhiteSpace(filter.StatusFilter) &&
            !string.Equals(filter.StatusFilter.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string st = filter.StatusFilter.Trim().ToUpperInvariant();
            query = query.Where(r => r.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(filter.TripBitacoraFolio))
        {
            string bit = filter.TripBitacoraFolio.Trim();
            query = query.Where(r => r.TripBitacoraFolio.Contains(bit));
        }

        if (!string.IsNullOrWhiteSpace(filter.OperatorSearch))
        {
            string op = filter.OperatorSearch.Trim();
            query = query.Where(r => r.OperatorName.Contains(op) || r.OperatorId.ToString() == op);
        }

        if (!string.IsNullOrWhiteSpace(filter.UnitCode))
        {
            string unit = filter.UnitCode.Trim();
            query = query.Where(r => r.UnitCode.Contains(unit));
        }

        var records = await query.OrderByDescending(r => r.Id).ToListAsync(ct);
        var recordIds = records.Select(r => r.Id).ToList();

        var extensions = await _dbContext.TrafficExpenseUserAuthorizationExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == filter.CompanyId && !e.IsDeleted && recordIds.Contains(e.TrafficExpenseAuthorizationRecordId))
            .ToDictionaryAsync(e => e.TrafficExpenseAuthorizationRecordId, ct);

        var rows = records.Select(r =>
        {
            extensions.TryGetValue(r.Id, out var ext);
            return new UserTrafficExpenseAuthorizationRowLegacyDto(
                r.Id,
                r.OriginCode,
                r.ItemNumber,
                r.ConceptName,
                r.OperatorId,
                r.OperatorName,
                r.TripBitacoraFolio,
                r.UnitCode,
                r.Amount,
                r.ExpenseDateUtc,
                r.Status,
                r.AuthorizedBy,
                r.AuthorizedAtUtc,
                ext?.DepositDateUtc,
                ext?.DepositFolio ?? string.Empty,
                ext?.LayoutNumber,
                r.IsCritical,
                IsCriticalBold: r.IsCritical,
                r.Observations,
                r.DetailedObservations,
                r.SettlementReceiptId,
                r.DepositId,
                ext?.AuthorizationToken ?? string.Empty);
        }).ToList();

        return Result<IReadOnlyList<UserTrafficExpenseAuthorizationRowLegacyDto>>.Success(rows);
    }

    public async Task<Result<UserTrafficExpenseGenerationResultLegacyDto>> GenerateUserTrafficExpensesAuthorizationLegacyAsync(
        GenerateUserTrafficExpenseAuthorizationLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new GenerateUserTrafficExpenseAuthorizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UserTrafficExpenseGenerationResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (request.Items.Count == 0)
        {
            return Result<UserTrafficExpenseGenerationResultLegacyDto>.Success(
                new UserTrafficExpenseGenerationResultLegacyDto(0, string.Empty, "No se a Realizado Ninguna Accion"));
        }

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();
        bool isRevertingAuthorized = string.Equals(request.CurrentFilterStatus.Trim(), "AUTORIZADO", StringComparison.OrdinalIgnoreCase);
        string token = isRevertingAuthorized ? string.Empty : now.ToString("ddMMyyHHmmss", CultureInfo.InvariantCulture);
        string targetStatus = isRevertingAuthorized ? "PENDIENTE" : "AUTORIZADO";
        int processed = 0;

        foreach (var item in request.Items)
        {
            var record = await _dbContext.TrafficExpenseAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == item.Id && r.CompanyId == request.CompanyId && r.OriginCode == item.OriginCode && !r.IsDeleted, ct);

            if (record == null)
                continue;

            bool notSettledOrDeposited = !record.SettlementReceiptId.HasValue && !record.DepositId.HasValue;
            if (!notSettledOrDeposited)
                continue;

            if (isRevertingAuthorized && !string.Equals(record.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
                continue;

            if (!isRevertingAuthorized && !string.Equals(record.Status, "PENDIENTE", StringComparison.OrdinalIgnoreCase))
                continue;

            record.Status = targetStatus;
            record.AuthorizedBy = isRevertingAuthorized ? null : actor;
            record.AuthorizedAtUtc = isRevertingAuthorized ? null : now;
            record.IsCritical = item.IsCritical;
            record.UpdatedBy = actor;
            record.UpdatedAtUtc = now;

            var ext = await _dbContext.TrafficExpenseUserAuthorizationExtensions
                .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.TrafficExpenseAuthorizationRecordId == record.Id && !e.IsDeleted, ct);

            if (ext == null)
            {
                ext = new TrafficExpenseUserAuthorizationExtension
                {
                    CompanyId = request.CompanyId,
                    TrafficExpenseAuthorizationRecordId = record.Id,
                    AuthorizationToken = token,
                    IsTravelConcept = true,
                    CreatedBy = actor,
                    CreatedAtUtc = now
                };
                _dbContext.TrafficExpenseUserAuthorizationExtensions.Add(ext);
            }
            else
            {
                ext.AuthorizationToken = token;
                ext.UpdatedBy = actor;
                ext.UpdatedAtUtc = now;
            }

            processed++;
        }

        if (processed > 0)
            await _dbContext.SaveChangesAsync(ct);

        string message = processed == 0 ? "No se a Realizado Ninguna Accion" : $"Se Generaron <b>{processed}</b>";
        return Result<UserTrafficExpenseGenerationResultLegacyDto>.Success(
            new UserTrafficExpenseGenerationResultLegacyDto(processed, token, message));
    }
}
