using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService
{
    public async Task<Result<LegacyStatusColorDto>> SaveLegacyStatusColorAsync(LegacyStatusColorSaveRequest request, CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<LegacyStatusColorDto>.Failure("El identificador de empresa es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<LegacyStatusColorDto>.Failure("El campo Nombre es requerido.");
        }

        if (!request.Rojo && !request.Amarillo && !request.Verde)
        {
            return Result<LegacyStatusColorDto>.Failure("No se pudo guardar, porfavor seleccione un color");
        }

        string hexColor = request.Rojo ? "#EF4444" : (request.Amarillo ? "#F59E0B" : "#10B981");
        string badgeVariant = request.Rojo ? "danger" : (request.Amarillo ? "warning" : "success");

        StatusColorPaletteScheme? entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.StatusColorPaletteSchemes
                .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == request.CompanyId, cancellationToken);

            if (entity == null)
            {
                return Result<LegacyStatusColorDto>.Failure($"No se encontró el estatus color con ID {request.Id.Value}.");
            }

            entity.StatusLabel = request.Name.Trim();
            entity.HexColorCode = hexColor;
            entity.BadgeVariant = badgeVariant;
        }
        else
        {
            entity = new StatusColorPaletteScheme
            {
                CompanyId = request.CompanyId,
                ContextCategory = "GENERAL",
                StatusCode = request.Name.Trim().ToUpperInvariant().Replace(" ", "_"),
                StatusLabel = request.Name.Trim(),
                HexColorCode = hexColor,
                HexBackgroundCode = "#F3F4F6",
                BadgeVariant = badgeVariant,
                PriorityOrder = 1
            };
            _dbContext.StatusColorPaletteSchemes.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacyStatusColorDto>.Success(new LegacyStatusColorDto(
            entity.Id,
            entity.CompanyId,
            entity.StatusLabel,
            request.Verde,
            request.Amarillo,
            request.Rojo,
            200,
            "Registro guardado correctamente."
        ));
    }

    public async Task<Result<LegacyStatusColorDto>> DeleteLegacyStatusColorAsync(int id, int companyId, string user, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return Result<LegacyStatusColorDto>.Failure("No hay un estatus seleccionado para eliminar.");
        }

        var entity = await _dbContext.StatusColorPaletteSchemes
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, cancellationToken);

        if (entity == null)
        {
            return Result<LegacyStatusColorDto>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");
        }

        _dbContext.StatusColorPaletteSchemes.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacyStatusColorDto>.Success(new LegacyStatusColorDto(
            id,
            companyId,
            entity.StatusLabel,
            false,
            false,
            false,
            200,
            "Registro Eliminado."
        ));
    }

    public async Task<Result<LegacyStatusColorDto>> GetLegacyStatusColorByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.StatusColorPaletteSchemes
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, cancellationToken);

        if (entity == null)
        {
            return Result<LegacyStatusColorDto>.Failure($"No se encontró el registro con ID {id}.");
        }

        bool rojo = entity.BadgeVariant == "danger" || entity.HexColorCode.Contains("EF4444", StringComparison.OrdinalIgnoreCase);
        bool amarillo = entity.BadgeVariant == "warning" || entity.HexColorCode.Contains("F59E0B", StringComparison.OrdinalIgnoreCase);
        bool verde = !rojo && !amarillo;

        return Result<LegacyStatusColorDto>.Success(new LegacyStatusColorDto(
            entity.Id,
            entity.CompanyId,
            entity.StatusLabel,
            verde,
            amarillo,
            rojo,
            200,
            "Consulta exitosa."
        ));
    }
}
