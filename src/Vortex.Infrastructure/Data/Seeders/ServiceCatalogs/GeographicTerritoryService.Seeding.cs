using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeographicTerritoryService
{
    private async Task EnsureSeedDataAsync(int companyId, CancellationToken ct)
    {
        if (await _dbContext.Countries.AnyAsync(c => c.CompanyId == companyId, ct))
            return;

        var mexico = new CountryRecord
        {
            CompanyId = companyId,
            Code = "MEX",
            Iso2Code = "MX",
            Name = "México",
            Continent = "AMERICA",
            PhonePrefix = "+52",
            CurrencyCode = "MXN",
            IsActive = true
        };
        var usa = new CountryRecord
        {
            CompanyId = companyId,
            Code = "USA",
            Iso2Code = "US",
            Name = "Estados Unidos de América",
            Continent = "AMERICA",
            PhonePrefix = "+1",
            CurrencyCode = "USD",
            IsActive = true
        };
        var canada = new CountryRecord
        {
            CompanyId = companyId,
            Code = "CAN",
            Iso2Code = "CA",
            Name = "Canadá",
            Continent = "AMERICA",
            PhonePrefix = "+1",
            CurrencyCode = "CAD",
            IsActive = true
        };

        _dbContext.Countries.AddRange(mexico, usa, canada);
        await _dbContext.SaveChangesAsync(ct);

        var nle = new StateProvinceRecord
        {
            CompanyId = companyId,
            CountryId = mexico.Id,
            CountryCode = "MEX",
            SatStateCode = "NLE",
            Name = "Nuevo León",
            NissanCode = "NL",
            CapitalCity = "Monterrey",
            IsActive = true
        };
        var tam = new StateProvinceRecord
        {
            CompanyId = companyId,
            CountryId = mexico.Id,
            CountryCode = "MEX",
            SatStateCode = "TAM",
            Name = "Tamaulipas",
            NissanCode = "TM",
            CapitalCity = "Ciudad Victoria",
            IsActive = true
        };
        var coa = new StateProvinceRecord
        {
            CompanyId = companyId,
            CountryId = mexico.Id,
            CountryCode = "MEX",
            SatStateCode = "COA",
            Name = "Coahuila de Zaragoza",
            NissanCode = "CO",
            CapitalCity = "Saltillo",
            IsActive = true
        };
        var jal = new StateProvinceRecord
        {
            CompanyId = companyId,
            CountryId = mexico.Id,
            CountryCode = "MEX",
            SatStateCode = "JAL",
            Name = "Jalisco",
            NissanCode = "JA",
            CapitalCity = "Guadalajara",
            IsActive = true
        };
        var cmx = new StateProvinceRecord
        {
            CompanyId = companyId,
            CountryId = mexico.Id,
            CountryCode = "MEX",
            SatStateCode = "CMX",
            Name = "Ciudad de México",
            NissanCode = "DF",
            CapitalCity = "Ciudad de México",
            IsActive = true
        };

        _dbContext.StateProvinces.AddRange(nle, tam, coa, jal, cmx);
        await _dbContext.SaveChangesAsync(ct);

        var mty = new MunicipalityRecord
        {
            CompanyId = companyId,
            StateProvinceId = nle.Id,
            StateProvinceCode = "NLE",
            SatMunicipalityCode = "039",
            InegiCode = "19039",
            Name = "Monterrey",
            IsActive = true
        };
        var spgg = new MunicipalityRecord
        {
            CompanyId = companyId,
            StateProvinceId = nle.Id,
            StateProvinceCode = "NLE",
            SatMunicipalityCode = "019",
            InegiCode = "19019",
            Name = "San Pedro Garza García",
            IsActive = true
        };
        var nld = new MunicipalityRecord
        {
            CompanyId = companyId,
            StateProvinceId = tam.Id,
            StateProvinceCode = "TAM",
            SatMunicipalityCode = "027",
            InegiCode = "28027",
            Name = "Nuevo Laredo",
            IsActive = true
        };
        var rey = new MunicipalityRecord
        {
            CompanyId = companyId,
            StateProvinceId = tam.Id,
            StateProvinceCode = "TAM",
            SatMunicipalityCode = "032",
            InegiCode = "28032",
            Name = "Reynosa",
            IsActive = true
        };
        var slt = new MunicipalityRecord
        {
            CompanyId = companyId,
            StateProvinceId = coa.Id,
            StateProvinceCode = "COA",
            SatMunicipalityCode = "030",
            InegiCode = "05030",
            Name = "Saltillo",
            IsActive = true
        };

        _dbContext.Municipalities.AddRange(mty, spgg, nld, rey, slt);
        await _dbContext.SaveChangesAsync(ct);

        var cp64000 = new PostalCodeSettlementRecord
        {
            CompanyId = companyId,
            MunicipalityId = mty.Id,
            StateProvinceCode = "NLE",
            PostalCode = "64000",
            SettlementName = "Centro de Monterrey",
            SettlementType = "COLONIA",
            ZoneType = "URBANO",
            SatColoniaCode = "0001",
            IsActive = true
        };
        var cp64060 = new PostalCodeSettlementRecord
        {
            CompanyId = companyId,
            MunicipalityId = mty.Id,
            StateProvinceCode = "NLE",
            PostalCode = "64060",
            SettlementName = "Obispado",
            SettlementType = "COLONIA",
            ZoneType = "URBANO",
            SatColoniaCode = "0015",
            IsActive = true
        };
        var cp88000 = new PostalCodeSettlementRecord
        {
            CompanyId = companyId,
            MunicipalityId = nld.Id,
            StateProvinceCode = "TAM",
            PostalCode = "88000",
            SettlementName = "Sector Aduana / Centro",
            SettlementType = "COLONIA",
            ZoneType = "URBANO",
            SatColoniaCode = "0002",
            IsActive = true
        };
        var cp25000 = new PostalCodeSettlementRecord
        {
            CompanyId = companyId,
            MunicipalityId = slt.Id,
            StateProvinceCode = "COA",
            PostalCode = "25000",
            SettlementName = "Zona Centro Saltillo",
            SettlementType = "COLONIA",
            ZoneType = "URBANO",
            SatColoniaCode = "0003",
            IsActive = true
        };

        _dbContext.PostalCodeSettlements.AddRange(cp64000, cp64060, cp88000, cp25000);

        var corrNafta = new LogisticsCorridorRecord
        {
            CompanyId = companyId,
            Code = "CORR-NAFTA-01",
            Name = "Corredor Industrial NAFTA (Monterrey - Nuevo Laredo / Laredo TX)",
            OriginHub = "Hub Logístico Monterrey Norte",
            DestinationHub = "Garita Puente III Comercio Mundial",
            HighwayClassification = "ET4",
            DistanceKm = 224.5m,
            EstimatedTollCostMxn = 685.00m,
            MaxSpeedKmh = 95,
            IsHazmatPermitted = true,
            AllowsDoubleArticulatedFull = true,
            RequiresExecutiveSwitchApproval = true,
            IsActive = true
        };
        var corrBajio = new LogisticsCorridorRecord
        {
            CompanyId = companyId,
            Code = "CORR-BAJIO-02",
            Name = "Corredor Central Automotriz (Monterrey - Saltillo - Querétaro)",
            OriginHub = "Hub Logístico Monterrey Sur",
            DestinationHub = "Parque Industrial Bernardo Quintana QRO",
            HighwayClassification = "ET4",
            DistanceKm = 645.0m,
            EstimatedTollCostMxn = 1420.00m,
            MaxSpeedKmh = 90,
            IsHazmatPermitted = true,
            AllowsDoubleArticulatedFull = true,
            RequiresExecutiveSwitchApproval = false,
            IsActive = true
        };

        _dbContext.LogisticsCorridors.AddRange(corrNafta, corrBajio);

        var sueloAsfalto = new SoilTerrainTypeRecord
        {
            CompanyId = companyId,
            Code = "SUELO-ASFALTO-ET",
            Description = "Autopista de Cuota Asfalto Alta Densidad Tipo ET",
            TerrainCategory = "PAVED_HIGHWAY",
            RollingResistanceFactor = 1.0m,
            TireWearImpactFactor = 1.0m,
            RequiresAllTerrainTractor = false,
            IsActive = true
        };
        var sueloTerraceria = new SoilTerrainTypeRecord
        {
            CompanyId = companyId,
            Code = "SUELO-TERRACERIA-AGRO",
            Description = "Camino Rural Terracería / Grava Compactada y Minas",
            TerrainCategory = "ROUGH_DIRT",
            RollingResistanceFactor = 1.35m,
            TireWearImpactFactor = 2.10m,
            RequiresAllTerrainTractor = true,
            IsActive = true
        };

        _dbContext.SoilTerrainTypes.AddRange(sueloAsfalto, sueloTerraceria);

        var coordPatioMty = new GeographicCoordinatesRecord
        {
            CompanyId = companyId,
            EntityType = "TERMINAL_YARD",
            EntityReference = "PATIO-MTY-CENTRAL",
            Latitude = 25.7289m,
            Longitude = -100.3125m,
            AltitudeMeters = 540.0m,
            GeocodingSource = "GPS_DEVICE",
            ReverseGeocodeAddress = "Av. Manuel L. Barragán 1200, San Nicolás de los Garza, N.L.",
            AccuracyRadiusMeters = 25,
            IsVerified = true,
            VerifiedAtUtc = DateTime.UtcNow,
            VerifiedBy = "GEOMAP_ENGINE",
            IsActive = true
        };
        var coordPuenteNld = new GeographicCoordinatesRecord
        {
            CompanyId = companyId,
            EntityType = "CHECKPOINT",
            EntityReference = "PUENTE-III-COMERCIO-MUNDIAL",
            Latitude = 27.5958m,
            Longitude = -99.5389m,
            AltitudeMeters = 135.0m,
            GeocodingSource = "GPS_DEVICE",
            ReverseGeocodeAddress = "Carretera Piedras Negras Km 12.5, Nuevo Laredo, Tamps.",
            AccuracyRadiusMeters = 15,
            IsVerified = true,
            VerifiedAtUtc = DateTime.UtcNow,
            VerifiedBy = "ADUANA_MONITOR",
            IsActive = true
        };

        _dbContext.GeographicCoordinates.AddRange(coordPatioMty, coordPuenteNld);

        var dirMatriz = new GeographicAddressRecord
        {
            CompanyId = companyId,
            TargetEntity = "TERMINAL_YARD",
            TargetEntityId = 1,
            Street = "Av. de la Industria Logística",
            ExteriorNumber = "4500",
            InteriorNumber = "Edif. A",
            PostalCode = "64000",
            SettlementName = "Parque Industrial Monterrey",
            MunicipalityName = "Monterrey",
            StateProvinceName = "Nuevo León",
            CountryCode = "MEX",
            Latitude = 25.7289m,
            Longitude = -100.3125m,
            AddressType = "DELIVERY_CHECKPOINT",
            DeliveryAccessNotes = "Entrada por Caseta 1 para unidades articuladas Full.",
            IsActive = true
        };

        _dbContext.GeographicAddresses.Add(dirMatriz);

        await _dbContext.SaveChangesAsync(ct);
    }
}
