using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers;

public delegate void BrowserRegistrationCallback(BrowserMetadataDto metadata, string storedProcedure);

public interface IBrowserSchemaProvider
{
    void Register(BrowserRegistrationCallback register);
}
