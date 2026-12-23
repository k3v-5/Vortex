using Vortex.Application.Contracts;
using Vortex.Application.Features.AreaTrabajo.DTOs;
using Vortex.Application.Features.AreaTrabajo.Services;
using Vortex.Common.Results;
using Vortex.Common.Utilities;

namespace Vortex.Infrastructure.Services;

public class AreaTrabajoService : IAreaTrabajoService
{
    private readonly ISqlProcedureExecutor _sqlExecutor;

    public AreaTrabajoService(ISqlProcedureExecutor sqlExecutor)
    {
        _sqlExecutor = sqlExecutor ?? throw new ArgumentNullException(nameof(sqlExecutor));
    }

    public async Task<Result<AreaTrabajoDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<AreaTrabajoDto>.Failure("El ID debe ser mayor a cero.", "INVALID_ID");

        var parameters = new { ID = id };
        var result = await _sqlExecutor.QuerySingleOrDefaultAsync<AreaTrabajoDbModel>(
            "usp_Master_WorkArea_GetById",
            parameters,
            cancellationToken: cancellationToken);

        if (result.IsFailure)
            return Result<AreaTrabajoDto>.Failure(result.Error, result.ErrorCode);

        if (result.Value is null)
            return Result<AreaTrabajoDto>.Failure($"No se encontró el Área de Trabajo con ID {id}.", "NOT_FOUND");

        var dto = new AreaTrabajoDto
        {
            Id = result.Value.ID,
            Nombre = result.Value.Nombre,
            Descripcion = result.Value.Descripcion,
            Orden = result.Value.Orden,
            Estatus = result.Value.Estatus,
            EsParaVentas = result.Value.EsParaVentas,
            IdEmpresa = result.Value.idEmpresa
        };

        return Result<AreaTrabajoDto>.Success(dto);
    }

    public async Task<Result<int>> CreateAsync(CreateAreaTrabajoRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var parameters = new
        {
            Id = 0,
            Nombre = request.Nombre,
            Orden = request.Orden,
            Descripcion = request.Descripcion,
            Estatus = request.Estatus,
            User = currentUser,
            idEmpresa = request.IdEmpresa,
            EsParaVentas = request.EsParaVentas
        };

        var result = await _sqlExecutor.ExecuteScalarAsync<object>(
            "usp_Master_WorkArea_Save",
            parameters,
            cancellationToken: cancellationToken);

        if (result.IsFailure)
            return Result<int>.Failure(result.Error, result.ErrorCode);

        var generatedId = SafeConvert.ToInt32OrDefault(result.Value);
        if (generatedId <= 0)
            return Result<int>.Failure("No se pudo obtener el identificador generado para el Área de Trabajo.", "SAVE_FAILED");

        return Result<int>.Success(generatedId);
    }

    public async Task<Result<bool>> UpdateAsync(UpdateAreaTrabajoRequest request, string currentUser, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var parameters = new
        {
            Id = request.Id,
            Nombre = request.Nombre,
            Orden = request.Orden,
            Descripcion = request.Descripcion,
            Estatus = request.Estatus,
            User = currentUser,
            idEmpresa = request.IdEmpresa,
            EsParaVentas = request.EsParaVentas
        };

        var result = await _sqlExecutor.ExecuteScalarAsync<object>(
            "usp_Master_WorkArea_Save",
            parameters,
            cancellationToken: cancellationToken);

        if (result.IsFailure)
            return Result<bool>.Failure(result.Error, result.ErrorCode);

        var affectedOrId = SafeConvert.ToInt32OrDefault(result.Value);
        return Result<bool>.Success(affectedOrId > 0);
    }

    public async Task<Result<bool>> DeleteAsync(int id, string currentUser, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("El ID debe ser mayor a cero.", "INVALID_ID");

        var parameters = new
        {
            Id = id,
            User = currentUser
        };

        var result = await _sqlExecutor.ExecuteScalarAsync<object>(
            "usp_Master_WorkArea_Delete",
            parameters,
            cancellationToken: cancellationToken);

        if (result.IsFailure)
            return Result<bool>.Failure(result.Error, result.ErrorCode);

        var affected = SafeConvert.ToInt32OrDefault(result.Value);
        return Result<bool>.Success(affected >= 0);
    }

    public async Task<Result<IReadOnlyList<AreaTrabajoDto>>> ListByCompanyAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var parameters = new { idEmpresa = companyId };
        var result = await _sqlExecutor.QueryAsync<AreaTrabajoDbModel>(
            "usp_Master_WorkArea_List",
            parameters,
            cancellationToken: cancellationToken);

        if (result.IsFailure)
            return Result<IReadOnlyList<AreaTrabajoDto>>.Failure(result.Error, result.ErrorCode);

        var dtos = result.Value.Select(m => new AreaTrabajoDto
        {
            Id = m.ID,
            Nombre = m.Nombre,
            Descripcion = m.Descripcion,
            Orden = m.Orden,
            Estatus = m.Estatus,
            EsParaVentas = m.EsParaVentas,
            IdEmpresa = m.idEmpresa
        }).ToList();

        return Result<IReadOnlyList<AreaTrabajoDto>>.Success(dtos);
    }

    private class AreaTrabajoDbModel
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int Orden { get; set; }
        public string Estatus { get; set; } = string.Empty;
        public bool EsParaVentas { get; set; }
        public int idEmpresa { get; set; }
    }
}
