using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "telemetria-sensores-tpms",
        Title = "Monitor en Tiempo Real de Sensores TPMS (Presión y Temperatura)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TelemetryTimestampUtc", "Fecha / Hora", "datetime", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición Eje", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("SensorMacAddress", "MAC Sensor TPMS", "string", null, true, "center"),
        new BrowserColumnDto("CurrentPressurePsi", "Presión (PSI)", "number", "#,##0.0 PSI", true, "right"),
        new BrowserColumnDto("CurrentTemperatureCelsius", "Temperatura (°C)", "number", "0.0 °C", true, "right"),
        new BrowserColumnDto("BatteryPercentage", "Batería %", "number", "0%", true, "center"),
        new BrowserColumnDto("IsRapidLeakDetected", "Fuga Rápida", "boolean", null, true, "center"),
        new BrowserColumnDto("AlertStatus", "Alerta Diagnóstica", "string", null, true, "center"),
        new BrowserColumnDto("RequiresDispatchLockout", "Bloquea Despacho", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("AlertStatus", "Alerta", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RequiresDispatchLockout", "Bloqueo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TelemetriaTpms_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "balance-liquidacion-anticipos",
        Title = "Liquidación y Cuadre de Saldos de Anticipos de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripAdvanceRequestId", "ID Anticipo", "number", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("DisbursedAdvanceTotal", "Anticipo Dispersado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FiscalVouchedTotal", "Comprobado CFDI", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NonFiscalVouchedTotal", "Comprobado Notas", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalVouchedAmount", "Total Comprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetBalanceDifference", "Diferencia Neta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BalanceResolutionType", "Dictamen Saldo", "string", null, true, "center"),
        new BrowserColumnDto("SettlementAction", "Acción Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("SettledAtUtc", "Fecha Cierre", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("BalanceResolutionType", "Resolución", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_LiquidacionAnticipos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-unidades-reefer",
        Title = "Inventario y Catálogo Maestro de Termógrafos (Thermo King / Carrier)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EquipmentCode", "Código Termógrafo", "string", null, true, "center"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "center"),
        new BrowserColumnDto("AssignedTrailerEconomicNumber", "Caja / Remolque", "string", null, true, "center"),
        new BrowserColumnDto("SupportedZonesCount", "Zonas", "number", null, true, "center"),
        new BrowserColumnDto("EngineHoursAccumulated", "Horómetro Diésel (Hrs)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("AuxiliaryTankCapacityLiters", "Tanque Auxiliar (Lts)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("OperationalStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Brand", "Marca", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("OperationalStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_InventarioReefer_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "telemetria-temperaturas-termo",
        Title = "Bitácora Telemática IoT de Temperaturas de Carga en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReeferEquipmentCode", "Termógrafo", "string", null, true, "center"),
        new BrowserColumnDto("TelemetryTimestampUtc", "Fecha / Hora Lectura", "datetime", null, true, "center"),
        new BrowserColumnDto("SetPointCelsius", "SetPoint (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("ReturnAirTempCelsius", "Temp. Retorno (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("DischargeAirTempCelsius", "Temp. Descarga (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("AmbientTempCelsius", "Temp. Ambiente (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("OperatingMode", "Modo Termo", "string", null, true, "center"),
        new BrowserColumnDto("FuelLevelPercent", "Nivel Diésel (%)", "number", "#0'%'", true, "right"),
        new BrowserColumnDto("IsDoorOpen", "Puerta Abierta", "boolean", null, true, "center"),
        new BrowserColumnDto("IsDeviationDetected", "Desviación Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ReeferEquipmentCode", "Termógrafo", "text"),
        new BrowserFilterDto("IsDeviationDetected", "Con Desviación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TelemetriaReefer_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-operadores-resumen",
        Title = "Resumen de Liquidaciones de Operadores a Destajo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("SettlementType", "Modalidad Destajo", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Total KMs", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalFreightInvoicedAmount", "Flete Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPerceptionsAmount", "Percepciones (Bruto)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDeductionsAmount", "Deducciones", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Póliza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("settlementType", "Modalidad", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Liquidacion_Operador_Reporte7_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "detalle-tramos-kilometraje-operador",
        Title = "Detalle de Tramos y Kilometraje Recorrido por Operador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Folio Asignación", "string", null, true, "center"),
        new BrowserColumnDto("RouteOrigin", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("RouteDestination", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("IsLoadedLeg", "Tramo Cargado", "boolean", null, true, "center"),
        new BrowserColumnDto("FreightBilledAmount", "Flete Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RatePerKmOrPercent", "Tarifa / %", "number", "#0.00", true, "right"),
        new BrowserColumnDto("SubtotalLegEarnings", "Ganancia Tramo", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DriverTripSettlementId", "ID Liquidación", "number")
        }
        },
        storedProcedure: "stp_Rpt_DetalleBitacora_LiquidacionOperadorDetalle_021"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bonos-productividad-diesel-operador",
        Title = "Auditoría de Rendimiento y Bonos de Diésel por Operador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Total KMs", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDieselLitersReal", "Litros Reales", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDieselLitersExpected", "Litros Esperados", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("AverageFuelEconomyKmPerLiter", "Rendimiento Real (Km/L)", "number", "#0.00", true, "right"),
        new BrowserColumnDto("FuelBonusOrPenaltyAmount", "Bono / Penalización Diésel", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_RPT_DetalleCombustible_Seccion2_LiquidacionOperadorDetalle_021"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "recibos-timbrado-nomina-operador",
        Title = "Recibos de Nómina y Timbrado Fiscal Digital (CFDI 1.2)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Uuid", "Folio Fiscal SAT (UUID)", "string", null, true, "center"),
        new BrowserColumnDto("StampedAtUtc", "Fecha Timbrado", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("NetPayableAmount", "Neto Timbrado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("StampingStatus", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("StampingStatus", "Estatus Timbre", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_NominaReciboOperadorLiquidacion_Guarda_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "polizas-seguro-flota",
        Title = "Pólizas de Seguro de Flota y Mercancías en Tránsito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PolicyFolio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("InsuranceCarrierName", "Aseguradora", "string", null, true, "left"),
        new BrowserColumnDto("PolicyType", "Tipo Cobertura", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("InsuredSumAmount", "Suma Asegurada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AnnualPremiumAmount", "Prima Anual", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PolicyExpirationUtc", "Vigencia Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("PolicyType", "Tipo Cobertura", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Unidades_SegurosAdicionales_Browser_v1"
        );
    }
}
