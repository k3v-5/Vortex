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
    private async Task SeedDemoPart40Async(CancellationToken cancellationToken)
    {

        var f43Acc1 = new MobileTelephonyCorporateAccount
        {
            CompanyId = 1,
            AccountNumber = "TELCEL-FLOTA-00188",
            AccountDescription = "Cuenta Maestra Corporativa Telcel Monterrey Flota Nacional",
            IsParentAccount = true,
            CarrierName = "Telcel",
            CreditLimitAmount = 150000m,
            Status = "ACTIVO",
            Notes = "Corte día 15 de cada mes. Facturación consolidada."
        };
        var f43Acc2 = new MobileTelephonyCorporateAccount
        {
            CompanyId = 2,
            AccountNumber = "ATT-BINACIONAL-00452",
            AccountDescription = "Cuenta Corporativa AT&T México-USA Tráfico Transfronterizo",
            IsParentAccount = true,
            CarrierName = "AT&T",
            CreditLimitAmount = 250000m,
            Status = "ACTIVO",
            Notes = "Seguridad Roaming binacional prioritario sin bloqueo de datos."
        };

        var f43Plan1 = new MobileTelephonyDataPlan
        {
            CompanyId = 1,
            PlanName = "Plan Telcel Flota Operador 10GB",
            IncludedMinutesAllCarriers = "Ilimitados",
            IncludedMinutesVpn = "Ilimitados",
            IncludedSms = "Ilimitados",
            IncludedDataGigabytes = "10GB",
            MonthlyRentPrice = 449.00m,
            Status = "ACTIVO",
            IsUnlimitedSocialMedia = true,
            SpeedThrottleAfterCapKbps = 512,
            Notes = "Uso estándar nacional para app de tráfico y liquidación."
        };
        var f43Plan2 = new MobileTelephonyDataPlan
        {
            CompanyId = 2,
            PlanName = "Plan AT&T Eficiencia Binacional 25GB",
            IncludedMinutesAllCarriers = "Ilimitados USA-CAN-MEX",
            IncludedMinutesVpn = "Ilimitados",
            IncludedSms = "Ilimitados",
            IncludedDataGigabytes = "25GB",
            MonthlyRentPrice = 899.00m,
            Status = "ACTIVO",
            IsUnlimitedSocialMedia = true,
            SpeedThrottleAfterCapKbps = 1024,
            Notes = "Roaming transfronterizo ilimitado para Carta Porte y telemetría."
        };

        var f43Dev1 = new MobileTelephonyDevice
        {
            CompanyId = 1,
            Brand = "Samsung",
            Model = "Galaxy A34 5G",
            Imei = "358912345678901",
            SerialNumber = "R58M90A1BC",
            InternalStorage = "128GB",
            HasSdSlot = true,
            Processor = "MediaTek Dimensity 1080",
            FrontCamera = "13 MP",
            RearCamera = "48 MP + 8 MP + 5 MP",
            CommercialValue = 5499.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-4),
            Supplier = "Telcel Corporativo",
            Status = "DISPONIBLE",
            DeviceType = "SMARTPHONE",
            OperatingSystem = "Android 14",
            BatteryHealthPercentage = 95,
            MacAddressWifi = "A4:C3:61:9F:8B:12",
            MdmEnrolled = false,
            Notes = "Equipo en bodega Monterrey listo para asignación."
        };
        var f43Dev2 = new MobileTelephonyDevice
        {
            CompanyId = 1,
            Brand = "Motorola",
            Model = "Defy 2024 Rugged",
            Imei = "357890123456789",
            SerialNumber = "MOT-DEF-88219",
            InternalStorage = "64GB",
            HasSdSlot = true,
            Processor = "Qualcomm Snapdragon 680",
            FrontCamera = "8 MP",
            RearCamera = "50 MP Rugged",
            CommercialValue = 7200.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-2),
            Supplier = "Distribuidora Tech Móvil",
            Status = "ASIGNADO",
            DeviceType = "RUGGED_TERMINAL",
            OperatingSystem = "Android 13",
            BatteryHealthPercentage = 98,
            MacAddressWifi = "B2:D4:52:1A:9C:34",
            MdmEnrolled = true,
            Notes = "Equipo de uso rudo asignado en viaje ruta CDMX."
        };
        var f43Dev3 = new MobileTelephonyDevice
        {
            CompanyId = 2,
            Brand = "Zebra",
            Model = "TC57 Touch Computer",
            Imei = "864521098765432",
            SerialNumber = "ZBR-TC57-99120",
            InternalStorage = "64GB Rugged Flash",
            HasSdSlot = true,
            Processor = "Qualcomm Snapdragon 660 Octa-Core",
            FrontCamera = "5 MP",
            RearCamera = "13 MP con lector 2D SE4710",
            CommercialValue = 18500.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-6),
            Supplier = "Zebra Technologies México",
            Status = "ASIGNADO",
            DeviceType = "RUGGED_TERMINAL",
            OperatingSystem = "Android 13 Enterprise",
            BatteryHealthPercentage = 92,
            MacAddressWifi = "C8:F7:42:88:1E:09",
            MdmEnrolled = true,
            Notes = "Terminal industrial Seguridad asignada a cruce transfronterizo."
        };
        var f43Dev4 = new MobileTelephonyDevice
        {
            CompanyId = 2,
            Brand = "Samsung",
            Model = "Galaxy Tab Active 4 Pro",
            Imei = "869876543210987",
            SerialNumber = "R52T70A889",
            InternalStorage = "128GB",
            HasSdSlot = true,
            Processor = "Snapdragon 778G 5G",
            FrontCamera = "8 MP",
            RearCamera = "13 MP",
            CommercialValue = 14800.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-1),
            Supplier = "Samsung Business",
            Status = "DISPONIBLE",
            DeviceType = "TABLET",
            OperatingSystem = "Android 14 Enterprise",
            BatteryHealthPercentage = 100,
            MacAddressWifi = "E0:AA:5F:29:43:88",
            MdmEnrolled = true,
            Notes = "Tableta robusta con protección IP68 y S-Pen para cabina."
        };

        var f43Chip1 = new MobileTelephonySimChip
        {
            CompanyId = 1,
            DataPlanId = 1,
            SimCardIccid = "8952020123456789012",
            PhoneNumber = "8112345678",
            NetworkShortNumber = "701",
            CarrierCompany = "Telcel",
            BillingCutoffDay = 15,
            CorporateAccountNumber = "TELCEL-FLOTA-00188",
            ParentAccountNumber = "TELCEL-FLOTA-00188",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-4),
            Status = "DISPONIBLE",
            CorporateAccountId = 1,
            ApnConfiguration = "internet.itelcel.com",
            RoamingEnabled = false,
            Notes = "Línea lista para asignación a operador nuevo."
        };
        var f43Chip2 = new MobileTelephonySimChip
        {
            CompanyId = 1,
            DataPlanId = 1,
            SimCardIccid = "8952020123456789013",
            PhoneNumber = "8112345679",
            NetworkShortNumber = "702",
            CarrierCompany = "Telcel",
            BillingCutoffDay = 15,
            CorporateAccountNumber = "TELCEL-FLOTA-00188",
            ParentAccountNumber = "TELCEL-FLOTA-00188",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-2),
            Status = "ASIGNADO",
            CorporateAccountId = 1,
            ApnConfiguration = "internet.itelcel.com",
            RoamingEnabled = false,
            Notes = "Asignado a Fernando Ruiz."
        };
        var f43Chip3 = new MobileTelephonySimChip
        {
            CompanyId = 2,
            DataPlanId = 2,
            SimCardIccid = "8952030123456789014",
            PhoneNumber = "8671234567",
            NetworkShortNumber = "801",
            CarrierCompany = "AT&T",
            BillingCutoffDay = 20,
            CorporateAccountNumber = "ATT-BINACIONAL-00452",
            ParentAccountNumber = "ATT-BINACIONAL-00452",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-6),
            Status = "ASIGNADO",
            CorporateAccountId = 2,
            ApnConfiguration = "modem.attmex.mx",
            RoamingEnabled = true,
            Notes = "Línea transfronteriza activa para Juan Morales."
        };
        var f43Chip4 = new MobileTelephonySimChip
        {
            CompanyId = 2,
            DataPlanId = 2,
            SimCardIccid = "8952030123456789015",
            PhoneNumber = "8671234568",
            NetworkShortNumber = "802",
            CarrierCompany = "AT&T",
            BillingCutoffDay = 20,
            CorporateAccountNumber = "ATT-BINACIONAL-00452",
            ParentAccountNumber = "ATT-BINACIONAL-00452",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-1),
            Status = "DISPONIBLE",
            CorporateAccountId = 2,
            ApnConfiguration = "modem.attmex.mx",
            RoamingEnabled = true,
            Notes = "SIM de respaldo binacional en base Nuevo Laredo."
        };

        var f43Acc1Item = new MobileTelephonyAccessory
        {
            CompanyId = 1,
            AccessoryType = "CARGADOR_CABINA_12V",
            Brand = "Anker",
            SerialNumber = "ANK-12V-8812",
            ConditionState = "NUEVO",
            Description = "Cargador rápido vehicular doble puerto USB-C / USB-A 30W",
            CommercialValue = 350.00m,
            Supplier = "Tech Accessories",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-1),
            Status = "DISPONIBLE"
        };
        var f43Acc2Item = new MobileTelephonyAccessory
        {
            CompanyId = 2,
            AccessoryType = "SOPORTE_CABINA_ALTO_IMPACTO",
            Brand = "RAM Mounts",
            SerialNumber = "RAM-TRK-9901",
            ConditionState = "NUEVO",
            Description = "Soporte vehicular de uso rudo antivibración con ventosa de alta fijación para tractocamión",
            CommercialValue = 1250.00m,
            Supplier = "Heavy Duty Mounts USA",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-2),
            Status = "DISPONIBLE"
        };

        var f43Asign1 = new MobileTelephonyAssignment
        {
            CompanyId = 1,
            AssignmentFolio = "TEL-2026-0001",
            EmployeeId = 1,
            EmployeeFullName = "Fernando Ruiz Domínguez",
            SimChipId = 2,
            SimChipPhoneNumber = "8112345679",
            DeviceId = 2,
            DeviceModelAndImei = "Motorola Defy 2024 Rugged (357890123456789)",
            AssignedToThirdParty = false,
            UtilityVehicleEconomicNumber = "TR-101",
            AssignmentDateUtc = DateTime.UtcNow.AddDays(-15),
            Status = "ACTIVO",
            DigitalBailmentToken = "BAILMENT-TEL-88102",
            DriverSignatureUrl = "/signatures/bailment-fernando-ruiz.png",
            Notes = "Resguardo de equipo y chip entregado con cargador de cabina y funda."
        };
        var f43Asign2 = new MobileTelephonyAssignment
        {
            CompanyId = 2,
            AssignmentFolio = "TEL-2026-0002",
            EmployeeId = 2,
            EmployeeFullName = "Juan Morales Cantú",
            SimChipId = 3,
            SimChipPhoneNumber = "8671234567",
            DeviceId = 3,
            DeviceModelAndImei = "Zebra TC57 Touch Computer (864521098765432)",
            AssignedToThirdParty = false,
            UtilityVehicleEconomicNumber = "TR-205",
            AssignmentDateUtc = DateTime.UtcNow.AddDays(-30),
            Status = "ACTIVO",
            DigitalBailmentToken = "BAILMENT-TEL-99411",
            DriverSignatureUrl = "/signatures/bailment-juan-morales.png",
            Notes = "Terminal industrial Seguridad con enrolamiento MDM verificado y roaming binacional."
        };

        _context.MobileTelephonyCorporateAccounts.AddRange(f43Acc1, f43Acc2);
        _context.MobileTelephonyDataPlans.AddRange(f43Plan1, f43Plan2);
        _context.MobileTelephonyDevices.AddRange(f43Dev1, f43Dev2, f43Dev3, f43Dev4);
        _context.MobileTelephonySimChips.AddRange(f43Chip1, f43Chip2, f43Chip3, f43Chip4);
        _context.MobileTelephonyAccessories.AddRange(f43Acc1Item, f43Acc2Item);
        _context.MobileTelephonyAssignments.AddRange(f43Asign1, f43Asign2);
    }
}
