using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-conciliacion-casetas-iave",
        Title = "Mesa Integral de Conciliación y Diferencias en Casetas IAVE / Pase",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TarjetaIAVE", "Tarjeta Tag", "string", null, true, "center"),
        new BrowserColumnDto("NoEconomico", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("FechaCruce", "Fecha Cruce", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Caseta", "Plaza de Cobro", "string", null, true, "left"),
        new BrowserColumnDto("Carril", "Carril", "string", null, true, "center"),
        new BrowserColumnDto("ImporteDebitado", "Importe Cobrado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EjesDetectados", "Ejes Leídos", "number", null, true, "center"),
        new BrowserColumnDto("Operador", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("EstatusConciliacion", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("Diferencia", "Varianza", "number", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TarjetaIAVE", "Tarjeta Tag", "text"),
        new BrowserFilterDto("NoEconomico", "Unidad", "text"),
        new BrowserFilterDto("Caseta", "Caseta", "text"),
        new BrowserFilterDto("EstatusConciliacion", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Conciliacion_CasetasIave_Pendiente_1_v3"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-conciliar-casetas-factura",
        Title = "Conciliación de Casetas de Telepeaje contra Facturas CFDI 4.0 de Concesionarias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FolioFactura", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("Concesionaria", "Concesionaria / Emisor", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("FechaFactura", "Fecha Factura", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalFactura", "Total Facturado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CrucesRelacionados", "Cruces Conciliados", "number", null, true, "center"),
        new BrowserColumnDto("ImporteCruces", "Importe Cruces", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Diferencia", "Diferencia Centavos", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus Conciliación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FolioFactura", "Folio Factura", "text"),
        new BrowserFilterDto("UUID", "UUID SAT", "text"),
        new BrowserFilterDto("Concesionaria", "Concesionaria", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ConciliarCasetasFactura_Pendientes"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-casetas-cfdi",
        Title = "Bóveda Fiscal CFDI 4.0 de Casetas y Comprobación en Liquidación de Gastos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FolioComprobacion", "Folio Comprobación", "string", null, true, "center"),
        new BrowserColumnDto("UUID", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("Proveedor", "Autopista / Concesionario", "string", null, true, "left"),
        new BrowserColumnDto("FechaCFDI", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IVA", "IVA Trasladado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Total", "Total CFDI", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ViajeAsignado", "Viaje Imputado", "string", null, true, "center"),
        new BrowserColumnDto("EstatusFiscal", "Validación SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FolioComprobacion", "Folio Comprobación", "text"),
        new BrowserFilterDto("UUID", "UUID SAT", "text"),
        new BrowserFilterDto("Proveedor", "Concesionaria", "text"),
        new BrowserFilterDto("EstatusFiscal", "Estatus SAT", "select")
        }
        },
        storedProcedure: "stp_LiquidacionComprobacionGastos_CasetasCFDI_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-detalle-corrida-caja-ahorro",
        Title = "Detalle de Corrida Financiera y Rendimientos de Caja de Ahorro",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("RunFolio", "Folio Corrida", "string", null, true, "center"),
        new BrowserColumnDto("CycleCode", "Ciclo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("InitialSavingsBalance", "Saldo Inicial", "number", null, true, "right"),
        new BrowserColumnDto("ScheduledMonthlyContribution", "Ahorro Mensual", "number", null, true, "right"),
        new BrowserColumnDto("EmployerMatchContribution", "Aporte Empresa", "number", null, true, "right"),
        new BrowserColumnDto("AccumulatedYieldEarned", "Rendimiento Generado", "number", null, true, "right"),
        new BrowserColumnDto("LoanPrincipalBalance", "Saldo Préstamos", "number", null, true, "right"),
        new BrowserColumnDto("ProjectedFinalEquity", "Patrimonio Proyectado", "number", null, true, "right"),
        new BrowserColumnDto("AnnualizedYieldPercentage", "Rendimiento Anual %", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Trabajador o Folio", "text"),
        new BrowserFilterDto("savingsPeriodId", "ID Ciclo de Ahorro", "number")
        }
        },
        storedProcedure: "stp_DetalleDeCorridaCajaAhorro_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ecm-historial",
        Title = "Historial y Auditoría de Descargas Telemáticas ECM de Motor",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DownloadFolio", "Folio ECM", "string", null, true, "center"),
        new BrowserColumnDto("DownloadDateUtc", "Fecha Descarga", "date", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("EngineBrand", "Marca Motor", "string", null, true, "center"),
        new BrowserColumnDto("EcmOdometrosKm", "Odómetro ECM (Km)", "number", null, true, "right"),
        new BrowserColumnDto("GpsOdometrosKm", "Odómetro GPS (Km)", "number", null, true, "right"),
        new BrowserColumnDto("OdometerDeviationPercentage", "Desviación %", "number", null, true, "right"),
        new BrowserColumnDto("TotalFuelConsumedLiters", "Litros ECM", "number", null, true, "right"),
        new BrowserColumnDto("FuelPumpDispensedLiters", "Litros Bomba", "number", null, true, "right"),
        new BrowserColumnDto("ExcessFuelConsumedLiters", "Litros Exceso", "number", null, true, "right"),
        new BrowserColumnDto("DeductionAmountToDriver", "Importe Deducción", "number", null, true, "right"),
        new BrowserColumnDto("AuditStatus", "Estatus Dictamen", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad, Operador o Folio", "text"),
        new BrowserFilterDto("status", "Estatus Auditoría", "text"),
        new BrowserFilterDto("engineBrand", "Marca Motor", "text")
        }
        },
        storedProcedure: "stp_ECMHistorial_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ecm-historial-v2",
        Title = "Monitor Analítico Avanzado de Odómetros y Rendimientos ECM vs GPS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DownloadFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("EngineTotalHours", "Horas Motor", "number", null, true, "right"),
        new BrowserColumnDto("IdleHours", "Horas Ralentí", "number", null, true, "right"),
        new BrowserColumnDto("IdleFuelConsumedLiters", "Litros Ralentí", "number", null, true, "right"),
        new BrowserColumnDto("FuelEfficiencyKmPerLiter", "Rendimiento (Km/L)", "number", null, true, "right"),
        new BrowserColumnDto("ExtractionCost", "Costo Extracción", "number", null, true, "right"),
        new BrowserColumnDto("ExtractionCostStatus", "Estatus Viático", "string", null, true, "center"),
        new BrowserColumnDto("AuditStatus", "Estatus Auditoría", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad u Operador", "text"),
        new BrowserFilterDto("status", "Estatus Auditoría", "text")
        }
        },
        storedProcedure: "stp_ECMHistorial_V2_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-bitacora-ecm",
        Title = "Bitácora Cronológica de Eventos Críticos de Motor y Hábitos de Conducción",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EventTimestampUtc", "Fecha Evento", "date", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("EventType", "Tipo Evento", "string", null, true, "center"),
        new BrowserColumnDto("MetricValue", "Valor Registrado", "number", null, true, "right"),
        new BrowserColumnDto("MetricUnit", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("ThresholdLimit", "Límite", "number", null, true, "right"),
        new BrowserColumnDto("DurationSeconds", "Duración (Seg)", "number", null, true, "right"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("GeographicReference", "Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("IsResolved", "Resuelto", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad, Operador o Ubicación", "text"),
        new BrowserFilterDto("eventType", "Tipo Evento", "text"),
        new BrowserFilterDto("severity", "Severidad", "text")
        }
        },
        storedProcedure: "stp_BitacoraECM_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-gasto-descarga-ecm",
        Title = "Autorización de Gastos y Viáticos de Extracción Telemática ECM",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DownloadFolio", "Folio ECM", "string", null, true, "center"),
        new BrowserColumnDto("DownloadDateUtc", "Fecha", "date", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("ExtractionCost", "Costo Extracción", "number", null, true, "right"),
        new BrowserColumnDto("ExtractionCostStatus", "Estatus Viático", "string", null, true, "center"),
        new BrowserColumnDto("Notes", "Justificación Técnica", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Folio", "text"),
        new BrowserFilterDto("status", "Estatus Viático", "text")
        }
        },
        storedProcedure: "stp_AutorizaGastoDescargaECM_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-facturas-proveedor-maniobras",
        Title = "Conciliación de Facturas SAT vs Vales de Maniobra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("VendorTaxIdRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorLegalName", "Razón Social Proveedor", "string", null, true),
        new BrowserColumnDto("InvoiceSeriesFolio", "Serie/Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceUuid", "UUID Fiscal SAT", "string", null, true, "center"),
        new BrowserColumnDto("VoucherAmount", "Importe Vale", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InvoicedAmount", "Importe Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VarianceAmount", "Diferencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciliationStatus", "Estatus Conciliación", "badge", null, true, "center"),
        new BrowserColumnDto("ReconciliationDateUtc", "Fecha Conciliación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "RFC, UUID o Folio", "text"),
        new BrowserFilterDto("ReconciliationStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ConciliarValeManiobrasFactura_Select"
        );
    }
}
