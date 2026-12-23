using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "vales-combustible-ruta",
        Title = "Control de Vales Electrónicos de Combustible en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("StationName", "Estación Servicio", "string", null, true, "left"),
        new BrowserColumnDto("StationBrandCode", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedLiters", "Litros Autorizados", "number", null, true, "right"),
        new BrowserColumnDto("ConfirmedLiters", "Litros Despachados", "number", null, true, "right"),
        new BrowserColumnDto("ConfirmedTotalAmount", "Total Confirmado", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus Vale", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("StationBrandCode", "Marca", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ValesCombustibleRuta_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-combustible-cxp",
        Title = "Conciliación de Combustible vs Facturación Proveedores (CxP)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReconciliationFolio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor / Gasolinera", "string", null, true, "left"),
        new BrowserColumnDto("PeriodStartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PeriodEndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalVouchersCount", "Total Vales", "number", null, true, "center"),
        new BrowserColumnDto("TotalInvoicedAmount", "Importe Factura", "number", null, true, "right"),
        new BrowserColumnDto("TotalVoucherAmount", "Importe Vales", "number", null, true, "right"),
        new BrowserColumnDto("AmountDiscrepancy", "Diferencia ($)", "number", null, true, "right"),
        new BrowserColumnDto("ReconciliationStatus", "Resultado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ReconciliationStatus", "Resultado", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("VendorName", "Proveedor", "text")
        }
        },
        storedProcedure: "stp_ConciliacionCombustibleCxP_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "transacciones-cruces-peaje",
        Title = "Monitor de Transacciones y Cruces en Casetas de Peaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Transacción", "string", null, true, "center"),
        new BrowserColumnDto("TagSerialNumber", "Tag", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("BoothName", "Caseta", "string", null, true, "left"),
        new BrowserColumnDto("CrossingTimestampUtc", "Fecha Cruce", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("RegisteredAxles", "Ejes Registrados", "number", null, true, "center"),
        new BrowserColumnDto("ChargedAmount", "Importe Cobrado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsPlannedRoute", "Ruta Planeada", "boolean", null, true, "center"),
        new BrowserColumnDto("RouteDeviationAlert", "Alerta Desvío", "boolean", null, true, "center"),
        new BrowserColumnDto("ReconciliationStatus", "Conciliación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ReconciliationStatus", "Estatus Conciliación", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("IsPlannedRoute", "En Ruta", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RouteDeviationAlert", "Con Desvío", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CrucesPeaje_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "vales-maniobra-intermodal",
        Title = "Control de Vales de Maniobra y Cruces Ferroviarios Intermodales (Ferromex / CPKC)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("ManeuverType", "Tipo Maniobra", "string", null, true, "center"),
        new BrowserColumnDto("AssignedVehicle", "Unidad / Contenedor", "string", null, true, "center"),
        new BrowserColumnDto("TerminalOrLocation", "Terminal / Rampa", "string", null, true, "left"),
        new BrowserColumnDto("RailroadCarrier", "Línea Ferroviaria", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatWithholdingAmount", "Retención IVA (4%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Neto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RequiresDualAuthorization", "Doble Firma", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ManeuverType", "Tipo Maniobra", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("RailroadCarrier", "Ferrocarril", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ValesManiobraIntermodal_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-peajes-cxp",
        Title = "Conciliación Mensual de Peajes y Tags vs Facturación CFDI (CxP)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReconciliationFolio", "Folio Conciliación", "string", null, true, "center"),
        new BrowserColumnDto("TagProvider", "Proveedor Telepeaje", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceUuid", "UUID Factura CFDI", "string", null, true, "center"),
        new BrowserColumnDto("PeriodStartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PeriodEndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalCrossingsCount", "Cruces Conciliados", "number", null, true, "center"),
        new BrowserColumnDto("InvoicedAmount", "Importe Facturado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CalculatedTollAmount", "Importe Registrado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AmountDiscrepancy", "Diferencia ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciliationStatus", "Estatus Conciliación", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("TagProvider", "Proveedor", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("ReconciliationStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConciliacionPeajesCxP_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rendimiento-diesel-thermo",
        Title = "Control de Consumo, Horómetros y Rendimiento de Diésel de Refrigeración",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("ReeferEquipmentCode", "Termógrafo", "string", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TotalOperatingHours", "Horas Operación", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LoadedLiters", "Litros Cargados", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ActualRateLitersPerHour", "Rendimiento Real (Lts/Hr)", "number", "#0.00", true, "right"),
        new BrowserColumnDto("StandardExpectedRateLitersPerHour", "Rendimiento Meta (Lts/Hr)", "number", "#0.00", true, "right"),
        new BrowserColumnDto("DifferenceLiters", "Diferencia Litros", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("ExcessiveConsumptionPenaltyAmount", "Penalización ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EfficiencyStatus", "Estatus Eficiencia", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("EfficiencyStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RendimientoDieselThermo_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reclamaciones-dano-carga",
        Title = "Reclamaciones de Daño, Merma y Averías de Mercancía",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ClaimFolio", "Folio Reclamo", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerBusinessName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("GoodsDescription", "Mercancía Afectada", "string", null, true, "left"),
        new BrowserColumnDto("DamageOrigin", "Causa Avería", "string", null, true, "center"),
        new BrowserColumnDto("ClaimedDamageAmount", "Monto Reclamado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DeductibleTotalAmount", "Deducible", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CompanyAbsorbedDeductibleAmount", "Deducible Empresa", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperatorPayrollChargeAmount", "Cargo Operador (LFT)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ClaimStatus", "Estatus Reclamo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("ClaimStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReclamacionesDanoCarga_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "configuracion-bahias-cajones",
        Title = "Estructura de Bahías, Rampas y Cajones de Estacionamiento",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SlotNumber", "Bahía / Cajón", "string", null, true, "center"),
        new BrowserColumnDto("BlockZone", "Zona / Bloque", "string", null, true, "center"),
        new BrowserColumnDto("SlotType", "Tipo Bahía", "string", null, true, "center"),
        new BrowserColumnDto("OccupancyStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CurrentTrailerEconomicNumber", "Remolque Asignado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Bahía", "text"),
        new BrowserFilterDto("SlotType", "Tipo", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("OccupancyStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_PatiosEstacionamientoCajones_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "control-entradas-salidas-patio",
        Title = "Control de Accesos en Caseta (Gate Check-In / Check-Out)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccessFolio", "Folio Acceso", "string", null, true, "center"),
        new BrowserColumnDto("AccessType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("Trailer1EconomicNumber", "Remolque 1", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Inspection17PointsPassed", "17 Pts Seguridad", "boolean", null, true, "center"),
        new BrowserColumnDto("AccessDateUtc", "Fecha Acceso", "date", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Folio o Unidad", "text"),
        new BrowserFilterDto("AccessType", "Tipo Acceso", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_EntradaSalidaPatio_Select"
        );
    }
}
