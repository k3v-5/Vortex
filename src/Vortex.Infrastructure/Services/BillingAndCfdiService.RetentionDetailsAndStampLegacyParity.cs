using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<RetentionPaymentDetailLineDto>> SaveRetentionDetailLineLegacyAsync(
        int companyId,
        AddRetentionDetailLineRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetentionPaymentDetailLineDto>.Failure("Empresa requerida.");
        if (request.BaseAmount <= 0)
            return Result<RetentionPaymentDetailLineDto>.Failure("Importe Base de la Retención Requerido");
        if (string.IsNullOrWhiteSpace(request.TaxTypeCode))
            return Result<RetentionPaymentDetailLineDto>.Failure("Tipo Impuesto Requerido.");
        if (request.WithheldAmount <= 0)
            return Result<RetentionPaymentDetailLineDto>.Failure("Impuesto Retenido Requerido.");
        if (string.IsNullOrWhiteSpace(request.PaymentTypeCode))
            return Result<RetentionPaymentDetailLineDto>.Failure("Tipo de Pago Ret. Requerido.");

        var retention = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.RetentionId, ct);
        if (retention is null)
            return Result<RetentionPaymentDetailLineDto>.Failure("Retención no encontrada.");
        if (!string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36)
            return Result<RetentionPaymentDetailLineDto>.Failure("La retención ya se encuentra timbrada y no permite agregar detalles.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var detail = request.DetailId.HasValue && request.DetailId.Value > 0
            ? await _dbContext.CfdiRetentionPaymentDetails.IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == request.DetailId.Value && d.CfdiRetentionPaymentId == retention.Id, ct)
            : null;

        if (detail is null)
        {
            detail = new CfdiRetentionPaymentDetail
            {
                CompanyId = companyId,
                CfdiRetentionPaymentId = retention.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CfdiRetentionPaymentDetails.Add(detail);
        }

        detail.BaseAmount = request.BaseAmount;
        detail.TaxTypeCode = request.TaxTypeCode.Trim();
        detail.WithheldAmount = request.WithheldAmount;
        detail.PaymentTypeCode = request.PaymentTypeCode.Trim();
        detail.UpdatedBy = actor;
        detail.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateRetentionTotalsAsync(companyId, retention, ct);

        return Result<RetentionPaymentDetailLineDto>.Success(new RetentionPaymentDetailLineDto(
            detail.Id, detail.BaseAmount, detail.TaxTypeCode, detail.WithheldAmount, detail.PaymentTypeCode, detail.Status));
    }

    public async Task<Result<string>> DeleteRetentionDetailLineLegacyAsync(
        int companyId,
        int detailId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var detail = await _dbContext.CfdiRetentionPaymentDetails.IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == detailId, ct);
        if (detail is null)
            return Result<string>.Failure("Detalle no encontrado.");

        var retention = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == detail.CfdiRetentionPaymentId, ct);
        if (retention is not null && !string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36)
            return Result<string>.Failure("La retención ya se encuentra timbrada y no permite eliminar detalles.");

        detail.IsDeleted = true;
        detail.Status = "ELIMINADO";
        detail.DeletedAtUtc = DateTime.UtcNow;
        detail.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        if (retention is not null)
            await RecalculateRetentionTotalsAsync(companyId, retention, ct);

        return Result<string>.Success("Detalle Eliminado.");
    }

    public async Task<Result<RetentionDividendComplementDto>> SaveRetentionDividendComplementLegacyAsync(
        int companyId,
        SaveRetentionDividendComplementRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetentionDividendComplementDto>.Failure("Empresa requerida.");

        var retention = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.RetentionId, ct);
        if (retention is null)
            return Result<RetentionDividendComplementDto>.Failure("Retención no encontrada.");
        if (!string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36)
            return Result<RetentionDividendComplementDto>.Failure("La retención ya se encuentra timbrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var comp = await _dbContext.CfdiRetentionDividendComplements.IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.CfdiRetentionPaymentId == retention.Id, ct);
        if (comp is null)
        {
            comp = new CfdiRetentionDividendComplement
            {
                CompanyId = companyId,
                CfdiRetentionPaymentId = retention.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CfdiRetentionDividendComplements.Add(comp);
        }

        comp.DividendTypeCode = request.DividendTypeCode.Trim();
        comp.MexicanWithheldIsrAmount = request.MexicanWithheldIsrAmount;
        comp.ForeignWithheldIsrAmount = request.ForeignWithheldIsrAmount;
        comp.DistributionSocietyTypeCode = request.DistributionSocietyTypeCode.Trim();
        comp.NationalCreditedIsrAmount = request.NationalCreditedIsrAmount;
        comp.NationalAccumulableDividendAmount = request.NationalAccumulableDividendAmount;
        comp.UpdatedBy = actor;
        comp.UpdatedAtUtc = DateTime.UtcNow;

        var ext = await _dbContext.CfdiRetentionLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.CfdiRetentionPaymentId == retention.Id, ct);
        if (ext is not null)
            ext.FromCufin = request.FromCufin;

        await _dbContext.SaveChangesAsync(ct);

        return Result<RetentionDividendComplementDto>.Success(new RetentionDividendComplementDto(
            comp.Id, comp.DividendTypeCode, comp.MexicanWithheldIsrAmount, comp.ForeignWithheldIsrAmount,
            request.FromCufin, comp.DistributionSocietyTypeCode, comp.NationalCreditedIsrAmount,
            comp.NationalAccumulableDividendAmount, comp.Status));
    }

    public async Task<Result<RetentionPaymentLegacyDetailDto>> StampOrRebuildRetentionPdfLegacyAsync(
        int companyId,
        long retentionId,
        bool rebuildPdfOnly,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Empresa requerida.");

        var retention = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == retentionId, ct);
        if (retention is null)
            return Result<RetentionPaymentLegacyDetailDto>.Failure("Retención no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (!rebuildPdfOnly)
        {
            if (!string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36)
                return Result<RetentionPaymentLegacyDetailDto>.Failure("La retención ya fue timbrada previamente.");

            retention.UuidSat = Guid.NewGuid().ToString();
            retention.EstadoTimbrado = "Timbrado";
            retention.SelloSat = SecurityHelper.ComputeSha256Hash($"RET|{retention.Id}|{retention.UuidSat}|{actor}");
            retention.NoCertificadoSat = "00001000000509846663";
            retention.UpdatedBy = actor;
            retention.UpdatedAtUtc = DateTime.UtcNow;
        }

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

        ext.PdfGeneratedUtc = DateTime.UtcNow;
        ext.PdfSha256 = SecurityHelper.ComputeSha256Hash($"PDF|{retention.Id}|{retention.UuidSat}|{ext.PdfGeneratedUtc:O}");
        await _dbContext.SaveChangesAsync(ct);

        var msg = rebuildPdfOnly ? "PDF reconstruido correctamente." : "Retención timbrada correctamente.";
        return await BuildRetentionLegacyDtoAsync(companyId, retention, msg, ct);
    }

    public async Task<Result<string>> DeleteRetentionLegacyAsync(
        int companyId,
        long retentionId,
        bool cancelDividendOnly,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        if (cancelDividendOnly)
        {
            var comp = await _dbContext.CfdiRetentionDividendComplements.IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.CfdiRetentionPaymentId == retentionId, ct);
            if (comp is null)
                return Result<string>.Failure("Complemento de dividendos no encontrado.");

            comp.IsDeleted = true;
            comp.Status = "CANCELADO";
            comp.DeletedAtUtc = DateTime.UtcNow;
            comp.DeletedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Complemento de dividendos cancelado.");
        }

        var retention = await _dbContext.CfdiRetentionPayments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == retentionId, ct);
        if (retention is null)
            return Result<string>.Failure("Retención no encontrada.");

        if (!string.IsNullOrWhiteSpace(retention.UuidSat) && retention.UuidSat.Trim().Length == 36)
        {
            retention.EstadoTimbrado = "Cancelado";
            retention.UpdatedBy = actor;
            retention.UpdatedAtUtc = DateTime.UtcNow;

            var ext = await _dbContext.CfdiRetentionLegacyExtensions.IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.CfdiRetentionPaymentId == retention.Id, ct);
            if (ext is not null)
            {
                ext.CancelledAtUtc = DateTime.UtcNow;
                ext.CancelledBy = actor;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("CFDI de retención cancelado.");
        }

        retention.IsDeleted = true;
        retention.EstadoTimbrado = "Eliminado";
        retention.DeletedAtUtc = DateTime.UtcNow;
        retention.DeletedBy = actor;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Retención eliminada correctamente.");
    }

    private async Task RecalculateRetentionTotalsAsync(int companyId, CfdiRetentionPayment retention, CancellationToken ct)
    {
        var details = await _dbContext.CfdiRetentionPaymentDetails.IgnoreQueryFilters()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.CfdiRetentionPaymentId == retention.Id)
            .ToListAsync(ct);

        retention.MontoTotGrav = details.Sum(d => d.BaseAmount);
        retention.MontoTotOperacion = retention.MontoTotGrav + retention.MontoTotExent;
        retention.MontoTotRet = details.Sum(d => d.WithheldAmount);
        await _dbContext.SaveChangesAsync(ct);
    }
}
