using Vortex.Infrastructure.Data;
using Vortex.Common.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class PayrollIncidentsCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.PayrollIncidentTypes.AnyAsync(x => x.CompanyId == companyId, ct))
            return;

        var incidentTypes = new List<PayrollIncidentTypeRecord>
        {
            new() { CompanyId = companyId, Code = "FALTA_INJ", Name = "Falta Injustificada", Category = "Absence", AffectsSalary = true, AffectsSeventhDay = true, AffectsAguinaldo = true, RequiresJustificationProof = false, Description = "Falta injustificada conforme al Art. 47 LFT." },
            new() { CompanyId = companyId, Code = "FALTA_JUST", Name = "Falta Justificada (Aviso previo)", Category = "Absence", AffectsSalary = true, AffectsSeventhDay = false, AffectsAguinaldo = false, RequiresJustificationProof = true, Description = "Ausencia justificada por motivo familiar o de fuerza mayor." },
            new() { CompanyId = companyId, Code = "PERMISO_CG", Name = "Permiso Con Goce de Sueldo", Category = "PermissionWithPay", AffectsSalary = false, AffectsSeventhDay = false, AffectsAguinaldo = false, RequiresJustificationProof = true, Description = "Permiso especial autorizado por Dirección." },
            new() { CompanyId = companyId, Code = "PERMISO_SG", Name = "Permiso Sin Goce de Sueldo", Category = "PermissionWithoutPay", AffectsSalary = true, AffectsSeventhDay = true, AffectsAguinaldo = true, RequiresJustificationProof = true, Description = "Permiso personal sin goce salarial." },
            new() { CompanyId = companyId, Code = "FESTIVO_LAB", Name = "Día Festivo Laborado (Doble)", Category = "HolidayWorked", AffectsSalary = false, AffectsSeventhDay = false, AffectsAguinaldo = false, RequiresJustificationProof = false, Description = "Pago de salario diario más 200% adicional (Art. 75 LFT)." },
            new() { CompanyId = companyId, Code = "INCAP_RT", Name = "Incapacidad IMSS Riesgo de Trabajo", Category = "Disability", AffectsSalary = true, AffectsSeventhDay = false, AffectsAguinaldo = false, RequiresJustificationProof = true, Description = "Incapacidad expedida por IMSS ramo RT (subsidio 100%)." },
            new() { CompanyId = companyId, Code = "SUSP_DISC", Name = "Suspensión Disciplinaria", Category = "Suspension", AffectsSalary = true, AffectsSeventhDay = true, AffectsAguinaldo = true, RequiresJustificationProof = true, Description = "Sanción reglamentaria según reglamento interno de trabajo." }
        };
        await dbContext.PayrollIncidentTypes.AddRangeAsync(incidentTypes, ct);
        await dbContext.SaveChangesAsync(ct);

        var clientIncidents = new List<ClientOperationalIncidentTypeRecord>
        {
            new() { CompanyId = companyId, Code = "RETARDO_CITA", Description = "Llegada con retardo a ventana de carga en planta", ClientName = "Heineken México", OperationType = "Carga / Despacho", BillingImpact = true },
            new() { CompanyId = companyId, Code = "RECHAZO_TEMPERATURA", Description = "Rechazo de termo por variación térmica en origen", ClientName = "Walmart Logistics", OperationType = "Cadena de Frío", BillingImpact = true },
            new() { CompanyId = companyId, Code = "MANIOBRA_EXTRA", Description = "Maniobra no programada en patio de descarga", ClientName = "Ternium México", OperationType = "Descarga de Patio", BillingImpact = false }
        };
        await dbContext.ClientOperationalIncidentTypes.AddRangeAsync(clientIncidents, ct);

        var emailRules = new List<IncidentAuthorizationEmailRule>
        {
            new() { CompanyId = companyId, PositionOrRole = "Jefe de Tráfico / Despacho", RecipientEmails = "trafico.autoriza@vortex.com, despachador@vortex.com", AutoCcInvolvedDepartment = true, ApprovalThresholdHours = 12, RequiresDirectorApproval = false },
            new() { CompanyId = companyId, PositionOrRole = "Gerente de Recursos Humanos", RecipientEmails = "rh.gerencia@vortex.com, compensaciones@vortex.com", AutoCcInvolvedDepartment = true, ApprovalThresholdHours = 24, RequiresDirectorApproval = false },
            new() { CompanyId = companyId, PositionOrRole = "Director de Operaciones", RecipientEmails = "direccion.operaciones@vortex.com", AutoCcInvolvedDepartment = true, ApprovalThresholdHours = 48, RequiresDirectorApproval = true }
        };
        await dbContext.IncidentAuthorizationEmailRules.AddRangeAsync(emailRules, ct);

        var aguinaldoConfigs = new List<AguinaldoIncidentImpactConfig>
        {
            new() { CompanyId = companyId, IncidentTypeId = incidentTypes[0].Id, IncidentTypeCode = "FALTA_INJ", IncidentTypeName = "Falta Injustificada", DeductsFromAguinaldoDays = true, DeductsFromPtuDays = true, MaxForgivableAbsencesPerYear = 0 },
            new() { CompanyId = companyId, IncidentTypeId = incidentTypes[3].Id, IncidentTypeCode = "PERMISO_SG", IncidentTypeName = "Permiso Sin Goce de Sueldo", DeductsFromAguinaldoDays = true, DeductsFromPtuDays = true, MaxForgivableAbsencesPerYear = 2 },
            new() { CompanyId = companyId, IncidentTypeId = incidentTypes[6].Id, IncidentTypeCode = "SUSP_DISC", IncidentTypeName = "Suspensión Disciplinaria", DeductsFromAguinaldoDays = true, DeductsFromPtuDays = true, MaxForgivableAbsencesPerYear = 0 }
        };
        await dbContext.AguinaldoIncidentImpactConfigs.AddRangeAsync(aguinaldoConfigs, ct);

        var scheduled = new List<IndividualScheduledBonusDeduction>
        {
            new() { CompanyId = companyId, EmployeeId = 101, EmployeeCode = "EMP-0101", EmployeeFullName = "Roberto Morales Jiménez", ConceptId = 201, ConceptName = "Préstamo Personal a Operador", ConceptType = "LoanDeduction", TotalOriginalAmount = 12000.0m, CurrentBalance = 7500.0m, InstallmentAmount = 750.0m, InstallmentsTotal = 16, InstallmentsApplied = 6, Frequency = "Weekly", Status = "Active", Comments = "Préstamo escolar autorizado por Dirección." },
            new() { CompanyId = companyId, EmployeeId = 102, EmployeeCode = "EMP-0102", EmployeeFullName = "Miguel Ángel Zavala Ruiz", ConceptId = 202, ConceptName = "Descuento por Equipo Celular Corporativo", ConceptType = "ToolDeduction", TotalOriginalAmount = 4500.0m, CurrentBalance = 1500.0m, InstallmentAmount = 500.0m, InstallmentsTotal = 9, InstallmentsApplied = 6, Frequency = "Weekly", Status = "Active", Comments = "Reposición de smartphone de bitácora." },
            new() { CompanyId = companyId, EmployeeId = 103, EmployeeCode = "EMP-0103", EmployeeFullName = "Carlos Eduardo Peña", ConceptId = 101, ConceptName = "Bono de Rendimiento Diésel Mensual", ConceptType = "BonusPerception", TotalOriginalAmount = 3000.0m, CurrentBalance = 3000.0m, InstallmentAmount = 1500.0m, InstallmentsTotal = 2, InstallmentsApplied = 0, Frequency = "Biweekly", Status = "Active", Comments = "Bono por superar 2.85 km/L en ruta centro-norte." }
        };
        await dbContext.IndividualScheduledBonusDeductions.AddRangeAsync(scheduled, ct);

        var batch = new PayrollConceptLayoutBatch
        {
            CompanyId = companyId,
            BatchFolio = $"LAY-{DateTime.UtcNow:yyyyMM}-001",
            PayrollPeriodId = 105,
            PeriodCode = "SEM-2026-42",
            FileName = "Layout_Conceptos_FlotaNorte_Sem42.xlsx",
            LayoutType = "Ordinario",
            TotalRows = 3,
            ValidRows = 3,
            ErrorRows = 0,
            TotalAmountPerceptions = 4500.0m,
            TotalAmountDeductions = 1250.0m,
            Status = "Validated",
            ValidationNotes = "Validación de formato correcta. 3 filas preparadas para dispersión."
        };
        await dbContext.PayrollConceptLayoutBatches.AddAsync(batch, ct);
        await dbContext.SaveChangesAsync(ct);

        var items = new List<PayrollConceptLayoutItem>
        {
            new() { CompanyId = companyId, BatchId = batch.Id, RowNumber = 1, EmployeeCode = "EMP-0101", EmployeeFullName = "Roberto Morales Jiménez", ConceptCode = "P001", ConceptName = "Bono Productividad", ConceptType = "Percepcion", Amount = 1500.0m, HoursOrDays = 0, Reference = "KM-1200", IsValid = true },
            new() { CompanyId = companyId, BatchId = batch.Id, RowNumber = 2, EmployeeCode = "EMP-0102", EmployeeFullName = "Miguel Ángel Zavala Ruiz", ConceptCode = "P001", ConceptName = "Bono Productividad", ConceptType = "Percepcion", Amount = 3000.0m, HoursOrDays = 0, Reference = "KM-2500", IsValid = true },
            new() { CompanyId = companyId, BatchId = batch.Id, RowNumber = 3, EmployeeCode = "EMP-0103", EmployeeFullName = "Carlos Eduardo Peña", ConceptCode = "D001", ConceptName = "Descuento Uniforme", ConceptType = "Deduccion", Amount = 1250.0m, HoursOrDays = 0, Reference = "UNIF-02", IsValid = true }
        };
        await dbContext.PayrollConceptLayoutItems.AddRangeAsync(items, ct);

        var disbursement = new NonFiscalPayrollTreasuryDisbursement
        {
            CompanyId = companyId,
            Folio = $"DISP-NF-{DateTime.UtcNow:yyyyMM}-001",
            PayrollPeriodId = 105,
            PeriodCode = "SEM-2026-42",
            DisbursementDate = DateTime.UtcNow,
            TotalAmount = 38500.00m,
            BankAccountId = 1,
            BankAccountNumber = "BBVA-0123456789",
            PaymentMethod = "InternalTransfer",
            DisbursementStatus = "Programmed",
            DisbursedBy = "Tesoreria Central",
            Comments = "Dispersión de viáticos de apoyo y gastos de ruta no comprobables."
        };
        await dbContext.NonFiscalPayrollTreasuryDisbursements.AddAsync(disbursement, ct);

        var ap = new NonFiscalPayrollAccountPayable
        {
            CompanyId = companyId,
            Folio = $"CXP-NF-{DateTime.UtcNow:yyyyMM}-001",
            PayrollPeriodId = 105,
            PeriodCode = "SEM-2026-42",
            BeneficiaryName = "Operadores Cuadrilla Norte",
            AccountingAccountId = 2101,
            AccountingAccountCode = "210-01-001",
            Concept = "Provisión de Compensaciones No Fiscales Sem 42",
            TotalAmount = 38500.00m,
            DueDate = DateTime.UtcNow.AddDays(5),
            Status = "Pending",
            HmacSignature = AuditDigestHelper.ComputeHexLower($"CXP-NF-{DateTime.UtcNow:yyyyMM}-001|38500.00_VORTEX_SALT_2026")
        };
        await dbContext.NonFiscalPayrollAccountsPayable.AddAsync(ap, ct);

        await dbContext.SaveChangesAsync(ct);
    }
}
