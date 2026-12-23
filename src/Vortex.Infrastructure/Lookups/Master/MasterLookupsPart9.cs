using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart9
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-conciliacion-bancaria-manual",
        DisplayName = "Partidas para Conciliación Manual (pickConciliacionBancariaManual)",
        StoredProcedureName = "stp_ConciliacionBancaria_ManualSelect",
        IdColumn = "Id",
        DescriptionColumn = "Concept",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "OperationDate", "MovementType", "Amount", "Reference", "Concept", "IsReconciled" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seleccion-activos",
        DisplayName = "Selector de Activos Fijos y Unidades",
        StoredProcedureName = "stp_ActivosFijos_Seleccion_List",
        IdColumn = "AssetId",
        DescriptionColumn = "Description",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "AssetId", "EconomicNumber", "Description", "Brand", "Model", "ModelYear", "Plates", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seleccion-activos-v2",
        DisplayName = "Selector Avanzado de Activos Fijos y Remolques",
        StoredProcedureName = "stp_ActivosFijos_Seleccion_V2_List",
        IdColumn = "AssetId",
        DescriptionColumn = "Description",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "AssetId", "EconomicNumber", "AssetType", "Description", "SerialNumber", "Plates", "OperationalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-posicion-activos",
        DisplayName = "Posición y Ubicación Geográfica de Activos",
        StoredProcedureName = "stp_ActivosFijos_Posicion_List",
        IdColumn = "AssetId",
        DescriptionColumn = "LocationDescription",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "AssetId", "EconomicNumber", "LocationDescription", "SpeedKmH", "InGeofence", "GeofenceName", "LastPingUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-activos",
        DisplayName = "Catálogo Maestro de Tipos y Categorías de Activo",
        StoredProcedureName = "stp_TiposActivos_Catalogo_List",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "AssetTypeCode",
        VisibleColumns = new[] { "Id", "AssetTypeCode", "Name", "NameEnglish", "ShowOnMap", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ajustes-bonos-programados",
        DisplayName = "Bonos y Descuentos Programados del Personal",
        StoredProcedureName = "stp_AjustesBonosProgramados_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "EmployeeFullName", "ConceptName", "ConceptType", "CurrentBalance", "InstallmentAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-finiquito",
        DisplayName = "Selector de Finiquitos y Liquidaciones Laborales",
        StoredProcedureName = "stp_Finiquito_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeCode", "EmployeeFullName", "TerminationDate", "TotalNetPayable", "SettlementStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-finiquitos",
        DisplayName = "Catálogo Universal de Finiquitos Registrados",
        StoredProcedureName = "stp_Finiquitos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeCode", "EmployeeFullName", "DepartmentName", "NetFiscalPayable", "IsStampedCfdi", "SettlementStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-finiquito-conceptos",
        DisplayName = "Catálogo de Conceptos de Finiquito e Indemnización",
        StoredProcedureName = "stp_FiniquitoConceptos_Pick_v1",
        IdColumn = "ConceptCode",
        DescriptionColumn = "ConceptName",
        CodeColumn = "ConceptCode",
        VisibleColumns = new[] { "ConceptCode", "ConceptName", "SatConceptCode", "ConceptType", "IsFiscal" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-menu-comedor",
        DisplayName = "Menús y Platillos de Comedor Industrial",
        StoredProcedureName = "stp_MenuComedor_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "ItemCode",
        VisibleColumns = new[] { "Id", "ItemCode", "Name", "Category", "BasePrice", "EmployerSubsidyPercentage", "EmployeePrice", "IsAvailable" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comedor-ticket",
        DisplayName = "Tickets y Boletos de Consumo de Comedor",
        StoredProcedureName = "stp_ComedorTicket_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TicketFolio",
        CodeColumn = "TicketToken",
        VisibleColumns = new[] { "Id", "TicketFolio", "TicketToken", "EmployeeFullName", "MenuItemName", "TotalCost", "EmployeePayrollDeductionAmount", "Status", "IssueDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-de-prestamos",
        DisplayName = "Selector Universal de Préstamos Institucionales",
        StoredProcedureName = "stp_DePrestamos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LoanFolio",
        CodeColumn = "LoanFolio",
        VisibleColumns = new[] { "Id", "LoanFolio", "EmployeeFullName", "LoanType", "PrincipalAmount", "TotalAmountPayable", "OutstandingBalance", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-doc-adjuntos-descarga-ecm",
        DisplayName = "Documentos y Reportes Técnicos Adjuntos ECM",
        StoredProcedureName = "stp_DocAdjuntos_DescargaECM_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "DocumentType",
        VisibleColumns = new[] { "Id", "FileName", "DocumentType", "SizeBytes", "UploadedBy", "UploadedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-descarga-ecm",
        DisplayName = "Folios de Descargas Telemáticas ECM",
        StoredProcedureName = "stp_DescargaECM_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "DownloadFolio",
        CodeColumn = "DownloadFolio",
        VisibleColumns = new[] { "Id", "DownloadFolio", "UnitEconomicNumber", "DriverFullName", "EngineBrand", "EcmOdometrosKm", "AuditStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-confirmar-reposicion",
        DisplayName = "Confirmación de Reposición de Hardware GPS",
        StoredProcedureName = "stp_ConfirmarReposicion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReplacementFolio",
        CodeColumn = "ReplacementFolio",
        VisibleColumns = new[] { "Id", "ReplacementFolio", "UnitEconomicNumber", "FailureReason", "EstimatedReplacementCost", "ApprovalStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estado-resultados-titulo",
        DisplayName = "Títulos y Agrupadores de Estado de Resultados",
        StoredProcedureName = "stp_EstadoResultados_RelacionaTitulo_List",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "SectionClassification",
        VisibleColumns = new[] { "Id", "Title", "SectionClassification", "OrderIndex", "ShowInSummary" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-estado-resultados-detalle-concepto",
        DisplayName = "Detalle Analítico de Conceptos en P&L",
        StoredProcedureName = "stp_EstadoResultadosDetalleConcepto_List_v4",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "ConceptName", "AccountCode", "AccountName", "CurrentMonthAmount", "YearToDateAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ticket",
        DisplayName = "Tickets de Servicio y Soporte Técnico TI",
        StoredProcedureName = "stp_ServiceDesk_Tickets_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "TicketFolio",
        VisibleColumns = new[] { "Id", "TicketFolio", "Title", "TicketType", "Priority", "Status", "RequesterUserName", "AssignedEngineerUserName", "ReportedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitudes-servicio",
        DisplayName = "Solicitudes de Servicio y Atención a Usuarios",
        StoredProcedureName = "stp_ServiceDesk_ServiceRequests_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "TicketFolio",
        VisibleColumns = new[] { "Id", "TicketFolio", "Title", "SystemModuleCategory", "Status", "RequesterDepartment", "ReportedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ticket-seguimiento-monitoreo",
        DisplayName = "Tickets en Seguimiento Activo y Monitoreo",
        StoredProcedureName = "stp_ServiceDesk_ActiveMonitoringTickets_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "TicketFolio",
        VisibleColumns = new[] { "Id", "TicketFolio", "Title", "Priority", "Status", "AssignedEngineerUserName", "SlaCommittedHours", "IsSlaBreached" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ticket-seguimiento-monitorio-cerrar",
        DisplayName = "Tickets Pendientes de Cierre Formal y Encuesta",
        StoredProcedureName = "stp_ServiceDesk_TicketsPendingClose_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "TicketFolio",
        VisibleColumns = new[] { "Id", "TicketFolio", "Title", "RequesterUserName", "ResolvedAtUtc", "ActualLaborHours", "Status" },
        RequiresCompanyId = true
        });

    }
}
