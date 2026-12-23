using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    private void EnsureSeedData()
    {
        if (!_dbContext.BeneficiaryMasters.Any())
        {
            var b1 = new BeneficiaryMaster
            {
                BeneficiaryCode = "BEN-0001",
                LegalName = "Combustibles y Lubricantes del Norte S.A. de C.V.",
                CommercialName = "Combustibles del Norte",
                TaxId = "CLN100203AA1",
                PersonType = "MORAL",
                Nationality = "MEXICANA",
                IsVendor = true,
                IsCustomer = false,
                IsCreditor = true,
                IsCarrierPartner = false,
                Status = "ACTIVO",
                CompanyId = 1,
                FiscalProfile = new BeneficiaryTaxAndFiscalProfile
                {
                    FiscalRegimeSat = "601",
                    CfdiUsageDefault = "G03",
                    PostalCode = "66050",
                    State = "Nuevo León",
                    Municipality = "General Escobedo",
                    Neighborhood = "Parque Industrial Escobedo",
                    Street = "Av. de la Industria",
                    ExternalNumber = "1200",
                    TaxValidationStatus = "VALIDADO",
                    LastSatValidationDateUtc = DateTime.UtcNow.AddDays(-10),
                    ConstanciaSatUuid = "F4A7B2C1-3D8E-4A9B-9812-7A128B9C0E23",
                    HasPositiveOpinion32D = true,
                    Opinion32DExpirationUtc = DateTime.UtcNow.AddDays(20),
                    CompanyId = 1,
                },
                CommercialTerm = new BeneficiaryCommercialTerm
                {
                    CreditDays = 30,
                    CreditLimitAmount = 500000.00m,
                    PaymentMethodDefault = "PPD",
                    CurrencyDefault = "MXN",
                    OperationType = "PROVEEDOR_COMBUSTIBLE",
                    SupplierCategory = "DIESEL",
                    AccountingAccountVendor = "2101-001-0001",
                    CompanyId = 1,
                },
                Branches = new List<BeneficiaryBranch>
                {
                    new()
                    {
                        BranchCode = "SUC-01",
                        BranchName = "Planta Escobedo Matriz",
                        ContactPhone = "81-8300-1100",
                        ContactEmail = "ventas@combustiblesnorte.com",
                        State = "Nuevo León",
                        City = "General Escobedo",
                        AddressLine = "Av. de la Industria 1200",
                        IsMainBranch = true,
                        CompanyId = 1,
                    }
                },
                BankAccounts = new List<BeneficiaryDisbursementAccount>
                {
                    new()
                    {
                        BankName = "BBVA México",
                        BankCodeSat = "012",
                        ClabeNumber = "012180001234567890",
                        AccountNumber = "0123456789",
                        Currency = "MXN",
                        IsDefault = true,
                        AccountHolderName = "Combustibles y Lubricantes del Norte S.A. de C.V.",
                        VerificationStatus = "VERIFICADA",
                        AuthorizedByUserId = 1,
                        AuthorizedDateUtc = DateTime.UtcNow.AddDays(-30),
                        CompanyId = 1,
                    }
                },
                Contacts = new List<BeneficiaryContact>
                {
                    new()
                    {
                        FullName = "Ing. Roberto Garza Sada",
                        JobTitle = "Director Comercial",
                        Email = "rgarza@combustiblesnorte.com",
                        Phone = "81-8300-1101",
                        Department = "VENTAS",
                        IsLegalRepresentative = true,
                        ReceivesPaymentNotifications = true,
                        CompanyId = 1,
                    }
                },
                Documents = new List<BeneficiaryDocumentAttachment>
                {
                    new()
                    {
                        DocumentType = "SAT_CONSTANCIA",
                        DocumentFolio = "CSF-2026-9901",
                        FileName = "ConstanciaSituacionFiscal_CLN100203AA1.pdf",
                        FilePath = "/storage/beneficiaries/CLN100203AA1/csf.pdf",
                        FileHashSha256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                        ValidUntilUtc = DateTime.UtcNow.AddMonths(6),
                        VerificationStatus = "VIGENTE",
                        CompanyId = 1,
                    }
                },
                ExpenseConcepts = new List<BeneficiaryExpenseConceptMapping>
                {
                    new()
                    {
                        ExpenseConceptCode = "DSL-DIESEL-PEMEX",
                        ExpenseConceptName = "Combustible Diesel Ultra Bajo Azufre (UBA)",
                        SatWithholdingRatePercent = 0.0m,
                        AccountingAccountCode = "5101-001-0001",
                        RequiresTaxVoucherUuid = true,
                        CompanyId = 1,
                    }
                }
            };

            var b2 = new BeneficiaryMaster
            {
                BeneficiaryCode = "BEN-0002",
                LegalName = "Auto Express Regiomontano S.A. de C.V.",
                CommercialName = "Auto Express Regio",
                TaxId = "AER980405BB2",
                PersonType = "MORAL",
                Nationality = "MEXICANA",
                IsVendor = true,
                IsCustomer = false,
                IsCreditor = false,
                IsCarrierPartner = true,
                Status = "ACTIVO",
                CompanyId = 1,
                FiscalProfile = new BeneficiaryTaxAndFiscalProfile
                {
                    FiscalRegimeSat = "601",
                    CfdiUsageDefault = "G03",
                    PostalCode = "66450",
                    State = "Nuevo León",
                    Municipality = "San Nicolás de los Garza",
                    Neighborhood = "La Fe",
                    Street = "Av. Manuel L. Barragán",
                    ExternalNumber = "450",
                    TaxValidationStatus = "VALIDADO",
                    LastSatValidationDateUtc = DateTime.UtcNow.AddDays(-15),
                    ConstanciaSatUuid = "B9C8D7E6-5F4A-3B2C-1D0E-9F8E7D6C5B4A",
                    HasPositiveOpinion32D = true,
                    Opinion32DExpirationUtc = DateTime.UtcNow.AddDays(15),
                    CompanyId = 1,
                },
                CommercialTerm = new BeneficiaryCommercialTerm
                {
                    CreditDays = 15,
                    CreditLimitAmount = 800000.00m,
                    PaymentMethodDefault = "PPD",
                    CurrencyDefault = "MXN",
                    OperationType = "FLETES_PERMISIONARIO",
                    SupplierCategory = "TRANSPORTE",
                    AccountingAccountVendor = "2101-002-0004",
                    CompanyId = 1,
                },
                Branches = new List<BeneficiaryBranch>
                {
                    new()
                    {
                        BranchCode = "SUC-REGIO",
                        BranchName = "Terminal San Nicolás",
                        ContactPhone = "81-8150-5050",
                        ContactEmail = "operaciones@regioexpress.com",
                        State = "Nuevo León",
                        City = "San Nicolás",
                        AddressLine = "Av. Manuel L. Barragán 450",
                        IsMainBranch = true,
                        CompanyId = 1,
                    }
                },
                BankAccounts = new List<BeneficiaryDisbursementAccount>
                {
                    new()
                    {
                        BankName = "Banco Santander México",
                        BankCodeSat = "014",
                        ClabeNumber = "014180009876543210",
                        AccountNumber = "9876543210",
                        Currency = "MXN",
                        IsDefault = true,
                        AccountHolderName = "Auto Express Regiomontano S.A. de C.V.",
                        VerificationStatus = "VERIFICADA",
                        AuthorizedByUserId = 1,
                        AuthorizedDateUtc = DateTime.UtcNow.AddDays(-45),
                        CompanyId = 1,
                    }
                },
                Contacts = new List<BeneficiaryContact>
                {
                    new()
                    {
                        FullName = "Lic. Claudia Morales Treviño",
                        JobTitle = "Gerente de Tesorería",
                        Email = "cmorales@regioexpress.com",
                        Phone = "81-8150-5055",
                        Department = "FINANZAS",
                        IsLegalRepresentative = false,
                        ReceivesPaymentNotifications = true,
                        CompanyId = 1,
                    }
                }
            };

            _dbContext.BeneficiaryMasters.AddRange(b1, b2);
            _dbContext.SaveChanges();
        }
    }
}
