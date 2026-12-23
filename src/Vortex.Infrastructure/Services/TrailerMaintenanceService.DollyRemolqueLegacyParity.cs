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

public partial class TrailerMaintenanceService
{
    // =========================================================================
    // abcDollyRemolque.aspx
    // =========================================================================
    public async Task<Result<TrailerDollyLegacyDto>> SaveTrailerDollyLegacyAsync(SaveTrailerDollyLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.NoEconomico))
        {
            return Result<TrailerDollyLegacyDto>.Failure("El número económico del dolly/remolque es requerido.");
        }

        UnpoweredTrailerDollyRecord? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _dbContext.UnpoweredTrailerDollyRecords
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<TrailerDollyLegacyDto>.Failure($"Unidad sin motor con ID {request.Id.Value} no encontrada.");
            }

            item.NoEconomico = request.NoEconomico.Trim().ToUpperInvariant();
            item.Marca = request.Marca.Trim().ToUpperInvariant();
            item.NoSerie = request.NoSerie;
            item.AnioModelo = request.AnioModelo.Trim();
            item.Color = request.Color.Trim().ToUpperInvariant();
            item.Tipo = request.Tipo.Trim();
            item.NoEjes = request.NoEjes.Trim();
            item.Rodado1 = request.Rodado1.Trim();
            item.Rodado2 = request.Rodado2.Trim();
            item.NoLLantas = request.NoLLantas;
            item.Placas = request.Placas.Trim().ToUpperInvariant();
            item.NoFactura = request.NoFactura.Trim();
            item.ValorFactura = request.ValorFactura;
            item.PedimentoImportacion = request.PedimentoImportacion.Trim();
            item.SuspensionEje1 = request.SuspensionEje1.Trim();
            item.SuspensionEje2 = request.SuspensionEje2.Trim();
            item.Subtipo = request.Subtipo;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? CurrentUser;
        }
        else
        {
            item = new UnpoweredTrailerDollyRecord
            {
                CompanyId = request.CompanyId,
                NoEconomico = request.NoEconomico.Trim().ToUpperInvariant(),
                Marca = request.Marca.Trim().ToUpperInvariant(),
                NoSerie = request.NoSerie,
                AnioModelo = request.AnioModelo.Trim(),
                Color = request.Color.Trim().ToUpperInvariant(),
                Tipo = request.Tipo.Trim(),
                NoEjes = request.NoEjes.Trim(),
                Rodado1 = request.Rodado1.Trim(),
                Rodado2 = request.Rodado2.Trim(),
                NoLLantas = request.NoLLantas,
                Placas = request.Placas.Trim().ToUpperInvariant(),
                NoFactura = request.NoFactura.Trim(),
                ValorFactura = request.ValorFactura,
                PedimentoImportacion = request.PedimentoImportacion.Trim(),
                SuspensionEje1 = request.SuspensionEje1.Trim(),
                SuspensionEje2 = request.SuspensionEje2.Trim(),
                Subtipo = request.Subtipo,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? CurrentUser
            };
            _dbContext.UnpoweredTrailerDollyRecords.Add(item);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new TrailerDollyLegacyDto(
            item.Id,
            item.CompanyId,
            item.NoEconomico,
            item.Marca,
            item.NoSerie,
            item.AnioModelo,
            item.Color,
            item.Tipo,
            item.NoEjes,
            item.Rodado1,
            item.Rodado2,
            item.NoLLantas,
            item.Placas,
            item.NoFactura,
            item.ValorFactura,
            item.PedimentoImportacion,
            item.SuspensionEje1,
            item.SuspensionEje2,
            item.Subtipo,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<TrailerDollyLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteTrailerDollyLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _dbContext.UnpoweredTrailerDollyRecords
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Unidad sin motor {id} no encontrada.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<TrailerDollyLegacyDto>> GetTrailerDollyByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _dbContext.UnpoweredTrailerDollyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<TrailerDollyLegacyDto>.Failure($"Unidad sin motor {id} no encontrada.");
        }

        var dto = new TrailerDollyLegacyDto(
            item.Id,
            item.CompanyId,
            item.NoEconomico,
            item.Marca,
            item.NoSerie,
            item.AnioModelo,
            item.Color,
            item.Tipo,
            item.NoEjes,
            item.Rodado1,
            item.Rodado2,
            item.NoLLantas,
            item.Placas,
            item.NoFactura,
            item.ValorFactura,
            item.PedimentoImportacion,
            item.SuspensionEje1,
            item.SuspensionEje2,
            item.Subtipo,
            item.Status,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<TrailerDollyLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<TrailerDollyLegacyDto>>> GetTrailerDolliesLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _dbContext.UnpoweredTrailerDollyRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.NoEconomico)
            .Select(item => new TrailerDollyLegacyDto(
                item.Id,
                item.CompanyId,
                item.NoEconomico,
                item.Marca,
                item.NoSerie,
                item.AnioModelo,
                item.Color,
                item.Tipo,
                item.NoEjes,
                item.Rodado1,
                item.Rodado2,
                item.NoLLantas,
                item.Placas,
                item.NoFactura,
                item.ValorFactura,
                item.PedimentoImportacion,
                item.SuspensionEje1,
                item.SuspensionEje2,
                item.Subtipo,
                item.Status,
                item.CreatedAtUtc,
                item.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TrailerDollyLegacyDto>>.Success(list);
    }
}
