using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class WorkshopExternalServicesWorkOrderTests : WorkshopExternalServicesTestBase
{
    [Fact]
    public async Task CreateExternalWorkOrder_UnderThresholdCompany1_ShouldAutoApproveAndSignSha256()
    {
        _tenantContext.CurrentCompanyId = 1;
        var dto = new CreateExternalRepairWorkOrderDto(
            UnitTractorId: 101,
            TractorEconomicNumber: "TRK-101",
            TractorPlate: "55-AA-1B",
            CurrentOdometerKm: 120500,
            VendorId: 50,
            VendorName: "Taller Mecánico Diesel del Norte S.A.",
            VendorRfc: "TMD010203ABC",
            VendorContactPhone: "555-123-4567",
            DriverEmployeeId: 10,
            DriverFullName: "Juan Pérez Conductor",
            ServiceCategory: "SISTEMA_FRENOS",
            FailureDescription: "Fuga de aire en manguera principal de frenos delanteros",
            FailureLocationHighway: "Carretera México-Querétaro Km 45",
            AuthorizedBudgetMxn: 8500m,
            AuthorizedByUsername: "TEST_WORKSHOP_ADMIN");

        var result = await _service.CreateExternalWorkOrderAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be("AUTORIZADA");
        result.Value.SelloDigitalSha256.Should().NotBeNullOrWhiteSpace();
        result.Value.AuthorizedBudgetMxn.Should().Be(8500m);
    }

    [Fact]
    public async Task CreateExternalWorkOrder_AboveThresholdCompany1_ShouldRequireManualAuthorization()
    {
        _tenantContext.CurrentCompanyId = 1;
        var dto = new CreateExternalRepairWorkOrderDto(
            UnitTractorId: 102,
            TractorEconomicNumber: "TRK-102",
            TractorPlate: "55-BB-2C",
            CurrentOdometerKm: 250000,
            VendorId: 51,
            VendorName: "Rectificaciones y Motores del Bajío",
            VendorRfc: "RMB990101XYZ",
            VendorContactPhone: "442-987-6543",
            DriverEmployeeId: 12,
            DriverFullName: "Carlos Gómez Operador",
            ServiceCategory: "OVERHAUL_MOTOR",
            FailureDescription: "Pérdida súbita de potencia y humo denso en escape",
            FailureLocationHighway: "Libramiento Noreste Km 12",
            AuthorizedBudgetMxn: 35000m,
            AuthorizedByUsername: "TEST_WORKSHOP_ADMIN");

        var result = await _service.CreateExternalWorkOrderAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("GENERADA");
    }

    [Fact]
    public async Task CreateExternalWorkOrder_Company2CtpatStrictThreshold_ShouldRequireApprovalOver5000()
    {
        _tenantContext.CurrentCompanyId = 2;
        var dto = new CreateExternalRepairWorkOrderDto(
            UnitTractorId: 201,
            TractorEconomicNumber: "TRK-C201",
            TractorPlate: "99-CT-PAT",
            CurrentOdometerKm: 85000,
            VendorId: 80,
            VendorName: "Taller Certificado Frontera Norte",
            VendorRfc: "TCF121212890",
            VendorContactPhone: "867-555-0011",
            DriverEmployeeId: 25,
            DriverFullName: "Roberto Martínez Seguridad",
            ServiceCategory: "SUSPENSION_DIRECCION",
            FailureDescription: "Rótula desgastada y buje fracturado en eje directriz",
            FailureLocationHighway: "Puente Internacional Colombia Km 5",
            AuthorizedBudgetMxn: 9500m,
            AuthorizedByUsername: "TEST_WORKSHOP_ADMIN");

        var result = await _service.CreateExternalWorkOrderAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("GENERADA");
    }

    [Fact]
    public async Task AuthorizeExternalWorkOrder_ShouldTransitionToAuthorizedWithSello()
    {
        _tenantContext.CurrentCompanyId = 1;
        var createDto = new CreateExternalRepairWorkOrderDto(
            UnitTractorId: 103,
            TractorEconomicNumber: "TRK-103",
            TractorPlate: "55-CC-3D",
            CurrentOdometerKm: 180000,
            VendorId: 55,
            VendorName: "Transmisiones y Diferenciales SA",
            VendorRfc: "TDS050607JJ1",
            VendorContactPhone: "555-888-9999",
            DriverEmployeeId: 14,
            DriverFullName: "Pedro Hernández",
            ServiceCategory: "TRANSMISION",
            FailureDescription: "Falla en embrague y selector de marchas trabado",
            FailureLocationHighway: "Autopista Saltillo-Monterrey Km 60",
            AuthorizedBudgetMxn: 45000m,
            AuthorizedByUsername: "TEST_WORKSHOP_ADMIN");

        var created = await _service.CreateExternalWorkOrderAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var authDto = new AuthorizeExternalWorkOrderDto(
            WorkOrderId: created.Value.Id,
            ApprovedBudgetMxn: 42000m,
            AuthorizedByUsername: "GERENTE_MTTO",
            Comments: "Aprobado con descuento negociado de 3,000 pesos");

        var result = await _service.AuthorizeExternalWorkOrderAsync(authDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("EN_TALLER_EXTERNO");
        result.Value.AuthorizedBudgetMxn.Should().Be(42000m);
        result.Value.AuthorizedByUsername.Should().Be("GERENTE_MTTO");
        result.Value.SelloDigitalSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task CompleteExternalWorkOrder_ShouldTransitionToCompleted()
    {
        _tenantContext.CurrentCompanyId = 1;
        var createDto = new CreateExternalRepairWorkOrderDto(
            UnitTractorId: 104,
            TractorEconomicNumber: "TRK-104",
            TractorPlate: "55-DD-4E",
            CurrentOdometerKm: 95000,
            VendorId: 56,
            VendorName: "Servicio Eléctrico Pesado",
            VendorRfc: "SEP090807AA2",
            VendorContactPhone: "555-333-2211",
            DriverEmployeeId: 15,
            DriverFullName: "Luis Morales",
            ServiceCategory: "ELECTRICO_ALTERNADOR",
            FailureDescription: "Alternador en corto circuito y baterías descargadas",
            FailureLocationHighway: "Carretera Federal 57 Km 110",
            AuthorizedBudgetMxn: 12000m,
            AuthorizedByUsername: "TEST_WORKSHOP_ADMIN");

        var created = await _service.CreateExternalWorkOrderAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var completeDto = new CompleteExternalWorkOrderDto(
            WorkOrderId: created.Value.Id,
            ActualCostMxn: 11500m,
            InvoiceUuid: "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            ReceivedByUsername: "PATIO_CONTROL_01",
            CompletionSummary: "Cambio de alternador 160A y carga de baterías verificado con éxito");

        var result = await _service.CompleteExternalWorkOrderAsync(completeDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("CONCILIADA_CXP");
        result.Value.ActualCostMxn.Should().Be(11500m);
        result.Value.InvoiceUuid.Should().Be("A1B2C3D4-E5F6-7890-ABCD-EF1234567890");
    }
}
