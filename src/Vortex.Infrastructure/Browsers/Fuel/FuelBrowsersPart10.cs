using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-conciliar-cargas-diesel-factura",
        Title = "Mesa de Conciliación de Cargas vs Facturas Gasolineras",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SupplierInvoiceFolio", "Factura", "string"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("SupplierRfc", "RFC Emisor", "string"),
        new("InvoicedLiters", "Litros Factura", "number"),
        new("DispatchedLiters", "Litros Bomba", "number"),
        new("VarianceAmount", "Diferencia ($)", "number"),
        new("MatchStatus", "Estado Conciliación", "string")
        }
        },
        storedProcedure: "stp_ConciliarCargasDieselFactura_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-salidas-patio",
        Title = "Control de Salidas de Patio y Validación en Caseta (Gate Out)",
        Columns = new List<BrowserColumnDto>
        {
        new("Folio", "Folio Gate Out", "string"),
        new("YardName", "Patio", "string"),
        new("AccessTimestampUtc", "Fecha y Hora Salida", "string"),
        new("TractorUnitNumber", "Tracto", "string"),
        new("TrailerNumber", "Remolque", "string"),
        new("SealNumber", "Sello de Seguridad", "string"),
        new("DriverName", "Conductor", "string"),
        new("CarrierName", "Transportista", "string"),
        new("InspectionStatus", "Dictamen Salida", "string"),
        new("SecurityGuardUsername", "Guardia Caseta", "string")
        }
        },
        storedProcedure: "stp_SalidasPatio_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "plan-carga-genera-pedidos-grid",
        Title = "Planes Maestros de Carga y Generación Masiva de Pedidos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("PlanFolio", "Folio Plan", "string"),
        new("PlanName", "Nombre del Plan", "string"),
        new("CommercialAccountName", "Cliente Comercial", "string"),
        new("OriginHubName", "Hub Origen", "string"),
        new("DestinationHubName", "Hub Destino", "string"),
        new("ProgrammedStartDateUtc", "Fecha Inicio", "date"),
        new("ProgrammedEndDateUtc", "Fecha Fin", "date"),
        new("TotalTargetShipments", "Embarques Meta", "number"),
        new("GeneratedOrdersCount", "Pedidos Creados", "number"),
        new("EstimatedTotalWeightTons", "Peso Estimado (Ton)", "number"),
        new("EstimatedTotalFreightRevenue", "Ingreso Flete ($)", "number"),
        new("Status", "Estatus Plan", "string")
        }
        },
        storedProcedure: "stp_PlanCargaGeneraPedidos_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-asignar-grid",
        Title = "Monitor de Pedidos de Carga Pendientes de Asignar a Tráfico",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FreightOrderFolio", "Folio Pedido", "string"),
        new("ClientName", "Cliente", "string"),
        new("OriginCity", "Origen", "string"),
        new("DestinationCity", "Destino", "string"),
        new("CargoWeightKg", "Peso Carga (Kg)", "number"),
        new("EquipmentTypeRequired", "Tipo Equipo", "string"),
        new("ServiceType", "Tipo Servicio", "string"),
        new("PriorityLevel", "Prioridad", "string"),
        new("AppointmentDateUtc", "Cita Carga", "datetime"),
        new("Status", "Estatus Asignación", "string")
        }
        },
        storedProcedure: "stp_PedidosPendientesAsignar_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "fonacot-retenciones-grid",
        Title = "Cédula de Retenciones de Créditos FONACOT y Carga de Layouts",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LayoutBatchNumber", "Lote FONACOT", "string"),
        new("CreditNumber", "No. Crédito", "string"),
        new("FonacotWorkerId", "ID Trabajador FONACOT", "string"),
        new("Rfc", "RFC", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("MonthlyRetentionFee", "Cuota Mensual ($)", "number"),
        new("RealWithheldFee", "Retención Real ($)", "number"),
        new("TermMonths", "Plazo (Meses)", "number"),
        new("InstallmentsPaid", "Cuotas Pagadas", "number"),
        new("TotalDebt", "Total Adeudo ($)", "number"),
        new("TotalPaid", "Total Pagado ($)", "number"),
        new("Status", "Estatus Crédito", "string")
        }
        },
        storedProcedure: "stp_NominaFONACOT_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "parametros-controles-volumetricos-grid",
        Title = "Parámetros y Calibración de Controles Volumétricos de Tanques",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ParameterCode", "Código", "string"),
        new("TankEquipmentType", "Equipo / Tanque", "string"),
        new("MaxGrossCapacityLiters", "Capacidad Bruta (L)", "number"),
        new("ExpansionTolerancePercentage", "Tolerancia Exp. %", "number"),
        new("FuelProductType", "Tipo Combustible", "string"),
        new("CalibrationCertificateFolio", "Certificado Calibración", "string"),
        new("CalibrationExpiryDateUtc", "Vencimiento Calibración", "date"),
        new("IsSealTamperProofActive", "Sello Anti-Manipulación", "boolean")
        }
        },
        storedProcedure: "stp_ParametrosControlesVolumetricos_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "graficas-kpi-usuarios-grid",
        Title = "Métricas y Rendimiento Operativo por Usuario",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Username", "Usuario", "string"),
        new("MetricCategory", "Categoría", "string"),
        new("OperationsHandledCount", "Operaciones Procesadas", "number"),
        new("AverageProcessingTimeMinutes", "Tiempo Medio (min)", "number"),
        new("SlaComplianceRatePercentage", "% Cumplimiento SLA", "number"),
        new("EvaluationPeriod", "Periodo", "string")
        }
        },
        storedProcedure: "stp_GraficasKPIUsuarios_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "solicitudes-surtimiento-almacen-grid",
        Title = "Solicitudes y Vales de Surtimiento de Almacén Central",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "Vale ID", "number"),
        new("RequisitionNumber", "Folio Solicitud", "string"),
        new("WorkOrderNumber", "Orden Mecánica", "string"),
        new("MechanicName", "Solicitante", "string"),
        new("ItemCount", "Total Ítems", "number"),
        new("TotalValue", "Valor Despacho ($)", "currency"),
        new("DispatchDate", "Fecha Despacho", "date"),
        new("Status", "Estatus Surtido", "string")
        }
        },
        storedProcedure: "stp_SolicitudesSurtimientoAlmacen_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "planes-carga-logistica-grid",
        Title = "Planes de Carga Logística, Despacho y Consolidación de Madrinas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Plan", "number"),
        new("PlanFolio", "Folio Plan", "string"),
        new("Description", "Descripción / Ruta", "string"),
        new("OriginTerminal", "Terminal Origen", "string"),
        new("DestinationTerminal", "Terminal Destino", "string"),
        new("ScheduledDepartureDateUtc", "Fecha Programada", "date"),
        new("AssignedTractorNumber", "Tractor", "string"),
        new("AssignedCarHaulerMadrinaNumber", "Madrina", "string"),
        new("AssignedOperatorName", "Operador", "string"),
        new("LoadedVehicleCount", "Autos Cargados", "number"),
        new("MaxVehicleCapacity", "Capacidad", "number"),
        new("Status", "Estatus Despacho", "string")
        }
        },
        storedProcedure: "stp_PlanesCargaLogistica_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "consolidaciones-carga-grid",
        Title = "Consolidaciones de Carga Multi-Cliente y Optimización de Espacios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "Consolidación ID", "number"),
        new("ConsolidationCode", "Clave Consolidación", "string"),
        new("DestinationZone", "Zona Destino", "string"),
        new("ClientOrdersSummary", "Pedidos Agrupados", "string"),
        new("TotalVehicles", "Total Unidades", "number"),
        new("EfficiencyPercentage", "Eficiencia Espacio (%)", "number"),
        new("Status", "Estatus Agrupación", "string")
        }
        },
        storedProcedure: "stp_ConsolidacionesCarga_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "clasificacion-tipos-carga-grid",
        Title = "Catálogo de Clasificación de Cargas y Restricciones de Peso",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Tipo", "number"),
        new("CargoCode", "Código Carga", "string"),
        new("Name", "Nombre / Tipo de Mercancía", "string"),
        new("Category", "Categoría Especializada", "string"),
        new("MaxAllowableWeightKg", "Peso Máximo (Kg)", "number"),
        new("RequiresSpecialRiggingPermit", "Permiso Rigging Requerido", "boolean"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_ClasificacionTiposCarga_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "parametros-ieps-combustible-grid",
        Title = "Parámetros y Estímulos Fiscales de Costo IEPS para Combustible",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Parámetro", "number"),
        new("FuelTypeDescription", "Tipo Combustible", "string"),
        new("DecreeDateUtc", "Fecha Decreto", "date"),
        new("EffectiveStartDateUtc", "Inicio Vigencia", "date"),
        new("EffectiveEndDateUtc", "Fin Vigencia", "date"),
        new("IncentiveAmountPerLiter", "Estímulo Fiscal ($/L)", "number"),
        new("QuotaAmountPerLiter", "Cuota Oficial ($/L)", "number"),
        new("NetEffectiveFuelTaxPerLiter", "Cuota Neta ($/L)", "number"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_CostoIepsCombustible_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-rendimiento-operativo-grid",
        Title = "Reporte de Rendimiento Operativo y Cumplimiento de Itinerarios",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Resumen", "number"),
        new("UnitCode", "Unidad", "string"),
        new("OperatorName", "Operador", "string"),
        new("TotalKmTraveled", "KM Recorridos", "number"),
        new("FuelConsumedLiters", "Litros Diesel", "number"),
        new("EffectiveKmPerLiter", "Rendimiento (KM/L)", "number"),
        new("TargetKmPerLiter", "Meta (KM/L)", "number"),
        new("VariancePercent", "Desviación (%)", "number"),
        new("OnTimeDeliveriesCount", "Entregas a Tiempo", "number"),
        new("PerformanceRating", "Calificación", "string")
        }
        },
        storedProcedure: "Stp_ResumenRendimiento_KmRecorridos"
        );
    }
}
