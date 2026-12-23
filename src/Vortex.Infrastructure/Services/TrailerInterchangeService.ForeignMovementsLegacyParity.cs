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
    public async Task<Result<ForeignTrailerMovementResponseDto>> SaveForeignTrailerMovementLegacyAsync(
        SaveForeignTrailerMovementDto dto,
        CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
        {
            return Result<ForeignTrailerMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var exchangeRate = dto.Moneda.Equals("PESOS", StringComparison.OrdinalIgnoreCase) && dto.TipoDeCambio <= 0
            ? 1.0m
            : dto.TipoDeCambio;

        if (dto.IdUnidad <= 0 ||
            dto.IdBodega <= 0 ||
            dto.IdCliente <= 0 ||
            dto.TipoMovimientoCaja <= 0 ||
            dto.ImporteMovimiento <= 0 ||
            string.IsNullOrWhiteSpace(dto.Moneda) ||
            exchangeRate <= 0 ||
            dto.IdProveedor <= 0 ||
            dto.IdLinea <= 0)
        {
            return Result<ForeignTrailerMovementResponseDto>.Failure("Se deben capurar todos los datos requeridos", "VALIDATION_FAILED");
        }

        var actor = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User;
        ForeignTrailerInterchangeMovementRecord entity;

        if (dto.Id > 0)
        {
            var existing = await _context.ForeignTrailerInterchangeMovementRecords
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == dto.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<ForeignTrailerMovementResponseDto>.Failure("No se pudo guardar el movimiento", "NOT_FOUND");
            }

            existing.IdUnidad = dto.IdUnidad;
            existing.IdBodega = dto.IdBodega;
            existing.IdCliente = dto.IdCliente;
            existing.TipoMovimientoCaja = dto.TipoMovimientoCaja;
            existing.TipoMovimiento = dto.TipoMovimiento;
            existing.SubtipoMovimiento = dto.SubtipoMovimiento;
            existing.ImporteMovimiento = dto.ImporteMovimiento;
            existing.Moneda = dto.Moneda;
            existing.TipoDeCambio = exchangeRate;
            existing.IdProveedor = dto.IdProveedor;
            existing.FechaMovimiento = dto.FechaMovimiento;
            existing.FechaProgramada = dto.FechaProgramada;
            existing.IdLinea = dto.IdLinea;
            existing.Observaciones = dto.Observaciones;
            existing.IdPedido = dto.IdPedido;
            existing.SubCliente = dto.SubCliente;
            existing.Agencia = dto.Agencia;
            existing.Destino = dto.Destino;
            existing.Ruta = dto.Ruta;
            existing.PendienteEnviarDatos = dto.PendienteEnviarDatos;
            existing.IdSubCliente = dto.IdSubCliente;
            existing.IdAgencia = dto.IdAgencia;
            existing.IdOrigen = dto.IdOrigen;
            existing.IdDestino = dto.IdDestino;
            existing.IdUnidadMovimiento = dto.IdUnidadMovimiento;
            existing.IdTrabajadorMovimiento = dto.IdTrabajadorMovimiento;
            existing.EstatusCaja = dto.EstatusCaja;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;

            entity = existing;
        }
        else
        {
            entity = new ForeignTrailerInterchangeMovementRecord
            {
                IdUnidad = dto.IdUnidad,
                IdBodega = dto.IdBodega,
                IdCliente = dto.IdCliente,
                TipoMovimientoCaja = dto.TipoMovimientoCaja,
                TipoMovimiento = dto.TipoMovimiento,
                SubtipoMovimiento = dto.SubtipoMovimiento,
                ImporteMovimiento = dto.ImporteMovimiento,
                Moneda = dto.Moneda,
                TipoDeCambio = exchangeRate,
                IdProveedor = dto.IdProveedor,
                FechaMovimiento = dto.FechaMovimiento ?? DateTime.UtcNow,
                FechaProgramada = dto.FechaProgramada,
                IdLinea = dto.IdLinea,
                Observaciones = dto.Observaciones,
                IdPedido = dto.IdPedido,
                SubCliente = dto.SubCliente,
                Agencia = dto.Agencia,
                Destino = dto.Destino,
                Ruta = dto.Ruta,
                PendienteEnviarDatos = dto.PendienteEnviarDatos,
                IdSubCliente = dto.IdSubCliente,
                IdAgencia = dto.IdAgencia,
                IdOrigen = dto.IdOrigen,
                IdDestino = dto.IdDestino,
                IdUnidadMovimiento = dto.IdUnidadMovimiento,
                IdTrabajadorMovimiento = dto.IdTrabajadorMovimiento,
                EstatusCaja = dto.EstatusCaja,
                Estatus = "ACTIVO",
                CompanyId = dto.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.ForeignTrailerInterchangeMovementRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<ForeignTrailerMovementResponseDto>.Success(
            new ForeignTrailerMovementResponseDto(entity.Id, "El movimiento se ha guardado", true, entity));
    }

    public async Task<Result<ForeignTrailerMovementResponseDto>> GetForeignTrailerMovementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ForeignTrailerMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await _context.ForeignTrailerInterchangeMovementRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<ForeignTrailerMovementResponseDto>.Failure("Movimiento de caja extranjera no encontrado.", "NOT_FOUND");
        }

        return Result<ForeignTrailerMovementResponseDto>.Success(
            new ForeignTrailerMovementResponseDto(record.Id, "OK", true, record));
    }

    public async Task<Result<string>> DeleteForeignTrailerMovementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var existing = await _context.ForeignTrailerInterchangeMovementRecords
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

    public async Task<Result<OriginDestinationDistributionDto>> GetOriginDestinationDistributionLegacyAsync(
        int companyId,
        int originId,
        int destinationId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<OriginDestinationDistributionDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var originName = await ResolveLocalityNameAsync(companyId, originId, ct);
        var destinationName = await ResolveLocalityNameAsync(companyId, destinationId, ct);

        if (string.IsNullOrEmpty(originName) && string.IsNullOrEmpty(destinationName))
        {
            return Result<OriginDestinationDistributionDto>.Failure("Localidad origen o destino no encontrada.", "NOT_FOUND");
        }

        return Result<OriginDestinationDistributionDto>.Success(
            new OriginDestinationDistributionDto(originId, destinationId, originName, destinationName));
    }

    private async Task<string> ResolveLocalityNameAsync(int companyId, int localityId, CancellationToken ct)
    {
        if (localityId <= 0)
        {
            return string.Empty;
        }

        var legacyName = await _context.GeographicLocalityLegacyRecords
            .AsNoTracking()
            .Where(l => l.Id == localityId && l.CompanyId == companyId && !l.IsDeleted)
            .Select(l => l.LocalityName)
            .FirstOrDefaultAsync(ct);

        if (!string.IsNullOrWhiteSpace(legacyName))
        {
            return legacyName;
        }

        var modernName = await _context.GeographicLocalities
            .AsNoTracking()
            .Where(l => l.Id == localityId && l.CompanyId == companyId && !l.IsDeleted)
            .Select(l => l.Name)
            .FirstOrDefaultAsync(ct);

        return modernName ?? string.Empty;
    }
}
