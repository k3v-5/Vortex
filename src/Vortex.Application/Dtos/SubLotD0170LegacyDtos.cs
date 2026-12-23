using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AccountToAccountTransferDto(
    int Id,
    string? Folio,
    string? ReferenciaEgreso,
    string? ReferenciaIngreso,
    DateTime? Fecha,
    decimal Monto,
    int IdBancoA,
    int IdBancoB,
    decimal TipoCambio,
    int? IdPolizaContable,
    string Estatus,
    int CompanyId);

public record CreateAccountToAccountTransferLegacyRequest(
    int Id,
    string? ReferenciaEgreso,
    string? ReferenciaIngreso,
    DateTime? Fecha,
    decimal Monto,
    int IdBancoA,
    int IdBancoB,
    decimal TipoCambio,
    string? FolioMovimiento,
    string? User,
    int CompanyId,
    bool PeriodClosed = false);

public record AccountToAccountTransferOperationResult(
    bool Success,
    int Id,
    int? IdPolizaContable,
    string Message);

public record AccountToAccountTransferV2Dto(
    int Id,
    string? FolioMovimientoEgreso,
    string? ReferenciaEgreso,
    DateTime? FechaEgreso,
    decimal MontoEgreso,
    decimal TipoCambioEgreso,
    string? FolioMovimientoIngreso,
    string? ReferenciaIngreso,
    DateTime? FechaIngreso,
    decimal MontoIngreso,
    decimal TipoCambioIngreso,
    bool EsCompraVentaDolar,
    int IdBancoA,
    int IdBancoB,
    int? IdDepositoEgreso,
    int? IdDepositoIngreso,
    int? IdPolizaDiario,
    string Estatus,
    int CompanyId);

public record SaveAccountToAccountTransferV2LegacyRequest(
    int Id,
    string? FolioMovimientoEgreso,
    string? ReferenciaEgreso,
    DateTime? FechaEgreso,
    decimal MontoEgreso,
    decimal TipoCambioEgreso,
    string? FolioMovimientoIngreso,
    string? ReferenciaIngreso,
    DateTime? FechaIngreso,
    decimal MontoIngreso,
    decimal TipoCambioIngreso,
    bool EsCompraVentaDolar,
    string? MonedaEgreso,
    string? MonedaIngreso,
    int IdBancoA,
    int IdBancoB,
    string? User,
    int CompanyId,
    bool PeriodClosedEgreso = false,
    bool PeriodClosedIngreso = false);

public record AccountToAccountTransferV2OperationResult(
    bool Success,
    int Id,
    int? IdDepositoEgreso,
    int? IdDepositoIngreso,
    int? IdPolizaDiario,
    string Message);

public record MarkDeadheadMovementLegacyRequest(
    int IdMovimientoTransfer,
    int? IdViaje,
    int? IdTracto,
    int? IdOperador,
    string? Motivo,
    string? User,
    int CompanyId);

public record DeadheadMovementOperationResult(
    bool Success,
    int Id,
    string Message);

public record YardMovementLegacyDto(
    int Id,
    string TipoMovimiento,
    DateTime FechaMovimiento,
    string? HoraMovimiento,
    string? MinutosMovimiento,
    int IdTracto,
    int? IdOperador,
    string? NombreOperador,
    int? IdRemolque,
    string? Linea,
    string TipoCarga,
    int IdOrigen,
    int IdDestino,
    int? IdPedido,
    int? IdCliente,
    bool EsMovimientoEnFalso,
    DateTime? FechaMovimientoEnFalso,
    string? UserMovimientoEnFalso,
    string? Observaciones,
    int? IdSolicitudServicio,
    string EstatusMovimiento,
    int CompanyId);

public record SaveYardMovementLegacyRequest(
    int Id,
    string TipoMovimiento,
    DateTime FechaMovimiento,
    string? HoraMovimiento,
    string? MinutosMovimiento,
    int IdTracto,
    int? IdOperador,
    string? NombreOperador,
    int? IdRemolque,
    string? Linea,
    string TipoCarga,
    int IdOrigen,
    int IdDestino,
    int? IdPedido,
    int? IdCliente,
    bool EsFalso,
    string? Observaciones,
    int? IdSolicitudServicio,
    string? User,
    int CompanyId);

public record YardMovementOperationResult(
    bool Success,
    int Id,
    string Message);

public record YardEquipmentSearchResultDto(
    bool Found,
    int? EquipmentId,
    string? EconomicNumber,
    string? Linea,
    string Message);

public record PettyCashMovementLegacyDto(
    int Id,
    int IdCajaChica,
    int? IdProveedor,
    int? IdTrabajador,
    string? Folio,
    DateTime Fecha,
    int? IdConcepto,
    string? TipoComprobante,
    string? Observaciones,
    decimal Subtotal,
    decimal Neto,
    int? IdXml,
    int? IdPdf,
    bool ConDepositoATesoreria,
    string Estatus,
    int CompanyId,
    List<PettyCashMovementTaxLegacyDto>? Impuestos = null);

public record SavePettyCashMovementLegacyRequest(
    int Id,
    int IdCajaChica,
    int? IdProveedor,
    int? IdTrabajador,
    string? Folio,
    DateTime Fecha,
    int? IdConcepto,
    string? TipoComprobante,
    string? Observaciones,
    decimal Neto,
    decimal? Subtotal,
    int? IdXml,
    int? IdPdf,
    bool ConDeposito,
    string? User,
    int CompanyId);

public record PettyCashMovementOperationResult(
    bool Success,
    int Id,
    string Message);

public record PettyCashMovementTaxLegacyDto(
    int Id,
    int IdMovimiento,
    string TipoImpuesto,
    decimal Cargo,
    decimal Porcentaje,
    decimal Importe,
    string Estatus);

public record SavePettyCashMovementTaxLegacyRequest(
    int Id,
    int IdMovimiento,
    string TipoImpuesto,
    decimal Cargo,
    decimal Porcentaje,
    decimal Importe,
    string? User);

public record PettyCashMovementTaxOperationResult(
    bool Success,
    int Id,
    string Message);
