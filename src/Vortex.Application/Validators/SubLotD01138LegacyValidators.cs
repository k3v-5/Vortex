using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveSatAccountCatalogLegacyRequestValidator : AbstractValidator<SaveSatAccountCatalogLegacyRequest>
{
    public SaveSatAccountCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.GroupingCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.AccountName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AccountLevel).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConciliateExistingJournalVoucherLegacyRequestValidator : AbstractValidator<ConciliateExistingJournalVoucherLegacyRequest>
{
    public ConciliateExistingJournalVoucherLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.HeaderVoucherId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ConciliateExistingVoucherDetailLegacyRequestValidator : AbstractValidator<ConciliateExistingVoucherDetailLegacyRequest>
{
    public ConciliateExistingVoucherDetailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
        RuleFor(x => x.HeaderVoucherId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AttachCfdiToExistingVoucherDetailLegacyRequestValidator : AbstractValidator<AttachCfdiToExistingVoucherDetailLegacyRequest>
{
    public AttachCfdiToExistingVoucherDetailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(80);
        RuleFor(x => x.IssuerRfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DocumentTotalAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class RemoveCfdiFromExistingVoucherDetailLegacyRequestValidator : AbstractValidator<RemoveCfdiFromExistingVoucherDetailLegacyRequest>
{
    public RemoveCfdiFromExistingVoucherDetailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SavePayrollCostCenterDeductionAccountLegacyRequestValidator : AbstractValidator<SavePayrollCostCenterDeductionAccountLegacyRequest>
{
    public SavePayrollCostCenterDeductionAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollTypeId).GreaterThan(0);
        RuleFor(x => x.PayrollCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SavePayrollCostCenterEmployerObligationAccountLegacyRequestValidator : AbstractValidator<SavePayrollCostCenterEmployerObligationAccountLegacyRequest>
{
    public SavePayrollCostCenterEmployerObligationAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollTypeId).GreaterThan(0);
        RuleFor(x => x.PayrollCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SavePayrollCostCenterPerceptionAccountLegacyRequestValidator : AbstractValidator<SavePayrollCostCenterPerceptionAccountLegacyRequest>
{
    public SavePayrollCostCenterPerceptionAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollTypeId).GreaterThan(0);
        RuleFor(x => x.PayrollCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SavePayrollCostCenterProvisionAccountLegacyRequestValidator : AbstractValidator<SavePayrollCostCenterProvisionAccountLegacyRequest>
{
    public SavePayrollCostCenterProvisionAccountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollTypeId).GreaterThan(0);
        RuleFor(x => x.PayrollCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
