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

public partial class BorderCrossingService
{
    public async Task<Result<DrayageTransferMovementOperationResultDto>> SaveDrayageTransferMovementLegacyAsync(
        SaveDrayageTransferMovementLegacyDto request, CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<DrayageTransferMovementOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var sbError = new StringBuilder();
        if (string.IsNullOrWhiteSpace(request.TipoMovimiento) || request.TipoMovimiento == "0") sbError.Append("- Tipo de Movimiento <br>");
        if (request.FechaMovimiento == default) sbError.Append("- Fecha de Movimiento<br>");
        if (request.IdOrigen <= 0) sbError.Append("- Origen<br>");
        if (request.IdDestino <= 0) sbError.Append("- Destino<br>");

        if (sbError.Length > 0)
            return Result<DrayageTransferMovementOperationResultDto>.Failure("Debe capturar los siguientes campos obligatorios: <br>" + sbError, "VALIDATION_ERROR");

        if (request.EsPropio && (request.IdTracto ?? 0) <= 0)
            return Result<DrayageTransferMovementOperationResultDto>.Failure("Favor de seleccionar un tracto.", "VALIDATION_ERROR");
        if (!request.EsPropio && (request.IdProveedorTransfer ?? 0) <= 0)
            return Result<DrayageTransferMovementOperationResultDto>.Failure("Favor de seleccionar un transfer.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var tipoCarga = string.IsNullOrWhiteSpace(request.TipoCarga) ? "CARGADA" : request.TipoCarga.Trim().ToUpperInvariant();
        var moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();

        DrayageTransferMovementLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.DrayageTransferMovementLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing == null)
                return Result<DrayageTransferMovementOperationResultDto>.Failure("Movimiento transfer no encontrado.", "NOT_FOUND");

            ApplyTransferMovementFields(existing, request, tipoCarga, moneda, actor);
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new DrayageTransferMovementLegacyRecord
            {
                CompanyId = request.CompanyId,
                Folio = $"TRF-MOV-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                Estatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            ApplyTransferMovementFields(entity, request, tipoCarga, moneda, actor);
            await _dbContext.DrayageTransferMovementLegacyRecords.AddAsync(entity, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<DrayageTransferMovementOperationResultDto>.Success(
            new(true, entity.Id, entity.Folio, ComputePuedeImprimir(entity.IdPedido, entity.TipoCarga), "Registro guardado"));
    }

    public async Task<Result<DrayageTransferMovementLegacyDto>> GetDrayageTransferMovementByIdLegacyAsync(
        int companyId, int id, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<DrayageTransferMovementLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _dbContext.DrayageTransferMovementLegacyRecords.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        return entity == null
            ? Result<DrayageTransferMovementLegacyDto>.Failure("Movimiento transfer no encontrado.", "NOT_FOUND")
            : Result<DrayageTransferMovementLegacyDto>.Success(MapToTransferMovementDto(entity));
    }

    public async Task<Result<string>> DeleteDrayageTransferMovementLegacyAsync(
        int companyId, int id, string user, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (id <= 0) return Result<string>.Failure("Seleccione un registro para eliminar.", "VALIDATION_ERROR");

        var entity = await _dbContext.DrayageTransferMovementLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (entity == null) return Result<string>.Failure("Movimiento transfer no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.Estatus = "CANCELADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Movimiento transfer eliminado correctamente.");
    }

    public Task<Result<DrayageTransferLookupResultDto>> FindTransferTrailerByEconomicNumberLegacyAsync(
        int companyId, string economicNumber, CancellationToken cancellationToken = default) =>
        FindTransferEquipmentAsync(companyId, economicNumber, isTractor: false, cancellationToken);

    public Task<Result<DrayageTransferLookupResultDto>> FindTransferTractorByEconomicNumberLegacyAsync(
        int companyId, string economicNumber, bool esPropio, CancellationToken cancellationToken = default) =>
        !esPropio
            ? Task.FromResult(Result<DrayageTransferLookupResultDto>.Failure("Favor de marcar unidad propia para buscar tracto.", "INVALID_OPERATION"))
            : FindTransferEquipmentAsync(companyId, economicNumber, isTractor: true, cancellationToken);

    public async Task<Result<DrayageTransferLookupResultDto>> FindTransferOrderByIdLegacyAsync(
        int companyId, int idPedido, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<DrayageTransferLookupResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (idPedido <= 0) return Result<DrayageTransferLookupResultDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var order = await _dbContext.AssignmentOrders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && !o.IsDeleted && o.Id == idPedido, cancellationToken);
        if (order != null)
            return Result<DrayageTransferLookupResultDto>.Success(new(true, order.Id, order.Folio, order.Status, "Pedido encontrado."));

        var hist = await _dbContext.DrayageTransferMovementLegacyRecords.AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.IdPedido == idPedido)
            .OrderByDescending(m => m.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return hist != null
            ? Result<DrayageTransferLookupResultDto>.Success(new(true, idPedido, hist.Folio, hist.Cliente, "Pedido encontrado."))
            : Result<DrayageTransferLookupResultDto>.Failure("Pedido no encontrado.", "NOT_FOUND");
    }

    public async Task<Result<DrayageTransferSegmentOperationResultDto>> SaveDrayageTransferSegmentLegacyAsync(
        SaveDrayageTransferSegmentLegacyDto request, CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<DrayageTransferSegmentOperationResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.IdMovimientoTransfer <= 0 || string.IsNullOrWhiteSpace(request.Accion))
            return Result<DrayageTransferSegmentOperationResultDto>.Failure("Movimiento transfer y acción son obligatorios.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var accion = request.Accion.Trim().ToUpperInvariant();
        var fechaEvento = request.FechaEvento == default ? DateTime.UtcNow : request.FechaEvento;

        DrayageTransferSegmentTrackingLegacyRecord segment;
        if (request.Id > 0)
        {
            var existing = await _dbContext.DrayageTransferSegmentTrackingLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (existing == null)
                return Result<DrayageTransferSegmentOperationResultDto>.Failure("Segmento de seguimiento no encontrado.", "NOT_FOUND");

            existing.Accion = accion;
            existing.FechaEvento = fechaEvento;
            existing.IdOrden = request.IdOrden;
            existing.IdBitacora = request.IdBitacora;
            existing.IdRemolque = request.IdRemolque;
            existing.Observaciones = request.Observaciones;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            segment = existing;
        }
        else
        {
            segment = new DrayageTransferSegmentTrackingLegacyRecord
            {
                IdMovimientoTransfer = request.IdMovimientoTransfer,
                Accion = accion,
                FechaEvento = fechaEvento,
                IdOrden = request.IdOrden,
                IdBitacora = request.IdBitacora,
                IdRemolque = request.IdRemolque,
                Observaciones = request.Observaciones,
                Estatus = "ACTIVO",
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.DrayageTransferSegmentTrackingLegacyRecords.AddAsync(segment, cancellationToken);
        }

        var parent = await _dbContext.DrayageTransferMovementLegacyRecords
            .FirstOrDefaultAsync(m => m.Id == request.IdMovimientoTransfer && m.CompanyId == request.CompanyId && !m.IsDeleted, cancellationToken);
        if (parent != null)
        {
            parent.Estatus = accion switch
            {
                "CONFIRMADO" => "CONFIRMADO",
                "INICIO" => "EN_CURSO",
                "FIN" => "COMPLETADO",
                _ => parent.Estatus
            };
            parent.UpdatedAtUtc = DateTime.UtcNow;
            parent.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<DrayageTransferSegmentOperationResultDto>.Success(
            new(true, segment.Id, "Seguimiento de tramo transfer guardado correctamente."));
    }

    public async Task<Result<IReadOnlyList<DrayageTransferSegmentLegacyDto>>> GetDrayageTransferSegmentsLegacyAsync(
        int companyId, int idMovimientoTransfer, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DrayageTransferSegmentLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await _dbContext.DrayageTransferSegmentTrackingLegacyRecords.AsNoTracking()
            .Where(s => s.CompanyId == companyId && s.IdMovimientoTransfer == idMovimientoTransfer && !s.IsDeleted)
            .OrderBy(s => s.FechaEvento).ThenBy(s => s.Id)
            .Select(s => new DrayageTransferSegmentLegacyDto(
                s.Id, s.IdMovimientoTransfer, s.Accion, s.FechaEvento, s.IdOrden, s.IdBitacora, s.IdRemolque, s.Observaciones, s.Estatus, s.CompanyId))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<DrayageTransferSegmentLegacyDto>>.Success(list);
    }

    public async Task<Result<string>> DeleteDrayageTransferSegmentLegacyAsync(
        int companyId, int id, string user, CancellationToken cancellationToken = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var segment = await _dbContext.DrayageTransferSegmentTrackingLegacyRecords
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted, cancellationToken);
        if (segment == null) return Result<string>.Failure("Segmento de seguimiento no encontrado.", "NOT_FOUND");

        segment.IsDeleted = true;
        segment.Estatus = "CANCELADO";
        segment.DeletedAtUtc = DateTime.UtcNow;
        segment.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Seguimiento eliminado correctamente.");
    }

    public async Task<Result<string>> UpdateDrayageTransferTrailerLegacyAsync(
        UpdateDrayageTransferTrailerLegacyDto request, CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0) return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.IdMovimientoTransfer <= 0 || request.IdRemolque <= 0)
            return Result<string>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "VALIDATION_ERROR");

        var parent = await _dbContext.DrayageTransferMovementLegacyRecords
            .FirstOrDefaultAsync(m => m.Id == request.IdMovimientoTransfer && m.CompanyId == request.CompanyId && !m.IsDeleted, cancellationToken);
        if (parent == null)
            return Result<string>.Failure("No fue posible actualizar el remolque, por favor intente de nuevo.", "NOT_FOUND");

        parent.IdRemolque = request.IdRemolque;
        parent.UpdatedAtUtc = DateTime.UtcNow;
        parent.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Se actualizó el remolque correctamente.");
    }

