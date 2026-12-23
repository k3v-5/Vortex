using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart10
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "seguridad-credenciales-grid",
        Title = "Monitor de Credenciales de Seguridad y Bloqueos de Cuenta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("UserId", "ID Usuario", "number", null, true, "center"),
        new BrowserColumnDto("Username", "Usuario", "string", null, true, "left"),
        new BrowserColumnDto("LastPasswordChangedUtc", "Último Cambio Pass", "date", null, true, "center"),
        new BrowserColumnDto("PasswordExpiresAtUtc", "Expiración Pass", "date", null, true, "center"),
        new BrowserColumnDto("FailedLoginAttempts", "Intentos Fallidos", "number", null, true, "center"),
        new BrowserColumnDto("IsLockedOut", "Bloqueado", "boolean", null, true, "center"),
        new BrowserColumnDto("MustChangePasswordOnLogin", "Requiere Cambio", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Usuario o Estatus", "text")
        }
        },
        storedProcedure: "stp_UsuarioActualizarContrasena_SelectPass_2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "intercambios-cajas-chasis-grid",
        Title = "Bitácora de Intercambio de Equipo Transfronterizo (Interchange)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("InterchangeFolio", "Folio Interchange", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentNumber", "No. Equipo", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentType", "Tipo Equipo", "string", null, true, "center"),
        new BrowserColumnDto("EquipmentOwnerCarrier", "Transportista Propietario", "string", null, true, "left"),
        new BrowserColumnDto("UsCarrierScac", "SCAC", "string", null, true, "center"),
        new BrowserColumnDto("InterchangeType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("BridgePortOfEntry", "Puente / Cruce", "string", null, true, "left"),
        new BrowserColumnDto("InspectionDateTimeUtc", "Fecha Inspección", "date", null, true, "center"),
        new BrowserColumnDto("CtpatInspectionPassed", "Seguridad Aprobado", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Equipo, Transportista o Folio", "text")
        }
        },
        storedProcedure: "stp_GetAll_MovimientosTransfer"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "polizas-garantia-oem-grid",
        Title = "Pólizas de Garantía de Fábrica OEM",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PolicyFolio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("OemManufacturer", "Fabricante OEM", "string", null, true, "left"),
        new BrowserColumnDto("EquipmentType", "Tipo Equipo", "string", null, true, "center"),
        new BrowserColumnDto("CoverageName", "Nombre Cobertura", "string", null, true, "left"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", null, true, "center"),
        new BrowserColumnDto("ExpirationDateUtc", "Fecha Vencimiento", "date", null, true, "center"),
        new BrowserColumnDto("MaxKilometers", "Km Máximos", "number", null, true, "right"),
        new BrowserColumnDto("MaxEngineHours", "Horas Motor", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Fabricante o Cobertura", "text")
        }
        },
        storedProcedure: "stp_Garantias_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "logistics-projects-grid",
        Title = "Proyectos Logísticos y Cuentas Clave",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ProjectCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre Proyecto", "string", null, true, "left"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("ProjectCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("TotalBudgetMxn", "Presupuesto ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("TotalExecutedMxn", "Ejecutado ($)", "number", "0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Cliente", "text"),
        new BrowserFilterDto("category", "Categoría", "text")
        }
        },
        storedProcedure: "stp_LogisticsProjects_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "accounting-periods-grid",
        Title = "Períodos de Contabilidad y Pólizas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FiscalYear", "Ejercicio Fiscal", "number", null, true, "center"),
        new BrowserColumnDto("PeriodMonth", "Mes Período", "number", null, true, "center"),
        new BrowserColumnDto("PeriodName", "Nombre Período", "string", null, true, "left"),
        new BrowserColumnDto("StartDateUtc", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("EndDateUtc", "Fecha Fin", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("IsClosed", "Cerrado", "boolean", null, true, "center"),
        new BrowserColumnDto("AllowAdjustmentEntries", "Permite Ajustes", "boolean", null, true, "center"),
        new BrowserColumnDto("ClosedBy", "Cerrado Por", "string", null, true, "left"),
        new BrowserColumnDto("ClosedDateUtc", "Fecha Cierre", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre Período o Ejercicio", "text"),
        new BrowserFilterDto("fiscalYear", "Ejercicio Fiscal", "number")
        }
        },
        storedProcedure: "stp_AccountingPeriods_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inter-account-transfers-grid",
        Title = "Transferencias Interbancarias Cuenta a Cuenta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TransferFolio", "Folio Transferencia", "string", null, true, "center"),
        new BrowserColumnDto("SourceAccountNumber", "Cuenta Origen", "string", null, true, "center"),
        new BrowserColumnDto("DestinationAccountNumber", "Cuenta Destino", "string", null, true, "center"),
        new BrowserColumnDto("TransferAmountMxn", "Importe Transferido", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrencyCode", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("TransferDateUtc", "Fecha Transferencia", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("BankingReference", "Referencia Bancaria", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizationUser", "Autorizado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Referencia Bancaria", "text"),
        new BrowserFilterDto("status", "Estatus Transferencia", "text")
        }
        },
        storedProcedure: "stp_InterAccountFundTransfers_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "devoluciones-depositos-grid",
        Title = "Devoluciones de Depósitos en Garantía",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RefundFolio", "Folio Devolución", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("RefundAmountMxn", "Importe Devuelto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SourceBankAccountName", "Cuenta Origen", "string", null, true, "left"),
        new BrowserColumnDto("CustomerDestinationAccountClabe", "CLABE Destino", "string", null, true, "center"),
        new BrowserColumnDto("SpeiTrackingKey", "Clave SPEI", "string", null, true, "center"),
        new BrowserColumnDto("RefundReason", "Motivo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Cliente", "text"),
        new BrowserFilterDto("refundReason", "Motivo", "text")
        }
        },
        storedProcedure: "stp_CustomerDepositRefunds_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "recibos-gastos-extraordinarios-grid",
        Title = "Generación y Auditoría de Recibos de Gastos Extraordinarios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReceiptFolio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("TractorUnitCode", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalAmountMxn", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxesAmountMxn", "Impuestos", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountMxn", "Total MXN", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReceiptDateUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Operador o Unidad", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_GE_GeneraRecibo_Select_3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-reposicion-aut-grid",
        Title = "Mesa de Reposición Automática y Desautorización de Fondos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReplenishmentFolio", "Folio Reposición", "string", null, true, "center"),
        new BrowserColumnDto("CashFundName", "Fondo de Caja", "string", null, true, "left"),
        new BrowserColumnDto("CustodianFullName", "Custodio Responsable", "string", null, true, "left"),
        new BrowserColumnDto("RequestedAmountMxn", "Monto Solicitado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ApprovedAmountMxn", "Monto Aprobado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedAtUtc", "Fecha Autorización", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DisapprovalReason", "Motivo Desautorización", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Fondo o Custodio", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_CajaChica_Reposicion_Autoriza"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporteador-hyundai-grid",
        Title = "Reporte Especializado de Cajas Secas y Contenedores Hyundai Translead",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TrailerEconomicNumber", "Económico Remolque", "string", null, true, "center"),
        new BrowserColumnDto("SerialVinNumber", "Número de Serie VIN", "string", null, true, "center"),
        new BrowserColumnDto("ModelName", "Modelo", "string", null, true, "center"),
        new BrowserColumnDto("LengthFeet", "Largo (Pies)", "number", null, true, "center"),
        new BrowserColumnDto("AirRideSuspension", "Suspensión Neumática", "boolean", null, true, "center"),
        new BrowserColumnDto("TireInflationSystem", "Autoinflado PSI", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Remolque o VIN", "text")
        }
        },
        storedProcedure: "stp_ReporteadorHyundai_List"
        );
    }
}
