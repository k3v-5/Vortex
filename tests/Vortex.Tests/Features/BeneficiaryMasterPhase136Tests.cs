using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class BeneficiaryMasterPhase136Tests
{
    private static (VortexDbContext context, ITenantPolicyProvider policyProvider, BeneficiaryMasterService service) CreateService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options);

        var serviceProvider = new SimpleServiceProvider();
        var policyProvider = new TenantPolicyProvider(serviceProvider);
        var service = new BeneficiaryMasterService(context, policyProvider);

        return (context, policyProvider, service);
    }

    [Fact]
    public async Task GetBeneficiariesAsync_ReturnsSeededBeneficiaries_Successfully()
    {
        var (_, _, service) = CreateService(nameof(GetBeneficiariesAsync_ReturnsSeededBeneficiaries_Successfully));

        var result = await service.GetBeneficiariesAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Items.Should().HaveCountGreaterOrEqualTo(2);
        result.Value.Items.Should().Contain(b => b.TaxId == "CLN100203AA1");
        result.Value.Items.Should().Contain(b => b.TaxId == "AER980405BB2");
    }

    [Fact]
    public async Task GetBeneficiaryByIdAsync_ReturnsBeneficiaryWithSatellites()
    {
        var (_, _, service) = CreateService(nameof(GetBeneficiaryByIdAsync_ReturnsBeneficiaryWithSatellites));

        var result = await service.GetBeneficiaryByIdAsync(1, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TaxId.Should().Be("CLN100203AA1");
        result.Value.LegalName.Should().Contain("Combustibles");
        result.Value.Branches.Should().NotBeEmpty();
        result.Value.BankAccounts.Should().NotBeEmpty();
        result.Value.Contacts.Should().NotBeEmpty();
        result.Value.Documents.Should().NotBeEmpty();
        result.Value.ExpenseConcepts.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetBeneficiaryByTaxIdAsync_ReturnsMatchingBeneficiary()
    {
        var (_, _, service) = CreateService(nameof(GetBeneficiaryByTaxIdAsync_ReturnsMatchingBeneficiary));

        var result = await service.GetBeneficiaryByTaxIdAsync("AER980405BB2", 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.LegalName.Should().Contain("Auto Express Regiomontano");
        result.Value.IsCarrierPartner.Should().BeTrue();
    }

    [Fact]
    public async Task CreateBeneficiaryAsync_WithValidData_CreatesEntityAndInitialBankAccount()
    {
        var (_, _, service) = CreateService(nameof(CreateBeneficiaryAsync_WithValidData_CreatesEntityAndInitialBankAccount));

        var request = new CreateBeneficiaryMasterRequest
        {
            BeneficiaryCode = "BEN-0003",
            TaxId = "RDB101010AB1",
            LegalName = "Refacciones Diesel del Bajío S.A. de C.V.",
            CommercialName = "Diesel Bajío",
            PostalCode = "76000",
            IsVendor = true,
            CreditDays = 30,
            InitialBankName = "Banorte",
            InitialBankCodeSat = "072",
            InitialClabeNumber = "072180005544332211",
            CompanyId = 1,
        };

        var result = await service.CreateBeneficiaryAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Id.Should().BeGreaterThan(0);
        result.Value.TaxId.Should().Be("RDB101010AB1");
        result.Value.BankAccounts.Should().HaveCount(1);
        result.Value.BankAccounts[0].BankName.Should().Be("Banorte");
    }

    [Fact]
    public async Task CreateBeneficiaryAsync_WithInvalidRfc_ReturnsValidationFailure()
    {
        var (_, _, service) = CreateService(nameof(CreateBeneficiaryAsync_WithInvalidRfc_ReturnsValidationFailure));

        var request = new CreateBeneficiaryMasterRequest
        {
            BeneficiaryCode = "BEN-INV",
            TaxId = "INVALID_RFC",
            LegalName = "Empresa Falsa S.A.",
            CompanyId = 1,
        };

        var result = await service.CreateBeneficiaryAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("RFC");
    }

    [Fact]
    public async Task AddBankAccountAsync_WithValidClabe_RegistersAccount()
    {
        var (_, _, service) = CreateService(nameof(AddBankAccountAsync_WithValidClabe_RegistersAccount));

        var request = new CreateBeneficiaryBankAccountRequest
        {
            BeneficiaryId = 1,
            BankName = "Santander",
            BankCodeSat = "014",
            ClabeNumber = "014180001122334455",
            AccountNumber = "1122334455",
            Currency = "MXN",
            IsDefault = false,
            AccountHolderName = "Combustibles y Lubricantes del Norte S.A. de C.V.",
            CompanyId = 1,
        };

        var result = await service.CreateBankAccountAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.BankName.Should().Be("Santander");
        result.Value.ClabeNumber.Should().Be("014180001122334455");
    }

    [Fact]
    public async Task AddBankAccountAsync_WithInvalidClabe_FailsPolicyValidation()
    {
        var (_, _, service) = CreateService(nameof(AddBankAccountAsync_WithInvalidClabe_FailsPolicyValidation));

        var request = new CreateBeneficiaryBankAccountRequest
        {
            BeneficiaryId = 1,
            BankName = "BBVA México",
            BankCodeSat = "012",
            ClabeNumber = "12345", 
            CompanyId = 1,
        };

        var result = await service.CreateBankAccountAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("CLABE");
    }

    [Fact]
    public async Task VerifyBankAccountAsync_AuthorizesAccountSuccessfully()
    {
        var (_, _, service) = CreateService(nameof(VerifyBankAccountAsync_AuthorizesAccountSuccessfully));

        var request = new VerifyBeneficiaryBankAccountRequest
        {
            AccountId = 1,
            Decision = "VERIFICADA",
            AuthorizedByUserId = 99,
            CompanyId = 1,
        };

        var result = await service.VerifyBankAccountAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.VerificationStatus.Should().Be("VERIFICADA");
        result.Value.AuthorizedByUserId.Should().Be(99);
        result.Value.AuthorizedDateUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task AddContactAsync_And_AddDocumentAsync_AddSatellitesCorrectly()
    {
        var (_, _, service) = CreateService(nameof(AddContactAsync_And_AddDocumentAsync_AddSatellitesCorrectly));

        var contactReq = new CreateBeneficiaryContactRequest
        {
            BeneficiaryId = 1,
            FullName = "Lic. Carlos Treviño",
            JobTitle = "Gerente de Tesorería",
            Email = "carlos.trevino@diesel.com",
            Phone = "818-123-4567",
            CompanyId = 1,
        };
        var contactRes = await service.CreateContactAsync(contactReq);
        contactRes.IsSuccess.Should().BeTrue();
        contactRes.Value!.FullName.Should().Be("Lic. Carlos Treviño");

        var docReq = new CreateBeneficiaryDocumentRequest
        {
            BeneficiaryId = 1,
            DocumentType = "OPINION_32D",
            DocumentFolio = "SAT-32D-2026-OCT",
            FileName = "opinion_32d_positiva.pdf",
            FilePath = "/docs/beneficiaries/1/32d.pdf",
            CompanyId = 1,
        };
        var docRes = await service.CreateDocumentAsync(docReq);
        docRes.IsSuccess.Should().BeTrue();
        docRes.Value!.FileHashSha256.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task DeleteBeneficiaryAsync_PerformsSoftDelete()
    {
        var (_, _, service) = CreateService(nameof(DeleteBeneficiaryAsync_PerformsSoftDelete));

        var deleteRes = await service.DeleteBeneficiaryAsync(2, 1);
        deleteRes.IsSuccess.Should().BeTrue();

        var getRes = await service.GetBeneficiaryByIdAsync(2, 1);
        getRes.IsSuccess.Should().BeFalse();
        getRes.Error.Should().Contain("No se encontró");
    }

    private class SimpleServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultBeneficiaryMasterPolicy))
                return new DefaultBeneficiaryMasterPolicy();
            if (serviceType == typeof(StrictProfileBeneficiaryMasterPolicy))
                return new StrictProfileBeneficiaryMasterPolicy();
            return null;
        }
    }
}
