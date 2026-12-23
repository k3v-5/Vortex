using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedDispatchService
{
    public Task<Result<IReadOnlyList<AutomaticReportCatalogItemDto>>> ListReturnTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<IReadOnlyList<AutomaticReportCatalogItemDto>>.Failure("Empresa requerida."));

        IReadOnlyList<AutomaticReportCatalogItemDto> items =
        [
            new AutomaticReportCatalogItemDto("1", "MERCANCIA"),
            new AutomaticReportCatalogItemDto("2", "TARIMAS"),
            new AutomaticReportCatalogItemDto("3", "EQUIPO"),
            new AutomaticReportCatalogItemDto("4", "CONTENEDOR")
        ];
        return Task.FromResult(Result<IReadOnlyList<AutomaticReportCatalogItemDto>>.Success(items));
    }

    public async Task<Result<ReturnOrderLegacyDetailDto>> GetReturnOrderLegacyByIdAsync(
        int companyId,
        int returnTripOrderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Empresa requerida.");

        var order = await _dbContext.ReturnTripOrders.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == returnTripOrderId, ct);
        if (order is null)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Devolución no encontrada.");

        return await BuildReturnOrderLegacyDtoAsync(companyId, order, string.Empty, ct);
    }

    public async Task<Result<ReturnOrderLegacyDetailDto>> SaveReturnDestinationLegacyAsync(
        int companyId,
        SaveReturnOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ItemCategory) || request.ItemCategory.Trim() == "0")
            return Result<ReturnOrderLegacyDetailDto>.Failure("Seleccione un Item ");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var isUpdate = request.ReturnTripOrderId.HasValue && request.ReturnTripOrderId.Value > 0;
        ReturnTripOrder? order;

        if (isUpdate)
        {
            order = await _dbContext.ReturnTripOrders.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.ReturnTripOrderId!.Value, ct);
            if (order is null)
                return Result<ReturnOrderLegacyDetailDto>.Failure("Devolución no encontrada.");

            var existingExt = await _dbContext.ReturnOrderLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.ReturnTripOrderId == order.Id, ct);
            if (existingExt?.ReturnOrderId > 0)
                return Result<ReturnOrderLegacyDetailDto>.Failure("La devolución ya cuenta con un pedido retorno generado y no puede modificarse.");
        }
        else
        {
            order = new ReturnTripOrder
            {
                CompanyId = companyId,
                Folio = $"DEV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
                ReturnStatus = "BORRADOR",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.ReturnTripOrders.Add(order);
        }

        order.OriginalServiceOrderId = request.OriginalServiceOrderId;
        order.OriginalTripReference = request.OriginalTripReference?.Trim() ?? string.Empty;
        order.CustomerId = request.CustomerId;
        order.CustomerName = request.CustomerName.Trim();
        order.OriginLocation = request.OriginLocation.Trim();
        order.DestinationLocation = request.DestinationLocation.Trim();
        order.ReturnType = string.IsNullOrWhiteSpace(request.ReturnType) ? "MERCANCIA" : request.ReturnType.Trim().ToUpperInvariant();
        order.AgreementId = request.AgreementId;
        order.Notes = request.Notes?.Trim() ?? string.Empty;
        order.UpdatedBy = actor;
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.ReturnOrderLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.ReturnTripOrderId == order.Id, ct);
        if (ext is null)
        {
            ext = new ReturnOrderLegacyExtension
            {
                CompanyId = companyId,
                ReturnTripOrderId = order.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.ReturnOrderLegacyExtensions.Add(ext);
        }

        ext.TrackingObservationId = request.TrackingObservationId;
        ext.DestinationClientId = request.DestinationClientId;
        ext.DestinationAddress = request.DestinationAddress?.Trim() ?? string.Empty;
        ext.DestinationAlias = request.DestinationAlias?.Trim() ?? string.Empty;
        ext.ReturnTypeId = request.ReturnTypeId;
        ext.ReturnDays = request.ReturnDays;
        ext.ItemCategory = request.ItemCategory.Trim();
        ext.IsChargeable = request.IsChargeable;
        ext.ReturnedQuantity = request.ReturnedQuantity;
        ext.ReceiverName = request.ReceiverName?.Trim() ?? string.Empty;
        ext.ReporterName = request.ReporterName?.Trim() ?? string.Empty;
        ext.ClientAddress = request.ClientAddress?.Trim() ?? string.Empty;
        ext.AgreementAmount = request.AgreementAmount;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await BuildReturnOrderLegacyDtoAsync(companyId, order, "Devolución guardada correctamente.", ct);
    }

    public async Task<Result<ReturnOrderLegacyDetailDto>> GenerateReturnOrderLegacyAsync(
        int companyId,
        GenerateReturnOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Empresa requerida.");
        if (request.ReturnTripOrderId <= 0)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Favor de guardar para generar la devolución antes de crear el pedido retorno.");
        if (string.IsNullOrWhiteSpace(request.ItemCategory) || request.ItemCategory.Trim() == "0")
            return Result<ReturnOrderLegacyDetailDto>.Failure("Seleccione un Item.");
        if (request.ItemCategory.Trim() == "2" && request.ReturnedQuantity <= 0)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Ingrese una cantidad para el Item Tarimas");

        var order = await _dbContext.ReturnTripOrders.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.ReturnTripOrderId, ct);
        if (order is null)
            return Result<ReturnOrderLegacyDetailDto>.Failure("Devolución no encontrada.");

        var ext = await _dbContext.ReturnOrderLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.ReturnTripOrderId == order.Id, ct);
        if (ext?.ReturnOrderId > 0)
            return Result<ReturnOrderLegacyDetailDto>.Failure("El pedido retorno ya fue generado previamente.");

        var agreementId = request.AgreementId ?? order.AgreementId;
        if (agreementId.HasValue && agreementId.Value > 0)
        {
            var agreement = await _dbContext.CommercialAgreements.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == agreementId.Value, ct);
            if (agreement is not null)
            {
                var upperType = agreement.AgreementType.Trim().ToUpperInvariant();
                if ((upperType.Contains("TRASLADO") && !request.IsChargeable)
                    || (upperType.Contains("INGRESO") && request.IsChargeable))
                {
                    return Result<ReturnOrderLegacyDetailDto>.Failure(
                        "Revise el pedido, para traslados debe seleccionar Imputable y para Ingresos no debe estar seleccionado.");
                }
            }
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var reverseDispatch = new SpecializedDispatchOrder
        {
            CompanyId = companyId,
            Folio = $"RET-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            ServiceOrderId = order.OriginalServiceOrderId,
            TripReference = order.OriginalTripReference,
            CustomerId = order.CustomerId,
            CustomerName = order.CustomerName,
            OriginLocation = order.DestinationLocation,
            DestinationLocation = order.OriginLocation,
            DispatchType = "RETORNO",
            Status = "PROGRAMADO",
            IsReverseLogistics = true,
            AgreementCode = agreementId?.ToString() ?? string.Empty,
            Notes = request.Notes?.Trim() ?? order.Notes,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.SpecializedDispatchOrders.Add(reverseDispatch);
        await _dbContext.SaveChangesAsync(ct);

        order.ReturnStatus = "GENERADO";
        order.AuthorizedBy = actor;
        order.AuthorizedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = actor;
        order.UpdatedAtUtc = DateTime.UtcNow;

        if (ext is null)
        {
            ext = new ReturnOrderLegacyExtension
            {
                CompanyId = companyId,
                ReturnTripOrderId = order.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.ReturnOrderLegacyExtensions.Add(ext);
        }

        ext.ItemCategory = request.ItemCategory.Trim();
        ext.IsChargeable = request.IsChargeable;
        ext.ReturnedQuantity = request.ReturnedQuantity;
        ext.ReturnOrderId = reverseDispatch.Id;
        ext.Status = "GENERADO";
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await BuildReturnOrderLegacyDtoAsync(companyId, order, "Pedido retorno generado correctamente.", ct);
    }

    private async Task<Result<ReturnOrderLegacyDetailDto>> BuildReturnOrderLegacyDtoAsync(
        int companyId,
        ReturnTripOrder order,
        string message,
        CancellationToken ct)
    {
        var ext = await _dbContext.ReturnOrderLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.ReturnTripOrderId == order.Id, ct);

        var legs = new[]
        {
            new ReturnOrderInvertedLegDto(1, order.DestinationLocation, order.OriginLocation)
        };

        return Result<ReturnOrderLegacyDetailDto>.Success(new ReturnOrderLegacyDetailDto(
            order.Id,
            order.Folio,
            order.OriginalServiceOrderId,
            order.OriginalTripReference,
            order.CustomerId,
            order.CustomerName,
            ext?.TrackingObservationId,
            ext?.DestinationClientId,
            ext?.DestinationAddress ?? string.Empty,
            ext?.DestinationAlias ?? string.Empty,
            order.OriginLocation,
            order.DestinationLocation,
            ext?.ReturnTypeId ?? 0,
            order.ReturnType,
            ext?.ReturnDays ?? 0,
            ext?.ItemCategory ?? "0",
            ext?.IsChargeable ?? false,
            ext?.ReturnedQuantity ?? 0m,
            ext?.ReturnOrderId,
            order.AgreementId,
            order.AgreementNumber,
            ext?.AgreementAmount ?? 0m,
            ext?.ReceiverName ?? string.Empty,
            ext?.ReporterName ?? string.Empty,
            ext?.ClientAddress ?? string.Empty,
            order.ReturnStatus,
            ext?.ReturnOrderId > 0,
            order.Notes,
            message,
            legs));
    }
}
