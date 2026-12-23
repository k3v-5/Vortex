using System.ComponentModel.DataAnnotations;

namespace Vortex.Application.Dtos;

public record IncidentAuthorizationEmailRuleLegacyDto(
    int Id,
    int CompanyId,
    string Puesto,
    string Correos,
    bool ConCopiaEnAutomatico,
    string Status,
    string Message = ""
);

public record SaveIncidentAuthorizationEmailRuleLegacyRequest(
    int Id,
    [property: Required(ErrorMessage = "El puesto es obligatorio.")]
    string Puesto,
    [property: Required(ErrorMessage = "El correo es obligatorio.")]
    string Correos,
    bool ConCopiaEnAutomatico,
    string? User = null,
    int? CompanyId = null
);
