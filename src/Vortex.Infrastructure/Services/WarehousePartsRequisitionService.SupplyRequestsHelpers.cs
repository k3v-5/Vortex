using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService
{
    private async Task<string?> ValidateSupplyRequestDatesAsync(SaveWarehouseSupplyRequestLegacyRequest request, CancellationToken ct)
    {
        var keys = new[]
        {
            "VALIDA_CAPTURA_FECHA_SOLICITUD",
            "VALIDA_FECHAS_ANTERIORES_PARA_SOLICITUD",
            "VALIDA_FECHAS_FUTURAS_PARA_SOLICITUD"
        };

        var settings = await _dbContext.CompanyParameterSettings
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == request.CompanyId && !p.IsDeleted && keys.Contains(p.ParameterKey))
            .ToDictionaryAsync(p => p.ParameterKey, p => p.ParameterValue, StringComparer.OrdinalIgnoreCase, ct);

        static bool IsTrue(Dictionary<string, string> dict, string key) =>
            dict.TryGetValue(key, out var val) &&
            (val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase) || val.Equals("si", StringComparison.OrdinalIgnoreCase));

        if (IsTrue(settings, "VALIDA_CAPTURA_FECHA_SOLICITUD") && (!request.RequestDateUtc.HasValue || !request.RequiredDateUtc.HasValue))
            return "Debe capturar la fecha de solicitud y la fecha en que se requiere.";

        var today = DateTime.UtcNow.Date;
        if (request.RequiredDateUtc.HasValue)
        {
            var reqDate = request.RequiredDateUtc.Value.Date;
            if (IsTrue(settings, "VALIDA_FECHAS_ANTERIORES_PARA_SOLICITUD") && reqDate < today)
                return "No se permiten fechas anteriores para la solicitud.";

            if (IsTrue(settings, "VALIDA_FECHAS_FUTURAS_PARA_SOLICITUD") && reqDate > today)
                return "No se permiten fechas futuras para la solicitud.";
        }

        return null;
    }

    private async Task<Dictionary<int, (string PartNumber, string Description)>> BuildPartLookupAsync(
        int companyId,
        List<WarehouseSupplyRequestDetailLegacyRecord> details,
        CancellationToken ct)
    {
        var partIds = details.Where(d => d.PartItemId.HasValue).Select(d => d.PartItemId!.Value).Distinct().ToList();
        if (partIds.Count == 0)
            return new Dictionary<int, (string, string)>();

        return await _dbContext.WarehousePartItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && partIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => (p.PartNumber, p.Description), ct);
    }

    private static WarehouseSupplyRequestDetailLegacyDto MapDetailDto(
        WarehouseSupplyRequestDetailLegacyRecord d,
        Dictionary<int, (string PartNumber, string Description)> parts)
    {
        var partInfo = d.PartItemId.HasValue && parts.TryGetValue(d.PartItemId.Value, out var info)
            ? info
            : ("SIN ARTICULO", d.PersonalDescription);

        return new WarehouseSupplyRequestDetailLegacyDto(
            d.Id,
            d.CompanyId,
            d.SupplyRequestId,
            d.PartItemId,
            partInfo.Item1,
            partInfo.Item2,
            d.WarehouseId,
            d.PurchaseOrderId,
            d.UnitOfMeasureId,
            d.KitId,
            d.Quantity,
            d.DispatchedQuantity,
            d.PersonalDescription,
            d.Comments,
            d.Observations,
            d.DetailStatus,
            d.RecoveryStatus,
            d.AuthorizedAtUtc,
            d.AuthorizedBy);
    }

    private static WarehouseSupplyRequestLegacyDto MapSupplyRequestDto(
        WarehouseSupplyRequestLegacyRecord h,
        IReadOnlyList<WarehouseSupplyRequestDetailLegacyDto> details) => new(
        h.Id,
        h.CompanyId,
        h.WarehouseRequisitionId,
        h.MaintenanceOrderDetailId,
        h.RequesterId,
        h.DestinationType,
        h.DestinationId,
        h.DestinationName,
        h.RequestDateUtc,
        h.RequiredDateUtc,
        h.Currency,
        h.EmployeeId,
        h.AppointmentConfirmationId,
        h.RequestStatus,
        h.Observations,
        h.CreatedAtUtc,
        details);
}
