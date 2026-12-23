using System;
using System.Text;
using FluentValidation;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Application.Features.FinancialStatements.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FinancialStatementService : IFinancialStatementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateFinancialStatementConfigurationCommand> _createConfigValidator;
    private readonly IValidator<UpdateCompanyAccountingParameterCommand> _updateParamValidator;
    private readonly IValidator<CloseAccountingPeriodCommand> _closePeriodValidator;
    private readonly IValidator<GenerateFinancialStatementReportQuery> _generateReportValidator;
    private readonly IValidator<TransferPolicyDetailMovementCommand> _transferMovementValidator;

    public FinancialStatementService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateFinancialStatementConfigurationCommand> createConfigValidator,
        IValidator<UpdateCompanyAccountingParameterCommand> updateParamValidator,
        IValidator<CloseAccountingPeriodCommand> closePeriodValidator,
        IValidator<GenerateFinancialStatementReportQuery> generateReportValidator,
        IValidator<TransferPolicyDetailMovementCommand> transferMovementValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _createConfigValidator = createConfigValidator;
        _updateParamValidator = updateParamValidator;
        _closePeriodValidator = closePeriodValidator;
        _generateReportValidator = generateReportValidator;
        _transferMovementValidator = transferMovementValidator;
    }

    private static string ComputeSha256(string raw)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
