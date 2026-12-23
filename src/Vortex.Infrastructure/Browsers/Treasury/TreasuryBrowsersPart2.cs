using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart2
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "dispersion-electronica-viaticos",
        Title = "Historial de Dispersiones Electrónicas y Transferencias SPEI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DisbursementFolio", "Folio Dispersión", "string", null, true, "center"),
        new BrowserColumnDto("TripAdvanceRequestId", "ID Anticipo", "number", null, true, "center"),
        new BrowserColumnDto("DisbursementMethod", "Método Pago", "string", null, true, "center"),
        new BrowserColumnDto("ProviderOrBankName", "Banco / Monedero", "string", null, true, "left"),
        new BrowserColumnDto("RecipientClabeOrCard", "Destino (CLABE/Tarjeta)", "string", null, true, "center"),
        new BrowserColumnDto("DisbursedAmount", "Monto Dispersado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TransactionTrackingFolio", "Rastreo SPEI / Token", "string", null, true, "center"),
        new BrowserColumnDto("DisbursementStatus", "Estatus Bancario", "string", null, true, "center"),
        new BrowserColumnDto("DisbursedAtUtc", "Fecha Dispersión", "datetime", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("DisbursementMethod", "Método", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("DisbursementStatus", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_DispersionesViaticos_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-transfer-drayage",
        Title = "Movimientos Transfer, Drayage y Cruces Fronterizos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("TransferType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("TransferDateUtc", "Fecha Movimiento", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Remolque / Caja", "string", null, true, "center"),
        new BrowserColumnDto("TrailerLine", "Línea Caja", "string", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador Transfer", "string", null, true, "left"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomsPort", "Aduana Fronteriza", "string", null, true, "center"),
        new BrowserColumnDto("RateAmount", "Tarifa Cruce", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TripStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Caja, Cliente u Operador", "text"),
        new BrowserFilterDto("status", "Estatus del Cruce", "text"),
        new BrowserFilterDto("transferType", "Tipo de Transfer", "text")
        }
        },
        storedProcedure: "stp_MovimientoTransfer_Grid"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cuentas-corporativas-telefonia",
        Title = "Cuentas Corporativas Maestras de Telecomunicaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AccountNumber", "No. Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("AccountDescription", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("CarrierName", "Proveedor Carrier", "string", null, true, "center"),
        new BrowserColumnDto("IsParentAccount", "Cuenta Padre", "boolean", null, true, "center"),
        new BrowserColumnDto("CreditLimitAmount", "Límite de Crédito", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Cuenta o Carrier", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TelefoniaCuenta_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-caja-chica",
        Title = "Bitácora y Control de Movimientos de Caja Chica y Fondos Fijos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("FundCode", "Fondo", "string", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TransactionType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario / Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ConceptDescription", "Concepto de Gasto", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Importe Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CfdiUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("TransactionType", "Tipo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_movimientoscajachica_list"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-confirmacion-cajachica",
        Title = "Auditoría, Confirmación y Arqueo de Gastos de Caja Chica",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AuditFolio", "Folio Arqueo", "string", null, true, "center"),
        new BrowserColumnDto("FundCode", "Fondo Fijo", "string", null, true, "center"),
        new BrowserColumnDto("AuditDateUtc", "Fecha Auditoría", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("AuditorName", "Auditor", "string", null, true, "left"),
        new BrowserColumnDto("CashCountedAmount", "Efectivo Contado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingVouchersAmount", "Vales Provisionales", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PendingInvoicesAmount", "Facturas / XML", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalPhysicalBalance", "Total Físico", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BookBalance", "Saldo Teórico", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DifferenceAmount", "Descuadre / Diferencia", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuditResult", "Dictamen Arqueo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("AuditResult", "Resultado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaChica_Movimiento_Confirma"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "estado-cuenta-cajachica",
        Title = "Estado de Cuenta y Balance Consolidado de Fondos Fijos de Caja Chica",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FundCode", "Código Fondo", "string", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("ConceptDescription", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("TransactionType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Transacción", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("TransactionType", "Tipo Transacción", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaChicaMovimientosEdoCta"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historial-reposiciones-cajachica",
        Title = "Historial de Solicitudes y Dispersión de Reposiciones Bancarias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReplenishmentFolio", "Folio Reposición", "string", null, true, "center"),
        new BrowserColumnDto("FundCode", "Fondo Fijo", "string", null, true, "center"),
        new BrowserColumnDto("RequestDateUtc", "Fecha Solicitud", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("RequestedBy", "Solicitado Por", "string", null, true, "left"),
        new BrowserColumnDto("TotalExpensesCount", "Comprobantes", "number", null, true, "center"),
        new BrowserColumnDto("TotalReplenishmentAmount", "Monto Reposición", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BankDisbursementReference", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("DisbursementDateUtc", "Fecha Dispersión", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus Reposición", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CajaChica_Reposicion_Historico"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-autoriza-caja-chica",
        Title = "Autorización de Gastos de Caja Chica (brwAutorizaCajaChica)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio Gasto", "string", null, true, "center"),
        new BrowserColumnDto("FundName", "Fondo Fijo", "string", null, true, "left"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("ConceptDescription", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Monto Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "PENDIENTE_COMPROBAR")
        }
        },
        storedProcedure: "stp_CajaChica_Movimiento_Select_2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-aut",
        Title = "Movimientos Autorizados de Caja Chica (brwMovimientoCajaChicaAut)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("TransactionDateUtc", "Fecha", "datetime", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("BeneficiaryName", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("ConceptDescription", "Concepto", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmount", "Importe", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_CajaChica_Movimientos_Autorizar"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-movimiento-caja-chica-comprobante",
        Title = "Auditoría de Comprobantes Fiscales de Caja Chica (brwMovimientoCajaChicaComprobante)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransactionFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("SupplierRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("SupplierName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("CfdiUuid", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("Subtotal", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxAmount", "IVA", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus Fiscal", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio/RFC/UUID", "text")
        }
        },
        storedProcedure: "stp_CajaChica_Movimiento_Filtros_2"
        );
    }
}
