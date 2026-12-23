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
        public async Task<Result<PagedResult<CfdiRetentionPaymentSummaryDto>>> GetRetentionPaymentsAsync(
            long companyId, int? ejercicio, string? cveRetenc, int page, int pageSize)
        {
            try
            {
                var query = _dbContext.CfdiRetentionPayments.Where(x => x.CompanyId == companyId);

                if (ejercicio.HasValue)
                    query = query.Where(x => x.Ejercicio == ejercicio.Value);

                if (!string.IsNullOrWhiteSpace(cveRetenc))
                    query = query.Where(x => x.CveRetenc == cveRetenc);

                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.FechaExpedicion)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new CfdiRetentionPaymentSummaryDto(
                        x.Id,
                        x.CompanyId,
                        x.FolioInt,
                        x.UuidSat,
                        x.FechaExpedicion,
                        x.CveRetenc,
                        x.DescRetenc,
                        x.MesIni,
                        x.MesFin,
                        x.Ejercicio,
                        x.RfcReceptor,
                        x.NombreReceptor,
                        x.MontoTotOperacion,
                        x.MontoTotGrav,
                        x.MontoTotExent,
                        x.MontoTotRet,
                        x.EstadoTimbrado
                    ))
                    .ToListAsync();

                return Result<PagedResult<CfdiRetentionPaymentSummaryDto>>.Success(
                    new PagedResult<CfdiRetentionPaymentSummaryDto>(items, total, page, pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consultando Retenciones para empresa {CompanyId}", companyId);
                return Result<PagedResult<CfdiRetentionPaymentSummaryDto>>.Failure($"Error al consultar retenciones: {ex.Message}");
            }
        }

        public async Task<Result<CfdiRetentionPaymentSummaryDto>> GetRetentionPaymentByIdAsync(long id)
        {
            try
            {
                var ret = await _dbContext.CfdiRetentionPayments.FirstOrDefaultAsync(x => x.Id == id);
                if (ret == null)
                    return Result<CfdiRetentionPaymentSummaryDto>.Failure($"No se encontró la retención con ID {id}.");

                var dto = new CfdiRetentionPaymentSummaryDto(
                    ret.Id,
                    ret.CompanyId,
                    ret.FolioInt,
                    ret.UuidSat,
                    ret.FechaExpedicion,
                    ret.CveRetenc,
                    ret.DescRetenc,
                    ret.MesIni,
                    ret.MesFin,
                    ret.Ejercicio,
                    ret.RfcReceptor,
                    ret.NombreReceptor,
                    ret.MontoTotOperacion,
                    ret.MontoTotGrav,
                    ret.MontoTotExent,
                    ret.MontoTotRet,
                    ret.EstadoTimbrado
                );

                return Result<CfdiRetentionPaymentSummaryDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo retención {Id}", id);
                return Result<CfdiRetentionPaymentSummaryDto>.Failure($"Error al obtener retención: {ex.Message}");
            }
        }

        public async Task<Result<CfdiRetentionPaymentSummaryDto>> CreateRetentionPaymentAsync(CreateRetentionPaymentRequest request)
        {
            var validator = new CreateRetentionPaymentRequestValidator();
            var valResult = await validator.ValidateAsync(request);
            if (!valResult.IsValid)
            {
                return Result<CfdiRetentionPaymentSummaryDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var entity = new CfdiRetentionPayment
                {
                    CompanyId = request.CompanyId,
                    FolioInt = request.FolioInt.Trim(),
                    CveRetenc = request.CveRetenc.Trim(),
                    DescRetenc = request.DescRetenc.Trim(),
                    MesIni = request.MesIni,
                    MesFin = request.MesFin,
                    Ejercicio = request.Ejercicio,
                    RfcReceptor = request.RfcReceptor.Trim().ToUpper(),
                    NombreReceptor = request.NombreReceptor.Trim().ToUpper(),
                    DomicilioFiscalReceptorCp = request.DomicilioFiscalReceptorCp.Trim(),
                    MontoTotOperacion = request.MontoTotOperacion,
                    MontoTotGrav = request.MontoTotGrav,
                    MontoTotExent = request.MontoTotExent,
                    MontoTotRet = request.MontoTotRet,
                    BaseRetencionIva = request.BaseRetencionIva,
                    PorcentajeRetencionIva = request.PorcentajeRetencionIva,
                    EstadoTimbrado = "Borrador"
                };

                _dbContext.CfdiRetentionPayments.Add(entity);
                await _dbContext.SaveChangesAsync();

                return await GetRetentionPaymentByIdAsync(entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registrando retención SAT para empresa {CompanyId}", request.CompanyId);
                return Result<CfdiRetentionPaymentSummaryDto>.Failure($"Error al registrar retención: {ex.Message}");
            }
        }

        public async Task<Result<CfdiRetentionPaymentSummaryDto>> StampRetentionPaymentAsync(long id, string performedBy)
        {
            try
            {
                var ret = await _dbContext.CfdiRetentionPayments.FirstOrDefaultAsync(x => x.Id == id);
                if (ret == null)
                    return Result<CfdiRetentionPaymentSummaryDto>.Failure($"No se encontró la retención con ID {id}.");

                if (ret.EstadoTimbrado == "TimbradoSAT")
                    return Result<CfdiRetentionPaymentSummaryDto>.Failure("La constancia de retención ya está timbrada.");

                var uuid = Guid.NewGuid().ToString().ToUpper();
                ret.UuidSat = uuid;
                ret.EstadoTimbrado = "TimbradoSAT";
                ret.NoCertificadoSat = "00001000000504465028";
                ret.SelloSat = "SELLO_SAT_RETENCION_" + uuid.Substring(0, 16);

                var policy = GetPolicyForCompany(ret.CompanyId);
                var audit = new CfdiAuditLog
                {
                    CompanyId = ret.CompanyId,
                    DocumentType = "Retencion_SAT",
                    DocumentFolioOrUuid = uuid,
                    ActionTaken = "TimbradoSAT",
                    PerformedBy = performedBy,
                    TimestampUtc = DateTime.UtcNow,
                    CryptographicHash = policy.ComputeDocumentHash($"{uuid}|{ret.FolioInt}|{ret.MontoTotRet}")
                };
                _dbContext.CfdiAuditLogs.Add(audit);

                await _dbContext.SaveChangesAsync();

                return await GetRetentionPaymentByIdAsync(ret.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error timbrando retención {Id}", id);
                return Result<CfdiRetentionPaymentSummaryDto>.Failure($"Error al timbrar retención: {ex.Message}");
            }
        }
    }
}
