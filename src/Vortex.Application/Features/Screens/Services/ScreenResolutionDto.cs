namespace Vortex.Application.Features.Screens.Services;

public sealed record ScreenResolutionDto(
    string PrimaryKey,
    string StandardName,
    string Domain,
    string FunctionalType,
    bool Found);
