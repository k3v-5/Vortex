using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public partial class PayrollIncidentsPhase119Tests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PayrollIncidentsDb_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options);
        Vortex.Tests.Helpers.TenantTestRuleHelper.SeedStrictProfile(db, 2);
        PayrollIncidentsCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        PayrollIncidentsCatalogSeeder.SeedAsync(db, 2).GetAwaiter().GetResult();
        return db;
    }

    private static PayrollIncidentsService CreateService(VortexDbContext context)
    {
        var policies = new List<IPayrollIncidentsPolicy>
        {
            new PayrollIncidentsDefaultPolicy(),
            new PayrollIncidentsSpecializedPolicy()
        };
        return new PayrollIncidentsService(context, policies);
    }

    [Fact]
    public void StandardPolicy_ShouldEnforceStandardTcuRules()
    {
        var policy = new PayrollIncidentsDefaultPolicy();

        policy.CompanyId.Should().Be(1);
        policy.MaxDeductionPercentageOfNetSalary.Should().Be(30.0m);
        policy.MaxUnjustifiedAbsencesThreshold.Should().Be(3);
        policy.RequireHmacAdjustmentAmountThreshold.Should().Be(25000.0m);
        policy.RequireDualSignaturesForNonFiscalDisbursement.Should().BeFalse();

        var valid = policy.ValidateManualAdjustment(5000m, 2000m, "Credit", out var err);
        valid.Should().BeTrue();
        err.Should().BeEmpty();

        var invalidNegative = policy.ValidateManualAdjustment(5000m, 6000m, "Credit", out var errNeg);
        invalidNegative.Should().BeFalse();
        errNeg.Should().Contain("negativo");
    }

    [Fact]
    public void SpecializedPolicy_ShouldEnforceStrictSoxRules()
    {
        var policy = new PayrollIncidentsSpecializedPolicy();

        policy.CompanyId.Should().Be(2);
        policy.MaxDeductionPercentageOfNetSalary.Should().Be(25.0m);
        policy.RequireHmacAdjustmentAmountThreshold.Should().Be(5000.0m);
        policy.RequireStrictRfcNssValidationInLayout.Should().BeTrue();
        policy.RequireDualSignaturesForNonFiscalDisbursement.Should().BeTrue();

        var valid = policy.ValidateManualAdjustment(10000m, 4000m, "Credit", out var err);
        valid.Should().BeTrue();

        var invalidExcessive = policy.ValidateManualAdjustment(60000m, 55000m, "Debit", out var errLimit);
        invalidExcessive.Should().BeFalse();
        errLimit.Should().Contain("Comité de Compensaciones");
    }

    [Fact]
    public async Task Service_ShouldSeedInitialData_WhenCalledFirstTime()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var result = await service.GetIncidentTypesAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        result.Value.Should().Contain(x => x.Code == "FALTA_INJ");
        result.Value.Should().Contain(x => x.Code == "FESTIVO_LAB");
    }

    [Fact]
    public async Task CreateIncidentType_ShouldSucceed_AndRejectDuplicates()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var req = new CreatePayrollIncidentTypeRequest(
            Code: "RETARDO_LEVE",
            Name: "Retardo Menor a 15 Minutos",
            Category: "Absence",
            AffectsSalary: false,
            AffectsSeventhDay: false,
            AffectsAguinaldo: false,
            RequiresJustificationProof: false,
            GeneratesReturnToDepot: false,
            Description: "Tolerancia matutina de checado"
        );

        var createResult = await service.CreateIncidentTypeAsync(1, req, "TestUser");
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Code.Should().Be("RETARDO_LEVE");

        var dupResult = await service.CreateIncidentTypeAsync(1, req, "TestUser");
        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Contain("Ya existe un tipo de incidencia");
    }

    [Fact]
    public async Task UpdateIncidentType_ShouldUpdateFieldsCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var list = await service.GetIncidentTypesAsync(1);
        var first = list.Value.First();

        var updateReq = new UpdatePayrollIncidentTypeRequest(
            Name: first.Name + " (Modificado)",
            Category: first.Category,
            AffectsSalary: true,
            AffectsSeventhDay: true,
            AffectsAguinaldo: true,
            RequiresJustificationProof: true,
            GeneratesReturnToDepot: false,
            Status: "ACTIVE",
            IsActive: true,
            Description: "Actualización de prueba"
        );

        var updateResult = await service.UpdateIncidentTypeAsync(first.Id, 1, updateReq, "Admin");
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.Name.Should().Contain("(Modificado)");
        updateResult.Value.RequiresJustificationProof.Should().BeTrue();
    }

    [Fact]
    public async Task ClientOperationalIncidents_ShouldSupportListingAndCreation()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var initial = await service.GetClientIncidentTypesAsync(1);
        initial.IsSuccess.Should().BeTrue();
        initial.Value.Should().NotBeEmpty();

        var newReq = new CreateClientOperationalIncidentTypeRequest(
            Code: "DEMORA_ANDEN",
            Description: "Demora en rampa superior a 4 horas",
            ClientId: 99,
            ClientName: "Liverpool Logística",
            OperationType: "Descarga Nocturna",
            BillingImpact: true
        );

        var created = await service.CreateClientIncidentTypeAsync(1, newReq, "Admin");
        created.IsSuccess.Should().BeTrue();
        created.Value.Code.Should().Be("DEMORA_ANDEN");
        created.Value.ClientName.Should().Be("Liverpool Logística");
    }

    [Fact]
    public async Task EmailRules_ShouldSupportUpsert()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var rules = await service.GetAuthorizationEmailRulesAsync(1);
        rules.IsSuccess.Should().BeTrue();

        var upsertReq = new UpsertIncidentAuthorizationEmailRuleRequest(
            PositionOrRole: "Coordinador de Seguridad Vial",
            RecipientEmails: "seguridad.vial@vortex.com",
            AutoCcInvolvedDepartment: true,
            AdditionalCcEmails: "auditoria@vortex.com",
            ApprovalThresholdHours: 8,
            RequiresDirectorApproval: true
        );

        var res = await service.UpdateAuthorizationEmailRuleAsync(1, upsertReq, "Admin");
        res.IsSuccess.Should().BeTrue();
        res.Value.PositionOrRole.Should().Be("Coordinador de Seguridad Vial");
        res.Value.ApprovalThresholdHours.Should().Be(8);
    }

    [Fact]
    public async Task AguinaldoImpactConfigs_ShouldSupportUpsert()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var configs = await service.GetAguinaldoImpactConfigsAsync(1);
        configs.IsSuccess.Should().BeTrue();

        var upsertReq = new UpsertAguinaldoIncidentImpactConfigRequest(
            IncidentTypeId: 999,
            IncidentTypeCode: "INCAP_MAT",
            IncidentTypeName: "Incapacidad por Maternidad",
            DeductsFromAguinaldoDays: false,
            DeductsFromPtuDays: false,
            MaxForgivableAbsencesPerYear: 0
        );

        var res = await service.UpdateAguinaldoImpactConfigAsync(1, upsertReq, "Admin");
        res.IsSuccess.Should().BeTrue();
        res.Value.DeductsFromAguinaldoDays.Should().BeFalse();
        res.Value.IncidentTypeCode.Should().Be("INCAP_MAT");
    }

    [Fact]
    public async Task ScheduledBonusDeduction_ShouldCreateAndQuery()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var req = new CreateIndividualScheduledBonusDeductionRequest(
            EmployeeId: 505,
            EmployeeCode: "EMP-0505",
            EmployeeFullName: "Francisco Javier Torres",
            ConceptId: 301,
            ConceptName: "Descuento por Daño Menor en Cabina",
            ConceptType: "ToolDeduction",
            TotalOriginalAmount: 6000.0m,
            InstallmentAmount: 1000.0m,
            InstallmentsTotal: 6,
            Frequency: "Weekly",
            StartDate: DateTime.UtcNow,
            Comments: "Descuento acordado en acta administrativa"
        );

        var created = await service.CreateScheduledBonusDeductionAsync(1, req, "Admin");
        created.IsSuccess.Should().BeTrue();
        created.Value.CurrentBalance.Should().Be(6000.0m);
        created.Value.EmployeeCode.Should().Be("EMP-0505");

        var list = await service.GetScheduledBonusDeductionsAsync(1, employeeId: 505);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.EmployeeCode == "EMP-0505");
    }

    [Fact]
    public async Task ApplyIndividualAdjustment_ShouldReduceBalanceAndComplete_WhenPaidOff()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var list = await service.GetScheduledBonusDeductionsAsync(1);
        var scheduled = list.Value.First(x => x.CurrentBalance > 0);

        var initialBalance = scheduled.CurrentBalance;

        var adjReq = new ApplyIndividualAdjustmentRequest(
            ScheduledBonusDeductionId: scheduled.Id,
            AdjustmentType: "Credit",
            AdjustmentAmount: initialBalance,
            PayrollPeriodId: 105,
            PeriodCode: "SEM-2026-42",
            Reason: "Liquidación total en efectivo por anticipado",
            AuthorizedBy: "Tesoreria",
            HmacToken: null
        );

        var res = await service.ApplyIndividualAdjustmentAsync(1, adjReq);
        res.IsSuccess.Should().BeTrue();
        res.Value.NewBalance.Should().Be(0m);

        var updatedScheduled = await service.GetScheduledBonusDeductionByIdAsync(scheduled.Id, 1);
        updatedScheduled.Value.CurrentBalance.Should().Be(0m);
        updatedScheduled.Value.Status.Should().Be("Completed");
    }

    [Fact]
    public async Task ApplyIndividualAdjustment_InRlo_ShouldRequireHmacToken_WhenExceedingThreshold()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var list = await service.GetScheduledBonusDeductionsAsync(2);
        var scheduled = list.Value.First(x => x.CurrentBalance >= 6000m);

        var adjReqWithoutToken = new ApplyIndividualAdjustmentRequest(
            ScheduledBonusDeductionId: scheduled.Id,
            AdjustmentType: "Credit",
            AdjustmentAmount: 5500.0m,
            PayrollPeriodId: 105,
            PeriodCode: "SEM-2026-42",
            Reason: "Abono masivo sin token",
            AuthorizedBy: "Auditor",
            HmacToken: null
        );

        var failResult = await service.ApplyIndividualAdjustmentAsync(2, adjReqWithoutToken);
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("token de autorización gerencial");

        var adjReqWithToken = new ApplyIndividualAdjustmentRequest(
            ScheduledBonusDeductionId: scheduled.Id,
            AdjustmentType: "Credit",
            AdjustmentAmount: 5500.0m,
            PayrollPeriodId: 105,
            PeriodCode: "SEM-2026-42",
            Reason: "Abono masivo con token Control Interno",
            AuthorizedBy: "Auditor",
            HmacToken: "a1b2c3d4e5f67890abcdef1234567890abcdef1234567890abcdef1234567890"
        );

        var successResult = await service.ApplyIndividualAdjustmentAsync(2, adjReqWithToken);
        successResult.IsSuccess.Should().BeTrue();
    }
}
