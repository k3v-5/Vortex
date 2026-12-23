namespace Vortex.Application.Features.AreaTrabajo.DTOs;

public record AreaTrabajoDto
{
    public int Id { get; init; }
    public required string Nombre { get; init; }
    public string? Descripcion { get; init; }
    public int Orden { get; init; }
    public string Estatus { get; init; } = "ACTIVO";
    public bool EsParaVentas { get; init; }
    public int IdEmpresa { get; init; }
}

public record CreateAreaTrabajoRequest
{
    public required string Nombre { get; init; }
    public string? Descripcion { get; init; }
    public int Orden { get; init; }
    public string Estatus { get; init; } = "ACTIVO";
    public bool EsParaVentas { get; init; }
    public int IdEmpresa { get; init; }
}

public record UpdateAreaTrabajoRequest
{
    public int Id { get; init; }
    public required string Nombre { get; init; }
    public string? Descripcion { get; init; }
    public int Orden { get; init; }
    public string Estatus { get; init; } = "ACTIVO";
    public bool EsParaVentas { get; init; }
    public int IdEmpresa { get; init; }
}
