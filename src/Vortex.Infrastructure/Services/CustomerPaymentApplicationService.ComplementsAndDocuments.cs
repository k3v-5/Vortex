using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<IReadOnlyList<CfdiPaymentComplementRepDto>>> GetPaymentComplementsAsync(
        int? companyId = null,
        string? estatus = null,
        string? search = null,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId ?? _context.CurrentCompanyId;
            var query = _context.CfdiPaymentComplementReps
                .Include(c => c.DocumentosRelacionados)
                .AsNoTracking()
                .AsQueryable();

            if (targetCompanyId > 0)
                query = query.Where(c => c.CompanyId == targetCompanyId);

            if (!string.IsNullOrWhiteSpace(estatus))
                query = query.Where(c => c.EstatusTimbrado == estatus);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c =>
                    c.Folio.ToLower().Contains(s) ||
                    c.NombreReceptor.ToLower().Contains(s) ||
                    (c.UuidSat != null && c.UuidSat.ToLower().Contains(s)));
            }

            var list = await query
                .OrderByDescending(c => c.FechaEmision)
                .Select(c => MapComplementToDto(c))
                .ToListAsync(ct);

            return Result<IReadOnlyList<CfdiPaymentComplementRepDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo complementos REP 2.0");
            return Result<IReadOnlyList<CfdiPaymentComplementRepDto>>.Failure($"Error al consultar complementos REP: {ex.Message}");
        }
    }

    public async Task<Result<CfdiPaymentComplementRepDto>> GetPaymentComplementByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var comp = await _context.CfdiPaymentComplementReps
                .Include(c => c.DocumentosRelacionados)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            if (comp == null)
                return Result<CfdiPaymentComplementRepDto>.Failure($"No se encontró el complemento REP con ID {id}.");

            return Result<CfdiPaymentComplementRepDto>.Success(MapComplementToDto(comp));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo complemento REP {Id}", id);
            return Result<CfdiPaymentComplementRepDto>.Failure($"Error al consultar complemento REP: {ex.Message}");
        }
    }

    public async Task<Result<CfdiPaymentComplementRepDto>> GeneratePaymentComplementAsync(
        GeneratePaymentComplementRepRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await _repValidator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<CfdiPaymentComplementRepDto>.Failure(string.Join(" | ", valResult.Errors.Select(e => e.ErrorMessage)));

            var app = await _context.CustomerPaymentApplicationRecords
                .Include(a => a.Partidas)
                .Include(a => a.Deposito)
                .FirstOrDefaultAsync(a => a.Id == request.AplicacionId, ct);

            if (app == null)
                return Result<CfdiPaymentComplementRepDto>.Failure($"No se encontró la aplicación de pago con ID {request.AplicacionId}.");

            if (app.Estatus == "Cancelado")
                return Result<CfdiPaymentComplementRepDto>.Failure("No se puede generar un complemento REP sobre una aplicación de pago cancelada.");

            var existingRep = await _context.CfdiPaymentComplementReps
                .FirstOrDefaultAsync(c => c.AplicacionId == request.AplicacionId && c.EstatusTimbrado != "CanceladoSat", ct);

            if (existingRep != null)
                return Result<CfdiPaymentComplementRepDto>.Failure($"Ya existe un complemento REP ({existingRep.Folio}) asociado a esta aplicación de pago.");

            var policy = GetPolicy(companyId);

            var fechaPago = app.Deposito?.FechaDeposito ?? app.FechaAplicacion;
            var diasTranscurridos = (DateTime.UtcNow - fechaPago).TotalDays;
            if (policy.RequiresStrictSpeiTracking && diasTranscurridos > policy.MaximumDaysToStampRep)
            {
                return Result<CfdiPaymentComplementRepDto>.Failure(
                    $"Para {policy.TenantName}, se ha superado el plazo perentorio de timbrado REP 2.0 ({policy.MaximumDaysToStampRep} días). Contacte a la Gerencia Fiscal.");
            }

            var nextCount = await _context.CfdiPaymentComplementReps.CountAsync(c => c.CompanyId == companyId, ct) + 1;
            var folio = $"{request.Serie}-{DateTime.UtcNow:yyyyMM}-{nextCount:D4}";
            var uuidSat = Guid.NewGuid().ToString().ToUpperInvariant();

            var totalBaseIva16 = app.Partidas.Sum(p => p.BaseIva16);
            var totalIva16 = app.Partidas.Sum(p => p.ImporteIva16);
            var totalRetIva = app.Partidas.Sum(p => p.RetencionIva4);

            var complement = new CfdiPaymentComplementRep
            {
                CompanyId = companyId,
                DepositoId = app.DepositoId,
                AplicacionId = app.Id,
                Serie = request.Serie,
                Folio = folio,
                FechaEmision = DateTime.UtcNow,
                FechaPago = fechaPago,
                FormaPagoSat = request.FormaPagoSat,
                MonedaPago = request.MonedaPago,
                TipoCambioPago = request.TipoCambioPago,
                MontoTotal = app.MontoTotalAplicado,
                RfcEmisor = policy.TenantRfc,
                NombreEmisor = policy.TenantName,
                RegimenFiscalEmisor = "601",
                CodigoPostalEmisor = "64000",
                BeneficiarioId = app.BeneficiarioId,
                RfcReceptor = "XAXX010101000",
                NombreReceptor = app.ClienteNombre,
                DomicilioFiscalReceptor = "64000",
                RegimenFiscalReceptor = "601",
                UsoCfdi = "CP01",
                CtaOrdenanteRfc = request.CtaOrdenanteRfc,
                CtaOrdenanteBanco = request.CtaOrdenanteBanco,
                CtaOrdenanteCuenta = request.CtaOrdenanteCuenta,
                CtaBeneficiarioRfc = request.CtaBeneficiarioRfc,
                CtaBeneficiarioCuenta = request.CtaBeneficiarioCuenta,
                ClaveRastreoSpei = request.ClaveRastreoSpei ?? app.Deposito?.ClaveRastreo,
                UuidSat = uuidSat,
                FechaTimbradoSat = DateTime.UtcNow,
                SelloDigitalSat = Convert.ToBase64String(Encoding.UTF8.GetBytes($"SELLO_SAT_{uuidSat}_{DateTime.UtcNow.Ticks}")),
                NoCertificadoSat = "30001000000500003416",
                CadenaOriginalSat = $"||4.0|REP|{uuidSat}|{DateTime.UtcNow:s}|{app.MontoTotalAplicado}|MXN|03||",
                EstatusTimbrado = "Timbrado",
                TotalTrasladosBaseIva16 = totalBaseIva16,
                TotalTrasladosIva16 = totalIva16,
                TotalRetencionesIva = totalRetIva,
                TotalRetencionesIsr = 0m,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            foreach (var p in app.Partidas)
            {
                var docRel = new PaymentComplementDoctoRelacionado
                {
                    IdDocumentoDR = string.IsNullOrWhiteSpace(p.UuidFactura) ? Guid.NewGuid().ToString().ToUpper() : p.UuidFactura,
                    SerieDR = p.SerieDR,
                    FolioDR = p.FolioDR,
                    MonedaDR = p.MonedaDR,
                    EquivalenciaDR = p.EquivalenciaDR,
                    NumParcialidad = p.NumParcialidad,
                    ImpSaldoAnt = p.ImpSaldoAnt,
                    ImpPagado = p.ImpPagado,
                    ImpSaldoInsoluto = p.ImpSaldoInsoluto,
                    ObjetoImpDR = p.ObjetoImpDR,
                    BaseIva16DR = p.BaseIva16,
                    ImporteIva16DR = p.ImporteIva16,
                    RetencionIvaDR = p.RetencionIva4,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                complement.DocumentosRelacionados.Add(docRel);
            }

            app.Estatus = "Timbrado";
            app.UpdatedAtUtc = DateTime.UtcNow;
            app.UpdatedBy = user;

            _context.CfdiPaymentComplementReps.Add(complement);
            await _context.SaveChangesAsync(ct);

            var digest = policy.ComputeAuditDigest("CfdiPaymentComplementRep", complement.Id, "TIMBRAR_REP", JsonSerializer.Serialize(new { complement.Folio, complement.UuidSat, complement.MontoTotal }));
            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "CfdiPaymentComplementRep",
                EntidadId = complement.Id,
                Accion = "TIMBRAR_REP",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { complement.Folio, complement.UuidSat, complement.MontoTotal, complement.FechaTimbradoSat }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);

            return Result<CfdiPaymentComplementRepDto>.Success(MapComplementToDto(complement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando complemento REP 2.0 para aplicación {AplicacionId}", request.AplicacionId);
            return Result<CfdiPaymentComplementRepDto>.Failure($"Error al timbrar complemento REP: {ex.Message}");
        }
    }

    public async Task<Result<bool>> CancelPaymentComplementAsync(
        CancelPaymentComplementRepRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var comp = await _context.CfdiPaymentComplementReps.FirstOrDefaultAsync(c => c.Id == request.ComplementoId, ct);
            if (comp == null)
                return Result<bool>.Failure($"No se encontró el complemento REP con ID {request.ComplementoId}.");

            if (comp.EstatusTimbrado == "CanceladoSat")
                return Result<bool>.Failure("El comprobante fiscal ya se encuentra cancelado ante el SAT.");

            if (request.MotivoCancelacionSat == "01" && string.IsNullOrWhiteSpace(request.FolioSustitucionUuid))
            {
                return Result<bool>.Failure("Para motivo de cancelación '01' (Comprobante emitido con errores con relación) es mandatorio el UUID de sustitución.");
            }

            comp.EstatusTimbrado = "CanceladoSat";
            comp.AcuseCancelacion = $"ACUSE_SAT_CANCELACION_{comp.UuidSat}_{DateTime.UtcNow:yyyyMMddHHmmss}_MOTIVO_{request.MotivoCancelacionSat}";
            comp.UpdatedAtUtc = DateTime.UtcNow;
            comp.UpdatedBy = user;

            var policy = GetPolicy(companyId);
            var digest = policy.ComputeAuditDigest("CfdiPaymentComplementRep", comp.Id, "CANCELAR_REP", JsonSerializer.Serialize(new { comp.Folio, comp.UuidSat, request.MotivoCancelacionSat, request.FolioSustitucionUuid }));

            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "CfdiPaymentComplementRep",
                EntidadId = comp.Id,
                Accion = "CANCELAR_REP",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { comp.Folio, comp.UuidSat, request.MotivoCancelacionSat, request.FolioSustitucionUuid }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelando complemento REP {Id}", request.ComplementoId);
            return Result<bool>.Failure($"Error al cancelar complemento REP: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DepositDocumentAttachmentDto>>> GetDepositDocumentsAsync(
        int depositoId,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var list = await _context.DepositDocumentAttachments
                .AsNoTracking()
                .Where(d => d.DepositoId == depositoId && d.CompanyId == companyId)
                .OrderByDescending(d => d.CreatedAtUtc)
                .Select(d => new DepositDocumentAttachmentDto(
                    d.Id,
                    d.DepositoId,
                    d.CompanyId,
                    d.TipoDocumento,
                    d.NombreArchivo,
                    d.ContentType,
                    d.TamanoBytes,
                    d.StoragePath,
                    d.HashSha256,
                    d.Notas,
                    d.CreatedAtUtc,
                    d.CreatedBy
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<DepositDocumentAttachmentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo documentos de depósito {DepositoId}", depositoId);
            return Result<IReadOnlyList<DepositDocumentAttachmentDto>>.Failure($"Error al consultar documentos de depósito: {ex.Message}");
        }
    }

    public async Task<Result<DepositDocumentAttachmentDto>> AttachDepositDocumentAsync(
        AttachDepositAttachmentRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var deposit = await _context.CustomerBankDepositRecords.FirstOrDefaultAsync(d => d.Id == request.DepositoId, ct);
            if (deposit == null)
                return Result<DepositDocumentAttachmentDto>.Failure($"No se encontró el depósito con ID {request.DepositoId}.");

            var rawHash = $"{deposit.Id}:{request.NombreArchivo}:{DateTime.UtcNow.Ticks}";
                        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(rawHash);

            var doc = new DepositDocumentAttachment
            {
                DepositoId = request.DepositoId,
                CompanyId = companyId,
                TipoDocumento = request.TipoDocumento,
                NombreArchivo = request.NombreArchivo.Trim(),
                ContentType = request.ContentType,
                TamanoBytes = request.TamanoBytes,
                StoragePath = request.StoragePath,
                HashSha256 = hash,
                Notas = request.Notas,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _context.DepositDocumentAttachments.Add(doc);
            await _context.SaveChangesAsync(ct);

            var policy = GetPolicy(companyId);
            var digest = policy.ComputeAuditDigest("DepositDocumentAttachment", doc.Id, "ADJUNTAR_DOCUMENTO", JsonSerializer.Serialize(new { doc.NombreArchivo, doc.HashSha256 }));

            _context.CustomerPaymentAuditLogs.Add(new CustomerPaymentAuditLog
            {
                CompanyId = companyId,
                Entidad = "DepositDocumentAttachment",
                EntidadId = doc.Id,
                Accion = "ADJUNTAR_DOCUMENTO",
                Usuario = user,
                DetalleJson = JsonSerializer.Serialize(new { doc.NombreArchivo, doc.TipoDocumento, doc.HashSha256 }),
                DigestSha256 = digest,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync(ct);

            var dto = new DepositDocumentAttachmentDto(
                doc.Id,
                doc.DepositoId,
                doc.CompanyId,
                doc.TipoDocumento,
                doc.NombreArchivo,
                doc.ContentType,
                doc.TamanoBytes,
                doc.StoragePath,
                doc.HashSha256,
                doc.Notas,
                doc.CreatedAtUtc,
                doc.CreatedBy
            );

            return Result<DepositDocumentAttachmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adjuntando documento a depósito {DepositoId}", request.DepositoId);
            return Result<DepositDocumentAttachmentDto>.Failure($"Error al adjuntar documento: {ex.Message}");
        }
    }
}