    private async Task<Result<DrayageTransferLookupResultDto>> FindTransferEquipmentAsync(
        int companyId, string economicNumber, bool isTractor, CancellationToken cancellationToken)
    {
        var label = isTractor ? "Tracto" : "Remolque";
        if (companyId <= 0) return Result<DrayageTransferLookupResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var code = economicNumber?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(code))
            return Result<DrayageTransferLookupResultDto>.Failure($"{label} no encontrado.", "NOT_FOUND");

        var unit = await _dbContext.Units.AsNoTracking()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && !u.IsDeleted && u.EconomicNumber == code, cancellationToken);
        if (unit != null)
            return Result<DrayageTransferLookupResultDto>.Success(new(true, unit.Id, unit.EconomicNumber, unit.UnitType, $"{label} encontrado."));

        var hist = isTractor
            ? await _dbContext.DrayageTransferMovementLegacyRecords.AsNoTracking()
                .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.Tracto == code && m.IdTracto > 0)
                .OrderByDescending(m => m.Id)
                .Select(m => new { Id = m.IdTracto!.Value, Info = (string?)null })
                .FirstOrDefaultAsync(cancellationToken)
            : await _dbContext.DrayageTransferMovementLegacyRecords.AsNoTracking()
                .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.Remolque == code && m.IdRemolque > 0)
                .OrderByDescending(m => m.Id)
                .Select(m => new { Id = m.IdRemolque!.Value, Info = m.Linea })
                .FirstOrDefaultAsync(cancellationToken);

        return hist != null
            ? Result<DrayageTransferLookupResultDto>.Success(new(true, hist.Id, code, hist.Info, $"{label} encontrado."))
            : Result<DrayageTransferLookupResultDto>.Failure($"{label} no encontrado.", "NOT_FOUND");
    }

    private static bool ComputePuedeImprimir(int? idPedido, string tipoCarga) =>
        (idPedido ?? 0) > 0 || ((idPedido ?? 0) == 0 && string.Equals(tipoCarga, "VACIA", StringComparison.OrdinalIgnoreCase));

    private static void ApplyTransferMovementFields(
        DrayageTransferMovementLegacyRecord entity, SaveDrayageTransferMovementLegacyDto request, string tipoCarga, string moneda, string actor)
    {
        entity.QuienSolicita = request.QuienSolicita;
        entity.TipoMovimiento = request.TipoMovimiento;
        entity.FechaMovimiento = request.FechaMovimiento;
        entity.HoraMovimiento = request.HoraMovimiento;
        entity.MinutosMovimiento = request.MinutosMovimiento;
        entity.IdRemolque = request.IdRemolque;
        entity.Remolque = request.Remolque;
        entity.Linea = request.Linea;
        entity.TipoCarga = tipoCarga;
        entity.Moneda = moneda;
        entity.IdOrigen = request.IdOrigen;
        entity.Origen = request.Origen;
        entity.IdDestino = request.IdDestino;
        entity.Destino = request.Destino;
        entity.IdPedido = request.IdPedido;
        entity.IdCliente = request.IdCliente;
        entity.Cliente = request.Cliente;
        entity.IdProveedorTransfer = request.IdProveedorTransfer;
        entity.ProveedorTransfer = request.ProveedorTransfer;
        entity.Costo = request.Costo;
        entity.EsPropio = request.EsPropio;
        entity.IdTracto = request.IdTracto;
        entity.Tracto = request.Tracto;
        entity.Operador = request.Operador;
        if (request.EsFalso && !entity.EsMovimientoEnFalso)
        {
            entity.FechaMovimientoEnFalso = DateTime.UtcNow;
            entity.UserMovimientoEnFalso = actor;
        }
        entity.EsMovimientoEnFalso = request.EsFalso;
        entity.Observaciones = request.Observaciones;
        entity.IdSolicitudServicio = request.IdSolicitudServicio;
    }

    private static DrayageTransferMovementLegacyDto MapToTransferMovementDto(DrayageTransferMovementLegacyRecord e) => new(
        e.Id, e.Folio, e.Estatus, ComputePuedeImprimir(e.IdPedido, e.TipoCarga), e.QuienSolicita, e.TipoMovimiento,
        e.FechaMovimiento, e.HoraMovimiento, e.MinutosMovimiento, e.IdRemolque, e.Remolque, e.Linea, e.TipoCarga,
        e.Moneda, e.IdOrigen, e.Origen, e.IdDestino, e.Destino, e.IdPedido, e.IdCliente, e.Cliente,
        e.IdProveedorTransfer, e.ProveedorTransfer, e.Costo, e.EsPropio, e.IdTracto, e.Tracto, e.Operador,
        e.EsMovimientoEnFalso, e.FechaMovimientoEnFalso, e.UserMovimientoEnFalso, e.Observaciones, e.IdSolicitudServicio, e.CompanyId);
}
