using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-fisicomecanicas-monitor",
        Title = "Monitor de Inspecciones Físico-Mecánicas Físico-Mecánica-SCT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InspectionFolio", "Folio Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("LicensePlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("InspectorName", "Perito Inspector", "string", null, true, "left"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Dictamen", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("OverallResult", "Resultado Global", "string", null, true, "center"),
        new BrowserColumnDto("CriticalDefectsCount", "Defectos Tipo A", "number", null, true, "center"),
        new BrowserColumnDto("MinorDefectsCount", "Defectos Tipo B", "number", null, true, "center"),
        new BrowserColumnDto("CanCirculate", "Apto Circular", "boolean", null, true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Vigencia SCT", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("SctStickerNumber", "Holograma SCT", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("InspectionFolio", "Folio", "text"),
        new BrowserFilterDto("UnitEconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("InspectorName", "Inspector", "text"),
        new BrowserFilterDto("OverallResult", "Resultado", "text")
        ]
        },
        storedProcedure: "stp_ReporteInspecciones_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-previaje-monitor",
        Title = "Monitor de Inspecciones de Salida Previa al Viaje (Pre-Trip Checklists)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PreTripFolio", "Folio Previaje", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador Responsable", "string", null, true, "left"),
        new BrowserColumnDto("InspectionDateTimeUtc", "Fecha y Hora", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("OdometerKm", "Odómetro (km)", "number", "{0:N0}", true, "right"),
        new BrowserColumnDto("TrafficLightStatus", "Semáforo", "string", null, true, "center"),
        new BrowserColumnDto("IsApprovedForDispatch", "Aprobado Despacho", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresImmediateShopWorkOrder", "Requiere Taller", "boolean", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("PreTripFolio", "Folio Previaje", "text"),
        new BrowserFilterDto("UnitEconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("OperatorName", "Operador", "text"),
        new BrowserFilterDto("TrafficLightStatus", "Semáforo", "text")
        ]
        },
        storedProcedure: "stp_InspeccionUnidadPreviaViaje_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "checklist-puntos-nom068",
        Title = "Catálogo de 54 Puntos Críticos y Criterios Físico-Mecánica-SCT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ItemNumber", "No. Punto", "number", null, true, "center"),
        new BrowserColumnDto("Category", "Componente Físico-Mecánica", "string", null, true, "left"),
        new BrowserColumnDto("ItemName", "Descripción del Punto", "string", null, true, "left"),
        new BrowserColumnDto("StandardSpecification", "Criterio Técnico SCT", "string", null, true, "left"),
        new BrowserColumnDto("IsCompliant", "Conforme", "boolean", null, true, "center"),
        new BrowserColumnDto("DefectSeverity", "Gravedad Defecto", "string", null, true, "center"),
        new BrowserColumnDto("GeneratedWorkOrderId", "OT Generada", "number", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("Category", "Categoría", "text"),
        new BrowserFilterDto("ItemName", "Punto", "text"),
        new BrowserFilterDto("DefectSeverity", "Severidad", "text")
        ]
        },
        storedProcedure: "stp_PuntosChecklistNom068_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "evidencias-danos-inspeccion",
        Title = "Registro Pericial de Daños y Evidencia Fotográfica",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PhysicalMechanicalInspectionId", "ID Inspección", "number", null, true, "center"),
        new BrowserColumnDto("ComponentReference", "Componente", "string", null, true, "left"),
        new BrowserColumnDto("PositionNumber", "Posición", "number", null, true, "center"),
        new BrowserColumnDto("DamageType", "Tipo de Anomalía", "string", null, true, "center"),
        new BrowserColumnDto("IsCriticalEvidence", "Evidencia Crítica", "boolean", null, true, "center"),
        new BrowserColumnDto("PhotoEvidenceUrl", "Evidencia Fotográfica", "string", null, true, "left"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Registro", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("ComponentReference", "Componente", "text"),
        new BrowserFilterDto("DamageType", "Tipo Daño", "text")
        ]
        },
        storedProcedure: "stp_EvidenciasDanosInspeccion_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-master-mtto-unidad",
        Title = "Bitácora Máster e Historial de Mantenimientos por Unidad y Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("VIN", "Número Serie (VIN)", "string", null, true, "center"),
        new BrowserColumnDto("RoutineName", "Rutina Aplicada", "string", null, true, "left"),
        new BrowserColumnDto("CompletedDateUtc", "Fecha Cierre", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("ActualDurationMinutes", "Duración Real (Min)", "number", null, true, "center"),
        new BrowserColumnDto("OdometerAtService", "Odómetro Servicio (Km)", "number", null, true, "right"),
        new BrowserColumnDto("TotalActualCost", "Costo Real", "currency", "{0:C2}", true, "right")
        },
        Filters =
        [
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("RoutineName", "Rutina", "text"),
        new BrowserFilterDto("VIN", "VIN", "text")
        ]
        },
        storedProcedure: "stp_SeguimientoBitacora_Select_2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-viaticos-operadores",
        Title = "Bandeja de Autorización de Viáticos y Anticipos a Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Viático", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador / Chofer", "string", null, true, "left"),
        new BrowserColumnDto("VehicleUnitCode", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("DepartureDateUtc", "Fecha Salida", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RequestedAmount", "Monto Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuthorizedAmount", "Monto Autorizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RequiresDualAuthorization", "Requiere Doble Firma", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("minAmount", "Monto Mínimo", "number")
        }
        },
        storedProcedure: "stp_Viaticos_Autorizar_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-operadores-monitor",
        Title = "Bandeja de Liquidaciones de Viajes de Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("VehicleEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("GrossFreightBilledAmount", "Flete Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CommissionAmount", "Comisión Flete", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalBonusesAmount", "Bonos Kpis", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalDeductionsAmount", "Deducciones", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("employeeNumber", "No. Operador", "text")
        }
        },
        storedProcedure: "stp_LiquidacionesOperadores_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bonos-rendimiento-operadores",
        Title = "Resumen de Bonos por Rendimiento de Combustible y Productividad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("BonusType", "Tipo Bono", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("CalculatedKpiValue", "KPI Obtenido", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TargetKpiValue", "Meta Exigida", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("BonusAmount", "Importe Bono", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsApproved", "Aprobado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("bonusType", "Tipo Bono", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BonosRendimientoOperadores_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-asignar-v2-browser",
        Title = "Mesa de Asignación Rápida de Unidades y Remolques (V2)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("FreightRateAmount", "Tarifa MXN", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ScheduledLoadingDate", "Cita Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("IsFullLoad", "Es Full", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresUsaCommercialInvoice", "Factura USA", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text")
        }
        },
        storedProcedure: "stp_PedidoPendientesAsignar_List_v2"
        );
    }
}
