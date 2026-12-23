using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-bitacora-info",
        Title = "Consulta Ejecutiva de Viajes en Tránsito, Casetas y Pedidos",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioBitacora", "Folio Bitácora", "string"),
        new("UnitEconomicNumber", "Unidad", "string"),
        new("CustomerName", "Cliente Principal", "string"),
        new("OriginDestination", "Ruta Operativa", "string"),
        new("TollBoothsAssigned", "Casetas Asignadas", "number"),
        new("Status", "Estatus Transito", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Bitácora / Cliente / Unidad", "string"),
        new("status", "Estatus Tránsito", "string")
        }
        },
        storedProcedure: "stp_ViajesEnTransito_Selecciona"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-estaciones-cargas-diesel",
        Title = "Catálogo de Estaciones de Servicio y Gasolineras",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("StationCode", "Código", "string"),
        new("StationName", "Estación", "string"),
        new("SupplierRfc", "RFC", "string"),
        new("HighwayLocation", "Ubicación / Carretera", "string"),
        new("State", "Estado", "string"),
        new("HasDirectCreditAgreement", "Crédito Directo", "boolean")
        }
        },
        storedProcedure: "stp_EstacionesCargasDiesel_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-facturacion",
        Title = "Resumen Ejecutivo de Facturación por Período",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("ClientRfc", "RFC", "string"),
        new("ClientBusinessName", "Cliente", "string"),
        new("TotalAmount", "Monto Facturado", "number"),
        new("Status", "Estado", "string")
        }
        },
        storedProcedure: "stp_ReporteFacturacion_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-servicios-patios",
        Title = "Servicios y Maniobras de Hostler en Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio Maniobra", "string"),
        new("YardFacilityName", "Patio / Terminal", "string"),
        new("MovementType", "Tipo Maniobra", "string"),
        new("Status", "Estatus Maniobra", "string"),
        new("UnitOrTrailerIdentifier", "Unidad / Remolque", "string"),
        new("SourceSpotName", "Cajón Origen", "string"),
        new("TargetSpotName", "Cajón Destino", "string"),
        new("HostlerOperatorName", "Operador Hostler", "string"),
        new("SpottingFeeAmount", "Tarifa Maniobra ($)", "number"),
        new("RequestedAtUtc", "Fecha Solicitud", "string")
        }
        },
        storedProcedure: "stp_SeviciosPatios_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-patios",
        Title = "Reporte Ejecutivo de Ocupación e Inventario en Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("YardId", "ID Patio", "number"),
        new("YardCode", "Código", "string"),
        new("YardName", "Patio / Terminal", "string"),
        new("TotalCapacity", "Capacidad Total", "number"),
        new("TractorsInYard", "Tractocamiones", "number"),
        new("TrailersInYard", "Remolques", "number"),
        new("ContainersInYard", "Contenedores", "number"),
        new("AvailableSpots", "Cajones Libres", "number"),
        new("OccupancyRate", "% Ocupación", "number")
        }
        },
        storedProcedure: "stp_ReportePatios_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-monitoreo-servicios-patio",
        Title = "Monitoreo en Tiempo Real de Maniobras de Hostler y Spotting",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("MovementType", "Tipo Movimiento", "string"),
        new("Status", "Estatus", "string"),
        new("UnitOrTrailerIdentifier", "Unidad / Remolque", "string"),
        new("HostlerOperatorName", "Operador Hostler", "string"),
        new("SpotterTruckUnitNumber", "Camión Hostler", "string"),
        new("RequestedAtUtc", "Solicitado", "string"),
        new("StartedAtUtc", "Iniciado", "string"),
        new("CompletedAtUtc", "Finalizado", "string")
        }
        },
        storedProcedure: "stp_MonitoreoServiciosPatio_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-catalogo-servicios-patio",
        Title = "Catálogo de Servicios de Patio y Tarifas de Maniobra",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ServiceCode", "Código Servicio", "string"),
        new("ServiceName", "Nombre Servicio", "string"),
        new("RateAmount", "Tarifa Estándar ($)", "number"),
        new("OperatingHours", "Ventana Horaria", "string"),
        new("IsActive", "Activo", "string")
        }
        },
        storedProcedure: "stp_CatalogoSeviciosPatio_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-recibo-nomina-timbrado-grid",
        Title = "Monitor Ejecutivo de Recibos de Nómina Timbrados y Validación SAT",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Período Nómina", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("Rfc", "RFC", "string"),
        new("NetPayableAmount", "Importe Neto ($)", "number"),
        new("CfdiUuid", "UUID Fiscal SAT", "string"),
        new("StampedAtUtc", "Fecha Timbrado", "date"),
        new("Status", "Estatus SAT", "string")
        }
        },
        storedProcedure: "stp_ReporteReciboNominaTimbrado_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-cobranza-corte-mensual-grid",
        Title = "Corte Mensual de Cobranza y Eficiencia por Ejecutivo",
        Columns = new List<BrowserColumnDto>
        {
        new("ExecutiveUserId", "ID Ejecutivo", "number"),
        new("ExecutiveName", "Ejecutivo", "string"),
        new("Period", "Periodo", "string"),
        new("TotalAssignedInvoices", "Facturas Asignadas", "number"),
        new("TotalAmountReceivable", "Total por Cobrar", "currency"),
        new("CollectedAmount", "Cobrado", "currency"),
        new("OutstandingBalance", "Saldo Vencido", "currency"),
        new("CollectionEfficiencyRate", "% Eficiencia", "number")
        }
        },
        storedProcedure: "stp_ReporteCobranzaCorteMensual_Select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "ejecuciones-reportes-genericos-grid",
        Title = "Bitácora de Ejecución de Reportes y Documentos PDF",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ReportKey", "Clave", "string"),
        new("ReportName", "Nombre Reporte", "string"),
        new("ExecutedBy", "Ejecutado Por", "string"),
        new("ExecutedAtUtc", "Fecha Ejecución", "date"),
        new("OutputFormat", "Formato", "string"),
        new("DocumentSha256Hash", "Hash Criptográfico Integridad", "string"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_ReportesGenericos_Logs_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "resumen-facturacion-periodo-grid",
        Title = "Resumen Ejecutivo de Facturación Emitida y Saldos",
        Columns = new List<BrowserColumnDto>
        {
        new("Period", "Periodo", "string"),
        new("TotalInvoicesCount", "Total Facturas", "number"),
        new("TotalSubtotal", "Subtotal Acumulado ($)", "currency"),
        new("TotalVat", "IVA Trasladado ($)", "currency"),
        new("TotalRetention", "Retención 4% ($)", "currency"),
        new("TotalInvoiced", "Monto Facturado ($)", "currency"),
        new("TotalPaid", "Cobrado ($)", "currency"),
        new("TotalOutstanding", "Saldo por Cobrar ($)", "currency")
        }
        },
        storedProcedure: "stp_ResumenFacturacionPeriodo_Select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "refacciones-asociadas-orden-grid",
        Title = "Control y Despacho de Refacciones por Orden de Trabajo",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Requisición", "number"),
        new("WorkOrderId", "ID Orden", "number"),
        new("ProductCode", "Clave Refacción", "string"),
        new("PartDescription", "Descripción Parte", "string"),
        new("QuantityRequested", "Cant. Solicitada", "number"),
        new("QuantityDispatched", "Cant. Despachada", "number"),
        new("UnitCost", "Costo Unitario ($)", "currency"),
        new("TotalCost", "Importe Total ($)", "currency"),
        new("Status", "Estatus", "string"),
        new("WarehouseLocationCode", "Ubicación Almacén", "string")
        }
        },
        storedProcedure: "stp_RefaccionesAsociadasOrden_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "acciones-operarios-taller-grid",
        Title = "Bitácora de Horas y Acciones de Operarios de Taller",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("WorkOrderId", "ID Orden", "number"),
        new("MechanicName", "Mecánico / Operario", "string"),
        new("Category", "Especialidad", "string"),
        new("ActionDescription", "Labor Realizada", "string"),
        new("HoursSpent", "Horas Hombre", "number"),
        new("HourlyRate", "Costo Hora ($)", "currency"),
        new("TotalLaborAmount", "Total Mano Obra ($)", "currency"),
        new("ActionDateUtc", "Fecha Ejecución", "date")
        }
        },
        storedProcedure: "stp_AccionesOperariosTaller_List_v2"
        );
    }
}
