using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class FleetMasterAndEnterpriseTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly FleetMasterService _service;

    public FleetMasterAndEnterpriseTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexFleetEnterpriseDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(t => t.CurrentUser).Returns("admin@vortextransportes.mx");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(_dbContext);
        serviceCollection.AddTransient<DefaultFleetEnterprisePolicy>();
        serviceCollection.AddTransient<StrictProfileFleetEnterprisePolicy>();
        var serviceProvider = serviceCollection.BuildServiceProvider();

        TenantTestRuleHelper.SeedStrictProfile(_dbContext, 2);

        _policyProvider = new TenantPolicyProvider(serviceProvider);

        var createUnitValidator = new CreateUnitValidator();
        var updateUnitValidator = new UpdateUnitValidator();
        var createCompanyValidator = new CreateCompanyValidator();
        var updateCompanyValidator = new UpdateCompanyValidator();
        var logger = NullLogger<FleetMasterService>.Instance;

        _service = new FleetMasterService(
            _dbContext,
            _policyProvider,
            _tenantContextMock.Object,
            logger,
            createUnitValidator,
            updateUnitValidator,
            createCompanyValidator,
            updateCompanyValidator);
    }

    [Fact]
    public void UnitReadiness_DefaultPolicy_WhenUnitIsAvailableAndInsured_ShouldBeReady()
    {

        var policy = new DefaultFleetEnterprisePolicy();
        var unit = new Unit(1, "T-101", "3AKJHHDR5LS982145", "65-AA-1B", "Kenworth T680", 2024, "TRACTOCAMION", 1)
        {
            Status = "DISPONIBLE",
            Insurance = new UnitInsurance
            {
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            SctInspection = new UnitSctInspection
            {
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(60)
            }
        };

        var result = policy.ValidateUnitForTrip(unit, DateTime.UtcNow);

        result.IsReady.Should().BeTrue();
        result.Issues.Should().BeEmpty();
        result.Message.Should().Contain("aprobada para viaje");
    }

    [Fact]
    public void UnitReadiness_DefaultPolicy_WhenUnitInTaller_ShouldFail()
    {
        var policy = new DefaultFleetEnterprisePolicy();
        var unit = new Unit(1, "T-102", "1FUJGLDR8ML782190", "72-BB-2C", "Freightliner Cascadia", 2023, "TRACTOCAMION", 1)
        {
            Status = "TALLER",
            Insurance = new UnitInsurance { CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(30) },
            SctInspection = new UnitSctInspection { MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(30) }
        };

        var result = policy.ValidateUnitForTrip(unit, DateTime.UtcNow);

        result.IsReady.Should().BeFalse();
        result.Issues.Should().Contain(i => i.Contains("TALLER"));
    }

    [Fact]
    public void UnitReadiness_DefaultPolicy_WhenCivilInsuranceExpired_ShouldFail()
    {
        var policy = new DefaultFleetEnterprisePolicy();
        var unit = new Unit(1, "T-103", "4V4NC9EH2NN654321", "88-CC-3D", "Volvo VNL 760", 2025, "TRACTOCAMION", 1)
        {
            Status = "DISPONIBLE",
            Insurance = new UnitInsurance { CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(-5) },
            SctInspection = new UnitSctInspection { MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(30) }
        };

        var result = policy.ValidateUnitForTrip(unit, DateTime.UtcNow);

        result.IsReady.Should().BeFalse();
        result.Issues.Should().Contain(i => i.Contains("Responsabilidad Civil"));
    }

    [Fact]
    public void UnitReadiness_VortexLogistics_WhenTripleInsuranceAndGpsValid_ShouldBeReady()
    {

        var policy = new StrictProfileFleetEnterprisePolicy();
        var unit = new Unit(6, "RL-201", "1FUJGLDR8ML999991", "99-RL-01", "Kenworth T680", 2025, "TRACTOCAMION", 2)
        {
            Status = "DISPONIBLE",
            Insurance = new UnitInsurance
            {
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(60),
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(60),
                EnvironmentalPolicyExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            SctInspection = new UnitSctInspection
            {
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            Telemetry = new UnitTelemetry
            {
                GpsDeviceId = "GPS-RL-201"
            }
        };

        var result = policy.ValidateUnitForTrip(unit, DateTime.UtcNow);

        result.IsReady.Should().BeTrue();
        result.Issues.Should().BeEmpty();
        result.Message.Should().Contain("alta seguridad Vortex Logistics");
    }

    [Fact]
    public void UnitReadiness_VortexLogistics_WhenCargoInsuranceMissingOrExpiredWithin15Days_ShouldFail()
    {

        var policy = new StrictProfileFleetEnterprisePolicy();
        var unit = new Unit(7, "RL-202", "3AKJHHDR5LS999992", "99-RL-02", "Freightliner Cascadia", 2024, "TRACTOCAMION", 2)
        {
            Status = "DISPONIBLE",
            Insurance = new UnitInsurance
            {
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(60),
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(5), 
                EnvironmentalPolicyExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            SctInspection = new UnitSctInspection
            {
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            Telemetry = new UnitTelemetry
            {
                GpsDeviceId = "GPS-RL-202"
            }
        };

        var result = policy.ValidateUnitForTrip(unit, DateTime.UtcNow);

        result.IsReady.Should().BeFalse();
        result.Issues.Should().Contain(i => i.Contains("Seguro de Carga sin margen de 15 días"));
    }

    [Fact]
    public void UnitReadiness_VortexLogistics_WhenGpsMissing_ShouldFail()
    {

        var policy = new StrictProfileFleetEnterprisePolicy();
        var unit = new Unit(8, "RL-203", "1FUJGLDR8ML999993", "99-RL-03", "Kenworth T680", 2025, "TRACTOCAMION", 2)
        {
            Status = "DISPONIBLE",
            Insurance = new UnitInsurance
            {
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(60),
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(60),
                EnvironmentalPolicyExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            SctInspection = new UnitSctInspection
            {
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(60)
            },
            Telemetry = null 
        };

        var result = policy.ValidateUnitForTrip(unit, DateTime.UtcNow);

        result.IsReady.Should().BeFalse();
        result.Issues.Should().Contain(i => i.Contains("GPS"));
    }

    [Fact]
    public void CompanyCompliance_DefaultPolicy_WhenRfcValidAndCsdValid_ShouldBeCompliant()
    {

        var policy = new DefaultFleetEnterprisePolicy();
        var company = new Company(1, "Vortex Transportes S.A. de C.V.", "VTX", "VTX010101XYZ")
        {
            DigitalCertificate = new CompanyDigitalCertificate
            {
                CertificateNumber = "30001000000000001",
                CertificateExpirationDateUtc = DateTime.UtcNow.AddYears(2),
                HasCsdInstalled = true
            }
        };

        var result = policy.ValidateCompanyCompliance(company);

        result.IsCompliant.Should().BeTrue();
        result.Issues.Should().BeEmpty();
    }

    [Fact]
    public void CompanyCompliance_VortexLogistics_WhenCsdExpiresInLessThan30Days_ShouldFailAlert()
    {

        var policy = new StrictProfileFleetEnterprisePolicy();
        var company = new Company(2, "Vortex Logística Especializada S.A. de C.V.", "VLE", "VLE150220AA1")
        {
            TaxProfile = new CompanyTaxProfile
            {
                SctGeneralPermitNumber = "SCT-FED-00202"
            },
            DigitalCertificate = new CompanyDigitalCertificate
            {
                CertificateNumber = "30001000000000002",
                CertificateExpirationDateUtc = DateTime.UtcNow.AddDays(15), 
                HasCsdInstalled = true
            }
        };

        var result = policy.ValidateCompanyCompliance(company);

        result.IsCompliant.Should().BeFalse();
        result.Issues.Should().Contain(i => i.Contains("Margen legal mínimo: 30 días"));
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesCorrectPolicy_ForCompany1AndCompany2()
    {

        var policyCompany1 = _policyProvider.GetPolicy<IFleetEnterprisePolicy>(1);
        var policyCompany2 = _policyProvider.GetPolicy<IFleetEnterprisePolicy>(2);

        policyCompany1.Should().BeOfType<DefaultFleetEnterprisePolicy>();
        policyCompany2.Should().BeOfType<StrictProfileFleetEnterprisePolicy>();
    }

    [Fact]
    public void CreateUnitValidator_WhenVinLengthInvalid_ShouldHaveValidationError()
    {

        var validator = new CreateUnitValidator();
        var request = new CreateUnitRequest(
            CompanyId: 1,
            EconomicNumber: "T-999",
            Vin: "SHORT123", 
            Plate: "11-AA-22",
            Brand: "Kenworth",
            ModelYear: 2024);

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Vin");
    }

    [Fact]
    public void CreateCompanyValidator_WhenRfcInvalid_ShouldHaveValidationError()
    {

        var validator = new CreateCompanyValidator();
        var request = new CreateCompanyRequest(
            BusinessName: "Empresa Invalida S.A.",
            TradeName: "Invalida",
            Rfc: "RFC_INVALIDO_123", 
            CompanyCode: "EMP-99");

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Rfc");
    }

    [Fact]
    public async Task FleetMasterService_CreateUnit_AddsUnitWithSatellites()
    {

        var request = new CreateUnitRequest(
            CompanyId: 1,
            EconomicNumber: "T-801",
            Vin: "3AKJHHDR5LS112233",
            Plate: "55-ZX-9A",
            Brand: "Kenworth T680",
            ModelYear: 2024,
            UnitType: "TRACTOCAMION",
            Status: "DISPONIBLE",
            EngineBrand: "CUMMINS",
            EngineModel: "ISX15",
            CivilInsuranceCompany: "QUALITAS",
            CivilPolicyNumber: "POL-801",
            CivilPolicyExpiryDate: DateTime.UtcNow.AddDays(180),
            CurrentOdometerKm: 15000m);

        var result = await _service.CreateUnitAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.EconomicNumber.Should().Be("T-801");
        result.Value.Specification.Should().NotBeNull();
        result.Value.Specification!.EngineBrand.Should().Be("CUMMINS");
        result.Value.Insurance.Should().NotBeNull();
        result.Value.Insurance!.CivilPolicyNumber.Should().Be("POL-801");
        result.Value.Telemetry.Should().NotBeNull();
        result.Value.Telemetry!.CurrentOdometerKm.Should().Be(15000m);
    }

    [Fact]
    public async Task FleetMasterService_InsuranceAlerts_DetectsCriticalAndExpiringPolicies()
    {

        var unitValid = new Unit(10, "T-VAL", "11111111111111111", "AA-11-AA", "Kenworth", 2024, "TRACTOCAMION", 1)
        {
            Insurance = new UnitInsurance { CivilPolicyNumber = "P-VAL", CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(100) }
        };

        var unitExpiringSoon = new Unit(11, "T-EXP", "22222222222222222", "BB-22-BB", "Freightliner", 2023, "TRACTOCAMION", 1)
        {
            Insurance = new UnitInsurance { CivilPolicyNumber = "P-EXP", CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(7) }
        };

        var unitExpired = new Unit(12, "T-CRIT", "33333333333333333", "CC-33-CC", "Volvo", 2022, "TRACTOCAMION", 1)
        {
            Insurance = new UnitInsurance { CivilPolicyNumber = "P-CRIT", CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(-3) }
        };

        _dbContext.Units.AddRange(unitValid, unitExpiringSoon, unitExpired);
        await _dbContext.SaveChangesAsync();

        var result = await _service.GetInsuranceAlertsAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        var alerts = result.Value!;
        var critAlert = alerts.FirstOrDefault(a => a.UnitId == 12);
        critAlert.Should().NotBeNull();
        critAlert!.Severity.Should().Be("CRITICO_VENCIDO");

        var soonAlert = alerts.FirstOrDefault(a => a.UnitId == 11);
        soonAlert.Should().NotBeNull();
        soonAlert!.Severity.Should().Be("ALERTA_15_DIAS");
    }

    [Fact]
    public async Task FleetMasterService_CreateCompany_PreventsDuplicateRfc()
    {
        var request1 = new CreateCompanyRequest(
            BusinessName: "Transportes Alfa S.A. de C.V.",
            TradeName: "Alfa",
            Rfc: "TAL010101XYZ",
            CompanyCode: "ALF-01");

        var result1 = await _service.CreateCompanyAsync(request1);
        result1.IsSuccess.Should().BeTrue();

        var request2 = new CreateCompanyRequest(
            BusinessName: "Transportes Alfa Copia S.A. de C.V.",
            TradeName: "Alfa Copia",
            Rfc: "TAL010101XYZ", 
            CompanyCode: "ALF-02");

        var result2 = await _service.CreateCompanyAsync(request2);

        result2.IsSuccess.Should().BeFalse();
        result2.Error.Should().Contain("ya se encuentra registrado");
    }
}
