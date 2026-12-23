using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Application.Features.ImssAffiliation.Services;
using Vortex.Application.Features.ImssAffiliation.Validators;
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
using Xunit;

namespace Vortex.Tests.Features;

public class ImssLaborAffiliationPhase158Tests
{
    private (ImssAffiliationService Service, VortexDbContext DbContext, IServiceProvider Provider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();

        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        var tenantContext = new TestTenantContext(companyId);
        services.AddSingleton<ITenantContext>(tenantContext);

        services.AddTransient<DefaultImssAffiliationPolicy>();
        services.AddTransient<StrictProfileImssAffiliationPolicy>();
        services.AddSingleton<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddSingleton<CreateImssAffiliationMovementRequestValidator>();
        services.AddSingleton<CreateMedicalDisabilityRequestValidator>();
        services.AddSingleton<CreateOperatorSalaryCategoryRequestValidator>();
        services.AddSingleton<CreatePayrollDeductionConceptRequestValidator>();
        services.AddSingleton<CreateGroupDeductionRuleRequestValidator>();
        services.AddSingleton<CreateMinimumWageRateRequestValidator>();
        services.AddSingleton<CreateAlimonyPensionOrderRequestValidator>();

        var provider = services.BuildServiceProvider();
        var dbContext = provider.GetRequiredService<VortexDbContext>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var service = new ImssAffiliationService(
            dbContext,
            policyProvider,
            tenantContext,
            provider.GetRequiredService<CreateImssAffiliationMovementRequestValidator>(),
            provider.GetRequiredService<CreateMedicalDisabilityRequestValidator>(),
            provider.GetRequiredService<CreateOperatorSalaryCategoryRequestValidator>(),
            provider.GetRequiredService<CreatePayrollDeductionConceptRequestValidator>(),
            provider.GetRequiredService<CreateGroupDeductionRuleRequestValidator>(),
            provider.GetRequiredService<CreateMinimumWageRateRequestValidator>(),
            provider.GetRequiredService<CreateAlimonyPensionOrderRequestValidator>()
        );

        return (service, dbContext, provider);
    }

