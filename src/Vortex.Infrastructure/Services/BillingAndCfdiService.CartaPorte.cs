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
        public async Task<Result<PagedResult<CfdiCartaPorteSupplementDto>>> GetCartaPorteSupplementsAsync(
            long companyId, string? searchTerm, int page, int pageSize)
        {
            try
            {
                var query = _dbContext.CfdiCartaPorteSupplements.Where(x => x.CompanyId == companyId);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var term = searchTerm.Trim().ToLower();
                    query = query.Where(x =>
                        x.IdCcp.ToLower().Contains(term) ||
                        x.PlacaTracto.ToLower().Contains(term) ||
                        x.OrigenNombre.ToLower().Contains(term) ||
                        x.DestinoNombre.ToLower().Contains(term) ||
                        x.OperadorNombre.ToLower().Contains(term));
                }

                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.OrigenFechaSalidaEstimada)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(x => new CfdiCartaPorteSupplementDto(
                        x.Id,
                        x.CfdiBillingDocumentId,
                        x.IdCcp,
                        x.VersionCartaPorte,
                        x.TranspInternac,
                        x.TotalDistRecKm,
                        x.OrigenRfc,
                        x.OrigenNombre,
                        x.OrigenLatitud,
                        x.OrigenLongitud,
                        x.OrigenDireccion,
                        x.OrigenFechaSalidaEstimada,
                        x.DestinoRfc,
                        x.DestinoNombre,
                        x.DestinoLatitud,
                        x.DestinoLongitud,
                        x.DestinoDireccion,
                        x.DestinoFechaLlegadaEstimada,
                        x.PermisoSct,
                        x.NumPermisoSct,
                        x.ConfigVehicular,
                        x.PlacaTracto,
                        x.AnioModeloTracto,
                        x.PlacaRemolque1,
                        x.SubtipoRemolque1,
                        x.AseguradoraRespCivil,
                        x.PolizaRespCivil,
                        x.AseguradoraMedAmbiente,
                        x.PolizaMedAmbiente,
                        x.OperadorRfc,
                        x.OperadorNombre,
                        x.OperadorNumLicencia,
                        x.NumTotalMercancias,
                        x.PesoBrutoTotalKg,
                        x.ContieneMaterialPeligroso
                    ))
                    .ToListAsync();

                return Result<PagedResult<CfdiCartaPorteSupplementDto>>.Success(
                    new PagedResult<CfdiCartaPorteSupplementDto>(items, total, page, pageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consultando Cartas Porte para empresa {CompanyId}", companyId);
                return Result<PagedResult<CfdiCartaPorteSupplementDto>>.Failure($"Error al consultar Cartas Porte: {ex.Message}");
            }
        }

        public async Task<Result<CfdiCartaPorteSupplementDto>> GetCartaPorteByIdAsync(long id)
        {
            try
            {
                var cp = await _dbContext.CfdiCartaPorteSupplements.FirstOrDefaultAsync(x => x.Id == id);
                if (cp == null)
                    return Result<CfdiCartaPorteSupplementDto>.Failure($"No se encontró la Carta Porte con ID {id}.");

                var dto = new CfdiCartaPorteSupplementDto(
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

                return Result<CfdiCartaPorteSupplementDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo Carta Porte {Id}", id);
                return Result<CfdiCartaPorteSupplementDto>.Failure($"Error al obtener Carta Porte: {ex.Message}");
            }
        }

        public async Task<Result<CfdiCartaPorteSupplementDto>> CreateCartaPorteAsync(CreateCartaPorteRequest request)
        {
            var validator = new CreateCartaPorteRequestValidator();
            var valResult = await validator.ValidateAsync(request);
            if (!valResult.IsValid)
            {
                return Result<CfdiCartaPorteSupplementDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            try
            {
                var doc = await _dbContext.CfdiBillingDocuments.FirstOrDefaultAsync(x => x.Id == request.CfdiBillingDocumentId);
                if (doc == null)
                    return Result<CfdiCartaPorteSupplementDto>.Failure("El documento CFDI principal no existe.");

                var policy = GetPolicyForCompany(request.CompanyId);

                if (policy.RequireHazMatEnvironmentalInsuranceValidation && request.ContieneMaterialPeligroso)
                {
                    if (string.IsNullOrWhiteSpace(request.PolizaMedAmbiente))
                    {
                        return Result<CfdiCartaPorteSupplementDto>.Failure(
                            "La política estricta exige contar con póliza de seguro de protección ambiental y mitigación ecológica para mercancías peligrosas (HazMat).");
                    }
                }

                var rawGuid = Guid.NewGuid().ToString("D").ToUpper();
                var idCcp = "CCC" + rawGuid.Substring(3);

                var configuredVersion = await _dbContext.CompanySystemConfigurationParameters
                    .AsNoTracking()
                    .Where(p => p.CompanyId == request.CompanyId && !p.IsDeleted && p.ParameterKey == "CartaPorte.Version")
                    .Select(p => p.ParameterValue)
                    .FirstOrDefaultAsync();
                if (string.IsNullOrWhiteSpace(configuredVersion))
                {
                    configuredVersion = await _dbContext.TenantBusinessRules
                        .AsNoTracking()
                        .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && r.IsActive && r.RuleKey == "CartaPorte.Version")
                        .Select(r => r.RuleValue)
                        .FirstOrDefaultAsync();
                }
                var ccpVersion = string.IsNullOrWhiteSpace(configuredVersion) ? "3.1" : configuredVersion.Trim();

                var entity = new CfdiCartaPorteSupplement
                {
                    CompanyId = request.CompanyId,
                    CfdiBillingDocumentId = request.CfdiBillingDocumentId,
                    IdCcp = idCcp,
                    VersionCartaPorte = ccpVersion,
                    TranspInternac = request.TranspInternac,
                    TotalDistRecKm = request.TotalDistRecKm,
                    OrigenRfc = request.OrigenRfc.Trim().ToUpper(),
                    OrigenNombre = request.OrigenNombre.Trim().ToUpper(),
                    OrigenLatitud = request.OrigenLatitud,
                    OrigenLongitud = request.OrigenLongitud,
                    OrigenDireccion = request.OrigenDireccion.Trim(),
                    OrigenFechaSalidaEstimada = request.OrigenFechaSalidaEstimada,
                    DestinoRfc = request.DestinoRfc.Trim().ToUpper(),
                    DestinoNombre = request.DestinoNombre.Trim().ToUpper(),
                    DestinoLatitud = request.DestinoLatitud,
                    DestinoLongitud = request.DestinoLongitud,
                    DestinoDireccion = request.DestinoDireccion.Trim(),
                    DestinoFechaLlegadaEstimada = request.DestinoFechaLlegadaEstimada,
                    PermisoSct = request.PermisoSct,
                    NumPermisoSct = request.NumPermisoSct.Trim(),
                    ConfigVehicular = request.ConfigVehicular.Trim(),
                    PlacaTracto = request.PlacaTracto.Trim().ToUpper(),
                    AnioModeloTracto = request.AnioModeloTracto,
                    PlacaRemolque1 = request.PlacaRemolque1?.Trim().ToUpper(),
                    SubtipoRemolque1 = request.SubtipoRemolque1?.Trim(),
                    AseguradoraRespCivil = request.AseguradoraRespCivil.Trim(),
                    PolizaRespCivil = request.PolizaRespCivil.Trim(),
                    AseguradoraMedAmbiente = request.AseguradoraMedAmbiente?.Trim(),
                    PolizaMedAmbiente = request.PolizaMedAmbiente?.Trim(),
                    OperadorRfc = request.OperadorRfc.Trim().ToUpper(),
                    OperadorCurp = request.OperadorCurp.Trim().ToUpper(),
                    OperadorNombre = request.OperadorNombre.Trim().ToUpper(),
                    OperadorNumLicencia = request.OperadorNumLicencia.Trim(),
                    NumTotalMercancias = request.NumTotalMercancias,
                    PesoBrutoTotalKg = request.PesoBrutoTotalKg,
                    ContieneMaterialPeligroso = request.ContieneMaterialPeligroso,
                    MercanciasPayloadJson = request.MercanciasPayloadJson ?? "[]"
                };

                _dbContext.CfdiCartaPorteSupplements.Add(entity);
                await _dbContext.SaveChangesAsync();

                var audit = new CfdiAuditLog
                {
                    CompanyId = request.CompanyId,
                    DocumentType = "CartaPorte_31",
                    DocumentFolioOrUuid = idCcp,
                    ActionTaken = "CreateCartaPorte",
                    PerformedBy = "System",
                    TimestampUtc = DateTime.UtcNow,
                    CryptographicHash = policy.ComputeDocumentHash($"{idCcp}|{request.PlacaTracto}|{request.OperadorRfc}")
                };
                _dbContext.CfdiAuditLogs.Add(audit);
                await _dbContext.SaveChangesAsync();

                return await GetCartaPorteByIdAsync(entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando Carta Porte 3.1 para CFDI {DocId}", request.CfdiBillingDocumentId);
                return Result<CfdiCartaPorteSupplementDto>.Failure($"Error al crear Carta Porte: {ex.Message}");
            }
        }

        public async Task<Result<CfdiCartaPorteSupplementDto>> StampCartaPorteAsync(long cartaPorteId, string performedBy)
        {
            try
            {
                var cp = await _dbContext.CfdiCartaPorteSupplements
                    .Include(x => x.BillingDocument)
                    .FirstOrDefaultAsync(x => x.Id == cartaPorteId);

                if (cp == null)
                    return Result<CfdiCartaPorteSupplementDto>.Failure($"No se encontró la Carta Porte con ID {cartaPorteId}.");

                if (cp.BillingDocument != null)
                {
                    var stampRes = await StampCfdiDocumentAsync(cp.BillingDocument.Id, performedBy);
                    if (!stampRes.IsSuccess)
                        return Result<CfdiCartaPorteSupplementDto>.Failure($"Error al timbrar el comprobante de Carta Porte: {stampRes.Error}");
                }

                return await GetCartaPorteByIdAsync(cp.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error timbrando Carta Porte {Id}", cartaPorteId);
                return Result<CfdiCartaPorteSupplementDto>.Failure($"Error al timbrar Carta Porte: {ex.Message}");
            }
        }
    }
}
