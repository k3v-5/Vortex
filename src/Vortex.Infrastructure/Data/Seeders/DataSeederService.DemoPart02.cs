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
    private async Task SeedDemoPart02Async(CancellationToken cancellationToken)
    {

        var unit1 = new Unit(1, "T-101", "3AKJHHDR5LS982145", "65-AA-1B", "Kenworth T680", 2024, "TRACTOCAMION", 1)
        {
            Specification = new UnitSpecification
            {
                EngineBrand = "CUMMINS",
                EngineModel = "ISX15",
                EngineSerialNumber = "ISX-798124",
                SctVehicleConfiguration = "T3S2",
                GrossVehicleWeightKg = 48500m
            },
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-101",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(200),
                CargoInsuranceCompany = "GNP",
                CargoPolicyNumber = "POL-CARGA-101",
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(200),
                EnvironmentalInsuranceCompany = "CHUBB",
                EnvironmentalPolicyNumber = "POL-ENV-101",
                EnvironmentalPolicyExpiryDate = DateTime.UtcNow.AddDays(200)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00101",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(180),
                EnvironmentalInspectionExpiryDate = DateTime.UtcNow.AddDays(180)
            },
            Telemetry = new UnitTelemetry
            {
                GpsProvider = "OMNITRACS",
                GpsDeviceId = "GPS-T-101",
                CurrentOdometerKm = 124500m,
                LastPingAtUtc = DateTime.UtcNow
            }
        };

        var unit2 = new Unit(2, "T-102", "1FUJGLDR8ML782190", "72-BB-2C", "Freightliner Cascadia", 2023, "TRACTOCAMION", 1)
        {
            Specification = new UnitSpecification
            {
                EngineBrand = "DETROIT",
                EngineModel = "DD15",
                EngineSerialNumber = "DD15-442190",
                SctVehicleConfiguration = "T3S2",
                GrossVehicleWeightKg = 48500m
            },
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-102",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(5), 
                CargoInsuranceCompany = "GNP",
                CargoPolicyNumber = "POL-CARGA-102",
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(5)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00101",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(30)
            },
            Telemetry = new UnitTelemetry
            {
                GpsProvider = "SAMSARA",
                GpsDeviceId = "GPS-T-102",
                CurrentOdometerKm = 85400m,
                LastPingAtUtc = DateTime.UtcNow
            }
        };

        var unit3 = new Unit(3, "T-103", "4V4NC9EH2NN654321", "88-CC-3D", "Volvo VNL 760", 2025, "TRACTOCAMION", 1)
        {
            Specification = new UnitSpecification
            {
                EngineBrand = "VOLVO",
                EngineModel = "D13",
                EngineSerialNumber = "D13-654321",
                SctVehicleConfiguration = "T3S3",
                GrossVehicleWeightKg = 54000m
            },
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-103",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(-10), 
                CargoInsuranceCompany = "GNP",
                CargoPolicyNumber = "POL-CARGA-103",
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(-10)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00101",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(-15) 
            },
            Telemetry = new UnitTelemetry
            {
                GpsProvider = "ENCONTRAK",
                GpsDeviceId = "GPS-T-103",
                CurrentOdometerKm = 210000m,
                LastPingAtUtc = DateTime.UtcNow
            }
        };

        var unit4 = new Unit(4, "R-501", "1GRAA0625LS342111", "12-TY-5A", "Utility Caja Seca 53ft", 2023, "REMOLQUE", 1)
        {
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-R501",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(150)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00101",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(150)
            }
        };

        var unit5 = new Unit(5, "R-502", "1GRAA0625LS342112", "14-TY-5B", "Great Dane Caja Seca 53ft", 2024, "REMOLQUE", 1)
        {
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-R502",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(150)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00101",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(150)
            }
        };

        var unit6 = new Unit(6, "RL-201", "1FUJGLDR8ML999991", "99-RL-01", "Kenworth T680", 2025, "TRACTOCAMION", 2)
        {
            Specification = new UnitSpecification
            {
                EngineBrand = "CUMMINS",
                EngineModel = "X15",
                EngineSerialNumber = "X15-999991",
                SctVehicleConfiguration = "T3S2",
                GrossVehicleWeightKg = 48500m
            },
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-RL201",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(90),
                CargoInsuranceCompany = "GNP",
                CargoPolicyNumber = "POL-CARGA-RL201",
                CargoPolicyExpiryDate = DateTime.UtcNow.AddDays(90),
                EnvironmentalInsuranceCompany = "CHUBB",
                EnvironmentalPolicyNumber = "POL-ENV-RL201",
                EnvironmentalPolicyExpiryDate = DateTime.UtcNow.AddDays(90)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00202",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(90)
            },
            Telemetry = new UnitTelemetry
            {
                GpsProvider = "SAMSARA",
                GpsDeviceId = "GPS-RL-201",
                CurrentOdometerKm = 42000m,
                LastPingAtUtc = DateTime.UtcNow
            }
        };

        var unit7 = new Unit(7, "RL-202", "3AKJHHDR5LS999992", "99-RL-02", "Freightliner Cascadia", 2024, "TRACTOCAMION", 2)
        {
            Specification = new UnitSpecification
            {
                EngineBrand = "DETROIT",
                EngineModel = "DD15",
                EngineSerialNumber = "DD15-999992"
            },
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-RL202",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddDays(10) 
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-FED-00202",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddDays(10)
            }
        };

        var unit8 = new Unit(8, "VT-301", "3AKJHHDR5LS777771", "33-VT-01", "Kenworth T680 Next Gen", 2026, "TRACTOCAMION", 3)
        {
            Specification = new UnitSpecification
            {
                EngineBrand = "CUMMINS",
                EngineModel = "X15",
                EngineSerialNumber = "X15-777771",
                SctVehicleConfiguration = "T3S2",
                GrossVehicleWeightKg = 48500m
            },
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-VT301",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddYears(1),
                CargoInsuranceCompany = "GNP",
                CargoPolicyNumber = "POL-CARGA-VT301",
                CargoPolicyExpiryDate = DateTime.UtcNow.AddYears(1),
                EnvironmentalInsuranceCompany = "CHUBB",
                EnvironmentalPolicyNumber = "POL-ENV-VT301",
                EnvironmentalPolicyExpiryDate = DateTime.UtcNow.AddYears(1)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-TEST-00303",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddYears(1),
                EnvironmentalInspectionExpiryDate = DateTime.UtcNow.AddYears(1)
            },
            Telemetry = new UnitTelemetry
            {
                GpsProvider = "SAMSARA",
                GpsDeviceId = "GPS-VT-301",
                CurrentOdometerKm = 1500m,
                LastPingAtUtc = DateTime.UtcNow
            }
        };

        var unit9 = new Unit(9, "VT-R301", "1GRAA0625LS777772", "33-VR-01", "Utility Refrigerada 53ft", 2026, "REMOLQUE", 3)
        {
            Insurance = new UnitInsurance
            {
                CivilInsuranceCompany = "QUALITAS",
                CivilPolicyNumber = "POL-CIV-VTR301",
                CivilPolicyExpiryDate = DateTime.UtcNow.AddYears(1)
            },
            SctInspection = new UnitSctInspection
            {
                SctPermitNumber = "SCT-TEST-00303",
                MechanicalInspectionExpiryDate = DateTime.UtcNow.AddYears(1)
            }
        };
        _context.Units.AddRange(unit1, unit2, unit3, unit4, unit5, unit6, unit7, unit8, unit9);
    }
}

