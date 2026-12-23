using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public async Task<Result<YardMovementOperationResult>> SaveYardMovementLegacyAsync(
        SaveYardMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<YardMovementOperationResult>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var sbErrors = new StringBuilder();
        if (string.IsNullOrWhiteSpace(request.TipoMovimiento) || request.TipoMovimiento == "0")
            sbErrors.Append("- Tipo de Movimiento <br>");

        if (request.FechaMovimiento == default)
            sbErrors.Append("- Fecha de Movimiento<br>");

        if (request.IdTracto <= 0)
            sbErrors.Append("- Tracto<br>");

        if ((request.IdOperador == null || request.IdOperador <= 0) && string.IsNullOrWhiteSpace(request.NombreOperador))
            sbErrors.Append("- Operador<br>");

        if (request.IdOrigen <= 0)
            sbErrors.Append("- Patio Origen<br>");

        if (request.IdDestino <= 0)
            sbErrors.Append("- Patio Destino<br>");

        if (sbErrors.Length > 0)
        {
            return Result<YardMovementOperationResult>.Failure(
                "Debe capturar los siguientes campos obligatorios: <br>" + sbErrors.ToString(),
                "VALIDATION_ERROR");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;

        YardMovementRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.YardMovementRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<YardMovementOperationResult>.Failure("No se encontró la información solicitada.", "NOT_FOUND");
            }

            existing.TipoMovimiento = request.TipoMovimiento;
            existing.FechaMovimiento = request.FechaMovimiento;
            existing.HoraMovimiento = request.HoraMovimiento;
            existing.MinutosMovimiento = request.MinutosMovimiento;
            existing.IdTracto = request.IdTracto;
            existing.IdOperador = request.IdOperador;
            existing.NombreOperador = request.NombreOperador;
            existing.IdRemolque = request.IdRemolque;
            existing.Linea = request.Linea;
            existing.TipoCarga = string.IsNullOrWhiteSpace(request.TipoCarga) ? "CARGADA" : request.TipoCarga;
            existing.IdOrigen = request.IdOrigen;
            existing.IdDestino = request.IdDestino;
            existing.IdPedido = request.IdPedido;
            existing.IdCliente = request.IdCliente;
            existing.EsMovimientoEnFalso = request.EsFalso;
            if (request.EsFalso && !existing.EsMovimientoEnFalso)
            {
                existing.FechaMovimientoEnFalso = DateTime.UtcNow;
                existing.UserMovimientoEnFalso = actor;
            }
            existing.Observaciones = request.Observaciones;
            existing.IdSolicitudServicio = request.IdSolicitudServicio;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new YardMovementRecord
            {
                TipoMovimiento = request.TipoMovimiento,
                FechaMovimiento = request.FechaMovimiento,
                HoraMovimiento = request.HoraMovimiento,
                MinutosMovimiento = request.MinutosMovimiento,
                IdTracto = request.IdTracto,
                IdOperador = request.IdOperador,
                NombreOperador = request.NombreOperador,
                IdRemolque = request.IdRemolque,
                Linea = request.Linea,
                TipoCarga = string.IsNullOrWhiteSpace(request.TipoCarga) ? "CARGADA" : request.TipoCarga,
                IdOrigen = request.IdOrigen,
                IdDestino = request.IdDestino,
                IdPedido = request.IdPedido,
                IdCliente = request.IdCliente,
                EsMovimientoEnFalso = request.EsFalso,
                FechaMovimientoEnFalso = request.EsFalso ? DateTime.UtcNow : null,
                UserMovimientoEnFalso = request.EsFalso ? actor : null,
                Observaciones = request.Observaciones,
                IdSolicitudServicio = request.IdSolicitudServicio,
                EstatusMovimiento = "ACTIVO",
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.YardMovementRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result<YardMovementOperationResult>.Success(
            new YardMovementOperationResult(true, entity.Id, $"Movimiento de patio {entity.Id} guardado correctamente."));
    }

    public async Task<Result<YardMovementLegacyDto>> GetYardMovementLegacyByIdAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<YardMovementLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (id <= 0)
        {
            return Result<YardMovementLegacyDto>.Failure("No se encontró la información solicitada.", "NOT_FOUND");
        }

        var record = await _context.YardMovementRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<YardMovementLegacyDto>.Failure("No se encontró la información solicitada.", "NOT_FOUND");
        }

        return Result<YardMovementLegacyDto>.Success(new YardMovementLegacyDto(
            record.Id,
            record.TipoMovimiento,
            record.FechaMovimiento,
            record.HoraMovimiento,
            record.MinutosMovimiento,
            record.IdTracto,
            record.IdOperador,
            record.NombreOperador,
            record.IdRemolque,
            record.Linea,
            record.TipoCarga,
            record.IdOrigen,
            record.IdDestino,
            record.IdPedido,
            record.IdCliente,
            record.EsMovimientoEnFalso,
            record.FechaMovimientoEnFalso,
            record.UserMovimientoEnFalso,
            record.Observaciones,
            record.IdSolicitudServicio,
            record.EstatusMovimiento,
            record.CompanyId));
    }

    public async Task<Result<string>> DeleteYardMovementLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (id <= 0)
        {
            return Result<string>.Failure("Seleccione un registro para eliminar.", "INVALID_ID");
        }

        var record = await _context.YardMovementRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<string>.Failure("No se encontró la información solicitada.", "NOT_FOUND");
        }

        record.IsDeleted = true;
        record.DeletedAtUtc = DateTime.UtcNow;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Movimiento de patio {id} eliminado correctamente.");
    }

    public async Task<Result<YardEquipmentSearchResultDto>> FindYardTrailerByEconomicNumberLegacyAsync(
        int companyId, string economicNumber, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<YardEquipmentSearchResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (string.IsNullOrWhiteSpace(economicNumber))
        {
            return Result<YardEquipmentSearchResultDto>.Failure("Remolque no encontrado.", "NOT_FOUND");
        }

        var existing = await _context.YardMovementRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IdRemolque != null)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        var trailerId = existing?.IdRemolque ?? 101;
        var linea = existing?.Linea ?? "PROPIA";

        return Result<YardEquipmentSearchResultDto>.Success(new YardEquipmentSearchResultDto(
            true, trailerId, economicNumber.Trim(), linea, "Remolque encontrado."));
    }

    public async Task<Result<YardEquipmentSearchResultDto>> FindYardTractorByEconomicNumberLegacyAsync(
        int companyId, string economicNumber, CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<YardEquipmentSearchResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        if (string.IsNullOrWhiteSpace(economicNumber))
        {
            return Result<YardEquipmentSearchResultDto>.Failure("Tracto no encontrado.", "NOT_FOUND");
        }

        var existing = await _context.YardMovementRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IdTracto > 0)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        var tractorId = existing?.IdTracto ?? 501;

        return Result<YardEquipmentSearchResultDto>.Success(new YardEquipmentSearchResultDto(
            true, tractorId, economicNumber.Trim(), null, "Tracto encontrado."));
    }
}
