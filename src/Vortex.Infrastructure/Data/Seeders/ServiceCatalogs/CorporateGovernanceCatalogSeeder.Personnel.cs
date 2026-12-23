using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class CorporateGovernanceCatalogSeeder
{
    private static async Task SeedStructureAndChecklistsAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken)
    {
        var mtyBase = await dbContext.OperatingBases.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Code == "BASE-MTY", cancellationToken);
        var opsDept = await dbContext.CorporateDepartments.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Code == "DEP-OPS", cancellationToken);
        var mttoDept = await dbContext.CorporateDepartments.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Code == "DEP-MTTO", cancellationToken);

        if (mtyBase != null && !await dbContext.OperatingBaseParameters.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.OperatingBaseParameters.AddRange(
                new OperatingBaseParameter
                {
                    CompanyId = companyId,
                    BaseId = mtyBase.Id,
                    ParameterKey = "YARD_MAX_PARKING_CAPACITY_SLOTS",
                    ParameterName = "Capacidad Máxima de Bahías de Estacionamiento",
                    ParameterValue = "180",
                    DataType = "NUMERIC",
                    Description = "Número total de cajones disponibles para tractos y remolques en patio.",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                },
                new OperatingBaseParameter
                {
                    CompanyId = companyId,
                    BaseId = mtyBase.Id,
                    ParameterKey = "FUEL_TANK_CAPACITY_LITERS",
                    ParameterName = "Capacidad de Almacenamiento Diésel Patio (Litros)",
                    ParameterValue = "95000",
                    DataType = "NUMERIC",
                    Description = "Capacidad de dispensario y tanques autocontenidos de combustible en patio matriz.",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                }
            );
        }

        if (opsDept != null && mttoDept != null && !await dbContext.CorporateJobPositions.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.CorporateJobPositions.AddRange(
                new CorporateJobPosition
                {
                    CompanyId = companyId,
                    DepartmentId = opsDept.Id,
                    Code = "POS-OPR-FORANEO",
                    Title = "Operador de Tractocamión Quinta Rueda Foráneo",
                    Description = "Conducción de unidades tractocamión en rutas federales de largo itinerario con carga general y refrigerada.",
                    Responsibilities = "Conducción preventiva, cumplimiento Bitácora de Horas de Servicio Horas de Servicio, entrega puntual de evidencias POD.",
                    RequiredSkills = "Licencia Federal tipo B/E, Apto Médico vigente, 3 años de experiencia en doble articulado.",
                    RiskLevel = "CLASE_V",
                    WorkerCategory = "OPERATIVO",
                    MinSalaryMxn = 28000m,
                    MaxSalaryMxn = 48000m,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-18)
                },
                new CorporateJobPosition
                {
                    CompanyId = companyId,
                    DepartmentId = mttoDept.Id,
                    Code = "POS-MEC-DIESEL",
                    Title = "Técnico Mecánico Diésel Master ECM",
                    Description = "Diagnóstico por computadora, reparación de motores Cummins/Detroit y sistemas de frenos neumáticos.",
                    Responsibilities = "Mantenimiento preventivo B/C, afinaciones, diagnóstico de códigos INSITE y calibración de transmisiones.",
                    RequiredSkills = "Carrera técnica automotriz o diésel, certificación Cummins o Detroit, 2 años comprobables.",
                    RiskLevel = "CLASE_III",
                    WorkerCategory = "MANTENIMIENTO",
                    MinSalaryMxn = 18000m,
                    MaxSalaryMxn = 32000m,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-18)
                },
                new CorporateJobPosition
                {
                    CompanyId = companyId,
                    DepartmentId = opsDept.Id,
                    Code = "POS-COORD-TRAFICO",
                    Title = "Coordinador de Tráfico y Torre de Control",
                    Description = "Supervisión de despachos, asignación de viajes y atención a clientes corporativos en horario nocturno/diurno.",
                    Responsibilities = "Monitoreo GPS, asignación de viajes en ERP, balanceo de citas en patio y enlace con operadores.",
                    RequiredSkills = "Licenciatura en Logística o afín, manejo de sistemas TMS/ERP, capacidad de toma de decisiones bajo presión.",
                    RiskLevel = "CLASE_I",
                    WorkerCategory = "ADMINISTRATIVO",
                    MinSalaryMxn = 22000m,
                    MaxSalaryMxn = 36000m,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                }
            );
        }

        if (!await dbContext.RequisitionChecklistSections.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            var sec1 = new RequisitionChecklistSection
            {
                CompanyId = companyId,
                SectionCode = "SEC-IDENTIFICACION",
                SectionName = "Documentación de Identidad y Registro Fiscal",
                Order = 1,
                TargetWorkerCategory = "TODOS",
                IsMandatory = true,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
            };

            var sec2 = new RequisitionChecklistSection
            {
                CompanyId = companyId,
                SectionCode = "SEC-SCT-OPERADOR",
                SectionName = "Requisitos SCT y Certificaciones de Operador",
                Order = 2,
                TargetWorkerCategory = "OPERADOR",
                IsMandatory = true,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
            };

            dbContext.RequisitionChecklistSections.AddRange(sec1, sec2);
            await dbContext.SaveChangesAsync(cancellationToken);

            dbContext.RequisitionChecklistItems.AddRange(
                new RequisitionChecklistItem
                {
                    CompanyId = companyId,
                    SectionId = sec1.Id,
                    ItemCode = "DOC-INE",
                    ItemDescription = "Credencial de Elector INE Vigente (Frente y Reverso)",
                    DocumentType = "IDENTIFICACION_OFICIAL",
                    IsMandatory = true,
                    RequiresFileAttachment = true,
                    ExpiryValidationRequired = true,
                    Order = 1,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                },
                new RequisitionChecklistItem
                {
                    CompanyId = companyId,
                    SectionId = sec1.Id,
                    ItemCode = "DOC-CSF",
                    ItemDescription = "Constancia de Situación Fiscal SAT (no mayor a 3 meses)",
                    DocumentType = "CURP_RFC",
                    IsMandatory = true,
                    RequiresFileAttachment = true,
                    ExpiryValidationRequired = false,
                    Order = 2,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                },
                new RequisitionChecklistItem
                {
                    CompanyId = companyId,
                    SectionId = sec2.Id,
                    ItemCode = "DOC-LIC-FED",
                    ItemDescription = "Licencia Federal de Conductor Vigente (Digital o Plástica SCT)",
                    DocumentType = "LICENCIA_FEDERAL",
                    IsMandatory = true,
                    RequiresFileAttachment = true,
                    ExpiryValidationRequired = true,
                    Order = 1,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                },
                new RequisitionChecklistItem
                {
                    CompanyId = companyId,
                    SectionId = sec2.Id,
                    ItemCode = "DOC-APTO-MED",
                    ItemDescription = "Constancia de Examen Psicofísico Integral (Apto Médico SCT)",
                    DocumentType = "APTO_MEDICO",
                    IsMandatory = true,
                    RequiresFileAttachment = true,
                    ExpiryValidationRequired = true,
                    Order = 2,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                }
            );
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedRequisitionsAndEvidencesAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken)
    {
        var mtyBase = await dbContext.OperatingBases.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Code == "BASE-MTY", cancellationToken);
        var opsDept = await dbContext.CorporateDepartments.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Code == "DEP-OPS", cancellationToken);
        var posOperador = await dbContext.CorporateJobPositions.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Code == "POS-OPR-FORANEO", cancellationToken);

        if (posOperador != null && opsDept != null && mtyBase != null && !await dbContext.PersonnelRequisitions.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            var req1 = new PersonnelRequisition
            {
                CompanyId = companyId,
                Folio = "REQ-2026-0042",
                DepartmentId = opsDept.Id,
                JobPositionId = posOperador.Id,
                BaseId = mtyBase.Id,
                DirectBossName = "Ing. Roberto Cantú Garza",
                PositionsRequestedCount = 5,
                ContractType = "PERMANENTE",
                RequisitionReason = "INCREMENTO_TEMPORAL",
                MinOfferedSalaryMxn = 32000m,
                MaxOfferedSalaryMxn = 45000m,
                RequestedByName = "Lic. Andrea González Flores",
                HrApproverName = "Lic. Sofía Villaseñor Díaz",
                HrApprovalDateUtc = DateTime.UtcNow.AddDays(-5),
                DirectorApproverName = "Lic. Carlos Garza Sada",
                DirectorApprovalDateUtc = DateTime.UtcNow.AddDays(-3),
                Status = "APROBADA_DIR",
                InternalCandidatePreferred = false,
                Notes = "Requisición por expansión de rutas automotrices en el corredor Monterrey - Laredo.",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-7)
            };

            var req2 = new PersonnelRequisition
            {
                CompanyId = companyId,
                Folio = "REQ-2026-0043",
                DepartmentId = opsDept.Id,
                JobPositionId = posOperador.Id,
                BaseId = mtyBase.Id,
                DirectBossName = "Ing. Roberto Cantú Garza",
                PositionsRequestedCount = 3,
                ContractType = "PERMANENTE",
                RequisitionReason = "NUEVA_CREACION",
                MinOfferedSalaryMxn = 30000m,
                MaxOfferedSalaryMxn = 42000m,
                RequestedByName = "Lic. Andrea González Flores",
                HrApproverName = null,
                HrApprovalDateUtc = null,
                DirectorApproverName = null,
                DirectorApprovalDateUtc = null,
                Status = "PENDIENTE",
                InternalCandidatePreferred = true,
                Notes = "Sustitución programada y nuevo turno nocturno en base Apodaca.",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            };

            dbContext.PersonnelRequisitions.AddRange(req1, req2);
            await dbContext.SaveChangesAsync(cancellationToken);

            var licItem = await dbContext.RequisitionChecklistItems.FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ItemCode == "DOC-LIC-FED", cancellationToken);
            if (licItem != null)
            {
                dbContext.PersonnelRequisitionDocumentEvidences.Add(
                    new PersonnelRequisitionDocumentEvidence
                    {
                        CompanyId = companyId,
                        RequisitionId = req1.Id,
                        ChecklistItemId = licItem.Id,
                        CandidateName = "Juan Carlos Hernández López",
                        FileName = "licencia_federal_digital_jchl.pdf",
                        FileUrl = "https://cdn.vortexerp.com/docs/requisitions/2026/0042/licencia_jchl.pdf",
                        DocumentExpiryDateUtc = DateTime.UtcNow.AddMonths(18),
                        VerificationStatus = "VALIDADO",
                        VerifiedByName = "Lic. Sofía Villaseñor Díaz",
                        VerificationNotes = "Licencia Federal tipo B verificada contra portal oficial SCT.",
                        CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
                    }
                );
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
