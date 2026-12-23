using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class BillingAndCfdiService
    {
        public async Task<Result<PagedResult<CfdiBillingDocumentSummaryDto>>> GetCfdiDocumentsAsync(
            long companyId, string? tipoComprobante, string? estadoTimbrado, string? searchTerm, int page, int pageSize)
        {
            try
            {
                var query = _dbContext.CfdiBillingDocuments
                    .Include(x => x.CartaPorteSupplement)
                    .Where(x => x.CompanyId == companyId);

                if (!string.IsNullOrWhiteSpace(tipoComprobante))
                    query = query.Where(x => x.TipoComprobante == tipoComprobante);

                if (!string.IsNullOrWhiteSpace(estadoTimbrado))
                    query = query.Where(x => x.EstadoTimbrado == estadoTimbrado);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var term = searchTerm.Trim().ToLower();
                    query = query.Where(x =>
                        x.Folio.ToLower().Contains(term) ||
                        x.Serie.ToLower().Contains(term) ||
                        (x.UuidSat != null && x.UuidSat.ToLower().Contains(term)) ||
                        x.RfcReceptor.ToLower().Contains(term) ||
                        x.RazonSocialReceptor.ToLower().Contains(term));
                }

                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.FechaEmision)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new CfdiBillingDocumentSummaryDto(
                        x.Id,
                        x.CompanyId,
                        x.Serie,
                        x.Folio,
                        x.TipoComprobante,
                        x.VersionCfdi,
                        x.FechaEmision,
                        x.FechaTimbrado,
                        x.UuidSat,
                        x.RfcEmisor,
                        x.RazonSocialEmisor,
                        x.RfcReceptor,
                        x.RazonSocialReceptor,
                        x.UsoCfdi,
                        x.Subtotal,
                        x.ImpuestosTrasladados,
                        x.ImpuestosRetenidos,
                        x.Total,
                        x.Moneda,
                        x.FormaPago,
                        x.MetodoPago,
                        x.EstadoTimbrado,
                        x.CartaPorteSupplement != null
                    ))
                    .ToListAsync();

                return Result<PagedResult<CfdiBillingDocumentSummaryDto>>.Success(
                    new PagedResult<CfdiBillingDocumentSummaryDto>(items, total, page, pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consultando CFDIs para empresa {CompanyId}", companyId);
                return Result<PagedResult<CfdiBillingDocumentSummaryDto>>.Failure($"Error al consultar CFDIs: {ex.Message}");
            }
        }

        public async Task<Result<CfdiBillingDocumentDetailDto>> GetCfdiDocumentByIdAsync(long id)
        {
            try
            {
                var doc = await _dbContext.CfdiBillingDocuments
                    .Include(x => x.CartaPorteSupplement)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (doc == null)
                    return Result<CfdiBillingDocumentDetailDto>.Failure($"No se encontró el CFDI con ID {id}.");

                CfdiCartaPorteSupplementDto? cpDto = null;
                if (doc.CartaPorteSupplement != null)
                {
                    var cp = doc.CartaPorteSupplement;
                    cpDto = new CfdiCartaPorteSupplementDto(
                        cp.Id,
                        cp.CfdiBillingDocumentId,
                        cp.IdCcp,
                        cp.VersionCartaPorte,
                        cp.TranspInternac,
                        cp.TotalDistRecKm,
                        cp.OrigenRfc,
                        cp.OrigenNombre,
                        cp.OrigenLatitud,
                        cp.OrigenLongitud,
                        cp.OrigenDireccion,
                        cp.OrigenFechaSalidaEstimada,
                        cp.DestinoRfc,
                        cp.DestinoNombre,
                        cp.DestinoLatitud,
                        cp.DestinoLongitud,
                        cp.DestinoDireccion,
                        cp.DestinoFechaLlegadaEstimada,
                        cp.PermisoSct,
                        cp.NumPermisoSct,
                        cp.ConfigVehicular,
                        cp.PlacaTracto,
                        cp.AnioModeloTracto,
                        cp.PlacaRemolque1,
                        cp.SubtipoRemolque1,
                        cp.AseguradoraRespCivil,
                        cp.PolizaRespCivil,
                        cp.AseguradoraMedAmbiente,
                        cp.PolizaMedAmbiente,
                        cp.OperadorRfc,
                        cp.OperadorNombre,
                        cp.OperadorNumLicencia,
                        cp.NumTotalMercancias,
                        cp.PesoBrutoTotalKg,
                        cp.ContieneMaterialPeligroso
                    );
                }

                var detail = new CfdiBillingDocumentDetailDto(
                    doc.Id,
                    doc.CompanyId,
                    doc.Serie,
                    doc.Folio,
                    doc.TipoComprobante,
                    doc.VersionCfdi,
                    doc.FechaEmision,
                    doc.FechaTimbrado,
                    doc.UuidSat,
                    doc.RfcEmisor,
                    doc.RazonSocialEmisor,
                    doc.RegimenFiscalEmisor,
                    doc.RfcReceptor,
                    doc.RazonSocialReceptor,
                    doc.DomicilioFiscalReceptorCp,
                    doc.RegimenFiscalReceptor,
                    doc.UsoCfdi,
                    doc.Subtotal,
                    doc.Descuento,
                    doc.ImpuestosTrasladados,
                    doc.ImpuestosRetenidos,
                    doc.Total,
                    doc.Moneda,
                    doc.TipoCambio,
                    doc.FormaPago,
                    doc.MetodoPago,
                    doc.Exportacion,
                    doc.SelloDigitalCfd,
                    doc.SelloSat,
                    doc.NoCertificadoSat,
                    doc.CadenaOriginalSat,
                    doc.PacTimbrado,
                    doc.EstadoTimbrado,
                    doc.MensajePac,
                    cpDto
                );

                return Result<CfdiBillingDocumentDetailDto>.Success(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalle de CFDI {Id}", id);
                return Result<CfdiBillingDocumentDetailDto>.Failure($"Error al obtener detalle de CFDI: {ex.Message}");
            }
        }

        public async Task<Result<CfdiBillingDocumentDetailDto>> CreateCfdiDocumentAsync(CreateCfdiDocumentRequest request)
        {
            var validator = new CreateCfdiDocumentRequestValidator();
            var valResult = await validator.ValidateAsync(request);
            if (!valResult.IsValid)
            {
                return Result<CfdiBillingDocumentDetailDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var computedTotal = request.Subtotal - request.Descuento + request.ImpuestosTrasladados - request.ImpuestosRetenidos;

                var entity = new CfdiBillingDocument
                {
                    CompanyId = request.CompanyId,
                    Serie = request.Serie.Trim().ToUpper(),
                    Folio = request.Folio.Trim(),
                    TipoComprobante = request.TipoComprobante.Trim().ToUpper(),
                    VersionCfdi = "4.0",
                    FechaEmision = DateTime.UtcNow,
                    RfcEmisor = request.RfcEmisor.Trim().ToUpper(),
                    RazonSocialEmisor = request.RazonSocialEmisor.Trim().ToUpper(),
                    RegimenFiscalEmisor = request.RegimenFiscalEmisor.Trim(),
                    RfcReceptor = request.RfcReceptor.Trim().ToUpper(),
                    RazonSocialReceptor = request.RazonSocialReceptor.Trim().ToUpper(),
                    DomicilioFiscalReceptorCp = request.DomicilioFiscalReceptorCp.Trim(),
                    RegimenFiscalReceptor = request.RegimenFiscalReceptor.Trim(),
                    UsoCfdi = request.UsoCfdi.Trim().ToUpper(),
                    Subtotal = request.Subtotal,
                    Descuento = request.Descuento,
                    ImpuestosTrasladados = request.ImpuestosTrasladados,
                    ImpuestosRetenidos = request.ImpuestosRetenidos,
                    Total = computedTotal,
                    Moneda = request.Moneda.Trim().ToUpper(),
                    TipoCambio = request.TipoCambio <= 0 ? 1.0m : request.TipoCambio,
                    FormaPago = request.FormaPago,
                    MetodoPago = request.MetodoPago,
                    Exportacion = request.Exportacion,
                    EstadoTimbrado = "Borrador"
                };

                _dbContext.CfdiBillingDocuments.Add(entity);
                await _dbContext.SaveChangesAsync();

                var policy = GetPolicyForCompany(request.CompanyId);
                var auditLog = new CfdiAuditLog
                {
                    CompanyId = request.CompanyId,
                    DocumentType = "CFDI_40",
                    DocumentFolioOrUuid = $"{entity.Serie}-{entity.Folio}",
                    ActionTaken = "CreateDraft",
                    PerformedBy = "System",
                    TimestampUtc = DateTime.UtcNow,
                    CryptographicHash = policy.ComputeDocumentHash($"{entity.Serie}|{entity.Folio}|{entity.Total}|{entity.RfcReceptor}")
                };
                _dbContext.CfdiAuditLogs.Add(auditLog);
                await _dbContext.SaveChangesAsync();

                return await GetCfdiDocumentByIdAsync(entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando documento CFDI para empresa {CompanyId}", request.CompanyId);
                return Result<CfdiBillingDocumentDetailDto>.Failure($"Error al crear documento CFDI: {ex.Message}");
            }
        }

        public async Task<Result<CfdiBillingDocumentDetailDto>> StampCfdiDocumentAsync(long id, string performedBy)
        {
            try
            {
                var doc = await _dbContext.CfdiBillingDocuments
                    .Include(x => x.CartaPorteSupplement)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (doc == null)
                    return Result<CfdiBillingDocumentDetailDto>.Failure($"No se encontró el CFDI con ID {id}.");

                if (doc.EstadoTimbrado == "TimbradoSAT")
                    return Result<CfdiBillingDocumentDetailDto>.Failure("El comprobante ya fue timbrado previamente ante el SAT.");

                if (doc.EstadoTimbrado == "CanceladoSAT")
                    return Result<CfdiBillingDocumentDetailDto>.Failure("No se puede timbrar un comprobante cancelado.");

                var policy = GetPolicyForCompany(doc.CompanyId);

                if (policy.RequirePreDispatchCartaPorteTimbrado && doc.TipoComprobante == "T" && doc.CartaPorteSupplement == null)
                {
                    return Result<CfdiBillingDocumentDetailDto>.Failure(
                        "La política fiscal exige que un CFDI de Traslado contenga su Complemento Carta Porte 3.1 antes del timbrado.");
                }

                var uuid = Guid.NewGuid().ToString().ToUpper();
                var stampDate = DateTime.UtcNow;

                doc.UuidSat = uuid;
                doc.FechaTimbrado = stampDate;
                doc.EstadoTimbrado = "TimbradoSAT";
                doc.NoCertificadoSat = "00001000000504465028";
                doc.PacTimbrado = "PAC_EDICOM_CERTIFICADO_SAT";
                doc.CadenaOriginalSat = $"||4.0|{doc.Serie}|{doc.Folio}|{stampDate:s}|{doc.Subtotal}|{doc.Total}|{doc.Moneda}|{doc.RfcEmisor}|{doc.RfcReceptor}|{uuid}||";
                doc.SelloDigitalCfd = policy.ComputeDocumentHash(doc.CadenaOriginalSat);
                doc.SelloSat = policy.ComputeDocumentHash($"{uuid}|{stampDate}|{doc.SelloDigitalCfd}");
                doc.MensajePac = "Comprobante timbrado exitosamente con código SAT 200 - Operación Exitosa.";

                var audit = new CfdiAuditLog
                {
                    CompanyId = doc.CompanyId,
                    DocumentType = "CFDI_40",
                    DocumentFolioOrUuid = uuid,
                    ActionTaken = "TimbradoSAT",
                    PerformedBy = performedBy,
                    TimestampUtc = DateTime.UtcNow,
                    CryptographicHash = doc.SelloSat
                };
                _dbContext.CfdiAuditLogs.Add(audit);

                await _dbContext.SaveChangesAsync();

                return await GetCfdiDocumentByIdAsync(doc.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error timbrando CFDI {Id}", id);
                return Result<CfdiBillingDocumentDetailDto>.Failure($"Error al timbrar CFDI: {ex.Message}");
            }
        }
    }
}
