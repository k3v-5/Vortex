using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    private const int MaxSeriesLogoBytes = 5 * 1024 * 1024;

    public async Task<Result<DocumentFolioSeriesLogoLegacyDto>> GetDocumentSeriesLogoLegacyAsync(
        int companyId,
        int seriesId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("Empresa requerida.");

        var logo = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.DocumentFolioSeriesId == seriesId && !l.IsDeleted && l.Status == "ACTIVO", ct);

        if (logo == null)
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("Logotipo de serie no encontrado.", "NOT_FOUND");

        return Result<DocumentFolioSeriesLogoLegacyDto>.Success(MapLogoDto(logo));
    }

    public async Task<Result<DocumentFolioSeriesLogoLegacyDto>> SaveDocumentSeriesLogoLegacyAsync(
        int seriesId,
        SaveDocumentFolioSeriesLogoLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("Empresa requerida.");

        var seriesExists = await _dbContext.DocumentFolioSeries
            .IgnoreQueryFilters()
            .AnyAsync(s => s.CompanyId == request.CompanyId && s.Id == seriesId && !s.IsDeleted && s.Status == "ACTIVO", ct);

        if (!seriesExists)
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("Serie documental no encontrada.", "NOT_FOUND");

        if (string.IsNullOrWhiteSpace(request.LogoBase64))
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("El contenido binario del logotipo es requerido.");

        var buffer = new byte[(request.LogoBase64.Length * 3 + 3) / 4];
        if (!Convert.TryFromBase64String(request.LogoBase64.Trim(), buffer, out var bytesWritten) || bytesWritten <= 0)
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("Logotipo base64 inválido.");

        if (bytesWritten > MaxSeriesLogoBytes)
            return Result<DocumentFolioSeriesLogoLegacyDto>.Failure("El logotipo excede el límite máximo de 5 MB.");

        var bytes = buffer[..bytesWritten];
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var fileName = string.IsNullOrWhiteSpace(request.FileName) ? "logo.jpg" : request.FileName.Trim();
        var contentType = string.IsNullOrWhiteSpace(request.ContentType) ? "image/jpeg" : request.ContentType.Trim();

        var existing = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.CompanyId == request.CompanyId && l.DocumentFolioSeriesId == seriesId && !l.IsDeleted, ct);

        if (existing != null)
        {
            existing.FileName = fileName;
            existing.ContentType = contentType;
            existing.LogoBytes = bytes;
            existing.FileSizeBytes = bytes.Length;
            existing.Status = "ACTIVO";
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            existing = new DocumentFolioSeriesLogo
            {
                CompanyId = request.CompanyId,
                DocumentFolioSeriesId = seriesId,
                FileName = fileName,
                ContentType = contentType,
                LogoBytes = bytes,
                FileSizeBytes = bytes.Length,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _dbContext.DocumentFolioSeriesLogos.AddAsync(existing, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<DocumentFolioSeriesLogoLegacyDto>.Success(MapLogoDto(existing));
    }

    public async Task<Result<string>> DeleteDocumentSeriesLogoLegacyAsync(
        int companyId,
        int seriesId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var logo = await _dbContext.DocumentFolioSeriesLogos
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.DocumentFolioSeriesId == seriesId && !l.IsDeleted && l.Status == "ACTIVO", ct);

        if (logo == null)
            return Result<string>.Failure("No existe un logotipo activo vinculado a esta serie.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        logo.Status = "ELIMINADO";
        logo.IsDeleted = true;
        logo.DeletedBy = actor;
        logo.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Relación de logotipo eliminada correctamente.");
    }

    private static DocumentFolioSeriesLogoLegacyDto MapLogoDto(DocumentFolioSeriesLogo l) => new(
        l.Id,
        l.DocumentFolioSeriesId,
        l.CompanyId,
        l.FileName,
        l.ContentType,
        l.FileSizeBytes,
        Convert.ToBase64String(l.LogoBytes),
        l.Status);
}
