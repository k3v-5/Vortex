using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record SavePettyCashMovementDetailDto(
    int Id,
    int IdMovimiento,
    int? IdProveedor,
    string? Proveedor,
    string? Folio,
    DateTime? Fecha,
    string? Concepto,
    string TipoComprobante,
    string? Observaciones,
    decimal SubTotal,
    decimal Neto,
    int? IdXml,
    int? IdPdf,
    int? IdFactura,
    int? IdFacturaCxp,
    int CompanyId,
    string? User
);

public record PettyCashMovementDetailResponseDto(
    int Id,
    string Message,
    bool Success,
    PettyCashMovementDetailRecord? Record = null,
    List<PettyCashMovementTaxRecord>? Taxes = null
);

public record AddPettyCashDetailTaxDto(
    int DetailId,
    string TipoImpuesto,
    decimal Porcentaje,
    decimal Cargo,
    decimal Importe,
    int CompanyId,
    string? User
);

public record SavePettyCashCashMovementDto(
    int Id,
    int IdCajaChica,
    int? IdProveedor,
    int? IdTrabajador,
    string? Folio,
    DateTime? Fecha,
    string TipoComprobante,
    string? Observaciones,
    decimal SubTotal,
    decimal Neto,
    int? IdXml,
    int? IdPdf,
    int IdConcepto,
    int TipoMov,
    string? Concepto,
    int CompanyId,
    string? User
);

public record PettyCashCashMovementResponseDto(
    int Id,
    string Message,
    bool Success,
    PettyCashCashMovementRecord? Record = null,
    List<PettyCashMovementTaxRecord>? Taxes = null
);

public record SaveForeignTrailerMovementDto(
    int Id,
    int IdUnidad,
    int IdBodega,
    int IdCliente,
    int TipoMovimientoCaja,
    string? TipoMovimiento,
    string? SubtipoMovimiento,
    decimal ImporteMovimiento,
    string Moneda,
    decimal TipoDeCambio,
    int IdProveedor,
    DateTime? FechaMovimiento,
    DateTime? FechaProgramada,
    int IdLinea,
    string? Observaciones,
    int? IdPedido,
    string? SubCliente,
    string? Agencia,
    string? Destino,
    string? Ruta,
    bool PendienteEnviarDatos,
    int? IdSubCliente,
    int? IdAgencia,
    int? IdOrigen,
    int? IdDestino,
    int? IdUnidadMovimiento,
    int? IdTrabajadorMovimiento,
    bool EstatusCaja,
    int CompanyId,
    string? User
);

public record ForeignTrailerMovementResponseDto(
    int Id,
    string Message,
    bool Success,
    ForeignTrailerInterchangeMovementRecord? Record = null
);

public record OriginDestinationDistributionDto(
    int IdOrigen,
    int IdDestino,
    string NombreOrigen,
    string NombreDestino
);

public record SaveForeignTrailerLarmontMovementDto(
    int Id,
    int? IdMovimientoMaster,
    int IdUnidad,
    int IdBodega,
    int IdCliente,
    string? SubtipoMovimiento,
    decimal ImporteMovimiento,
    string Moneda,
    decimal TipoDeCambio,
    int IdProveedor,
    DateTime? FechaColocador,
    string? Colocador,
    DateTime? FechaRecoleccion,
    DateTime? FechaCruce,
    int IdLinea,
    string? Observaciones,
    int? IdPedido,
    string? SubCliente,
    string? Agencia,
    string? Destino,
    string? Ruta,
    string? TipoRuta,
    bool PendienteEnviarDatos,
    bool PendienteCruce,
    int? IdSubCliente,
    int? IdAgencia,
    int? IdOrigen,
    int? IdDestino,
    int? IdUnidadMovimiento,
    bool EstatusCaja,
    int CompanyId,
    string? User
);

public record ForeignTrailerLarmontMovementResponseDto(
    int Id,
    string Message,
    bool Success,
    ForeignTrailerLarmontMovementRecord? Record = null
);

public record OrderTrailerUnitDto(
    int IdBitacora,
    int IdCaja,
    string Caja
);

public record SaveAdvancedYardContainerMovementDto(
    int Id,
    DateTime? Fecha,
    int OperadorId,
    int UnidadId,
    decimal KmInicial,
    decimal KmFinal,
    int TipoMovimientoId,
    string? Observaciones,
    string? NoContenedor,
    string? Booking,
    int ClienteId,
    int? SubClienteId,
    string? Sello,
    int LocalidadOrigenId,
    int LocalidadPosicionamientoId,
    int LocalidadDestinoId,
    int TamanoId,
    int EstatusContenedorId,
    int SubEstatusContenedorId,
    string? CodigoPostal,
    DateTime? FechaSalidaRuta,
    DateTime? FechaLlegadaCliente,
    DateTime? FechaSalidaCliente,
    DateTime? FechaLlegadaPuerto,
    DateTime? FechaIngresoContenedor,
    int? TipoGastoId,
    decimal Importe,
    int UnidadNegocioId,
    int CompanyId,
    string? User
);

public record AdvancedYardContainerMovementResponseDto(
    int Id,
    string Message,
    bool Success,
    AdvancedYardContainerMovementRecord? Record = null
);
