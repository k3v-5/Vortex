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

public partial class FleetMasterService
{
    // =========================================================================
    // L705: brwCasetasAutorizar.aspx (TollBoothExpenseAuthorizationRecords)
    // =========================================================================

    public async Task<Result<List<TollBoothExpenseAuthorizationItemLegacyDto>>> GetTollBoothExpenseAuthorizationsAsync(
        int companyId,
        int? tripLogId = null,
        string? authorizationStatus = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.TollBoothExpenseAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (tripLogId.HasValue && tripLogId.Value > 0)
            {
                query = query.Where(x => x.TripLogId == tripLogId.Value);
            }

            if (!string.IsNullOrWhiteSpace(authorizationStatus))
            {
                var term = authorizationStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.AuthorizationStatus.ToUpper() == term);
            }

            var list = await query
                .OrderBy(x => x.TripLogFolio)
                .Select(x => new TollBoothExpenseAuthorizationItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.TripLogId,
                    x.TripLogFolio,
                    x.TollBoothName,
                    x.TicketFolio,
                    x.NetAmount,
                    x.AuthorizationStatus,
                    x.RequestEmailRecipient,
                    x.AuthorizedBy,
                    x.AuthorizationDateUtc,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<TollBoothExpenseAuthorizationItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<TollBoothExpenseAuthorizationItemLegacyDto>>.Failure($"Error al consultar autorizaciones de caseta: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<TollBoothExpenseAuthorizationItemLegacyDto>> SaveTollBoothTicketFolioAsync(
        SaveTollBoothTicketFolioLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new SaveTollBoothTicketFolioLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<TollBoothExpenseAuthorizationItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var record = await _context.TollBoothExpenseAuthorizationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (record == null)
            {
                return Result<TollBoothExpenseAuthorizationItemLegacyDto>.Failure("Gasto de caseta no encontrado.", "NOT_FOUND");
            }

            record.TicketFolio = request.TicketFolio.Trim();
            record.NetAmount = request.NetAmount;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = request.User.Trim();

            await _context.SaveChangesAsync(ct);

            var dto = new TollBoothExpenseAuthorizationItemLegacyDto(
                record.Id,
                record.CompanyId,
                record.TripLogId,
                record.TripLogFolio,
                record.TollBoothName,
                record.TicketFolio,
                record.NetAmount,
                record.AuthorizationStatus,
                record.RequestEmailRecipient,
                record.AuthorizedBy,
                record.AuthorizationDateUtc,
                record.Notes,
                record.CreatedAtUtc,
                record.CreatedBy);

            return Result<TollBoothExpenseAuthorizationItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TollBoothExpenseAuthorizationItemLegacyDto>.Failure($"Error al guardar ticket de caseta: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> RequestTollBoothAuthorizationAsync(
        RequestTollBoothAuthorizationLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RequestTollBoothAuthorizationLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            // Validar que no existan tickets de caseta sin folio asignado en la bitácora
            bool hasEmptyTickets = await _context.TollBoothExpenseAuthorizationRecords
                .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripLogId == request.TripLogId && string.IsNullOrWhiteSpace(x.TicketFolio), ct);

            if (hasEmptyTickets)
            {
                return Result<bool>.Failure("Existen tickets de caseta sin folio asignado en la bitácora. Capture todos los folios antes de solicitar autorización.", "BUSINESS_RULE");
            }

            var records = await _context.TollBoothExpenseAuthorizationRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripLogId == request.TripLogId)
                .ToListAsync(ct);

            var now = DateTime.UtcNow;
            foreach (var rec in records)
            {
                rec.AuthorizationStatus = "SOLICITADO";
                rec.RequestEmailRecipient = request.RecipientEmail.Trim();
                rec.UpdatedAtUtc = now;
                rec.UpdatedBy = request.User.Trim();
            }

            if (records.Count > 0)
            {
                await _context.SaveChangesAsync(ct);
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al solicitar autorización de casetas: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
