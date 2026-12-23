using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart15
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-salario-minimo",
        DisplayName = "Referencias Vigentes de Salario Mínimo, UMA y UMI",
        StoredProcedureName = "stp_SalarioMinimo_PickSelect",
        IdColumn = "Id",
        DescriptionColumn = "ZoneType",
        CodeColumn = "EffectiveYear",
        VisibleColumns = new[] { "Id", "EffectiveYear", "ZoneType", "DailyWage", "UmaDailyValue", "ImssUpperCapSalary" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-baja",
        DisplayName = "Solicitudes de Baja Laboral Dictaminadas",
        StoredProcedureName = "stp_picksolicitudbaja_Select",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeFullName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "EmployeeFullName", "SeparationReason", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-viaticos",
        DisplayName = "Solicitudes Maestras de Viáticos y Fondos de Ruta",
        StoredProcedureName = "stp_SolicitudViaticos_Pick",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "EmployeeFullName", "RequestedAmount", "DisbursedAmount", "Status", "RequestDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anexar-archivos-detalle-movimiento-viaticos",
        DisplayName = "Documentos Digitales Probatorios de Gastos (XML/PDF)",
        StoredProcedureName = "stp_AnexosViaticos_Select",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "AttachmentCategory",
        VisibleColumns = new[] { "Id", "FileName", "FileExtension", "AttachmentCategory", "FileSizeBytes", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-viaticos-unir-solicitud",
        DisplayName = "Folios de Viáticos Elegibles para Fusión y Consolidación",
        StoredProcedureName = "stp_ViaticosParaUnir_Select",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "Folio", "TripFolio", "EmployeeFullName", "DisbursedAmount", "VerifiedAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comprobantes-fiscales-viaticos",
        DisplayName = "Bóveda de Comprobantes Fiscales y Facturas CFDI de Gastos",
        StoredProcedureName = "stp_ComprobantesFiscalesViaticos_Select",
        IdColumn = "Id",
        DescriptionColumn = "FiscalUuid",
        CodeColumn = "SupplierRfc",
        VisibleColumns = new[] { "Id", "FiscalUuid", "SupplierRfc", "SupplierName", "TotalAmount", "IssueDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-fecha-cancelado-sat",
        DisplayName = "Selector de Fechas y Acuses de Cancelación Fiscal ante el SAT",
        StoredProcedureName = "stp_FechaCanceladoSAT_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CancellationRequestedAtUtc",
        CodeColumn = "FiscalUuid",
        VisibleColumns = new[] { "Id", "FiscalUuid", "CancellationMotive", "CancellationStatus", "CancellationRequestedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-check-list-documentacion",
        DisplayName = "Selector de Checklist Documental en Caseta de Acceso",
        StoredProcedureName = "stp_CheckListDocumentacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ItemName",
        CodeColumn = "SectionName",
        VisibleColumns = new[] { "Id", "SectionName", "ItemName", "IsMandatory", "SeverityLevel" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-secciones-check-list",
        DisplayName = "Selector de Secciones de Inspección Físico-Mecánica en Patio",
        StoredProcedureName = "stp_SeccionesCheckList_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SectionDescription",
        CodeColumn = "SectionCode",
        VisibleColumns = new[] { "Id", "SectionCode", "SectionDescription", "OrderSequence", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-contacto-crm",
        DisplayName = "Selector de Tipos de Contacto y Representantes Comerciales CRM",
        StoredProcedureName = "stp_TiposContactoCRM_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RoleName",
        CodeColumn = "RoleCode",
        VisibleColumns = new[] { "Id", "RoleCode", "RoleName", "Department", "ReceivesBillingNotifications", "ReceivesLogisticsAlerts" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-archivos-edis-errores",
        DisplayName = "Selector de Archivos y Lotes EDI con Errores",
        StoredProcedureName = "stp_ArchivosEDISConErrores_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BatchFolio",
        CodeColumn = "TradingPartnerCode",
        VisibleColumns = new[] { "Id", "BatchFolio", "TradingPartnerCode", "TradingPartnerName", "ErrorRecordsCount", "OriginalFileName", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-clasificacion-pedido",
        DisplayName = "Selector de Clasificación de Pedidos de Carga",
        StoredProcedureName = "stp_ClasificacionPedido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClassificationName",
        CodeColumn = "ClassificationCode",
        VisibleColumns = new[] { "Id", "ClassificationCode", "ClassificationName", "OperationType", "RequiresEscort", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-tipo-orden-pedido",
        DisplayName = "Selector de Tipos Especializados de Orden de Pedido",
        StoredProcedureName = "stp_TipoOrdenPedido_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TypeName",
        CodeColumn = "TypeCode",
        VisibleColumns = new[] { "Id", "TypeCode", "TypeName", "Category", "RequiresMachineryInspection", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ingresos-flujo-efectivo",
        DisplayName = "Rubros y Conceptos de Flujo de Efectivo - Ingresos",
        StoredProcedureName = "stp_FlujoEfectivoIngresos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-egresos-flujo-efectivo",
        DisplayName = "Rubros y Conceptos de Flujo de Efectivo - Egresos",
        StoredProcedureName = "stp_FlujoEfectivoEgresos_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-incapacidades",
        DisplayName = "Evidencias y Dictámenes Médicos IMSS (ST-7 / ST-2)",
        StoredProcedureName = "stp_EvidenciasIncapacidades_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-conciliacion-ctas-sat",
        DisplayName = "Cuentas de Conciliación Bancaria y Fiscal SAT",
        StoredProcedureName = "stp_ConciliacionCtasSAT_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "NumericValue", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-historial-medico",
        DisplayName = "Historial y Evaluaciones Médicas de Colaboradores",
        StoredProcedureName = "stp_HistorialMedico_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "WorkerFullName",
        CodeColumn = "WorkerEmployeeNumber",
        VisibleColumns = new[] { "Id", "WorkerEmployeeNumber", "WorkerFullName", "WorkerJobRole", "EvaluationDate", "AptitudeStatus", "ToxicologyResult", "ResponsibleDoctor" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-historial-medico-tipo",
        DisplayName = "Tipos y Categorías de Exploración Médica",
        StoredProcedureName = "stp_HistorialMedico_Tipo_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-historial-medico-subtipo",
        DisplayName = "Subtipos de Revisión Clínica y Exploración",
        StoredProcedureName = "stp_HistorialMedico_SubTipo_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Description", "ParentId", "IsRevisionCheck", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-historial-medico-receta",
        DisplayName = "Recetas Médicas Emitidas a Colaboradores",
        StoredProcedureName = "stp_HistorialMedico_Receta_Pick_v2",
        IdColumn = "Id",
        DescriptionColumn = "MedicationName",
        CodeColumn = "PrescriptionFolio",
        VisibleColumns = new[] { "Id", "PrescriptionFolio", "MedicationName", "DosageAndFrequency", "TreatmentDurationDays", "ContraindicatedForDriving" },
        RequiresCompanyId = false
        });

    }
}
