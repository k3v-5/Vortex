using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01138PayrollCostCenterAccountsTests
{
    private static (VortexDbContext db, PayrollService payrollService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01138PayrollCc_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var payrollService = new PayrollService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>()
        );

        return (db, payrollService);
    }

    [Fact]
    public async Task PayrollCostCenterDeductionsAndObligations_ShouldSaveUpdateAndFilter()
    {
        var (_, payrollService) = CreateHarness();

        // L712: Guardar cuenta asociada de deducción global + cuenta finiquito
        var dedSave = await payrollService.SavePayrollCostCenterDeductionAccountAsync(
            new SavePayrollCostCenterDeductionAccountLegacyRequest(
                0, 1, 1, "NOMINA SEMANAL OPERADORES", 10, "D-010", "PRESTAMO PERSONAL", 501, "2105-001-001", 502, "2105-001-099", "admin"));
        dedSave.IsSuccess.Should().BeTrue();
        dedSave.Value.AccountingAccountCode.Should().Be("2105-001-001");
        dedSave.Value.SeveranceAccountingAccountCode.Should().Be("2105-001-099");

        var dedList = await payrollService.GetPayrollCostCenterDeductionAccountsAsync(1, 1, "D-010");
        dedList.IsSuccess.Should().BeTrue();
        dedList.Value.Should().HaveCount(1);

        // L713: Guardar cuentas cargo y abono para obligaciones patronales
        var oblSave = await payrollService.SavePayrollCostCenterEmployerObligationAccountAsync(
            new SavePayrollCostCenterEmployerObligationAccountLegacyRequest(
                0, 1, 2, "NOMINA QUINCENAL ADMIN", 25, "OB-IMSS", "CUOTA PATRONAL IMSS", 601, "5201-003-001", 602, "2103-002-001", "admin"));
        oblSave.IsSuccess.Should().BeTrue();
        oblSave.Value.CreditAccountingAccountCode.Should().Be("2103-002-001");

        var oblList = await payrollService.GetPayrollCostCenterEmployerObligationAccountsAsync(1, 2, null, "IMSS");
        oblList.IsSuccess.Should().BeTrue();
        oblList.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task PayrollCostCenterPerceptionsAndProvisions_ShouldSaveUpdateAndToggleIncludeInVoucher()
    {
        var (_, payrollService) = CreateHarness();

        // L714: Guardar cuenta asociada de percepción global + cuenta finiquito
        var perSave = await payrollService.SavePayrollCostCenterPerceptionAccountAsync(
            new SavePayrollCostCenterPerceptionAccountLegacyRequest(
                0, 1, 1, "NOMINA SEMANAL OPERADORES", 30, "P-001", "SUELDO BASE", 701, "5101-001-001", 702, "5101-001-099", "admin"));
        perSave.IsSuccess.Should().BeTrue();
        perSave.Value.AccountingAccountCode.Should().Be("5101-001-001");

        var perList = await payrollService.GetPayrollCostCenterPerceptionAccountsAsync(1, 1, "P-001");
        perList.IsSuccess.Should().BeTrue();
        perList.Value.Should().HaveCount(1);

        // L715: Guardar cuenta de provisión con IncluirPoliza = true y luego actualizar a false
        var provCreate = await payrollService.SavePayrollCostCenterProvisionAccountAsync(
            new SavePayrollCostCenterProvisionAccountLegacyRequest(
                0, 1, 2, "NOMINA QUINCENAL ADMIN", 40, "PRV-AGU", "PROVISION AGUINALDO", 801, "5201-010-001", 802, "2108-010-001", true, "admin"));
        provCreate.IsSuccess.Should().BeTrue();
        provCreate.Value.IncludeInJournalVoucher.Should().BeTrue();

        var provUpdate = await payrollService.SavePayrollCostCenterProvisionAccountAsync(
            new SavePayrollCostCenterProvisionAccountLegacyRequest(
                provCreate.Value.Id, 1, 2, "NOMINA QUINCENAL ADMIN", 40, "PRV-AGU", "PROVISION AGUINALDO", 801, "5201-010-001", 802, "2108-010-001", false, "admin"));
        provUpdate.IsSuccess.Should().BeTrue();
        provUpdate.Value.IncludeInJournalVoucher.Should().BeFalse();

        var provList = await payrollService.GetPayrollCostCenterProvisionAccountsAsync(1, 2, "PRV-AGU");
        provList.IsSuccess.Should().BeTrue();
        provList.Value.Should().HaveCount(1);
        provList.Value[0].IncludeInJournalVoucher.Should().BeFalse();
    }
}
