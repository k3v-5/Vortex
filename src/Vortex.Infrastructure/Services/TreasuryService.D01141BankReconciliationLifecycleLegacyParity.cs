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

public partial class TreasuryService
{
    private static readonly string[] RequiredReconciliationDocTypes = ["CARATULA", "ANEXO1", "ANEXO2", "ANEXO3", "ANEXO4"];

    public async Task<Result<List<LegacyBankReconciliationAccountItemDto>>> GetReconciliationBankAccountsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<LegacyBankReconciliationAccountItemDto>>.Failure("CompanyId inválido.", "VALIDATION_ERROR");

        var accounts = await _context.BankAccounts
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.IsActive && a.CompanyId == companyId)
            .OrderBy(a => a.BankName)
            .ThenBy(a => a.AccountNumber)
            .ToListAsync(ct);

        var dtos = accounts.Select(a => new LegacyBankReconciliationAccountItemDto(
            a.Id,
            a.CompanyId,
            a.BankName,
            a.AccountNumber,
            a.Alias,
            $"{a.AccountNumber} - {a.BankName} ({a.Currency})")).ToList();

        return Result<List<LegacyBankReconciliationAccountItemDto>>.Success(dtos);
    }

    public async Task<Result<LegacyBankReconciliationHeaderStateDto>> UpsertLegacyBankReconciliationHeaderAsync(
        UpsertLegacyBankReconciliationHeaderRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertLegacyBankReconciliationHeaderRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var account = await _context.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == request.CompanyId && a.Id == request.BankAccountId, ct);
        if (account == null)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure("Cuenta bancaria no encontrada.", "NOT_FOUND");

        var typeNorm = request.ConciliationType.Trim().ToUpperInvariant();
        var typeTag = typeNorm == "TEMPORAL" ? "TEM" : "DEF";
        var canonicalFolio = $"CONC-{typeTag}-{request.PeriodYear}-{request.PeriodMonth:D2}-B{request.BankAccountId}";
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        BankReconciliationRecord entity;
        if (request.Id <= 0)
        {
            var duplicateExists = await _context.BankReconciliationRecords
                .AsNoTracking()
                .AnyAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Folio == canonicalFolio, ct);

            if (duplicateExists)
            {
                return Result<LegacyBankReconciliationHeaderStateDto>.Failure(
                    "Verificar los datos actuales con las conciliaciones registradas (ya existe una conciliación para esta cuenta, periodo y tipo).",
                    "CONFLICT");
            }

            entity = new BankReconciliationRecord
            {
                CompanyId = request.CompanyId,
                Folio = canonicalFolio,
                BankAccountId = request.BankAccountId,
                BankAccountAlias = $"{account.BankName} {account.AccountNumber}",
                PeriodYear = request.PeriodYear,
                PeriodMonth = request.PeriodMonth,
                PeriodStartDateUtc = request.PeriodStartDateUtc,
                PeriodEndDateUtc = request.PeriodEndDateUtc,
                TotalStatementItemsCount = request.StatementRecordCount,
                PendingItemsCount = request.StatementRecordCount,
                FinalStatementBalance = request.StatementClosingBalance,
                FinalBookBalance = account.CurrentBalance,
                DifferenceAmount = request.StatementClosingBalance - account.CurrentBalance,
                Status = "ABIERTA",
                AuditNotes = $"TIPO:{typeNorm}",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.BankReconciliationRecords.Add(entity);
        }
        else
        {
            var existing = await _context.BankReconciliationRecords
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.Id, ct);
            if (existing == null)
                return Result<LegacyBankReconciliationHeaderStateDto>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

            if (existing.Status == "CERRADA")
                return Result<LegacyBankReconciliationHeaderStateDto>.Failure("No se puede modificar una conciliación cerrada.", "CONCILIACION_CERRADA");

            existing.TotalStatementItemsCount = request.StatementRecordCount;
            existing.FinalStatementBalance = request.StatementClosingBalance;
            existing.DifferenceAmount = request.StatementClosingBalance - existing.FinalBookBalance;
            existing.UpdatedAtUtc = nowUtc;
            existing.UpdatedBy = actor;
            entity = existing;
        }

        await _context.SaveChangesAsync(ct);
        return await BuildHeaderStateDtoAsync(entity, ct);
    }

    public async Task<Result<LegacyBankReconciliationHeaderStateDto>> GetLegacyBankReconciliationStateAsync(
        int companyId,
        int bankReconciliationRecordId,
        CancellationToken ct = default)
    {
        var record = await _context.BankReconciliationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == bankReconciliationRecordId, ct);
        if (record == null)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        return await BuildHeaderStateDtoAsync(record, ct);
    }

    public async Task<Result<LegacyBankReconciliationDossierDocDto>> AttachBankReconciliationDossierDocAsync(
        AttachBankReconciliationDossierDocRequest request,
        CancellationToken ct = default)
    {
        var val = await new AttachBankReconciliationDossierDocRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LegacyBankReconciliationDossierDocDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var recordExists = await _context.BankReconciliationRecords
            .AsNoTracking()
            .AnyAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (!recordExists)
            return Result<LegacyBankReconciliationDossierDocDto>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        var docTypeNorm = request.DocumentType.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var existing = await _context.BankReconciliationDossierDocumentRecords
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == request.CompanyId &&
                d.BankReconciliationRecordId == request.BankReconciliationRecordId && d.DocumentType == docTypeNorm, ct);

        if (existing == null)
        {
            existing = new BankReconciliationDossierDocumentRecord
            {
                CompanyId = request.CompanyId,
                BankReconciliationRecordId = request.BankReconciliationRecordId,
                DocumentType = docTypeNorm,
                DocumentTitle = request.DocumentTitle.Trim(),
                FileChecksumSha256 = request.FileChecksumSha256.Trim(),
                DocumentSizeBytes = request.DocumentSizeBytes,
                Status = "ACTIVO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.BankReconciliationDossierDocumentRecords.Add(existing);
        }
        else
        {
            existing.DocumentTitle = request.DocumentTitle.Trim();
            existing.FileChecksumSha256 = request.FileChecksumSha256.Trim();
            existing.DocumentSizeBytes = request.DocumentSizeBytes;
            existing.UpdatedAtUtc = nowUtc;
            existing.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);

        return Result<LegacyBankReconciliationDossierDocDto>.Success(
            new LegacyBankReconciliationDossierDocDto(
                existing.Id,
                existing.CompanyId,
                existing.BankReconciliationRecordId,
                existing.DocumentType,
                existing.DocumentTitle,
                existing.FileChecksumSha256,
                existing.DocumentSizeBytes,
                existing.Status,
                existing.CreatedAtUtc));
    }

    public async Task<Result<LegacyBankReconciliationHeaderStateDto>> CloseLegacyBankReconciliationAsync(
        BankReconciliationActionByIdRequest request,
        CancellationToken ct = default)
    {
        var val = await new BankReconciliationActionByIdRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        // Paridad stp_ConciliacionBancaria_validaDoctos
        var attachedTypes = await _context.BankReconciliationDossierDocumentRecords
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == request.CompanyId && d.BankReconciliationRecordId == record.Id)
            .Select(d => d.DocumentType)
            .ToListAsync(ct);

        var missing = RequiredReconciliationDocTypes.Where(req => !attachedTypes.Contains(req)).ToList();
        if (missing.Count > 0)
        {
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure(
                $"Conciliacion no cerrada: faltan documentos obligatorios ({string.Join(", ", missing)}).",
                "MISSING_DOSSIER_DOCUMENTS");
        }

        record.Status = "CERRADA";
        record.ClosedAtUtc = DateTime.UtcNow;
        record.ClosedBy = request.User.Trim();
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return await BuildHeaderStateDtoAsync(record, ct);
    }

    public async Task<Result<LegacyBankReconciliationHeaderStateDto>> ReopenLegacyBankReconciliationAsync(
        BankReconciliationActionByIdRequest request,
        CancellationToken ct = default)
    {
        var val = await new BankReconciliationActionByIdRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<LegacyBankReconciliationHeaderStateDto>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        record.Status = "ABIERTA";
        record.ClosedAtUtc = null;
        record.ClosedBy = string.Empty;
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return await BuildHeaderStateDtoAsync(record, ct);
    }

    public async Task<Result<int>> ClearLegacyBankReconciliationMatchesAsync(
        BankReconciliationActionByIdRequest request,
        CancellationToken ct = default)
    {
        var val = await new BankReconciliationActionByIdRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<int>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        if (record.Status == "CERRADA")
            return Result<int>.Failure("la conciliación se encuentra cerrada.", "CONCILIACION_CERRADA");

        var matches = await _context.BankReconciliationMatches
            .Where(m => !m.IsDeleted && m.BankReconciliationRecordId == record.Id)
            .ToListAsync(ct);

        var stmtItems = await _context.BankStatementItems
            .Where(s => !s.IsDeleted && s.CompanyId == request.CompanyId && s.BankReconciliationRecordId == record.Id)
            .ToListAsync(ct);

        var movIds = stmtItems.Where(s => s.MatchedBankMovementId.HasValue).Select(s => s.MatchedBankMovementId!.Value).Distinct().ToList();
        var movements = movIds.Count == 0
            ? new List<BankMovement>()
            : await _context.BankMovements.Where(m => movIds.Contains(m.Id)).ToListAsync(ct);

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        foreach (var match in matches)
        {
            match.IsDeleted = true;
            match.DeletedAtUtc = nowUtc;
            match.DeletedBy = actor;
        }

        foreach (var item in stmtItems)
        {
            item.Status = "PENDIENTE";
            item.MatchedBankMovementId = null;
            item.MatchedAtUtc = null;
            item.MatchedBy = string.Empty;
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }

        foreach (var mov in movements)
        {
            mov.Status = "REGISTRADO";
            mov.UpdatedAtUtc = nowUtc;
            mov.UpdatedBy = actor;
        }

        record.ReconciledItemsCount = 0;
        record.PendingItemsCount = stmtItems.Count;
        record.ReconciledDebitsAmount = 0m;
        record.ReconciledCreditsAmount = 0m;
        record.UpdatedAtUtc = nowUtc;
        record.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(matches.Count);
    }

    public async Task<Result<bool>> DeleteLegacyBankReconciliationAsync(
        BankReconciliationActionByIdRequest request,
        CancellationToken ct = default)
    {
        var val = await new BankReconciliationActionByIdRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _context.BankReconciliationRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.BankReconciliationRecordId, ct);
        if (record == null)
            return Result<bool>.Failure("Conciliación bancaria no encontrada.", "NOT_FOUND");

        if (record.Status == "CERRADA")
            return Result<bool>.Failure("la conciliación se encuentra cerrada.", "CONCILIACION_CERRADA");

        var clearRes = await ClearLegacyBankReconciliationMatchesAsync(request, ct);
        if (!clearRes.IsSuccess)
            return Result<bool>.Failure(clearRes.Error!, clearRes.ErrorCode);

        record.IsDeleted = true;
        record.Status = "ELIMINADA";
        record.DeletedAtUtc = DateTime.UtcNow;
        record.DeletedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
