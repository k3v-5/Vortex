using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "planes-mantenimiento-predictivo",
        Title = "Catálogo de Planes de Mantenimiento Preventivo y Predictivo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PlanCode", "Código Plan", "string", null, true, "center"),
        new BrowserColumnDto("PlanName", "Nombre Plan", "string", null, true, "left"),
        new BrowserColumnDto("VehicleModelFamily", "Familia / Motor", "string", null, true, "left"),
        new BrowserColumnDto("ServiceType", "Tipo Servicio", "string", null, true, "center"),
        new BrowserColumnDto("IntervalKm", "Intervalo (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("IntervalHours", "Intervalo (hrs)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("AdvanceWarningKm", "Pre-Alerta (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("GraceExcessKmAllowed", "Tolerancia Gracia (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("EstimatedDurationHours", "Duración (hrs)", "number", "0.0", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ServiceType", "Tipo Servicio", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PlanesPredictivos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "talleres-mantenimiento-catalogo",
        Title = "Catálogo Maestro de Talleres de Mantenimiento (Patio y Externos)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WorkshopCode", "Código Taller", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopName", "Nombre Taller", "string", null, true, "left"),
        new BrowserColumnDto("WorkshopType", "Tipo Taller", "string", null, true, "center"),
        new BrowserColumnDto("YardLocation", "Ubicación Patio", "string", null, true, "left"),
        new BrowserColumnDto("ManagerName", "Responsable", "string", null, true, "left"),
        new BrowserColumnDto("CapacityBays", "Bahías de Servicio", "number", null, true, "center"),
        new BrowserColumnDto("HourlyLaborRate", "Tarifa Mano Obra/hr", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("WorkshopType", "Tipo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TalleresMantenimiento_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-control-llantas",
        Title = "Inventario y Control Integral de Neumáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Serie DOT", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SizeSpecification", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("RecommendedAxleType", "Eje Sugerido", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Dibujo Actual (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("RetreadCycleCount", "Renovados", "number", null, true, "center"),
        new BrowserColumnDto("AccumulatedKm", "Km Rodados", "number", "#,##0 km", true, "right"),
        new BrowserColumnDto("CostPerKm", "Costo x Km (CPK)", "currency", "$0.0000", true, "right"),
        new BrowserColumnDto("CurrentUnitEconomicNumber", "Unidad Asignada", "string", null, true, "center"),
        new BrowserColumnDto("CurrentPositionCode", "Posición Eje", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RecommendedAxleType", "Tipo Eje", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Brand", "Marca", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_Llantas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "semaforo-desgaste-llantas",
        Title = "Semáforo de Desgaste y Profundidad Milimétrica",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("CurrentUnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("CurrentPositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("OriginalTreadDepthMm", "Prof. Original (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Prof. Actual (mm)", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("RemainingLifePercentage", "% Vida Útil", "number", "0.0%", true, "right"),
        new BrowserColumnDto("WearSeverityLamp", "Semáforo", "string", null, true, "center"),
        new BrowserColumnDto("RetreadCycleCount", "Ciclo Renovado", "number", null, true, "center"),
        new BrowserColumnDto("ActionRecommended", "Acción Preventiva", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("WearSeverityLamp", "Semáforo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ActionRecommended", "Acción", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_SemaforoLlantas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "ordenes-renovado-cascos",
        Title = "Órdenes de Renovado y Balance de Cascos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RetreadFolio", "Folio Renovado", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Serie DOT", "string", null, true, "center"),
        new BrowserColumnDto("RetreadSupplierName", "Planta Renovadora", "string", null, true, "left"),
        new BrowserColumnDto("TreadPatternName", "Banda Precurada", "string", null, true, "left"),
        new BrowserColumnDto("TargetTreadDepthMm", "Profundidad Objetivo", "number", "0.0 mm", true, "right"),
        new BrowserColumnDto("RetreadCost", "Costo Renovado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ShippedDateUtc", "Fecha Envío", "date", null, true, "center"),
        new BrowserColumnDto("ReceivedDateUtc", "Fecha Recepción", "date", null, true, "center"),
        new BrowserColumnDto("SupplierCertificateFolio", "Certificado Planta", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Orden", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RetreadSupplierName", "Proveedor", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RenovadoLlantas_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturacion-flete-internacional",
        Title = "Facturación de Flete Internacional y Servicios Transfronterizos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerRfcOrTaxId", "RFC / Tax ID", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalUsd", "Subtotal USD", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatRatePercent", "% IVA (Art. 29)", "number", "0.0'%'", true, "right"),
        new BrowserColumnDto("TotalUsd", "Total USD", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FiscalStampUuid", "Folio Fiscal UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("PaymentStatus", "Estatus Pago", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o UUID", "text"),
        new BrowserFilterDto("paymentStatus", "Estatus de Pago", "text")
        }
        },
        storedProcedure: "stp_FacturacionFleteInternacional_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-salidas-almacen",
        Title = "Catálogo de Salidas y Despachos de Almacén / Mantenimiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispatchFolio", "Folio Salida", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén Origen", "string", null, true, "left"),
        new BrowserColumnDto("DispatchType", "Tipo de Salida", "string", null, true, "center"),
        new BrowserColumnDto("VehicleEconomicNumber", "Unidad / Eco", "string", null, true, "center"),
        new BrowserColumnDto("RequestedByEmployeeName", "Solicitante", "string", null, true, "left"),
        new BrowserColumnDto("DispatchedByEmployeeName", "Despachó", "string", null, true, "left"),
        new BrowserColumnDto("DispatchDateUtc", "Fecha Despacho", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TotalCostValue", "Costo Valuado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Unidad o Empleado", "text"),
        new BrowserFilterDto("dispatchType", "Tipo Salida", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_SalidaAlmacen_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-maestro-neumaticos-rfid",
        Title = "Catálogo Maestro de Neumáticos y Trazabilidad RFID Gen2",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Neumático", "string", null, true, "center"),
        new BrowserColumnDto("DotSerialNumber", "Código DOT", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SizeSpecification", "Medida", "string", null, true, "center"),
        new BrowserColumnDto("RfidTagEpcHex", "Chip RFID EPC", "string", null, true, "center"),
        new BrowserColumnDto("RecommendedAxleType", "Eje Asignado", "string", null, true, "center"),
        new BrowserColumnDto("CurrentUnitEconomicNumber", "Unidad Actual", "string", null, true, "center"),
        new BrowserColumnDto("CurrentPositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTreadDepthMm", "Dibujo Actual (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("Status", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código, DOT o EPC", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Brand", "Marca", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_NeumaticosRfid_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "bitacora-desmontes-llantas",
        Title = "Bitácora Transaccional de Desmontajes y Disposición de Neumáticos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DismountFolio", "Folio Desmonte", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Neumático", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("AxleNumber", "Eje", "number", null, true, "center"),
        new BrowserColumnDto("DismountDateUtc", "Fecha Desmonte", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("DismountOdometerKm", "Odómetro (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("DismountTreadDepthMm", "Dibujo Final (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("DismountReason", "Motivo Desmonte", "string", null, true, "left"),
        new BrowserColumnDto("DispositionDestination", "Destino", "string", null, true, "center"),
        new BrowserColumnDto("DismountedByTechnician", "Técnico", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Neumático o Unidad", "text"),
        new BrowserFilterDto("DispositionDestination", "Destino", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DesmontesLlantas_Browser_v1"
        );
    }
}
