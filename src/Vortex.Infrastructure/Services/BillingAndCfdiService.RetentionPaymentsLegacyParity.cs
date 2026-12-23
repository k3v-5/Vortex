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
    public async Task<Result<RetentionPaymentLegacyCatalogsDto>> GetRetentionLegacyCatalogsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetentionPaymentLegacyCatalogsDto>.Failure("Empresa requerida.");

        var shareholders = await _dbContext.CorporateShareholders.IgnoreQueryFilters().AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId)
            .OrderBy(s => s.FullName)
            .Select(s => new AutomaticReportCatalogItemDto(s.Id.ToString(), $"{s.FullName} ({s.Rfc})"))
            .ToListAsync(ct);

        var currentYear = DateTime.UtcNow.Year;
        var years = Enumerable.Range(currentYear - 5, 7)
            .Select(y => new AutomaticReportCatalogItemDto(y.ToString(), y.ToString()))
            .ToList();

        var periods = Enumerable.Range(1, 12)
            .Select(m => new AutomaticReportCatalogItemDto(m.ToString("00"), m.ToString("00")))
            .ToList();

        var catalogs = new RetentionPaymentLegacyCatalogsDto(
            [
                new AutomaticReportCatalogItemDto("01", "ISR"),
                new AutomaticReportCatalogItemDto("02", "IVA"),
                new AutomaticReportCatalogItemDto("03", "IEPS")
            ],
            [
                new AutomaticReportCatalogItemDto("01", "Pago definitivo"),
                new AutomaticReportCatalogItemDto("02", "Pago definitivo IVA"),
                new AutomaticReportCatalogItemDto("03", "Pago definitivo IEPS"),
                new AutomaticReportCatalogItemDto("04", "Pago provisional")
            ],
            [
                new AutomaticReportCatalogItemDto("01", "Proviene de CUFIN"),
                new AutomaticReportCatalogItemDto("02", "No proviene de CUFIN"),
                new AutomaticReportCatalogItemDto("03", "Reembolso o reducción de capital"),
                new AutomaticReportCatalogItemDto("06", "Proviene de CUFIN al 31 de diciembre 2013")
            ],
            [
                new AutomaticReportCatalogItemDto("Sociedad Nacional", "Sociedad Nacional"),
                new AutomaticReportCatalogItemDto("Sociedad Extranjera", "Sociedad Extranjera")
            ],
            periods,
            years,
            shareholders);

        return Result<RetentionPaymentLegacyCatalogsDto>.Success(catalogs);
    }

    public async Task<Result<RetentionPaymentLegacyDetailDto>> GetRetentionLegacyByIdAsync(
        int companyId,
        long id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (entity is null)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Retención no encontrada.");

        return await BuildRetentionLegacyDtoAsync(companyId, entity, string.Empty, ct);
    }

    public async Task<Result<RetentionPaymentLegacyDetailDto>> SaveRetentionHeaderLegacyAsync(
        int companyId,
        SaveRetentionHeaderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Empresa requerida.");
        if (request.ShareholderId <= 0)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Favor de Seleccionar un Accionista.");

        var shareholder = await _dbContext.CorporateShareholders.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == request.ShareholderId, ct);
        if (shareholder is null)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Accionista no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var isUpdate = request.Id.HasValue && request.Id.Value > 0;
        CfdiRetentionPayment? retention;

        if (isUpdate)
        {
            retention = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.Id!.Value, ct);
            if (retention is null)
                return Result<RetentionPaymentLegacyDetailDto>.Failure("Retención no encontrada.");
            if (!string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36)
                return Result<RetentionPaymentLegacyDetailDto>.Failure("La retención ya se encuentra timbrada y no puede modificarse.");
        }
        else
        {
            retention = new CfdiRetentionPayment
            {
                CompanyId = companyId,
                FolioInt = string.IsNullOrWhiteSpace(request.FolioInt)
                    ? $"RET-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}"
                    : request.FolioInt.Trim(),
                EstadoTimbrado = "Borrador",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CfdiRetentionPayments.Add(retention);
        }

        retention.FechaExpedicion = request.FechaExpedicion;
        retention.CveRetenc = string.IsNullOrWhiteSpace(request.CveRetenc) ? "14" : request.CveRetenc.Trim();
        retention.DescRetenc = string.IsNullOrWhiteSpace(request.DescRetenc) ? "Dividendos o utilidades distribuidas" : request.DescRetenc.Trim();
        retention.MesIni = request.MesIni;
        retention.MesFin = request.MesFin;
        retention.Ejercicio = request.Ejercicio;
        retention.RfcReceptor = shareholder.Rfc;
        retention.NombreReceptor = shareholder.FullName;
        retention.NacionalidadReceptor = shareholder.Nationality;
        retention.DomicilioFiscalReceptorCp = string.IsNullOrWhiteSpace(request.DomicilioFiscalReceptorCp)
            ? shareholder.PostalCode
            : request.DomicilioFiscalReceptorCp.Trim();
        retention.UpdatedBy = actor;
        retention.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.CfdiRetentionLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.CfdiRetentionPaymentId == retention.Id, ct);
        if (ext is null)
        {
            ext = new CfdiRetentionLegacyExtension
            {
                CompanyId = companyId,
                CfdiRetentionPaymentId = retention.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CfdiRetentionLegacyExtensions.Add(ext);
        }

        ext.ShareholderId = shareholder.Id;
        ext.ShareholderName = shareholder.FullName;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await BuildRetentionLegacyDtoAsync(companyId, retention, "Retención Guardada Correctamente.", ct);
    }

    private async Task<Result<RetentionPaymentLegacyDetailDto>> BuildRetentionLegacyDtoAsync(
        int companyId,
        CfdiRetentionPayment retention,
        string message,
        CancellationToken ct)
    {
        var ext = await _dbContext.CfdiRetentionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.CfdiRetentionPaymentId == retention.Id, ct);
        var details = await _dbContext.CfdiRetentionPaymentDetails.IgnoreQueryFilters().AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.CfdiRetentionPaymentId == retention.Id)
            .OrderBy(d => d.Id)
            .Select(d => new RetentionPaymentDetailLineDto(d.Id, d.BaseAmount, d.TaxTypeCode, d.WithheldAmount, d.PaymentTypeCode, d.Status))
            .ToListAsync(ct);
        var comp = await _dbContext.CfdiRetentionDividendComplements.IgnoreQueryFilters().AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.CfdiRetentionPaymentId == retention.Id)
            .Select(c => new RetentionDividendComplementDto(
                c.Id, c.DividendTypeCode, c.MexicanWithheldIsrAmount, c.ForeignWithheldIsrAmount,
                ext != null && ext.FromCufin, c.DistributionSocietyTypeCode, c.NationalCreditedIsrAmount,
                c.NationalAccumulableDividendAmount, c.Status))
            .FirstOrDefaultAsync(ct);

        var isStamped = !string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36;
        return Result<RetentionPaymentLegacyDetailDto>.Success(new RetentionPaymentLegacyDetailDto(
            retention.Id,
            companyId,
            retention.FolioInt,
            retention.UuidSat,
            isStamped,
            retention.FechaExpedicion,
            retention.CveRetenc,
            retention.DescRetenc,
            retention.MesIni,
            retention.MesFin,
            retention.Ejercicio,
            ext?.ShareholderId ?? 0,
            ext?.ShareholderName ?? retention.NombreReceptor,
            retention.RfcReceptor,
            retention.NombreReceptor,
            retention.DomicilioFiscalReceptorCp,
            retention.MontoTotOperacion,
            retention.MontoTotGrav,
            retention.MontoTotExent,
            retention.MontoTotRet,
            retention.EstadoTimbrado,
            ext?.PdfGeneratedUtc,
            ext?.PdfSha256,
            message,
            details,
            comp));
    }
}
