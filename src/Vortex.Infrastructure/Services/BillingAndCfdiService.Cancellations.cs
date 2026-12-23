using System;
using System.Collections.Generic;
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
        public async Task<Result<PagedResult<CfdiCancellationRequestDto>>> GetCancellationRequestsAsync(
            long companyId, string? estatus, int page, int pageSize)
        {
            try
            {
                var query = _dbContext.CfdiCancellationRequests.Where(x => x.CompanyId == companyId);

                if (!string.IsNullOrWhiteSpace(estatus))
                    query = query.Where(x => x.EstatusCancelacion == estatus);

                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.FechaSolicitud)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new CfdiCancellationRequestDto(
                        x.Id,
                        x.CompanyId,
                        x.CfdiBillingDocumentId,
                        x.UuidOriginal,
                        x.MotivoCancelacion,
                        x.FolioSustitucionUuid,
                        x.JustificacionCancelacion,
                        x.FechaSolicitud,
                        x.FechaRespuestaSat,
                        x.EstatusCancelacion,
                        x.SolicitadoPor,
                        x.AutorizadoPor
                    ))
                    .ToListAsync();

                return Result<PagedResult<CfdiCancellationRequestDto>>.Success(
                    new PagedResult<CfdiCancellationRequestDto>(items, total, page, pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consultando solicitudes de cancelación para empresa {CompanyId}", companyId);
                return Result<PagedResult<CfdiCancellationRequestDto>>.Failure($"Error al consultar cancelaciones: {ex.Message}");
            }
        }

        public async Task<Result<CfdiCancellationRequestDto>> CreateCancellationRequestAsync(CreateCancellationRequest request)
        {
            var validator = new CreateCancellationRequestValidator();
            var valResult = await validator.ValidateAsync(request);
            if (!valResult.IsValid)
            {
                return Result<CfdiCancellationRequestDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var doc = await _dbContext.CfdiBillingDocuments.FirstOrDefaultAsync(x => x.Id == request.CfdiBillingDocumentId);
                if (doc == null)
                    return Result<CfdiCancellationRequestDto>.Failure("El documento CFDI especificado no existe.");

                if (string.IsNullOrWhiteSpace(doc.UuidSat))
                    return Result<CfdiCancellationRequestDto>.Failure("El documento CFDI no ha sido timbrado por lo que no puede cancelarse ante el SAT.");

                if (doc.EstadoTimbrado == "CanceladoSAT")
                    return Result<CfdiCancellationRequestDto>.Failure("El documento ya se encuentra cancelado ante el SAT.");

                var policy = GetPolicyForCompany(request.CompanyId);

                if (request.MotivoCancelacion == "01" && string.IsNullOrWhiteSpace(request.FolioSustitucionUuid))
                {
                    return Result<CfdiCancellationRequestDto>.Failure(
                        "Para cancelación con motivo 01 es mandatorio registrar el UUID del CFDI sustituto.");
                }

                var entity = new CfdiCancellationRequest
                {
                    CompanyId = request.CompanyId,
                    CfdiBillingDocumentId = request.CfdiBillingDocumentId,
                    UuidOriginal = doc.UuidSat,
                    MotivoCancelacion = request.MotivoCancelacion,
                    FolioSustitucionUuid = request.FolioSustitucionUuid?.Trim().ToUpper(),
                    JustificacionCancelacion = request.JustificacionCancelacion.Trim(),
                    FechaSolicitud = DateTime.UtcNow,
                    EstatusCancelacion = "EnProceso",
                    SolicitadoPor = request.SolicitadoPor.Trim(),
                    HashSeguridad = policy.ComputeDocumentHash($"{doc.UuidSat}|{request.MotivoCancelacion}|{request.SolicitadoPor}")
                };

                doc.EstadoTimbrado = "CanceladoPendiente";

                _dbContext.CfdiCancellationRequests.Add(entity);
                await _dbContext.SaveChangesAsync();

                var audit = new CfdiAuditLog
                {
                    CompanyId = request.CompanyId,
                    DocumentType = "Cancelacion_SAT",
                    DocumentFolioOrUuid = doc.UuidSat,
                    ActionTaken = "SolicitudCancelacion",
                    PerformedBy = request.SolicitadoPor,
                    TimestampUtc = DateTime.UtcNow,
                    CryptographicHash = entity.HashSeguridad
                };
                _dbContext.CfdiAuditLogs.Add(audit);
                await _dbContext.SaveChangesAsync();

                var dto = new CfdiCancellationRequestDto(
                    entity.Id,
                    entity.CompanyId,
                    entity.CfdiBillingDocumentId,
                    entity.UuidOriginal,
                    entity.MotivoCancelacion,
                    entity.FolioSustitucionUuid,
                    entity.JustificacionCancelacion,
                    entity.FechaSolicitud,
                    entity.FechaRespuestaSat,
                    entity.EstatusCancelacion,
                    entity.SolicitadoPor,
                    entity.AutorizadoPor
                );

                return Result<CfdiCancellationRequestDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registrando solicitud de cancelación para CFDI {DocId}", request.CfdiBillingDocumentId);
                return Result<CfdiCancellationRequestDto>.Failure($"Error al solicitar cancelación: {ex.Message}");
            }
        }

        public async Task<Result<CfdiCancellationRequestDto>> ProcessSatCancellationResponseAsync(
            long requestId, string estatusSat, string? acuseXml, string? rejectReason)
        {
            try
            {
                var req = await _dbContext.CfdiCancellationRequests
                    .Include(x => x.BillingDocument)
                        .ThenInclude(b => b!.CartaPorteSupplement)
                    .FirstOrDefaultAsync(x => x.Id == requestId);

                if (req == null)
                    return Result<CfdiCancellationRequestDto>.Failure($"No se encontró la solicitud con ID {requestId}.");

                req.EstatusCancelacion = estatusSat;
                req.FechaRespuestaSat = DateTime.UtcNow;
                req.AcuseCancelacionXml = acuseXml ?? "<AcuseCancelacionSAT><Estatus>" + estatusSat + "</Estatus></AcuseCancelacionSAT>";

                if (estatusSat == "Aceptada" || estatusSat == "PlazoVencidoPositivaFicta")
                {
                    if (req.BillingDocument != null)
                    {
                        req.BillingDocument.EstadoTimbrado = "CanceladoSAT";

                        // Regla canónica legacy (usp_Billing_CancelaFactura_Delete / usp_Billing_CancelaFacturaV1_Delete):
                        // Al cancelar formalmente una factura, desasociar y liberar el complemento Carta Porte para permitir refacturación
                        if (req.BillingDocument.CartaPorteSupplement != null)
                        {
                            req.BillingDocument.CartaPorteSupplement.IsDeleted = true;
                            req.BillingDocument.CartaPorteSupplement.DeletedAtUtc = DateTime.UtcNow;
                            req.BillingDocument.CartaPorteSupplement.DeletedBy = req.SolicitadoPor ?? "SAT_CANCELLATION";
                        }
                    }
                }
                else if (estatusSat == "RechazadaPorReceptor")
                {
                    if (req.BillingDocument != null)
                    {
                        req.BillingDocument.EstadoTimbrado = "TimbradoSAT";
                    }
                }

                await _dbContext.SaveChangesAsync();

                var dto = new CfdiCancellationRequestDto(
                    req.Id,
                    req.CompanyId,
                    req.CfdiBillingDocumentId,
                    req.UuidOriginal,
                    req.MotivoCancelacion,
                    req.FolioSustitucionUuid,
                    req.JustificacionCancelacion,
                    req.FechaSolicitud,
                    req.FechaRespuestaSat,
                    req.EstatusCancelacion,
                    req.SolicitadoPor ?? string.Empty,
                    req.AutorizadoPor
                );

                return Result<CfdiCancellationRequestDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error procesando respuesta SAT para solicitud {Id}", requestId);
                return Result<CfdiCancellationRequestDto>.Failure($"Error al procesar respuesta SAT: {ex.Message}");
            }
        }

        public async Task<Result<List<CfdiCatalogUsoDto>>> GetUsoCfdiCatalogAsync()
        {
            try
            {
                if (!await _dbContext.CfdiCatalogUsos.AnyAsync())
                {
                    var initialUsos = new List<CfdiCatalogUso>
                    {
                        new() { Clave = "G01", Descripcion = "Adquisición de mercancías", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,612,626" },
                        new() { Clave = "G02", Descripcion = "Devoluciones, descuentos o bonificaciones", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,612,626" },
                        new() { Clave = "G03", Descripcion = "Gastos en general", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,612,626" },
                        new() { Clave = "I01", Descripcion = "Construcciones", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,612" },
                        new() { Clave = "I02", Descripcion = "Mobiliario y equipo de oficina por inversiones", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,612" },
                        new() { Clave = "I03", Descripcion = "Equipo de transporte", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,612,626" },
                        new() { Clave = "CP01", Descripcion = "Pagos", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,605,606,608,612,625,626" },
                        new() { Clave = "CN01", Descripcion = "Nómina", AplicaPersonaFisica = true, AplicaPersonaMoral = false, RegimenesFiscalesPermitidosCsv = "605" },
                        new() { Clave = "S01", Descripcion = "Sin efectos fiscales", AplicaPersonaFisica = true, AplicaPersonaMoral = true, RegimenesFiscalesPermitidosCsv = "601,603,605,606,608,610,612,625,626" }
                    };
                    _dbContext.CfdiCatalogUsos.AddRange(initialUsos);
                    await _dbContext.SaveChangesAsync();
                }

                var list = await _dbContext.CfdiCatalogUsos
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Clave)
                    .Select(x => new CfdiCatalogUsoDto(
                        x.Id,
                        x.Clave,
                        x.Descripcion,
                        x.AplicaPersonaFisica,
                        x.AplicaPersonaMoral,
                        x.RegimenesFiscalesPermitidosCsv,
                        x.IsActive
                    ))
                    .ToListAsync();

                return Result<List<CfdiCatalogUsoDto>>.Success(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consultando catálogo de Usos de CFDI");
                return Result<List<CfdiCatalogUsoDto>>.Failure($"Error al consultar catálogo Uso CFDI: {ex.Message}");
            }
        }

        public async Task<Result<CfdiCatalogUsoDto>> GetUsoCfdiByIdAsync(long id)
        {
            try
            {
                var item = await _dbContext.CfdiCatalogUsos.FirstOrDefaultAsync(x => x.Id == id);
                if (item == null)
                    return Result<CfdiCatalogUsoDto>.Failure($"No se encontró la clave de Uso CFDI con ID {id}.");

                var dto = new CfdiCatalogUsoDto(
                    item.Id,
                    item.Clave,
                    item.Descripcion,
                    item.AplicaPersonaFisica,
                    item.AplicaPersonaMoral,
                    item.RegimenesFiscalesPermitidosCsv,
                    item.IsActive
                );

                return Result<CfdiCatalogUsoDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener clave de Uso CFDI {Id}", id);
                return Result<CfdiCatalogUsoDto>.Failure($"Error al obtener clave de Uso CFDI: {ex.Message}");
            }
        }
    }
}
