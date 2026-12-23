using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Common.Storage;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Storage;
using Vortex.Infrastructure.Tenancy;
using Vortex.Application.Features.FleetMaster.Validators;
using Xunit;

namespace Vortex.Tests.Features;

public class CompanyProvisioningTests
{
    private static (VortexDbContext Db, CompanyProvisioningService Service, InMemoryFileStorageService Storage, ServiceProvider Provider) CreateEnvironment()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"ProvisioningDb_{Guid.NewGuid()}")
            .Options;

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantMock.Setup(t => t.CurrentUser).Returns("superadmin");

        var db = new VortexDbContext(options, tenantMock.Object);
        var storage = new InMemoryFileStorageService(NullLogger<InMemoryFileStorageService>.Instance);
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Security:CsdEncryptionKey"] = "unit-test-master-secret-key-2026" })
            .Build();

        var sc = new ServiceCollection();
        sc.AddSingleton(db);
        sc.AddTransient<DefaultFleetEnterprisePolicy>();
        sc.AddTransient<StrictProfileFleetEnterprisePolicy>();
        var sp = sc.BuildServiceProvider();

        var service = new CompanyProvisioningService(
            db,
            new ProvisionCompanyRequestValidator(),
            tenantMock.Object,
            storage,
            new Pbkdf2PasswordHasher(),
            config,
            NullLogger<CompanyProvisioningService>.Instance);

        return (db, service, storage, sp);
    }

    private static (string CerBase64, string KeyBase64) GenerateEphemeralCsd(string rfc, string password, bool mismatchKey = false)
    {
        using var rsa = RSA.Create(2048);
        var req = new CertificateRequest($"CN={rfc}, OU=SAT TEST, O=Vortex Test, OID.2.5.4.45={rfc}", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var cert = req.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(2));
        string cerB64 = Convert.ToBase64String(cert.RawData);

        using var keySource = mismatchKey ? RSA.Create(2048) : rsa;
        byte[] encKey = keySource.ExportEncryptedPkcs8PrivateKey(
            password.AsSpan(),
            new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 1000));
        return (cerB64, Convert.ToBase64String(encKey));
    }

    [Fact]
    public async Task ProvisionCompanyAsync_Full5StepsWithRealCsd_CreatesAllArtifactsAndPassesSmokeTest()
    {
        var (db, service, storage, sp) = CreateEnvironment();
        const string rfc = "VLG240101ABC";
        const string csdPwd = "SatKey$2026!";
        var (cerB64, keyB64) = GenerateEphemeralCsd(rfc, csdPwd);

        var request = new ProvisionCompanyRequest(
            BusinessName: "Vortex Logística del Golfo S.A. de C.V.",
            TradeName: "Vortex Golfo",
            Rfc: rfc,
            CompanyCode: "VLG-04",
            TaxRegime: "601",
            PostalCode: "91700",
            PrimaryContactEmail: "facturacion@vortexgolfo.mx",
            EnvironmentType: "Production",
            CerBase64: cerB64,
            KeyBase64: keyB64,
            CsdPassword: csdPwd,
            OperationalProfile: "STRICT",
            SeedOperationalCatalogs: true,
            InitialAdmin: new ProvisionCompanyAdminRequest(
                CreateNewUser: true,
                Username: "admin.golfo",
                Email: "admin@vortexgolfo.mx",
                FullName: "Administrador Golfo",
                Password: "StrongPassword#2026",
                RoleCode: "SECURITY_ADMIN"));

        var result = await service.ProvisionCompanyAsync(request);

        result.IsSuccess.Should().BeTrue(result.Error);
        var dto = result.Value!;
        dto.SmokeTestPassed.Should().BeTrue();
        dto.CsdInstalled.Should().BeTrue();
        dto.CsdSerialNumber.Should().NotBeNullOrWhiteSpace();
        dto.Company.IsDemo.Should().BeFalse();
        dto.Company.EnvironmentType.Should().Be("Production");
        dto.OperationalProfile.Should().Be("STRICT");
        dto.CatalogsSeeded.Should().BeTrue();
        dto.AdminUserId.Should().NotBeNull();
        dto.AdminUsername.Should().Be("admin.golfo");
        dto.Steps.Should().HaveCount(5);

        int newId = dto.Company.Id;
        (await storage.ExistsAsync("fiscal-csd", $"companies/{newId}/csd/{dto.CsdSerialNumber}.cer")).Should().BeTrue();
        (await storage.ExistsAsync("fiscal-csd", $"companies/{newId}/csd/{dto.CsdSerialNumber}.key")).Should().BeTrue();

        var certEntity = await db.CompanyDigitalCertificates.IgnoreQueryFilters().FirstAsync(c => c.CompanyId == newId);
        certEntity.CsdPasswordEncrypted.Should().StartWith("v1:aes256gcm:").And.NotContain(csdPwd);

        var policyProvider = new TenantPolicyProvider(sp);
        policyProvider.GetPolicy<IFleetEnterprisePolicy>(newId).Should().BeOfType<StrictProfileFleetEnterprisePolicy>();

        (await db.BankingInstitutions.IgnoreQueryFilters().AnyAsync(b => b.CompanyId == newId)).Should().BeTrue();
        (await db.UserCompanyAccesses.IgnoreQueryFilters().AnyAsync(a => a.UserId == dto.AdminUserId && a.CompanyId == newId)).Should().BeTrue();
        (await db.UserRoleAssignments.IgnoreQueryFilters().AnyAsync(r => r.UserId == dto.AdminUserId && r.CompanyId == newId)).Should().BeTrue();
    }

    [Fact]
    public async Task ValidateCsdAsync_WrongPasswordOrMismatchedKey_ReturnsCryptographicFailure()
    {
        var (_, service, _, _) = CreateEnvironment();
        const string rfc = "VLG240101ABC";
        var (cerOk, keyOk) = GenerateEphemeralCsd(rfc, "CorrectPwd123!");
        var (_, keyWrongPair) = GenerateEphemeralCsd(rfc, "CorrectPwd123!", mismatchKey: true);

        var badPasswordRes = await service.ValidateCsdAsync(new ValidateCompanyCsdRequest(rfc, cerOk, keyOk, "WrongPwd"));
        badPasswordRes.IsFailure.Should().BeTrue();

        var mismatchRes = await service.ValidateCsdAsync(new ValidateCompanyCsdRequest(rfc, cerOk, keyWrongPair, "CorrectPwd123!"));
        mismatchRes.IsFailure.Should().BeTrue();
        mismatchRes.Error.Should().Contain("no corresponde");
    }

    [Fact]
    public async Task ProvisionCompanyAsync_WithoutCsdAndDemoEnvironment_LeavesCsdUninstalledAndMarksDemo()
    {
        var (db, service, _, _) = CreateEnvironment();
        var request = new ProvisionCompanyRequest(
            BusinessName: "Sandbox Carrier Demo S.A. de C.V.",
            TradeName: "Demo Carrier",
            Rfc: "SCD250101AA1",
            CompanyCode: "DEMO-09",
            EnvironmentType: "Demo",
            SeedOperationalCatalogs: false);

        var result = await service.ProvisionCompanyAsync(request);

        result.IsSuccess.Should().BeTrue(result.Error);
        var dto = result.Value!;
        dto.CsdInstalled.Should().BeFalse();
        dto.Company.DigitalCertificate!.HasCsdInstalled.Should().BeFalse();
        dto.Company.DigitalCertificate.CertificateNumber.Should().BeEmpty();
        dto.Company.IsDemo.Should().BeTrue();
        dto.Company.EnvironmentType.Should().Be("Demo");
        (await db.TenantBusinessRules.IgnoreQueryFilters().AnyAsync(r => r.CompanyId == dto.Company.Id && r.RuleKey == "Tenant.OperationalProfile")).Should().BeTrue();
    }
}
