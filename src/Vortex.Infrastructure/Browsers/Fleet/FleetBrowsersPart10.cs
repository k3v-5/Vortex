using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidaciones-monitoreo",
        Title = "Mesa de Control y Liquidaciones de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true),
        new BrowserColumnDto("TractorEconomicNumber", "Tractor", "string", null, true),
        new BrowserColumnDto("SettlementType", "Tipo", "string", null, true),
        new BrowserColumnDto("GrossPayAmount", "Sueldo Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAdvancesDeduction", "Anticipos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalExpensesDeduction", "Gastos Ruta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalFuelExcessDeduction", "Deducc. Diésel", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "badge", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Operador o Tractor", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_TripSettlements_Monitoring_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-registrar-convenio-operador-masivo",
        Title = "Asignación Masiva de Convenios de Pago a Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("EmployeeNumber", "Nómina Operador", "string", null, true),
        new BrowserColumnDto("FullName", "Nombre Operador", "string", null, true),
        new BrowserColumnDto("PaymentMethod", "Modalidad Pago", "string", null, true, "center"),
        new BrowserColumnDto("PaymentValue", "Tarifa / Porcentaje", "number", null, true, "right"),
        new BrowserColumnDto("AssignedDate", "Fecha Asignación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Convenio, Cliente u Operador", "text"),
        new BrowserFilterDto("PaymentMethod", "Modalidad", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_RegistrarConvenioOperadorMasivo_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cambio-impuestos-operador",
        Title = "Bitácora y Cambios de Régimen Fiscal e Impuestos de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Operador", "string", null, true),
        new BrowserColumnDto("FiscalRegimeCode", "Régimen Fiscal", "string", null, true, "center"),
        new BrowserColumnDto("WeeklyIsrEstimated", "ISR Semanal Estimado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EmploymentSubsidy", "Subsidio al Empleo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetTaxWithheld", "Retención Neta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LastModifiedDate", "Última Modificación", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina o Nombre", "text"),
        new BrowserFilterDto("FiscalRegimeCode", "Régimen Fiscal", "select")
        }
        },
        storedProcedure: "stp_CambioImpuestosOperador_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-operadores-por-impuesto",
        Title = "Reporte Ejecutivo de Retenciones Fiscales y Subsidios por Operador",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Nombre Operador", "string", null, true),
        new BrowserColumnDto("GrossWage", "Percepción Bruta Semanal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsrRetained", "ISR Retenido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EmploymentSubsidyApplied", "Subsidio Aplicado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetWageDisbursed", "Percepción Neta", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ImssEmployeeShare", "Cuota IMSS Obrero", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PeriodStatus", "Estatus Nómina", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina o Nombre", "text"),
        new BrowserFilterDto("PeriodStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ReporteOperadoresPorImpuesto_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historico-trabajadores-bajas",
        Title = "Histórico de Bajas de Operadores y Finiquitos Timbrados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("FullName", "Colaborador", "string", null, true),
        new BrowserColumnDto("Department", "Departamento", "string", null, true),
        new BrowserColumnDto("TerminationDate", "Fecha de Baja", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TerminationReason", "Causa de Rescisión / Separación", "string", null, true),
        new BrowserColumnDto("SeniorityYears", "Antigüedad (Años)", "number", "0.00", true, "center"),
        new BrowserColumnDto("SeveranceAmount", "Finiquito Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CfdiUuid", "UUID Timbre SAT", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Fiscal", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nómina, Nombre o Causa", "text"),
        new BrowserFilterDto("Department", "Departamento", "text"),
        new BrowserFilterDto("Status", "Estatus Fiscal", "select")
        }
        },
        storedProcedure: "stp_HistoricoTrabajadoresBajas_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cotizador-crm",
        Title = "Cotizaciones Comerciales de Flete y Oportunidades en Pipeline",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FolioNumber", "Folio Cotización", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Cliente / Prospecto", "string", null, true),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true),
        new BrowserColumnDto("DistanceKm", "Distancia (Km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("VehicleConfiguration", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("MarginPercentage", "Margen (%)", "number", "0.00'%'", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Cotizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("QuotationStatus", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("QuotationDate", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Ruta", "text"),
        new BrowserFilterDto("QuotationStatus", "Estatus", "select"),
        new BrowserFilterDto("VehicleConfiguration", "Configuración Vehículo", "select")
        }
        },
        storedProcedure: "stp_CotizadorCRM_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-seguimiento-crm",
        Title = "Tablero de Seguimiento de Oportunidades y Pipeline Comercial",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccountCode", "Código Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("LegalName", "Razón Social", "string", null, true),
        new BrowserColumnDto("IndustryGiro", "Giro / Industria", "string", null, true),
        new BrowserColumnDto("AssignedExecutive", "Ejecutivo Asignado", "string", null, true),
        new BrowserColumnDto("AccountStatus", "Fase Pipeline", "badge", null, true, "center"),
        new BrowserColumnDto("OpenQuotationsCount", "Cotizaciones Abiertas", "number", null, true, "center"),
        new BrowserColumnDto("PipelineValueMxn", "Volumen en Pipeline", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LastInteractionDate", "Último Contacto", "date", "yyyy-MM-dd", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Razón Social o Giro", "text"),
        new BrowserFilterDto("AccountStatus", "Fase Pipeline", "select")
        }
        },
        storedProcedure: "stp_ReporteSeguimientoCRM_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-general-patio-inventario",
        Title = "Inventario General de Unidades y Remolques en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TerminalName", "Terminal / Patio", "string", null, true),
        new BrowserColumnDto("SlotNumber", "Bahía / Cajón", "string", null, true, "center"),
        new BrowserColumnDto("VehicleType", "Tipo Unidad", "badge", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("LicensePlates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Transportista", "string", null, true),
        new BrowserColumnDto("EntryTimeUtc", "Ingreso", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("SecuritySealNumberIn", "Sello Entrada", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Transportista", "text"),
        new BrowserFilterDto("VehicleType", "Tipo de Unidad", "select")
        }
        },
        storedProcedure: "stp_ReporteGeneralPatiosInventario_Select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-preventivos",
        Title = "Reporte Ejecutivo de Programas Preventivos de Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EconomicNumber", "Unidad / Remolque", "string", null, true, "center"),
        new BrowserColumnDto("PlanTitle", "Plan Preventivo", "string", null, true),
        new BrowserColumnDto("LastServiceOdometerKms", "Odómetro Último Servicio", "number", "#,##0", true, "right"),
        new BrowserColumnDto("CurrentOdometerKms", "Odómetro Actual", "number", "#,##0", true, "right"),
        new BrowserColumnDto("NextServiceTargetKms", "Odómetro Meta", "number", "#,##0", true, "right"),
        new BrowserColumnDto("RemainingKilometers", "Km Restantes", "number", "#,##0", true, "right"),
        new BrowserColumnDto("AlertStatus", "Estatus Alerta", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Plan", "text"),
        new BrowserFilterDto("AlertStatus", "Estatus Alerta", "select")
        }
        },
        storedProcedure: "stp_mtto_ReportePreventivos4"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-mtto-por-unidad",
        Title = "Historial Analítico de Servicios e Incidencias por Unidad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("VehicleModel", "Modelo / Motor", "string", null, true),
        new BrowserColumnDto("TotalPreventiveServicesCount", "Preventivos Acumulados", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalCorrectiveServicesCount", "Correctivos Acumulados", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalMaintenanceCost", "Gasto Total Mantenimiento", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CostPerKilometer", "Costo por Km", "currency", "$#,##0.000", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Modelo", "text")
        }
        },
        storedProcedure: "stp_Reporte_IncidenciasUnidad"
        );
    }
}
