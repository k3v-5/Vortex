using System;
using System.Collections.Generic;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Services;

public partial class DynamicBrowserService
{
    private static void ProjectCanonicalAliases(IDictionary<string, object?> row)
    {
        // 1. Primary Identifiers
        if (row.TryGetValue("Id", out var idVal) && !row.ContainsKey("ID"))
            row["ID"] = idVal;
        else if (row.TryGetValue("ID", out var idUpperVal) && !row.ContainsKey("Id"))
            row["Id"] = idUpperVal;

        // 2. Company
        if (row.TryGetValue("CompanyId", out var rowCompVal) && !row.ContainsKey("idEmpresa"))
            row["idEmpresa"] = rowCompVal;
        else if (row.TryGetValue("idEmpresa", out var rowEmpVal) && !row.ContainsKey("CompanyId"))
            row["CompanyId"] = rowEmpVal;

        // 3. Names and Descriptions
        if (row.TryGetValue("LegalName", out var legalName) && legalName != null)
        {
            if (!row.ContainsKey("Razon")) row["Razon"] = legalName;
            if (!row.ContainsKey("RazonSocial")) row["RazonSocial"] = legalName;
            if (!row.ContainsKey("Nombre")) row["Nombre"] = legalName;
            if (!row.ContainsKey("Cliente")) row["Cliente"] = legalName;
            if (!row.ContainsKey("Proveedor")) row["Proveedor"] = legalName;
        }
        else if (row.TryGetValue("CommercialName", out var commName) && commName != null)
        {
            if (!row.ContainsKey("Razon")) row["Razon"] = commName;
            if (!row.ContainsKey("Nombre")) row["Nombre"] = commName;
            if (!row.ContainsKey("NombreComercial")) row["NombreComercial"] = commName;
        }
        else if (row.TryGetValue("FullName", out var fullName) && fullName != null)
        {
            if (!row.ContainsKey("Nombre")) row["Nombre"] = fullName;
            if (!row.ContainsKey("NombreCompleto")) row["NombreCompleto"] = fullName;
            if (!row.ContainsKey("Operador")) row["Operador"] = fullName;
        }
        else if (row.TryGetValue("Name", out var nameVal) && nameVal != null)
        {
            if (!row.ContainsKey("Nombre")) row["Nombre"] = nameVal;
            if (!row.ContainsKey("Descripcion")) row["Descripcion"] = nameVal;
        }
        else if (row.TryGetValue("Nombre", out var esNameVal) && esNameVal != null)
        {
            if (!row.ContainsKey("Name")) row["Name"] = esNameVal;
            if (!row.ContainsKey("LegalName")) row["LegalName"] = esNameVal;
        }

        // 4. Tax Identification (RFC)
        if (row.TryGetValue("TaxId", out var taxIdVal) && !row.ContainsKey("RFC"))
            row["RFC"] = taxIdVal;
        else if (row.TryGetValue("Rfc", out var rfcVal) && !row.ContainsKey("RFC"))
            row["RFC"] = rfcVal;
        else if (row.TryGetValue("RFC", out var rfcUpperVal))
        {
            if (!row.ContainsKey("Rfc")) row["Rfc"] = rfcUpperVal;
            if (!row.ContainsKey("TaxId")) row["TaxId"] = rfcUpperVal;
        }

        // 5. Codes and Numbers
        if (row.TryGetValue("Code", out var codeVal))
        {
            if (!row.ContainsKey("Codigo")) row["Codigo"] = codeVal;
            if (!row.ContainsKey("Clave")) row["Clave"] = codeVal;
        }
        else if (row.TryGetValue("Codigo", out var esCodeVal))
        {
            if (!row.ContainsKey("Code")) row["Code"] = esCodeVal;
        }
        else if (row.TryGetValue("Clave", out var esClaveVal))
        {
            if (!row.ContainsKey("Code")) row["Code"] = esClaveVal;
        }

        // 6. Economic & Plate Numbers
        if (row.TryGetValue("EconomicNumber", out var rowEconVal))
        {
            if (!row.ContainsKey("NoEconomico")) row["NoEconomico"] = rowEconVal;
            if (!row.ContainsKey("NumEconomico")) row["NumEconomico"] = rowEconVal;
        }
        else if (row.TryGetValue("NoEconomico", out var rowNoEconVal) && !row.ContainsKey("EconomicNumber"))
        {
            row["EconomicNumber"] = rowNoEconVal;
        }

        if (row.TryGetValue("PlateNumber", out var rowPlateVal) && !row.ContainsKey("Placas"))
            row["Placas"] = rowPlateVal;
        else if (row.TryGetValue("Placas", out var rowPlacasVal) && !row.ContainsKey("PlateNumber"))
            row["PlateNumber"] = rowPlacasVal;

        // 7. Contact & Geography
        if (row.TryGetValue("PhoneNumber", out var phoneVal) && !row.ContainsKey("Telefono"))
            row["Telefono"] = phoneVal;
        else if (row.TryGetValue("Phone", out var pVal) && !row.ContainsKey("Telefono"))
            row["Telefono"] = pVal;

        if (row.TryGetValue("State", out var stateVal) && !row.ContainsKey("Estado"))
            row["Estado"] = stateVal;
        if (row.TryGetValue("Municipality", out var munVal) && !row.ContainsKey("Municipio"))
            row["Municipio"] = munVal;
        if (row.TryGetValue("State", out var stVal) && row.TryGetValue("Municipality", out var mVal) && !row.ContainsKey("EdoMun"))
            row["EdoMun"] = $"{stVal} / {mVal}";

        // 8. Locations
        if (row.TryGetValue("OriginLocation", out var origVal) && !row.ContainsKey("Origen"))
            row["Origen"] = origVal;
        if (row.TryGetValue("DestinationLocation", out var destVal) && !row.ContainsKey("Destino"))
            row["Destino"] = destVal;

        // 9. Inventory Stock
        if (row.TryGetValue("CurrentStock", out var stockVal) && !row.ContainsKey("Existencia"))
            row["Existencia"] = stockVal;
        else if (row.TryGetValue("Existencia", out var esStockVal) && !row.ContainsKey("CurrentStock"))
            row["CurrentStock"] = esStockVal;

        // 10. Financial Amounts
        if (row.TryGetValue("Subtotal", out var subVal) && !row.ContainsKey("SubTotal"))
            row["SubTotal"] = subVal;
        if (row.TryGetValue("Total", out var totVal))
        {
            if (!row.ContainsKey("ImporteTotal")) row["ImporteTotal"] = totVal;
            if (!row.ContainsKey("Importe")) row["Importe"] = totVal;
        }

        // 11. Status
        if (row.TryGetValue("StatusId", out var rowStIdVal))
        {
            if (!row.ContainsKey("Status")) row["Status"] = rowStIdVal;
            if (!row.ContainsKey("Estatus")) row["Estatus"] = rowStIdVal;
        }

        // 12. Dates
        if (row.TryGetValue("CreatedAtUtc", out var createdVal))
        {
            if (!row.ContainsKey("Fecha")) row["Fecha"] = createdVal;
            if (!row.ContainsKey("FechaCreacion")) row["FechaCreacion"] = createdVal;
        }
    }

