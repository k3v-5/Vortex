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
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken = default)
    {
        await SeedCorporateBasicsAsync(dbContext, companyId, cancellationToken);
        await SeedStructureAndChecklistsAsync(dbContext, companyId, cancellationToken);
        await SeedRequisitionsAndEvidencesAsync(dbContext, companyId, cancellationToken);
    }

    private static async Task SeedCorporateBasicsAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken)
    {
        if (!await dbContext.CorporateShareholders.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.CorporateShareholders.AddRange(
                new CorporateShareholder
                {
                    CompanyId = companyId,
                    FullName = "Inversiones y Transporte del Norte S.A. de C.V.",
                    Rfc = "ITN9805128T1",
                    PostalCode = "64000",
                    Nationality = "MEXICANA",
                    ShareholdingPercentage = 51.0m,
                    SharesCount = 510000,
                    VotingPowerPercentage = 51.0m,
                    Status = "ACTIVO",
                    BoardRole = "PRESIDENTE",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-24)
                },
                new CorporateShareholder
                {
                    CompanyId = companyId,
                    FullName = "Corporativo Logístico Transfronterizo S.A.P.I. de C.V.",
                    Rfc = "CLT041120K89",
                    PostalCode = "66260",
                    Nationality = "MEXICANA",
                    ShareholdingPercentage = 34.0m,
                    SharesCount = 340000,
                    VotingPowerPercentage = 34.0m,
                    Status = "ACTIVO",
                    BoardRole = "SECRETARIO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-18)
                },
                new CorporateShareholder
                {
                    CompanyId = companyId,
                    FullName = "Fondo Privado de Capital de Movilidad S.K.",
                    Rfc = "FPC180703991",
                    PostalCode = "01000",
                    Nationality = "EXTRANJERA",
                    ShareholdingPercentage = 15.0m,
                    SharesCount = 150000,
                    VotingPowerPercentage = 15.0m,
                    Status = "ACTIVO",
                    BoardRole = "VOCAL",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-12)
                }
            );
        }

        if (!await dbContext.CorporateCompanyGroups.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.CorporateCompanyGroups.AddRange(
                new CorporateCompanyGroup
                {
                    CompanyId = companyId,
                    GroupCode = "GRP-VORTEX",
                    GroupName = "Consorcio Logístico Vortex Multimodal",
                    GroupType = "HOLDING",
                    Description = "Consorcio de transporte pesado, logística transfronteriza y almacenamiento refrigerado.",
                    ShareData = true,
                    ShareCompanies = true,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-36)
                },
                new CorporateCompanyGroup
                {
                    CompanyId = companyId,
                    GroupCode = "GRP-TERMINALES",
                    GroupName = "Red de Patios y Terminales Intermodales del Bajío",
                    GroupType = "FILIAL",
                    Description = "Terminales de transbordo, cross-docking y patios fiscalizados en el corredor Laredo - CDMX.",
                    ShareData = true,
                    ShareCompanies = false,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-20)
                }
            );
        }

        if (!await dbContext.CompanyParameterSettings.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.CompanyParameterSettings.AddRange(
                new CompanyParameterSetting
                {
                    CompanyId = companyId,
                    ParameterKey = "CFDI_AUTO_STAMP_TRIP_SETTLEMENT",
                    ParameterName = "Timbrado Automático de Liquidaciones de Operador",
                    ParameterValue = "TRUE",
                    DataType = "BOOLEAN",
                    Category = "FACTURACION",
                    Description = "Emite y timbra CFDI 4.0 con complemento de nómina/liquidación de viaje al aprobar el cierre.",
                    IsEditable = true,
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-10)
                },
                new CompanyParameterSetting
                {
                    CompanyId = companyId,
                    ParameterKey = "DIESEL_MAX_VARIANCE_TOLERANCE_PCT",
                    ParameterName = "Tolerancia Máxima Desviación Diésel ECM vs Carga",
                    ParameterValue = "4.50",
                    DataType = "NUMERIC",
                    Category = "OPERACIONES",
                    Description = "Porcentaje máximo de variación tolerada en consumo de combustible antes de emitir alerta de ordeña.",
                    IsEditable = true,
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-8)
                },
                new CompanyParameterSetting
                {
                    CompanyId = companyId,
                    ParameterKey = "HR_MANDATORY_MEDICAL_FIT_CHECK",
                    ParameterName = "Obligatoriedad de Apto Médico SCT Vigente para Operador",
                    ParameterValue = "TRUE",
                    DataType = "BOOLEAN",
                    Category = "RH",
                    Description = "Bloquea la contratación o asignación a viaje si el Apto Médico tiene menos de 15 días de vigencia.",
                    IsEditable = false,
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-14)
                }
            );
        }

        if (!await dbContext.OperatingBases.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.OperatingBases.AddRange(
                new OperatingBase
                {
                    CompanyId = companyId,
                    Code = "BASE-MTY",
                    Name = "Terminal Matriz Monterrey / Apodaca",
                    Address = "Carretera Miguel Alemán Km 22.5, Parque Industrial Monterrey",
                    LocationCity = "Apodaca",
                    State = "Nuevo León",
                    RadiusKm = 45.0m,
                    IsRegionalHub = true,
                    AccountingPrefix = "01-MTY",
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-30)
                },
                new OperatingBase
                {
                    CompanyId = companyId,
                    Code = "BASE-NLD",
                    Name = "Terminal Fronteriza Nuevo Laredo",
                    Address = "Libramiento Mex II Km 8, Col. Puente del Comercio",
                    LocationCity = "Nuevo Laredo",
                    State = "Tamaulipas",
                    RadiusKm = 25.0m,
                    IsRegionalHub = false,
                    AccountingPrefix = "02-NLD",
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-24)
                },
                new OperatingBase
                {
                    CompanyId = companyId,
                    Code = "BASE-QRO",
                    Name = "Terminal Centro - Bajío Querétaro",
                    Address = "Autopista México-Querétaro Km 198, Parque El Marqués",
                    LocationCity = "El Marqués",
                    State = "Querétaro",
                    RadiusKm = 35.0m,
                    IsRegionalHub = true,
                    AccountingPrefix = "03-QRO",
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-15)
                }
            );
        }

        if (!await dbContext.CorporateDepartments.AnyAsync(e => e.CompanyId == companyId, cancellationToken))
        {
            dbContext.CorporateDepartments.AddRange(
                new CorporateDepartment
                {
                    CompanyId = companyId,
                    Code = "DEP-OPS",
                    Name = "Operaciones, Tráfico y Despacho",
                    Description = "Gestión de flota en ruta, asignación de tractores, monitoreo y logística 24/7.",
                    ManagerName = "Ing. Roberto Cantú Garza",
                    CostCenterCode = "CC-OPS-100",
                    Order = 1,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-24)
                },
                new CorporateDepartment
                {
                    CompanyId = companyId,
                    Code = "DEP-MTTO",
                    Name = "Mantenimiento Preventivo y Taller Mecánico",
                    Description = "Mantenimiento mecánico y electrónico de tractocamiones, remolques y termógrafos.",
                    ManagerName = "Ing. Manuel Alejandro Treviño",
                    CostCenterCode = "CC-MTTO-200",
                    Order = 2,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-24)
                },
                new CorporateDepartment
                {
                    CompanyId = companyId,
                    Code = "DEP-RH",
                    Name = "Capital Humano y Talento Organizacional",
                    Description = "Reclutamiento de operadores calificados, nómina, medicina laboral y cumplimiento SCT.",
                    ManagerName = "Lic. Sofía Villaseñor Díaz",
                    CostCenterCode = "CC-RH-300",
                    Order = 3,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow.AddMonths(-24)
                }
            );
        }

        await dbContext.SaveChangesAsync(cancellationToken);

    }
}
