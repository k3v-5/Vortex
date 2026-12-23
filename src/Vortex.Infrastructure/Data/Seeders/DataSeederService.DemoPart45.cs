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
    private async Task SeedDemoPart45Async(CancellationToken cancellationToken)
    {

        var f48Tmpl1 = new SafetyChecklistTemplate
        {
            CompanyId = 1,
            TemplateCode = "CHK-TMPL-TRACTO",
            TemplateName = "Checklist Físico-Mecánico 360° Tractocamión Físico-Mecánica-SCT",
            VehicleType = "TRACTOCAMION",
            Version = "v2.1",
            IsActive = true,
            TotalCheckpoints = 25,
            MandatoryCheckpoints = 20,
            TemplateSchemaJson = "[{\"id\":\"chk-1\",\"name\":\"Frenos de aire y compresor\",\"category\":\"FRENOS\"},{\"id\":\"chk-2\",\"name\":\"Presión de inflado y estado de neumáticos\",\"category\":\"LLANTAS\"}]"
        };

        var f48Tmpl2 = new SafetyChecklistTemplate
        {
            CompanyId = 2,
            TemplateCode = "CHK-TMPL-REMOLQUE-VTXSEC",
            TemplateName = "Checklist de Seguridad Seguridad 17 Puntos Remolque",
            VehicleType = "REMOLQUE_CAJA_SECA",
            Version = "v3.0",
            IsActive = true,
            TotalCheckpoints = 17,
            MandatoryCheckpoints = 17,
            TemplateSchemaJson = "[{\"id\":\"ctpat-1\",\"name\":\"Inspección de parachoques delantero\"},{\"id\":\"ctpat-2\",\"name\":\"Verificación de perno rey (King Pin)\"}]"
        };

        var f48Eq1 = new VehicleSafetyEquipmentCatalog
        {
            CompanyId = 1,
            EquipmentCode = "EQ-EXT-01",
            EquipmentName = "Extintor PQS 6kg con manómetro y marchamo vigente",
            Category = "CONTRA_INCENDIO",
            IsMandatoryForDispatch = true,
            StandardQuantityRequired = 1,
            RequiresExpirationDate = true,
            NormativeReference = "Físico-Mecánica-SCT",
            IsActive = true,
            Notes = "Recarga vigente obligatoria cada 12 meses conforme a NOM-154-SCFI."
        };

        var f48Eq2 = new VehicleSafetyEquipmentCatalog
        {
            CompanyId = 1,
            EquipmentCode = "EQ-TRI-02",
            EquipmentName = "Juego de 3 Triángulos Reflejantes de Emergencia",
            Category = "SENIALIZACION",
            IsMandatoryForDispatch = true,
            StandardQuantityRequired = 3,
            RequiresExpirationDate = false,
            NormativeReference = "Físico-Mecánica-SCT",
            IsActive = true,
            Notes = "Material reflejante de alta visibilidad para abanderamiento carretero."
        };

        var f48Eq3 = new VehicleSafetyEquipmentCatalog
        {
            CompanyId = 1,
            EquipmentCode = "EQ-CAL-03",
            EquipmentName = "Par de Calzas Metálicas Dentadas para Bloqueo de Ruedas",
            Category = "HERRAMIENTAS_CALZAS",
            IsMandatoryForDispatch = true,
            StandardQuantityRequired = 2,
            RequiresExpirationDate = false,
            NormativeReference = "Físico-Mecánica-SCT",
            IsActive = true,
            Notes = "Bloqueo obligatorio de ruedas durante carga y descarga en rampa."
        };

        var f48Eq4 = new VehicleSafetyEquipmentCatalog
        {
            CompanyId = 2,
            EquipmentCode = "EQ-HAZ-04",
            EquipmentName = "Kit de Contención de Derrames HazMat y Salchichas Absorbentes",
            Category = "HAZMAT_DERRAMES",
            IsMandatoryForDispatch = true,
            StandardQuantityRequired = 1,
            RequiresExpirationDate = false,
            NormativeReference = "DOT-FMCSA",
            IsActive = true,
            Notes = "Dotación mandatoria Seguridad / Green Fleet para unidades transfronterizas."
        };

        var f48Insp1 = new PreTripVehicleInspection
        {
            CompanyId = 1,
            InspectionFolio = "INSP-2026-00001",
            UnitId = 101,
            UnitEconomicNumber = "TRACTO-101",
            Trailer1Id = 301,
            Trailer1EconomicNumber = "REM-01",
            DriverId = 1,
            DriverFullName = "Juan Pérez González",
            InspectorId = 10,
            InspectorFullName = "Ing. Alberto Morales",
            InspectionYardCode = "PATIO-CENTRAL-MTY",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-2),
            OdometerKm = 120500,
            OverallStatusLamp = "VERDE_LIBERADO",
            DispatchReleaseApproved = true,
            RequiresWorkOrder = false,
            ExpirationDateUtc = DateTime.UtcNow.AddHours(22),
            Notes = "Inspección físico-mecánica 360° completada satisfactoriamente sin fallas críticas."
        };
        f48Insp1.Items.Add(new PreTripInspectionItem
        {
            CompanyId = 1,
            SystemCategory = "FRENOS_NEUMATICOS",
            ItemCode = "ITEM-FR-01",
            ItemDescription = "Frenos de servicio y estacionamiento (Presión > 90 PSI sin fuga)",
            IsApproved = true,
            Severity = "NINGUNA",
            OrderIndex = 1
        });
        f48Insp1.Items.Add(new PreTripInspectionItem
        {
            CompanyId = 1,
            SystemCategory = "DIRECCION",
            ItemCode = "ITEM-DIR-02",
            ItemDescription = "Juego de volante y terminales de dirección",
            IsApproved = true,
            Severity = "NINGUNA",
            OrderIndex = 2
        });
        f48Insp1.Items.Add(new PreTripInspectionItem
        {
            CompanyId = 1,
            SystemCategory = "LUCES_Y_SENIALIZACION",
            ItemCode = "ITEM-LUC-03",
            ItemDescription = "Faros principales altas/bajas, direccionales y luces de frenado",
            IsApproved = true,
            Severity = "NINGUNA",
            OrderIndex = 3
        });
        f48Insp1.Items.Add(new PreTripInspectionItem
        {
            CompanyId = 1,
            SystemCategory = "ENGANCHE_QUINTA_RUEDA",
            ItemCode = "ITEM-ENG-04",
            ItemDescription = "Traba de perno rey, plato de quinta rueda y líneas de aire espiral",
            IsApproved = true,
            Severity = "NINGUNA",
            OrderIndex = 4
        });

        var f48Insp2 = new PreTripVehicleInspection
        {
            CompanyId = 2,
            InspectionFolio = "INSP-2026-00002",
            UnitId = 201,
            UnitEconomicNumber = "TRACTO-201",
            Trailer1Id = 302,
            Trailer1EconomicNumber = "REM-CAJA-201",
            DriverId = 2,
            DriverFullName = "Carlos Mendoza Silva",
            InspectorId = 12,
            InspectorFullName = "Lic. Mariana Ramos Seguridad",
            InspectionYardCode = "PATIO-LAREDO-EXP",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-1),
            OdometerKm = 85200,
            OverallStatusLamp = "VERDE_LIBERADO",
            DispatchReleaseApproved = true,
            RequiresWorkOrder = false,
            ExpirationDateUtc = DateTime.UtcNow.AddHours(11),
            InspectorDigitalSignature = "SIG-INSP-RAMOS-99182",
            DriverDigitalSignature = "SIG-OPER-MENDOZA-44102",
            Notes = "Inspección Seguridad / Green Fleet con doble firma digital validada para cruce internacional."
        };
        f48Insp2.Items.Add(new PreTripInspectionItem
        {
            CompanyId = 2,
            SystemCategory = "FRENOS_NEUMATICOS",
            ItemCode = "ITEM-FR-01",
            ItemDescription = "Espesor de balatas de freno > 8.0mm y líneas neumáticas",
            IsApproved = true,
            Severity = "NINGUNA",
            OrderIndex = 1
        });
        f48Insp2.Items.Add(new PreTripInspectionItem
        {
            CompanyId = 2,
            SystemCategory = "LLANTAS_Y_RINES",
            ItemCode = "ITEM-LL-02",
            ItemDescription = "Neumáticos sin chipotes ni cortes, birlos completos con torque verificado",
            IsApproved = true,
            Severity = "NINGUNA",
            OrderIndex = 2
        });

        var f48Ctpat1 = new Security17PointInspection
        {
            CompanyId = 2,
            SecurityInspectionFolio = "VTXSEC-2026-00001",
            TrailerEconomicNumber = "REM-CAJA-201",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-1),
            InspectorName = "Lic. Mariana Ramos Seguridad",
            SecuritySealNumber = "ISO17712-BOLT-MX99281",
            SecuritySealIntact = true,
            FrontBumperOk = true,
            EngineCompartmentOk = true,
            TiresRimsOk = true,
            FloorUnderbodyOk = true,
            FuelTanksOk = true,
            CabInteriorOk = true,
            DoorsLocksMechanismsOk = true,
            FifthWheelOk = true,
            FrontWallOk = true,
            LeftSideOk = true,
            RightSideOk = true,
            RoofOk = true,
            InsideFloorOk = true,
            InsideCeilingOk = true,
            InsideWallsOk = true,
            KingPinOk = true,
            HiddenCompartmentsDetected = false,
            All17PointsPassed = true,
            InspectionVerdict = "LIBERADA_EXPORTACION",
            Notes = "Remolque certificado conforme a los 17 puntos de seguridad Seguridad con sello de perno ISO 17712 intacto."
        };

        var f48Checklist1 = new OperationalSafetyChecklist
        {
            CompanyId = 1,
            ChecklistFolio = "CHK-2026-00001",
            TemplateId = 1,
            UnitEconomicNumber = "TRACTO-101",
            DriverName = "Juan Pérez González",
            InspectorName = "Ing. Alberto Morales",
            ExecutionDateUtc = DateTime.UtcNow.AddHours(-2),
            PassedCheckpoints = 25,
            FailedCheckpoints = 0,
            ComplianceScore = 100.0m,
            ResultStatus = "APROBADO",
            InspectorSignature = "FIRMA_MORALES_INSP",
            DriverSignature = "FIRMA_PEREZ_OPER",
            ResponsesJson = "[{\"id\":\"chk-1\",\"status\":\"OK\"},{\"id\":\"chk-2\",\"status\":\"OK\"}]",
            Notes = "Checklist operativo matutino aprobado al 100%."
        };

        _context.SafetyChecklistTemplates.AddRange(f48Tmpl1, f48Tmpl2);
        await _context.SaveChangesAsync(cancellationToken);
        f48Checklist1.TemplateId = f48Tmpl1.Id;
        _context.VehicleSafetyEquipmentCatalogs.AddRange(f48Eq1, f48Eq2, f48Eq3, f48Eq4);
        _context.PreTripVehicleInspections.AddRange(f48Insp1, f48Insp2);
        _context.Security17PointInspections.Add(f48Ctpat1);
        _context.OperationalSafetyChecklists.Add(f48Checklist1);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
