using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart49Async(CancellationToken cancellationToken)
    {

        var f52Facility1 = new IndustrialDiningFacility
        {
            CompanyId = 1,
            FacilityCode = "COM-MTY-01",
            FacilityName = "Comedor Central Terminal Monterrey Patio Norte",
            OperatingYardLocation = "Carretera a Laredo Km 14.5, Escobedo, N.L.",
            SeatingCapacity = 120,
            IsActive = true,
            CateringVendorId = 101,
            CateringVendorName = "Alimentos Industriales del Norte S.A. de C.V.",
            CateringVendorRfc = "AIN980312MN3",
            ContactPhone = "81-8899-1122",
            Notes = "Comedor principal operativo con servicio 24/7 para operadores foráneos y personal de patio."
        };

        var f52Facility2 = new IndustrialDiningFacility
        {
            CompanyId = 2,
            FacilityCode = "COM-NLD-01",
            FacilityName = "Comedor de Operadores Transfer Nuevo Laredo Seguridad",
            OperatingYardLocation = "Patio Fiscal Puente III Comercio Mundial, Nuevo Laredo, Tamps.",
            SeatingCapacity = 80,
            IsActive = true,
            CateringVendorId = 102,
            CateringVendorName = "Operadora Gastronómica Fronteriza S.A. de C.V.",
            CateringVendorRfc = "OGF120418AA5",
            ContactPhone = "867-712-4455",
            Notes = "Comedor certificado Seguridad con acceso por torniquete RFID y 100% subsidio a operadores."
        };

        var f52Shift1 = new MealServiceShift
        {
            CompanyId = 1,
            DiningFacility = f52Facility1,
            ShiftName = "Turno Matutino - Desayunos",
            ServiceType = MealServiceType.Desayuno,
            StartTime = new TimeSpan(6, 0, 0),
            EndTime = new TimeSpan(10, 30, 0),
            FullMealPriceToCompany = 85.00m,
            StandardEmployeeCostShare = 42.50m,
            StandardCompanySubsidyAmount = 42.50m,
            IsActive = true,
            Notes = "Incluye platillo con guarnición, café ilimitado y jugo de naranja."
        };

        var f52Shift2 = new MealServiceShift
        {
            CompanyId = 1,
            DiningFacility = f52Facility1,
            ShiftName = "Turno Vespertino - Comida Corrida",
            ServiceType = MealServiceType.Comida,
            StartTime = new TimeSpan(12, 0, 0),
            EndTime = new TimeSpan(16, 30, 0),
            FullMealPriceToCompany = 110.00m,
            StandardEmployeeCostShare = 55.00m,
            StandardCompanySubsidyAmount = 55.00m,
            IsActive = true,
            Notes = "Platillo fuerte, sopa del día, arroz, frijoles y agua de sabor."
        };

        var f52Shift3 = new MealServiceShift
        {
            CompanyId = 1,
            DiningFacility = f52Facility1,
            ShiftName = "Turno Nocturno - Cena y Guardias",
            ServiceType = MealServiceType.Cena,
            StartTime = new TimeSpan(19, 0, 0),
            EndTime = new TimeSpan(23, 30, 0),
            FullMealPriceToCompany = 95.00m,
            StandardEmployeeCostShare = 47.50m,
            StandardCompanySubsidyAmount = 47.50m,
            IsActive = true,
            Notes = "Platillo caliente nutritivo para operadores en preparación de salida nocturna."
        };

        var f52Voucher1 = new EmployeeMealVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-202604-00001",
            EmployeeId = 101,
            EmployeeNumber = "EMP-0101",
            EmployeeFullName = "Juan Carlos Rodríguez Soto",
            JobPosition = "Operador Quinta Rueda Foráneo",
            IsLongHaulDriver = true,
            DiningFacilityId = 1,
            ServiceType = MealServiceType.Comida,
            ValidDateUtc = DateTime.UtcNow.AddDays(1),
            Status = VoucherStatus.Emitido,
            QrSecurityToken = "QR-1-A1B2C3D4E5F6",
            RfidBadgeTag = "RFID-TAG-099182",
            AgreedMealPrice = 110.00m,
            CompanySubsidyAmount = 77.00m,
            EmployeePayrollDeductionAmount = 33.00m,
            Notes = "Cupón digital emitido antes de salida de viaje a Laredo."
        };

        var f52Voucher2 = new EmployeeMealVoucher
        {
            CompanyId = 1,
            VoucherFolio = "VAL-202604-00002",
            EmployeeId = 102,
            EmployeeNumber = "EMP-0102",
            EmployeeFullName = "Roberto Garza Montemayor",
            JobPosition = "Mecánico Diesel Patio",
            IsLongHaulDriver = false,
            DiningFacilityId = 1,
            ServiceType = MealServiceType.Desayuno,
            ValidDateUtc = DateTime.UtcNow,
            Status = VoucherStatus.Canjeado,
            QrSecurityToken = "QR-1-F6E5D4C3B2A1",
            RfidBadgeTag = "RFID-TAG-088211",
            AgreedMealPrice = 85.00m,
            CompanySubsidyAmount = 42.50m,
            EmployeePayrollDeductionAmount = 42.50m,
            RedeemedAtUtc = DateTime.UtcNow.AddHours(-2),
            RedeemedAtFacilityName = "Comedor Central Terminal Monterrey Patio Norte",
            Notes = "Canjeado en caja del comedor matutino."
        };

        var f52Consumption1 = new MealConsumptionRecord
        {
            CompanyId = 1,
            ConsumptionFolio = "CON-202604-00001",
            DiningFacility = f52Facility1,
            MealVoucherId = 2,
            EmployeeId = 102,
            EmployeeNumber = "EMP-0102",
            EmployeeFullName = "Roberto Garza Montemayor",
            Department = "Mantenimiento Diésel",
            ConsumptionDateUtc = DateTime.UtcNow.AddHours(-2),
            ServiceType = MealServiceType.Desayuno,
            MenuDescription = "Chilaquiles rojos con huevo al gusto, frijoles refritos y café de olla",
            TotalMealCost = 85.00m,
            SubsidizedAmountByCompany = 42.50m,
            ChargedAmountToEmployee = 42.50m,
            IsExemptFromSbcIntegration = false, 
            IsDeductedFromPayroll = true,
            PayrollPeriodReference = $"QUINCENA-{DateTime.UtcNow:yyyyMM}",
            IsFraudSuspect = false,
            Notes = "Canje de vale matutino verificado en torniquete."
        };

        var f52Consumption2 = new MealConsumptionRecord
        {
            CompanyId = 1,
            ConsumptionFolio = "CON-202604-00002",
            DiningFacility = f52Facility1,
            EmployeeId = 103,
            EmployeeNumber = "EMP-0103",
            EmployeeFullName = "Martín Estrada Hinojosa",
            Department = "Operaciones Locales",
            ConsumptionDateUtc = DateTime.UtcNow.AddHours(-1),
            ServiceType = MealServiceType.Comida,
            MenuDescription = "Milanesa de res con papas a la francesa, arroz rojo y agua natural",
            TotalMealCost = 110.00m,
            SubsidizedAmountByCompany = 55.00m,
            ChargedAmountToEmployee = 55.00m,
            IsExemptFromSbcIntegration = true, 
            IsDeductedFromPayroll = true,
            PayrollPeriodReference = $"QUINCENA-{DateTime.UtcNow:yyyyMM}",
            IsFraudSuspect = false,
            Notes = "Consumo con cuota obrera superior al 20% SMG para exención IMSS."
        };

        var f52Consumption3 = new MealConsumptionRecord
        {
            CompanyId = 1,
            ConsumptionFolio = "CON-202604-00003",
            DiningFacility = f52Facility1,
            EmployeeId = 103,
            EmployeeNumber = "EMP-0103",
            EmployeeFullName = "Martín Estrada Hinojosa",
            Department = "Operaciones Locales",
            ConsumptionDateUtc = DateTime.UtcNow.AddMinutes(-30),
            ServiceType = MealServiceType.Comida,
            MenuDescription = "Milanesa extra y refresco",
            TotalMealCost = 110.00m,
            SubsidizedAmountByCompany = 55.00m,
            ChargedAmountToEmployee = 55.00m,
            IsExemptFromSbcIntegration = true,
            IsDeductedFromPayroll = true,
            PayrollPeriodReference = $"QUINCENA-{DateTime.UtcNow:yyyyMM}",
            IsFraudSuspect = true,
            FraudAlertReason = "Intento de doble consumo en el mismo turno (< 4 horas)",
            Notes = "Alerta de auditoría generada por reingreso al comedor en la misma ventana de servicio."
        };

        var f52Settlement1 = new CateringVendorSettlement
        {
            CompanyId = 1,
            SettlementFolio = "CONC-CAT-202603-0001",
            DiningFacilityId = 1,
            CateringVendorId = 101,
            CateringVendorName = "Alimentos Industriales del Norte S.A. de C.V.",
            FiscalYear = 2026,
            FiscalMonth = 3,
            TotalMealsRecordedByFacility = 1450,
            TotalMealsInvoicedByVendor = 1460,
            DiscrepancyMealsCount = 10,
            FacilityTotalAmount = 148500.00m,
            VendorInvoicedAmount = 149500.00m,
            DiscrepancyAmount = 1000.00m,
            FinalApprovedPaymentAmount = 148500.00m,
            Status = CateringSettlementStatus.Aprobado,
            VendorInvoiceUuid = "UUID-CFDI-CAT-202603-991823",
            BankDisbursementReference = "SPEI-BANORTE-20260402-990112",
            Notes = "Conciliación mensual cerrada dentro de la tolerancia de 2%. Aprobado pago por valor interno."
        };

        _context.IndustrialDiningFacilities.AddRange(f52Facility1, f52Facility2);
        _context.MealServiceShifts.AddRange(f52Shift1, f52Shift2, f52Shift3);
        _context.EmployeeMealVouchers.AddRange(f52Voucher1, f52Voucher2);
        _context.MealConsumptionRecords.AddRange(f52Consumption1, f52Consumption2, f52Consumption3);
        _context.CateringVendorSettlements.Add(f52Settlement1);
    }
}
