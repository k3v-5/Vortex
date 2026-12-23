using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class MobileTelephonyWorkflowAndReportTests : MobileTelephonyTestBase
{
    [Fact]
    public async Task CreateAssignmentAsync_WhenDeviceAvailable_ShouldAssignAndMarkStatus()
    {
        var devResult = await _service.CreateDeviceAsync(new CreateMobileTelephonyDeviceDto(
            "Samsung", "Galaxy A15", "358111111111111", "SN-A15", "64GB", true, "Helio G99", "13 MP", "50 MP",
            4000m, DateTime.UtcNow, "Telcel", "SMARTPHONE", "Android 14", 95, "", false, null));

        var chipResult = await _service.CreateChipAsync(new CreateMobileTelephonySimChipDto(
            null, "8952020888888888888", "8199998888", "710", "Telcel", 15, "TEL-01", "", DateTime.UtcNow,
            null, null, null, "internet.itelcel.com", false, null));

        var assignDto = new CreateMobileTelephonyAssignmentDto(
            EmployeeId: 10,
            EmployeeFullName: "Roberto Martínez",
            SimChipId: chipResult.Value.Id,
            DeviceId: devResult.Value.Id,
            AssignedToThirdParty: false,
            ThirdPartySpecification: null,
            UtilityVehicleId: null,
            UtilityVehicleEconomicNumber: "TR-102",
            DigitalBailmentToken: "TOKEN-RESGUARDO-102",
            DriverSignatureUrl: "/signatures/rm.png",
            Notes: "Asignación completa"
        );

        var result = await _service.CreateAssignmentAsync(assignDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.AssignmentFolio.Should().StartWith("TEL-");
        result.Value.Status.Should().Be("ACTIVO");

        var devInDb = await _dbContext.MobileTelephonyDevices.FindAsync(devResult.Value.Id);
        devInDb!.Status.Should().Be("ASIGNADO");

        var chipInDb = await _dbContext.MobileTelephonySimChips.FindAsync(chipResult.Value.Id);
        chipInDb!.Status.Should().Be("ASIGNADO");
    }

    [Fact]
    public async Task ProcessReturnAsync_ShouldReleaseDeviceAndChip()
    {
        var devResult = await _service.CreateDeviceAsync(new CreateMobileTelephonyDeviceDto(
            "Motorola", "G54", "358222222222222", "SN-G54", "128GB", true, "Dimensity 7020", "16 MP", "50 MP",
            4500m, DateTime.UtcNow, "Telcel", "SMARTPHONE", "Android 14", 90, "", false, null));

        var chipResult = await _service.CreateChipAsync(new CreateMobileTelephonySimChipDto(
            null, "8952020777777777777", "8177776666", "720", "Telcel", 15, "TEL-01", "", DateTime.UtcNow,
            null, null, null, "internet.itelcel.com", false, null));

        var assignResult = await _service.CreateAssignmentAsync(new CreateMobileTelephonyAssignmentDto(
            EmployeeId: 11,
            EmployeeFullName: "Carlos Gómez",
            SimChipId: chipResult.Value.Id,
            DeviceId: devResult.Value.Id,
            AssignedToThirdParty: false,
            ThirdPartySpecification: null,
            UtilityVehicleId: null,
            UtilityVehicleEconomicNumber: "TR-105",
            DigitalBailmentToken: "TOKEN-CG-105",
            DriverSignatureUrl: null,
            Notes: null
        ));

        var returnResult = await _service.ProcessReturnAsync(assignResult.Value.Id, new ProcessAssignmentReturnDto(
            ReturnCondition: "EXCELENTE",
            Notes: "Devolución por finiquito laboral"
        ));

        returnResult.IsSuccess.Should().BeTrue();
        returnResult.Value.Status.Should().Be("DEVUELTO");
        returnResult.Value.ReturnCondition.Should().Be("EXCELENTE");

        var devInDb = await _dbContext.MobileTelephonyDevices.FindAsync(devResult.Value.Id);
        devInDb!.Status.Should().Be("DISPONIBLE");

        var chipInDb = await _dbContext.MobileTelephonySimChips.FindAsync(chipResult.Value.Id);
        chipInDb!.Status.Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task ReportLossOrDamageAsync_ShouldApplyPolicyDeductionAndSuspendChip()
    {
        var devResult = await _service.CreateDeviceAsync(new CreateMobileTelephonyDeviceDto(
            "Xiaomi", "Redmi Note 13", "358333333333333", "SN-RN13", "128GB", true, "Snapdragon 685", "16 MP", "108 MP",
            5000m, DateTime.UtcNow, "Telcel", "SMARTPHONE", "Android 14", 95, "", false, null));

        var chipResult = await _service.CreateChipAsync(new CreateMobileTelephonySimChipDto(
            null, "8952020666666666666", "8166665555", "730", "Telcel", 15, "TEL-01", "", DateTime.UtcNow,
            null, null, null, "internet.itelcel.com", false, null));

        var assignResult = await _service.CreateAssignmentAsync(new CreateMobileTelephonyAssignmentDto(
            EmployeeId: 12,
            EmployeeFullName: "Mario Mendoza",
            SimChipId: chipResult.Value.Id,
            DeviceId: devResult.Value.Id,
            AssignedToThirdParty: false,
            ThirdPartySpecification: null,
            UtilityVehicleId: null,
            UtilityVehicleEconomicNumber: "TR-110",
            DigitalBailmentToken: "TOKEN-MM-110",
            DriverSignatureUrl: null,
            Notes: null
        ));

        var lossResult = await _service.ReportLossOrDamageAsync(assignResult.Value.Id, new ReportLossOrDamageDto(
            Status: "EXTRAVIADO_ROBADO",
            HasPoliceReport: false,
            IsNegligentDamage: true,
            EmployeeMonthlySalary: 12000m,
            DeductionReason: "Extravío en paradero carretero",
            Notes: "Se le cayó en tramo Querétaro"
        ));

        lossResult.IsSuccess.Should().BeTrue();
        lossResult.Value.Status.Should().Be("EXTRAVIADO_ROBADO");
        lossResult.Value.DeductionAmountPayroll.Should().Be(2500m);

        var devInDb = await _dbContext.MobileTelephonyDevices.FindAsync(devResult.Value.Id);
        devInDb!.Status.Should().Be("EXTRAVIO_ROBO");

        var chipInDb = await _dbContext.MobileTelephonySimChips.FindAsync(chipResult.Value.Id);
        chipInDb!.Status.Should().Be("SUSPENDIDO_TEMPORAL");
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldAggregateMetrics()
    {
        var summary = await _service.GetDashboardSummaryAsync();
        summary.IsSuccess.Should().BeTrue();
        summary.Value.Should().NotBeNull();
        summary.Value.TotalDevices.Should().BeGreaterThanOrEqualTo(0);
        summary.Value.TotalChips.Should().BeGreaterThanOrEqualTo(0);
    }
}
