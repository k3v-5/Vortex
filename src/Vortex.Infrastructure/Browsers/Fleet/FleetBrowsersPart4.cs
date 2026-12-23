using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "intercambios-caja-tir",
        Title = "Convenios de Intercambio de Remolques y Recibos TIR",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ContractFolio", "Folio TIR", "string", null, true, "center"),
        new BrowserColumnDto("InterchangeType", "Tipo Intercambio", "string", null, true, "center"),
        new BrowserColumnDto("BoxOwnerName", "Propietario / Carrier US", "string", null, true, "left"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("CtpatSecuritySealNumber1", "Sello Seguridad", "string", null, true, "center"),
        new BrowserColumnDto("PhysicalConditionAssessment", "Condición Física", "string", null, true, "center"),
        new BrowserColumnDto("DemurrageDaysIncurred", "Días Demora", "number", null, true, "right"),
        new BrowserColumnDto("DemurrageTotalChargedUsd", "Cobro Demora (USD)", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Remolque o Sello", "text"),
        new BrowserFilterDto("boxOwner", "Línea / Propietario", "text")
        }
        },
        storedProcedure: "stp_IntercambiosCaja_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "equipo-vehicular-permisionarios",
        Title = "Padrón de Tractocamiones, Remolques y Operadores Permisionarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("LicensePlate", "Placas Tractor", "string", null, true, "center"),
        new BrowserColumnDto("VehicleYear", "Año", "string", null, true, "center"),
        new BrowserColumnDto("VehicleConfiguration", "Configuración", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("DriverLicenseNumber", "Licencia Federal", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1Plate", "Placas Semirremolque", "string", null, true, "center"),
        new BrowserColumnDto("InsuranceCarrier", "Aseguradora", "string", null, true, "left"),
        new BrowserColumnDto("InsurancePolicyNumber", "Póliza", "string", null, true, "center"),
        new BrowserColumnDto("InsuranceExpirationDate", "Vencimiento Seguro", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Tractor, Placa u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_TeamAndUnidadAsignar_Propietario_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-asignados-permisionarios",
        Title = "Monitor de Viajes y Despacho a Flota Subcontratada",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssignmentFolio", "Folio Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Transportista Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("EquipmentEconomicNumber", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente Remitente", "string", null, true, "left"),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("AgreedFreightRate", "Flete Pactado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AdvanceFuelAmount", "Anticipo Diésel", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ScheduledDeparture", "Fecha Salida", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Permisionario o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_PedidosPendientesAsignarPermisionarios_List_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-expedientes-medicos",
        Title = "Expedientes Médicos, Exámenes Psicofísicos y Aptitud de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ExamFolio", "Folio Examen", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador / Empleado", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Age", "Edad", "number", null, true, "center"),
        new BrowserColumnDto("ExamType", "Tipo de Examen", "string", null, true, "center"),
        new BrowserColumnDto("ExamDateUtc", "Fecha Examen", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vigencia Hasta", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("SystolicBloodPressure", "P. Sistólica", "number", null, true, "right"),
        new BrowserColumnDto("DiastolicBloodPressure", "P. Diastólica", "number", null, true, "right"),
        new BrowserColumnDto("BodyMassIndex", "IMC", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MedicalFitnessResult", "Dictamen Aptitud", "string", null, true, "center"),
        new BrowserColumnDto("ExaminingPhysicianName", "Médico Dictaminador", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Médico", "text"),
        new BrowserFilterDto("status", "Dictamen Aptitud", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_HistorialMedico_Reporte_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-general-telefonia",
        Title = "Auditoría General de Telefonía Móvil, Chips, Equipos y Asignaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssignmentFolio", "Folio Asignación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador / Empleado", "string", null, true, "left"),
        new BrowserColumnDto("DeviceModelAndImei", "Dispositivo (Marca/Modelo/IMEI)", "string", null, true, "left"),
        new BrowserColumnDto("SimChipPhoneNumber", "Línea Celular (10 dígitos)", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentDateUtc", "Fecha Asignación", "date", null, true, "center"),
        new BrowserColumnDto("ReturnDateUtc", "Fecha Devolución", "date", null, true, "center"),
        new BrowserColumnDto("ReturnCondition", "Condición", "string", null, true, "center"),
        new BrowserColumnDto("DeductionAmountPayroll", "Deducción Nómina", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Asignación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Telefonia_Reporte_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-asignaciones-telefonia",
        Title = "Bitácora Transaccional de Asignaciones y Resguardos de Telefonía",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssignmentFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Empleado / Operador", "string", null, true, "left"),
        new BrowserColumnDto("SimChipPhoneNumber", "Línea", "string", null, true, "center"),
        new BrowserColumnDto("DeviceModelAndImei", "Dispositivo", "string", null, true, "left"),
        new BrowserColumnDto("AssignmentDateUtc", "Fecha Asignación", "date", null, true, "center"),
        new BrowserColumnDto("DigitalBailmentToken", "Token Resguardo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Folio o Nombre", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Telefonia_Asignacion_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-llantas-montadas",
        Title = "Reporte de Neumáticos Montados en Unidades y Remolques",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MountingFolio", "Folio Montaje", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad / Remolque", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición Eje", "string", null, true, "center"),
        new BrowserColumnDto("AxleType", "Tipo Eje", "string", null, true, "center"),
        new BrowserColumnDto("MountingDateUtc", "Fecha Montaje", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("MountingOdometerKm", "Odómetro (km)", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("MountingTreadDepthMm", "Profundidad (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("TechnicianName", "Técnico Montador", "string", null, true, "left"),
        new BrowserColumnDto("CalibratedTorqueFootPounds", "Torque (lb-ft)", "number", "0.0 lb-ft", true, "right"),
        new BrowserColumnDto("TorqueWrenchSerial", "Serie Torquímetro", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("UnitEconomicNumber", "Económico Unidad", "text"),
        new BrowserFilterDto("IsActive", "Solo Activos", "boolean", DefaultValue: "true")
        }
        },
        storedProcedure: "stp_ReporteLlantasMontadas_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-inspeccion-milimetrica",
        Title = "Bitácora de Inspecciones Milimétricas y Telemetría TPMS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InspectionFolio", "Folio Inspección", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("InspectorTechnicianName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("InspectionYardCode", "Patio", "string", null, true, "center"),
        new BrowserColumnDto("OuterShoulderDepthMm", "Hombro Ext (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("CenterTreadDepthMm", "Centro (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("InnerShoulderDepthMm", "Hombro Int (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("AverageTreadDepthMm", "Promedio (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("TpmsMeasuredPressurePsi", "Presión (PSI)", "number", "0.0 PSI", true, "right"),
        new BrowserColumnDto("WearStatusLamp", "Semáforo", "string", null, true, "center"),
        new BrowserColumnDto("IrregularWearType", "Desgaste Irregular", "string", null, true, "center"),
        new BrowserColumnDto("RequiresImmediateDismount", "Desmonte Inmediato", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("WearStatusLamp", "Semáforo Desgaste", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RequiresImmediateDismount", "Desmonte Inmediato", "boolean")
        }
        },
        storedProcedure: "stp_InspeccionMilimetricaLlantas_SelectBrowser"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-inspecciones-previa-viaje",
        Title = "Bitácora de Inspecciones Físico-Mecánicas Pre-Viaje (Físico-Mecánica-SCT)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InspectionFolio", "Folio Inspección", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1EconomicNumber", "Remolque 1", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("InspectorFullName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("OdometerKm", "Odómetro (km)", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("OverallStatusLamp", "Semáforo", "string", null, true, "center"),
        new BrowserColumnDto("DispatchReleaseApproved", "Despacho Autorizado", "boolean", null, true, "center"),
        new BrowserColumnDto("GeneratedWorkOrderFolio", "Orden Taller", "string", null, true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vigencia Hasta", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("OverallStatusLamp", "Semáforo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("DispatchReleaseApproved", "Despacho Autorizado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_InspeccionUnidadesPreviaViaje_List"
        );
    }
}
