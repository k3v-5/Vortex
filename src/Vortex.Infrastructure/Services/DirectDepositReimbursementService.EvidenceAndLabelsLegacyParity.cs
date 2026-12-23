using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DirectDepositReimbursementService
{
    public async Task<Result<IReadOnlyList<DirectDepositEvidenceDto>>> ListDirectDepositEvidencesLegacyAsync(
        int directDepositRequestId,
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.DirectDepositEvidenceFiles
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.DirectDepositRequestId == directDepositRequestId && !x.IsDeleted)
            .OrderByDescending(x => x.Id)
            .Select(x => new DirectDepositEvidenceDto(
                x.Id,
                x.CompanyId,
                x.DirectDepositRequestId,
                x.FileName,
                x.ContentType,
                x.FileExtension,
                x.FileSizeBytes,
                x.Description,
                x.CreatedAtUtc,
                x.CreatedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DirectDepositEvidenceDto>>.Success(items);
    }

    public async Task<Result<DirectDepositEvidenceDto>> UploadDirectDepositEvidenceLegacyAsync(
        UploadDirectDepositEvidenceLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.DirectDepositRequestId <= 0 || string.IsNullOrWhiteSpace(request.FileName))
            return Result<DirectDepositEvidenceDto>.Failure("Solicitud y nombre de archivo son obligatorios.");

        var parentExists = await _dbContext.DirectDepositRequests
            .AsNoTracking()
            .AnyAsync(d => d.Id == request.DirectDepositRequestId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (!parentExists)
            return Result<DirectDepositEvidenceDto>.Failure("La solicitud de depósito directo no existe.");

        byte[] contentBytes = Array.Empty<byte>();
        if (!string.IsNullOrWhiteSpace(request.FileBase64))
        {
            try
            {
                contentBytes = Convert.FromBase64String(request.FileBase64);
            }
            catch (FormatException)
            {
                return Result<DirectDepositEvidenceDto>.Failure("El contenido base64 de la evidencia es inválido.");
            }
        }

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var fileName = request.FileName.Trim();
        var ext = Path.GetExtension(fileName);

        var evidence = new DirectDepositEvidenceFile
        {
            CompanyId = companyId,
            DirectDepositRequestId = request.DirectDepositRequestId,
            FileName = fileName,
            ContentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/pdf" : request.ContentType.Trim(),
            FileExtension = ext,
            FileSizeBytes = contentBytes.Length,
            FileContentBytes = contentBytes,
            StoragePath = request.StoragePath?.Trim() ?? string.Empty,
            Description = request.Description?.Trim() ?? string.Empty,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = normalizedUser
        };

        _dbContext.DirectDepositEvidenceFiles.Add(evidence);
        await _dbContext.SaveChangesAsync(ct);

        return Result<DirectDepositEvidenceDto>.Success(new DirectDepositEvidenceDto(
            evidence.Id,
            evidence.CompanyId,
            evidence.DirectDepositRequestId,
            evidence.FileName,
            evidence.ContentType,
            evidence.FileExtension,
            evidence.FileSizeBytes,
            evidence.Description,
            evidence.CreatedAtUtc,
            evidence.CreatedBy));
    }

    public async Task<Result<string>> DeleteDirectDepositEvidenceLegacyAsync(
        int evidenceId,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var evidence = await _dbContext.DirectDepositEvidenceFiles
            .FirstOrDefaultAsync(x => x.Id == evidenceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (evidence is null)
            return Result<string>.Failure("Evidencia de depósito directo no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        evidence.Status = "ELIMINADO";
        evidence.IsDeleted = true;
        evidence.DeletedAtUtc = DateTime.UtcNow;
        evidence.DeletedBy = normalizedUser;
        evidence.UpdatedAtUtc = DateTime.UtcNow;
        evidence.UpdatedBy = normalizedUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Evidencia eliminada correctamente.");
    }

    public async Task<Result<IReadOnlyList<DirectDepositLabelPrintDto>>> ListDirectDepositLabelPrintHistoryLegacyAsync(
        int directDepositRequestId,
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.DirectDepositLabelPrintHistories
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.DirectDepositRequestId == directDepositRequestId && !x.IsDeleted)
            .OrderByDescending(x => x.PrintedAtUtc)
            .Select(x => new DirectDepositLabelPrintDto(
                x.Id,
                x.CompanyId,
                x.DirectDepositRequestId,
                x.BankAccountId,
                x.CheckNumber,
                x.LabelFormatName,
                x.PrintedBy,
                x.PrintedAtUtc,
                x.Comments))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DirectDepositLabelPrintDto>>.Success(items);
    }

    public async Task<Result<DirectDepositLabelPrintDto>> RecordDirectDepositLabelPrintLegacyAsync(
        RecordDirectDepositLabelPrintRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.DirectDepositRequestId <= 0)
            return Result<DirectDepositLabelPrintDto>.Failure("CompanyId y DirectDepositRequestId son obligatorios.");

        var parentExists = await _dbContext.DirectDepositRequests
            .AsNoTracking()
            .AnyAsync(d => d.Id == request.DirectDepositRequestId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (!parentExists)
            return Result<DirectDepositLabelPrintDto>.Failure("Solicitud de depósito directo no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var log = new DirectDepositLabelPrintHistory
        {
            CompanyId = companyId,
            DirectDepositRequestId = request.DirectDepositRequestId,
            BankAccountId = request.BankAccountId,
            CheckNumber = request.CheckNumber,
            LabelFormatName = string.IsNullOrWhiteSpace(request.LabelFormatName) ? "FORMATO-STD" : request.LabelFormatName.Trim(),
            PrintedBy = normalizedUser,
            PrintedAtUtc = DateTime.UtcNow,
            Comments = request.Comments?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = normalizedUser
        };

        _dbContext.DirectDepositLabelPrintHistories.Add(log);
        await _dbContext.SaveChangesAsync(ct);

        return Result<DirectDepositLabelPrintDto>.Success(new DirectDepositLabelPrintDto(
            log.Id,
            log.CompanyId,
            log.DirectDepositRequestId,
            log.BankAccountId,
            log.CheckNumber,
            log.LabelFormatName,
            log.PrintedBy,
            log.PrintedAtUtc,
            log.Comments));
    }
}
