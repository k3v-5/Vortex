namespace Vortex.Application.Features.Identity.DTOs;

public record CompanyDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? TaxId { get; init; }
    public bool IsDemo { get; init; }
    public string EnvironmentType { get; init; } = "Production";
}
