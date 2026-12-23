using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class MobileTelephonyPolicyAndDeviceTests : MobileTelephonyTestBase
{
    [Fact]
    public void DefaultPolicy_ValidateDeviceAssignment_WhenAvailable_ShouldPass()
    {
        var policy = new DefaultMobileTelephonyPolicy();
        var device = new MobileTelephonyDevice
        {
            Brand = "Samsung",
            Model = "Galaxy A34",
            Status = "DISPONIBLE",
            BatteryHealthPercentage = 90
        };
        var chip = new MobileTelephonySimChip
        {
            PhoneNumber = "8112345678",
            Status = "DISPONIBLE"
        };

        var (isAllowed, reason) = policy.ValidateDeviceAssignment(device, chip);
        isAllowed.Should().BeTrue();
        reason.Should().BeNull();
    }

    [Fact]
    public void SpecializedPolicy_ValidateDeviceAssignment_WhenNotMdmEnrolled_ShouldFail()
    {
        var policy = new StrictProfileMobileTelephonyPolicy();
        var device = new MobileTelephonyDevice
        {
            Brand = "Zebra",
            Model = "TC57",
            Status = "DISPONIBLE",
            BatteryHealthPercentage = 95,
            MdmEnrolled = false
        };
        var chip = new MobileTelephonySimChip
        {
            PhoneNumber = "8671234567",
            Status = "DISPONIBLE",
            RoamingEnabled = true
        };

        var (isAllowed, reason) = policy.ValidateDeviceAssignment(device, chip);
        isAllowed.Should().BeFalse();
        reason.Should().Contain("MDM");
    }

    [Fact]
    public void SpecializedPolicy_ValidateDeviceAssignment_WhenNotRoaming_ShouldFail()
    {
        var policy = new StrictProfileMobileTelephonyPolicy();
        var device = new MobileTelephonyDevice
        {
            Brand = "Zebra",
            Model = "TC57",
            Status = "DISPONIBLE",
            BatteryHealthPercentage = 95,
            MdmEnrolled = true
        };
        var chip = new MobileTelephonySimChip
        {
            PhoneNumber = "8671234567",
            Status = "DISPONIBLE",
            RoamingEnabled = false
        };

        var (isAllowed, reason) = policy.ValidateDeviceAssignment(device, chip);
        isAllowed.Should().BeFalse();
        reason.Should().Contain("Roaming");
    }

    [Fact]
    public void CalculateLossDamageDeduction_DefaultPolicy_WithoutPoliceReport_ShouldDeduct50PercentCappedAtSalary()
    {
        var policy = new DefaultMobileTelephonyPolicy();
        decimal commercialValue = 8000m;
        decimal monthlySalary = 3000m;

        var deduction = policy.CalculateLossDamageDeduction(commercialValue, hasPoliceReport: false, isNegligentDamage: true, monthlySalary);
        deduction.Should().Be(3000m);
    }

    [Fact]
    public void CalculateLossDamageDeduction_SpecializedPolicy_WithPoliceReport_ShouldBeZero()
    {
        var policy = new StrictProfileMobileTelephonyPolicy();
        decimal commercialValue = 18500m;
        decimal monthlySalary = 20000m;

        var deduction = policy.CalculateLossDamageDeduction(commercialValue, hasPoliceReport: true, isNegligentDamage: true, monthlySalary);
        deduction.Should().Be(0m);
    }

    [Fact]
    public async Task CreateDeviceValidator_WhenValid_ShouldPass()
    {
        var validator = new CreateMobileTelephonyDeviceDtoValidator();
        var dto = new CreateMobileTelephonyDeviceDto(
            Brand: "Samsung",
            Model: "Galaxy A34",
            Imei: "358912345678901",
            SerialNumber: "R58M90A1BC",
            InternalStorage: "128GB",
            HasSdSlot: true,
            Processor: "MediaTek 1080",
            FrontCamera: "13 MP",
            RearCamera: "48 MP",
            CommercialValue: 5499m,
            PurchaseDateUtc: DateTime.UtcNow,
            Supplier: "Telcel",
            DeviceType: "SMARTPHONE",
            OperatingSystem: "Android 14",
            BatteryHealthPercentage: 100,
            MacAddressWifi: "AA:BB:CC:DD:EE:FF",
            MdmEnrolled: false,
            Notes: null
        );

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task CreateDeviceValidator_WhenInvalidImei_ShouldFail()
    {
        var validator = new CreateMobileTelephonyDeviceDtoValidator();
        var dto = new CreateMobileTelephonyDeviceDto(
            Brand: "Samsung",
            Model: "Galaxy A34",
            Imei: "12345",
            SerialNumber: "R58M90A1BC",
            InternalStorage: "128GB",
            HasSdSlot: true,
            Processor: "MediaTek 1080",
            FrontCamera: "13 MP",
            RearCamera: "48 MP",
            CommercialValue: 5499m,
            PurchaseDateUtc: DateTime.UtcNow,
            Supplier: "Telcel",
            DeviceType: "SMARTPHONE",
            OperatingSystem: "Android 14",
            BatteryHealthPercentage: 100,
            MacAddressWifi: "AA:BB:CC:DD:EE:FF",
            MdmEnrolled: false,
            Notes: null
        );

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Imei");
    }

    [Fact]
    public async Task CreateSimChipValidator_WhenValid_ShouldPass()
    {
        var validator = new CreateMobileTelephonySimChipDtoValidator();
        var dto = new CreateMobileTelephonySimChipDto(
            DataPlanId: 1,
            SimCardIccid: "8952020123456789012",
            PhoneNumber: "8112345678",
            NetworkShortNumber: "701",
            CarrierCompany: "Telcel",
            BillingCutoffDay: 15,
            CorporateAccountNumber: "TELCEL-001",
            ParentAccountNumber: "TELCEL-001",
            PurchaseDateUtc: DateTime.UtcNow,
            ContractAddendumDateUtc: null,
            CorporateAccountId: null,
            ParentAccountId: null,
            ApnConfiguration: "internet.itelcel.com",
            RoamingEnabled: false,
            Notes: null
        );

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task CreateDeviceAsync_ShouldPersistAndReturnDto()
    {
        var dto = new CreateMobileTelephonyDeviceDto(
            Brand: "Motorola",
            Model: "Defy Rugged",
            Imei: "357890123456789",
            SerialNumber: "MOT-DEF-001",
            InternalStorage: "64GB",
            HasSdSlot: true,
            Processor: "Snapdragon 680",
            FrontCamera: "8 MP",
            RearCamera: "50 MP",
            CommercialValue: 6500m,
            PurchaseDateUtc: DateTime.UtcNow,
            Supplier: "Tech Móvil",
            DeviceType: "RUGGED_TERMINAL",
            OperatingSystem: "Android 13",
            BatteryHealthPercentage: 99,
            MacAddressWifi: "11:22:33:44:55:66",
            MdmEnrolled: true,
            Notes: "Equipo de prueba"
        );

        var result = await _service.CreateDeviceAsync(dto);
        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().BeGreaterThan(0);
        result.Value.Brand.Should().Be("Motorola");
        result.Value.Status.Should().Be("DISPONIBLE");

        var inDb = await _dbContext.MobileTelephonyDevices.FindAsync(result.Value.Id);
        inDb.Should().NotBeNull();
        inDb!.Imei.Should().Be("357890123456789");
    }

    [Fact]
    public async Task CreateDeviceAsync_WhenDuplicateImei_ShouldFail()
    {
        var dto = new CreateMobileTelephonyDeviceDto(
            Brand: "Samsung",
            Model: "Galaxy A34",
            Imei: "358999999999999",
            SerialNumber: "SN-001",
            InternalStorage: "128GB",
            HasSdSlot: true,
            Processor: "Dimensity",
            FrontCamera: "13 MP",
            RearCamera: "48 MP",
            CommercialValue: 5000m,
            PurchaseDateUtc: DateTime.UtcNow,
            Supplier: "Telcel",
            DeviceType: "SMARTPHONE",
            OperatingSystem: "Android 14",
            BatteryHealthPercentage: 100,
            MacAddressWifi: "",
            MdmEnrolled: false,
            Notes: null
        );

        var first = await _service.CreateDeviceAsync(dto);
        first.IsSuccess.Should().BeTrue();

        var second = await _service.CreateDeviceAsync(dto);
        second.IsSuccess.Should().BeFalse();
        second.Error.Should().Contain("Ya existe un dispositivo registrado con el IMEI");
    }

    [Fact]
    public async Task CreateChipAsync_ShouldPersistAndReturnDto()
    {
        var dto = new CreateMobileTelephonySimChipDto(
            DataPlanId: null,
            SimCardIccid: "8952020999999999999",
            PhoneNumber: "8180001122",
            NetworkShortNumber: "750",
            CarrierCompany: "Telcel",
            BillingCutoffDay: 20,
            CorporateAccountNumber: "TELCEL-001",
            ParentAccountNumber: "",
            PurchaseDateUtc: DateTime.UtcNow,
            ContractAddendumDateUtc: null,
            CorporateAccountId: null,
            ParentAccountId: null,
            ApnConfiguration: "internet.itelcel.com",
            RoamingEnabled: false,
            Notes: "Chip de prueba"
        );

        var result = await _service.CreateChipAsync(dto);
        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().BeGreaterThan(0);
        result.Value.PhoneNumber.Should().Be("8180001122");
        result.Value.Status.Should().Be("DISPONIBLE");
    }
}
