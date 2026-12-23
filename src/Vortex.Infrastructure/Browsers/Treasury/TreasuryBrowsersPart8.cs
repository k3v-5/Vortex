using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-depositos-viaticos",
        Title = "Reporte de Dispersiones y Transferencias Bancarias a Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Depósito", "number"),
        new("FolioViatico", "Folio Viático", "string"),
        new("Fecha", "Fecha Transferencia", "date"),
        new("Banco", "Institución Bancaria", "string"),
        new("CuentaPropia", "Cuenta Origen", "string"),
        new("CuentaTercero", "Cuenta Operador / CLABE", "string"),
        new("Referencia", "Referencia / Rastreo", "string"),
        new("Importe", "Importe Dispersado", "currency"),
        new("Beneficiario", "Beneficiario", "string"),
        new("RazonDeMovimiento", "Tipo Movimiento", "string"),
        new("Estatus", "Estatus Bancario", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Cuenta", "Cuenta Bancaria", "string"),
        new("beneficiario", "Beneficiario", "string")
        }
        },
        storedProcedure: "stp_ReporteDetalleMovimientosBancoConBitacora"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-resumen-saldos-viaticos",
        Title = "Resumen Analítico de Saldos y Conciliación de Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Viático", "number"),
        new("Folio", "Folio Viático", "string"),
        new("Trabajador", "Operador / Empleado", "string"),
        new("ImporteSolicitado", "Monto Solicitado", "currency"),
        new("ImporteDepositos", "Total Dispersado", "currency"),
        new("ImporteComprobado", "Total Comprobado", "currency"),
        new("ImporteAutorizado", "Total Aceptado", "currency"),
        new("SaldoPendiente", "Saldo a Cargo Operador", "currency"),
        new("SaldoAFavor", "Saldo a Reembolsar", "currency"),
        new("Estatus", "Estatus Viático", "string"),
        new("FechaLiquidacion", "Fecha Liquidación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Búsqueda Rápida", "string"),
        new("Trabajador", "Operador", "string"),
        new("Estatus", "Estatus Conciliación", "string")
        }
        },
        storedProcedure: "stp_Reporte_SaldoDeViaticos_a_Convenio_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-edo-cta-caja-chica",
        Title = "Estado de Cuenta de Caja Chica y Saldos de Terminales",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FundCode", "Código Fondo", "string"),
        new("FundName", "Nombre de Caja Chica", "string"),
        new("TerminalOrHub", "Terminal", "string"),
        new("CustodianEmployeeName", "Custodio Responsable", "string"),
        new("AssignedAmount", "Monto Asignado", "currency"),
        new("CurrentBalance", "Saldo Disponible", "currency"),
        new("Status", "Estatus Fondo", "badge"),
        new("AccountingAccountCode", "Cuenta Contable", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Fondo / Custodio / Terminal", "string"),
        new("Status", "Estatus Fondo", "string")
        }
        },
        storedProcedure: "stp_CajaChica_EdoCta_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-confirma",
        Title = "Confirmación de Desembolsos y Entrega de Efectivo",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("MovementFolio", "Folio Movimiento", "string"),
        new("BeneficiaryOrPayee", "Beneficiario / Proveedor", "string"),
        new("TotalAmount", "Monto Entregado", "currency"),
        new("MovementDate", "Fecha Entrega", "date"),
        new("ApprovalStatus", "Estatus", "badge"),
        new("ApprovedBy", "Confirmado Por", "string"),
        new("ApprovedAtUtc", "Fecha Confirmación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Beneficiario", "string")
        }
        },
        storedProcedure: "stp_CajaChica_Confirmaciones_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-de-comprobacion-caja-chica",
        Title = "Reporte de Comprobaciones Fiscales y Desglose de Gastos Menores",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("MovementFolio", "Folio Vale", "string"),
        new("ExpenseConceptName", "Concepto de Gasto", "string"),
        new("SupplierName", "Proveedor", "string"),
        new("SupplierTaxId", "RFC Proveedor", "string"),
        new("FiscalUuid", "UUID SAT", "string"),
        new("Subtotal", "Subtotal", "currency"),
        new("Taxes", "IVA", "currency"),
        new("Total", "Total Facturado", "currency"),
        new("IsDeductibleSat", "Deducible SAT", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / RFC / UUID", "string"),
        new("IsDeductibleSat", "Solo Deducibles", "boolean")
        }
        },
        storedProcedure: "stp_CajaChica_Comprobaciones_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-gastos-extraordinarios-timbres",
        Title = "Reporte de Timbres Fiscales y Comprobantes de Gastos Extraordinarios",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripFolio", "Folio Viaje", "string"),
        new("ReceiptFolio", "Recibo / Folio", "string"),
        new("FiscalUuid", "UUID Fiscal SAT", "string"),
        new("DriverName", "Operador", "string"),
        new("ExpenseCategory", "Categoría", "string"),
        new("Amount", "Monto", "currency"),
        new("ApprovedBy", "Aprobado Por", "string"),
        new("ApprovedAtUtc", "Fecha Aprobación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / UUID / Operador", "string"),
        new("ExpenseCategory", "Categoría", "string")
        }
        },
        storedProcedure: "stp_GastosExtraordinarios_Timbres_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimientos-cajas-extranjeras",
        Title = "Bitácora de Movimientos de Cajas Extranjeras",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("MovementFolio", "Folio", "string"),
        new("BoxEconomicNumber", "Caja", "string"),
        new("ForeignCarrierLine", "Línea", "string"),
        new("MovementType", "Tipo Movimiento", "string"),
        new("CustomerName", "Cliente", "string"),
        new("DestinationWarehouse", "Bodega Destino", "string"),
        new("MovementDateUtc", "Fecha Movimiento", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Caja / Cliente", "string"),
        new("MovementType", "Tipo Movimiento", "string")
        }
        },
        storedProcedure: "stp_MovimientosCajasExtranjeras_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimientos-cajas-extranjeras-larmont",
        Title = "Movimientos y Cruces Fronterizos LARMONT",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("BoxEconomicNumber", "Caja", "string"),
        new("ForeignCarrierLine", "Línea", "string"),
        new("SubCustomer", "Sub-Cliente", "string"),
        new("TransferCarrierName", "Transfer", "string"),
        new("BorderCrossingDateUtc", "Fecha Cruce", "date"),
        new("PendingCustomsClearance", "Pendiente Cruce", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Caja / SubCliente", "string")
        }
        },
        storedProcedure: "stp_MovimientosCajaExtranjeraLARMONT_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-tesoreria-pension-alimenticia",
        Title = "Mandatos Judiciales y Oficios de Pensión Alimenticia",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeFullName", "Trabajador Demandado", "string"),
        new("CourtFileNumber", "Expediente Judicial", "string"),
        new("JudicialAuthority", "Juzgado", "string"),
        new("BeneficiaryName", "Beneficiaria(o)", "string"),
        new("PercentageOrAmount", "Retención (%)", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Juzgado / Expediente", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_Select_PensionAlimenticia"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "abc-viaticos-gastos",
        Title = "Catálogo y Registro de Gastos Admisibles por Viáticos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ExpenseCategory", "Categoría Gasto", "string"),
        new("Description", "Descripción", "string"),
        new("IsTaxDeductible", "Deducible SAT", "boolean"),
        new("MaxDailyAllowed", "Tope Diario ($)", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Concepto", "string")
        }
        },
        storedProcedure: "stp_ViaticosGastos_List"
        );
    }
}
