using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public Task<Result<AdvancedYardContainerMovementResponseDto>> SaveAdvancedYardContainerMovementLegacyAsync(
        SaveAdvancedYardContainerMovementDto dto,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.SaveAsync(_context, dto, ct);

    public Task<Result<AdvancedYardContainerMovementResponseDto>> GetAdvancedYardContainerMovementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.GetByIdAsync(_context, companyId, id, ct);

    public Task<Result<string>> DeleteAdvancedYardContainerMovementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.DeleteAsync(_context, companyId, id, user, ct);

    public Task<Result<IReadOnlyList<string>>> SearchAdvancedYardContainerMovementLegacyAsync(
        int companyId,
        string prefix,
        CancellationToken ct = default) =>
        YardContainerMovementLegacyHelper.SearchIdsAsync(_context, companyId, prefix, ct);
}

internal static class YardContainerMovementLegacyHelper
{
    public static async Task<Result<AdvancedYardContainerMovementResponseDto>> SaveAsync(
        VortexDbContext context,
        SaveAdvancedYardContainerMovementDto dto,
        CancellationToken ct)
    {
        if (dto.CompanyId <= 0)
        {
            return Result<AdvancedYardContainerMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var actor = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User;
        AdvancedYardContainerMovementRecord entity;

        if (dto.Id > 0)
        {
            var existing = await context.AdvancedYardContainerMovementRecords
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == dto.CompanyId && !x.IsDeleted, ct);

            if (existing == null)
            {
                return Result<AdvancedYardContainerMovementResponseDto>.Failure("Movimiento de contenedor no encontrado.", "NOT_FOUND");
            }

            ApplyDto(existing, dto);
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new AdvancedYardContainerMovementRecord
            {
                Estatus = "ACTIVO",
                CompanyId = dto.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            ApplyDto(entity, dto);
            entity.Fecha ??= DateTime.UtcNow;
            context.AdvancedYardContainerMovementRecords.Add(entity);
        }

        await context.SaveChangesAsync(ct);
        return Result<AdvancedYardContainerMovementResponseDto>.Success(
            new AdvancedYardContainerMovementResponseDto(entity.Id, $"Movimiento de patio contenedor {entity.Id} guardado exitosamente.|1", true, entity));
    }

    public static async Task<Result<AdvancedYardContainerMovementResponseDto>> GetByIdAsync(
        VortexDbContext context,
        int companyId,
        int id,
        CancellationToken ct)
    {
        if (companyId <= 0)
        {
            return Result<AdvancedYardContainerMovementResponseDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var record = await context.AdvancedYardContainerMovementRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<AdvancedYardContainerMovementResponseDto>.Failure("Movimiento de patio contenedor no encontrado.", "NOT_FOUND");
        }

        return Result<AdvancedYardContainerMovementResponseDto>.Success(
            new AdvancedYardContainerMovementResponseDto(record.Id, "OK", true, record));
    }

    public static async Task<Result<string>> DeleteAsync(
        VortexDbContext context,
        int companyId,
        int id,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var existing = await context.AdvancedYardContainerMovementRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
        {
            return Result<string>.Failure("Movimiento de patio contenedor no encontrado.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = actor;
        existing.Estatus = "ELIMINADO";

        await context.SaveChangesAsync(ct);
        return Result<string>.Success($"Movimiento de patio {id} eliminado correctamente.");
    }

    public static async Task<Result<IReadOnlyList<string>>> SearchIdsAsync(
        VortexDbContext context,
        int companyId,
        string prefix,
        CancellationToken ct)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<string>>.Failure("Empresa requerida.", "INVALID_COMPANY");
        }

        var search = prefix?.Trim() ?? string.Empty;
        var ids = await context.AdvancedYardContainerMovementRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.Id)
            .Select(x => x.Id)
            .ToListAsync(ct);

        IReadOnlyList<string> list = ids
            .Select(id => id.ToString())
            .Where(idText => string.IsNullOrEmpty(search) || idText.Contains(search, StringComparison.Ordinal))
            .Take(20)
            .ToList();

        return Result<IReadOnlyList<string>>.Success(list);
    }

    private static void ApplyDto(AdvancedYardContainerMovementRecord target, SaveAdvancedYardContainerMovementDto dto)
    {
        target.Fecha = dto.Fecha;
        target.OperadorId = dto.OperadorId;
        target.UnidadId = dto.UnidadId;
        target.KmInicial = dto.KmInicial;
        target.KmFinal = dto.KmFinal;
        target.TipoMovimientoId = dto.TipoMovimientoId;
        target.Observaciones = dto.Observaciones;
        target.NoContenedor = dto.NoContenedor;
        target.Booking = dto.Booking;
        target.ClienteId = dto.ClienteId;
        target.SubClienteId = dto.SubClienteId;
        target.Sello = dto.Sello;
        target.LocalidadOrigenId = dto.LocalidadOrigenId;
        target.LocalidadPosicionamientoId = dto.LocalidadPosicionamientoId;
        target.LocalidadDestinoId = dto.LocalidadDestinoId;
        target.TamanoId = dto.TamanoId;
        target.EstatusContenedorId = dto.EstatusContenedorId;
        target.SubEstatusContenedorId = dto.SubEstatusContenedorId;
        target.CodigoPostal = dto.CodigoPostal;
        target.FechaSalidaRuta = dto.FechaSalidaRuta;
        target.FechaLlegadaCliente = dto.FechaLlegadaCliente;
        target.FechaSalidaCliente = dto.FechaSalidaCliente;
        target.FechaLlegadaPuerto = dto.FechaLlegadaPuerto;
        target.FechaIngresoContenedor = dto.FechaIngresoContenedor;
        target.TipoGastoId = dto.TipoGastoId;
        target.Importe = dto.Importe;
        target.UnidadNegocioId = dto.UnidadNegocioId;
    }
}
