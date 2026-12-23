using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0112ParityTests
{
    private (VortexDbContext context, Mock<ITenantContext> tenantMock, AdvancedBillingService billingService)
        CreateBillingService(string dbName, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("auditor.facturacion@vortextransportes.mx");

        var context = new VortexDbContext(options, tenantMock.Object);

        var services = new ServiceCollection();
        services.AddTransient<DefaultAdvancedBillingPolicy>();
        services.AddTransient<StrictProfileAdvancedBillingPolicy>();
        var sp = services.BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp);

        var billingService = new AdvancedBillingService(context, tenantMock.Object, policyProvider);
        return (context, tenantMock, billingService);
    }

    private (VortexDbContext context, SavingsAndLoansService savingsService)
        CreateSavingsService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultSavingsAndLoansPolicy>();
        services.AddTransient<StrictProfileSavingsAndLoansPolicy>();
        var sp = services.BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp);

        var savingsService = new SavingsAndLoansService(
            context,
            policyProvider,
            NullLogger<SavingsAndLoansService>.Instance);

        return (context, savingsService);
    }

    private (VortexDbContext context, ImssFiscalConfrontaService layoutService)
        CreateLayoutService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultImssFiscalAuditPolicy>();
        services.AddTransient<StrictProfileImssFiscalAuditPolicy>();
        var sp = services.BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp);

        var layoutService = new ImssFiscalConfrontaService(context, policyProvider);
        return (context, layoutService);
    }

    [Fact]
    public async Task BillingConceptGroup_EmptyName_FailsWithParityMessage()
    {
        var (context, _, service) = CreateBillingService(nameof(BillingConceptGroup_EmptyName_FailsWithParityMessage));

        var req = new CreateConceptGroupRequest(
            GroupCode: "GRP-01",
            Name: "",
            DefaultSatProductCode: "78101802",
            DefaultSatUnitCode: "E48",
            AppliesVatRetention4Pct: true,
            AppliesIsrRetention: false);

        var result = await service.CreateConceptGroupAsync(req);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Debes escribir un nombre para poder guardar");
    }

    [Fact]
    public async Task BillingConceptGroup_DuplicateCodeOrName_Fails()
    {
        var (context, _, service) = CreateBillingService(nameof(BillingConceptGroup_DuplicateCodeOrName_Fails));

        var req = new CreateConceptGroupRequest("GRP-FLETE", "Servicio Flete Local", "78101802", "E48", true, false);
        var res1 = await service.CreateConceptGroupAsync(req);
        res1.IsSuccess.Should().BeTrue();

        var res2 = await service.CreateConceptGroupAsync(req);
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("Ya existe una agrupación de conceptos de facturación con el mismo código o nombre");
    }

    [Fact]
    public async Task BillingConceptGroup_Crud_AppliesSoftDeleteAndParity()
    {
        var (context, _, service) = CreateBillingService(nameof(BillingConceptGroup_Crud_AppliesSoftDeleteAndParity));

        var createReq = new CreateConceptGroupRequest("GRP-PEAJES", "Reembolso Casetas", "78101802", "E48", false, false);
        var created = await service.CreateConceptGroupAsync(createReq);
        created.IsSuccess.Should().BeTrue();

        var fetched = await service.GetConceptGroupByIdAsync(created.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Name.Should().Be("Reembolso Casetas");

        var updateReq = new UpdateConceptGroupRequest("GRP-PEAJES", "Reembolso Casetas y Peajes IAVE", "78101802", "E48", false, false, true);
        var updated = await service.UpdateConceptGroupAsync(created.Value.Id, updateReq);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Name.Should().Be("Reembolso Casetas y Peajes IAVE");

        var deleteResult = await service.DeleteConceptGroupAsync(created.Value.Id);
        deleteResult.IsSuccess.Should().BeTrue();

        var fetchedAfterDelete = await service.GetConceptGroupByIdAsync(created.Value.Id);
        fetchedAfterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task WorkerSavings_ExceedsPeriodLimit_FailsWithParityMessage()
    {
        var (context, service) = CreateSavingsService(nameof(WorkerSavings_ExceedsPeriodLimit_FailsWithParityMessage));

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CA-2026-T1",
            CycleName = "Ciclo Anual 2026",
            MaxMonthlySavingsAmount = 5000m,
            AnnualLoanInterestRatePercentage = 12m,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddYears(1),
            SettlementDateUtc = DateTime.UtcNow.AddYears(1),
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var req = new EnrollWorkerSavingsRequest(
            Id: null,
            SavingsPeriodId: cycle.Id,
            WorkerId: 101,
            WorkerNumber: "EMP-101",
            WorkerFullName: "Juan Pérez López",
            BiweeklyContributionAmount: 6000m,
            WorkerSalary: 25000m,
            BeneficiaryName: "María Pérez",
            BeneficiaryRelationship: "CONYUGE");

        var result = await service.EnrollWorkerAsync(req, 1, "test.user");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Favor de Verificar el Importe de Ahorro por evento.");
    }

    [Fact]
    public async Task WorkerSavings_AuthorizedAccount_BlocksModificationsAndDeletions()
    {
        var (context, service) = CreateSavingsService(nameof(WorkerSavings_AuthorizedAccount_BlocksModificationsAndDeletions));

        var cycle = new SavingsFundCycle
        {
            CompanyId = 1,
            CycleCode = "CA-2026-T2",
            CycleName = "Ciclo Anual 2026",
            MaxMonthlySavingsAmount = 10000m,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = DateTime.UtcNow.AddYears(1),
            SettlementDateUtc = DateTime.UtcNow.AddYears(1),
            Status = "ACTIVO"
        };
        context.SavingsFundCycles.Add(cycle);
        await context.SaveChangesAsync();

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = cycle.Id,
            EmployeeId = 201,
            AccountNumber = "EMP-201",
            EmployeeFullName = "Carlos Santana",
            ScheduledDeductionAmount = 2000m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var authRes = await service.AuthorizeWorkerAccountAsync(account.Id, 1, "rh.admin");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Status.Should().Be("AUTORIZADO");

        var updateReq = new EnrollWorkerSavingsRequest(
            Id: account.Id,
            SavingsPeriodId: cycle.Id,
            WorkerId: 201,
            WorkerNumber: "EMP-201",
            WorkerFullName: "Carlos Santana",
            BiweeklyContributionAmount: 2500m,
            WorkerSalary: 30000m,
            BeneficiaryName: null,
            BeneficiaryRelationship: null);

        var updateRes = await service.EnrollWorkerAsync(updateReq, 1, "rh.admin");
        updateRes.IsSuccess.Should().BeFalse();
        updateRes.Error.Should().Be("El registro ya se encuentra autorizado y no permite modificaciones.");
    }

    [Fact]
    public async Task WorkerSavings_Beneficiaries_Validates100PercentAndSoftDelete()
    {
        var (context, service) = CreateSavingsService(nameof(WorkerSavings_Beneficiaries_Validates100PercentAndSoftDelete));

        var account = new EmployeeSavingsAccount
        {
            CompanyId = 1,
            SavingsCycleId = 1,
            EmployeeId = 301,
            AccountNumber = "EMP-301",
            EmployeeFullName = "Roberto Gómez",
            ScheduledDeductionAmount = 1500m,
            Status = "ACTIVO"
        };
        context.EmployeeSavingsAccounts.Add(account);
        await context.SaveChangesAsync();

        var b1Req = new SaveSavingsBeneficiaryRequest(null, account.Id, "Luisa Gómez", "HIJA", 18, 60m, "5551234567");
        var b1Res = await service.SaveBeneficiaryAsync(b1Req, 1, "admin");
        b1Res.IsSuccess.Should().BeTrue();

        var b2ReqInvalid = new SaveSavingsBeneficiaryRequest(null, account.Id, "Ana Gómez", "HIJA", 16, 50m, "5557654321");
        var b2ResInvalid = await service.SaveBeneficiaryAsync(b2ReqInvalid, 1, "admin");
        b2ResInvalid.IsSuccess.Should().BeFalse();
        b2ResInvalid.Error.Should().Be("El porcentaje acumulado de beneficiarios no puede exceder el 100%.");

        var b2ReqValid = new SaveSavingsBeneficiaryRequest(null, account.Id, "Ana Gómez", "HIJA", 16, 40m, "5557654321");
        var b2ResValid = await service.SaveBeneficiaryAsync(b2ReqValid, 1, "admin");
        b2ResValid.IsSuccess.Should().BeTrue();

        var delRes = await service.DeleteBeneficiaryAsync(b2ResValid.Value.Id, account.Id, 1, "admin");
        delRes.IsSuccess.Should().BeTrue();

        var list = await service.GetBeneficiariesAsync(1, account.Id);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
        list.Value[0].FullName.Should().Be("Luisa Gómez");
    }

    [Fact]
    public async Task GenericLayoutMaster_OverwriteFlagParity_ValidatesCorrectly()
    {
        var (context, service) = CreateLayoutService(nameof(GenericLayoutMaster_OverwriteFlagParity_ValidatesCorrectly));

        var req1 = new CreateGenericLayoutMasterRequest(
            LayoutCode: "LAYOUT-COMB-01",
            Name: "Carga Masiva de Combustible Diesel",
            Category: "COMBUSTIBLE",
            TargetEntity: "FuelDispatch",
            FileFormat: "XLSX",
            Delimiter: ",",
            HasHeaderRow: true,
            Description: "Plantilla básica de importación",
            OverwriteIfExists: false);

        var res1 = await service.CreateLayoutMasterAsync(req1, 1);
        res1.IsSuccess.Should().BeTrue();

        var resDuplicate = await service.CreateLayoutMasterAsync(req1, 1);
        resDuplicate.IsSuccess.Should().BeFalse();
        resDuplicate.Error.Should().Be("El Layout ya fue registrado. Si desea reemplazarlo active la casilla de \"reemplazar layout si existe\".");

        var reqOverwrite = req1 with
        {
            Name = "Carga Masiva de Combustible Diesel V2",
            OverwriteIfExists = true
        };

        var resOverwrite = await service.CreateLayoutMasterAsync(reqOverwrite, 1);
        resOverwrite.IsSuccess.Should().BeTrue();
        resOverwrite.Value.Name.Should().Be("Carga Masiva de Combustible Diesel V2");
    }
}
