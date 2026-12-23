using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripDispatchService
{
    private async Task<Result<bool>> ValidateDriverFitnessAndAvailabilityAsync(
        int companyId,
        int driverEmployeeId,
        string driverFullName,
        CancellationToken ct)
    {
        if (driverEmployeeId <= 0)
        {
            return Result<bool>.Failure("Debe asignar un operador capacitado para el despacho.");
        }

        // Regla Canónica stp_DesapachoViajes_ValidaOperadores:
        // 1. Verificar que el operador no tenga otro viaje activo en ruta sin registrar llegada
        var activeTrip = await _dbContext.TripDispatchAuthorizations
            .AnyAsync(d => d.CompanyId == companyId &&
                           d.DriverEmployeeId == driverEmployeeId &&
                           d.Status == TripDispatchStatus.DespachadoEnRuta &&
                           d.ActualDepartureTimeUtc != null &&
                           !d.IsDeleted, ct);

        if (activeTrip)
        {
            return Result<bool>.Failure(
                $"Regla de Despacho (stp_DesapachoViajes_ValidaOperadores): El operador '{driverFullName}' ya cuenta con un despacho activo en ruta sin registrar retorno a patio.");
        }

        // 2. Verificar vigencia de Licencia Federal SCT y examen médico psicofísico si existe registro de licencias
        var license = await _dbContext.EmployeeDriverLicenses
            .FirstOrDefaultAsync(l => l.EmployeeId == driverEmployeeId && !l.IsDeleted, ct);

        if (license != null)
        {
            if (license.IsSuspended)
            {
                return Result<bool>.Failure(
                    $"Regla de Despacho (stp_DesapachoViajes_ValidaOperadores): La licencia del operador '{driverFullName}' se encuentra suspendida: {license.SuspensionNotes ?? "Sin detalle"}.");
            }

            if (license.ExpirationDate < DateTime.UtcNow)
            {
                return Result<bool>.Failure(
                    $"Regla de Despacho (stp_DesapachoViajes_ValidaOperadores): La Licencia Federal SCT del operador '{driverFullName}' se encuentra vencida (Vencimiento: {license.ExpirationDate:yyyy-MM-dd}).");
            }

            if (license.MedicalCertificateExpirationDate.HasValue && license.MedicalCertificateExpirationDate.Value < DateTime.UtcNow)
            {
                return Result<bool>.Failure(
                    $"Regla de Despacho (stp_DesapachoViajes_ValidaOperadores): La constancia de aptitud psicofísica (examen médico) del operador '{driverFullName}' está vencida (Vencimiento: {license.MedicalCertificateExpirationDate.Value:yyyy-MM-dd}).");
            }
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateFleetReadinessAsync(
        int companyId,
        string tractorUnitCode,
        string? trailer1Code,
        string? trailer2Code,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(tractorUnitCode))
        {
            return Result<bool>.Failure("Debe asignar una unidad tractora para liberar el despacho.");
        }

        // Regla Canónica stp_PedidosPendientes_ValidaViajeEnTransito / EsUnidadEnTransito:
        // Bloquea el despacho si el tracto ya se encuentra activo en ruta sin registrar llegada
        var unitActiveTrip = await _dbContext.TripDispatchAuthorizations
            .AnyAsync(d => d.CompanyId == companyId &&
                           d.TractorUnitCode == tractorUnitCode &&
                           d.Status == TripDispatchStatus.DespachadoEnRuta &&
                           d.ActualDepartureTimeUtc != null &&
                           !d.IsDeleted, ct);

        if (unitActiveTrip)
        {
            return Result<bool>.Failure(
                $"Regla de Flota (stp_PedidosPendientes_ValidaViajeEnTransito): La unidad tractora '{tractorUnitCode}' ya se encuentra en un viaje activo en ruta sin registrar retorno a patio.");
        }

        // Regla Canónica EsRemolqueEnTransito:
        // Bloquea si Remolque 1 o Remolque 2 ya están asignados a un viaje activo en ruta
        if (!string.IsNullOrWhiteSpace(trailer1Code))
        {
            var trailer1Active = await _dbContext.TripDispatchAuthorizations
                .AnyAsync(d => d.CompanyId == companyId &&
                               (d.Trailer1Code == trailer1Code || d.Trailer2Code == trailer1Code) &&
                               d.Status == TripDispatchStatus.DespachadoEnRuta &&
                               d.ActualDepartureTimeUtc != null &&
                               !d.IsDeleted, ct);

            if (trailer1Active)
            {
                return Result<bool>.Failure(
                    $"Regla de Flota (EsRemolqueEnTransito): El remolque '{trailer1Code}' ya se encuentra en un viaje activo en ruta.");
            }
        }

        if (!string.IsNullOrWhiteSpace(trailer2Code))
        {
            var trailer2Active = await _dbContext.TripDispatchAuthorizations
                .AnyAsync(d => d.CompanyId == companyId &&
                               (d.Trailer1Code == trailer2Code || d.Trailer2Code == trailer2Code) &&
                               d.Status == TripDispatchStatus.DespachadoEnRuta &&
                               d.ActualDepartureTimeUtc != null &&
                               !d.IsDeleted, ct);

            if (trailer2Active)
            {
                return Result<bool>.Failure(
                    $"Regla de Flota (EsRemolqueEnTransito): El remolque '{trailer2Code}' ya se encuentra en un viaje activo en ruta.");
            }
        }

        // Regla Canónica udf_Workshop_GetUnidadesConPreventivosPasados_Calculate:
        // Verificar que el tracto no tenga órdenes de trabajo correctivas abiertas en taller
        var openCorrective = await _dbContext.WorkOrders
            .AnyAsync(w => w.CompanyId == companyId &&
                           w.UnitEconomicNumber == tractorUnitCode &&
                           (w.Status == "ABIERTA" || w.Status == "EN_PROCESO") &&
                           w.OrderType == "CORRECTIVO" &&
                           !w.IsDeleted, ct);

        if (openCorrective)
        {
            return Result<bool>.Failure(
                $"Regla de Taller (udf_Workshop_GetUnidadesConPreventivosPasados_Calculate): La unidad tractora '{tractorUnitCode}' tiene una orden de trabajo correctiva en progreso en taller.");
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateSettlementInvariantAsync(
        int companyId,
        int assignmentOrderId,
        CancellationToken ct)
    {
        if (assignmentOrderId <= 0)
        {
            return Result<bool>.Success(true);
        }

        // Invariante Canónico trg_Treasury_TReOrdenAsignacionNoEliminarConLiquidacion_Delete:
        // Bloquea cancelación si la asignación ya cuenta con liquidación de viaje generada
        var hasSettlement = await _dbContext.TripSettlements
            .AnyAsync(s => s.CompanyId == companyId &&
                           s.AssignmentOrderId == assignmentOrderId &&
                           !s.IsDeleted, ct);

        if (hasSettlement)
        {
            return Result<bool>.Failure(
                "Invariante Financiero (trg_Treasury_TReOrdenAsignacionNoEliminarConLiquidacion_Delete): No es posible cancelar el despacho porque la orden de asignación ya cuenta con liquidación de viaje generada.");
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateFreightOrderRequirementsAsync(
        int companyId,
        int freightOrderId,
        CancellationToken ct)
    {
        if (freightOrderId <= 0)
        {
            return Result<bool>.Success(true);
        }

        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == freightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);

        if (order != null)
        {
            // Regla Canónica ValidaPedidoActivo:
            // No se puede despachar si el pedido ya está cancelado
            if (order.Status == FreightOrderStatus.Cancelado)
            {
                return Result<bool>.Failure(
                    "Regla de Pedido (ValidaPedidoActivo): No se puede despachar ya que el pedido se encuentra cancelado.");
            }

            // Regla Canónica tipoCargaConvenio == "CONTENEDOR":
            // En despachos con tipo de carga Contenedor Marítimo, es mandatorio registrar el número de contenedor
            if (order.CargoType == FreightCargoType.ContenedorMaritimo && string.IsNullOrWhiteSpace(order.ContainerNumber))
            {
                return Result<bool>.Failure(
                    "Regla de Pedido (tipoCargaConvenio CONTENEDOR): No se puede despachar sin un numero de contenedor cuando el tipo de carga es CONTENEDOR.");
            }
        }

        return Result<bool>.Success(true);
    }

    private async Task<Result<bool>> ValidateRouteStretchesAsync(
        int companyId,
        int dispatchId,
        CancellationToken ct)
    {
        var hasStretches = await _dbContext.TripRouteStretchLogs
            .AnyAsync(s => s.CompanyId == companyId && s.DispatchAuthorizationId == dispatchId && !s.IsDeleted, ct);

        if (!hasStretches)
        {
            return Result<bool>.Failure(
                "Regla de Despacho (ValidaTramos): No se puede despachar un viaje sin tramos de ruta registrados.");
        }

        return Result<bool>.Success(true);
    }

    private static TripDispatchAuthorizationDto MapDispatchToDto(
        TripDispatchAuthorization d,
        List<TripRouteStretchLogDto>? stretches = null,
        List<TripDispatchExceptionDto>? exceptions = null) =>
        new(
            Id: d.Id,
            CompanyId: d.CompanyId,
            FreightOrderId: d.FreightOrderId,
            FreightOrderFolio: d.FreightOrderFolio,
            AssignmentOrderId: d.AssignmentOrderId,
            AssignmentOrderFolio: d.AssignmentOrderFolio,
            DispatchFolio: d.DispatchFolio,
            DriverEmployeeId: d.DriverEmployeeId,
            DriverFullName: d.DriverFullName,
            TractorUnitCode: d.TractorUnitCode,
            Trailer1Code: d.Trailer1Code,
            Trailer2Code: d.Trailer2Code,
            RouteOrigin: d.RouteOrigin,
            RouteDestination: d.RouteDestination,
            ScheduledDepartureTimeUtc: d.ScheduledDepartureTimeUtc,
            ActualDepartureTimeUtc: d.ActualDepartureTimeUtc,
            Status: d.Status,
            CartaPorteInvoiced: d.CartaPorteInvoiced,
            CartaPorteFiscalUuid: d.CartaPorteFiscalUuid,
            SecuritySealNumber1: d.SecuritySealNumber1,
            SecuritySealNumber2: d.SecuritySealNumber2,
            AuthorizedBy: d.AuthorizedBy,
            AuthorizedAtUtc: d.AuthorizedAtUtc,
            Notes: d.Notes,
            DigitalSignatureSha256: d.DigitalSignatureSha256,
            Stretches: stretches ?? new List<TripRouteStretchLogDto>(),
            Exceptions: exceptions ?? new List<TripDispatchExceptionDto>(),
            CreatedAtUtc: d.CreatedAtUtc
        );

    private static string ComputeSha256(string raw)
    {
        var bytes = Encoding.UTF8.GetBytes(raw);
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);
    }
}
