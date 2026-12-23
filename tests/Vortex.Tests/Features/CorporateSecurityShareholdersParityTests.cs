using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class CorporateSecurityShareholdersParityTests
{
    private (VortexDbContext dbContext, CorporateSecurityAndUserCredentialsService service) CreateContextAndService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantContextMock.Setup(t => t.CurrentUser).Returns("auditor.corporativo@vortextransportes.mx");

        var dbContext = new VortexDbContext(options, tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultCorporateSecurityAndUserCredentialsPolicy>();
        serviceCollection.AddTransient<StrictProfileCorporateSecurityAndUserCredentialsPolicy>();
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProvider);

        var service = new CorporateSecurityAndUserCredentialsService(
            dbContext,
            policyProvider,
            NullLogger<CorporateSecurityAndUserCredentialsService>.Instance,
            configuration: null,
            tenantContext: tenantContextMock.Object);

        return (dbContext, service);
    }

    [Fact]
    public async Task CreateShareholderRecordAsync_ShouldFail_WhenNationalShareholderMissingPostalCode_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateShareholderRecordAsync_ShouldFail_WhenNationalShareholderMissingPostalCode_ParityTest));

        var request = new CreateShareholderRecordRequest(
            CompanyId: 1,
            ShareholderName: "Roberto González Treviño",
            TaxIdRfc: "GOTR750101XYZ",
            PostalCode: "",
            Nationality: "NACIONAL",
            ParticipationPercentage: 25.0m,
            SharesCount: 2500,
            CapitalContribution: 2500000m,
            IsLegalRepresentative: true);

        var result = await service.CreateShareholderRecordAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Código Postal Requerido.");
    }

    [Fact]
    public async Task CreateShareholderRecordAsync_ShouldFail_WhenNationalShareholderMissingRfc_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateShareholderRecordAsync_ShouldFail_WhenNationalShareholderMissingRfc_ParityTest));

        var request = new CreateShareholderRecordRequest(
            CompanyId: 1,
            ShareholderName: "Alejandro Garza Sada",
            TaxIdRfc: "   ",
            PostalCode: "64000",
            Nationality: "MEXICANA",
            ParticipationPercentage: 15.0m,
            SharesCount: 1500,
            CapitalContribution: 1500000m,
            IsLegalRepresentative: false);

        var result = await service.CreateShareholderRecordAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("RFC Requerido.");
    }

    [Fact]
    public async Task CreateShareholderRecordAsync_ShouldFail_WhenRfcAlreadyRegisteredInCompany_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateShareholderRecordAsync_ShouldFail_WhenRfcAlreadyRegisteredInCompany_ParityTest));

        var existing = new CompanyShareholderRecord
        {
            CompanyId = 1,
            ShareholderName = "Socio Fundador Existente",
            TaxIdRfc = "SOFE800101ABC",
            PostalCode = "64000",
            Nationality = "MEXICANA",
            ParticipationPercentage = 40.0m,
            SharesCount = 4000,
            CapitalContribution = 4000000m,
            IsLegalRepresentative = true,
            Status = "ACTIVO",
            IsDeleted = false
        };
        dbContext.CompanyShareholderRecords.Add(existing);
        await dbContext.SaveChangesAsync();

        var request = new CreateShareholderRecordRequest(
            CompanyId: 1,
            ShareholderName: "Nuevo Registro con Mismo RFC",
            TaxIdRfc: "sofe800101abc",
            PostalCode: "64000",
            Nationality: "MEXICANA",
            ParticipationPercentage: 10.0m,
            SharesCount: 1000,
            CapitalContribution: 1000000m,
            IsLegalRepresentative: false);

        var result = await service.CreateShareholderRecordAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("RFC previamente Registrado favor de verificar.");
    }

    [Fact]
    public async Task CreateShareholderRecordAsync_ShouldSucceed_ForForeignShareholderWithoutMexicanPostalCode_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateShareholderRecordAsync_ShouldSucceed_ForForeignShareholderWithoutMexicanPostalCode_ParityTest));

        var request = new CreateShareholderRecordRequest(
            CompanyId: 1,
            ShareholderName: "Logistics Holdings LLC",
            TaxIdRfc: "XEXX010101000",
            PostalCode: "",
            Nationality: "EXTRANJERO",
            ParticipationPercentage: 30.0m,
            SharesCount: 3000,
            CapitalContribution: 3000000m,
            IsLegalRepresentative: false);

        var result = await service.CreateShareholderRecordAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ShareholderName.Should().Be("Logistics Holdings LLC");
        result.Value.Nationality.Should().Be("EXTRANJERO");
        result.Value.TaxIdRfc.Should().Be("XEXX010101000");

        var persisted = await dbContext.CompanyShareholderRecords.FirstAsync(s => s.ShareholderName == "Logistics Holdings LLC");
        persisted.CreatedBy.Should().Be("auditor.corporativo@vortextransportes.mx");
        persisted.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task UpdateShareholderRecordAsync_ShouldFail_WhenRfcAlreadyRegisteredOnAnotherShareholder_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(UpdateShareholderRecordAsync_ShouldFail_WhenRfcAlreadyRegisteredOnAnotherShareholder_ParityTest));

        var shareholder1 = new CompanyShareholderRecord
        {
            CompanyId = 1,
            ShareholderName = "Accionista Uno",
            TaxIdRfc = "ACUN800101ABC",
            PostalCode = "64000",
            Nationality = "MEXICANA",
            ParticipationPercentage = 50.0m,
            Status = "ACTIVO"
        };
        var shareholder2 = new CompanyShareholderRecord
        {
            CompanyId = 1,
            ShareholderName = "Accionista Dos",
            TaxIdRfc = "ACDO850202XYZ",
            PostalCode = "64000",
            Nationality = "MEXICANA",
            ParticipationPercentage = 20.0m,
            Status = "ACTIVO"
        };
        dbContext.CompanyShareholderRecords.AddRange(shareholder1, shareholder2);
        await dbContext.SaveChangesAsync();

        var updateRequest = new UpdateShareholderRecordRequest(
            Id: shareholder2.Id,
            CompanyId: 1,
            ShareholderName: "Accionista Dos Actualizado",
            TaxIdRfc: "ACUN800101ABC",
            PostalCode: "64000",
            Nationality: "MEXICANA",
            ParticipationPercentage: 20.0m,
            SharesCount: 2000,
            CapitalContribution: 2000000m,
            IsLegalRepresentative: false,
            Status: "ACTIVO");

        var result = await service.UpdateShareholderRecordAsync(updateRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("RFC previamente Registrado favor de verificar.");
    }

    [Fact]
    public async Task DeleteShareholderRecordAsync_ShouldSoftDeleteShareholderAndRecordAudit_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(DeleteShareholderRecordAsync_ShouldSoftDeleteShareholderAndRecordAudit_ParityTest));

        var shareholder = new CompanyShareholderRecord
        {
            CompanyId = 1,
            ShareholderName = "Accionista Para Baja",
            TaxIdRfc = "ACBA900101KLM",
            PostalCode = "64000",
            Nationality = "MEXICANA",
            ParticipationPercentage = 10.0m,
            Status = "ACTIVO"
        };
        dbContext.CompanyShareholderRecords.Add(shareholder);
        await dbContext.SaveChangesAsync();

        var targetId = shareholder.Id;
        var result = await service.DeleteShareholderRecordAsync(1, targetId);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        var deletedRecord = await dbContext.CompanyShareholderRecords.IgnoreQueryFilters().FirstAsync(s => s.Id == targetId);
        deletedRecord.IsDeleted.Should().BeTrue();
        deletedRecord.Status.Should().Be("BAJA");
        deletedRecord.DeletedAtUtc.Should().NotBeNull();
        deletedRecord.DeletedBy.Should().Be("auditor.corporativo@vortextransportes.mx");
    }
}
