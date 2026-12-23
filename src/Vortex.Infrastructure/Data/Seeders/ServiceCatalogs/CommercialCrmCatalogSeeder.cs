using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static class CommercialCrmCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.CrmCompanyAccounts.AnyAsync(c => c.CompanyId == companyId, ct))
            return;

        var exec = new CrmExecutiveAccount
        {
            CompanyId = companyId,
            EmployeeNumber = "EJEC-101",
            FullName = "Lic. Andrea Morales Garza",
            CorporateEmail = "andrea.morales@vortexlogistics.com",
            PhoneNumber = "+52 (81) 8234-5678",
            MonthlySalesQuota = 2500000m,
            CommissionPercentage = 1.75m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.CrmExecutiveAccounts.Add(exec);
        await dbContext.SaveChangesAsync(ct);

        var acc1 = new CrmCompanyAccount
        {
            CompanyId = companyId,
            AccountCode = "CLI-NEO-2026",
            TaxIdRfc = "CNE980412KJ9",
            LegalName = "Consorcio Químico del Noreste S.A. de C.V.",
            TradeName = "Química Noreste",
            IndustryGiro = "Química y Petroquímica",
            Website = "https://www.quimicanoreste.com",
            MainPhoneNumber = "+52 (81) 8150-1000",
            MainEmail = "trafico@quimicanoreste.com",
            AssignedExecutiveId = exec.Id,
            AccountStatus = "ACTIVE_CUSTOMER",
            CreditTermsDays = 30,
            CreditLimitAmount = 1500000m,
            OperationalNotes = "Requiere tolvas presurizadas y tractos con endoso HazMat permanente.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "INITIAL_SEED"
        };

        var acc2 = new CrmCompanyAccount
        {
            CompanyId = companyId,
            AccountCode = "CLI-FARM-007",
            TaxIdRfc = "FMX051119AA1",
            LegalName = "Farmacéutica Mexicana de Especialidades S.A. de C.V.",
            TradeName = "FarmaMex Salud",
            IndustryGiro = "Farmacéutica y Cadena de Frío",
            Website = "https://www.farmamex.com.mx",
            MainPhoneNumber = "+52 (55) 5422-9900",
            MainEmail = "cadena.frio@farmamex.com.mx",
            AssignedExecutiveId = exec.Id,
            AccountStatus = "QUALIFIED",
            CreditTermsDays = 45,
            CreditLimitAmount = 3000000m,
            OperationalNotes = "Auditoría obligatoria de sanitización de remolques Thermo King y certificado COFEPRIS.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "INITIAL_SEED"
        };

        dbContext.CrmCompanyAccounts.AddRange(acc1, acc2);
        await dbContext.SaveChangesAsync(ct);

        var contact = new CrmContactPerson
        {
            CompanyId = companyId,
            CrmCompanyAccountId = acc1.Id,
            FirstName = "Ing. Roberto",
            LastName = "Villarreal Sáenz",
            JobTitle = "Director de Logística y Cadena de Suministro",
            Department = "Cadena de Suministro",
            EmailAddress = "roberto.villarreal@quimicanoreste.com",
            PhoneNumber = "+52 (81) 8150-1045",
            MobileNumber = "+52 (81) 1290-8877",
            DecisionLevel = "DECISION_MAKER",
            IsPrimaryContact = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.CrmContactPersons.Add(contact);

        var quote = new CommercialFreightQuotation
        {
            CompanyId = companyId,
            FolioNumber = "COT-2026-00101",
            CrmCompanyAccountId = acc1.Id,
            ExecutiveId = exec.Id,
            QuotationDate = DateTime.UtcNow,
            ExpirationDate = DateTime.UtcNow.AddDays(15),
            OriginCity = "Monterrey, N.L.",
            DestinationCity = "Altamira, Tamps.",
            DistanceKm = 520m,
            VehicleConfiguration = "T3-S2",
            IsHazMat = true,
            IsRefrigerated = false,
            RequiresCofepris = false,
            BaseFreightCharge = 26500.00m,
            EstimatedDieselCost = 9800.00m,
            EstimatedTollsCost = 3100.00m,
            SpecialChargesAmount = 1800.00m,
            MarginPercentage = 22.50m,
            SubtotalAmount = 28300.00m,
            VatTaxRate = 0.16m,
            VatTaxAmount = 4528.00m,
            VatRetentionRate = 0.04m,
            VatRetentionAmount = 1132.00m,
            TotalAmount = 31696.00m,
            CurrencyCode = "MXN",
            QuotationStatus = "PRICING_APPROVED",
            AuthorizedBy = "DIR_FINANZAS",
            AuthorizedAtUtc = DateTime.UtcNow,
            LegalTermsConditions = "Tarifa válida sujeta a revisión mensual por variaciones de diésel mayores a 5%.",
            AuditTokenHash = AuditDigestHelper.ComputeHexLower($"COT-2026-00101:{acc1.Id}:31696.00" + ":VTX-CRM-SALT"),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.CommercialFreightQuotations.Add(quote);

        var agreement = new CommercialSalesAgreement
        {
            CompanyId = companyId,
            AgreementFolio = "CNV-2026-00042",
            CrmCompanyAccountId = acc1.Id,
            AgreementTitle = "Convenio Anual Tolvas Químicas MTY - Altamira",
            ValidFrom = DateTime.UtcNow.Date,
            ValidTo = DateTime.UtcNow.Date.AddYears(1),
            AgreedFreightRate = 26500.00m,
            RateType = "PER_TRIP",
            RequiresCofeprisValidation = false,
            AgreementStatus = "AUTHORIZED",
            ApprovedBy = "DIR_COMERCIAL",
            ApprovedAtUtc = DateTime.UtcNow,
            ApprovalComments = "Tarifa anual aprobada con volumen mensual proyectado de 24 viajes.",
            SecurityTokenSha256 = AuditDigestHelper.ComputeHexLower($"CNV-2026-00042:{acc1.Id}:AUTHORIZED" + ":VTX-CRM-SALT"),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.CommercialSalesAgreements.Add(agreement);

        await dbContext.SaveChangesAsync(ct);
    }
}
