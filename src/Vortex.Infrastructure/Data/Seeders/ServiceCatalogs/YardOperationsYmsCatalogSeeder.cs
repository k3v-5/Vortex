using Vortex.Infrastructure.Data;
using Vortex.Common.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class YardOperationsYmsCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.YardTerminals.AnyAsync(t => t.CompanyId == companyId, ct))
            return;
var terminalMty = new YardTerminal
        {
            CompanyId = companyId,
            TerminalCode = "PAT-MTY-01",
            Name = "Terminal Patio Central Monterrey (Escobedo Logística)",
            Address = "Carretera a Colombia Km 11.5, Parque Industrial Stiva",
            City = "General Escobedo", State = "Nuevo León",
            Latitude = 25.812345m, Longitude = -100.324567m,
            TotalTractorCapacity = 120, TotalTrailerCapacity = 250, TotalReeferSlots = 40,
            SurfaceSquareMeters = 45000m, HasGateSecurity = true, HasScaleWim = true,
            Status = "ACTIVE",
            Remarks = "Hub logístico principal del noreste con caseta automatizada Seguridad.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30), CreatedBy = "INITIAL_SEED"
        };

        var terminalNld = new YardTerminal
        {
            CompanyId = companyId,
            TerminalCode = "PAT-NLD-02",
            Name = "Terminal Patio Laredo Frontera (Nuevo Laredo Transfer)",
            Address = "Av. Transformación #402, Parque Finsa",
            City = "Nuevo Laredo", State = "Tamaulipas",
            Latitude = 27.478912m, Longitude = -99.531245m,
            TotalTractorCapacity = 80, TotalTrailerCapacity = 180, TotalReeferSlots = 30,
            SurfaceSquareMeters = 35000m, HasGateSecurity = true, HasScaleWim = true,
            Status = "ACTIVE",
            Remarks = "Patio de cruce internacional y desenganche de transfer fronterizo.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardTerminals.AddRange(terminalMty, terminalNld);
        await dbContext.SaveChangesAsync(ct);

        var blockA = new YardZoneBlock
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, BlockCode = "BLK-A",
            Name = "Bloque A - Rampa y Bahías de Descarga", ZoneType = "LOADING_DOCK",
            CapacitySlots = 10, Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25), CreatedBy = "INITIAL_SEED"
        };

        var blockB = new YardZoneBlock
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, BlockCode = "BLK-B",
            Name = "Bloque B - Bahías de Estiba y Desenganche 53ft", ZoneType = "STAGING",
            CapacitySlots = 15, Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25), CreatedBy = "INITIAL_SEED"
        };

        var blockR = new YardZoneBlock
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, BlockCode = "BLK-R",
            Name = "Bloque R - Conexiones Eléctricas Reefer", ZoneType = "REEFER",
            CapacitySlots = 8, Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardZoneBlocks.AddRange(blockA, blockB, blockR);
        await dbContext.SaveChangesAsync(ct);

        var slots = new List<YardParkingBaySlot>
        {
            new() { CompanyId = companyId, ZoneBlockId = blockA.Id, SlotNumber = "A-01", AllowedVehicleType = "TRAILER_53", IsReeferPowered = false, OccupancyStatus = "AVAILABLE" },
            new() { CompanyId = companyId, ZoneBlockId = blockA.Id, SlotNumber = "A-02", AllowedVehicleType = "TRAILER_53", IsReeferPowered = false, OccupancyStatus = "OCCUPIED", CurrentVehicleEconomicNumber = "REM-5390", CurrentVehicleVin = "3H3V532C7HN99104", OccupiedSinceUtc = DateTime.UtcNow.AddHours(-18) },
            new() { CompanyId = companyId, ZoneBlockId = blockA.Id, SlotNumber = "A-03", AllowedVehicleType = "TRAILER_53", IsReeferPowered = false, OccupancyStatus = "AVAILABLE" },
            new() { CompanyId = companyId, ZoneBlockId = blockB.Id, SlotNumber = "B-01", AllowedVehicleType = "TRACTOR", IsReeferPowered = false, OccupancyStatus = "OCCUPIED", CurrentVehicleEconomicNumber = "TR-1042", CurrentVehicleVin = "1FUJGLDR9EL98214", OccupiedSinceUtc = DateTime.UtcNow.AddHours(-24) },
            new() { CompanyId = companyId, ZoneBlockId = blockB.Id, SlotNumber = "B-02", AllowedVehicleType = "TRACTOR", IsReeferPowered = false, OccupancyStatus = "AVAILABLE" },
            new() { CompanyId = companyId, ZoneBlockId = blockB.Id, SlotNumber = "B-03", AllowedVehicleType = "TRACTOR", IsReeferPowered = false, OccupancyStatus = "AVAILABLE" },
            new() { CompanyId = companyId, ZoneBlockId = blockR.Id, SlotNumber = "R-01", AllowedVehicleType = "TRAILER_53", IsReeferPowered = true, OccupancyStatus = "AVAILABLE" },
            new() { CompanyId = companyId, ZoneBlockId = blockR.Id, SlotNumber = "R-02", AllowedVehicleType = "TRAILER_53", IsReeferPowered = true, OccupancyStatus = "OCCUPIED", CurrentVehicleEconomicNumber = "REF-2210", CurrentVehicleVin = "1GR532C28MN11903", OccupiedSinceUtc = DateTime.UtcNow.AddHours(-8) }
        };
        dbContext.YardParkingBaySlots.AddRange(slots);
        await dbContext.SaveChangesAsync(ct);

        var stay1 = new YardVehicleStayRecord
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, StayFolio = "YST-2026-0001",
            VehicleType = "TRACTOR", EconomicNumber = "TR-1042", LicensePlates = "44-AA-2B", Vin = "1FUJGLDR9EL98214",
            OperatorName = "Juan Mendoza Saldaña", CarrierName = "Vortex Logistics S.A.", EntryReason = "UNLOADING",
            AssignedSlotId = slots[3].Id, AssignedSlotNumber = "B-01", EntryTimeUtc = DateTime.UtcNow.AddHours(-24),
            SecuritySealNumberIn = "SAT-883190", FuelLevelPercentageIn = 85m, OdometerReadingIn = 312450m,
            HasCipatInspection = true, Status = "IN_YARD",
            Remarks = "Arribo procedente de CDMX con carga seca consolidada.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-24), CreatedBy = "INITIAL_SEED"
        };

        var stay2 = new YardVehicleStayRecord
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, StayFolio = "YST-2026-0002",
            VehicleType = "TRAILER", EconomicNumber = "REM-5390", LicensePlates = "88-XA-1A", Vin = "3H3V532C7HN99104",
            OperatorName = "Carlos Esparza Ramos", CarrierName = "Vortex Transportes Express", EntryReason = "DROP_AND_HOOK",
            AssignedSlotId = slots[1].Id, AssignedSlotNumber = "A-02", EntryTimeUtc = DateTime.UtcNow.AddHours(-18),
            SecuritySealNumberIn = "SAT-994120", FuelLevelPercentageIn = 0m, OdometerReadingIn = 0m,
            HasCipatInspection = true, Status = "IN_YARD",
            Remarks = "Caja seca de 53ft desenganchada para descarga en rampa.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-18), CreatedBy = "INITIAL_SEED"
        };

        var stay3 = new YardVehicleStayRecord
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, StayFolio = "YST-2026-0003",
            VehicleType = "TRACTOR", EconomicNumber = "TR-2015", LicensePlates = "12-BB-9K", Vin = "2FVACWDT4AH88123",
            OperatorName = "Alejandro Garza H.", CarrierName = "Vortex Logistics S.A.", EntryReason = "OVERNIGHT_REST",
            AssignedSlotNumber = "B-02", EntryTimeUtc = DateTime.UtcNow.AddDays(-2), ExitTimeUtc = DateTime.UtcNow.AddDays(-1),
            SecuritySealNumberIn = "SAT-771234", SecuritySealNumberOut = "SAT-771299",
            FuelLevelPercentageIn = 90m, FuelLevelPercentageOut = 88m,
            OdometerReadingIn = 145000m, OdometerReadingOut = 145020m,
            HasCipatInspection = true, Status = "DEPARTED",
            Remarks = "Salida con viaje de exportación concluida en tiempo.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardVehicleStayRecords.AddRange(stay1, stay2, stay3);
        await dbContext.SaveChangesAsync(ct);

        var move1 = new YardInternalMoveOrder
        {
            CompanyId = companyId, StayRecordId = stay1.Id, MoveFolio = "YMO-2026-0001",
            VehicleEconomicNumber = "TR-1042", SourceSlotNumber = "A-01", TargetSlotNumber = "B-01",
            YardDriverEmployeeName = "Carlos Esparza Ramos", MoveReason = "DOCK_ALIGNMENT", Priority = "NORMAL",
            MoveStatus = "COMPLETED", RequestedTimeUtc = DateTime.UtcNow.AddHours(-20), CompletedTimeUtc = DateTime.UtcNow.AddHours(-19),
            Remarks = "Reubicación de tracto hacia bahía de descanso.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-20), CreatedBy = "INITIAL_SEED"
        };

        var move2 = new YardInternalMoveOrder
        {
            CompanyId = companyId, StayRecordId = stay2.Id, MoveFolio = "YMO-2026-0002",
            VehicleEconomicNumber = "REM-5390", SourceSlotNumber = "A-02", TargetSlotNumber = "R-02",
            YardDriverEmployeeName = "Carlos Esparza Ramos", MoveReason = "REEFER_CONNECTION", Priority = "HIGH",
            MoveStatus = "PENDING", RequestedTimeUtc = DateTime.UtcNow.AddHours(-2),
            Remarks = "Mover remolque con mercancía perecedera a toma eléctrica.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-2), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardInternalMoveOrders.AddRange(move1, move2);

        var srvLav = new YardServiceCatalog
        {
            CompanyId = companyId, ServiceCode = "SRV-LAV",
            Name = "Lavado Integral y Sanitización Grado Alimenticio",
            Description = "Lavado interior y exterior con vapor y desinfectante certificado.",
            UnitOfMeasure = "EVENTO", BasePrice = 650.00m, IsTaxable = true, Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20), CreatedBy = "INITIAL_SEED"
        };

        var srvReefer = new YardServiceCatalog
        {
            CompanyId = companyId, ServiceCode = "SRV-REEFER",
            Name = "Conexión Eléctrica y Monitoreo de Temperatura Reefer",
            Description = "Enchufe trifásico 440V y registro horario de termógrafo.",
            UnitOfMeasure = "DIA", BasePrice = 400.00m, IsTaxable = true, Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20), CreatedBy = "INITIAL_SEED"
        };

        var srvPension = new YardServiceCatalog
        {
            CompanyId = companyId, ServiceCode = "SRV-PEN",
            Name = "Pensión Nocturna y Resguardo en Patio",
            Description = "Custodia armada y circuito cerrado 24 horas.",
            UnitOfMeasure = "DIA", BasePrice = 350.00m, IsTaxable = true, Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardServiceCatalogs.AddRange(srvLav, srvReefer, srvPension);
        await dbContext.SaveChangesAsync(ct);

        var exec1 = new YardServiceExecution
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, ServiceCatalogId = srvLav.Id,
            ServiceCode = srvLav.ServiceCode, ServiceName = srvLav.Name, TargetVehicleEconomicNumber = "TR-1042",
            Quantity = 1m, UnitPrice = 650.00m, TotalCost = 650.00m,
            PerformedByOperatorName = "Lavado Exprés S.A.", ExecutionDateUtc = DateTime.UtcNow.AddHours(-15),
            Status = "COMPLETED", Notes = "Lavado exterior de cabina y remoción de grasa en rines.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-15), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardServiceExecutions.Add(exec1);

        var check1 = new YardInventoryCheckRecord
        {
            CompanyId = companyId, StayRecordId = stay1.Id, CheckFolio = "CHK-2026-0001",
            InspectorName = "Oficial Marco Antonio Ruiz", CabinClean = true, TiresPressureOk = true,
            LightsFunctioning = true, CargoSealsIntact = true, TarpaulinsTiedOk = true,
            HazmatPlacardsValid = false, CipatPointsVerified = 17, ResultEvaluation = "APPROVED",
            Observations = "Inspección de 17 puntos aprobada sin novedades en compartimentos secretos.",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-23), CreatedAtUtc = DateTime.UtcNow.AddHours(-23),
            CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardInventoryCheckRecords.Add(check1);

        var voucher1 = new YardManeuverVoucher
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, VoucherFolio = "MAN-2026-0001",
            RelatedOrderFolio = "VIAJE-88214", ManeuverProviderName = "Maniobras y Estibas del Golfo S.A. de C.V.",
            ManeuverType = "DESCARGA", LaborPersonnelCount = 4, AgreedAmount = 3200.00m,
            VatAmount = 512.00m, TotalAmount = 3712.00m, Currency = "MXN",
            AuthorizedByUserName = "Ing. Roberto Almaguer",
            ApprovalSignatureToken = GenerateHmacToken("MAN-2026-0001", 3712.00m),
            VoucherStatus = "ISSUED", Remarks = "Descarga de 24 tarimas con montacargas y cuadrilla en andén 4.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-12), CreatedBy = "INITIAL_SEED"
        };

        var voucher2 = new YardManeuverVoucher
        {
            CompanyId = companyId, TerminalId = terminalMty.Id, VoucherFolio = "MAN-2026-0002",
            RelatedOrderFolio = "VIAJE-88190", ManeuverProviderName = "Servicios Logísticos Especializados Norte",
            ManeuverType = "TRASPALEO", LaborPersonnelCount = 2, AgreedAmount = 1800.00m,
            VatAmount = 288.00m, TotalAmount = 2088.00m, Currency = "MXN",
            AuthorizedByUserName = "Lic. Patricia Garza",
            ApprovalSignatureToken = GenerateHmacToken("MAN-2026-0002", 2088.00m),
            VoucherStatus = "INVOICED", Remarks = "Traspaleo de mercancía dañada en tránsito.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2), CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardManeuverVouchers.AddRange(voucher1, voucher2);
        await dbContext.SaveChangesAsync(ct);

        var recon1 = new YardManeuverInvoiceReconciliation
        {
            CompanyId = companyId, ManeuverVoucherId = voucher2.Id, VoucherFolio = voucher2.VoucherFolio,
            VendorTaxIdRfc = "SLE120405KT9", VendorLegalName = "Servicios Logísticos Especializados Norte S.A. de C.V.",
            InvoiceUuid = "e5f2a1b3-8c4d-4e9a-bb70-98124567abcd", InvoiceSeriesFolio = "FA-9104",
            VoucherAmount = 2088.00m, InvoicedAmount = 2088.00m, VarianceAmount = 0.00m,
            ReconciliationStatus = "CONCILIATED", ReconciledByUserName = "C.P. Diana Ramos",
            DigitalToken = GenerateHmacToken("e5f2a1b3-8c4d-4e9a-bb70-98124567abcd", 2088.00m),
            ReconciliationDateUtc = DateTime.UtcNow.AddDays(-1), CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "INITIAL_SEED"
        };

        dbContext.YardManeuverInvoiceReconciliations.Add(recon1);
        await dbContext.SaveChangesAsync(ct);
}

    private static string GenerateHmacToken(string identifier, decimal amount) =>
        AuditDigestHelper.ComputeHexUpper($"{identifier}:{amount:F2}:{DateTime.UtcNow:yyyyMMdd}");
}
