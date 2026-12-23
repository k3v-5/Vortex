using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Application.Features.Payroll.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeServiceTests
{
    private static VortexDbContext CreateInMemoryContext(string dbName, int currentCompanyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(t => t.CurrentCompanyId).Returns(currentCompanyId);
        mockTenantContext.Setup(t => t.CurrentUser).Returns("TEST_USER");

        return new VortexDbContext(options, mockTenantContext.Object);
    }

    private static (EmployeeService Service, VortexDbContext Context) CreateTestService(string dbName, int currentCompanyId = 1)
    {
        var context = CreateInMemoryContext(dbName, currentCompanyId);

        var services = new ServiceCollection();
        services.AddTransient<DefaultPayrollPolicy>();
        services.AddTransient<StrictProfilePayrollPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);

        var mockTenant = new Mock<ITenantContext>();
        mockTenant.Setup(t => t.CurrentCompanyId).Returns(currentCompanyId);
        mockTenant.Setup(t => t.CurrentUser).Returns("TEST_USER");

        var createVal = new CreateEmployeeValidator();
        var updateVal = new UpdateEmployeeValidator();
        var incidentVal = new AddEmployeeIncidentValidator();
        var payrollVal = new CalculatePayrollValidator();

        var service = new EmployeeService(
            context,
            policyProvider,
            mockTenant.Object,
            createVal,
            updateVal,
            incidentVal,
            payrollVal);

        return (service, context);
    }

    [Fact]
    public async Task CreateEmployee_WithFullSatellites_PersistsAndReturnsDetail()
    {

        var (service, context) = CreateTestService(nameof(CreateEmployee_WithFullSatellites_PersistsAndReturnsDetail));

        var request = new CreateEmployeeRequest(
            CompanyId: 1,
            EmployeeNumber: "OP-9901",
            FirstName: "Fernando",
            MiddleName: "Javier",
            LastName: "Torres",
            SecondLastName: "López",
            Rfc: "TOLF850101XYZ",
            Curp: "TOLF850101HDFRRN01",
            JobTitle: "OPERADOR_FULL",
            Email: "fernando.torres@transporte.mx",
            Phone: "8181234567",
            AddressStreet: "Av. Industrial 400",
            AddressCity: "Apodaca",
            AddressState: "Nuevo León",
            AddressPostalCode: "66600",
            Department: "OPERACIONES",
            Position: "OPERADOR_SENIOR",
            DailySalary: 700.00m,
            WeeklySalary: 4900.00m,
            PayPerKilometerRate: 3.00m,
            BankName: "BBVA",
            BankAccount: "1234567890",
            Clabe: "012180001234567890",
            Nss: "12345678901",
            ImssSalary: 700.00m,
            Sdi: 735.00m,
            InfonavitCreditNumber: null,
            FiscalPostalCode: "66600",
            IsDriver: true,
            LicenseNumber: "LIC-FED-77889",
            LicenseType: "FEDERAL_E",
            LicenseExpiryDate: DateTime.UtcNow.AddMonths(18),
            MedicalCertificateExpiry: DateTime.UtcNow.AddMonths(12),
            DriverCategory: "FULL",
            DoubleArticulatedCertified: true,
            DangerousGoodsCertified: false,
            YearsOfExperience: 10);

        var result = await service.CreateEmployeeAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.EmployeeNumber.Should().Be("OP-9901");
        result.Value.FullName.Should().Be("Fernando Javier Torres López");
        result.Value.Employment.Should().NotBeNull();
        result.Value.Employment!.PayPerKilometerRate.Should().Be(3.00m);
        result.Value.SocialSecurity.Should().NotBeNull();
        result.Value.SocialSecurity!.Nss.Should().Be("12345678901");
        result.Value.DriverProfile.Should().NotBeNull();
        result.Value.DriverProfile!.DoubleArticulatedCertified.Should().BeTrue();
    }

    [Fact]
    public async Task CreateEmployee_WhenDriverWithoutLicense_FailsValidation()
    {

        var (service, _) = CreateTestService(nameof(CreateEmployee_WhenDriverWithoutLicense_FailsValidation));

        var request = new CreateEmployeeRequest(
            CompanyId: 1,
            EmployeeNumber: "OP-9902",
            FirstName: "Carlos",
            MiddleName: null,
            LastName: "Gómez",
            SecondLastName: null,
            Rfc: "GOCC900101AA1",
            Curp: "GOCC900101HDFRR002",
            JobTitle: "OPERADOR",
            Email: "carlos@transporte.mx",
            Phone: "8180001122",
            AddressStreet: null,
            AddressCity: null,
            AddressState: null,
            AddressPostalCode: null,
            Department: null,
            Position: null,
            DailySalary: null,
            WeeklySalary: null,
            PayPerKilometerRate: null,
            BankName: null,
            BankAccount: null,
            Clabe: null,
            Nss: null,
            ImssSalary: null,
            Sdi: null,
            InfonavitCreditNumber: null,
            FiscalPostalCode: null,
            IsDriver: true,
            LicenseNumber: ""); 

        var result = await service.CreateEmployeeAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("número de licencia federal es obligatorio");
    }

    [Fact]
    public async Task CreateEmployee_WhenDuplicateEmployeeNumber_ReturnsFailure()
    {

        var (service, context) = CreateTestService(nameof(CreateEmployee_WhenDuplicateEmployeeNumber_ReturnsFailure));

        var existing = new Employee(1, "OP-DUPLICADO", "Pedro Pedro", "PEPE800101XYZ", "PEPE800101HDFRR003", "OPERADOR", "LIC-11", 1);
        context.Employees.Add(existing);
        await context.SaveChangesAsync();

        var request = new CreateEmployeeRequest(
            CompanyId: 1,
            EmployeeNumber: "OP-DUPLICADO",
            FirstName: "Nuevo",
            MiddleName: null,
            LastName: "Empleado",
            SecondLastName: null,
            Rfc: "NUEL800101XYZ",
            Curp: "NUEL800101HDFRRN04",
            JobTitle: "MECANICO",
            Email: "nuevo@empresa.mx",
            Phone: "8180003344",
            AddressStreet: null,
            AddressCity: null,
            AddressState: null,
            AddressPostalCode: null,
            Department: null,
            Position: null,
            DailySalary: null,
            WeeklySalary: null,
            PayPerKilometerRate: null,
            BankName: null,
            BankAccount: null,
            Clabe: null,
            Nss: null,
            ImssSalary: null,
            Sdi: null,
            InfonavitCreditNumber: null,
            FiscalPostalCode: null);

        var result = await service.CreateEmployeeAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Ya existe un trabajador registrado con el número de nómina");
    }

    [Fact]
    public async Task AddIncident_AddsIncidentToEmployeeRecord()
    {

        var (service, context) = CreateTestService(nameof(AddIncident_AddsIncidentToEmployeeRecord));

        var emp = new Employee(10, "OP-INC-01", "Raúl Ramos", "RARA800101XYZ", "RARA800101HDFRRN05", "OPERADOR", "LIC-33", 1);
        context.Employees.Add(emp);
        await context.SaveChangesAsync();

        var request = new AddEmployeeIncidentRequest(
            IncidentType: "INCAPACIDAD_IMSS",
            StartDate: DateTime.UtcNow.Date,
            EndDate: DateTime.UtcNow.Date.AddDays(3),
            DaysCount: 3,
            Comments: "Incapacidad por enfermedad general IMSS",
            DeductionOrBonusAmount: 0m,
            IsApproved: true);

        var result = await service.CreateIncidentAsync(10, request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Incidents.Should().HaveCount(1);
        result.Value.Incidents[0].IncidentType.Should().Be("INCAPACIDAD_IMSS");
        result.Value.Incidents[0].IsApproved.Should().BeTrue();
    }

    [Fact]
    public async Task GetLicensesExpiringSoon_SortsByDaysRemainingAscending()
    {

        var (service, context) = CreateTestService(nameof(GetLicensesExpiringSoon_SortsByDaysRemainingAscending));

        var emp1 = new Employee(1, "OP-01", "Chofer Pronto", "CHOP800101XYZ", "CHOP800101HDFRRN06", "OPERADOR", "L1", 1);
        emp1.SetDriverProfile(new EmployeeDriverProfile(1, true, "L1", "FEDERAL_B", DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(60), null, "SENCILLO", false, false, 5));

        var emp2 = new Employee(2, "OP-02", "Chofer Vencido", "CHOV800101XYZ", "CHOV800101HDFRRN07", "OPERADOR", "L2", 1);
        emp2.SetDriverProfile(new EmployeeDriverProfile(2, true, "L2", "FEDERAL_B", DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(60), null, "SENCILLO", false, false, 3));

        var emp3 = new Employee(3, "OP-03", "Chofer Lejano", "CHOL800101XYZ", "CHOL800101HDFRRN08", "OPERADOR", "L3", 1);
        emp3.SetDriverProfile(new EmployeeDriverProfile(3, true, "L3", "FEDERAL_B", DateTime.UtcNow.AddDays(45), DateTime.UtcNow.AddDays(60), null, "SENCILLO", false, false, 8));

        context.Employees.AddRange(emp1, emp2, emp3);
        await context.SaveChangesAsync();

        var alerts = await service.GetLicensesExpiringSoonAsync(daysThreshold: 60);

        alerts.Should().HaveCount(3);

        alerts[0].EmployeeNumber.Should().Be("OP-02");
        alerts[0].Severity.Should().Be("CRITICO_VENCIDO");

        alerts[1].EmployeeNumber.Should().Be("OP-01");
        alerts[1].Severity.Should().Be("ALERTA_30_DIAS");

        alerts[2].EmployeeNumber.Should().Be("OP-03");
        alerts[2].Severity.Should().Be("PRECAUCION_60_DIAS");
    }

    [Fact]
    public async Task ValidateDriverEligibility_WhenCompany2_FailsIfLicenseExpiringInLessThan30Days()
    {

        var (service, context) = CreateTestService(nameof(ValidateDriverEligibility_WhenCompany2_FailsIfLicenseExpiringInLessThan30Days), currentCompanyId: 2);

        var driver = new Employee(20, 2, "RL-OP-20", "Esteban", null, "Quiróz", "Salas", "QUSE800101XYZ", "QUSE800101HDFRRN09", "OPERADOR", "esteban@vortex.mx", "8180005566", "ACTIVO");

        driver.SetDriverProfile(new EmployeeDriverProfile(20, true, "LIC-RL-99", "FEDERAL_E", DateTime.UtcNow.AddDays(15), DateTime.UtcNow.AddDays(100), null, "FULL", true, false, 5));

        context.Employees.Add(driver);
        await context.SaveChangesAsync();

        var eligibility = await service.ValidateDriverEligibilityAsync(20, DateTime.UtcNow);

        eligibility.IsEligible.Should().BeFalse();
        eligibility.Message.Should().Contain("margen menor a 30 días reglamentarios");
    }

    [Fact]
    public async Task ValidateDriverEligibility_WhenCompany2_SucceedsIfLicenseHasOver30DaysAndValidMedical()
    {

        var (service, context) = CreateTestService(nameof(ValidateDriverEligibility_WhenCompany2_SucceedsIfLicenseHasOver30DaysAndValidMedical), currentCompanyId: 2);

        var driver = new Employee(21, 2, "RL-OP-21", "Mauricio", null, "Treviño", "Garza", "TRGM800101XYZ", "TRGM800101HDFRRN10", "OPERADOR", "mauricio@vortex.mx", "8180007788", "ACTIVO");
        driver.SetDriverProfile(new EmployeeDriverProfile(21, true, "LIC-RL-100", "FEDERAL_E", DateTime.UtcNow.AddDays(120), DateTime.UtcNow.AddDays(180), null, "FULL", true, false, 7));

        context.Employees.Add(driver);
        await context.SaveChangesAsync();

        var eligibility = await service.ValidateDriverEligibilityAsync(21, DateTime.UtcNow);

        eligibility.IsEligible.Should().BeTrue();
        eligibility.Message.Should().Contain("apto para despacho");
    }

    [Fact]
    public async Task CalculateDriverPayroll_WhenDefaultPolicy_CalculatesStandardRateAndBonus()
    {

        var (service, context) = CreateTestService(nameof(CalculateDriverPayroll_WhenDefaultPolicy_CalculatesStandardRateAndBonus));

        var driver = new Employee(30, "OP-CALC-1", "Alfonso Reyes", "REYA800101XYZ", "REYA800101HDFRRN11", "OPERADOR", "LIC-55", 1);
        driver.SetEmployment(new EmployeeEmployment(30, DateTime.UtcNow.AddYears(-1), "OPERACIONES", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 500m, 15000m, 3500m, 2.50m, "BBVA", "1", "1"));
        driver.SetDriverProfile(new EmployeeDriverProfile(30, true, "LIC-55", "FEDERAL_B", DateTime.UtcNow.AddMonths(12), DateTime.UtcNow.AddMonths(12), null, "SENCILLO", false, false, 3));

        context.Employees.Add(driver);
        await context.SaveChangesAsync();

        var request = new CalculatePayrollRequest(
            EmployeeId: 30,
            KilometersTraveled: 1000m, 
            IsDoubleArticulated: false,
            UnjustifiedAbsences: 0); 

        var result = await service.CalculateDriverPayrollAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.KilometersPay.Should().Be(2500.00m);
        result.Value.PunctualityBonus.Should().Be(800.00m);
        result.Value.BaseSalary.Should().Be(3500.00m);
        result.Value.NetPay.Should().Be(3500m + 2500m + 800m); 
    }

    [Fact]
    public async Task CalculateDriverPayroll_WhenCompany2_CalculatesPremiumKmRateAndFullBonus()
    {

        var (service, context) = CreateTestService(nameof(CalculateDriverPayroll_WhenCompany2_CalculatesPremiumKmRateAndFullBonus), currentCompanyId: 2);

        var driver = new Employee(40, 2, "RL-OP-40", "Ramiro", null, "Cárdenas", "Vega", "CAVR800101XYZ", "CAVR800101HDFRRN12", "OPERADOR", "ramiro@vortex.mx", "8180009900", "ACTIVO");
        driver.SetEmployment(new EmployeeEmployment(40, DateTime.UtcNow.AddYears(-2), "OPERACIONES", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 800m, 24000m, 5600m, 3.20m, "BBVA", "2", "2"));
        driver.SetDriverProfile(new EmployeeDriverProfile(40, true, "LIC-66", "FEDERAL_E", DateTime.UtcNow.AddMonths(12), DateTime.UtcNow.AddMonths(12), null, "FULL", true, false, 8));

        context.Employees.Add(driver);
        await context.SaveChangesAsync();

        var request = new CalculatePayrollRequest(
            EmployeeId: 40,
            KilometersTraveled: 1500m, 
            IsDoubleArticulated: true,
            UnjustifiedAbsences: 0); 

        var result = await service.CalculateDriverPayrollAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.KilometersPay.Should().Be(4800.00m);
        result.Value.DoubleArticulatedBonus.Should().Be(900.00m);
        result.Value.PunctualityBonus.Should().Be(1500.00m);
        result.Value.PolicyApplied.Should().Contain("StrictProfilePayrollPolicy");
        result.Value.NetPay.Should().Be(5600m + 4800m + 900m + 1500m); 
    }

    [Fact]
    public async Task CalculateDriverPayroll_WhenCompany2AndDoubleArticulatedNotCertified_Fails()
    {

        var (service, context) = CreateTestService(nameof(CalculateDriverPayroll_WhenCompany2AndDoubleArticulatedNotCertified_Fails), currentCompanyId: 2);

        var driver = new Employee(41, 2, "RL-OP-41", "Gabriel", null, "Soto", "Mena", "SOMG800101XYZ", "SOMG800101HDFRRN13", "OPERADOR", "gabriel@vortex.mx", "8180001144", "ACTIVO");
        driver.SetDriverProfile(new EmployeeDriverProfile(41, true, "LIC-77", "FEDERAL_B", DateTime.UtcNow.AddMonths(12), DateTime.UtcNow.AddMonths(12), null, "SENCILLO", false, false, 2));

        context.Employees.Add(driver);
        await context.SaveChangesAsync();

        var request = new CalculatePayrollRequest(
            EmployeeId: 41,
            KilometersTraveled: 1000m,
            IsDoubleArticulated: true, 
            UnjustifiedAbsences: 0);

        var result = await service.CalculateDriverPayrollAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no cuenta con certificación autorizada para maniobrar configuración Doble Articulado");
    }
}
