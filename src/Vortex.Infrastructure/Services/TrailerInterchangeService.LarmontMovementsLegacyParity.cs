using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrailerInterchangeService
{
    public async Task<Result<ForeignTrailerLarmontMovementResponseDto>> SaveForeignTrailerLarmontMovementLegacyAsync(
        SaveForeignTrailerLarmontMovementDto dto,
        CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
        {
            return Result<ForeignTrailerLarmontMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var exchangeRate = dto.Moneda.Equals("PESOS", StringComparison.OrdinalIgnoreCase) && dto.TipoDeCambio <= 0
            ? 1.0m
            : dto.TipoDeCambio;

        if (dto.IdUnidad <= 0 ||
            dto.IdBodega <= 0 ||
            dto.IdCliente <= 0 ||
            string.IsNullOrWhiteSpace(dto.Colocador) ||
            dto.ImporteMovimiento <= 0 ||
            string.IsNullOrWhiteSpace(dto.Moneda) ||
            exchangeRate <= 0 ||
            dto.IdProveedor <= 0 ||
            dto.IdLinea <= 0)
        {
            return Result<ForeignTrailerLarmontMovementResponseDto>.Failure("Se deben capurar todos los datos requeridos", "VALIDATION_FAILED");
        }

        if (!dto.FechaColocador.HasValue && !dto.FechaRecoleccion.HasValue && !dto.FechaCruce.HasValue)
        {
            return Result<ForeignTrailerLarmontMovementResponseDto>.Failure("Se debe capturar al menos una fecha", "VALIDATION_FAILED");
        }

        var actor = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User;
        ForeignTrailerLarmontMovementRecord entity;

        if (dto.Id > 0)
        {
            var existing = await _context.ForeignTrailerLarmontMovementRecords
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == dto.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<ForeignTrailerLarmontMovementResponseDto>.Failure("No se pudo guardar el movimiento", "NOT_FOUND");
            }

            existing.IdMovimientoMaster = dto.IdMovimientoMaster;
            existing.IdUnidad = dto.IdUnidad;
            existing.IdBodega = dto.IdBodega;
            existing.IdCliente = dto.IdCliente;
            existing.SubtipoMovimiento = dto.SubtipoMovimiento;
            existing.ImporteMovimiento = dto.ImporteMovimiento;
            existing.Moneda = dto.Moneda;
            existing.TipoDeCambio = exchangeRate;
            existing.IdProveedor = dto.IdProveedor;
            existing.FechaColocador = dto.FechaColocador;
            existing.Colocador = dto.Colocador;
            existing.FechaRecoleccion = dto.FechaRecoleccion;
            existing.FechaCruce = dto.FechaCruce;
            existing.IdLinea = dto.IdLinea;
            existing.Observaciones = dto.Observaciones;
            existing.IdPedido = dto.IdPedido;
            existing.SubCliente = dto.SubCliente;
            existing.Agencia = dto.Agencia;
            existing.Destino = dto.Destino;
            existing.Ruta = dto.Ruta;
            existing.TipoRuta = dto.TipoRuta;
            existing.PendienteEnviarDatos = dto.PendienteEnviarDatos;
            existing.PendienteCruce = dto.PendienteCruce;
            existing.IdSubCliente = dto.IdSubCliente;
            existing.IdAgencia = dto.IdAgencia;
            existing.IdOrigen = dto.IdOrigen;
            existing.IdDestino = dto.IdDestino;
            existing.IdUnidadMovimiento = dto.IdUnidadMovimiento;
            existing.EstatusCaja = dto.EstatusCaja;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;

            entity = existing;
        }
        else
        {
            entity = new ForeignTrailerLarmontMovementRecord
            {
                IdMovimientoMaster = dto.IdMovimientoMaster,
                IdUnidad = dto.IdUnidad,
                IdBodega = dto.IdBodega,
                IdCliente = dto.IdCliente,
                SubtipoMovimiento = dto.SubtipoMovimiento,
                ImporteMovimiento = dto.ImporteMovimiento,
                Moneda = dto.Moneda,
                TipoDeCambio = exchangeRate,
                IdProveedor = dto.IdProveedor,
                FechaColocador = dto.FechaColocador,
                Colocador = dto.Colocador,
                FechaRecoleccion = dto.FechaRecoleccion,
                FechaCruce = dto.FechaCruce,
                IdLinea = dto.IdLinea,
                Observaciones = dto.Observaciones,
                IdPedido = dto.IdPedido,
                SubCliente = dto.SubCliente,
                Agencia = dto.Agencia,
                Destino = dto.Destino,
                Ruta = dto.Ruta,
                TipoRuta = dto.TipoRuta,
                PendienteEnviarDatos = dto.PendienteEnviarDatos,
                PendienteCruce = dto.PendienteCruce,
                IdSubCliente = dto.IdSubCliente,
                IdAgencia = dto.IdAgencia,
                IdOrigen = dto.IdOrigen,
                IdDestino = dto.IdDestino,
                IdUnidadMovimiento = dto.IdUnidadMovimiento,
                EstatusCaja = dto.EstatusCaja,
                Estatus = "ACTIVO",
                CompanyId = dto.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.ForeignTrailerLarmontMovementRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<ForeignTrailerLarmontMovementResponseDto>.Success(
            new ForeignTrailerLarmontMovementResponseDto(entity.Id, "El movimiento se ha guardado", true, entity));
    }

    public async Task<Result<ForeignTrailerLarmontMovementResponseDto>> GetForeignTrailerLarmontMovementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ForeignTrailerLarmontMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await _context.ForeignTrailerLarmontMovementRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<ForeignTrailerLarmontMovementResponseDto>.Failure("Movimiento LARMONT no encontrado.", "NOT_FOUND");
        }

        return Result<ForeignTrailerLarmontMovementResponseDto>.Success(
            new ForeignTrailerLarmontMovementResponseDto(record.Id, "OK", true, record));
    }

    public async Task<Result<string>> DeleteForeignTrailerLarmontMovementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var existing = await _context.ForeignTrailerLarmontMovementRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("El registro no se pudo eliminar", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = actor;
        existing.Estatus = "CANCELADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{id}</b> fue Cancelado!.");
    }

    public async Task<Result<OrderTrailerUnitDto>> GetOrderTrailerUnitLegacyAsync(
        int companyId,
        int idBitacora,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<OrderTrailerUnitDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var trip = await _context.TripLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == idBitacora && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (trip == null || !trip.TrailerUnitId.HasValue || trip.TrailerUnitId.Value <= 0)
        {
            return Result<OrderTrailerUnitDto>.Failure("Bitácora o caja de pedido no encontrada.", "NOT_FOUND");
        }

        var economicNumber = trip.TrailerEconomicNumber;
        if (string.IsNullOrWhiteSpace(economicNumber))
        {
            economicNumber = await _context.Units
                .AsNoTracking()
                .Where(u => u.Id == trip.TrailerUnitId.Value && u.CompanyId == companyId && !u.IsDeleted)
                .Select(u => u.EconomicNumber)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        return Result<OrderTrailerUnitDto>.Success(
            new OrderTrailerUnitDto(trip.Id, trip.TrailerUnitId.Value, economicNumber));
    }
}