    private static void RegisterMissingDomainBrowsers(Action<BrowserMetadataDto, string> register)
    {
        register(new BrowserMetadataDto
        {
            Key = "BRW_MAPA_DISTRIBUIDORES",
            Title = "Mapa de Distribuidores",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
                new BrowserColumnDto("LegalName", "Distribuidor", "string", null, true, "left"),
                new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
                new BrowserColumnDto("Municipality", "Municipio", "string", null, true, "center"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("State", "Estado", "text")
            }
        }, "usp_Commercial_DistributorMap_List");

        register(new BrowserMetadataDto
        {
            Key = "BRW_MAPA_LOCALIDADES",
            Title = "Mapa de Localidades",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("Code", "Clave", "string", null, true, "center"),
                new BrowserColumnDto("Name", "Localidad", "string", null, true, "left"),
                new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
                new BrowserColumnDto("Municipality", "Municipio", "string", null, true, "center"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("State", "Estado", "text")
            }
        }, "usp_Fleet_LocalityMap_List");

        register(new BrowserMetadataDto
        {
            Key = "areas-trabajo",
            Title = "Áreas de Trabajo",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("Code", "Clave", "string", null, true, "center"),
                new BrowserColumnDto("Name", "Área", "string", null, true, "left"),
                new BrowserColumnDto("Description", "Descripción", "string", null, true, "left"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
            }
        }, "usp_Master_WorkArea_List");

        register(new BrowserMetadataDto
        {
            Key = "brw-autoriza-orden-compra",
            Title = "Autorización de Órdenes de Compra",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
                new BrowserColumnDto("Vendor", "Proveedor", "string", null, true, "left"),
                new BrowserColumnDto("Total", "Importe Total", "currency", "$#,##0.00", true, "right"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
                new BrowserColumnDto("Date", "Fecha", "date", "yyyy-MM-dd", true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
            }
        }, "usp_Billing_PurchaseOrderAuthorization_List");

        register(new BrowserMetadataDto
        {
            Key = "brw-liquidaciones-socios",
            Title = "Liquidaciones a Socios Comerciales",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
                new BrowserColumnDto("Partner", "Socio Comercial", "string", null, true, "left"),
                new BrowserColumnDto("Total", "Monto Liquidado", "currency", "$#,##0.00", true, "right"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
                new BrowserColumnDto("Date", "Fecha", "date", "yyyy-MM-dd", true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
            }
        }, "usp_Billing_PartnerSettlement_List");

        register(new BrowserMetadataDto
        {
            Key = "eventos-bitacora-grid",
            Title = "Eventos de Bitácora y Rastreo",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("Folio", "Folio Viaje", "string", null, true, "center"),
                new BrowserColumnDto("Event", "Evento", "string", null, true, "left"),
                new BrowserColumnDto("Location", "Ubicación", "string", null, true, "left"),
                new BrowserColumnDto("Timestamp", "Fecha y Hora", "date", "yyyy-MM-dd HH:mm", true, "center"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("Event", "Evento", "text")
            }
        }, "usp_Fleet_BinnacleEvent_List");
    }

    private void RegisterBrowserAliases()
    {
        void Alias(string aliasKey, string targetKey)
        {
            if (_metadataRegistry.TryGetValue(targetKey, out var meta) &&
                _procedureRegistry.TryGetValue(targetKey, out var sp))
            {
                _metadataRegistry[aliasKey] = meta;
                _procedureRegistry[aliasKey] = sp;
            }
        }

        Alias("work-orders", "ordenes-mantenimiento");
        Alias("Workshop.WorkOrderBrowser", "ordenes-mantenimiento");
        Alias("Workshop.MaintenanceOrderBrowser", "ordenes-mantenimiento");
        Alias("ordenes-trabajo", "ordenes-mantenimiento");
        Alias("invoices", "reporte-facturacion");
        Alias("Billing.CfdiInvoiceBrowser", "reporte-facturacion");
        Alias("assignment-orders", "ordenes-asignacion");
        Alias("Fleet.AssignmentOrderBrowser", "ordenes-asignacion");
        Alias("trip-logistics", "ordenes-asignacion");
        Alias("Fleet.TripLogisticsBrowser", "ordenes-asignacion");
        Alias("purchase-orders", "ordenes-compra-monitor");
        Alias("Workshop.PurchaseOrderBrowser", "ordenes-compra-monitor");
        Alias("settlements", "monitor-liquidaciones-viaje");
        Alias("Payroll.TripSettlementBrowser", "monitor-liquidaciones-viaje");
        Alias("tanks", "control-cargas-diesel");
        Alias("dispatch", "control-cargas-diesel");
        Alias("loans", "control-prestamos-empleados");
        Alias("Payroll.EmployeePersonalLoanBrowser", "control-prestamos-empleados");
        Alias("employees", "lista-raya-periodo");
        Alias("Payroll.EmployeeBrowser", "lista-raya-periodo");
        Alias("accounts", "cuentas-bancarias-corporativas-grid");
        Alias("Treasury.BankAccountBrowser", "cuentas-bancarias-corporativas-grid");
        Alias("reconciliation", "monitor-conciliaciones-bancarias");
        Alias("Treasury.BankReconciliationBrowser", "monitor-conciliaciones-bancarias");
        Alias("petty-cash", "brw-movimiento-caja-chica-rep");
        Alias("Treasury.PettyCashFundBrowser", "brw-movimiento-caja-chica-rep");
        Alias("customers", "reporte-convenios-grid");
        Alias("Commercial.CustomerBrowser", "reporte-convenios-grid");
        Alias("agreements", "reporte-convenios-grid");
        Alias("Commercial.CommercialAgreementBrowser", "reporte-convenios-grid");
        Alias("units", "unidades-flota-grid");
        Alias("Fleet.UnitBrowser", "unidades-flota-grid");
        Alias("trailers", "disponibilidad-remolques");
        Alias("Fleet.TrailerBrowser", "disponibilidad-remolques");
        Alias("routes", "rutas");
        Alias("Fleet.RouteBrowser", "rutas");
        Alias("tires", "activos-llantas-grid");
        Alias("Workshop.TireAssetBrowser", "activos-llantas-grid");
        Alias("payment-complements", "reporte-facturacion");
        Alias("Billing.PaymentComplementBrowser", "reporte-facturacion");
        Alias("credit-notes", "reporte-facturacion");
        Alias("Billing.CreditNoteBrowser", "reporte-facturacion");
        Alias("Fuel.BulkStorageTankBrowser", "control-cargas-diesel");
        Alias("Fuel.FuelDispatchBrowser", "control-cargas-diesel");
        Alias("companies", "empresas-corporativo-grid");
        Alias("Master.CompanyBrowser", "empresas-corporativo-grid");
        Alias("tenant-rules", "reglas-negocio-empresa-grid");
        Alias("Master.TenantBusinessRuleBrowser", "reglas-negocio-empresa-grid");
        Alias("users", "usuarios-sistema-grid");
        Alias("Master.UserBrowser", "usuarios-sistema-grid");
    }
}
