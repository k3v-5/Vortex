using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<CommercialClientLegacyDto>> GetCommercialClientLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.BeneficiaryMasters
            .Include(b => b.CommercialTerm)
            .Include(b => b.FiscalProfile)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id && (companyId == 0 || b.CompanyId == companyId) && !b.IsDeleted, cancellationToken);

        if (item == null)
            return Result<CommercialClientLegacyDto>.Failure("Beneficiario no encontrado.");

        return Result<CommercialClientLegacyDto>.Success(new CommercialClientLegacyDto(
            item.Id,
            item.CompanyId,
            item.TaxId,
            item.LegalName,
            item.CommercialName,
            item.PersonType,
            item.Nationality,
            item.IsCustomer,
            item.IsVendor,
            item.IsCreditor,
            item.CommercialTerm?.CreditDays ?? 30,
            item.CommercialTerm?.CreditLimitAmount ?? 0m,
            item.Status,
            string.Empty
        ));
    }

    public async Task<Result<CommercialClientLegacyDto>> SaveCommercialClientLegacyAsync(
        SaveCommercialClientLegacyRequest request,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.LegalName))
            return Result<CommercialClientLegacyDto>.Failure("La razón social es obligatoria.");

        if (string.IsNullOrWhiteSpace(request.TaxId))
            return Result<CommercialClientLegacyDto>.Failure("El RFC es obligatorio.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var targetCompanyId = companyId > 0 ? companyId : 1;

        BeneficiaryMaster entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.BeneficiaryMasters
                .Include(b => b.CommercialTerm)
                .Include(b => b.FiscalProfile)
                .FirstOrDefaultAsync(b => b.Id == request.Id && (targetCompanyId == 0 || b.CompanyId == targetCompanyId) && !b.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<CommercialClientLegacyDto>.Failure("Beneficiario no encontrado.");

            existing.LegalName = request.LegalName.Trim();
            existing.CommercialName = string.IsNullOrWhiteSpace(request.CommercialName) ? request.LegalName.Trim() : request.CommercialName.Trim();
            existing.TaxId = request.TaxId.Trim().ToUpperInvariant();
            existing.Curp = request.Curp?.Trim().ToUpperInvariant();
            existing.ForeignTaxId = request.ForeignTaxId?.Trim();
            existing.PersonType = string.IsNullOrWhiteSpace(request.PersonType) ? "MORAL" : request.PersonType.Trim();
            existing.Nationality = string.IsNullOrWhiteSpace(request.Nationality) ? "MEXICANA" : request.Nationality.Trim();
            existing.IsCustomer = request.IsCustomer;
            existing.IsVendor = request.IsVendor;
            existing.IsCreditor = request.IsCreditor;
            existing.IsTractorAgency = request.IsTractorAgency;
            existing.IsTireAgency = request.IsTireAgency;
            existing.RequiresTollInvoice = request.RequiresTollInvoice;
            existing.IsFuelVendor = request.IsFuelVendor;
            existing.IsLessor = request.IsLessor;
            existing.IsMiscellaneousDebtor = request.IsMiscellaneousDebtor;
            existing.ProviderCode = request.ProviderCode?.Trim();
            existing.Alias = request.Alias?.Trim();
            existing.AuthorizerId = request.AuthorizerId;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;

            if (existing.CommercialTerm != null)
            {
                existing.CommercialTerm.CreditDays = request.CreditDays > 0 ? request.CreditDays : 30;
                existing.CommercialTerm.CreditLimitAmount = request.CreditLimitAmount;
                existing.CommercialTerm.AccountingAccountCustomer = request.AccountingAccountCustomer?.Trim();
                existing.CommercialTerm.AccountingAccountVendor = request.AccountingAccountVendor?.Trim();
                existing.CommercialTerm.AccountingAccountCreditor = request.AccountingAccountCreditor?.Trim();
                existing.CommercialTerm.MileageRate = request.MileageRate;
                existing.CommercialTerm.UpdatedAtUtc = DateTime.UtcNow;
                existing.CommercialTerm.UpdatedBy = performer;
            }

            if (existing.FiscalProfile != null)
            {
                existing.FiscalProfile.Street = request.Street?.Trim() ?? string.Empty;
                existing.FiscalProfile.ExternalNumber = request.ExternalNumber?.Trim() ?? string.Empty;
                existing.FiscalProfile.InternalNumber = request.InternalNumber?.Trim();
                existing.FiscalProfile.Neighborhood = request.Neighborhood?.Trim() ?? string.Empty;
                existing.FiscalProfile.Municipality = request.Municipality?.Trim() ?? string.Empty;
                existing.FiscalProfile.State = request.State?.Trim() ?? string.Empty;
                existing.FiscalProfile.PostalCode = request.PostalCode?.Trim() ?? string.Empty;
                existing.FiscalProfile.UpdatedAtUtc = DateTime.UtcNow;
                existing.FiscalProfile.UpdatedBy = performer;
            }

            entity = existing;
        }
        else
        {
            var code = $"BEN-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
            entity = new BeneficiaryMaster
            {
                CompanyId = targetCompanyId,
                BeneficiaryCode = code,
                LegalName = request.LegalName.Trim(),
                CommercialName = string.IsNullOrWhiteSpace(request.CommercialName) ? request.LegalName.Trim() : request.CommercialName.Trim(),
                TaxId = request.TaxId.Trim().ToUpperInvariant(),
                Curp = request.Curp?.Trim().ToUpperInvariant(),
                ForeignTaxId = request.ForeignTaxId?.Trim(),
                PersonType = string.IsNullOrWhiteSpace(request.PersonType) ? "MORAL" : request.PersonType.Trim(),
                Nationality = string.IsNullOrWhiteSpace(request.Nationality) ? "MEXICANA" : request.Nationality.Trim(),
                IsCustomer = request.IsCustomer,
                IsVendor = request.IsVendor,
                IsCreditor = request.IsCreditor,
                IsTractorAgency = request.IsTractorAgency,
                IsTireAgency = request.IsTireAgency,
                RequiresTollInvoice = request.RequiresTollInvoice,
                IsFuelVendor = request.IsFuelVendor,
                IsLessor = request.IsLessor,
                IsMiscellaneousDebtor = request.IsMiscellaneousDebtor,
                ProviderCode = request.ProviderCode?.Trim(),
                Alias = request.Alias?.Trim(),
                AuthorizerId = request.AuthorizerId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer,
                CommercialTerm = new BeneficiaryCommercialTerm
                {
                    CompanyId = targetCompanyId,
                    CreditDays = request.CreditDays > 0 ? request.CreditDays : 30,
                    CreditLimitAmount = request.CreditLimitAmount,
                    AccountingAccountCustomer = request.AccountingAccountCustomer?.Trim(),
                    AccountingAccountVendor = request.AccountingAccountVendor?.Trim(),
                    AccountingAccountCreditor = request.AccountingAccountCreditor?.Trim(),
                    MileageRate = request.MileageRate,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                },
                FiscalProfile = new BeneficiaryTaxAndFiscalProfile
                {
                    CompanyId = targetCompanyId,
                    Street = request.Street?.Trim() ?? string.Empty,
                    ExternalNumber = request.ExternalNumber?.Trim() ?? string.Empty,
                    InternalNumber = request.InternalNumber?.Trim(),
                    Neighborhood = request.Neighborhood?.Trim() ?? string.Empty,
                    Municipality = request.Municipality?.Trim() ?? string.Empty,
                    State = request.State?.Trim() ?? string.Empty,
                    PostalCode = request.PostalCode?.Trim() ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                }
            };
            _dbContext.BeneficiaryMasters.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<CommercialClientLegacyDto>.Success(new CommercialClientLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.TaxId,
            entity.LegalName,
            entity.CommercialName,
            entity.PersonType,
            entity.Nationality,
            entity.IsCustomer,
            entity.IsVendor,
            entity.IsCreditor,
            entity.CommercialTerm?.CreditDays ?? 30,
            entity.CommercialTerm?.CreditLimitAmount ?? 0m,
            entity.Status,
            "El beneficiario se guardó correctamente"
        ));
    }

    public async Task<Result<string>> DeleteCommercialClientLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var targetCompanyId = companyId > 0 ? companyId : 1;

        var existing = await _dbContext.BeneficiaryMasters
            .Include(b => b.CommercialTerm)
            .Include(b => b.FiscalProfile)
            .FirstOrDefaultAsync(b => b.Id == id && (targetCompanyId == 0 || b.CompanyId == targetCompanyId) && !b.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Beneficiario no encontrado.");

        var hasInvoices = await _dbContext.AdvancedBillingMasterInvoices
            .AnyAsync(x => (x.ReceiverRfc == existing.TaxId || x.IssuerRfc == existing.TaxId) && !x.IsDeleted, cancellationToken);

        var hasVendorPayables = await _dbContext.VendorPayableInvoices
            .AnyAsync(x => x.BeneficiaryId == id && !x.IsDeleted, cancellationToken);

        var hasAgreements = await _dbContext.CommercialFreightAgreements
            .AnyAsync(x => x.CustomerId == id && !x.IsDeleted, cancellationToken);

        if (hasInvoices || hasVendorPayables || hasAgreements)
            return Result<string>.Failure("El beneficiario tiene registros por los cuales no se puede eliminar", "-1");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        if (existing.CommercialTerm != null)
        {
            existing.CommercialTerm.IsDeleted = true;
            existing.CommercialTerm.DeletedAtUtc = DateTime.UtcNow;
            existing.CommercialTerm.DeletedBy = performer;
        }

        if (existing.FiscalProfile != null)
        {
            existing.FiscalProfile.IsDeleted = true;
            existing.FiscalProfile.DeletedAtUtc = DateTime.UtcNow;
            existing.FiscalProfile.DeletedBy = performer;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El beneficiario ha sido eliminado");
    }
}
