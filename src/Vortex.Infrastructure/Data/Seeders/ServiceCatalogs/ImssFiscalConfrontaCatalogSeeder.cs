using Vortex.Infrastructure.Data;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class ImssFiscalConfrontaCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.ImssConfrontaBatches.AnyAsync(x => x.CompanyId == companyId))
            return;

        var batch = new ImssConfrontaBatch
        {
            CompanyId = companyId,
            BatchFolio = "CONF-2026-09-0001",
            FiscalYear = 2026,
            FiscalMonth = 9,
            BatchType = "SUA_VS_EMIS",
            SourceFileName = "CONFRONTA_EMISION_IMSS_SEP2026.xlsx",
            TotalRecordsProcessed = 145,
            DiscrepanciesCount = 2,
            TotalErpSbcSumMxn = 1250400.00m,
            TotalImssSbcSumMxn = 1249950.00m,
            TotalVarianceMxn = 450.00m,
            Status = "HAS_DISCREPANCIES",
            ProcessedBy = "Lic. Claudia Morales (Auditoría Fiscal)",
            ProcessedDateUtc = DateTime.UtcNow.AddDays(-5),
            SummaryNotes = "Confronta mensual de emisión SUA vs prenómina septiembre 2026 con 2 variaciones de SBC detectadas."
        };
        dbContext.ImssConfrontaBatches.Add(batch);
        await dbContext.SaveChangesAsync();

        dbContext.ImssConfrontaDiscrepancies.AddRange(
            new ImssConfrontaDiscrepancy
            {
                CompanyId = companyId,
                BatchId = batch.Id,
                DiscrepancyFolio = "DISC-2026-0001",
                EmployeeNumber = "EMP-0142",
                SocialSecurityNumber = "34098765431",
                Curp = "GARM850412HNLRL09",
                EmployeeFullName = "Martín García Rodríguez",
                DiscrepancyType = "SBC_MISMATCH",
                ErpValue = 650.50m,
                ImssValue = 612.00m,
                VarianceAmount = 38.50m,
                Severity = "MEDIUM",
                Status = "OPEN",
                ResolutionNotes = "Variabilidad de bonos bimestrales no reflejada en SUA del mes."
            },
            new ImssConfrontaDiscrepancy
            {
                CompanyId = companyId,
                BatchId = batch.Id,
                DiscrepancyFolio = "DISC-2026-0002",
                EmployeeNumber = "EMP-0209",
                SocialSecurityNumber = "45129876540",
                Curp = "LOPE900823MNLRR02",
                EmployeeFullName = "Elena López Coronado",
                DiscrepancyType = "INFONAVIT_CREDIT_MISMATCH",
                ErpValue = 1250.00m,
                ImssValue = 1580.00m,
                VarianceAmount = 330.00m,
                Severity = "HIGH",
                Status = "OPEN",
                ResolutionNotes = "Aviso de modificación de factor de descuento Infonavit no notificado a tiempo."
            }
        );

        dbContext.ImssDeterminationCedulas.Add(new ImssDeterminationCedula
        {
            CompanyId = companyId,
            CedulaFolio = "CED-IMSS-2026-B5-001",
            FiscalYear = 2026,
            FiscalBimester = 5,
            EmployerRegistrationNumber = "Y671234510",
            ActiveWorkersCount = 145,
            FixedPatronalQuotaMxn = 45200.00m,
            ExcedentObreroQuotaMxn = 12400.00m,
            CashBenefitsQuotaMxn = 9800.00m,
            DisabilityAndLifeQuotaMxn = 15600.00m,
            SeveranceAndOldAgeQuotaMxn = 82400.00m,
            DaycareAndBenefitsQuotaMxn = 7800.00m,
            OccupationalRiskQuotaMxn = 23500.00m,
            InfonavitTotalAmortizationMxn = 38900.00m,
            TotalAmountPayableMxn = 235600.00m,
            PaymentStatus = "PENDING",
            PaymentDueDateUtc = DateTime.UtcNow.AddDays(12)
        });

        dbContext.AnnualTaxAdjustmentRecords.AddRange(
            new AnnualTaxAdjustmentRecord
            {
                CompanyId = companyId,
                AdjustmentFolio = "AJ-ISR-2026-0001",
                FiscalYear = 2026,
                EmployeeId = 142,
                EmployeeNumber = "EMP-0142",
                EmployeeFullName = "Martín García Rodríguez",
                Rfc = "GARM850412AB1",
                TotalTaxableEarningsMxn = 285400.00m,
                TotalTaxExemptEarningsMxn = 35200.00m,
                TotalIsrWithheldDuringYearMxn = 31200.00m,
                CalculatedAnnualIsrMxn = 29800.00m,
                BalanceInFavorMxn = 1400.00m,
                BalancePayableMxn = 0.00m,
                EmployeePresentsOwnDeclaration = false,
                Status = "CALCULATED",
                AppliedInPayrollPeriod = "SEM-2026-51"
            },
            new AnnualTaxAdjustmentRecord
            {
                CompanyId = companyId,
                AdjustmentFolio = "AJ-ISR-2026-0002",
                FiscalYear = 2026,
                EmployeeId = 209,
                EmployeeNumber = "EMP-0209",
                EmployeeFullName = "Elena López Coronado",
                Rfc = "LOPE900823XY2",
                TotalTaxableEarningsMxn = 420000.00m,
                TotalTaxExemptEarningsMxn = 48000.00m,
                TotalIsrWithheldDuringYearMxn = 52000.00m,
                CalculatedAnnualIsrMxn = 54200.00m,
                BalanceInFavorMxn = 0.00m,
                BalancePayableMxn = 2200.00m,
                EmployeePresentsOwnDeclaration = true,
                Status = "EXEMPT_BY_REQUEST",
                AppliedInPayrollPeriod = "SEM-2026-51"
            }
        );

        var layout = new GenericLayoutMaster
        {
            CompanyId = companyId,
            LayoutCode = "LAY-CONFRONTA-SUA",
            Name = "Layout Oficial de Emisión SUA para Confronta",
            Category = "FISCAL",
            TargetEntity = "ImssConfrontaBatch",
            FileFormat = "TXT_DELIMITED",
            Delimiter = "|",
            HasHeaderRow = true,
            TotalFieldsConfigured = 3,
            IsActive = true,
            Description = "Estructura estándar para lectura de archivos de confronta mensual del IMSS."
        };
        dbContext.GenericLayoutMasters.Add(layout);
        await dbContext.SaveChangesAsync();

        dbContext.GenericLayoutFieldMappings.AddRange(
            new GenericLayoutFieldMapping
            {
                CompanyId = companyId,
                LayoutMasterId = layout.Id,
                FieldName = "NSS",
                TargetColumnName = "SocialSecurityNumber",
                ColumnIndex = 0,
                DataType = "STRING",
                IsRequired = true,
                ValidationRegex = @"^\d{11}$"
            },
            new GenericLayoutFieldMapping
            {
                CompanyId = companyId,
                LayoutMasterId = layout.Id,
                FieldName = "CURP",
                TargetColumnName = "Curp",
                ColumnIndex = 1,
                DataType = "STRING",
                IsRequired = true,
                ValidationRegex = @"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$"
            },
            new GenericLayoutFieldMapping
            {
                CompanyId = companyId,
                LayoutMasterId = layout.Id,
                FieldName = "SBC_IMSS",
                TargetColumnName = "ImssValue",
                ColumnIndex = 2,
                DataType = "DECIMAL",
                IsRequired = true
            }
        );

        dbContext.FiscalVoucherConcepts.AddRange(
            new FiscalVoucherConcept
            {
                CompanyId = companyId,
                ConceptCode = "SRV-FLETE-GRAL",
                SatClaveProdServ = "78101802",
                SatClaveUnidad = "E48",
                Name = "Servicio de Transporte de Carga Terrestre General",
                Description = "Flete carretero federal de mercancías en caja seca o tolva.",
                DefaultUnitPriceMxn = 32000.00m,
                DefaultVatRate = 0.16m,
                DefaultRetentionVatRate = 0.04m,
                AppliesToFreight = true,
                IsActive = true
            },
            new FiscalVoucherConcept
            {
                CompanyId = companyId,
                ConceptCode = "SRV-MANIOBRA-ANDEN",
                SatClaveProdServ = "78141501",
                SatClaveUnidad = "E48",
                Name = "Maniobras de Carga y Descarga en Andén",
                Description = "Servicio de estiba, carga y acomodo en rampa de patio.",
                DefaultUnitPriceMxn = 1250.00m,
                DefaultVatRate = 0.16m,
                DefaultRetentionVatRate = 0.00m,
                AppliesToFreight = false,
                IsActive = true
            }
        );

        dbContext.XmlCfdiAuditRecords.Add(new XmlCfdiAuditRecord
        {
            CompanyId = companyId,
            Uuid = "4B87216F-3C2A-4D88-912B-AA7821948210",
            Folio = "VOR-8201",
            Series = "FA",
            CfdiType = "I",
            IssuerRfc = "VTX980123AB1",
            IssuerName = "VORTEX LOGISTICS S.A. DE C.V.",
            ReceiverRfc = "CME910514XYZ",
            ReceiverName = "CORPORATIVO MANUFACTURERO DEL NORTE S.A.",
            EmissionDateUtc = DateTime.UtcNow.AddDays(-2),
            StampedDateUtc = DateTime.UtcNow.AddDays(-2).AddMinutes(1),
            SubtotalMxn = 32000.00m,
            TotalTaxesMxn = 3840.00m,
            TotalAmountMxn = 35840.00m,
            PacRfc = "SFE080701W22",
            SatStatus = "VIGENTE",
            HasValidDigitalStamp = true,
            HasValidXmlSchema = true,
            ValidationNotes = "Validación exitosa de sellos CSD y PAC ante el SAT.",
            XmlContentSnippet = "<cfdi:Comprobante Version=\"4.0\" Total=\"35840.00\" Moneda=\"MXN\" ... />"
        });

        dbContext.FiscalTaxMasters.AddRange(
            new FiscalTaxMaster
            {
                CompanyId = companyId,
                TaxCode = "IVA-16",
                Name = "Impuesto al Valor Agregado 16%",
                TaxType = "TRASLADO",
                SatTaxCode = "002",
                RatePercentage = 16.0m,
                AppliesToFreight = true,
                IsActive = true,
                Description = "IVA estándar federal tasa general."
            },
            new FiscalTaxMaster
            {
                CompanyId = companyId,
                TaxCode = "RET-IVA-4",
                Name = "Retención de IVA 4% Autotransporte",
                TaxType = "RETENCION",
                SatTaxCode = "002",
                RatePercentage = 4.0m,
                AppliesToFreight = true,
                IsActive = true,
                Description = "Retención fiscal obligatoria en servicios de autotransporte federal (LIVA Art. 1-A)."
            }
        );

        await dbContext.SaveChangesAsync();
    }
}
