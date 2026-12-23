using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;

namespace Vortex.Tests.Features;

public abstract class RbacAdversarialTestBase
{
    protected const string JwtSecretKey = "VortexSecureEnterpriseJwtSigningKey2026_Minimum256BitsLongSecretKey!";
    protected static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    protected readonly WebApplicationFactory<Program> _factory;
    protected readonly Pbkdf2PasswordHasher _passwordHasher;
    protected readonly JwtTokenService _tokenService;
    protected readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    protected readonly Mock<ILogger<AuthService>> _loggerMock;

    protected RbacAdversarialTestBase(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _passwordHasher = new Pbkdf2PasswordHasher();

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", JwtSecretKey }
        }).Build();

        _tokenService = new JwtTokenService(config);
        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _loggerMock = new Mock<ILogger<AuthService>>();
    }

    protected static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AdversarialM2Db_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }
}
