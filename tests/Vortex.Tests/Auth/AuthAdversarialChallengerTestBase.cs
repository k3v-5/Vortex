using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;

namespace Vortex.Tests.Auth;

public abstract class AuthAdversarialChallengerTestBase
{
    protected const string MasterKeyA = "VortexSecureMasterKey_A_2026_Minimum256BitsLongSecretKey!";
    protected const string MasterKeyB = "VortexSecureMasterKey_B_2026_CompletelyDifferentSecretKey!";
    protected readonly Pbkdf2PasswordHasher Hasher = new();
    protected readonly JwtTokenService ServiceA;
    protected readonly JwtTokenService ServiceB;

    protected AuthAdversarialChallengerTestBase()
    {
        var configA = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", MasterKeyA }
        }).Build();

        var configB = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", MasterKeyB }
        }).Build();

        ServiceA = new JwtTokenService(configA);
        ServiceB = new JwtTokenService(configB);
    }

    protected static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }
}
