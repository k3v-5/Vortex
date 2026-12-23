using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Application.Features.ItAssets.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Features;

public class ItAssetsPhase181Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _tenantPolicyProvider;
    private readonly ItAssetsService _service;

    public ItAssetsPhase181Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase181_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultItAssetsPolicy>();
        services.AddTransient<StrictProfileItAssetsPolicy>();
        services.AddScoped<IItAssetsPolicy, DefaultItAssetsPolicy>();
        services.AddScoped<IItAssetsPolicy, StrictProfileItAssetsPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new ItAssetsService(
            _dbContext,
            _tenantPolicyProvider,
            NullLogger<ItAssetsService>.Instance);
    }

    [Fact]
    public void MultiTenancyPolicy_Default_ProvidesStandardParameters()
    {
        var policy = new DefaultItAssetsPolicy();

        policy.GetMaxActiveAssignmentsPerWorker(1).Should().Be(3);
        policy.RequireSignedDocumentForAssetAssignment(1).Should().BeFalse();
        policy.GetStandardDepreciationPeriodYears(1).Should().Be(3);
        policy.RequireSha256VerificationForVaultFiles(1).Should().BeTrue();
        policy.GetSecurityTokenExpirationMinutes(1).Should().Be(120);
        policy.EnforceVehicleTechAccessoryInspection(1).Should().BeFalse();
    }

    [Fact]
    public void MultiTenancyPolicy_StrictProfile_ProvidesStrictParameters()
    {
        var policy = new StrictProfileItAssetsPolicy();

        policy.GetMaxActiveAssignmentsPerWorker(2).Should().Be(2);
        policy.RequireSignedDocumentForAssetAssignment(2).Should().BeTrue();
        policy.GetStandardDepreciationPeriodYears(2).Should().Be(2);
        policy.RequireSha256VerificationForVaultFiles(2).Should().BeTrue();
        policy.GetSecurityTokenExpirationMinutes(2).Should().Be(30);
        policy.EnforceVehicleTechAccessoryInspection(2).Should().BeTrue();
    }

    [Fact]
    public async Task GetKpisAsync_CalculatesMetricsFromSeedData()
    {
        var result = await _service.GetKpisAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        var kpis = result.Value;
        kpis.TotalComputerAssets.Should().BeGreaterOrEqualTo(3);
        kpis.TotalActiveAssignments.Should().BeGreaterOrEqualTo(1);
        kpis.TotalAccessoriesInStock.Should().BeGreaterOrEqualTo(1);
        kpis.TotalVehicleTechInstalled.Should().BeGreaterOrEqualTo(2);
        kpis.TotalAssetsCommercialValueMxn.Should().BeGreaterThan(0);
        kpis.TotalActiveSecurityTokens.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task GetComputerAssetsAsync_ReturnsSeededComputers()
    {
        var result = await _service.GetComputerAssetsAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain(c => c.Brand == "Dell" && c.SerialNumber == "DELL-LAT-7430-01");
        result.Value.Should().Contain(c => c.Brand == "Lenovo" && c.Model.Contains("ThinkPad"));
    }

    [Fact]
    public async Task AssignComputerAssetAsync_EnforcesMaxAssignmentsForSpecializedTenant()
    {

        var types = (await _service.GetComputerTypesAsync(companyId: 2)).Value;
        var typeId = types.First().Id;

        var newPc = (await _service.CreateComputerAssetAsync(new CreateComputerAssetRequest(
            SerialNumber: "SN-TEST-ASSIGN-001",
            Brand: "HP",
            Model: "EliteBook 840",
            Processor: "Intel Core i7-1365U",
            RamGb: 32,
            CommercialValue: 28000,
            Vendor: "HP Store",
            PurchaseDate: DateTime.UtcNow,
            Hostname: "PC-ASSIGN-TEST",
            OperatingSystem: "Windows 11 Pro",
            WarrantyExpirationDate: DateTime.UtcNow.AddYears(3),
            ComputerTypeId: typeId
        ), companyId: 2)).Value;

        var assignReq1 = new AssignComputerAssetRequest(
            WorkerId: 101,
            WorkerName: "Ing. Carlos Santana",
            ComputerAssetId: newPc.Id,
            Observations: "Segunda laptop para pruebas",
            IsAssignedToThirdParty: false,
            ThirdPartyName: null,
            SignedResponsibilityToken: "TOKEN-RESP-001"
        );
        var assignResult1 = await _service.AssignComputerAssetAsync(assignReq1, companyId: 2);
        assignResult1.IsSuccess.Should().BeTrue();

        var newPc2 = (await _service.CreateComputerAssetAsync(new CreateComputerAssetRequest(
            SerialNumber: "SN-TEST-ASSIGN-002",
            Brand: "Dell",
            Model: "XPS 15",
            Processor: "Intel Core i9",
            RamGb: 64,
            CommercialValue: 45000,
            Vendor: "Dell Direct",
            PurchaseDate: DateTime.UtcNow,
            Hostname: "PC-ASSIGN-TEST2",
            OperatingSystem: "Windows 11 Pro",
            WarrantyExpirationDate: DateTime.UtcNow.AddYears(3),
            ComputerTypeId: typeId
        ), companyId: 2)).Value;

        var assignReq2 = new AssignComputerAssetRequest(
            WorkerId: 101,
            WorkerName: "Ing. Carlos Santana",
            ComputerAssetId: newPc2.Id,
            Observations: "Tercer equipo (exceso límite)",
            IsAssignedToThirdParty: false,
            ThirdPartyName: null,
            SignedResponsibilityToken: "TOKEN-RESP-002"
        );
        var assignResult2 = await _service.AssignComputerAssetAsync(assignReq2, companyId: 2);
        assignResult2.IsSuccess.Should().BeFalse();
        assignResult2.ErrorCode.Should().Be("MAX_ASSIGNMENTS_REACHED");
    }

    [Fact]
    public async Task ReturnComputerAssetAsync_MarksReturnedAndFreesComputer()
    {

        await _service.GetKpisAsync(companyId: 1);
        var assignments = (await _service.GetComputerAssignmentsAsync(companyId: 1, status: "ACTIVA")).Value;
        var assignment = assignments.First();

        var returnReq = new ReturnComputerAssetRequest(
            ReturnConditionNotes: "Equipo devuelto en óptimas condiciones",
            AssetStatusAfterReturn: "DISPONIBLE"
        );

        var returnResult = await _service.ReturnComputerAssetAsync(assignment.Id, returnReq, companyId: 1);
        returnResult.IsSuccess.Should().BeTrue();
        returnResult.Value.Status.Should().Be("DEVUELTA");

        var computer = (await _service.GetComputerAssetByIdAsync(assignment.ComputerAssetId, companyId: 1)).Value;
        computer.Status.Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task GenerateAndValidateSecurityToken_WorksCorrectly()
    {
        var tokenResult = await _service.GenerateSecurityTokenAsync(new GenerateSecurityTokenRequest(
            WorkerId: 501,
            Purpose: "AUTORIZACION_LIQUIDACION",
            ExpirationMinutesOverride: null
        ), companyId: 1);

        tokenResult.IsSuccess.Should().BeTrue();
        var token = tokenResult.Value;
        token.TokenKey.Should().NotBeNullOrEmpty();
        token.ExpiresAtUtc.Should().BeAfter(DateTime.UtcNow);

        var validationResult = await _service.ValidateSecurityTokenAsync(new ValidateSecurityTokenRequest(
            TokenKey: token.TokenKey,
            Purpose: "AUTORIZACION_LIQUIDACION"
        ), companyId: 1);

        validationResult.IsSuccess.Should().BeTrue();
        validationResult.Value.Should().BeTrue();

        var invalidValidationResult = await _service.ValidateSecurityTokenAsync(new ValidateSecurityTokenRequest(
            TokenKey: token.TokenKey,
            Purpose: "PROPOSITO_ERRONEO"
        ), companyId: 1);

        invalidValidationResult.IsSuccess.Should().BeFalse();
        invalidValidationResult.ErrorCode.Should().Be("TOKEN_PURPOSE_MISMATCH");
    }

    [Fact]
    public void Validators_EnforceBusinessIntegrity()
    {
        var compValidator = new CreateComputerAssetRequestValidator();
        var compInvalid = new CreateComputerAssetRequest("", "", "", "", 0, -100, "Vendor", DateTime.UtcNow, "Host", "OS", null, 0);
        var compResult = compValidator.Validate(compInvalid);
        compResult.IsValid.Should().BeFalse();
        compResult.Errors.Should().Contain(e => e.PropertyName == "SerialNumber");
        compResult.Errors.Should().Contain(e => e.PropertyName == "Brand");
        compResult.Errors.Should().Contain(e => e.PropertyName == "RamGb");

        var tokenValidator = new GenerateSecurityTokenRequestValidator();
        var tokenInvalid = new GenerateSecurityTokenRequest(0, "", null);
        var tokenResult = tokenValidator.Validate(tokenInvalid);
        tokenResult.IsValid.Should().BeFalse();
        tokenResult.Errors.Should().Contain(e => e.PropertyName == "WorkerId");
        tokenResult.Errors.Should().Contain(e => e.PropertyName == "Purpose");

        var invoiceValidator = new CreateAssetInvoiceRecordRequestValidator();
        var invoiceInvalid = new CreateAssetInvoiceRecordRequest("", "UUID-INV", "RFCINVALIDO", "", -50, 0, DateTime.UtcNow);
        var invResult = invoiceValidator.Validate(invoiceInvalid);
        invResult.IsValid.Should().BeFalse();
        invResult.Errors.Should().Contain(e => e.PropertyName == "InvoiceFolio");
        invResult.Errors.Should().Contain(e => e.PropertyName == "TotalAmountMxn");
    }
}
