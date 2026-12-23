using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "catalogo-refacciones-productos-grid",
        Title = "Catálogo Maestro de Refacciones, SKU y Existencias de Taller",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Refacción", "number"),
        new("PartCode", "Clave / SKU", "string"),
        new("PartName", "Descripción de Parte", "string"),
        new("BrandName", "Marca / Fabricante", "string"),
        new("SatProductServiceCode", "ProdServ SAT", "string"),
        new("CurrentStock", "Stock Actual", "number"),
        new("MinimumStock", "Stock Mínimo", "number"),
        new("UnitCost", "Costo ($)", "currency"),
        new("SalePrice", "Precio Venta ($)", "currency"),
        new("IsKit", "Es Kit", "boolean")
        }
        },
        storedProcedure: "stp_CatalogoRefaccionesProductos_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "venta-interna-traspasos-refacciones-grid",
        Title = "Traspasos y Venta Interna de Refacciones entre Talleres",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Traspaso", "number"),
        new("FolioVentaInterna", "Folio Traspaso", "string"),
        new("OriginWarehouse", "Almacén Origen", "string"),
        new("DestinationWarehouse", "Taller Destino", "string"),
        new("TotalItems", "Partidas", "number"),
        new("TotalAmount", "Importe ($)", "currency"),
        new("TransferDate", "Fecha Movimiento", "date"),
        new("AuthorizedBy", "Autorizado Por", "string")
        }
        },
        storedProcedure: "stp_VentaInternaTraspasos_List_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "acuerdos-servicio-sla-grid",
        Title = "Acuerdos de Nivel de Servicio SLA con Agencias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgreementFolio", "Folio Acuerdo", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título del Acuerdo", "string", null, true, "left"),
        new BrowserColumnDto("DealerCode", "Agencia", "string", null, true, "center"),
        new BrowserColumnDto("OemBrand", "Marca OEM", "string", null, true, "center"),
        new BrowserColumnDto("LaborRateDiscountPercent", "% Desc Mano Obra", "percentage", null, true, "right"),
        new BrowserColumnDto("MaxTurnaroundDays", "Días Máx Entrega", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Título o Agencia", "text")
        }
        },
        storedProcedure: "stp_AcuerdosServicio_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "piezas-recuperadas-taller-grid",
        Title = "Control de Refacciones y Núcleos Recuperados en Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("RecoveryFolio", "Folio Recuperación", "string", null, true, "center"),
        new BrowserColumnDto("WorkOrderFolio", "Orden Servicio", "string", null, true, "center"),
        new BrowserColumnDto("UnitNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PartNumber", "No. Parte", "string", null, true, "center"),
        new BrowserColumnDto("PartDescription", "Descripción Pieza", "string", null, true, "left"),
        new BrowserColumnDto("CorePartEligible", "Elegible Casco/Core", "boolean", null, true, "center"),
        new BrowserColumnDto("InspectionStatus", "Dictamen Inspección", "string", null, true, "center"),
        new BrowserColumnDto("CoreValueMxn", "Valor Casco MXN", "currency", null, true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, No. Parte o Unidad", "text")
        }
        },
        storedProcedure: "stp_AlmacenRecuperacion_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-garantias-oem-grid",
        Title = "Monitor Ejecutivo de Recuperación Financiera de Garantías",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ClaimFolio", "Folio Reclamo", "string", null, true, "center"),
        new BrowserColumnDto("OemManufacturer", "Fabricante OEM", "string", null, true, "left"),
        new BrowserColumnDto("VehicleVin", "VIN", "string", null, true, "center"),
        new BrowserColumnDto("ClaimDateUtc", "Fecha Reclamo", "date", null, true, "center"),
        new BrowserColumnDto("ClaimedAmount", "Reclamado", "currency", null, true, "right"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Dictamen", "date", null, true, "center"),
        new BrowserColumnDto("ApprovedAmount", "Aprobado", "currency", null, true, "right"),
        new BrowserColumnDto("CreditNoteFolio", "Nota Crédito OEM", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, VIN o Fabricante", "text")
        }
        },
        storedProcedure: "stp_mtto_monitoreo_Garantia2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "familias-productos-grid",
        Title = "Familias de Refacciones, Partes e Insumos de Taller y Almacén",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código Familia", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Familia", "string", null, true, "left"),
        new BrowserColumnDto("ClassificationGroup", "Grupo Clasificación", "string", null, true, "center"),
        new BrowserColumnDto("AccountingAccountCode", "Cuenta Contable", "string", null, true, "center"),
        new BrowserColumnDto("DefaultCostCenter", "Centro Costos", "string", null, true, "center"),
        new BrowserColumnDto("RequiresBatchOrSerialNumber", "Rastreo Lote/Serie", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Grupo", "text")
        }
        },
        storedProcedure: "stp_Familias_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "workshop-tasks-master-grid",
        Title = "Catálogo Maestro de Tareas de Taller y Mantenimiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TaskCode", "Código Tarea", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Tarea", "string", null, true, "left"),
        new BrowserColumnDto("TargetEquipmentType", "Equipo Objetivo", "string", null, true, "center"),
        new BrowserColumnDto("StandardHours", "Horas Estándar", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("EstimatedLaborCostMxn", "Costo MO Est.", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RequiresCertification", "Certificación", "boolean", null, true, "center"),
        new BrowserColumnDto("BlocksVehicleDispatch", "Bloquea Salida", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Nombre", "text")
        }
        },
        storedProcedure: "stp_WorkshopTasks_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "herramientas-taller-grid",
        Title = "Inventario y Calibración de Herramientas de Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ToolCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Herramienta", "string", null, true, "left"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("ToolType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("AcquisitionCostMxn", "Costo MXN", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LastCalibrationUtc", "Últ. Calibración", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CurrentLocationOrBay", "Ubicación", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Serie", "text")
        }
        },
        storedProcedure: "stp_HerramientasTaller_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "solicitudes-servicio-grid",
        Title = "Solicitudes de Servicio Técnico y Auxilio Mecánico",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("ServiceCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Priority", "Prioridad", "string", null, true, "center"),
        new BrowserColumnDto("ReportedBy", "Reportado Por", "string", null, true, "left"),
        new BrowserColumnDto("RequestDateUtc", "Fecha Solicitud", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FailureDescription", "Falla Reportada", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Unidad o Falla", "text")
        }
        },
        storedProcedure: "stp_SolicitudesServicio_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "invoice-parts-relationship-grid",
        Title = "Refacciones y Partes Asociadas a Factura",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("SupplierInvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("PartCode", "Código Parte", "string", null, true, "center"),
        new BrowserColumnDto("PartName", "Nombre Refacción", "string", null, true, "left"),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitCostMxn", "Costo Unitario ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCostMxn", "Costo Total ($)", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("WarehouseCode", "Almacén", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Refacción", "text")
        }
        },
        storedProcedure: "stp_InvoicePartRelationships_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "confirmacion-revolturas-grid",
        Title = "Confirmación y Control de Lotes de Revoltura y Mezcla",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Lote", "number", null, true, "center"),
        new BrowserColumnDto("FormulaFolio", "Fórmula Base", "string", null, true, "center"),
        new BrowserColumnDto("TargetProductName", "Producto Compuesto", "string", null, true, "left"),
        new BrowserColumnDto("WarehouseName", "Almacén", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledQuantity", "Cant. Programada", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("ConfirmedQuantity", "Cant. Confirmada", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MeasurementUnitName", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PreparationDate", "Fecha Preparación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus Lote", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Producto", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ConfirmacionPreparacion_Select"
        );
    }
}
