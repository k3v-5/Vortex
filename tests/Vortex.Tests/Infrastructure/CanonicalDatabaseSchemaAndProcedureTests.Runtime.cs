using System.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public partial class CanonicalDatabaseSchemaAndProcedureTests
{
    [Fact]
    public void VortexDbContext_MapsCanonicalSchemasAndHandlesSoftDelete()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "CanonicalDbSchemaTest_" + Guid.NewGuid())
            .Options;

        using var context = new VortexDbContext(options);
        var model = context.Model;

        // Verify entities mapped to canonical domain schemas
        var companyEntity = model.FindEntityType(typeof(Company));
        companyEntity.Should().NotBeNull();
        companyEntity!.GetSchema().Should().Be("Master");

        var workAreaEntity = model.FindEntityType(typeof(AreaTrabajo));
        workAreaEntity.Should().NotBeNull();
        workAreaEntity!.GetSchema().Should().Be("Fleet");

        var unitEntity = model.FindEntityType(typeof(Unit));
        unitEntity.Should().NotBeNull();
        unitEntity!.GetSchema().Should().Be("Fleet");

        var employeeEntity = model.FindEntityType(typeof(Employee));
        employeeEntity.Should().NotBeNull();
        employeeEntity!.GetSchema().Should().Be("Payroll");

        var assignmentOrderEntity = model.FindEntityType(typeof(AssignmentOrder));
        assignmentOrderEntity.Should().NotBeNull();
        assignmentOrderEntity!.GetSchema().Should().Be("Fleet");

        var fuelLoadEntity = model.FindEntityType(typeof(FuelLoad));
        fuelLoadEntity.Should().NotBeNull();
        fuelLoadEntity!.GetSchema().Should().Be("Fuel");

        var tripSettlementEntity = model.FindEntityType(typeof(TripSettlement));
        tripSettlementEntity.Should().NotBeNull();
        tripSettlementEntity!.GetSchema().Should().Be("Treasury");

        // 1. Soft delete on AreaTrabajo
        var area = new AreaTrabajo(1, "Area Test", "Desc", 1, "ACTIVO", true, 1, "Admin");
        context.WorkAreas.Add(area);
        context.SaveChanges();
        area.Id.Should().Be(1);
        area.IsDeleted.Should().BeFalse();
        context.WorkAreas.Remove(area);
        context.SaveChanges();
        area.IsDeleted.Should().BeTrue();
        area.DeletedAtUtc.Should().NotBeNull();
        context.WorkAreas.ToList().Should().NotContain(a => a.Id == area.Id);
        context.WorkAreas.IgnoreQueryFilters().ToList().Should().Contain(a => a.Id == area.Id);

        // 2. Soft delete on Unit
        var unit = new Unit(100, "U-100", "VIN100", "PLK-100", "KENWORTH", 2024, "TRACTOCAMION", 1);
        context.Units.Add(unit);
        context.SaveChanges();
        unit.IsDeleted.Should().BeFalse();
        context.Units.Remove(unit);
        context.SaveChanges();
        unit.IsDeleted.Should().BeTrue();
        unit.DeletedAtUtc.Should().NotBeNull();
        context.Units.ToList().Should().NotContain(u => u.Id == unit.Id);
        context.Units.IgnoreQueryFilters().ToList().Should().Contain(u => u.Id == unit.Id);

        // 3. Soft delete on Employee
        var emp = new Employee(100, 1, "EMP-100", "Juan", null, "Perez", null, "RFC100", "CURP100", "OPERADOR", "juan.perez@vortex.mx", "8181234567", "ACTIVO");
        context.Employees.Add(emp);
        context.SaveChanges();
        emp.IsDeleted.Should().BeFalse();
        context.Employees.Remove(emp);
        context.SaveChanges();
        emp.IsDeleted.Should().BeTrue();
        emp.DeletedAtUtc.Should().NotBeNull();
        context.Employees.ToList().Should().NotContain(e => e.Id == emp.Id);
        context.Employees.IgnoreQueryFilters().ToList().Should().Contain(e => e.Id == emp.Id);

        // 4. Soft delete on AssignmentOrder
        var order = new AssignmentOrder(100, 1, "OA", "OA-100", "SENCILLO", "Origen", "Destino");
        context.AssignmentOrders.Add(order);
        context.SaveChanges();
        order.IsDeleted.Should().BeFalse();
        context.AssignmentOrders.Remove(order);
        context.SaveChanges();
        order.IsDeleted.Should().BeTrue();
        order.DeletedAtUtc.Should().NotBeNull();
        context.AssignmentOrders.ToList().Should().NotContain(o => o.Id == order.Id);
        context.AssignmentOrders.IgnoreQueryFilters().ToList().Should().Contain(o => o.Id == order.Id);

        // 5. Soft delete on Company
        var comp = new Company(100, "Empresa Test", "ET", "RFCET100", "EMP-100");
        context.Companies.Add(comp);
        context.SaveChanges();
        comp.IsDeleted.Should().BeFalse();
        context.Companies.Remove(comp);
        context.SaveChanges();
        comp.IsDeleted.Should().BeTrue();
        comp.DeletedAtUtc.Should().NotBeNull();
        context.Companies.ToList().Should().NotContain(c => c.Id == comp.Id);
        context.Companies.IgnoreQueryFilters().ToList().Should().Contain(c => c.Id == comp.Id);
    }

    [Fact]
    public async Task DataSeederService_SeedsCanonicalStructuresAndPassesAudit()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "DataSeederCanonicalTest_" + Guid.NewGuid())
            .Options;

        using var context = new VortexDbContext(options);
        var logger = NullLogger<DataSeederService>.Instance;
        var seeder = new DataSeederService(context, logger);

        await seeder.SeedAsync();

        var companies = await context.Companies.IgnoreQueryFilters().ToListAsync();
        companies.Should().NotBeEmpty();
        companies.Should().OnlyContain(c => !string.IsNullOrEmpty(c.CreatedBy) && c.CreatedAtUtc != default && !c.IsDeleted);

        var units = await context.Units.IgnoreQueryFilters().ToListAsync();
        units.Should().NotBeEmpty();
        units.Should().OnlyContain(u => !string.IsNullOrEmpty(u.CreatedBy) && u.CreatedAtUtc != default && !u.IsDeleted);

        var employees = await context.Employees.IgnoreQueryFilters().ToListAsync();
        employees.Should().NotBeEmpty();
        employees.Should().OnlyContain(e => !string.IsNullOrEmpty(e.CreatedBy) && e.CreatedAtUtc != default && !e.IsDeleted);

        var orders = await context.AssignmentOrders.IgnoreQueryFilters().ToListAsync();
        orders.Should().NotBeEmpty();
        orders.Should().OnlyContain(o => !string.IsNullOrEmpty(o.CreatedBy) && o.CreatedAtUtc != default && !o.IsDeleted);
    }

    [Fact]
    public async Task DynamicLookupService_SupportsCanonicalCompanyIdAndStatusParameters()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["idSubLinea"] = 1,
                ["nombreLinea"] = "SUB01",
                ["nombreSubLinea"] = "Transporte Pesado",
                ["CompanyId"] = 10,
                ["Status"] = "ACTIVO"
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_SubLineasNegocio_List_v1",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var lookupService = new DynamicLookupService(mockSql.Object);

        var query = new LookupQueryRequest
        {
            LookupKey = "sublineas-negocio",
            Filter = "Transporte",
            CompanyId = 10
        };

        var result = await lookupService.SearchAsync(query);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("1");
        result.Value[0].Code.Should().Be("SUB01");
        result.Value[0].Description.Should().Be("Transporte Pesado");

        // Verify executor was called with parameters including CompanyId and idEmpresa
        mockSql.Verify(x => x.QueryDynamicListAsync(
            "stp_SubLineasNegocio_List_v1",
            It.Is<object?>(p => MatchesCompanyParameters(p, 10)),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DynamicBrowserService_SupportsCanonicalCompanyIdAndStatusFilters()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 1,
                ["Codigo"] = "P-001",
                ["Articulo"] = "Filtro Aceite",
                ["CompanyId"] = 5,
                ["Status"] = "ACTIVO"
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Productos_SalidaAlmacen1_v5",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var browserService = new DynamicBrowserService(mockSql.Object);

        var query = new BrowserQueryRequest
        {
            BrowserKey = "salida-almacen",
            PageIndex = 1,
            PageSize = 10,
            CompanyId = 5,
            Filters = new Dictionary<string, string?>
            {
                ["Status"] = "ACTIVO"
            }
        };

        var result = await browserService.QueryAsync(query);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0]["Codigo"].Should().Be("P-001");

        // Verify executor received bidirectional filter aliases
        mockSql.Verify(x => x.QueryDynamicListAsync(
            "stp_Productos_SalidaAlmacen1_v5",
            It.Is<object?>(p => MatchesStatusFilters(p, "ACTIVO")),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    private static bool MatchesCompanyParameters(object? p, int expected)
    {
        if (p is Dictionary<string, object?> dict)
        {
            return dict.ContainsKey("CompanyId") && Convert.ToInt32(dict["CompanyId"]) == expected &&
                   dict.ContainsKey("idEmpresa") && Convert.ToInt32(dict["idEmpresa"]) == expected;
        }
        return false;
    }

    private static bool MatchesStatusFilters(object? p, string expected)
    {
        if (p is Dictionary<string, object?> dict)
        {
            return dict.ContainsKey("Status") && string.Equals(Convert.ToString(dict["Status"]), expected, StringComparison.OrdinalIgnoreCase) &&
                   dict.ContainsKey("Estatus") && string.Equals(Convert.ToString(dict["Estatus"]), expected, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }
}