    [Fact]
    public void DefaultPolicy_ValidateAffiliationSalaryLimits_AllowsValidSalary()
    {
        var policy = new DefaultImssAffiliationPolicy();
        decimal sdi = 500m;
        decimal minWage = 248.93m;
        decimal maxCap = 2714.25m;

        var isValid = policy.ValidateAffiliationSalaryLimits(sdi, minWage, maxCap, out var error);

        isValid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void DefaultPolicy_ValidateAffiliationSalaryLimits_RejectsBelowMinimumWage()
    {
        var policy = new DefaultImssAffiliationPolicy();
        decimal sdi = 200m;
        decimal minWage = 248.93m;
        decimal maxCap = 2714.25m;

        var isValid = policy.ValidateAffiliationSalaryLimits(sdi, minWage, maxCap, out var error);

        isValid.Should().BeFalse();
        error.Should().Contain("no puede ser inferior al Salario Mínimo");
    }

    [Fact]
    public void StrictProfilePolicy_ValidateAffiliationSalaryLimits_EnforcesBorderMinimumWage()
    {
        var policy = new StrictProfileImssAffiliationPolicy();
        decimal sdi = 300m;
        decimal borderMinWage = 374.89m;
        decimal maxCap = 2714.25m;

        var isValid = policy.ValidateAffiliationSalaryLimits(sdi, borderMinWage, maxCap, out var error);

        isValid.Should().BeFalse();
        error.Should().Contain("[Frontera Norte]");
    }

    [Fact]
    public void DefaultPolicy_ValidateMedicalDisabilityDays_RequiresSt7WhenOver3Days()
    {
        var policy = new DefaultImssAffiliationPolicy();

        var passResult = policy.ValidateMedicalDisabilityDays("RIESGO_TRABAJO", 3, false, out var passError);
        passResult.Should().BeTrue();

        var failResult = policy.ValidateMedicalDisabilityDays("RIESGO_TRABAJO", 7, false, out var failError);
        failResult.Should().BeFalse();
        failError.Should().Contain("exigen dictamen oficial ST-7");
    }

    [Fact]
    public void StrictProfilePolicy_ValidateMedicalDisabilityDays_RequiresSt7FromDayOne()
    {
        var policy = new StrictProfileImssAffiliationPolicy();

        var failResult = policy.ValidateMedicalDisabilityDays("RIESGO_TRABAJO", 1, false, out var failError);
        failResult.Should().BeFalse();
        failError.Should().Contain("Seguridad");

        var passResult = policy.ValidateMedicalDisabilityDays("RIESGO_TRABAJO", 1, true, out var passError);
        passResult.Should().BeTrue();
    }

    [Fact]
    public void DefaultPolicy_ValidateAlimonyPensionLimit_RejectsOver50Percent()
    {
        var policy = new DefaultImssAffiliationPolicy();
        decimal netSalary = 10000m;
        decimal deduction = 6000m; 

        var isValid = policy.ValidateAlimonyPensionLimit(deduction, netSalary, out var error);

        isValid.Should().BeFalse();
        error.Should().Contain("límite máximo legal estándar del 50%");
    }

    [Fact]
    public void StrictProfilePolicy_ValidateAlimonyPensionLimit_AllowsUpTo60Percent()
    {
        var policy = new StrictProfileImssAffiliationPolicy();
        decimal netSalary = 10000m;
        decimal deduction = 5500m; 

        var isValid = policy.ValidateAlimonyPensionLimit(deduction, netSalary, out var error);

        isValid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public async Task Service_CreateMovement_ValidatesAndSavesSuccessfully()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var request = new CreateImssAffiliationMovementRequest(
            EmployeeId: 101,
            EmployeeCode: "EMP-101",
            EmployeeFullName: "Carlos Mendoza Silva",
            Nss: "12345678901",
            Curp: "MESC850512HDFRLL01",
            Rfc: "MESC850512AA1",
            MovementType: "ALTA",
            MovementDate: DateTime.UtcNow.Date,
            DailyIntegratedSalary: 450.50m,
            BaseSalary: 380.00m,
            EmployerRegistration: "Y1234567890",
            IdseBatchFolio: null,
            SeparationReason: null,
            Notes: "Alta inicial operador de tractocamión"
        );

        var result = await service.CreateMovementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.EmployeeCode.Should().Be("EMP-101");
        result.Value.Status.Should().Be("PENDIENTE");

        var inDb = await dbContext.ImssAffiliationMovements.FirstOrDefaultAsync(x => x.EmployeeCode == "EMP-101");
        inDb.Should().NotBeNull();
        inDb!.DailyIntegratedSalary.Should().Be(450.50m);
    }

    [Fact]
    public async Task Service_GenerateIdseBatch_AssignsBatchFolioAndUpdatesStatus()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var m1 = new ImssAffiliationMovement
        {
            CompanyId = 1,
            EmployeeId = 1,
            EmployeeCode = "E-01",
            EmployeeFullName = "Juan Perez",
            Nss = "11111111111",
            Curp = "PEJU800101HDFRLL01",
            Rfc = "PEJU800101AA1",
            MovementType = "ALTA",
            DailyIntegratedSalary = 400m,
            EmployerRegistration = "Y001",
            Status = "PENDIENTE"
        };
        var m2 = new ImssAffiliationMovement
        {
            CompanyId = 1,
            EmployeeId = 2,
            EmployeeCode = "E-02",
            EmployeeFullName = "Maria Lopez",
            Nss = "22222222222",
            Curp = "LOMA850202MDFRLL02",
            Rfc = "LOMA850202BB2",
            MovementType = "MODIFICACION_SALARIO",
            DailyIntegratedSalary = 650m,
            EmployerRegistration = "Y001",
            Status = "PENDIENTE"
        };

        dbContext.ImssAffiliationMovements.AddRange(m1, m2);
        await dbContext.SaveChangesAsync();

        var batchResult = await service.GenerateIdseBatchAsync(new List<int> { m1.Id, m2.Id });

        batchResult.IsSuccess.Should().BeTrue();
        batchResult.Value.Should().StartWith("IDSE-");

        var updatedMovements = await dbContext.ImssAffiliationMovements.ToListAsync();
        updatedMovements.All(x => x.Status == "ENVIADO_IDSE").Should().BeTrue();
        updatedMovements.All(x => x.IdseBatchFolio == batchResult.Value).Should().BeTrue();
    }

