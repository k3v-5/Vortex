using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Payroll;

public static class PayrollBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-caja-ahorro-trabajadores-listado",
        Title = "Padrón de Afiliación de Trabajadores a Caja de Ahorro",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("NumeroEmpleado", "No. Colaborador", "string"),
        new("Colaborador", "Nombre del Colaborador", "string"),
        new("PeriodoAhorro", "Periodo Activo", "string"),
        new("AportacionQuincenal", "Aportación Quincenal", "currency"),
        new("TotalAportado", "Total Aportado", "currency"),
        new("TotalRetirado", "Total Retirado", "currency"),
        new("SaldoActual", "Saldo en Fondo", "currency"),
        new("Estatus", "Estatus Afiliación", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Empleado / Nombre", "string"),
        new("estatus", "Estatus Cuenta", "string")
        }
        },
        storedProcedure: "stp_CajaAhorroTrabajadores_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-baja",
        Title = "Bajas de Trabajadores ante el IMSS / IDSE",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("Nss", "NSS", "string"),
        new("MovementDate", "Fecha Baja", "date"),
        new("SeparationReason", "Causa de Baja", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Motivo", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosBaja_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-baja-v2",
        Title = "Consola de Lotes de Baja IMSS y Finiquitos V2",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("SeparationReason", "Causa Baja", "string"),
        new("IdseBatchFolio", "Folio Lote IDSE", "string"),
        new("AcknowledgmentNumber", "No. Acuse", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Folio IDSE", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosBaja_v2_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-modificacion-salario",
        Title = "Modificaciones de Salario Mixto e Integrado IMSS",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("Nss", "NSS", "string"),
        new("BaseSalary", "Salario Base ($)", "currency"),
        new("DailyIntegratedSalary", "SDI ($)", "currency"),
        new("MovementDate", "Fecha Cambio", "date"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / NSS", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosModificacionSalario_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-modificacion-salario-v2",
        Title = "Modificación Masiva V2 de Salarios y Variables Bimestrales",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("DailyIntegratedSalary", "SDI ($)", "currency"),
        new("EmployerRegistration", "Registro Patronal", "string"),
        new("IdseBatchFolio", "Lote IDSE", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Registro", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosModificacionSalario_v2_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-incapacidades",
        Title = "Registro Patronal y Certificados de Incapacidad IMSS",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("CertificateFolio", "Folio Certificado", "string"),
        new("DisabilityBranch", "Rama Incapacidad", "string"),
        new("DisabilityType", "Tipo", "string"),
        new("DaysSubsidized", "Días", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Certificado / Trabajador", "string"),
        new("branch", "Rama Incapacidad", "string")
        }
        },
        storedProcedure: "stp_Trabajadores_Incapacidade_list"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-incapacidades-trabajador",
        Title = "Expediente de Incapacidades Médicas por Trabajador",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("CertificateFolio", "Folio", "string"),
        new("StartDate", "Fecha Inicio", "date"),
        new("EndDate", "Fecha Término", "date"),
        new("DaysSubsidized", "Días", "number"),
        new("IsSt7Approved", "Dictamen ST-7", "boolean"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Código", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_TrabajadorIncapacidades_Select_v2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-deducciones",
        Title = "Catálogo Maestro de Conceptos de Deducción de Nómina",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DeductionCode", "Código", "string"),
        new("ConceptName", "Concepto", "string"),
        new("DeductionCategory", "Categoría", "string"),
        new("SatDeductionCode", "Clave SAT", "string"),
        new("IsRecurring", "Recurrente", "boolean"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Concepto", "string"),
        new("category", "Categoría", "string")
        }
        },
        storedProcedure: "stp_Nomina_DeduccionGlobal_Select_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-salario-minimo",
        Title = "Catálogo Histórico de Salarios Mínimos Generales y Frontera",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EffectiveYear", "Año", "number"),
        new("ZoneType", "Zona Geográfica", "string"),
        new("DailyWage", "Salario Mínimo ($)", "currency"),
        new("UmaDailyValue", "UMA ($)", "currency"),
        new("UmiDailyValue", "UMI ($)", "currency"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Año / Zona", "string")
        }
        },
        storedProcedure: "stp_SalarioMinimo_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-salario-minimo-v2",
        Title = "Parámetros Vigentes de Salarios Mínimos y Topes UMA IMSS",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EffectiveYear", "Año Vigencia", "number"),
        new("ZoneType", "Zona", "string"),
        new("DailyWage", "Salario Diario ($)", "currency"),
        new("UmaDailyValue", "UMA ($)", "currency"),
        new("ImssUpperCapSalary", "Tope 25 UMAs ($)", "currency"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Año / Zona", "string")
        }
        },
        storedProcedure: "stp_SalarioMinimo_Select_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-autoriza-pension",
        Title = "Consola de Autorización y Dispersión de Pensiones Alimenticias",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeCode", "Código", "string"),
        new("EmployeeFullName", "Trabajador", "string"),
        new("BeneficiaryName", "Beneficiaria(o)", "string"),
        new("BeneficiaryBank", "Banco Dispersión", "string"),
        new("PercentageOrAmount", "Monto / %", "number"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Trabajador / Beneficiaria", "string"),
        new("status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_NominaReciboPensionAlimenticia_Lista_v2"
        );
    }
}
