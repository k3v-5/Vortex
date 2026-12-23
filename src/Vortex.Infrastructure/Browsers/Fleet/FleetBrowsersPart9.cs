using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart9
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-inspecciones-frenos-aire",
        Title = "Inspección Físico-Mecánica de Frenos de Aire (FMVSS 121 / Físico-Mecánica)",
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Insp.", "string", null, true, "center"),
        new BrowserColumnDto("TrailerNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDate", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left"),
        new BrowserColumnDto("StrokeMeasurementMmAxle1", "Carrera Eje 1 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("StrokeMeasurementMmAxle2", "Carrera Eje 2 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LiningThicknessMmAxle1", "Balata Eje 1 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LiningThicknessMmAxle2", "Balata Eje 2 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("AirPressureLeakPsiPerMin", "Fuga (psi/min)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("Nom068Compliant", "Cumple Físico-Mecánica", "boolean", null, true, "center"),
        new BrowserColumnDto("Verdict", "Veredicto", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "Remolque", "text"),
        new BrowserFilterDto("Verdict", "Veredicto", "select")
        }
        },
        storedProcedure: "stp_InspeccionesFrenosAire_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historico-suspensiones-remolque",
        Title = "Historial de Calibración de Altura y Fuelles de Suspensión",
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Calib.", "string", null, true, "center"),
        new BrowserColumnDto("TrailerNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("SuspensionType", "Tipo Suspensión", "string", null, true, "left"),
        new BrowserColumnDto("RideHeightTargetMm", "Altura Meta (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("RideHeightActualMm", "Altura Real (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("AirBagCondition", "Estado Bolsa Aire", "string", null, true, "center"),
        new BrowserColumnDto("ShockAbsorberStatus", "Amortiguadores", "string", null, true, "center"),
        new BrowserColumnDto("AxleAlignmentDeviationDegrees", "Desalineación (°)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "Remolque", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_HistoricoSuspensionesRemolque_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-certificacion-nom068-remolques",
        Title = "Monitor de Dictámenes Técnicos y Certificación Físico-Mecánica-SCT",
        Columns = new[]
        {
        new BrowserColumnDto("CertificateFolio", "Folio Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("TrailerNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("TrailerVin", "VIN / Serie", "string", null, true, "center"),
        new BrowserColumnDto("Plates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("StickerNumber", "Holograma SCT", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDate", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExpirationDate", "Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BrakesScore", "Frenos %", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("SuspensionScore", "Suspensión %", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("IsApproved", "Aprobado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "Remolque", "text"),
        new BrowserFilterDto("IsApproved", "Aprobado", "select")
        }
        },
        storedProcedure: "stp_CertificacionNom068Remolques_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-desgaste-frenos-remolque",
        Title = "Reporte de Desgaste Milimétrico de Balatas y Tambores",
        Columns = new[]
        {
        new BrowserColumnDto("TrailerNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("LiningMmEje1", "Balata Eje 1 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LiningMmEje2", "Balata Eje 2 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("DrumMmEje1", "Tambor Eje 1 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("DrumMmEje2", "Tambor Eje 2 (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("EstimatedRemainingKm", "Km Remanentes Est.", "number", "#,##0", true, "right"),
        new BrowserColumnDto("ReplacementStatus", "Estado Reemplazo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "Remolque", "text"),
        new BrowserFilterDto("ReplacementStatus", "Estado", "select")
        }
        },
        storedProcedure: "stp_ReporteDesgasteFrenosRemolque_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-disponibilidad-remolques",
        Title = "Disponibilidad de Remolques y Cajas en Patio (brwDisponibilidadRemolques)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TrailerNumber", "No. Remolque", "string", null, true, "center"),
        new BrowserColumnDto("LineCode", "Línea / SCAC", "string", null, true, "center"),
        new BrowserColumnDto("LineName", "Propietario / Arrendadora", "string", null, true, "left"),
        new BrowserColumnDto("DestinationBayNumber", "Bahía Asignada", "string", null, true, "center"),
        new BrowserColumnDto("DaysInYard", "Días en Patio", "number", null, true, "center"),
        new BrowserColumnDto("DemurrageStatus", "Estatus Estadía", "string", null, true, "center"),
        new BrowserColumnDto("TotalDemurrageAmountUsd", "Demoras ($ USD)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MovementDateUtc", "Último Movimiento", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DemurrageStatus", "Estado Estadía", "select")
        }
        },
        storedProcedure: "stp_DisponibilidadRemolques_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-depreciacion-unidad",
        Title = "Navegador de Pólizas de Depreciación Contable de Unidades (brwReporteDepreciacionUnidad)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("FiscalPeriodMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("AssetIdentifier", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("AssetDescription", "Descripción Activo", "string", null, true, "left"),
        new BrowserColumnDto("AcquisitionCostMoi", "Costo MOI", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("MonthlyDepreciationAmount", "Depreciación Mes", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NewAccumulatedDepreciation", "Depreciación Acumulada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBookValue", "Valor en Libros", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AccountingPolicyFolio", "Póliza Contable", "string", null, true, "center"),
        new BrowserColumnDto("PolicyStatus", "Estatus Póliza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number"),
        new BrowserFilterDto("FiscalPeriodMonth", "Mes", "number"),
        new BrowserFilterDto("PolicyStatus", "Estatus Póliza", "select")
        }
        },
        storedProcedure: "stp_Poliza_DepreciacionUnidades_Lista_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-activos-sin-viajes-activos",
        Title = "Monitor de Unidades y Activos Sin Viajes Activos (brwActualizacionUnidadesSinViajesActivos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("UnitStatus", "Estatus Unidad", "string", null, true, "center"),
        new BrowserColumnDto("YardName", "Patio / Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("IdleHours", "Horas Detenido", "number", null, true, "right"),
        new BrowserColumnDto("IdleReason", "Motivo de Espera", "string", null, true, "left"),
        new BrowserColumnDto("IsAuthorizedToDispatch", "Autorizado Despacho", "boolean", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("UnitStatus", "Estatus", "select"),
        new BrowserFilterDto("YardName", "Patio", "text")
        }
        },
        storedProcedure: "stp_ActualizacionUnidadesSinViajeActivo_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-rastreo-activos-moviles",
        Title = "Navegador de Telemetría y Rastreo de Flota Móvil (BrwRastreoActivos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("ModemId", "ID Módem GPS", "number", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "center"),
        new BrowserColumnDto("FuelLevelPercent", "Nivel Diésel (%)", "number", null, true, "right"),
        new BrowserColumnDto("BatteryVoltage", "Voltaje Batería", "number", null, true, "right"),
        new BrowserColumnDto("InGeofence", "En Geocerca", "boolean", null, true, "center"),
        new BrowserColumnDto("GeofenceName", "Nombre Geocerca", "string", null, true, "left"),
        new BrowserColumnDto("ActiveTripFolio", "Folio Viaje Activo", "string", null, true, "center"),
        new BrowserColumnDto("LastPingUtc", "Último Reporte", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("InGeofence", "En Geocerca", "select"),
        new BrowserFilterDto("EconomicNumber", "Económico", "text")
        }
        },
        storedProcedure: "stp_RastreoActivosMoviles_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-calculo-deduccion-seguro-social-anual-operador",
        Title = "Conciliación Anual de Seguridad Social y Previsión Social de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FiscalYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Operador", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Nombre Operador", "string", null, true, "left"),
        new BrowserColumnDto("SocialSecurityNumber", "NSS", "string", null, true, "center"),
        new BrowserColumnDto("DailyIntegratedWageSbc", "SBC Diario", "number", null, true, "right"),
        new BrowserColumnDto("AnnualGrossWage", "Salario Anual", "number", null, true, "right"),
        new BrowserColumnDto("TotalImssWorkerDeduction", "Deducción IMSS Obrera", "number", null, true, "right"),
        new BrowserColumnDto("TotalInfonavitRetention", "Retención INFONAVIT", "number", null, true, "right"),
        new BrowserColumnDto("TotalSavingsDeductionsWorker", "Ahorro Fondo/Caja", "number", null, true, "right"),
        new BrowserColumnDto("TotalCafeteriaSubsidiesEmployer", "Subsidio Comedor Patronal", "number", null, true, "right"),
        new BrowserColumnDto("TotalNetPrevisionSocialBenefit", "Beneficio Neto Previsión", "number", null, true, "right"),
        new BrowserColumnDto("ConciliationStatus", "Estatus Auditoría", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Operador, No. o NSS", "text"),
        new BrowserFilterDto("fiscalYear", "Ejercicio Fiscal", "number"),
        new BrowserFilterDto("status", "Estatus Conciliación", "text")
        }
        },
        storedProcedure: "stp_CalculoDeduccionSeguroSocialAnualOperador_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-posicion-de-activos-2",
        Title = "Consola de Ubicación Geográfica de Remolques, Plataformas y Dollies",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TrailerNumber", "No. Remolque", "string", null, true, "center"),
        new BrowserColumnDto("Subtype", "Tipo Remolque", "string", null, true, "center"),
        new BrowserColumnDto("Plates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "right"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "right"),
        new BrowserColumnDto("CoupledToUnit", "Acoplado a Tractor", "string", null, true, "center"),
        new BrowserColumnDto("BatteryLevelVolts", "Batería Solar (V)", "number", null, true, "right"),
        new BrowserColumnDto("LastReportUtc", "Último Reporte", "date", null, true, "center"),
        new BrowserColumnDto("LocationDescription", "Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Remolque o Placas", "text"),
        new BrowserFilterDto("subtype", "Tipo Remolque", "text")
        }
        },
        storedProcedure: "stp_PosicionDeActivos_Remolques_Brw_v1"
        );
    }
}
