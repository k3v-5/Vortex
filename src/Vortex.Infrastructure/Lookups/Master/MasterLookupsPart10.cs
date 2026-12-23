using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart10
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-tareas-preventivo",
        DisplayName = "Tareas y Rutinas de Mantenimiento Preventivo TI",
        StoredProcedureName = "stp_ServiceDesk_PreventiveTasks_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TaskName",
        CodeColumn = "TaskCode",
        VisibleColumns = new[] { "Id", "TaskCode", "TaskName", "ClassificationCategory", "FrequencyDays", "NextScheduledDateUtc", "ResponsibleEngineer", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-tareas",
        DisplayName = "Clasificación y Categorías de Módulos TI",
        StoredProcedureName = "stp_ServiceDesk_ModuleClassifications_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ModuleName",
        CodeColumn = "ModuleCode",
        VisibleColumns = new[] { "Id", "ModuleCode", "ModuleName", "DefaultAssignedLeadEngineer", "DefaultSlaHoursCritical", "DefaultSlaHoursStandard", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-papeleria-pendiente-liquidar",
        DisplayName = "Papelería y Evidencias POD Retenidas",
        StoredProcedureName = "stp_PapeleriaPendienteLiquidar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DocumentDescription",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "DocumentType", "DocumentDescription", "RetentionAmount", "IsDelivered", "IsReleased" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-obligaciones-patronales",
        DisplayName = "Catálogo de Obligaciones y Cargas Patronales",
        StoredProcedureName = "stp_ObligacionesPatronales_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "LiabilityCode",
        VisibleColumns = new[] { "Id", "LiabilityCode", "ConceptName", "LiabilityType", "RatePercentage", "IsFiscal", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-staff-requisitions",
        DisplayName = "Requisiciones de Personal y Vacantes Abiertas",
        StoredProcedureName = "stp_StaffRequisitions_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "PositionTitle",
        CodeColumn = "RequisitionNumber",
        VisibleColumns = new[] { "Id", "RequisitionNumber", "DepartmentName", "PositionTitle", "VacanciesRequested", "VacanciesFilled", "UrgencyLevel", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-cotizador",
        DisplayName = "Cotizaciones Comerciales de Flete (Pricing)",
        StoredProcedureName = "stp_Cotizador_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "FolioNumber",
        CodeColumn = "FolioNumber",
        VisibleColumns = new[] { "Id", "FolioNumber", "OriginCity", "DestinationCity", "TotalAmount", "QuotationStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-autorizar-convenio-venta",
        DisplayName = "Convenios de Venta Pendientes de Autorización",
        StoredProcedureName = "stp_AutorizarConvenioVenta_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "AgreementTitle",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "AgreementTitle", "AgreedFreightRate", "AgreementStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-venta-carga-sector-cofepris",
        DisplayName = "Validación Regulatoria Sectorial COFEPRIS",
        StoredProcedureName = "stp_ConvenioVentaCargaSectorCOFEPRIS_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "CofeprisSector",
        CodeColumn = "SanitaryRegistrationNumber",
        VisibleColumns = new[] { "Id", "CofeprisSector", "SanitaryRegistrationNumber", "ComplianceStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-contactos",
        DisplayName = "Clasificación de Contactos Comerciales",
        StoredProcedureName = "stp_ClasificacionContactos_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Description", "DecisionWeight" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-empresas-crm",
        DisplayName = "Empresas Prospecto y Cuentas Clientes CRM",
        StoredProcedureName = "sp_CRM_GetEmpresas_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "TaxIdRfc", "LegalName", "AccountStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-kardex-producto",
        DisplayName = "Kardex de Movimientos y Existencias de Producto",
        StoredProcedureName = "stp_KardexProducto_Select_v9",
        IdColumn = "Id",
        DescriptionColumn = "ProductName",
        CodeColumn = "ProductCode",
        VisibleColumns = new[] { "Id", "ProductCode", "ProductName", "WarehouseName", "MovementType", "Quantity", "RunningBalance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-mtto-sistema",
        DisplayName = "Sistemas Mecánicos de Flota",
        StoredProcedureName = "stp_MTTO_sistema_Select_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "SystemCode",
        VisibleColumns = new[] { "Id", "SystemCode", "Name", "SubsystemCategory" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-mtto-madrinas",
        DisplayName = "Órdenes de Mantenimiento de Equipos Madrina / Nodriza",
        StoredProcedureName = "stp_MttoOrden_SelectMadrinas3",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "NoEconomico", "TipoOrden", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ordenes-mtto",
        DisplayName = "Órdenes de Mantenimiento en Taller",
        StoredProcedureName = "stp_PickOrdenesMtto_Select_V6",
        IdColumn = "Id",
        DescriptionColumn = "WorkOrderFolio",
        CodeColumn = "WorkOrderFolio",
        VisibleColumns = new[] { "Id", "WorkOrderFolio", "EconomicNumber", "ClientName", "TotalAmount", "BillingStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-preventivo",
        DisplayName = "Clasificación de Servicios Preventivos (A, B, C, D)",
        StoredProcedureName = "stp_ClasificacionPreventivos_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ClassificationCode",
        VisibleColumns = new[] { "Id", "ClassificationCode", "Name", "EstimatedDurationHours", "StandardLaborCost" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-mtto-tarea-preventivo",
        DisplayName = "Tareas Individuales de Plan Preventivo",
        StoredProcedureName = "stp_Mtto_Tareas_Select_Pick2",
        IdColumn = "Id",
        DescriptionColumn = "TaskName",
        CodeColumn = "TaskCode",
        VisibleColumns = new[] { "Id", "TaskCode", "TaskName", "ActionType", "StandardHours", "IsCriticalSafetyItem" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-info-carta-instrucciones",
        DisplayName = "Cartas de Instrucciones de Manejo y Ruta",
        StoredProcedureName = "stp_SelectInfoCartaInstrucciones",
        IdColumn = "Id",
        DescriptionColumn = "HandlingInstructions",
        CodeColumn = "InstructionFolio",
        VisibleColumns = new[] { "Id", "InstructionFolio", "ClientName", "CommodityType", "AuthorizedRouteCorridor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-amarradores-conceptos",
        DisplayName = "Tabulador de Conceptos de Amarre y Trincado",
        StoredProcedureName = "stp_Amarradores_concepto_select",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "Id", "ConceptCode", "ConceptName", "StandardRate", "RequiresVehiclePlate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-socios-comerciales",
        DisplayName = "Socios Comerciales y Permisionarios",
        StoredProcedureName = "stp_SociosComerciales_List",
        IdColumn = "Id",
        DescriptionColumn = "BusinessName",
        CodeColumn = "TaxIdRfc",
        VisibleColumns = new[] { "Id", "TaxIdRfc", "BusinessName", "SettlementType", "BankAccountClabe" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios",
        DisplayName = "Padrón Maestro de Beneficiarios y Contratistas CXP",
        StoredProcedureName = "stp_Beneficiarios_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "BeneficiaryType", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-global",
        DisplayName = "Directorio Corporativo Global de Beneficiarios",
        StoredProcedureName = "stp_BeneficiariosGlobal_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "BeneficiaryType", "Status" },
        RequiresCompanyId = false
        });

    }
}
