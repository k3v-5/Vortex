using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class EmployeeDiningTests : EmployeeDiningTestBase
{
    [Fact]
    public async Task IssueVoucher_GeneratesValidQrSecurityToken_AndFolio()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-VOUCHER-01",
            FacilityName = "Comedor Vales",
            OperatingYardLocation = "Patio 2",
            SeatingCapacity = 70,
            CateringVendorId = 2,
            CateringVendorName = "Proveedor Vales",
            CateringVendorRfc = "PRV020202AA2"
        };
        Context.IndustrialDiningFacilities.Add(facility);
        await Context.SaveChangesAsync();

        var issueDto = new IssueMealVoucherDto(
            CompanyId: 1,
            EmployeeId: 201,
            EmployeeNumber: "EMP-0201",
            EmployeeFullName: "Alejandro Morales Cruz",
            JobPosition: "Operador Foráneo",
            IsLongHaulDriver: true,
            DiningFacilityId: facility.Id,
            ServiceType: (int)MealServiceType.Comida,
            ValidDateUtc: DateTime.UtcNow.AddDays(1),
            MealPrice: 110.00m,
            RfidBadgeTag: "RFID-TEST-201",
            Notes: "Vale de prueba"
        );

        var result = await Service.IssueVoucherAsync(issueDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.VoucherFolio.Should().StartWith("VAL-");
        result.Value.QrSecurityToken.Should().StartWith("QR-1-");
        result.Value.Status.Should().Be("Emitido");
        result.Value.CompanySubsidyAmount.Should().Be(77.00m); 
        result.Value.EmployeePayrollDeductionAmount.Should().Be(33.00m);
    }

    [Fact]
    public async Task RedeemVoucher_ValidQrToken_ChangesStatusToCanjeado_AndCreatesConsumptionRecord()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-REDEEM-01",
            FacilityName = "Comedor Canjes",
            OperatingYardLocation = "Patio 3",
            SeatingCapacity = 80,
            CateringVendorId = 3,
            CateringVendorName = "Proveedor Canjes",
            CateringVendorRfc = "PRV030303AA3"
        };
        Context.IndustrialDiningFacilities.Add(facility);
        await Context.SaveChangesAsync();

        var voucher = new EmployeeMealVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-TEST-00099",
            EmployeeId = 205,
            EmployeeNumber = "EMP-0205",
            EmployeeFullName = "Carlos Valenzuela",
            JobPosition = "Mecánico",
            IsLongHaulDriver = false,
            DiningFacilityId = facility.Id,
            ServiceType = MealServiceType.Desayuno,
            ValidDateUtc = DateTime.UtcNow.AddDays(1),
            Status = VoucherStatus.Emitido,
            QrSecurityToken = "QR-REDEEM-VALID-123",
            AgreedMealPrice = 90.00m,
            CompanySubsidyAmount = 45.00m,
            EmployeePayrollDeductionAmount = 45.00m
        };
        Context.EmployeeMealVouchers.Add(voucher);
        await Context.SaveChangesAsync();

        var redeemDto = new RedeemMealVoucherDto(
            QrSecurityToken: "QR-REDEEM-VALID-123",
            DiningFacilityId: facility.Id,
            RedeemedFacilityName: facility.FacilityName,
            Notes: "Canje exitoso en caja"
        );

        var result = await Service.RedeemVoucherAsync(redeemDto, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ConsumptionFolio.Should().StartWith("CON-");
        result.Value.TotalMealCost.Should().Be(90.00m);
        result.Value.ChargedAmountToEmployee.Should().Be(45.00m);

        var voucherInDb = await Context.EmployeeMealVouchers.FindAsync(voucher.Id);
        voucherInDb!.Status.Should().Be(VoucherStatus.Canjeado);
        voucherInDb.RedeemedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task RedeemVoucher_WhenAlreadyRedeemed_ReturnsFailure()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-REDEEM-02",
            FacilityName = "Comedor Canje Doble",
            OperatingYardLocation = "Patio 4",
            SeatingCapacity = 50,
            CateringVendorId = 4,
            CateringVendorName = "Proveedor 4",
            CateringVendorRfc = "PRV040404AA4"
        };
        Context.IndustrialDiningFacilities.Add(facility);

        var voucher = new EmployeeMealVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-TEST-ALREADY",
            EmployeeId = 206,
            EmployeeNumber = "EMP-0206",
            EmployeeFullName = "David Luna",
            JobPosition = "Operador",
            Status = VoucherStatus.Canjeado, 
            QrSecurityToken = "QR-ALREADY-CANJEADO",
            AgreedMealPrice = 100.00m
        };
        Context.EmployeeMealVouchers.Add(voucher);
        await Context.SaveChangesAsync();

        var redeemDto = new RedeemMealVoucherDto(
            QrSecurityToken: "QR-ALREADY-CANJEADO",
            DiningFacilityId: facility.Id,
            RedeemedFacilityName: facility.FacilityName,
            Notes: null
        );

        var result = await Service.RedeemVoucherAsync(redeemDto, 1);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("no puede ser canjeado porque su estado actual es Canjeado");
    }

    [Fact]
    public async Task FraudDetection_WhenEmployeeConsumesTwiceWithinFourHours_MarksFraudSuspect()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-FRAUD-01",
            FacilityName = "Comedor Auditoria Fraude",
            OperatingYardLocation = "Patio 5",
            SeatingCapacity = 50,
            CateringVendorId = 5,
            CateringVendorName = "Proveedor 5",
            CateringVendorRfc = "PRV050505AA5"
        };
        Context.IndustrialDiningFacilities.Add(facility);

        var previousConsumption = new MealConsumptionRecord
        {
            CompanyId = 1,
            ConsumptionFolio = "CON-PREV-001",
            DiningFacility = facility,
            EmployeeId = 301,
            EmployeeNumber = "EMP-0301",
            EmployeeFullName = "Gerardo Santos",
            Department = "Operaciones",
            ConsumptionDateUtc = DateTime.UtcNow.AddHours(-1),
            ServiceType = MealServiceType.Comida,
            MenuDescription = "Primer consumo",
            TotalMealCost = 100.00m
        };
        Context.MealConsumptionRecords.Add(previousConsumption);
        await Context.SaveChangesAsync();

        var secondConsumptionDto = new RegisterMealConsumptionDto(
            CompanyId: 1,
            DiningFacilityId: facility.Id,
            MealVoucherId: null,
            EmployeeId: 301,
            EmployeeNumber: "EMP-0301",
            EmployeeFullName: "Gerardo Santos",
            Department: "Operaciones",
            IsLongHaulDriver: false,
            ServiceType: (int)MealServiceType.Comida,
            MenuDescription: "Segundo consumo sospechoso en menos de 4h",
            TotalMealCost: 100.00m,
            Notes: null
        );

        var result = await Service.CreateConsumptionAsync(secondConsumptionDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.IsFraudSuspect.Should().BeTrue("El colaborador consumió platillo hace 1 hora");
        result.Value.FraudAlertReason.Should().Contain("Doble consumo detectado");
    }

    [Fact]
    public async Task RegisterConsumption_WhenDirectlyCreated_CalculatesExemptionAndSubsidies()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-DIRECT-01",
            FacilityName = "Comedor Consumo Directo",
            OperatingYardLocation = "Patio 6",
            SeatingCapacity = 90,
            CateringVendorId = 6,
            CateringVendorName = "Proveedor 6",
            CateringVendorRfc = "PRV060606AA6"
        };
        Context.IndustrialDiningFacilities.Add(facility);
        await Context.SaveChangesAsync();

        var consumptionDto = new RegisterMealConsumptionDto(
            CompanyId: 1,
            DiningFacilityId: facility.Id,
            MealVoucherId: null,
            EmployeeId: 401,
            EmployeeNumber: "EMP-0401",
            EmployeeFullName: "Fernando Ruiz",
            Department: "Almacén Central",
            IsLongHaulDriver: false,
            ServiceType: (int)MealServiceType.Comida,
            MenuDescription: "Comida completa del día",
            TotalMealCost: 120.00m, 
            Notes: "Consumo directo en barra"
        );

        var result = await Service.CreateConsumptionAsync(consumptionDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalMealCost.Should().Be(120.00m);
        result.Value.SubsidizedAmountByCompany.Should().Be(60.00m);
        result.Value.ChargedAmountToEmployee.Should().Be(60.00m);
        result.Value.IsExemptFromSbcIntegration.Should().BeTrue();
    }

    [Fact]
    public async Task GenerateCateringSettlement_WithinTolerance_SetsStatusConciliado()
    {
        var facility = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-SETTLE-01",
            FacilityName = "Comedor Conciliacion",
            OperatingYardLocation = "Patio 7",
            SeatingCapacity = 100,
            CateringVendorId = 50,
            CateringVendorName = "Banquetes Industriales de N.L.",
            CateringVendorRfc = "BIN000101XYZ"
        };
        Context.IndustrialDiningFacilities.Add(facility);

        var dateInMonth = new DateTime(2026, 4, 10, 12, 0, 0, DateTimeKind.Utc);
        Context.MealConsumptionRecords.AddRange(
            new MealConsumptionRecord
            {
                CompanyId = 1,
                ConsumptionFolio = "CON-SET-01",
                DiningFacility = facility,
                EmployeeId = 501,
                EmployeeNumber = "EMP-0501",
                EmployeeFullName = "Emp 1",
                Department = "Logística",
                ConsumptionDateUtc = dateInMonth,
                ServiceType = MealServiceType.Comida,
                MenuDescription = "Menú",
                TotalMealCost = 100.00m
            },
            new MealConsumptionRecord
            {
                CompanyId = 1,
                ConsumptionFolio = "CON-SET-02",
                DiningFacility = facility,
                EmployeeId = 502,
                EmployeeNumber = "EMP-0502",
                EmployeeFullName = "Emp 2",
                Department = "Logística",
                ConsumptionDateUtc = dateInMonth,
                ServiceType = MealServiceType.Comida,
                MenuDescription = "Menú",
                TotalMealCost = 100.00m
            }
        );
        await Context.SaveChangesAsync();

        var settleDto = new GenerateCateringSettlementDto(
            CompanyId: 1,
            DiningFacilityId: facility.Id,
            CateringVendorId: 50,
            CateringVendorName: "Banquetes Industriales de N.L.",
            FiscalYear: 2026,
            FiscalMonth: 4,
            TotalMealsInvoicedByVendor: 2,
            VendorInvoicedAmount: 202.00m, 
            VendorInvoiceUuid: "UUID-CFDI-202604-001",
            Notes: "Conciliación mensual abril 2026"
        );

        var result = await Service.GenerateCateringSettlementAsync(settleDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.SettlementFolio.Should().StartWith("CONC-CAT-202604-");
        result.Value.TotalMealsRecordedByFacility.Should().Be(2);
        result.Value.FacilityTotalAmount.Should().Be(200.00m);
        result.Value.VendorInvoicedAmount.Should().Be(202.00m);
        result.Value.Status.Should().Be("Conciliado");
    }

    [Fact]
    public async Task ApproveCateringSettlement_UpdatesStatusToAprobado_AndSetsPaymentReference()
    {
        var settlement = new CateringVendorSettlement
        {
            CompanyId = 1,
            SettlementFolio = "CONC-CAT-202604-9999",
            DiningFacilityId = 1,
            CateringVendorId = 50,
            CateringVendorName = "Banquetes Industriales de N.L.",
            FiscalYear = 2026,
            FiscalMonth = 4,
            TotalMealsRecordedByFacility = 500,
            TotalMealsInvoicedByVendor = 500,
            FacilityTotalAmount = 50000.00m,
            VendorInvoicedAmount = 50000.00m,
            Status = CateringSettlementStatus.Conciliado
        };
        Context.CateringVendorSettlements.Add(settlement);
        await Context.SaveChangesAsync();

        var approveDto = new ApproveCateringSettlementDto(
            SettlementId: settlement.Id,
            ApproverUser: "CP. Roberto Elizondo (Finanzas)",
            BankDisbursementReference: "SPEI-BBVA-20260415-881923",
            Notes: "Pago aprobado sin observaciones"
        );

        var result = await Service.ApproveCateringSettlementAsync(approveDto, 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be("Aprobado");
        result.Value.BankDisbursementReference.Should().Be("SPEI-BBVA-20260415-881923");

        var settlementInDb = await Context.CateringVendorSettlements.FindAsync(settlement.Id);
        settlementInDb!.Status.Should().Be(CateringSettlementStatus.Aprobado);
        settlementInDb.UpdatedBy.Should().Be("CP. Roberto Elizondo (Finanzas)");
    }
}
