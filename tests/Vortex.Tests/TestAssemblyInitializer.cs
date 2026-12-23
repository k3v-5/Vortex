using System;
using System.Runtime.CompilerServices;

namespace Vortex.Tests;

public static class TestAssemblyInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        Environment.SetEnvironmentVariable("Database__UseInMemoryDatabase", "true");
        Environment.SetEnvironmentVariable("Database__Provider", "InMemory");
        Environment.SetEnvironmentVariable("JWT_SIGNING_KEY", "VortexEnterpriseZeroTrustJwtSigningKey2026_Minimum512BitsLongCryptographicallySecureSecretKeyString!");
        Environment.SetEnvironmentVariable("Jwt__SigningKey", "VortexEnterpriseZeroTrustJwtSigningKey2026_Minimum512BitsLongCryptographicallySecureSecretKeyString!");
        Environment.SetEnvironmentVariable("Jwt:SigningKey", "VortexEnterpriseZeroTrustJwtSigningKey2026_Minimum512BitsLongCryptographicallySecureSecretKeyString!");
        Environment.SetEnvironmentVariable("SEED_DEFAULT_PASSWORD", "VortexDev2026!");
        Environment.SetEnvironmentVariable("Seed__DefaultPassword", "VortexDev2026!");
        Environment.SetEnvironmentVariable("Seed:DefaultPassword", "VortexDev2026!");
    }
}
