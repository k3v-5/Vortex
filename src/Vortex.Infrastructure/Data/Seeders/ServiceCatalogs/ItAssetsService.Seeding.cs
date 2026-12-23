using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService
{
    private async Task EnsureSeedDataAsync(int companyId, CancellationToken ct)
    {
        var hasTypes = await _dbContext.ComputerTypes.AnyAsync(t => t.CompanyId == companyId && !t.IsDeleted, ct);
        if (hasTypes) return;

        var portatil = new ComputerType { CompanyId = companyId, Code = "PORTATIL", Description = "Equipo Portátil / Laptop Ejecutiva", IsActive = true, CreatedBy = "SYSTEM" };
        var escritorio = new ComputerType { CompanyId = companyId, Code = "ESCRITORIO", Description = "Estación de Trabajo / Desktop", IsActive = true, CreatedBy = "SYSTEM" };
        var servidor = new ComputerType { CompanyId = companyId, Code = "SERVIDOR", Description = "Servidor de Rack / Virtual Host", IsActive = true, CreatedBy = "SYSTEM" };
        var terminalMovil = new ComputerType { CompanyId = companyId, Code = "TERMINAL_MOVIL", Description = "Terminal Portátil de Patio / Lector QR", IsActive = true, CreatedBy = "SYSTEM" };
        var tablet = new ComputerType { CompanyId = companyId, Code = "TABLET_RUGERIZADA", Description = "Tablet Rugerizada para Cabina", IsActive = true, CreatedBy = "SYSTEM" };

        _dbContext.ComputerTypes.AddRange(portatil, escritorio, servidor, terminalMovil, tablet);
        await _dbContext.SaveChangesAsync(ct);

        var asset1 = new ComputerAsset
        {
            CompanyId = companyId,
            SerialNumber = "DELL-LAT-7430-01",
            Brand = "Dell",
            Model = "Latitude 7430",
            Processor = "Intel Core i7-1265U",
            RamGb = 16,
            CommercialValue = 28500.00m,
            Vendor = "Dell México S.A. de C.V.",
            PurchaseDate = DateTime.UtcNow.AddMonths(-10),
            Status = "ASIGNADO",
            Hostname = "MTY-LAP-IT-001",
            OperatingSystem = "Windows 11 Pro 64-bit",
            WarrantyExpirationDate = DateTime.UtcNow.AddMonths(26),
            ComputerTypeId = portatil.Id,
            CreatedBy = "SYSTEM"
        };

        var asset2 = new ComputerAsset
        {
            CompanyId = companyId,
            SerialNumber = "LEN-T14-GEN3-02",
            Brand = "Lenovo",
            Model = "ThinkPad T14 Gen 3",
            Processor = "AMD Ryzen 7 PRO 6850U",
            RamGb = 32,
            CommercialValue = 31200.00m,
            Vendor = "Lenovo Enterprise Direct",
            PurchaseDate = DateTime.UtcNow.AddMonths(-6),
            Status = "ACTIVO",
            Hostname = "MTY-LAP-LOG-002",
            OperatingSystem = "Windows 11 Pro 64-bit",
            WarrantyExpirationDate = DateTime.UtcNow.AddMonths(30),
            ComputerTypeId = portatil.Id,
            CreatedBy = "SYSTEM"
        };

        var asset3 = new ComputerAsset
        {
            CompanyId = companyId,
            SerialNumber = "HP-Z4-G5-WRK-03",
            Brand = "HP",
            Model = "Z4 G5 Workstation",
            Processor = "Intel Xeon W5-2455X",
            RamGb = 64,
            CommercialValue = 68900.00m,
            Vendor = "Hewlett Packard Enterprise",
            PurchaseDate = DateTime.UtcNow.AddMonths(-14),
            Status = "ACTIVO",
            Hostname = "SRV-DESP-001",
            OperatingSystem = "Windows Server 2022 Standard",
            WarrantyExpirationDate = DateTime.UtcNow.AddMonths(22),
            ComputerTypeId = servidor.Id,
            CreatedBy = "SYSTEM"
        };

        _dbContext.ComputerAssets.AddRange(asset1, asset2, asset3);
        await _dbContext.SaveChangesAsync(ct);

        var acc1 = new ComputerAccessory { CompanyId = companyId, AccessoryType = "MONITOR", Brand = "Dell", Model = "P2422H 24'' FHD", SerialNumber = "MON-DEL-9841", Status = "DISPONIBLE", CommercialValue = 4200.00m, CreatedBy = "SYSTEM" };
        var acc2 = new ComputerAccessory { CompanyId = companyId, AccessoryType = "DOCKING_STATION", Brand = "Dell", Model = "WD19S USB-C", SerialNumber = "DCK-DEL-1102", Status = "DISPONIBLE", CommercialValue = 5400.00m, CreatedBy = "SYSTEM" };
        var acc3 = new ComputerAccessory { CompanyId = companyId, AccessoryType = "DIADEMA", Brand = "Jabra", Model = "Evolve 40 Stereo USB", SerialNumber = "JAB-EV40-771", Status = "DISPONIBLE", CommercialValue = 1850.00m, CreatedBy = "SYSTEM" };

        _dbContext.ComputerAccessories.AddRange(acc1, acc2, acc3);

        var assign1 = new ComputerAssignment
        {
            CompanyId = companyId,
            WorkerId = 101,
            WorkerName = "Lic. Carlos Méndez Treviño",
            ComputerAssetId = asset1.Id,
            AssignmentDate = DateTime.UtcNow.AddMonths(-3),
            Observations = "Equipo entregado en caja original con cargador Type-C y funda ejecutiva.",
            IsAssignedToThirdParty = false,
            Status = "ACTIVA",
            SignedResponsibilityToken = "VTX-RESP-TOKEN-2026-001",
            CreatedBy = "SYSTEM"
        };
        _dbContext.ComputerAssignments.Add(assign1);

        var vTech1 = new VehicleTechAccessory
        {
            CompanyId = companyId,
            UnitId = 1,
            UnitCode = "TR-101",
            AccessoryType = "GPS_TRACKER",
            SerialNumber = "GEO-TRK-4G-9921",
            ImeiOrMacAddress = "864201048591024",
            InstallationDate = DateTime.UtcNow.AddMonths(-5),
            Status = "OPERATIVO",
            CreatedBy = "SYSTEM"
        };
        var vTech2 = new VehicleTechAccessory
        {
            CompanyId = companyId,
            UnitId = 2,
            UnitCode = "TR-102",
            AccessoryType = "DASHCAM_DOBLE_LENTE",
            SerialNumber = "CAM-AI-DUAL-7712",
            ImeiOrMacAddress = "864201048591088",
            InstallationDate = DateTime.UtcNow.AddMonths(-2),
            Status = "OPERATIVO",
            CreatedBy = "SYSTEM"
        };
        _dbContext.VehicleTechAccessories.AddRange(vTech1, vTech2);

        var inv1 = new AssetInvoiceRecord
        {
            CompanyId = companyId,
            InvoiceFolio = "F-DELL-8831",
            SatCfdiUuid = "B8A31D82-5509-4E61-A712-4C9830EFA111",
            VendorRfc = "DME920409ABC",
            VendorName = "Dell México S.A. de C.V.",
            TotalAmountMxn = 128600.00m,
            DepreciationYears = 3,
            AcquisitionDate = DateTime.UtcNow.AddMonths(-10),
            Status = "VIGENTE",
            CreatedBy = "SYSTEM"
        };
        _dbContext.AssetInvoiceRecords.Add(inv1);

        var token1 = new SystemSecurityToken
        {
            CompanyId = companyId,
            TokenKey = "VTX-SEC-LIQ-2026-99A1",
            WorkerId = 101,
            Purpose = "AUTORIZACION_LIQUIDACION",
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddHours(2),
            IsRevoked = false,
            HmacSignature = "A1F8C9E7B620485D10882194CAEF883190B427D6F188E021",
            CreatedBy = "SYSTEM"
        };
        _dbContext.SystemSecurityTokens.Add(token1);

        await _dbContext.SaveChangesAsync(ct);
    }
}
