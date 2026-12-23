using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Payroll;

public static class PayrollLookupsPart6
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-matriz-reglas-sueldo-operador",
        DisplayName = "Matriz de Reglas Salariales por Tramo y Tipo de Unidad",
        StoredProcedureName = "stp_MatrizReglasSueldoOperador_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "RuleName",
        CodeColumn = "RuleName",
        VisibleColumns = new[] { "Id", "RuleName", "MinKilometers", "MaxKilometers", "LoadedRatePerKmPrimaryOperator", "EmptyRatePerKmPrimaryOperator", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedidos-sueldo-operador",
        DisplayName = "Viajes y Pedidos para Liquidación de Sueldo de Operador",
        StoredProcedureName = "stp_viajeSueldoOperador_Select_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerName", "PrimaryPaymentMethod", "PrimaryPaymentValue", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-adeudos-operador",
        DisplayName = "Control y Validación de Adeudos de Operadores",
        StoredProcedureName = "fn_ValidaAdeudosOperador",
        IdColumn = "Id",
        DescriptionColumn = "FolioReference",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "DebtType", "FolioReference", "OriginalAmount", "BalanceRemaining", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-activos",
        DisplayName = "Operadores y Trabajadores Activos",
        StoredProcedureName = "stp_pickTrabajadoresActivos_select",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "PositionTitle", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reporte-detalle-apoyo-operador",
        DisplayName = "Apoyos Especiales y Defunción de Operadores",
        StoredProcedureName = "stp_ReporteDetalleApoyoOperador_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "EmployeeNumber",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "SupportType", "Amount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-sube-convenios-operador",
        DisplayName = "Convenios de Pago Asignados a Operadores",
        StoredProcedureName = "stp_SubeConveniosOperador_Lookup",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerName", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-inventario-fisico",
        DisplayName = "Auditores y Contadores de Inventario Físico",
        StoredProcedureName = "stp_TrabajadoresInventarioFisico_list",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "EmployeeNumber",
        VisibleColumns = new[] { "Id", "EmployeeNumber", "FullName", "Department", "JobTitle" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajadores-patio",
        DisplayName = "Operadores y Maniobristas de Patio",
        StoredProcedureName = "stp_SelectTrabajadoresPatioPick_v1",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NumeroEmpleado", "NombreCompleto", "Puesto" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-entrada-patios",
        DisplayName = "Personal Autorizado Entrada a Patios",
        StoredProcedureName = "stp_TrabajadorPatios_list_V2",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NumeroEmpleado", "NombreCompleto" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-trabajador-patios",
        DisplayName = "Custodios y Maniobristas de Patio",
        StoredProcedureName = "stp_TrabajadorPatios_list",
        IdColumn = "idTrabajador",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "idTrabajador", "NumeroEmpleado", "NombreCompleto", "Turno" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-figura-transporte-carta-porte",
        DisplayName = "Figuras de Transporte (Operador / Propietario / Arrendador)",
        StoredProcedureName = "stp_Operadores_CartaPorte_List",
        IdColumn = "Id",
        DescriptionColumn = "FullName",
        CodeColumn = "TaxIdRfc",
        VisibleColumns = new[] { "Id", "TaxIdRfc", "FullName", "FigureTypeSat", "DriverLicenseNumber" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-periodos",
        DisplayName = "Periodos y Cortes de Nómina/Maniobras",
        StoredProcedureName = "stp_ConfigCorreos_NominaAmarradores",
        IdColumn = "Id",
        DescriptionColumn = "PeriodDescription",
        CodeColumn = "PeriodCode",
        VisibleColumns = new[] { "Id", "PeriodCode", "PeriodDescription", "StartDate", "EndDate" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-operador-team",
        DisplayName = "Operadores Habilitados para Modalidad Team",
        StoredProcedureName = "stp_OperadorTeam_SelectPick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreOperador",
        CodeColumn = "NumeroEmpleado",
        VisibleColumns = new[] { "Id", "NumeroEmpleado", "NombreOperador", "GafeteFast", "LicenciaFederal" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-operadores-asignar",
        DisplayName = "Operadores Disponibles para Asignación de Despacho",
        StoredProcedureName = "stp_OperadoresAsignar_Pick_v1",
        IdColumn = "idOperador",
        DescriptionColumn = "nombreCompleto",
        CodeColumn = "numeroEmpleado",
        VisibleColumns = new[] { "idOperador", "numeroEmpleado", "nombreCompleto", "rfc", "licenciaVigente", "aptoMedico" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-select-operador",
        DisplayName = "Selector Universal Rápido de Operadores",
        StoredProcedureName = "stp_SelectOperador_Pick_v1",
        IdColumn = "idOperador",
        DescriptionColumn = "nombreCompleto",
        CodeColumn = "numeroNomina",
        VisibleColumns = new[] { "idOperador", "numeroNomina", "nombreCompleto", "tipoOperador", "base" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-prestamo-caja-ahorro-trabajador",
        DisplayName = "Solicitudes de Préstamo de Caja de Ahorro",
        StoredProcedureName = "stp_CajaAhorro_SolicitudPrestamo_Pick_v1",
        IdColumn = "idSolicitud",
        DescriptionColumn = "trabajador",
        CodeColumn = "folioPrestamo",
        VisibleColumns = new[] { "idSolicitud", "folioPrestamo", "trabajador", "montoSolicitado", "plazoQuincenas", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deducciones",
        DisplayName = "Conceptos Maestros de Deducción y Descuento",
        StoredProcedureName = "stp_pickdeducciones_select",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "DeductionCode",
        VisibleColumns = new[] { "Id", "DeductionCode", "ConceptName", "DeductionCategory", "SatDeductionCode" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deducciones-grupo",
        DisplayName = "Paquetes y Reglas de Deducción por Grupo Laboral",
        StoredProcedureName = "stp_pickdeduccionesgrupo_select",
        IdColumn = "Id",
        DescriptionColumn = "TargetGroup",
        CodeColumn = "DeductionCode",
        VisibleColumns = new[] { "Id", "DeductionCode", "TargetGroup", "RuleType", "RateValue", "Periodicity" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-concepto-percepcion-sat",
        DisplayName = "Claves SAT de Percepciones y Deducciones CFDI",
        StoredProcedureName = "stp_TipoPercepcionDeduccion_SAT",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "SatCode",
        VisibleColumns = new[] { "Id", "SatCode", "Description", "Type", "IsActive" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-op-deducciones",
        DisplayName = "Deducciones y Retenciones Específicas de Operadores",
        StoredProcedureName = "stp_Trabajador_Deduccion_v2",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "EmployeeCode",
        VisibleColumns = new[] { "Id", "EmployeeCode", "ConceptName", "DeductionAmount", "IsRecurring" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-nomina-categorias",
        DisplayName = "Tabuladores y Categorías Salariales de Operadores",
        StoredProcedureName = "stp_CategoriasNominaTrabajadores_Select",
        IdColumn = "Id",
        DescriptionColumn = "CategoryName",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "Id", "CategoryCode", "CategoryName", "TripType", "BaseDailySalary", "PerformanceBonusPercentage" },
        RequiresCompanyId = true
        });

    }
}
