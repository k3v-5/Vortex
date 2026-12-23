using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-casetas-peaje",
        Title = "Catálogo Maestro de Plazas de Cobro y Casetas de Peaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BoothCode", "Código Caseta", "string", null, true, "center"),
        new BrowserColumnDto("BoothName", "Nombre Plaza de Cobro", "string", null, true, "left"),
        new BrowserColumnDto("HighwaySection", "Tramo Carretero", "string", null, true, "left"),
        new BrowserColumnDto("ConcessionaireName", "Concesionaria", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("RateC5", "Tarifa C5 (Tracto)", "number", null, true, "right"),
        new BrowserColumnDto("RateC9", "Tarifa C9 (Full)", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Nombre o Código", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Casetas_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-tags-telepeaje",
        Title = "Inventario y Asignación de Tags de Telepeaje (IAVE / TeleVía)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TagNumber", "Número de Tag", "string", null, true, "center"),
        new BrowserColumnDto("TagProvider", "Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("AssignedVehicleEconomicNumber", "Unidad Asignada", "string", null, true, "center"),
        new BrowserColumnDto("AssignedDriverFullName", "Operador Responsable", "string", null, true, "left"),
        new BrowserColumnDto("BalanceAmount", "Saldo Disponible", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Tag o Unidad", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("TagProvider", "Proveedor", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ElectronicTollTags_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "configuracion-rutas-casetas",
        Title = "Configuración de Rutas Carreteras con Casetas de Peaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RouteCode", "Código Ruta", "string", null, true, "center"),
        new BrowserColumnDto("RouteName", "Nombre de la Ruta", "string", null, true, "left"),
        new BrowserColumnDto("OriginCity", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalDistanceKm", "Distancia (km)", "number", null, true, "right"),
        new BrowserColumnDto("ExpectedTollCostC5", "Costo Esperado C5", "number", null, true, "right"),
        new BrowserColumnDto("ExpectedTollCostC9", "Costo Esperado C9", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Ruta u Origen/Destino", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RutaCasetas_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-casetas-iave",
        Title = "Bitácora y Conciliación de Cruces Telepeaje IAVE vs Viajes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CrossFolio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("TagNumber", "Tag", "string", null, true, "center"),
        new BrowserColumnDto("TollBoothName", "Plaza de Cobro", "string", null, true, "left"),
        new BrowserColumnDto("VehicleEconomicNumber", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("TripAssignmentFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("CrossDateUtc", "Fecha/Hora Cruce", "date", null, true, "center"),
        new BrowserColumnDto("DebitedAmount", "Importe Debitado", "number", null, true, "right"),
        new BrowserColumnDto("MatchedStatus", "Estatus Match", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Folio o Tag", "text"),
        new BrowserFilterDto("MatchedStatus", "Estatus Conciliación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConciliacionCasetasIave_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-casetas-factura-cfdi",
        Title = "Conciliación y Auditoría Fiscal de Facturas CFDI de Casetas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CrossFolio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("TollBoothName", "Caseta", "string", null, true, "left"),
        new BrowserColumnDto("VehicleEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("SatInvoiceUuid", "UUID Fiscal CFDI", "string", null, true, "center"),
        new BrowserColumnDto("DebitedAmount", "Monto", "number", null, true, "right"),
        new BrowserColumnDto("IsApprovedForSettlement", "Aprobado Liquidación", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por UUID o Folio", "text")
        }
        },
        storedProcedure: "stp_ConciliarCasetasFactura_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-aclaraciones-disputas",
        Title = "Auditoría de Aclaraciones y Reclamaciones de Peaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ClaimFolio", "Folio Aclaración", "string", null, true, "center"),
        new BrowserColumnDto("TagNumber", "Tag", "string", null, true, "center"),
        new BrowserColumnDto("DisputeReason", "Motivo de Disputa", "string", null, true, "left"),
        new BrowserColumnDto("ClaimAmount", "Monto Reclamado", "number", null, true, "right"),
        new BrowserColumnDto("RefundAmount", "Monto Bonificado", "number", null, true, "right"),
        new BrowserColumnDto("ConcessionaireTicketNumber", "Ticket Concesionaria", "string", null, true, "center"),
        new BrowserColumnDto("ClaimStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ClaimStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AclaracionCasetas_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-vales-comedor",
        Title = "Control y Emisión de Vales Digitales de Alimentos (QR/RFID)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Cupón", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("JobPosition", "Puesto", "string", null, true, "left"),
        new BrowserColumnDto("ServiceType", "Servicio", "string", null, true, "center"),
        new BrowserColumnDto("ValidDateUtc", "Fecha Validez", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("AgreedMealPrice", "Precio Platillo", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CompanySubsidyAmount", "Subsidio Patrón", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EmployeePayrollDeductionAmount", "Descuento Nómina", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("QrSecurityToken", "Token QR", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ValesComedor_SelectBrowser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliar-vales-maniobras",
        Title = "Auditoría y Conciliación de Vales de Maniobra vs Facturas CxP",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ProviderName", "Proveedor Maniobras", "string", null, true, "left"),
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceTotalAmount", "Monto Factura", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ManeuverVoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("VoucherTotalAmount", "Monto Vale", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DiscrepancyAmount", "Discrepancia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ReconciliationDateUtc", "Fecha Conciliación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ReconciledBy", "Conciliado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio / Proveedor / Factura", "text")
        }
        },
        storedProcedure: "stp_ConciliarValeManiobrasFactura_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-vale-maniobra",
        Title = "Padrón y Control de Vales de Maniobra (Carga / Descarga)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor de Maniobras", "string", null, true),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("TractorUnitCode", "Unidad Tracto", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("Amount", "Monto ($)", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("VoucherDateUtc", "Fecha", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Status", "Estatus Vale", "string", null, true, "center"),
        new BrowserColumnDto("BaseLocationCode", "Base", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Proveedor u Operador", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ValeManiobras_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliar-maniobras-factura",
        Title = "Conciliación de Vales de Maniobra contra Facturas de Proveedores (CXP)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("InvoiceFolio", "Factura Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true),
        new BrowserColumnDto("ManeuverVoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceTotalAmount", "Monto Factura", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("VoucherAmount", "Monto Vale", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("VarianceAmount", "Diferencia", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("ReconciledByUser", "Conciliador", "string", null, true),
        new BrowserColumnDto("ReconciliationDateUtc", "Fecha Conciliación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Factura o Vale", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ConciliarValeManiobrasFactura_Select"
        );
    }
}
