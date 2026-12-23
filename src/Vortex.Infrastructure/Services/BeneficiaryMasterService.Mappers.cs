using System.Linq;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    private static BeneficiaryMasterDto MapToDto(BeneficiaryMaster b)
    {
        return new BeneficiaryMasterDto
        {
            Id = b.Id,
            BeneficiaryCode = b.BeneficiaryCode,
            LegalName = b.LegalName,
            CommercialName = b.CommercialName,
            TaxId = b.TaxId,
            Curp = b.Curp,
            ForeignTaxId = b.ForeignTaxId,
            PersonType = b.PersonType,
            Nationality = b.Nationality,
            IsVendor = b.IsVendor,
            IsCustomer = b.IsCustomer,
            IsCreditor = b.IsCreditor,
            IsCarrierPartner = b.IsCarrierPartner,
            TimbrarCcpIngreso = b.TimbrarCcpIngreso,
            TimbrarCcpTraslado = b.TimbrarCcpTraslado,
            TimbrarImportePedido = b.TimbrarImportePedido,
            TimbrarImporteDistinto = b.TimbrarImporteDistinto,
            ImporteDistinto = b.ImporteDistinto,
            PortalAccessEnabled = b.PortalAccessEnabled,
            PortalUser = b.PortalUser,
            AdditionalEmail = b.AdditionalEmail,
            VendorDescription = b.VendorDescription,
            AssignedOwnerPermitId = b.AssignedOwnerPermitId,
            Status = b.Status,
            StatusReason = b.StatusReason,
            CompanyId = b.CompanyId,
            FiscalProfile = b.FiscalProfile == null ? null : new BeneficiaryTaxAndFiscalProfileDto
            {
                Id = b.FiscalProfile.Id,
                BeneficiaryId = b.FiscalProfile.BeneficiaryId,
                FiscalRegimeSat = b.FiscalProfile.FiscalRegimeSat,
                CfdiUsageDefault = b.FiscalProfile.CfdiUsageDefault,
                PostalCode = b.FiscalProfile.PostalCode,
                State = b.FiscalProfile.State,
                Municipality = b.FiscalProfile.Municipality,
                Neighborhood = b.FiscalProfile.Neighborhood,
                Street = b.FiscalProfile.Street,
                ExternalNumber = b.FiscalProfile.ExternalNumber,
                InternalNumber = b.FiscalProfile.InternalNumber,
                TaxValidationStatus = b.FiscalProfile.TaxValidationStatus,
                LastSatValidationDateUtc = b.FiscalProfile.LastSatValidationDateUtc,
                ConstanciaSatUuid = b.FiscalProfile.ConstanciaSatUuid,
                HasPositiveOpinion32D = b.FiscalProfile.HasPositiveOpinion32D,
                Opinion32DExpirationUtc = b.FiscalProfile.Opinion32DExpirationUtc,
            },
            CommercialTerm = b.CommercialTerm == null ? null : new BeneficiaryCommercialTermDto
            {
                Id = b.CommercialTerm.Id,
                BeneficiaryId = b.CommercialTerm.BeneficiaryId,
                CreditDays = b.CommercialTerm.CreditDays,
                CreditLimitAmount = b.CommercialTerm.CreditLimitAmount,
                PaymentMethodDefault = b.CommercialTerm.PaymentMethodDefault,
                CurrencyDefault = b.CommercialTerm.CurrencyDefault,
                OperationType = b.CommercialTerm.OperationType,
                SupplierCategory = b.CommercialTerm.SupplierCategory,
                DiscountRatePercent = b.CommercialTerm.DiscountRatePercent,
                RequiresPurchaseOrder = b.CommercialTerm.RequiresPurchaseOrder,
                AccountingAccountVendor = b.CommercialTerm.AccountingAccountVendor,
                AccountingAccountCustomer = b.CommercialTerm.AccountingAccountCustomer,
            },
            Branches = b.Branches.Select(br => new BeneficiaryBranchDto
            {
                Id = br.Id,
                BeneficiaryId = br.BeneficiaryId,
                BranchCode = br.BranchCode,
                BranchName = br.BranchName,
                ContactPhone = br.ContactPhone,
                ContactEmail = br.ContactEmail,
                State = br.State,
                City = br.City,
                AddressLine = br.AddressLine,
                IsMainBranch = br.IsMainBranch,
            }).ToList(),
            BankAccounts = b.BankAccounts.Select(MapToAccountDto).ToList(),
            Contacts = b.Contacts.Select(c => new BeneficiaryContactDto
            {
                Id = c.Id,
                BeneficiaryId = c.BeneficiaryId,
                FullName = c.FullName,
                JobTitle = c.JobTitle,
                Email = c.Email,
                Phone = c.Phone,
                MobilePhone = c.MobilePhone,
                Department = c.Department,
                IsLegalRepresentative = c.IsLegalRepresentative,
                ReceivesPaymentNotifications = c.ReceivesPaymentNotifications,
            }).ToList(),
            Documents = b.Documents.Select(d => new BeneficiaryDocumentAttachmentDto
            {
                Id = d.Id,
                BeneficiaryId = d.BeneficiaryId,
                DocumentType = d.DocumentType,
                DocumentFolio = d.DocumentFolio,
                FileName = d.FileName,
                FilePath = d.FilePath,
                FileHashSha256 = d.FileHashSha256,
                ValidUntilUtc = d.ValidUntilUtc,
                VerificationStatus = d.VerificationStatus,
                Remarks = d.Remarks,
            }).ToList(),
            Distributors = b.Distributors.Select(dist => new BeneficiaryDistributorRelationDto
            {
                Id = dist.Id,
                BeneficiaryId = dist.BeneficiaryId,
                DistributorCode = dist.DistributorCode,
                CommercialZone = dist.CommercialZone,
                CommissionRatePercent = dist.CommissionRatePercent,
                ExclusiveDealerAgreement = dist.ExclusiveDealerAgreement,
                ActiveSinceUtc = dist.ActiveSinceUtc,
            }).ToList(),
            ExpenseConcepts = b.ExpenseConcepts.Select(ec => new BeneficiaryExpenseConceptMappingDto
            {
                Id = ec.Id,
                BeneficiaryId = ec.BeneficiaryId,
                ExpenseConceptCode = ec.ExpenseConceptCode,
                ExpenseConceptName = ec.ExpenseConceptName,
                SatWithholdingRatePercent = ec.SatWithholdingRatePercent,
                AccountingAccountCode = ec.AccountingAccountCode,
                RequiresTaxVoucherUuid = ec.RequiresTaxVoucherUuid,
            }).ToList(),
            UserPermissions = b.UserPermissions.Select(up => new BeneficiaryUserAccountPermissionDto
            {
                Id = up.Id,
                BeneficiaryId = up.BeneficiaryId,
                UserId = up.UserId,
                UserName = up.UserName,
                CanViewClabe = up.CanViewClabe,
                CanDispersePayment = up.CanDispersePayment,
                CanEditBankData = up.CanEditBankData,
                AuthorizedAtUtc = up.AuthorizedAtUtc,
            }).ToList(),
            RouteRates = b.RouteRates.Select(MapToRouteRateDto).ToList(),
        };
    }

    private static BeneficiaryRouteRateDto MapToRouteRateDto(BeneficiaryRouteRate r)
    {
        return new BeneficiaryRouteRateDto
        {
            Id = r.Id,
            BeneficiaryId = r.BeneficiaryId,
            OriginLocalityId = r.OriginLocalityId,
            OriginLocalityName = r.OriginLocalityName,
            DestinationLocalityId = r.DestinationLocalityId,
            DestinationLocalityName = r.DestinationLocalityName,
            RateAmount = r.RateAmount,
            Currency = r.Currency,
            ExchangeRate = r.ExchangeRate,
            IsActive = r.IsActive,
        };
    }

    private static BeneficiaryBankAccountDto MapToAccountDto(BeneficiaryDisbursementAccount a)
    {
        return new BeneficiaryBankAccountDto
        {
            Id = a.Id,
            BeneficiaryId = a.BeneficiaryId,
            BranchId = a.BranchId,
            BranchName = a.Branch?.BranchName,
            BankName = a.BankName,
            BankCodeSat = a.BankCodeSat,
            ClabeNumber = a.ClabeNumber,
            AccountNumber = a.AccountNumber,
            CardNumber = a.CardNumber,
            Currency = a.Currency,
            IsDefault = a.IsDefault,
            AccountHolderName = a.AccountHolderName,
            VerificationStatus = a.VerificationStatus,
            RejectionReason = a.RejectionReason,
            AuthorizedByUserId = a.AuthorizedByUserId,
            AuthorizedDateUtc = a.AuthorizedDateUtc,
        };
    }
}
