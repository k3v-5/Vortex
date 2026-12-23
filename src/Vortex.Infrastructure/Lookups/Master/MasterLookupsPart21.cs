using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart21
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-convenios-venta",
        DisplayName = "Convenios de Venta por Cliente y Ruta",
        StoredProcedureName = "stp_ConveniosDeVenta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerName", "Currency", "EffectiveStartDateUtc", "EffectiveEndDateUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-productos",
        DisplayName = "Productos y Mercancías de Convenio",
        StoredProcedureName = "stp_ConvenioProductos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "CommercialAgreementId", "ProductCode", "ProductName", "AgreedUnitRateMxn", "BillingUnit", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-venta-agrega-productos",
        DisplayName = "Tarifas de Productos Pactadas en Convenio",
        StoredProcedureName = "stp_ConvenioVentaAgregaProductos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "ProductCode", "ProductName", "SatProductCode", "AgreedUnitRateMxn", "BillingUnit" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-autorizar-convenio-venta",
        DisplayName = "Convenios Pendientes de Autorización Comercial",
        StoredProcedureName = "stp_AutorizarConvenioVenta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerName", "AgreedFreightRateMxn", "TargetProfitMarginPercentage", "ApprovalLevelRequired", "Decision" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-nota-credito",
        DisplayName = "Conceptos y Causas de Nota de Crédito",
        StoredProcedureName = "stp_ConceptosNotaCredito_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReasonDescription",
        CodeColumn = "ReasonCode",
        VisibleColumns = new[] { "Id", "ReasonCode", "ReasonDescription", "SatConceptCode", "Category", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nota-credito-aplicar",
        DisplayName = "Notas de Crédito Disponibles para Aplicar",
        StoredProcedureName = "stp_NotaCreditoAplicar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "CreditNoteFolio",
        VisibleColumns = new[] { "Id", "CreditNoteFolio", "CustomerName", "TotalAmountMxn", "AvailableBalanceMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aplicaciones-pago",
        DisplayName = "Aplicaciones de Pago a Facturas",
        StoredProcedureName = "stp_AplicacionesPago_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "ApplicationFolio",
        VisibleColumns = new[] { "Id", "ApplicationFolio", "CustomerName", "SourceType", "TotalAppliedAmountMxn", "ApplicationDateUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-motivos-cancelacion",
        DisplayName = "Motivos de Cancelación Operativa y Fiscal",
        StoredProcedureName = "stp_MotivoCancelacion_Pick_Select",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "ModuleCategory", "RequiresSupervisorAuthorization", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-formulas-industriales",
        DisplayName = "Fórmulas de Transformación Industrial",
        StoredProcedureName = "stp_Formula_Select",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Folio", "Code", "Name", "OutputProductName", "Quantity", "AverageCost", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-producto-para-formula",
        DisplayName = "Insumos y Materias Primas para Fórmulas",
        StoredProcedureName = "stp_ProductosFormulaxFiltro_Select",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "UnidadMedida", "PrecioPromedio", "Familia" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-revolturas",
        DisplayName = "Lotes y Órdenes de Revoltura",
        StoredProcedureName = "stp_Revoltura_Select",
        IdColumn = "Id",
        DescriptionColumn = "TargetProductName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "TargetProductName", "WarehouseName", "ScheduledQuantity", "ConfirmedQuantity", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-carga",
        DisplayName = "Productos e Insumos para Carga",
        StoredProcedureName = "Stp_ProdcutoCargaConsultaPick",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "UnidadMedida", "Existencia" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-ec",
        DisplayName = "Productos de Empaque y Embalaje Consolidado",
        StoredProcedureName = "stp_ProductosEC_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "UnidadMedida", "TipoEmpaque" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-recuperacion",
        DisplayName = "Insumos para Recuperación de Almacén",
        StoredProcedureName = "stp_ProductosParaRecuperacion_List",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "Almacen", "Existencia", "UnidadMedida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-sin",
        DisplayName = "Insumos Fuera de Catálogo para Requisición",
        StoredProcedureName = "stp_ProductosSin_List",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Descripcion", "UnidadMedida" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-productos-kit",
        DisplayName = "Kits Maestros de Insumos y Componentes",
        StoredProcedureName = "stp_ProductosKitxFiltro_Select",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "KitCode",
        VisibleColumns = new[] { "Id", "KitCode", "Name", "EstimatedTotalCost", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-agregar-kit-productos",
        DisplayName = "Artículos Asignables por Kit",
        StoredProcedureName = "stp_ProductosKit_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "ProductCode", "ProductName", "Quantity", "UnitCost", "IsRequired" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cgi",
        DisplayName = "Tarjetas y Certificados CGI de Insumos",
        StoredProcedureName = "stp_CGI_List",
        IdColumn = "Id",
        DescriptionColumn = "CardNumber",
        CodeColumn = "CardNumber",
        VisibleColumns = new[] { "Id", "CardNumber", "ActivationDate", "AssociatedProductName", "SupplierOrVendor", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-formato-etiqueta",
        DisplayName = "Plantillas de Formato de Etiqueta Térmica",
        StoredProcedureName = "stp_Formato_List_v2",
        IdColumn = "Id",
        DescriptionColumn = "TemplateName",
        CodeColumn = "LabelType",
        VisibleColumns = new[] { "Id", "TemplateName", "LabelType", "WidthMm", "HeightMm", "IsDefault" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-transportistas",
        DisplayName = "Transportistas y Fleteros con Instrucciones Operativas",
        StoredProcedureName = "stp_TransportistaInstrucciones",
        IdColumn = "Id",
        DescriptionColumn = "CarrierName",
        CodeColumn = "CarrierCode",
        VisibleColumns = new[] { "Id", "CarrierCode", "CarrierName", "ContactName", "ContactPhone", "HasGpsTracking" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-rel-rep-automatico",
        DisplayName = "Parámetros y Filtros de Reporte Automático",
        StoredProcedureName = "usp_Analytics_ReportFilterParameters_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ParameterKey",
        CodeColumn = "ParameterKey",
        VisibleColumns = new[] { "Id", "ParameterKey", "ParameterValue", "DataType", "Description" },
        RequiresCompanyId = true
        });

    }
}
