using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01117PayrollAndLoansTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Transportes Vortex Norte SA", "Vortex Norte", "TVN010101AAA", "TVN"),
            new Company(CompanyTwo, "Transportes Vortex Sur SA", "Vortex Sur", "TVS020202BBB", "TVS"));
        db.SaveChanges();
        return db;
    }

    private static SpecializedOperationsPayrollService CreatePayrollService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        return new SpecializedOperationsPayrollService(db, Mock.Of<ITenantPolicyProvider>(), tenantMock.Object);
    }

    private static EmployeePersonalLoanService CreateLoanService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<EmployeePersonalLoanService>.Instance);

    [Fact]
    public async Task AgregaApoyo_ShouldCountActiveOperatorsComputePerOperatorAndCancelOnlyAuthorized()
    {
        using var db = CreateDb(nameof(AgregaApoyo_ShouldCountActiveOperatorsComputePerOperatorAndCancelOnlyAuthorized));
        db.Employees.AddRange(
            new Employee(1, CompanyOne, "OP-001", "Juan", null, "Perez", null, "PEPJ800101AA1", "PEPJ800101HDF01", "OPERADOR TRACTO", "op1@vortex.local", "5500000001", "ACTIVO"),
            new Employee(2, CompanyOne, "OP-002", "Luis", null, "Gomez", null, "GOLU810202AA2", "GOLU810202HDF02", "OPERADOR SENCILLO", "op2@vortex.local", "5500000002", "ACTIVO"),
            new Employee(3, CompanyOne, "OP-003", "Mario", null, "Ruiz", null, "RUMA820303AA3", "RUMA820303HDF03", "OPERADOR FULL", "op3@vortex.local", "5500000003", "BAJA"),
            new Employee(4, CompanyOne, "AD-004", "Ana", null, "Diaz", null, "DIAN830404AA4", "DIAN830404MDF04", "CONTADOR", "ad4@vortex.local", "5500000004", "ACTIVO"),
            new Employee(5, CompanyTwo, "OP-999", "Pedro", null, "Sanz", null, "SAPE840505BB1", "SAPE840505HDF05", "OPERADOR", "op5@vortex.local", "5500000005", "ACTIVO"));
        db.EmployeeMasters.Add(new EmployeeMaster
        {
            CompanyId = CompanyOne,
            EmployeeNumber = "OP-005",
            FirstName = "Carlos",
            LastName = "Vega",
            FullName = "Carlos Vega",
            WorkerType = "OPERADOR",
            EmploymentStatus = "ACTIVE"
        });
        await db.SaveChangesAsync();

        var service = CreatePayrollService(db);

        var countRes = await service.GetActiveOperatorsCountForSupportLegacyAsync(CompanyOne);
        countRes.IsSuccess.Should().BeTrue();
        countRes.Value.Should().Be(3);

        var createRes = await service.GenerateDeathBenefitSupportLegacyAsync(new GenerateDeathBenefitSupportLegacyRequest(
            CompanyOne,
            TotalAmount: 1000m,
            OperatorsCountOverride: null,
            EffectiveDateUtc: new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc),
            OperatorId: 1,
            OperatorName: "Juan Perez",
            BeneficiaryName: "Maria Perez",
            User: "rh_user"));

        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.OperatorsCount.Should().Be(3);
        createRes.Value.AmountPerOperator.Should().Be(333.33m);
        createRes.Value.Status.Should().Be("AUTORIZADO");
        createRes.Value.CanCancel.Should().BeTrue();

        var crossTenantCancel = await service.CancelDeathBenefitSupportLegacyAsync(
            new CancelDeathBenefitSupportLegacyRequest(CompanyTwo, createRes.Value.Id, 0, "other_user"));
        crossTenantCancel.IsSuccess.Should().BeFalse();
        crossTenantCancel.ErrorCode.Should().Be("NOT_FOUND");

        var cancelRes = await service.CancelDeathBenefitSupportLegacyAsync(
            new CancelDeathBenefitSupportLegacyRequest(CompanyOne, createRes.Value.Id, 0, "rh_user"));
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value.Should().Be($"El registro <b>{createRes.Value.Id}</b> fue Cancelado!.");

        var secondCancel = await service.CancelDeathBenefitSupportLegacyAsync(
            new CancelDeathBenefitSupportLegacyRequest(CompanyOne, createRes.Value.Id, 0, "rh_user"));
        secondCancel.IsSuccess.Should().BeFalse();
        secondCancel.ErrorCode.Should().Be("CONFLICT");

        var listRes = await service.GetDeathBenefitSupportsLegacyAsync(CompanyOne);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().ContainSingle(r => r.Id == createRes.Value.Id && r.Status == "CANCELADO" && !r.CanCancel);
    }

    [Fact]
    public async Task AltaPrestamo_ShouldSimulateExactLegacyInterestAndPersistInstallments()
    {
        using var db = CreateDb(nameof(AltaPrestamo_ShouldSimulateExactLegacyInterestAndPersistInstallments));
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = CompanyOne,
            ParameterKey = "InteresPrestamo",
            ParameterName = "Interes Prestamo",
            ParameterValue = "3.0",
            DataType = "DECIMAL",
            Category = "NOMINA"
        });
        await db.SaveChangesAsync();

        var service = CreateLoanService(db);
        var requestDate = new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc);

        var simQuincenal = await service.SimulateAltaPrestamoLegacyAsync(new SimulateAltaPrestamoLegacyRequest(
            CompanyOne,
            RequestedAmount: 6000m,
            InstallmentsCount: 4,
            Frequency: "QUINCENAL",
            RequestDateUtc: requestDate,
            InterestRatePercentageOverride: null));

        simQuincenal.IsSuccess.Should().BeTrue();
        simQuincenal.Value.ConfiguredMonthlyInterestRatePct.Should().Be(3.0m);
        simQuincenal.Value.FirstInstallmentDateUtc.Date.Should().Be(new DateTime(2026, 11, 15));
        simQuincenal.Value.Installments[1].DueDateUtc.Date.Should().Be(new DateTime(2026, 11, 30));
        simQuincenal.Value.Installments[2].DueDateUtc.Date.Should().Be(new DateTime(2026, 12, 15));
        simQuincenal.Value.LastInstallmentDateUtc.Date.Should().Be(new DateTime(2026, 12, 31));
        simQuincenal.Value.TotalDays.Should().Be(51);
        decimal expectedInterest = Math.Round(6000m * ((0.03m / 30m) * 51m), 2);
        simQuincenal.Value.TotalInterestAmount.Should().Be(expectedInterest);
        simQuincenal.Value.TotalPayableWithInterest.Should().Be(6000m + expectedInterest);
        simQuincenal.Value.Installments[^1].EndingBalance.Should().BeLessThanOrEqualTo(0.05m);

        var simSemanal = await service.SimulateAltaPrestamoLegacyAsync(new SimulateAltaPrestamoLegacyRequest(
            CompanyOne,
            RequestedAmount: 2000m,
            InstallmentsCount: 2,
            Frequency: "SEMANAL",
            RequestDateUtc: new DateTime(2026, 11, 13, 0, 0, 0, DateTimeKind.Utc),
            InterestRatePercentageOverride: 0m));

        simSemanal.IsSuccess.Should().BeTrue();
        simSemanal.Value.Installments.Select(i => i.DueDateUtc.DayOfWeek).Should().AllBeEquivalentTo(DayOfWeek.Saturday);
        simSemanal.Value.FirstInstallmentDateUtc.Date.Should().Be(new DateTime(2026, 11, 14));
        simSemanal.Value.LastInstallmentDateUtc.Date.Should().Be(new DateTime(2026, 11, 21));

        var saveRes = await service.SaveAltaPrestamoLegacyAsync(new SaveAltaPrestamoLegacyRequest(
            Id: 0,
            CompanyId: CompanyOne,
            EmployeeId: 101,
            EmployeeFullName: "Juan Perez",
            EmployeeRfc: "PEPJ800101AA1",
            RequestDateUtc: requestDate,
            RequestedAmount: 6000m,
            InstallmentsCount: 4,
            Frequency: "QUINCENAL",
            InterestRatePercentageOverride: null,
            User: "nomina_admin"));

        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.PrincipalAmount.Should().Be(6000m);
        saveRes.Value.TotalInterestAmount.Should().Be(expectedInterest);
        saveRes.Value.TotalAmountPayable.Should().Be(6000m + expectedInterest);
        saveRes.Value.Status.Should().Be(PersonalLoanStatus.AutorizadoFinanzas);
        saveRes.Value.Installments.Should().HaveCount(4);
        saveRes.Value.Installments.Should().OnlyContain(i => i.Status == InstallmentStatus.Pendiente && i.Notes == "GENERADO");

        var updateRes = await service.SaveAltaPrestamoLegacyAsync(new SaveAltaPrestamoLegacyRequest(
            Id: saveRes.Value.Id,
            CompanyId: CompanyOne,
            EmployeeId: 101,
            EmployeeFullName: "Juan Perez",
            EmployeeRfc: "PEPJ800101AA1",
            RequestDateUtc: requestDate,
            RequestedAmount: 3000m,
            InstallmentsCount: 2,
            Frequency: "QUINCENAL",
            InterestRatePercentageOverride: 2.0m,
            User: "nomina_admin"));

        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Id.Should().Be(saveRes.Value.Id);
        updateRes.Value.PrincipalAmount.Should().Be(3000m);
        updateRes.Value.Installments.Should().HaveCount(2);
    }
}
