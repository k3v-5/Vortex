using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart23
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-mensajes-inicio-activos",
        DisplayName = "Avisos de Inicio del Sistema Activos",
        StoredProcedureName = "stp_MensajesInicio_Select",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "NoticeCode",
        VisibleColumns = new[] { "Id", "NoticeCode", "Title", "Severity", "ValidToUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-validaciones-sistema",
        DisplayName = "Reglas de Validación Activas en Flujos",
        StoredProcedureName = "stp_ValidacionesSistema_Select",
        IdColumn = "Id",
        DescriptionColumn = "ValidationRuleName",
        CodeColumn = "ValidationRuleCode",
        VisibleColumns = new[] { "Id", "ValidationRuleCode", "ValidationRuleName", "WorkflowArea", "ValidationBehavior" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-colores-cat",
        DisplayName = "Semáforos y Paletas de Colores de Estatus",
        StoredProcedureName = "stp_EstatusColores_Select",
        IdColumn = "Id",
        DescriptionColumn = "StatusLabel",
        CodeColumn = "StatusCode",
        VisibleColumns = new[] { "Id", "ContextCategory", "StatusCode", "StatusLabel", "HexColorCode", "BadgeVariant" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-parametros-empresa",
        DisplayName = "Parámetros de Configuración por Empresa",
        StoredProcedureName = "stp_ParametrosEmpresa_Select",
        IdColumn = "Id",
        DescriptionColumn = "ParameterKey",
        CodeColumn = "ParameterKey",
        VisibleColumns = new[] { "Id", "ParameterKey", "ParameterValue", "ParameterCategory" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentacion-tecnica",
        DisplayName = "Documentación Técnica y Manuales de Módulos",
        StoredProcedureName = "stp_DocumentacionTecnica_Select",
        IdColumn = "Id",
        DescriptionColumn = "DocumentTitle",
        CodeColumn = "ModuleCode",
        VisibleColumns = new[] { "Id", "ModuleCode", "DocumentTitle", "VersionNumber", "AuthorEngineer" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-modalidad-pago",
        DisplayName = "Modalidades de Pago y Condiciones Comerciales",
        StoredProcedureName = "stp_ModalidadDePago_Pick",
        IdColumn = "Id",
        DescriptionColumn = "TermsName",
        CodeColumn = "TermsCode",
        VisibleColumns = new[] { "Id", "TermsCode", "TermsName", "CreditDays", "DefaultPaymentMethod" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-pago-sat",
        DisplayName = "Catálogo SAT de Formas y Medios de Pago",
        StoredProcedureName = "stp_TiposDePagoSat_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "PaymentFormCode",
        VisibleColumns = new[] { "Id", "PaymentFormCode", "Description", "AllowsBankReconciliation" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-tickets-bascula",
        DisplayName = "Tickets de Pesaje en Báscula",
        StoredProcedureName = "stp_RegistroVentaBascula_Pick",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "TicketFolio",
        VisibleColumns = new[] { "Id", "TicketFolio", "VehiclePlates", "ProductName", "GrossWeightKg", "TareWeightKg", "NetWeightKg", "TotalAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cruces-ferri",
        DisplayName = "Cruces y Reservaciones de Ferri",
        StoredProcedureName = "stp_MasterPickFerri_Pick",
        IdColumn = "Id",
        DescriptionColumn = "RoutePath",
        CodeColumn = "BookingConfirmationCode",
        VisibleColumns = new[] { "Id", "CrossingFolio", "FerryShippingLine", "RoutePath", "TractorPlates", "BookingConfirmationCode", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-operacion-beneficiario",
        DisplayName = "Tipos de Operación y Beneficiarios",
        StoredProcedureName = "stp_TipoOperacionBeneficiario_Pick",
        IdColumn = "Id",
        DescriptionColumn = "OperationName",
        CodeColumn = "OperationCode",
        VisibleColumns = new[] { "Id", "OperationCode", "OperationName", "BeneficiaryCategory", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tareas-maquinaria",
        DisplayName = "Catálogo de Tareas de Maquinaria Pesada",
        StoredProcedureName = "stp_TareaMaquinaria_SelectAll",
        IdColumn = "ID",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Nombre",
        VisibleColumns = new[] { "ID", "Nombre", "Descripcion", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-recoleccion-agrega-producto",
        DisplayName = "Productos para Recolección de Residuos",
        StoredProcedureName = "stp_AsignarProductoRecoleccion",
        IdColumn = "Id",
        DescriptionColumn = "ProductDescription",
        CodeColumn = "SatProductCode",
        VisibleColumns = new[] { "Id", "SatProductCode", "ProductDescription", "UnitOfMeasure", "IsHazardousMaterial" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-recolecciones-productos-pedido",
        DisplayName = "Manifiesto de Carga de Recolección",
        StoredProcedureName = "stp_RecoleccionesPedido_Productos_Select",
        IdColumn = "Id",
        DescriptionColumn = "ProductDescription",
        CodeColumn = "SatProductCode",
        VisibleColumns = new[] { "Id", "SatProductCode", "ProductDescription", "LoadingQuantity", "UnloadingQuantity", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-agrega-producto",
        DisplayName = "Productos de Orden de Pedido Industrial",
        StoredProcedureName = "stp_OrdenPedido_AgregaProducto_Select",
        IdColumn = "Id",
        DescriptionColumn = "NombreProducto",
        CodeColumn = "CodigoProducto",
        VisibleColumns = new[] { "Id", "CodigoProducto", "NombreProducto", "UnidadMedida", "PrecioUnitario" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-sector-cofepris",
        DisplayName = "Catálogo de Sectores Sanitarios COFEPRIS",
        StoredProcedureName = "stp_c_SectorCOFEPRIS_Select",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveSector",
        VisibleColumns = new[] { "Id", "ClaveSector", "Descripcion", "RequiereCadenaFrio" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-pipas-pedido-especializado",
        DisplayName = "Pipas y Cisternas Especializadas",
        StoredProcedureName = "stp_PipasPedidoEspecializado_Select",
        IdColumn = "Id",
        DescriptionColumn = "TankMaterialGrade",
        CodeColumn = "TankerEconomicNumber",
        VisibleColumns = new[] { "Id", "TankerEconomicNumber", "CapacityLiters", "TankMaterialGrade", "IsFoodGradeCertified", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-documentos-adjuntos-pedido",
        DisplayName = "Tipos de Documentos Adjuntos de Pedido Industrial",
        StoredProcedureName = "stp_TipoDocumentosAdjuntosPedido_Select",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "CodigoTipo",
        VisibleColumns = new[] { "Id", "CodigoTipo", "Descripcion", "EsObligatorio" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-canales",
        DisplayName = "Canales Comerciales de Distribución y Venta",
        StoredProcedureName = "stp_Canales_Select",
        IdColumn = "Id",
        DescriptionColumn = "ChannelName",
        CodeColumn = "ChannelCode",
        VisibleColumns = new[] { "Id", "ChannelCode", "ChannelName", "DefaultCommissionRatePercent", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-devolucion",
        DisplayName = "Tipos y Motivos de Devolución Comercial",
        StoredProcedureName = "stp_TipoDevolucion_Select",
        IdColumn = "Id",
        DescriptionColumn = "ReturnTypeName",
        CodeColumn = "ReturnTypeCode",
        VisibleColumns = new[] { "Id", "ReturnTypeCode", "ReturnTypeName", "Category", "GeneratesCreditNote", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-servicio",
        DisplayName = "Servicios Operativos de Flete y Maniobras",
        StoredProcedureName = "stp_Servicio_Select",
        IdColumn = "Id",
        DescriptionColumn = "NombreServicio",
        CodeColumn = "CodigoServicio",
        VisibleColumns = new[] { "Id", "CodigoServicio", "NombreServicio", "TarifaBase", "Status" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-servicios",
        DisplayName = "Catálogo Maestro de Tipos de Servicio",
        StoredProcedureName = "stp_TiposServicios_Select",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveServicio",
        VisibleColumns = new[] { "Id", "ClaveServicio", "Descripcion", "EsFacturable", "Status" },
        RequiresCompanyId = false
        });

    }
}
