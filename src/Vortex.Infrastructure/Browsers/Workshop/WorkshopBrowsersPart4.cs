using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-timbrado-carta-porte",
        Title = "Reporte Ejecutivo de Timbrado y Validación Fiscal Carta Porte 3.1",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio CP", "string", null, true),
        new BrowserColumnDto("IdCCP", "IdCCP", "string", null, true),
        new BrowserColumnDto("PacUuid", "UUID Fiscal", "string", null, true),
        new BrowserColumnDto("CustomerLegalName", "Cliente Emisor", "string", null, true),
        new BrowserColumnDto("CustomerRfc", "RFC Receptor", "string", null, true),
        new BrowserColumnDto("PacStampedAtUtc", "Fecha/Hora SAT", "date", "{0:yyyy-MM-dd HH:mm:ss}", true, "center"),
        new BrowserColumnDto("TotalAmount", "Total Facturado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o RFC", "text"),
        new BrowserFilterDto("startDate", "Fecha Inicio", "date"),
        new BrowserFilterDto("endDate", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_ReporteTimbradoComplementoCartaPorte_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-rentabilidad-liquidacion",
        Title = "Reporte Ejecutivo de Rentabilidad, Margen de Contribución y Costo por Km",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("Origin", "Origen", "string", null, true),
        new BrowserColumnDto("Destination", "Destino", "string", null, true),
        new BrowserColumnDto("TotalDistanceKm", "Km Totales", "number", null, true, "right"),
        new BrowserColumnDto("FreightRevenue", "Ingreso Flete", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalOperatingCost", "Costo Operativo", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ContributionMargin", "Margen Contribución", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("NetProfitMarginPercentage", "Margen Neto (%)", "number", "{0:N2}%", true, "right"),
        new BrowserColumnDto("CostPerKm", "Costo/Km", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ProfitabilityStatus", "Calificación Margen", "string", null, true, "center"),
        new BrowserColumnDto("ClosureStatus", "Estatus Cierre", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("closureStatus", "Estatus Cierre", "text"),
        new BrowserFilterDto("profitabilityStatus", "Calificación", "text")
        }
        },
        storedProcedure: "stp_ReporteRentabilidadLiquidacion_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "estaciones-servicio-diesel",
        Title = "Catálogo de Estaciones de Servicio y Convenios Gasolineros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("StationCode", "Código Estación", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Estación", "string", null, true),
        new BrowserColumnDto("ProviderType", "Tipo Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("CorporateName", "Razón Social", "string", null, true),
        new BrowserColumnDto("TaxIdRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("AgreedDieselPrice", "Precio Diésel Pactado", "currency", "{0:C4}", true, "right"),
        new BrowserColumnDto("AgreedUreaPrice", "Precio Urea Pactado", "currency", "{0:C4}", true, "right"),
        new BrowserColumnDto("CorporateDiscountPerLiter", "Descuento/L", "currency", "{0:C4}", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Estación", "text"),
        new BrowserFilterDto("state", "Estado", "text")
        }
        },
        storedProcedure: "stp_EstacionesCargasDiesel_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tarifario-maniobras",
        Title = "Tarifario Corporativo de Maniobras y Servicios de Carga",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ConceptCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ConceptName", "Concepto Maniobra", "string", null, true),
        new BrowserColumnDto("ServiceType", "Tipo Servicio", "string", null, true),
        new BrowserColumnDto("DefaultChargeAmount", "Tarifa Base", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("UnitOfMeasurement", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Concepto", "text")
        }
        },
        storedProcedure: "stp_TarifarioManiobras_List_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-pronostico-cobranza",
        Title = "Reporte Ejecutivo de Flujo de Cartera y Cobranza Proyectada",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("CustomerId", "ID Cliente", "number", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("TotalOverdueAmount", "Saldo Vencido", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("CurrentMonthForecast", "Pronóstico Mes", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AveragePaymentDays", "Días Promedio Pago", "number", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Cliente", "text")
        }
        },
        storedProcedure: "stp_ReportePronosticoCobranza_Exec_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "casetas-maestro-monitor",
        Title = "Monitor Maestro de Casetas de Peaje y Tarifas por Ejes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Caseta", "string", null, true, "left"),
        new BrowserColumnDto("SctName", "Nombre SCT", "string", null, true, "left"),
        new BrowserColumnDto("ProviderName", "Concesionaria", "string", null, true, "left"),
        new BrowserColumnDto("RouteType", "Tipo Cruce", "string", null, true, "center"),
        new BrowserColumnDto("Rate2Axles", "Tarifa 2 Ejes", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Rate5Axles", "Tarifa 5 Ejes", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Rate9Axles", "Tarifa 9 Ejes (Full)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Name", "Nombre Caseta", "text"),
        new BrowserFilterDto("ProviderName", "Concesionaria", "text")
        }
        },
        storedProcedure: "stp_Casetas_List_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-discrepancias-peaje",
        Title = "Auditoría de Discrepancias de Ejes, Desvíos de Ruta y Horarios GPS",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CrossingFolio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("DiscrepancyType", "Tipo Discrepancia", "string", null, true, "center"),
        new BrowserColumnDto("ExpectedValue", "Valor Autorizado", "string", null, true, "center"),
        new BrowserColumnDto("BilledValue", "Valor Cobrado", "string", null, true, "center"),
        new BrowserColumnDto("FinancialImpact", "Impacto ($)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CarrierName", "Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("Resolution", "Resolución", "string", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("DiscrepancyType", "Tipo Discrepancia", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Resolution", "Resolución", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("OperatorName", "Operador", "text")
        }
        },
        storedProcedure: "stp_CargaCasetasConErrores_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-ejecucion-tramos",
        Title = "Auditoría y Bitácora de Kilómetros Recorridos por Tramo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("VehicleEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("ActualStartTimeUtc", "Fecha Inicio", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("RecordedDistanceKm", "Distancia Real (Km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("FuelConsumedLiters", "Combustible (L)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("CalculatedEfficiencyKmpl", "Rendimiento (km/l)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("ExecutionStatus", "Estatus Ejecución", "string", null, true, "center"),
        new BrowserColumnDto("DeviationReason", "Motivo Desviación", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TripFolio", "Folio Viaje", "text"),
        new BrowserFilterDto("VehicleEconomicNumber", "Unidad", "text"),
        new BrowserFilterDto("DriverName", "Operador", "text")
        }
        },
        storedProcedure: "stp_Generico_ReporteViajes_Tramos"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-ordenes-abiertas-kanban",
        Title = "Tablero de Monitoreo de Órdenes de Mantenimiento Abiertas y Proceso de Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WorkOrderFolio", "Folio Orden", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("MaintenanceType", "Tipo Mantenimiento", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("EstimatedCompletionDateUtc", "Fecha Est. Fin", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("TotalStandardCost", "Costo Estándar", "currency", "{0:C2}", true, "right")
        },
        Filters =
        [
        new BrowserFilterDto("WorkOrderFolio", "Folio", "text"),
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("Status", "Estatus", "text"),
        new BrowserFilterDto("MaintenanceType", "Tipo", "text")
        ]
        },
        storedProcedure: "stp_SelectMtto_Encabezado"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "citas-programadas-taller",
        Title = "Agenda Maestra de Citas Programadas y Bahías de Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AppointmentFolio", "Folio Cita", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopFacilityName", "Taller / Instalación", "string", null, true, "left"),
        new BrowserColumnDto("BayAssigned", "Bahía", "string", null, true, "center"),
        new BrowserColumnDto("ScheduledDateTimeUtc", "Fecha y Hora Programada", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus Cita", "string", null, true, "center"),
        new BrowserColumnDto("ContactDriverPhone", "Teléfono Operador", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("BayAssigned", "Bahía", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        ]
        },
        storedProcedure: "stp_Taller_Mtto_list"
        );
    }
}
