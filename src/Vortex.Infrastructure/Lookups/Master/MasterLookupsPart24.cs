using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart24
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-tareas",
        DisplayName = "Tareas Operativas de Patio y Taller",
        StoredProcedureName = "stp_Tareas_Select",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionTarea",
        CodeColumn = "CodigoTarea",
        VisibleColumns = new[] { "Id", "CodigoTarea", "DescripcionTarea", "HorasEstandar", "Status" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-linea",
        DisplayName = "Líneas de Transporte y Corredores",
        StoredProcedureName = "stp_Linea_Select",
        IdColumn = "Id",
        DescriptionColumn = "NombreLinea",
        CodeColumn = "CodigoLinea",
        VisibleColumns = new[] { "Id", "CodigoLinea", "NombreLinea", "ModalidadTransporte", "Status" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-mtc",
        DisplayName = "Manifiestos de Tránsito de Carga (MTC)",
        StoredProcedureName = "stp_MTC_Select",
        IdColumn = "Id",
        DescriptionColumn = "AduanaTramite",
        CodeColumn = "FolioMtc",
        VisibleColumns = new[] { "Id", "FolioMtc", "AduanaTramite", "PlacasTractor", "EstatusMtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-escuelita-conceptos",
        DisplayName = "Conceptos de Capacitación Escuelita",
        StoredProcedureName = "stp_EscuelitaConceptos_Select",
        IdColumn = "Id",
        DescriptionColumn = "NombreConcepto",
        CodeColumn = "CodigoConcepto",
        VisibleColumns = new[] { "Id", "CodigoConcepto", "NombreConcepto", "HorasTeoricas", "HorasPracticas" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-colocar-cierre-ejercicio",
        DisplayName = "Cierres de Ejercicio Operativo y Fiscal",
        StoredProcedureName = "stp_ColocarCierredeEjercicio_Select",
        IdColumn = "Id",
        DescriptionColumn = "EjercicioFiscal",
        CodeColumn = "FolioCierre",
        VisibleColumns = new[] { "Id", "FolioCierre", "EjercicioFiscal", "FechaCierreUtc", "EstatusCierre" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comisionistas-externos",
        DisplayName = "Comisionistas y Agentes Externos",
        StoredProcedureName = "stp_ComisionistasExternos_Select",
        IdColumn = "Id",
        DescriptionColumn = "AgentFullName",
        CodeColumn = "AgentCode",
        VisibleColumns = new[] { "Id", "AgentCode", "AgentFullName", "TaxIdRfc", "CommissionAccruedMxn", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-checklists-inspeccion",
        DisplayName = "Checklists de Inspección Físico-Mecánica",
        StoredProcedureName = "stp_ChecklistInspeccion_Select",
        IdColumn = "Id",
        DescriptionColumn = "InspectorName",
        CodeColumn = "ChecklistFolio",
        VisibleColumns = new[] { "Id", "ChecklistFolio", "InspectionType", "TractorEconomicNumber", "InspectorName", "OverallAssessment" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-secciones-checklist",
        DisplayName = "Secciones de Checklist de Inspección",
        StoredProcedureName = "stp_SeccionesCheckList_Select",
        IdColumn = "Id",
        DescriptionColumn = "SectionName",
        CodeColumn = "SectionCode",
        VisibleColumns = new[] { "Id", "SectionCode", "SectionName", "DisplayOrder" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-items-checklist",
        DisplayName = "Ítems y Puntos de Control de Checklist",
        StoredProcedureName = "stp_ItemsSeccionesCheckList_Select",
        IdColumn = "Id",
        DescriptionColumn = "ItemDescription",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "ItemDescription", "SectionName", "IsCriticalItem" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clave-embalaje",
        DisplayName = "Claves de Embalaje SAT Carta Porte",
        StoredProcedureName = "stp_ClaveEmbalaje_Select",
        IdColumn = "Id",
        DescriptionColumn = "PackagingTypeName",
        CodeColumn = "PackagingTypeCode",
        VisibleColumns = new[] { "Id", "PackagingTypeCode", "PackagingTypeName", "Description" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-clave-material-peligroso",
        DisplayName = "Claves de Material Peligroso SAT (Hazmat)",
        StoredProcedureName = "stp_ClaveMaterialPeligroso_Select",
        IdColumn = "Id",
        DescriptionColumn = "HazmatName",
        CodeColumn = "SatHazmatCode",
        VisibleColumns = new[] { "Id", "SatHazmatCode", "HazmatName", "HazardClassNumber", "PackagingGroupCode" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-bodegas",
        DisplayName = "Catálogo de Bodegas y Centros de Distribución",
        StoredProcedureName = "stp_ListBodegas_Select",
        IdColumn = "Id",
        DescriptionColumn = "WarehouseName",
        CodeColumn = "WarehouseCode",
        VisibleColumns = new[] { "Id", "WarehouseCode", "WarehouseName", "LocationCity", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-proyectos",
        DisplayName = "Proyectos y Cuentas de Transporte",
        StoredProcedureName = "stp_Proyectos_Select",
        IdColumn = "Id",
        DescriptionColumn = "ProjectName",
        CodeColumn = "ProjectCode",
        VisibleColumns = new[] { "Id", "ProjectCode", "ProjectName", "ClientBusinessName", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-jefes",
        DisplayName = "Jefes de Departamento y Supervisores de Flota",
        StoredProcedureName = "stp_Jefes_Select",
        IdColumn = "Id",
        DescriptionColumn = "SupervisorName",
        CodeColumn = "SupervisorCode",
        VisibleColumns = new[] { "Id", "SupervisorCode", "SupervisorName", "Department", "Email" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-arrendamiento",
        DisplayName = "Beneficiarios de Arrendamiento Financiero y Puro",
        StoredProcedureName = "stp_BeneficiariosArrendamiento_Select",
        IdColumn = "Id",
        DescriptionColumn = "BeneficiaryName",
        CodeColumn = "BeneficiaryCode",
        VisibleColumns = new[] { "Id", "BeneficiaryCode", "BeneficiaryName", "LeaseContractFolio", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntos-oc",
        DisplayName = "Adjuntos de Órdenes de Compra y Proveedores",
        StoredProcedureName = "stp_DocAdjuntosDescargaOC_Select",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "AssociatedRecordFolio",
        VisibleColumns = new[] { "Id", "AssociatedRecordFolio", "FileName", "DocumentCategory", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-grupo-adjuntos",
        DisplayName = "Agrupadores de Tipos de Documentos Adjuntos",
        StoredProcedureName = "stp_GrupoTipoAdjuntos_Select",
        IdColumn = "Id",
        DescriptionColumn = "GroupDescription",
        CodeColumn = "GroupCode",
        VisibleColumns = new[] { "Id", "GroupCode", "GroupDescription", "AllowedExtensions" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-fechas-entrega-cp",
        DisplayName = "Programación de Fechas de Entrega Carta Porte",
        StoredProcedureName = "stp_RegistrarFechasEntregaCP_Select",
        IdColumn = "Id",
        DescriptionColumn = "DestinationCity",
        CodeColumn = "ShippingOrderFolio",
        VisibleColumns = new[] { "Id", "ShippingOrderFolio", "DestinationCity", "ScheduledDeliveryDateUtc", "DeliveryStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-plantillas-preview",
        DisplayName = "Plantillas de Impresión y Previsualización",
        StoredProcedureName = "stp_RegistroPlantillaPreview_Select",
        IdColumn = "Id",
        DescriptionColumn = "TemplateName",
        CodeColumn = "TemplateCode",
        VisibleColumns = new[] { "Id", "TemplateCode", "TemplateName", "ReportEngineType", "PaperFormat" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntos-convenio",
        DisplayName = "Tipos de Documentos Adjuntos a Convenios",
        StoredProcedureName = "stp_TipoDocumentosAdjuntosConvenio_Select",
        IdColumn = "Id",
        DescriptionColumn = "DocumentTypeName",
        CodeColumn = "DocumentTypeCode",
        VisibleColumns = new[] { "Id", "DocumentTypeCode", "DocumentTypeName", "IsMandatory" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntos-pedidos",
        DisplayName = "Tipos de Documentos Adjuntos a Pedidos",
        StoredProcedureName = "stp_TipoDocumentosAdjuntosPedidosPendientes_Select",
        IdColumn = "Id",
        DescriptionColumn = "DocumentTypeName",
        CodeColumn = "DocumentTypeCode",
        VisibleColumns = new[] { "Id", "DocumentTypeCode", "DocumentTypeName", "AppliesToHazardousCargo" },
        RequiresCompanyId = false
        });

    }
}
