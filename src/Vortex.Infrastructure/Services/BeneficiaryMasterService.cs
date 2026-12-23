using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.BeneficiaryMaster.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService : IBeneficiaryMasterService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public BeneficiaryMasterService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        EnsureSeedData();
    }

    public async Task<Result<PagedResult<BeneficiaryMasterDto>>> GetBeneficiariesAsync(
        int companyId,
        string? searchTerm = null,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BeneficiaryMasters
            .Include(b => b.FiscalProfile)
            .Include(b => b.CommercialTerm)
            .Include(b => b.BankAccounts)
            .Include(b => b.Branches)
            .Include(b => b.Contacts)
            .Where(b => companyId == 0 || b.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(b =>
                b.BeneficiaryCode.ToLower().Contains(term) ||
                b.LegalName.ToLower().Contains(term) ||
                b.CommercialName.ToLower().Contains(term) ||
                b.TaxId.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(b => b.Status == status);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(b => b.LegalName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(MapToDto).ToList();
        return Result<PagedResult<BeneficiaryMasterDto>>.Success(new PagedResult<BeneficiaryMasterDto>(dtos, totalCount, pageNumber, pageSize));
    }

    public async Task<Result<BeneficiaryMasterDto>> GetBeneficiaryByIdAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.BeneficiaryMasters
            .Include(b => b.FiscalProfile)
            .Include(b => b.CommercialTerm)
            .Include(b => b.Branches)
            .Include(b => b.BankAccounts)
            .Include(b => b.Contacts)
            .Include(b => b.Documents)
            .Include(b => b.Distributors)
            .Include(b => b.ExpenseConcepts)
            .Include(b => b.UserPermissions)
            .FirstOrDefaultAsync(b => b.Id == id && (companyId == 0 || b.CompanyId == companyId), cancellationToken);

        if (item == null)
            return Result<BeneficiaryMasterDto>.Failure($"No se encontró el beneficiario con ID {id}.");

        return Result<BeneficiaryMasterDto>.Success(MapToDto(item));
    }

    public async Task<Result<BeneficiaryMasterDto>> GetBeneficiaryByTaxIdAsync(string taxId, int companyId, CancellationToken cancellationToken = default)
    {
        var cleanTaxId = taxId.Trim().ToUpperInvariant();
        var item = await _dbContext.BeneficiaryMasters
            .Include(b => b.FiscalProfile)
            .Include(b => b.CommercialTerm)
            .Include(b => b.BankAccounts)
            .FirstOrDefaultAsync(b => b.TaxId == cleanTaxId && (companyId == 0 || b.CompanyId == companyId), cancellationToken);

        if (item == null)
            return Result<BeneficiaryMasterDto>.Failure($"No se encontró ningún beneficiario registrado con el RFC/Tax ID '{taxId}'.");

        return Result<BeneficiaryMasterDto>.Success(MapToDto(item));
    }

    public async Task<Result<BeneficiaryMasterDto>> CreateBeneficiaryAsync(CreateBeneficiaryMasterRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IBeneficiaryMasterPolicy>(request.CompanyId);

        var tempBeneficiary = new BeneficiaryMaster
        {
            TaxId = request.TaxId,
            Nationality = request.Nationality,
            PersonType = request.PersonType,
        };

        var tempProfile = new BeneficiaryTaxAndFiscalProfile
        {
            FiscalRegimeSat = request.FiscalRegimeSat,
            PostalCode = request.PostalCode,
            HasPositiveOpinion32D = true,
        };

        var taxValidation = policy.ValidateBeneficiaryTaxData(tempBeneficiary, tempProfile);
        if (!taxValidation.IsSuccess)
            return Result<BeneficiaryMasterDto>.Failure(taxValidation.Error);

        var existingTaxId = await _dbContext.BeneficiaryMasters
            .AnyAsync(b => b.TaxId == request.TaxId.Trim().ToUpperInvariant() && b.CompanyId == request.CompanyId, cancellationToken);
        if (existingTaxId)
            return Result<BeneficiaryMasterDto>.Failure($"Ya existe un beneficiario registrado con el RFC '{request.TaxId}'.");

        var nextCount = await _dbContext.BeneficiaryMasters.CountAsync(cancellationToken) + 1;
        var code = string.IsNullOrWhiteSpace(request.BeneficiaryCode) ? $"BEN-{nextCount:D4}" : request.BeneficiaryCode;

        var entity = new BeneficiaryMaster
        {
            BeneficiaryCode = code,
            LegalName = request.LegalName,
            CommercialName = string.IsNullOrWhiteSpace(request.CommercialName) ? request.LegalName : request.CommercialName,
            TaxId = request.TaxId.Trim().ToUpperInvariant(),
            Curp = request.Curp?.Trim().ToUpperInvariant(),
            ForeignTaxId = request.ForeignTaxId,
            PersonType = request.PersonType,
            Nationality = request.Nationality,
            IsVendor = request.IsVendor,
            IsCustomer = request.IsCustomer,
            IsCreditor = request.IsCreditor,
            IsCarrierPartner = request.IsCarrierPartner,
            TimbrarCcpIngreso = request.TimbrarCcpIngreso,
            TimbrarCcpTraslado = request.TimbrarCcpTraslado,
            TimbrarImportePedido = request.TimbrarImportePedido,
            TimbrarImporteDistinto = request.TimbrarImporteDistinto,
            ImporteDistinto = request.ImporteDistinto,
            PortalAccessEnabled = request.PortalAccessEnabled,
            PortalUser = request.PortalUser,
            PortalPassword = request.PortalPassword,
            AdditionalEmail = request.AdditionalEmail,
            VendorDescription = request.VendorDescription,
            AssignedOwnerPermitId = request.AssignedOwnerPermitId,
            Status = "ACTIVO",
            CompanyId = request.CompanyId,
            FiscalProfile = new BeneficiaryTaxAndFiscalProfile
            {
                FiscalRegimeSat = request.FiscalRegimeSat,
                CfdiUsageDefault = request.CfdiUsageDefault,
                PostalCode = request.PostalCode,
                State = request.State,
                Municipality = request.Municipality,
                Neighborhood = request.Neighborhood,
                Street = request.Street,
                ExternalNumber = request.ExternalNumber,
                InternalNumber = request.InternalNumber,
                TaxValidationStatus = "VALIDADO",
                LastSatValidationDateUtc = DateTime.UtcNow,
                HasPositiveOpinion32D = true,
                CompanyId = request.CompanyId,
            },
            CommercialTerm = new BeneficiaryCommercialTerm
            {
                CreditDays = request.CreditDays > 0 ? request.CreditDays : policy.GetDefaultCreditDays(),
                CreditLimitAmount = request.CreditLimitAmount > 0 ? request.CreditLimitAmount : policy.GetDefaultCreditLimit(),
                SupplierCategory = request.SupplierCategory,
                CompanyId = request.CompanyId,
            }
        };

        if (!string.IsNullOrWhiteSpace(request.InitialClabeNumber) && !string.IsNullOrWhiteSpace(request.InitialBankName))
        {
            var clabeVal = policy.ValidateBankAccountClabe(request.InitialClabeNumber, request.InitialBankCodeSat ?? "012");
            if (!clabeVal.IsSuccess)
                return Result<BeneficiaryMasterDto>.Failure(clabeVal.Error);

            entity.BankAccounts.Add(new BeneficiaryDisbursementAccount
            {
                BankName = request.InitialBankName,
                BankCodeSat = request.InitialBankCodeSat ?? "012",
                ClabeNumber = request.InitialClabeNumber.Trim(),
                IsDefault = true,
                AccountHolderName = request.LegalName,
                VerificationStatus = "VERIFICADA",
                AuthorizedByUserId = 1,
                AuthorizedDateUtc = DateTime.UtcNow,
                CompanyId = request.CompanyId,
            });
        }

        _dbContext.BeneficiaryMasters.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<BeneficiaryMasterDto>.Success(MapToDto(entity));
    }

    public async Task<Result<BeneficiaryMasterDto>> UpdateBeneficiaryAsync(UpdateBeneficiaryMasterRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.BeneficiaryMasters
            .Include(b => b.FiscalProfile)
            .Include(b => b.CommercialTerm)
            .FirstOrDefaultAsync(b => b.Id == request.Id && (request.CompanyId == 0 || b.CompanyId == request.CompanyId), cancellationToken);

        if (entity == null)
            return Result<BeneficiaryMasterDto>.Failure($"No se encontró el beneficiario con ID {request.Id}.");

        entity.LegalName = request.LegalName;
        entity.CommercialName = request.CommercialName;
        entity.Status = request.Status;
        entity.StatusReason = request.StatusReason;

        if (entity.CommercialTerm != null)
        {
            entity.CommercialTerm.CreditDays = request.CreditDays;
            entity.CommercialTerm.CreditLimitAmount = request.CreditLimitAmount;
            entity.CommercialTerm.SupplierCategory = request.SupplierCategory;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<BeneficiaryMasterDto>.Success(MapToDto(entity));
    }

    public async Task<Result<bool>> DeleteBeneficiaryAsync(int id, int companyId, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.BeneficiaryMasters
            .FirstOrDefaultAsync(b => b.Id == id && (companyId == 0 || b.CompanyId == companyId), cancellationToken);

        if (entity == null)
            return Result<bool>.Failure($"No se encontró el beneficiario con ID {id}.");

        // Regla legacy stp_Beneficiarios_Delet_3: Código 99 - ligado a una factura
        var hasInvoices = await _dbContext.FreightInvoices.AnyAsync(i => (i.CustomerId == id || i.CustomerRfc == entity.TaxId) && !i.IsDeleted, cancellationToken)
            || await _dbContext.VendorPayableInvoices.AnyAsync(i => i.VendorRfc == entity.TaxId && !i.IsDeleted, cancellationToken);
        if (hasInvoices)
            return Result<bool>.Failure("No puede eliminar este Beneficiario porque se encuentra ligado a una factura");

        // Regla legacy stp_Beneficiarios_Delet_3: Código 88 - ligado a un pedido
        var hasOrders = await _dbContext.CustomerShippingOrders.AnyAsync(o => o.CustomerId == id, cancellationToken);
        if (hasOrders)
            return Result<bool>.Failure("No puede eliminar este Beneficiario porque se encuentra ligado a un pedido");

        // Regla legacy stp_Beneficiarios_Delet_3: Código 77 - ligado a un convenio de venta
        var hasAgreements = await _dbContext.CommercialSalesAgreements.AnyAsync(a => a.CrmCompanyAccountId == id && !a.IsDeleted, cancellationToken);
        if (hasAgreements)
            return Result<bool>.Failure("No puede eliminar este Beneficiario porque se encuentra ligado a un convenio de venta");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = "USER";
        entity.Status = "INACTIVO";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
