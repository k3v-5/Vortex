using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Procurement;

public static class ProcurementBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-contrarecibos-proveedores",
        Title = "Auditoría de Contra-Recibos y Plazos de Crédito Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ContraReceiptFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("VendorBusinessName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ReceivedByEmployeeName", "Recibido Por", "string", null, true, "left"),
        new BrowserColumnDto("ApprovedBySupervisorName", "Aprobado Por", "string", null, true, "left"),
        new BrowserColumnDto("PaymentTermsNotes", "Condiciones Crédito", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Monto Total ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus CxP", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ContraReciboProveedores_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-bultos-guias-ltl",
        Title = "Inventario y Trazabilidad de Guías y Bultos LTL Recolectados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WaybillTrackingCode", "No. Guía / Tracking", "string", null, true, "center"),
        new BrowserColumnDto("ProductDescription", "Descripción Mercancía", "string", null, true, "left"),
        new BrowserColumnDto("PackagingTypeCode", "Embalaje", "string", null, true, "center"),
        new BrowserColumnDto("QuantityPieces", "Piezas", "number", null, true, "right"),
        new BrowserColumnDto("GrossWeightKg", "Peso Bruto (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("VolumetricWeightKg", "Peso Volumétrico (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("BillableWeightKg", "Peso Facturable (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("IsHazardousMaterial", "Material Peligroso", "boolean", null, true, "center"),
        new BrowserColumnDto("DeclaredCommercialValue", "Valor Declarado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsScannedAtPickup", "Escaneado Origen", "boolean", null, true, "center"),
        new BrowserColumnDto("IsScannedAtCrossDockHub", "En Hub Cross-Dock", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Guía o Mercancía", "text"),
        new BrowserFilterDto("IsHazardousMaterial", "Peligroso", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_BultosGuiasLtl_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-equipos-telefonia",
        Title = "Inventario Maestro de Dispositivos Móviles, Tablets y Rugerizados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("Imei", "IMEI (15 dígitos)", "string", null, true, "center"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("DeviceType", "Tipo Equipo", "string", null, true, "center"),
        new BrowserColumnDto("InternalStorage", "Almacenamiento", "string", null, true, "center"),
        new BrowserColumnDto("BatteryHealthPercentage", "Salud Batería (%)", "number", null, true, "center"),
        new BrowserColumnDto("MdmEnrolled", "MDM Activo", "boolean", null, true, "center"),
        new BrowserColumnDto("CommercialValue", "Valor Comercial", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("DeviceType", "Tipo de Dispositivo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Telefonia_EquiposSelect"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-chips-sim",
        Title = "Padrón de Tarjetas SIM, Líneas Celulares y Roaming",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SimCardIccid", "ICCID SIM", "string", null, true, "center"),
        new BrowserColumnDto("PhoneNumber", "Número Telefónico", "string", null, true, "center"),
        new BrowserColumnDto("NetworkShortNumber", "Marcación Corta", "string", null, true, "center"),
        new BrowserColumnDto("CarrierCompany", "Compañía / Carrier", "string", null, true, "center"),
        new BrowserColumnDto("BillingCutoffDay", "Día de Corte", "number", null, true, "center"),
        new BrowserColumnDto("CorporateAccountNumber", "Cuenta Corporativa", "string", null, true, "center"),
        new BrowserColumnDto("RoamingEnabled", "Roaming Binacional", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("CarrierCompany", "Proveedor", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Telefonia_ChipSelect"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-accesorios-telefonia",
        Title = "Catálogo y Existencias de Accesorios de Telefonía",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccessoryType", "Tipo Accesorio", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("SerialNumber", "No. Serie", "string", null, true, "center"),
        new BrowserColumnDto("ConditionState", "Condición", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("CommercialValue", "Valor Comercial", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("AccessoryType", "Tipo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Telefonia_AccesoriosSelect"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-catering-proveedor",
        Title = "Conciliación Mensual de Consumos con Concesionario de Catering",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("CateringVendorName", "Proveedor Catering", "string", null, true, "left"),
        new BrowserColumnDto("FiscalYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("FiscalMonth", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("TotalMealsRecordedByFacility", "Comidas Registradas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalMealsInvoicedByVendor", "Comidas Facturadas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("DiscrepancyMealsCount", "Discrepancia Platillos", "number", "#,##0", true, "right"),
        new BrowserColumnDto("FacilityTotalAmount", "Monto Validado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VendorInvoicedAmount", "Monto Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DiscrepancyAmount", "Diferencia ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("FinalApprovedPaymentAmount", "Total Aprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ComedorConciliacion_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pricing-bandeja-entrada",
        Title = "Bandeja de Entrada de Solicitudes de Cotización y Pricing",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("QuotationFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true),
        new BrowserColumnDto("OriginLocationName", "Origen", "string", null, true),
        new BrowserColumnDto("DestinationLocationName", "Destino", "string", null, true),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("TotalFreightOffered", "Flete Ofertado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Pricing_BandejaEntrada_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-cxp-aplicacion",
        Title = "Reporte de Aplicación de Pagos y Liquidaciones a Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AmountPaid", "Monto Liquidado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PendingBalance", "Saldo Insoluto", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Factura o Proveedor", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ValidaEstatusPagos_NeteoCXP"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autoriza-anticipo-proveedor-monitor",
        Title = "Monitor y Autorización de Anticipos de Fondos a Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Solicitud", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("VendorRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("BankName", "Banco Destino", "string", null, true, "center"),
        new BrowserColumnDto("RequestedAmount", "Monto Solicitado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("AmortizedAmount", "Monto Amortizado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RemainingBalance", "Saldo por Amortizar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus Anticipo", "string", null, true, "center"),
        new BrowserColumnDto("RequestedByUser", "Solicitado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Solicitud o Proveedor", "text"),
        new BrowserFilterDto("Status", "Estatus Anticipo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "Stp_reporteAnticipoProveedor"
        );
    }
}
