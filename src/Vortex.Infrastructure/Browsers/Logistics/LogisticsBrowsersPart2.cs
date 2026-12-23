using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "comprobacion-viaticos-cfdi",
        Title = "Comprobaciones Fiscales de Gastos en Ruta (CFDI 4.0 / LISR Art 28)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripAdvanceRequestId", "ID Anticipo", "number", null, true, "center"),
        new BrowserColumnDto("ExpenseCategory", "Categoría Gasto", "string", null, true, "left"),
        new BrowserColumnDto("IsFiscalCfdi", "CFDI 4.0", "boolean", null, true, "center"),
        new BrowserColumnDto("CfdiUuid", "UUID Fiscal SAT", "string", null, true, "center"),
        new BrowserColumnDto("VendorRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("VendorBusinessName", "Proveedor / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatAmount", "IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Gasto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("IsDeductible", "Deducible LISR", "boolean", null, true, "center"),
        new BrowserColumnDto("ReviewStatus", "Auditoría Fiscal", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ReviewStatus", "Auditoría", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ExpenseCategory", "Categoría", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ComprobacionViaticos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-cadena-frio",
        Title = "Monitoreo en Tiempo Real de Cadena de Frío y Viajes Refrigerados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("ReeferEquipmentCode", "Termógrafo", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque Reefer", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("CargoType", "Tipo Carga", "string", null, true, "center"),
        new BrowserColumnDto("TemperatureZone", "Zona Térmica", "string", null, true, "center"),
        new BrowserColumnDto("TargetSetPointCelsius", "SetPoint (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("CurrentReturnAirTempCelsius", "Temp. Retorno (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("CurrentFuelLevelPercent", "Nivel Diésel Thermo (%)", "number", "#0'%'", true, "right"),
        new BrowserColumnDto("HasActiveThermalExcursion", "Excursión Térmica", "boolean", null, true, "center"),
        new BrowserColumnDto("ColdChainStatus", "Estatus Cadena Frío", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ColdChainStatus", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("CargoType", "Tipo Mercancía", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MonitoreoCadenaFrio_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "certificados-preenfriado-patio",
        Title = "Certificados de Pre-enfriado e Inspección de Hermeticidad en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CertificateFolio", "Folio Certificado", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque Reefer", "string", null, true, "center"),
        new BrowserColumnDto("ReeferEquipmentCode", "Termógrafo", "string", null, true, "center"),
        new BrowserColumnDto("InspectionYardLocation", "Patio Inspección", "string", null, true, "left"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha Inspección", "datetime", null, true, "center"),
        new BrowserColumnDto("InitialBoxTemperatureCelsius", "Temp. Inicial (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("TargetPreCoolTemperatureCelsius", "Temp. Meta (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("FinalPreCoolTemperatureCelsius", "Temp. Final Lograda (°C)", "number", "#0.0", true, "right"),
        new BrowserColumnDto("PreCoolingDurationMinutes", "Duración (Min)", "number", null, true, "center"),
        new BrowserColumnDto("AreDoorSealsIntact", "Sellos Herméticos", "boolean", null, true, "center"),
        new BrowserColumnDto("IsInspectionApproved", "Aprobado para Carga", "boolean", null, true, "center"),
        new BrowserColumnDto("InspectorFullName", "Inspector Patio", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("IsInspectionApproved", "Aprobado", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("InspectionYardLocation", "Patio", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CertificadosPreenfriado_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguimiento-cruces-aduanales",
        Title = "Seguimiento en Tiempo Real de Puentes y Despacho Aduanero",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("InternationalBridgeName", "Puente Internacional", "string", null, true, "center"),
        new BrowserColumnDto("DodaBarcodeSat", "DODA SAT / QR", "string", null, true, "center"),
        new BrowserColumnDto("CbpAceManifestNumber", "ACE e-Manifest CBP", "string", null, true, "center"),
        new BrowserColumnDto("CustomsBrokerPatent", "Patente Aduanal", "string", null, true, "center"),
        new BrowserColumnDto("CrossBorderBridgeTollAmountUsd", "Peaje Puente (USD)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TripStatus", "Estatus Aduana", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, DODA o Manifest", "text"),
        new BrowserFilterDto("bridgeName", "Puente Internacional", "text")
        }
        },
        storedProcedure: "stp_SeguimientoTransfer_DetalleObservacion_r20260424"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedimentos-comercio-exterior",
        Title = "Pedimentos de Comercio Exterior y Despacho Aduanal SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PedimentoNumber", "No. Pedimento SAT", "string", null, true, "center"),
        new BrowserColumnDto("CustomsKey", "Clave", "string", null, true, "center"),
        new BrowserColumnDto("CustomsPortCode", "Aduana", "string", null, true, "center"),
        new BrowserColumnDto("CommercialInvoiceNumber", "Invoice Comercial", "string", null, true, "center"),
        new BrowserColumnDto("ImporterExporterName", "Importador / Exportador", "string", null, true, "left"),
        new BrowserColumnDto("CommercialValueUsd", "Valor Comercial USD", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ValidationStatus", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Pedimento, Invoice o Empresa", "text"),
        new BrowserFilterDto("customsPort", "Aduana", "text")
        }
        },
        storedProcedure: "stp_PedimentosComercioExterior_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-flete-permisionarios",
        Title = "Pólizas de Liquidación de Fletes Terceros y Retención 4% LIVA",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentFolio", "Folio Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("GrossFreightAmount", "Flete Bruto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ManeuversAndAccessorials", "Maniobras/Estadías", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IvaAmount", "IVA (16%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IvaWithholdingAmount", "Retención IVA (4%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAdvancesDeduction", "Deducción Anticipos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetPayableAmount", "Neto a Pagar", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SettlementDateUtc", "Fecha Liquidación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Permisionario", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_DocumentarViajesPagoPropietario_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-facturas-permisionarios",
        Title = "Conciliación CxP de Facturas de Permisionarios contra Liquidaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CfdiUuid", "UUID Fiscal (CFDI)", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura", "string", null, true, "center"),
        new BrowserColumnDto("CarrierName", "Transportista Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("SettlementFolio", "Liquidación Vinculada", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceTotalAmount", "Total Factura", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("InvoiceIvaWithheld", "IVA Retenido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SatBlacklistCompliant", "Cumplimiento 69-B", "boolean", null, true, "center"),
        new BrowserColumnDto("ReconciliationStatus", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ReconciliationRemarks", "Observaciones", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por UUID, Factura o Permisionario", "text"),
        new BrowserFilterDto("reconciliationStatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ConciliarViajesPermisionario_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-cartas-porte-sat",
        Title = "Bandeja de Cartas Porte SAT 3.1 (Ingreso y Traslado)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Series", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CfdiType", "Tipo CFDI", "string", null, true, "center"),
        new BrowserColumnDto("IdCCP", "IdCCP (SAT 3.1)", "string", null, true, "center"),
        new BrowserColumnDto("SatUuid", "Folio Fiscal SAT (UUID)", "string", null, true, "center"),
        new BrowserColumnDto("CustomerBusinessName", "Cliente Remitente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("GrossWeightTotalKg", "Peso Total (Kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCargoItemsCount", "Mercancías", "number", null, true, "center"),
        new BrowserColumnDto("TotalFreightAmount", "Flete Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IssuedAtUtc", "Fecha Emisión", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus Timbrado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, UUID o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus", "text"),
        new BrowserFilterDto("cfdiType", "Tipo Comprobante", "text")
        }
        },
        storedProcedure: "stp_CartaPorte_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "detalle-mercancias-carta-porte",
        Title = "Desglose de Mercancías y Materiales Peligrosos NOM-002",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CartaPorteDocumentId", "ID Documento", "number", null, true, "center"),
        new BrowserColumnDto("SatProductServiceCode", "Clave Prod SAT", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción Mercancía", "string", null, true, "left"),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("SatUnitCode", "Unidad SAT", "string", null, true, "center"),
        new BrowserColumnDto("WeightInKg", "Peso (Kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("IsHazardousMaterial", "Es HazMat", "boolean", null, true, "center"),
        new BrowserColumnDto("HazardousMaterialKey", "Clave NOM-002", "string", null, true, "center"),
        new BrowserColumnDto("PackagingTypeKey", "Tipo Embalaje", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedCommercialValue", "Valor Estimado", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Clave SAT o Descripción", "text"),
        new BrowserFilterDto("isHazardous", "Solo HazMat", "boolean")
        }
        },
        storedProcedure: "stp_CartaPorteMercancias_Grid_v1"
        );
    }
}
