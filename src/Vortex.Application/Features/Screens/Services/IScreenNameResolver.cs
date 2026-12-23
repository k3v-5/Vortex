using Vortex.Common.Results;

namespace Vortex.Application.Features.Screens.Services;

public interface IScreenNameResolver
{
    Result<ScreenResolutionDto> Resolve(string screenKeyOrStandardName);
    string ResolvePrimaryKey(string input);
    bool TryResolvePrimaryKey(string input, out string primaryKey);
    bool TryResolveStandardName(string input, out string standardName);
}
