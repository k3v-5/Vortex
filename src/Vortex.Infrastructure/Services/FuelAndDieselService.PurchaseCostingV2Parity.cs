using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService
{
    public async Task<Result<AgreementFuelEfficiencyLegacyDto>> GetAgreementEfficiencyLegacyAsync(
        int companyId, int agreementId, CancellationToken ct = default)
    {
        try
        {
            var latestV2 = await _dbContext.FuelPurchaseCostingDetailsV2
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && d.CommercialFreightAgreementId == agreementId && !d.IsDeleted)
                .OrderByDescending(d => d.Id)
                .Select(d => (decimal?)d.Efficiency)
                .FirstOrDefaultAsync(ct);

            if (latestV2.HasValue)
            {
                return Result<AgreementFuelEfficiencyLegacyDto>.Success(
                    new AgreementFuelEfficiencyLegacyDto(agreementId, companyId, latestV2.Value));
            }

            var latestV1 = await _dbContext.FuelPurchaseCostingConventionItems
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && d.CommercialFreightAgreementId == agreementId && !d.IsDeleted)
                .OrderByDescending(d => d.Id)
                .Select(d => (double?)d.Efficiency)
                .FirstOrDefaultAsync(ct);

            var efficiency = latestV1.HasValue ? Convert.ToDecimal(latestV1.Value) : 0m;
            return Result<AgreementFuelEfficiencyLegacyDto>.Success(
                new AgreementFuelEfficiencyLegacyDto(agreementId, companyId, efficiency));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar rendimiento del convenio {AgreementId} en empresa {CompanyId}", agreementId, companyId);
            return Result<AgreementFuelEfficiencyLegacyDto>.Failure("Ocurrió un error al consultar el rendimiento del convenio.");
        }
    }

    public async Task<Result<List<FuelPurchaseCostingDetailV2Dto>>> GetFuelPurchaseCostingDetailsV2LegacyAsync(
        int companyId, int idCosteo, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.FuelPurchaseCostingDetailsV2
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && d.FuelPurchaseCostingId == idCosteo && !d.IsDeleted)
                .OrderBy(d => d.Id)
                .Select(d => new FuelPurchaseCostingDetailV2Dto(
                    d.Id,
                    d.FuelPurchaseCostingId,
                    d.CustomerId,
                    d.CommercialFreightAgreementId,
                    d.Factor,
                    d.Efficiency,
                    d.IepsAmount,
                    d.Currency,
                    d.ApplyAllCustomerAgreements,
                    d.StartDateUtc,
                    d.EndDateUtc,
                    d.Observations))
                .ToListAsync(ct);

            return Result<List<FuelPurchaseCostingDetailV2Dto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar detalle v2 de costeo {IdCosteo} en empresa {CompanyId}", idCosteo, companyId);
            return Result<List<FuelPurchaseCostingDetailV2Dto>>.Failure("Ocurrió un error al consultar el detalle de costeo v2.");
        }
    }

    public async Task<Result<FuelPurchaseCostingDetailV2Dto>> SaveFuelPurchaseCostingDetailV2LegacyAsync(
        int companyId, SaveFuelPurchaseCostingDetailV2Request request, string user, CancellationToken ct = default)
    {
        if (request.IdConvenio <= 0 && !request.TodosConvenios)
        {
            return Result<FuelPurchaseCostingDetailV2Dto>.Failure("Seleccione el convenio");
        }

        var moneda = request.Moneda?.Trim().ToUpperInvariant() ?? string.Empty;
        if (moneda != "PESOS" && moneda != "DOLARES")
        {
            return Result<FuelPurchaseCostingDetailV2Dto>.Failure("Seleccione la Moneda");
        }

        if (!TryParseLegacyDate(request.Desde, out var startDate) ||
            !TryParseLegacyDate(request.Hasta, out var endDate))
        {
            return Result<FuelPurchaseCostingDetailV2Dto>.Failure("Indique fechas de vigencia válidas.");
        }

        if (startDate > endDate)
        {
            return Result<FuelPurchaseCostingDetailV2Dto>.Failure("Fecha Final tiene que ser mayor que la Fecha a Partir.");
        }

        try
        {
            var headerExists = await _dbContext.FuelPurchaseCostings
                .AnyAsync(c => c.CompanyId == companyId && c.Id == request.IdCosteo && !c.IsDeleted, ct);
            if (!headerExists)
            {
                return Result<FuelPurchaseCostingDetailV2Dto>.Failure("Ocurrió un error al intentar ejecutar esta acción. [GD02]");
            }

            var detail = new FuelPurchaseCostingDetailV2
            {
                CompanyId = companyId,
                FuelPurchaseCostingId = request.IdCosteo,
                CustomerId = request.IdCliente,
                CommercialFreightAgreementId = request.IdConvenio,
                Factor = request.Factor,
                Efficiency = request.Rendimiento,
                IepsAmount = request.Ieps,
                Currency = moneda,
                ApplyAllCustomerAgreements = request.TodosConvenios,
                StartDateUtc = startDate,
                EndDateUtc = endDate,
                Observations = request.Observaciones?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = ResolveActor(request.User, user)
            };

            _dbContext.FuelPurchaseCostingDetailsV2.Add(detail);
            await _dbContext.SaveChangesAsync(ct);

            return Result<FuelPurchaseCostingDetailV2Dto>.Success(new FuelPurchaseCostingDetailV2Dto(
                detail.Id,
                detail.FuelPurchaseCostingId,
                detail.CustomerId,
                detail.CommercialFreightAgreementId,
                detail.Factor,
                detail.Efficiency,
                detail.IepsAmount,
                detail.Currency,
                detail.ApplyAllCustomerAgreements,
                detail.StartDateUtc,
                detail.EndDateUtc,
                detail.Observations));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar detalle v2 de costeo {IdCosteo} en empresa {CompanyId}", request.IdCosteo, companyId);
            return Result<FuelPurchaseCostingDetailV2Dto>.Failure("Ocurrió un error al intentar ejecutar esta acción. [GD02]");
        }
    }

    public async Task<Result<string>> DeleteFuelPurchaseCostingDetailV2LegacyAsync(
        int companyId, int detailId, string user, CancellationToken ct = default)
    {
        try
        {
            var detail = await _dbContext.FuelPurchaseCostingDetailsV2
                .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == detailId && !d.IsDeleted, ct);

            if (detail == null)
            {
                return Result<string>.Failure("Ocurrió un error al intentar ejecutar esta acción.");
            }

            detail.IsDeleted = true;
            detail.DeletedAtUtc = DateTime.UtcNow;
            detail.DeletedBy = ResolveActor(user, "SYSTEM");
            detail.Status = "INACTIVO";

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Se eliminó correctamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar detalle v2 {DetailId} en empresa {CompanyId}", detailId, companyId);
            return Result<string>.Failure("Ocurrió un error al intentar ejecutar esta acción.");
        }
    }

    public async Task<Result<string>> DeleteAllFuelPurchaseCostingDetailsV2LegacyAsync(
        int companyId, int idCosteo, string user, CancellationToken ct = default)
    {
        try
        {
            var details = await _dbContext.FuelPurchaseCostingDetailsV2
                .Where(d => d.CompanyId == companyId && d.FuelPurchaseCostingId == idCosteo && !d.IsDeleted)
                .ToListAsync(ct);

            var now = DateTime.UtcNow;
            var actor = ResolveActor(user, "SYSTEM");
            foreach (var detail in details)
            {
                detail.IsDeleted = true;
                detail.DeletedAtUtc = now;
                detail.DeletedBy = actor;
                detail.Status = "INACTIVO";
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Se eliminó correctamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar todos los detalles v2 del costeo {IdCosteo} en empresa {CompanyId}", idCosteo, companyId);
            return Result<string>.Failure("Ocurrió un error al intentar ejecutar esta acción.");
        }
    }

    private static bool TryParseLegacyDate(string? value, out DateTime parsed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            parsed = default;
            return false;
        }

        string[] formats =
        [
            "dd/MM/yyyy",
            "d/M/yyyy",
            "yyyy-MM-dd",
            "MM/dd/yyyy",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ssZ"
        ];

        if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed))
        {
            return true;
        }

        return DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed);
    }
}
