using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0148ParityTests
{
    private const int TenantAlpha = 1;
    private const int TenantBeta = 2;

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task ComputerAssignmentLegacy_ValidatesAndSaves_Assignment()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new ItAssetsService(db, tenantMock.Object, NullLogger<ItAssetsService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: invalid worker and not third party
        var invalidReq = new SaveComputerAssignmentLegacyRequest(
            TenantAlpha, null, 0, "", 10, DateTime.UtcNow, null, "Observaciones", false, null);
        var res1 = await service.SaveComputerAssignmentLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Validation: invalid computer asset
        var invalidAssetReq = new SaveComputerAssignmentLegacyRequest(
            TenantAlpha, null, 100, "Juan Perez", 0, DateTime.UtcNow, null, "Observaciones", false, null);
        var res2 = await service.SaveComputerAssignmentLegacyAsync(invalidAssetReq, ct);
        res2.IsSuccess.Should().BeFalse();

        // 3. Valid Save (abcEquipoComputoAsignacion.aspx)
        var validReq = new SaveComputerAssignmentLegacyRequest(
            TenantAlpha, null, 100, "Juan Perez", 10, DateTime.UtcNow, null, "Equipo asignado para oficina", false, null);
        var saveRes = await service.SaveComputerAssignmentLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.WorkerName.Should().Be("Juan Perez");
        saveRes.Value.Status.Should().Be("ACTIVA");

        // 4. Update with return date
        var updateReq = new SaveComputerAssignmentLegacyRequest(
            TenantAlpha, saveRes.Value.Id, 100, "Juan Perez", 10, DateTime.UtcNow, DateTime.UtcNow.AddDays(30),
            "Equipo devuelto por finiquito", false, null, "DEVUELTA");
        var updateRes = await service.SaveComputerAssignmentLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Status.Should().Be("DEVUELTA");

        // 5. Query and Tenancy Isolation
        var listAlpha = await service.GetComputerAssignmentsLegacyAsync(TenantAlpha, ct);
        listAlpha.Value.Should().ContainSingle(x => x.Id == saveRes.Value.Id);

        var listBeta = await service.GetComputerAssignmentsLegacyAsync(TenantBeta, ct);
        listBeta.Value.Should().BeEmpty();

        // 6. Delete
        var delRes = await service.DeleteComputerAssignmentLegacyAsync(TenantAlpha, saveRes.Value.Id, "IT_ADMIN", ct);
        delRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task TraineeSchoolPayrollConceptLegacy_ValidatesAndSaves_Concepts()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new PayrollCompensationService(db, tenantMock.Object, NullLogger<PayrollCompensationService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: empty concept name
        var invalidReq = new SaveTraineeSchoolPayrollConceptLegacyRequest(
            TenantAlpha, null, "", true, false, false, false, false, true, false, false,
            false, false, false, true, 16m, 0m, false, true, true, true, false,
            "001", true, true, 501, "501-01-001", "Sueldos Escuelita", "CONC-01", null, null);
        var res1 = await service.SaveTraineeSchoolPayrollConceptLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Valid Save (abcEscuelitaConceptos.aspx)
        var validReq = new SaveTraineeSchoolPayrollConceptLegacyRequest(
            TenantAlpha, null, "Bono de Aprendizaje Operador", true, false, false, false, false, true, false, false,
            false, false, false, true, 16m, 0m, false, true, true, true, false,
            "001", true, true, 501, "501-01-001", "Sueldos Escuelita", "CONC-01", null, null);
        var saveRes = await service.SaveTraineeSchoolPayrollConceptLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.ConceptName.Should().Be("Bono de Aprendizaje Operador");
        saveRes.Value.IsPerception.Should().BeTrue();

        // 3. Update
        var updateReq = new SaveTraineeSchoolPayrollConceptLegacyRequest(
            TenantAlpha, saveRes.Value.Id, "Bono de Aprendizaje Operador Rev", true, false, false, false, false, true, false, false,
            false, false, false, true, 16m, 0m, false, true, true, true, false,
            "001", true, true, 501, "501-01-001", "Sueldos Escuelita", "CONC-01-REV", null, null);
        var updateRes = await service.SaveTraineeSchoolPayrollConceptLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Code.Should().Be("CONC-01-REV");

        // 4. Tenancy isolation
        var listAlpha = await service.GetTraineeSchoolPayrollConceptsLegacyAsync(TenantAlpha, ct);
        listAlpha.Value.Should().ContainSingle(x => x.Id == saveRes.Value.Id);

        var listBeta = await service.GetTraineeSchoolPayrollConceptsLegacyAsync(TenantBeta, ct);
        listBeta.Value.Should().BeEmpty();

        // 5. Delete
        var delRes = await service.DeleteTraineeSchoolPayrollConceptLegacyAsync(TenantAlpha, saveRes.Value.Id, "PAYROLL_ADMIN", ct);
        delRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task DieselDispensingStationLegacy_ValidatesAndSaves_Stations()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new FuelAndDieselService(db, tenantMock.Object, NullLogger<FuelAndDieselService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: empty station name
        var invalidReq = new SaveDieselDispensingStationLegacyRequest(
            TenantAlpha, null, "", 10, "Combustibles del Norte", 2, "Almacén Central Diesel");
        var res1 = await service.SaveDieselDispensingStationLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Valid Save (abcEstacionesCargasDiesel.aspx)
        var validReq = new SaveDieselDispensingStationLegacyRequest(
            TenantAlpha, null, "Estación Patio Laredo Km 14", 10, "Combustibles del Norte SA", 2, "Almacén Central Diesel");
        var saveRes = await service.SaveDieselDispensingStationLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.StationName.Should().Be("Estación Patio Laredo Km 14");
        saveRes.Value.SupplierId.Should().Be(10);

        // 3. Update
        var updateReq = new SaveDieselDispensingStationLegacyRequest(
            TenantAlpha, saveRes.Value.Id, "Estación Patio Laredo Km 14 (Urea + Diesel)", 10, "Combustibles del Norte SA", 2, "Almacén Central Diesel");
        var updateRes = await service.SaveDieselDispensingStationLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.StationName.Should().Be("Estación Patio Laredo Km 14 (Urea + Diesel)");

        // 4. Tenancy isolation
        var listAlpha = await service.GetDieselDispensingStationsLegacyAsync(TenantAlpha, ct);
        listAlpha.Value.Should().ContainSingle(x => x.Id == saveRes.Value.Id);

        var listBeta = await service.GetDieselDispensingStationsLegacyAsync(TenantBeta, ct);
        listBeta.Value.Should().BeEmpty();

        // 5. Delete
        var delRes = await service.DeleteDieselDispensingStationLegacyAsync(TenantAlpha, saveRes.Value.Id, "FUEL_MGR", ct);
        delRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task IncomeStatementMajorCategoryLegacy_ValidatesAndSaves_Categories()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new ElectronicAccountingService(db, tenantMock.Object);
        var ct = CancellationToken.None;

        // 1. Validation: missing name or type
        var invalidReq = new SaveIncomeStatementMajorCategoryLegacyRequest(TenantAlpha, null, "", "");
        var res1 = await service.SaveIncomeStatementMajorCategoryLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();
        res1.Error.Should().Be("Es necesario guardar el Tipo y Nombre");

        // 2. Valid Save (abcEstadoDeResultadosMayor.aspx)
        var validReq = new SaveIncomeStatementMajorCategoryLegacyRequest(TenantAlpha, null, "INGRESOS POR FLETES NACIONALES", "INGRESO");
        var saveRes = await service.SaveIncomeStatementMajorCategoryLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.CategoryName.Should().Be("INGRESOS POR FLETES NACIONALES");
        saveRes.Value.CategoryType.Should().Be("INGRESO");

        // 3. Update
        var updateReq = new SaveIncomeStatementMajorCategoryLegacyRequest(TenantAlpha, saveRes.Value.Id, "INGRESOS POR FLETES NACIONALES Y CRUCES", "INGRESO");
        var updateRes = await service.SaveIncomeStatementMajorCategoryLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.CategoryName.Should().Be("INGRESOS POR FLETES NACIONALES Y CRUCES");

        // 4. Tenancy isolation
        var listAlpha = await service.GetIncomeStatementMajorCategoriesLegacyAsync(TenantAlpha, ct);
        listAlpha.Value.Should().ContainSingle(x => x.Id == saveRes.Value.Id);

        var listBeta = await service.GetIncomeStatementMajorCategoriesLegacyAsync(TenantBeta, ct);
        listBeta.Value.Should().BeEmpty();

        // 5. Delete
        var delRes = await service.DeleteIncomeStatementMajorCategoryLegacyAsync(TenantAlpha, saveRes.Value.Id, "ACCT_MGR", ct);
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Contain("Fue Eliminado!.");
    }

    [Fact]
    public async Task IncomeStatementLayoutConfigurationLegacy_ValidatesAndSaves_Configurations()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new ElectronicAccountingService(db, tenantMock.Object);
        var ct = CancellationToken.None;

        // 1. Validation: empty name
        var invalidReq = new SaveIncomeStatementLayoutConfigurationLegacyRequest(TenantAlpha, null, "", "Cifras expresadas en Pesos Mexicanos", true);
        var res1 = await service.SaveIncomeStatementLayoutConfigurationLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Valid Save (abcEstadoResultados.aspx)
        var validReq = new SaveIncomeStatementLayoutConfigurationLegacyRequest(
            TenantAlpha, null, "Estado de Resultados Fiscal Consolidado", "Cifras expresadas en Pesos Mexicanos (MXN)", true);
        var saveRes = await service.SaveIncomeStatementLayoutConfigurationLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.ConfigurationName.Should().Be("Estado de Resultados Fiscal Consolidado");
        saveRes.Value.CompareAgainstBudget.Should().BeTrue();

        // 3. Update
        var updateReq = new SaveIncomeStatementLayoutConfigurationLegacyRequest(
            TenantAlpha, saveRes.Value.Id, "Estado de Resultados Fiscal Consolidado v2", "Cifras auditadas en MXN", false);
        var updateRes = await service.SaveIncomeStatementLayoutConfigurationLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.CompareAgainstBudget.Should().BeFalse();

        // 4. Tenancy isolation
        var listAlpha = await service.GetIncomeStatementLayoutConfigurationsLegacyAsync(TenantAlpha, ct);
        listAlpha.Value.Should().ContainSingle(x => x.Id == saveRes.Value.Id);

        var listBeta = await service.GetIncomeStatementLayoutConfigurationsLegacyAsync(TenantBeta, ct);
        listBeta.Value.Should().BeEmpty();

        // 5. Delete
        var delRes = await service.DeleteIncomeStatementLayoutConfigurationLegacyAsync(TenantAlpha, saveRes.Value.Id, "ACCT_MGR", ct);
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se elimino la configuracion.");
    }
}
