using System;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups;

public delegate void LookupRegistrationCallback(LookupDefinition definition);

public interface ILookupSchemaProvider
{
    void Register(LookupRegistrationCallback register);
}
