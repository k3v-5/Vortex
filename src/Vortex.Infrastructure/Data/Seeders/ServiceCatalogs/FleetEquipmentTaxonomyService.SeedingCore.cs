using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetEquipmentTaxonomyService
{
    public async Task EnsureSeedDataAsync(int companyId, CancellationToken ct = default)
    {
        if (await _dbContext.EquipmentManufacturers.AnyAsync(m => m.CompanyId == companyId, ct))
            return;

        _logger.LogInformation("Sembrando taxonomía maestra de flota para empresa {CompanyId}", companyId);

        var m1 = new EquipmentManufacturer
        {
            CompanyId = companyId,
            Code = "KENWORTH",
            Name = "Kenworth Mexicana S.A. de C.V. (PACCAR)",
            CountryOfOrigin = "MEX",
            Category = "OEM_TRUCKS",
            TaxId = "KME700101XYZ",
            ContactEmail = "soporte.flota@kenworth.com.mx",
            SupportPhone = "+52 (686) 562-8000",
            WebsiteUrl = "https://www.kenworthmexicana.com",
            IsActive = true,
            RequiresCertifiedTechnicians = true,
            HasDirectWarrantyChannel = true,
            Notes = "Fabricante líder de tractocamiones clase 8 ensamblados en Mexicali, B.C.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var m2 = new EquipmentManufacturer
        {
            CompanyId = companyId,
            Code = "FREIGHTLINER",
            Name = "Daimler Truck México S. de R.L. de C.V.",
            CountryOfOrigin = "MEX",
            Category = "OEM_TRUCKS",
            TaxId = "DTM950512KL1",
            ContactEmail = "servicio.clientes@daimlertruck.com",
            SupportPhone = "+52 (55) 4155-2000",
            WebsiteUrl = "https://freightliner.com.mx",
            IsActive = true,
            RequiresCertifiedTechnicians = true,
            HasDirectWarrantyChannel = true,
            Notes = "Planta de ensamble en Saltillo y Santiago Tianguistenco.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var m3 = new EquipmentManufacturer
        {
            CompanyId = companyId,
            Code = "GREAT_DANE",
            Name = "Great Dane Trailers México",
            CountryOfOrigin = "USA",
            Category = "OEM_TRAILERS",
            TaxId = "GDT020315TR8",
            ContactEmail = "ventas@greatdanetrailers.com",
            SupportPhone = "+1 (877) 369-3263",
            WebsiteUrl = "https://greatdane.com",
            IsActive = true,
            RequiresCertifiedTechnicians = false,
            HasDirectWarrantyChannel = true,
            Notes = "Semirremolques cajas secas y refrigeradas de alta resistencia estructural.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var m4 = new EquipmentManufacturer
        {
            CompanyId = companyId,
            Code = "CUMMINS",
            Name = "Cummins Grupo Industrial de Motores S. de R.L.",
            CountryOfOrigin = "MEX",
            Category = "TIER1_POWERTRAIN",
            TaxId = "CGI800808MM4",
            ContactEmail = "soporte.motores@cummins.com",
            SupportPhone = "+52 (444) 870-0100",
            WebsiteUrl = "https://www.cummins.com/es/mx",
            IsActive = true,
            RequiresCertifiedTechnicians = true,
            HasDirectWarrantyChannel = true,
            Notes = "Planta San Luis Potosí. Motores diésel para aplicaciones pesadas.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentManufacturers.AddRangeAsync(new[] { m1, m2, m3, m4 }, ct);
        await _dbContext.SaveChangesAsync(ct);

        var b1 = new EquipmentBrand
        {
            CompanyId = companyId,
            ManufacturerId = m1.Id,
            Code = "KW",
            Name = "Kenworth",
            Segment = "CLASS_8_HEAVY",
            Description = "Tractocamiones pesados de larga distancia y vocacionales.",
            IsOemApproved = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var b2 = new EquipmentBrand
        {
            CompanyId = companyId,
            ManufacturerId = m2.Id,
            Code = "FL",
            Name = "Freightliner",
            Segment = "CLASS_8_HEAVY",
            Description = "Tractocamiones de alta eficiencia aerodinámica y tecnología Detroit.",
            IsOemApproved = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var b3 = new EquipmentBrand
        {
            CompanyId = companyId,
            ManufacturerId = m3.Id,
            Code = "GD",
            Name = "Great Dane",
            Segment = "DRY_VAN",
            Description = "Cajas secas Champion y refrigeradas Everest 53 pies.",
            IsOemApproved = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var b4 = new EquipmentBrand
        {
            CompanyId = companyId,
            ManufacturerId = m4.Id,
            Code = "CUMMINS_ISX",
            Name = "Cummins X15 / ISX",
            Segment = "POWERTRAIN",
            Description = "Tren motriz diésel turboalimentado de 450 a 565 HP.",
            IsOemApproved = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentBrands.AddRangeAsync(new[] { b1, b2, b3, b4 }, ct);
        await _dbContext.SaveChangesAsync(ct);

        var mod1 = new VehicleModel
        {
            CompanyId = companyId,
            BrandId = b1.Id,
            ModelCode = "T680-NEXTGEN",
            CommercialName = "Kenworth T680 Next Gen 76\" High Roof",
            VehicleCategory = "TRACTOCAMION",
            DefaultEngine = "PACCAR MX-13 455HP",
            AxleConfiguration = "6X4",
            GrossVehicleWeightRatingKg = 36287m,
            FuelType = "DIESEL",
            ExpectedLifespanKm = 1600000,
            DefaultPreventiveMaintenanceKm = 40000,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var mod2 = new VehicleModel
        {
            CompanyId = companyId,
            BrandId = b2.Id,
            ModelCode = "CASCADIA-126",
            CommercialName = "Freightliner Cascadia 126 SleeperCab",
            VehicleCategory = "TRACTOCAMION",
            DefaultEngine = "Detroit DD15 Gen 5 455HP",
            AxleConfiguration = "6X4",
            GrossVehicleWeightRatingKg = 36287m,
            FuelType = "DIESEL",
            ExpectedLifespanKm = 1600000,
            DefaultPreventiveMaintenanceKm = 45000,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var mod3 = new VehicleModel
        {
            CompanyId = companyId,
            BrandId = b3.Id,
            ModelCode = "CHAMPION-53",
            CommercialName = "Great Dane Champion CP Dry Van 53ft",
            VehicleCategory = "REMOLQUE_CAJA_SECA",
            DefaultEngine = "N/A - Remolque Arrastre",
            AxleConfiguration = "2 Ejes Deslizables",
            GrossVehicleWeightRatingKg = 30000m,
            FuelType = "NO_APLICA",
            ExpectedLifespanKm = 1200000,
            DefaultPreventiveMaintenanceKm = 30000,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.VehicleModels.AddRangeAsync(new[] { mod1, mod2, mod3 }, ct);
        await _dbContext.SaveChangesAsync(ct);

        var f1 = new ProductFamily
        {
            CompanyId = companyId,
            Code = "FAM-MOTOR",
            Name = "Componentes de Motor y Turboalimentación",
            ClassificationGroup = "MOTOR",
            SatExpenseClassification = "501",
            AccountingAccountCode = "5.1.03.01",
            DefaultCostCenter = "CC-TALLER-MEC",
            RequiresBatchOrSerialNumber = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var f2 = new ProductFamily
        {
            CompanyId = companyId,
            Code = "FAM-FRENOS",
            Name = "Sistema Neumático de Frenos y Balatas",
            ClassificationGroup = "FRENOS",
            SatExpenseClassification = "501",
            AccountingAccountCode = "5.1.03.02",
            DefaultCostCenter = "CC-TALLER-MEC",
            RequiresBatchOrSerialNumber = false,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var f3 = new ProductFamily
        {
            CompanyId = companyId,
            Code = "FAM-LLANTAS",
            Name = "Neumáticos Radiales y Ruedas de Tracción",
            ClassificationGroup = "LLANTAS",
            SatExpenseClassification = "501",
            AccountingAccountCode = "5.1.03.05",
            DefaultCostCenter = "CC-LLANTERA",
            RequiresBatchOrSerialNumber = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var f4 = new ProductFamily
        {
            CompanyId = companyId,
            Code = "FAM-LUBRICANTES",
            Name = "Aceites de Motor Sintéticos, Grasas y Refrigerantes",
            ClassificationGroup = "LUBRICANTES_QUIMICOS",
            SatExpenseClassification = "501",
            AccountingAccountCode = "5.1.03.06",
            DefaultCostCenter = "CC-TALLER-MEC",
            RequiresBatchOrSerialNumber = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.ProductFamilies.AddRangeAsync(new[] { f1, f2, f3, f4 }, ct);
        await _dbContext.SaveChangesAsync(ct);

        await SeedAdvancedTaxonomyAsync(companyId, mod1, mod2, f1, ct);
    }
}
