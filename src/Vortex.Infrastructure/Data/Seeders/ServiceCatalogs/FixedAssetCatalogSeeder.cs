using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static class FixedAssetCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.FixedAssetTypeClassifications.AnyAsync(t => t.CompanyId == companyId, ct))
            return;

        var types = new List<FixedAssetTypeClassification>
        {
            new() { CompanyId = companyId, AssetTypeCode = "TRACTO", Name = "Tractocamión Quinta Rueda", NameEnglish = "Highway Tractor", AnnualDepreciationPercentage = 25.00m, UsefulLifeMonths = 48, Status = "ACTIVO", ShowOnMap = true, CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetTypeCode = "REMOLQUE", Name = "Semirremolque Caja Seca / Refrigerada", NameEnglish = "Dry / Reefer Van Trailer", AnnualDepreciationPercentage = 25.00m, UsefulLifeMonths = 48, Status = "ACTIVO", ShowOnMap = true, CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetTypeCode = "DOLLY", Name = "Convertidor Dolly H-Type", NameEnglish = "Converter Dolly", AnnualDepreciationPercentage = 25.00m, UsefulLifeMonths = 48, Status = "ACTIVO", ShowOnMap = false, CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetTypeCode = "MONTACARGAS", Name = "Montacargas de Combustión y Eléctrico", NameEnglish = "Warehouse Forklift", AnnualDepreciationPercentage = 10.00m, UsefulLifeMonths = 120, Status = "ACTIVO", ShowOnMap = false, CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetTypeCode = "EQUIPO_COMPUTO", Name = "Servidores y Equipos de Telecomunicación", NameEnglish = "IT & Telematics Hardware", AnnualDepreciationPercentage = 30.00m, UsefulLifeMonths = 40, Status = "ACTIVO", ShowOnMap = false, CreatedBy = "SYSTEM" }
        };
        dbContext.FixedAssetTypeClassifications.AddRange(types);

        var concepts = new List<FixedAssetInvoiceConcept>
        {
            new() { CompanyId = companyId, Code = "VENTA_TRACTO", Name = "Enajenación / Venta de Unidad Tractocamión Usada", CountsForSales = true, Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, Code = "VENTA_REMOLQUE", Name = "Enajenación / Venta de Semirremolque Usado", CountsForSales = true, Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, Code = "CHATARRIZACION", Name = "Baja Definitiva y Destrucción / Chatarrización SAT", CountsForSales = false, Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, Code = "INDEMNIZACION_SEGURO", Name = "Indemnización Aseguradora por Pérdida Total", CountsForSales = false, Status = "ACTIVO", CreatedBy = "SYSTEM" }
        };
        dbContext.FixedAssetInvoiceConcepts.AddRange(concepts);

        var telemetries = new List<MobileAssetTelemetryPosition>
        {
            new() { CompanyId = companyId, AssetId = 101, EconomicNumber = "TR-1024", Brand = "KENWORTH", Model = "T680 NEXT GEN", ModelYear = 2024, Plates = "52-AK-9P", SerialNumber = "3WKBDD0X9RF102401", AssetType = "TRACTO", ModemId = 8841, Latitude = 25.6866, Longitude = -100.3161, LocationDescription = "Carretera Monterrey - Saltillo Km 18", SpeedKmH = 82.5, IgnitionStatus = true, FuelLevelPercent = 76.5, BatteryVoltage = 13.8, InGeofence = false, OperationalStatus = "EN_TRANSITO", HasActiveTrip = true, ActiveTripFolio = "VIAJE-2026-08420", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetId = 102, EconomicNumber = "TR-1088", Brand = "FREIGHTLINER", Model = "CASCADIA EVOLUTION", ModelYear = 2023, Plates = "18-AH-4K", SerialNumber = "1FUJGLDR5PL108802", AssetType = "TRACTO", ModemId = 8842, Latitude = 26.0522, Longitude = -98.2985, LocationDescription = "Patio Operativo Reynosa Puente Pharr", SpeedKmH = 0.0, IgnitionStatus = false, FuelLevelPercent = 45.0, BatteryVoltage = 12.6, InGeofence = true, GeofenceName = "PATIO_REYNOSA_MATRIZ", OperationalStatus = "EN_PATIO", HasActiveTrip = false, CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetId = 201, EconomicNumber = "REM-5012", Brand = "UTILITY", Model = "VS2DX 53FT", ModelYear = 2022, Plates = "34-UJ-8L", SerialNumber = "1UYVS2537MA501203", AssetType = "REMOLQUE", ModemId = 9104, Latitude = 25.7785, Longitude = -100.1874, LocationDescription = "Cedis Apodaca Bodega 4", SpeedKmH = 0.0, IgnitionStatus = false, FuelLevelPercent = 90.0, BatteryVoltage = 12.4, InGeofence = true, GeofenceName = "CEDIS_APODACA_CLIENTE", OperationalStatus = "EN_PATIO", HasActiveTrip = true, ActiveTripFolio = "VIAJE-2026-08415", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, AssetId = 103, EconomicNumber = "TR-0915", Brand = "INTERNATIONAL", Model = "PROSTAR+", ModelYear = 2021, Plates = "90-BC-2D", SerialNumber = "3HSCXAPR4LN091504", AssetType = "TRACTO", ModemId = 8843, Latitude = 25.5412, Longitude = -103.4072, LocationDescription = "Taller Central Torreón Bahía 3", SpeedKmH = 0.0, IgnitionStatus = false, FuelLevelPercent = 22.0, BatteryVoltage = 12.2, InGeofence = true, GeofenceName = "TALLER_TORREON_MECANICA", OperationalStatus = "DETENIDO_SIN_VIAJE", HasActiveTrip = false, CreatedBy = "SYSTEM" }
        };
        dbContext.MobileAssetTelemetryPositions.AddRange(telemetries);

        var idleUnits = new List<AssetIdleUnitMonitoringRecord>
        {
            new() { CompanyId = companyId, UnitOrAssetId = 103, EconomicNumber = "TR-0915", UnitStatus = "DETENIDO", YardId = 1, YardName = "Patio Central Monterrey", IdleHours = 52.5, IdleReason = "En espera de asignación de ruta por despacho", Remarks = "Unidad lista mecánicamente, requiere autorización de tráfico para salida", RequiresSupervisorAuthorization = true, IsAuthorizedToDispatch = false, CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, UnitOrAssetId = 105, EconomicNumber = "TR-0820", UnitStatus = "REVISION_MECANICA", YardId = 2, YardName = "Patio Nuevo Laredo", IdleHours = 34.0, IdleReason = "Mantenimiento correctivo de compresor de aire", Remarks = "En bahía de refacciones", RequiresSupervisorAuthorization = true, IsAuthorizedToDispatch = false, CreatedBy = "SYSTEM" }
        };
        dbContext.AssetIdleUnitMonitoringRecords.AddRange(idleUnits);

        var acqInvoices = new List<FixedAssetAcquisitionInvoiceRecord>
        {
            new() { CompanyId = companyId, ProviderInvoiceFolio = "CFDI-49201", ProviderRfc = "KMW8401017M2", ProviderName = "KENWORTH MEXICANA S.A. DE C.V.", InvoiceDateUtc = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc), TotalAmount = 3770000.00m, Currency = "MXN", AssignedAssetId = 101, AssignedAssetIdentifier = "TR-1024", AssignedOrderId = 401, OrderFolio = "OC-FLOTA-2024-012", Status = "CONCILIADA_ACTIVO", Notes = "Unidad 2024 nueva para flota foránea", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, ProviderInvoiceFolio = "CFDI-33182", ProviderRfc = "UTI9205128K1", ProviderName = "UTILITY TRAILERS DE MEXICO S.A.", InvoiceDateUtc = new DateTime(2022, 6, 20, 0, 0, 0, DateTimeKind.Utc), TotalAmount = 1136800.00m, Currency = "MXN", AssignedAssetId = 201, AssignedAssetIdentifier = "REM-5012", AssignedOrderId = 402, OrderFolio = "OC-REM-2022-088", Status = "CONCILIADA_ACTIVO", Notes = "Caja seca 53 pies suspensión neumática", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, ProviderInvoiceFolio = "CFDI-88210", ProviderRfc = "ZAP980201AA3", ProviderName = "ZAPATA CAMIONES S.A. DE C.V.", InvoiceDateUtc = new DateTime(2026, 9, 5, 0, 0, 0, DateTimeKind.Utc), TotalAmount = 4150000.00m, Currency = "MXN", AssignedAssetId = null, AssignedAssetIdentifier = string.Empty, AssignedOrderId = null, OrderFolio = string.Empty, Status = "REGISTRADA", Notes = "Pendiente de alta física de placa y asignación económica", CreatedBy = "SYSTEM" }
        };
        dbContext.FixedAssetAcquisitionInvoiceRecords.AddRange(acqInvoices);

        var disposal = new FixedAssetDisposalInvoiceRecord
        {
            CompanyId = companyId,
            InvoiceFolio = "FAC-ACT-2026-00001",
            Series = "ACT",
            AssetId = 104,
            AssetIdentifier = "TR-0740",
            AssetDescription = "Tractocamión Kenworth T660 Modelo 2018",
            ConceptId = 1,
            ConceptName = "Enajenación / Venta de Unidad Tractocamión Usada",
            BuyerRfc = "LOG850101XYZ",
            BuyerName = "Logística y Fletes del Norte, S.A. de C.V.",
            BuyerTaxRegime = "601",
            BuyerPostalCode = "64000",
            Currency = "MXN",
            ExchangeRate = 1.0000m,
            SalePrice = 650000.00m,
            Subtotal = 650000.00m,
            TaxRatePercentage = 16.00m,
            TaxAmount = 104000.00m,
            Total = 754000.00m,
            OriginalCost = 2100000.00m,
            AccumulatedDepreciation = 1800000.00m,
            NetBookValueAtSale = 300000.00m,
            AccountingGainLoss = 350000.00m,
            Status = "TIMBRADA",
            FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant(),
            StampedAtUtc = DateTime.UtcNow.AddDays(-5),
            AccountingPolicyId = 9101,
            Notes = "Venta por renovación de flota programada 2026",
            CreatedBy = "SYSTEM"
        };
        dbContext.FixedAssetDisposalInvoiceRecords.Add(disposal);

        var depLedgers = new List<FixedAssetDepreciationLedgerRecord>
        {
            new() { CompanyId = companyId, FiscalYear = 2026, FiscalPeriodMonth = 9, AssetId = 101, AssetIdentifier = "TR-1024", AssetDescription = "Kenworth T680 2024", AcquisitionCostMoi = 3250000.00m, PriorAccumulatedDepreciation = 1015625.00m, MonthlyDepreciationAmount = 67708.33m, NewAccumulatedDepreciation = 1083333.33m, CurrentBookValue = 2166666.67m, AppliedMonthlyPercentage = 2.0833m, AccountingPolicyId = 8801, AccountingPolicyFolio = "POL-DEP-2026-09-01", PolicyStatus = "APLICADA", PeriodIsClosed = true, CanCancel = false, GeneratedBy = "SYSTEM", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, FiscalYear = 2026, FiscalPeriodMonth = 9, AssetId = 201, AssetIdentifier = "REM-5012", AssetDescription = "Utility Box 53ft 2022", AcquisitionCostMoi = 980000.00m, PriorAccumulatedDepreciation = 571666.67m, MonthlyDepreciationAmount = 20416.67m, NewAccumulatedDepreciation = 592083.34m, CurrentBookValue = 387916.66m, AppliedMonthlyPercentage = 2.0833m, AccountingPolicyId = 8802, AccountingPolicyFolio = "POL-DEP-2026-09-02", PolicyStatus = "APLICADA", PeriodIsClosed = true, CanCancel = false, GeneratedBy = "SYSTEM", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, FiscalYear = 2026, FiscalPeriodMonth = 10, AssetId = 101, AssetIdentifier = "TR-1024", AssetDescription = "Kenworth T680 2024", AcquisitionCostMoi = 3250000.00m, PriorAccumulatedDepreciation = 1083333.33m, MonthlyDepreciationAmount = 67708.33m, NewAccumulatedDepreciation = 1151041.66m, CurrentBookValue = 2098958.34m, AppliedMonthlyPercentage = 2.0833m, AccountingPolicyId = 8901, AccountingPolicyFolio = "POL-DEP-2026-10-01", PolicyStatus = "APLICADA", PeriodIsClosed = false, CanCancel = true, GeneratedBy = "SYSTEM", CreatedBy = "SYSTEM" }
        };
        dbContext.FixedAssetDepreciationLedgerRecords.AddRange(depLedgers);

        await dbContext.SaveChangesAsync(ct);
    }
}
