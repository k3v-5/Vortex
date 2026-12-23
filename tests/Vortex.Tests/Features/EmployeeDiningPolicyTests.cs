using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class EmployeeDiningPolicyTests : EmployeeDiningTestBase
{
    [Fact]
    public void CalculateMealCostSplit_Company1_StandardPersonal_50PercentSubsidy()
    {
        var policy = new DefaultDiningPolicy();
        decimal totalMealCost = 100.00m;
        decimal dailySmg = 248.93m;

        var split = policy.CalculateMealCostSplit(totalMealCost, isLongHaulDriver: false, MealServiceType.Comida, dailySmg);

        split.CompanySubsidy.Should().Be(50.00m);
        split.EmployeeCostShare.Should().Be(50.00m);
        split.IsExemptFromSbc.Should().BeTrue("50.00 >= 49.79 (20% del SMG) cumple LSS Art. 27 Fracc. V");
    }

    [Fact]
    public void CalculateMealCostSplit_Company1_LongHaulDriver_70PercentSubsidy()
    {
        var policy = new DefaultDiningPolicy();
        decimal totalMealCost = 110.00m;
        decimal dailySmg = 248.93m;

        var split = policy.CalculateMealCostSplit(totalMealCost, isLongHaulDriver: true, MealServiceType.Comida, dailySmg);

        split.CompanySubsidy.Should().Be(77.00m);
        split.EmployeeCostShare.Should().Be(33.00m);
        split.IsExemptFromSbc.Should().BeFalse("33.00 < 49.79 (20% SMG) integra al SBC");
    }

    [Fact]
    public void CalculateMealCostSplit_Company1_BoxLunchRuta_75PercentSubsidy()
    {
        var policy = new DefaultDiningPolicy();
        decimal totalMealCost = 120.00m;
        decimal dailySmg = 248.93m;

        var split = policy.CalculateMealCostSplit(totalMealCost, isLongHaulDriver: true, MealServiceType.BoxLunchRuta, dailySmg);

        split.CompanySubsidy.Should().Be(90.00m);
        split.EmployeeCostShare.Should().Be(30.00m);
    }

    [Fact]
    public void CalculateMealCostSplit_Company2_LongHaulDriver_100PercentSubsidy()
    {
        var policy = new StrictProfileDiningPolicy();
        decimal totalMealCost = 130.00m;
        decimal dailySmg = 248.93m;

        var split = policy.CalculateMealCostSplit(totalMealCost, isLongHaulDriver: true, MealServiceType.Comida, dailySmg);

        split.CompanySubsidy.Should().Be(130.00m);
        split.EmployeeCostShare.Should().Be(0m);
        split.IsExemptFromSbc.Should().BeFalse("Alimentación gratuita integra al SBC según LSS Art. 27");
    }

    [Fact]
    public void IsExemptFromSbc_WhenEmployeeCostShareExceedsTwentyPercentSMG_ReturnsTrue()
    {
        var policy = new DefaultDiningPolicy();
        decimal employeeShare = 50.00m;
        decimal dailySmg = 248.93m; 

        policy.IsExemptFromSbcIntegration(employeeShare, dailySmg).Should().BeTrue();
    }

    [Fact]
    public void IsExemptFromSbc_WhenEmployeeCostShareBelowTwentyPercentSMG_ReturnsFalse()
    {
        var policy = new DefaultDiningPolicy();
        decimal employeeShare = 45.00m;
        decimal dailySmg = 248.93m; 

        policy.IsExemptFromSbcIntegration(employeeShare, dailySmg).Should().BeFalse();
    }

    [Fact]
    public async Task CreateFacility_WithValidData_ReturnsSuccess()
    {
        var dto = new CreateIndustrialDiningFacilityDto(
            CompanyId: 1,
            FacilityCode: "COM-TEST-01",
            FacilityName: "Comedor Pruebas Patio",
            OperatingYardLocation: "Patio Norte Escobedo",
            SeatingCapacity: 50,
            CateringVendorId: 10,
            CateringVendorName: "Catering Express S.A. de C.V.",
            CateringVendorRfc: "CEX100101AA1",
            ContactPhone: "81-1234-5678",
            Notes: "Comedor de prueba unitaria"
        );

        var result = await Service.CreateFacilityAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.FacilityCode.Should().Be("COM-TEST-01");
        result.Value.FacilityName.Should().Be("Comedor Pruebas Patio");

        var facilityInDb = await Context.IndustrialDiningFacilities.FirstOrDefaultAsync(f => f.FacilityCode == "COM-TEST-01");
        facilityInDb.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateFacility_WithDuplicateCode_ReturnsFailure()
    {
        var dto = new CreateIndustrialDiningFacilityDto(
            CompanyId: 1,
            FacilityCode: "COM-DUP-01",
            FacilityName: "Comedor Duplicado 1",
            OperatingYardLocation: "Patio Sur",
            SeatingCapacity: 40,
            CateringVendorId: 10,
            CateringVendorName: "Catering Express S.A. de C.V.",
            CateringVendorRfc: "CEX100101AA1",
            ContactPhone: null,
            Notes: null
        );

        await Service.CreateFacilityAsync(dto);

        var result = await Service.CreateFacilityAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Ya existe un comedor registrado con el código 'COM-DUP-01'");
    }

    [Fact]
    public async Task CreateShift_WithValidData_CalculatesStandardSubsidies()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-SHIFT-01",
            FacilityName = "Comedor Shift Test",
            OperatingYardLocation = "Patio 1",
            SeatingCapacity = 60,
            CateringVendorId = 1,
            CateringVendorName = "Proveedor 1",
            CateringVendorRfc = "PRV010101AA1"
        };
        Context.IndustrialDiningFacilities.Add(facility);
        await Context.SaveChangesAsync();

        var shiftDto = new CreateMealServiceShiftDto(
            DiningFacilityId: facility.Id,
            ShiftName: "Turno Comida",
            ServiceType: (int)MealServiceType.Comida,
            StartTime: new TimeSpan(12, 0, 0),
            EndTime: new TimeSpan(16, 0, 0),
            FullMealPriceToCompany: 100.00m,
            Notes: "Turno de prueba"
        );

        var result = await Service.CreateShiftAsync(shiftDto, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.StandardCompanySubsidyAmount.Should().Be(50.00m);
        result.Value.StandardEmployeeCostShare.Should().Be(50.00m);
    }
}