    [Fact]
    public async Task Service_CreateDisability_AuditsSuccessfully()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var request = new CreateMedicalDisabilityRequest(
            EmployeeId: 105,
            EmployeeCode: "EMP-105",
            EmployeeFullName: "Roberto Garza Cantu",
            CertificateFolio: "INC-IMSS-9921",
            DisabilityBranch: "ENFERMEDAD_GENERAL",
            DisabilityType: "INICIAL",
            DisabilityPercentage: 100m,
            StartDate: DateTime.UtcNow.Date,
            EndDate: DateTime.UtcNow.Date.AddDays(7),
            DaysSubsidized: 7,
            IsSt7Approved: false,
            MedicalUnit: "UMF No. 24 IMSS",
            DoctorLicense: "CED-884120",
            Observations: "Incapacidad por cuadro respiratorio agudo"
        );

        var createResult = await service.CreateDisabilityAsync(request);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Status.Should().Be("REGISTRADA");

        var auditResult = await service.AuditDisabilityAsync(
            createResult.Value.Id,
            new AuditMedicalDisabilityRequest(IsApproved: true, HasSt7: false, Observations: "Auditado por RH")
        );

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value.Status.Should().Be("AUDITADA");
    }

    [Fact]
    public async Task Service_CreateSalaryCategory_RejectsDuplicates()
    {
        var (service, _, _) = CreateTestEnvironment(1);

        var request = new CreateOperatorSalaryCategoryRequest(
            CategoryCode: "CAT-OP-FULL",
            CategoryName: "Operador de Tracto Full Doble Articulado",
            TripType: "FULL_DOBLE",
            BaseDailySalary: 680m,
            PerformanceBonusPercentage: 15m,
            MinimumExperienceYears: 3,
            Observations: "Categoría especializada para doble semirremolque"
        );

        var res1 = await service.CreateSalaryCategoryAsync(request);
        res1.IsSuccess.Should().BeTrue();

        var res2 = await service.CreateSalaryCategoryAsync(request);
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("Ya existe una categoría salarial");
    }

    [Fact]
    public async Task Service_CreateAlimonyOrder_RespectsPensionLimits()
    {
        var (service, _, _) = CreateTestEnvironment(1);

        var invalidRequest = new CreateAlimonyPensionOrderRequest(
            EmployeeId: 201,
            EmployeeCode: "EMP-201",
            EmployeeFullName: "Alfonso Martinez",
            CourtFileNumber: "EXP-FAM-2026/89",
            JudicialAuthority: "Juzgado 3ro Familiar Toluca",
            BeneficiaryName: "Lucia Sanchez Rivera",
            BeneficiaryRfc: "SARL880101CC1",
            BeneficiaryBank: "BBVA",
            BeneficiaryClabe: "012180001234567890",
            PensionCalculationType: "PORCENTAJE_PERCEPCIONES_NETAS",
            PercentageOrAmount: 70m, 
            AppliesToBonuses: true,
            OrderStartDate: DateTime.UtcNow.Date,
            OrderEndDate: null,
            Observations: "Pensión alimenticia con retención excesiva"
        );

        var failResult = await service.CreateAlimonyOrderAsync(invalidRequest);
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("50%");

        var validRequest = invalidRequest with { PercentageOrAmount = 35m };
        var successResult = await service.CreateAlimonyOrderAsync(validRequest);
        successResult.IsSuccess.Should().BeTrue();
        successResult.Value.Status.Should().Be("ACTIVA");
    }

    [Fact]
    public async Task Service_GetSummary_CalculatesAccurateDashboardKpis()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        dbContext.ImssAffiliationMovements.AddRange(
            new ImssAffiliationMovement { CompanyId = 1, EmployeeCode = "E1", EmployeeFullName = "E1", Nss = "1", MovementType = "ALTA", Status = "PENDIENTE" },
            new ImssAffiliationMovement { CompanyId = 1, EmployeeCode = "E2", EmployeeFullName = "E2", Nss = "2", MovementType = "BAJA", Status = "APROBADO_IMSS" }
        );

        dbContext.ImssDisabilityCertificates.Add(
            new ImssDisabilityCertificate { CompanyId = 1, EmployeeCode = "E1", CertificateFolio = "C1", DisabilityBranch = "EG", MedicalUnit = "U1", Status = "REGISTRADA" }
        );

        dbContext.OperatorSalaryCategories.Add(
            new OperatorSalaryCategory { CompanyId = 1, CategoryCode = "C1", CategoryName = "Cat 1", TripType = "SENCILLO", BaseDailySalary = 500m, IsActive = true }
        );

        dbContext.AlimonyPensionOrders.Add(
            new AlimonyPensionOrder { CompanyId = 1, EmployeeCode = "E1", CourtFileNumber = "OF-1", JudicialAuthority = "J1", BeneficiaryName = "B1", PensionCalculationType = "PORCENTAJE", PercentageOrAmount = 30m, Status = "ACTIVA" }
        );

        dbContext.GroupDeductionRules.Add(
            new GroupDeductionRule { CompanyId = 1, DeductionConceptId = 1, DeductionCode = "D1", TargetGroup = "OPERADORES", RuleType = "PORCENTAJE", RateValue = 2m, Periodicity = "SEMANAL", IsActive = true }
        );

        dbContext.MinimumWageRates.AddRange(
            new MinimumWageRate { CompanyId = 1, EffectiveYear = 2026, ZoneType = "GENERAL", DailyWage = 248.93m, UmaDailyValue = 108.57m, UmiDailyValue = 100.81m, ImssUpperCapSalary = 2714.25m, IsActive = true },
            new MinimumWageRate { CompanyId = 1, EffectiveYear = 2026, ZoneType = "FRONTERA_NORTE", DailyWage = 374.89m, UmaDailyValue = 108.57m, UmiDailyValue = 100.81m, ImssUpperCapSalary = 2714.25m, IsActive = true }
        );

        await dbContext.SaveChangesAsync();

        var summaryResult = await service.GetSummaryAsync();

        summaryResult.IsSuccess.Should().BeTrue();
        var s = summaryResult.Value;
        s.TotalMovements.Should().Be(2);
        s.PendingMovements.Should().Be(1);
        s.ActiveDisabilities.Should().Be(1);
        s.TotalSalaryCategories.Should().Be(1);
        s.ActiveAlimonyOrders.Should().Be(1);
        s.TotalDeductionRules.Should().Be(1);
        s.CurrentGeneralMinimumWage.Should().Be(248.93m);
        s.CurrentBorderMinimumWage.Should().Be(374.89m);
    }

    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";
        public string CurrentCompanyRfc { get; set; } = "TEST800101AA1";
        public string CurrentCompanyName { get; set; } = "Vortex IMSS Test";
        public bool IsSuperAdmin { get; set; } = false;
        public bool IsMultiTenantOperation => true;
        public TestTenantContext(int companyId) => CurrentCompanyId = companyId;

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
