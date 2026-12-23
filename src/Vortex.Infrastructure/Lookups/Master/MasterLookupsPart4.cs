using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "asistentes-curso-inscritos",
        DisplayName = "Participantes e Inscripciones a Cursos",
        StoredProcedureName = "stp_Cursos_Asistentes_List",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "TrainingCourseId", "EmployeeNumber", "EmployeeName", "Department", "Status", "AttendancePercentage", "EvaluationScore" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-accesorios",
        DisplayName = "Clasificación de Herramientas y Accesorios",
        StoredProcedureName = "stp_ClasificacionAccesoriosHerramientas_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "CategoryType", "InspectionFrequencyDays", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-equipo-herramientas",
        DisplayName = "Herramientas y Activos Físicos",
        StoredProcedureName = "stp_EquipoHerramientas_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "SerialNumber", "Brand", "Model", "CommercialValue", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "dias-festivos-oficiales",
        DisplayName = "Días Festivos Oficiales y Contractuales (LFT Art. 74)",
        StoredProcedureName = "stp_CalendarioDiasFestivos_Select",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "HolidayDate",
        VisibleColumns = new[] { "Id", "FiscalYear", "HolidayDate", "Name", "IsMandatoryLftArt74", "OvertimePremiumMultiplier" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-prestamos",
        DisplayName = "Préstamos al Personal y Saldos Insolutos",
        StoredProcedureName = "stp_Prestamos_List",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeFullName", "PrincipalAmount", "TotalAmountPayable", "OutstandingBalance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-prestamos",
        DisplayName = "Tipos de Préstamos y Convenios Institucionales",
        StoredProcedureName = "stp_TipoPrestamos_List",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "ConceptName", "MaxAmount", "MaxInstallments", "DefaultAnnualInterestRatePercentage", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-prestamos-amortizacion",
        DisplayName = "Parcialidades de Tabla de Amortización",
        StoredProcedureName = "STP_DETALLE_FECHAS_CORRIDA_RPT",
        IdColumn = "Id",
        DescriptionColumn = "TotalInstallmentAmount",
        CodeColumn = "InstallmentNumber",
        VisibleColumns = new[] { "Id", "InstallmentNumber", "DueDateUtc", "PrincipalAmount", "InterestAmount", "TotalInstallmentAmount", "RemainingBalance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["loanId"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-transfer",
        DisplayName = "Cruces Internacionales Transfer",
        StoredProcedureName = "stp_PickMovimientosTransfer_List",
        IdColumn = "Id",
        DescriptionColumn = "CustomsBridgeName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomsBridgeName", "TractorUnitCode", "Trailer1Code", "TransferDriverFullName", "CrossingType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-transfer",
        DisplayName = "Checkpoints y Puntos de Control Transfer",
        StoredProcedureName = "stp_SeguimientoTransfer_DetalleObservacion",
        IdColumn = "Id",
        DescriptionColumn = "Observations",
        CodeColumn = "CheckpointStage",
        VisibleColumns = new[] { "Id", "CheckpointStage", "LocationName", "BridgeWaitTimeMinutes", "SatResult", "CbpResult", "ReportedByUser" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["transferCrossingId"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido",
        DisplayName = "Órdenes de Pedido de Clientes",
        StoredProcedureName = "stp_PedidosPendietesAsignar5_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "BookingReference", "CustomerName", "CustomerPurchaseOrder", "ScheduledLoadingDateUtc", "OriginLocationName", "DestinationLocationName", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-productos",
        DisplayName = "Desglose de Mercancías del Pedido",
        StoredProcedureName = "stp_OrdenPedidoAgregaProductos_ProductosCargados_Select",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SatProductServiceCode",
        VisibleColumns = new[] { "Id", "SatProductServiceCode", "Description", "Quantity", "UnitOfMeasure", "WeightKg", "PackagingType", "IsHazardousMaterial" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["freightOrderId"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntos-pedido",
        DisplayName = "Documentos y Evidencias del Pedido",
        StoredProcedureName = "stp_PedidoArchivosAdjuntos_List",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "DocumentTypeName",
        VisibleColumns = new[] { "Id", "DocumentTypeName", "FileName", "FileExtension", "FileSizeBytes", "UploadedByUser" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["freightOrderId"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-cargos-pedido",
        DisplayName = "Cargos e Importes Comerciales del Pedido",
        StoredProcedureName = "stp_PedidoImportes_List",
        IdColumn = "Id",
        DescriptionColumn = "ConceptDescription",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptDescription", "Subtotal", "VatAmount", "TotalAmount", "Currency", "IsInvoiced" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["freightOrderId"] = 0 }
        });

        register(new LookupDefinition
        {
        Key = "pick-salidas-express",
        DisplayName = "Salidas Express de Patio Registradas",
        StoredProcedureName = "stp_SalidasExpress_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DriverFullName",
        CodeColumn = "ExitTicketFolio",
        VisibleColumns = new[] { "Id", "ExitTicketFolio", "TractorUnitCode", "Trailer1Code", "DriverFullName", "ActualExitTimeUtc", "GateOfficerUser" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-motivo-cancelacion-sat",
        DisplayName = "Catálogo Oficial de Motivos de Cancelación SAT",
        StoredProcedureName = "stp_MotivosCancelacionSAT_Pick_v1",
        IdColumn = "Code",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Code", "Description", "RequiresSubstituteUuid" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-addenda-definicion",
        DisplayName = "Esquemas y Plantillas de Addendas Comerciales",
        StoredProcedureName = "stp_Addendas_Definiciones_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AddendaType",
        VisibleColumns = new[] { "Id", "CustomerName", "AddendaType", "VendorCode", "RequiresPurchaseOrder", "RequiresDeliveryNote" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-notas-credito-aplicar",
        DisplayName = "Notas de Crédito con Saldo Pendiente de Aplicar",
        StoredProcedureName = "stp_NotaCreditoAplicar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "AvailableBalance", "ConceptType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-nota-credito",
        DisplayName = "Catálogo de Conceptos SAT para Notas de Crédito",
        StoredProcedureName = "stp_ConceptosNotaCredito_Pick_v1",
        IdColumn = "ID",
        DescriptionColumn = "NombreConcepto",
        CodeColumn = "CodigoSAT",
        VisibleColumns = new[] { "ID", "NombreConcepto", "CodigoSAT", "Estatus" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-neteo-documentos",
        DisplayName = "Documentos de Compensación Recíproca (Neteo)",
        StoredProcedureName = "stp_Neteo_List",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "CustomerName", "VendorName", "AmountNeteado", "Status", "AgreementReference" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
