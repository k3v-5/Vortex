using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── Pantalla 1: abcMovimientoTransfer.aspx ───────────────────────────────
public record SaveDrayageTransferMovementLegacyDto(
    int Id,
    int CompanyId,
    string? User,
    string? QuienSolicita,
    string TipoMovimiento,
    DateTime FechaMovimiento,
    int HoraMovimiento,
    int MinutosMovimiento,
    int? IdRemolque,
    string? Remolque,
    string? Linea,
    string? TipoCarga,
    string? Moneda,
    int IdOrigen,
    string? Origen,
    int IdDestino,
    string? Destino,
    int? IdPedido,
    int? IdCliente,
    string? Cliente,
    int? IdProveedorTransfer,
    string? ProveedorTransfer,
    decimal Costo,
    bool EsPropio,
    int? IdTracto,
    string? Tracto,
    string? Operador,
    bool EsFalso,
    string? Observaciones,
    int? IdSolicitudServicio);

public record DrayageTransferMovementLegacyDto(
    int Id,
    string Folio,
    string Estatus,
    bool PuedeImprimir,
    string? QuienSolicita,
    string TipoMovimiento,
    DateTime FechaMovimiento,
    int HoraMovimiento,
    int MinutosMovimiento,
    int? IdRemolque,
    string? Remolque,
    string? Linea,
    string TipoCarga,
    string Moneda,
    int IdOrigen,
    string? Origen,
    int IdDestino,
    string? Destino,
    int? IdPedido,
    int? IdCliente,
    string? Cliente,
    int? IdProveedorTransfer,
    string? ProveedorTransfer,
    decimal Costo,
    bool EsPropio,
    int? IdTracto,
    string? Tracto,
    string? Operador,
    bool EsMovimientoEnFalso,
    DateTime? FechaMovimientoEnFalso,
    string? UserMovimientoEnFalso,
    string? Observaciones,
    int? IdSolicitudServicio,
    int CompanyId);

public record DrayageTransferMovementOperationResultDto(
    bool Success,
    int Id,
    string Folio,
    bool PuedeImprimir,
    string Message);

public record DrayageTransferLookupResultDto(
    bool Found,
    int Id,
    string CodeOrFolio,
    string? ExtraInfo,
    string Message);

// ─── Pantalla 2: abcmovimientotransfertramo.aspx ─────────────────────────
public record SaveDrayageTransferSegmentLegacyDto(
    int Id,
    int CompanyId,
    string? User,
    int IdMovimientoTransfer,
    string Accion,
    DateTime FechaEvento,
    int? IdOrden,
    int? IdBitacora,
    int? IdRemolque,
    string? Observaciones);

public record UpdateDrayageTransferTrailerLegacyDto(
    int CompanyId,
    string? User,
    int IdMovimientoTransfer,
    int IdRemolque);

public record DrayageTransferSegmentLegacyDto(
    int Id,
    int IdMovimientoTransfer,
    string Accion,
    DateTime FechaEvento,
    int? IdOrden,
    int? IdBitacora,
    int? IdRemolque,
    string? Observaciones,
    string Estatus,
    int CompanyId);

public record DrayageTransferSegmentOperationResultDto(
    bool Success,
    int Id,
    string Message);

// ─── Pantalla 3: abcMttoPreventivo.aspx ──────────────────────────────────
public record SavePreventiveMaintenanceHeaderLegacyDto(
    int Id,
    int CompanyId,
    string? User,
    string Nombre,
    int CadaKM,
    int Aviso1,
    int Aviso2,
    string? Comentarios);

public record SavePreventiveMaintenanceDetailLegacyDto(
    int IdPreventivo,
    int IdTarea,
    string? Observaciones,
    int CompanyId,
    string? User);

public record PreventiveMaintenanceDetailItemLegacyDto(
    int Id,
    int IdPreventivo,
    int IdTarea,
    string? Observaciones);

public record PreventiveMaintenanceHeaderLegacyDto(
    int Id,
    string Nombre,
    int CadaKM,
    int Aviso1,
    int Aviso2,
    string? Comentarios,
    int CompanyId,
    IReadOnlyList<PreventiveMaintenanceDetailItemLegacyDto> Detalles);

public record PreventiveMaintenanceOperationResultDto(
    bool Success,
    int Id,
    string Message);

// ─── Pantalla 4: abcMTTOsistema.aspx ─────────────────────────────────────
public record SaveWorkshopMechanicalSystemLegacyDto(
    int Id,
    int CompanyId,
    string? User,
    string Nombre,
    string? Descripcion,
    bool IsGlobalSystemRecord = false);

public record WorkshopMechanicalSystemLegacyDto(
    int Id,
    string Nombre,
    string? Descripcion,
    bool IsGlobalSystemRecord,
    int CompanyId);

public record WorkshopMechanicalSystemOperationResultDto(
    bool Success,
    int Id,
    string Message);

// ─── Pantalla 5: abcMttoTarea.aspx ───────────────────────────────────────
public record SaveWorkshopMaintenanceTaskLegacyDto(
    int Id,
    int CompanyId,
    string? User,
    string Nombre,
    string? Descripcion,
    string? Estatus,
    int IdClasificacion,
    bool AnexarAOrdenMtto,
    int IdMttoSistema,
    int HorasEstandar,
    int MinutosEstandar);

public record WorkshopMaintenanceTaskLegacyDto(
    int Id,
    string Nombre,
    string? Descripcion,
    string Estatus,
    int IdClasificacion,
    bool AnexarAOrdenMtto,
    int IdMttoSistema,
    int HorasEstandar,
    int MinutosEstandar,
    int CompanyId);

public record WorkshopMaintenanceTaskOperationResultDto(
    bool Success,
    int Id,
    string Message);
