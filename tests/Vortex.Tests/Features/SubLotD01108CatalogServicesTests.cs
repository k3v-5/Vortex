using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01108CatalogServicesTests
{
    private const int TenantCompanyId = 1;
    private const int OtherCompanyId = 2;

    private static (VortexDbContext db, ITenantContext tenant) CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TenantCompanyId);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return (new VortexDbContext(options, tenantMock.Object), tenantMock.Object);
    }

    [Fact]
    public async Task TaxContributorOperationTypes_ShouldEnforceKeyUniquenessAndSystemReadOnlyGuard()
    {
        var (db, tenant) = CreateDb("D01108_TaxOp");
        await using var _ = db;
        var svc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenant, NullLogger<CorporateGovernanceService>.Instance);

        var regimes = await svc.ListTaxRegimeServicesLegacyAsync(TenantCompanyId);
        regimes.IsSuccess.Should().BeTrue();
        regimes.Value.Should().Contain(r => r.Clave == "601");

        var created = await svc.SaveTaxContributorOperationTypeLegacyAsync(
            TenantCompanyId,
            new SaveTaxContributorOperationTypeLegacyRequest(0, TenantCompanyId, 1, " 626 ", "Resico Transportista"),
            "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value.Clave.Should().Be("626");

        var duplicate = await svc.SaveTaxContributorOperationTypeLegacyAsync(
            TenantCompanyId,
            new SaveTaxContributorOperationTypeLegacyRequest(0, TenantCompanyId, 1, "626", "Duplicado"),
            "ADMIN");
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("CONFLICT");

        var systemRecord = new TaxContributorOperationTypeCatalogRecord
        {
            CompanyId = TenantCompanyId,
            RegimeTypeId = 1,
            Code = "SYS601",
            Description = "Sistema Base",
            IsSystemRecord = true,
            Status = "ACTIVO"
        };
        db.TaxContributorOperationTypeCatalogRecords.Add(systemRecord);
        await db.SaveChangesAsync();

        var editSystem = await svc.SaveTaxContributorOperationTypeLegacyAsync(
            TenantCompanyId,
            new SaveTaxContributorOperationTypeLegacyRequest(systemRecord.Id, TenantCompanyId, 1, "SYS601", "Cambio"),
            "ADMIN");
        editSystem.IsSuccess.Should().BeFalse();
        editSystem.ErrorCode.Should().Be("CONFLICT");

        var deleteSystem = await svc.DeleteTaxContributorOperationTypeLegacyAsync(TenantCompanyId, systemRecord.Id, "ADMIN");
        deleteSystem.IsSuccess.Should().BeFalse();
        deleteSystem.ErrorCode.Should().Be("CONFLICT");

        var crossTenant = await svc.GetTaxContributorOperationTypeLegacyByIdAsync(OtherCompanyId, created.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await svc.DeleteTaxContributorOperationTypeLegacyAsync(TenantCompanyId, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task LoanAgreementTypes_ShouldValidateConditionalFlagsManageProfileAndBlockDeleteInUse()
    {
        var (db, _) = CreateDb("D01108_LoanType");
        await using var _ = db;
        db.AccountingAccountCatalogTypeItems.Add(new AccountingAccountCatalogTypeItem
        {
            CompanyId = TenantCompanyId,
            CatalogGroup = "TRABAJADOR",
            Code = "C-EMP",
            Name = "Cuenta Deudor Empleado",
            Status = "ACTIVO"
        });
        db.Employees.Add(new Employee(
            id: 0,
            employeeNumber: "EMP-900",
            fullName: "Laura Mendez",
            rfc: "MELA800101AAA",
            curp: "MELA800101MDFNN01",
            jobTitle: "GERENTE RH",
            licenseNumber: null,
            companyId: TenantCompanyId));
        await db.SaveChangesAsync();

        var authorizerId = await db.Employees.Select(e => e.Id).FirstAsync();
        var accountTypeId = await db.AccountingAccountCatalogTypeItems.Select(a => a.Id).FirstAsync();

        var svc = new SavingsAndLoansService(
            db, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        (await svc.ListLoanAccountTypeOptionsLegacyAsync(TenantCompanyId)).Value.Should().ContainSingle(x => x.Code == "C-EMP");
        (await svc.ListLoanAuthorizersLegacyAsync(TenantCompanyId)).Value.Should().ContainSingle(x => x.Id == authorizerId);

        var missingType = await svc.SaveLoanAgreementTypeLegacyAsync(
            TenantCompanyId,
            new SaveLoanAgreementTypeLegacyRequest(0, TenantCompanyId, "Anticipo", null, null, null, false, authorizerId, null, false, false, false, null, true, 0),
            "ADMIN");
        missingType.IsSuccess.Should().BeFalse();

        var missingAccount = await svc.SaveLoanAgreementTypeLegacyAsync(
            TenantCompanyId,
            new SaveLoanAgreementTypeLegacyRequest(0, TenantCompanyId, "Anticipo", null, null, "0", false, authorizerId, null, true),
            "ADMIN");
        missingAccount.IsSuccess.Should().BeFalse();

        var missingCfdi = await svc.SaveLoanAgreementTypeLegacyAsync(
            TenantCompanyId,
            new SaveLoanAgreementTypeLegacyRequest(0, TenantCompanyId, "Anticipo", null, null, "1150-01", false, authorizerId, null, true, false, true, ""),
            "ADMIN");
        missingCfdi.IsSuccess.Should().BeFalse();

        var saved = await svc.SaveLoanAgreementTypeLegacyAsync(
            TenantCompanyId,
            new SaveLoanAgreementTypeLegacyRequest(
                0, TenantCompanyId, "Fondo Especial", "FESP", "Convenio caja", "1150-01",
                true, authorizerId, null, true, true, true, "D04", true, accountTypeId, true),
            "ADMIN");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.PersonaAutoriza.Should().Be("Laura Mendez");
        saved.Value.ClaveReporteCfdi.Should().Be("D04");

        var dup = await svc.SaveLoanAgreementTypeLegacyAsync(
            TenantCompanyId,
            new SaveLoanAgreementTypeLegacyRequest(0, TenantCompanyId, "Fondo Especial", "FESP2", null, null, false, authorizerId),
            "ADMIN");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("CONFLICT");

        db.OperatorLoanAgreements.Add(new OperatorLoanAgreement
        {
            CompanyId = TenantCompanyId,
            ConceptTypeId = saved.Value.Id,
            ConceptTypeName = saved.Value.Concept,
            OperatorId = 1,
            OperatorName = "Operador Prueba",
            TotalAmount = 1000m,
            Status = "ACTIVO"
        });
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteLoanAgreementTypeLegacyAsync(TenantCompanyId, saved.Value.Id, "ADMIN");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task SupplierTypesAndSatRelationTypes_ShouldEnforceUniquenessDatesAndDeleteGuards()
    {
        var (db, _) = CreateDb("D01108_SupRel");
        await using var _ = db;

        var benSvc = new BeneficiaryMasterService(db, Mock.Of<ITenantPolicyProvider>());
        var sup = await benSvc.SaveSupplierTypeLegacyAsync(
            TenantCompanyId,
            new SaveSupplierTypeCatalogLegacyRequest(0, TenantCompanyId, "Talleres Externos", "Mantenimiento"),
            "ADMIN");
        sup.IsSuccess.Should().BeTrue();
        (await benSvc.SaveSupplierTypeLegacyAsync(
            TenantCompanyId,
            new SaveSupplierTypeCatalogLegacyRequest(0, TenantCompanyId, "Talleres Externos"),
            "ADMIN")).ErrorCode.Should().Be("CONFLICT");

        db.BeneficiaryMasters.Add(new BeneficiaryMaster
        {
            CompanyId = TenantCompanyId,
            BeneficiaryCode = "BEN-901",
            LegalName = "Taller Norte SA",
            CommercialName = "Taller Norte",
            TaxId = "TNO010101AAA",
            VendorDescription = "Talleres Externos"
        });
        await db.SaveChangesAsync();

        (await benSvc.DeleteSupplierTypeLegacyAsync(TenantCompanyId, sup.Value.Id, "ADMIN")).ErrorCode.Should().Be("CONFLICT");

        var billSvc = new BillingAndSatPaymentService(
            db, Mock.Of<ITenantPolicyProvider>(), NullLogger<BillingAndSatPaymentService>.Instance);

        var badDates = await billSvc.SaveSatRelationTypeLegacyAsync(
            TenantCompanyId,
            new SaveSatRelationTypeLegacyRequest(0, TenantCompanyId, "07", "CFDI por aplicacion", new DateTime(2026, 5, 1), new DateTime(2026, 4, 1)),
            "ADMIN");
        badDates.IsSuccess.Should().BeFalse();

        var rel = await billSvc.SaveSatRelationTypeLegacyAsync(
            TenantCompanyId,
            new SaveSatRelationTypeLegacyRequest(0, TenantCompanyId, "07", "CFDI por aplicacion de anticipo", new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)),
            "ADMIN");
        rel.IsSuccess.Should().BeTrue();
        (await billSvc.ListSatRelationTypesLegacyAsync(TenantCompanyId, "07", "anticipo")).Value.Should().ContainSingle();

        db.CommercialCreditDebitNotes.Add(new CommercialCreditDebitNote
        {
            CompanyId = TenantCompanyId,
            CfdiRelationType = "07",
            Folio = "NC-07"
        });
        await db.SaveChangesAsync();

        (await billSvc.DeleteSatRelationTypeLegacyAsync(TenantCompanyId, rel.Value.Id, "ADMIN")).ErrorCode.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task DocumentAttachmentTypesAndPettyCashMovementTypes_ShouldManageRulesAndGuards()
    {
        var (db, tenant) = CreateDb("D01108_AdjMov");
        await using var _ = db;

        db.AttachmentTypeGroupCatalogItems.Add(new AttachmentTypeGroupCatalogItem
        {
            CompanyId = TenantCompanyId,
            Name = "OPERADOR",
            Status = "ACTIVO",
            SortOrder = 1
        });
        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule
        {
            CompanyId = TenantCompanyId,
            WorkflowArea = "DOCUMENTOS",
            ValidationRuleCode = "VIGENCIA_MAX_DIAS",
            ValidationRuleName = "Validar Vigencia Documento",
            ValidationBehavior = "BLOQUEANTE",
            ConditionExpression = "15"
        });
        await db.SaveChangesAsync();

        var groupId = await db.AttachmentTypeGroupCatalogItems.Select(g => g.Id).FirstAsync();
        var ruleId = await db.WorkflowActiveValidationRules.Select(r => r.Id).FirstAsync();

        var govSvc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenant, NullLogger<CorporateGovernanceService>.Instance);

        var badGroup = await govSvc.SaveDocumentAttachmentTypeLegacyAsync(
            TenantCompanyId, new SaveDocumentAttachmentTypeLegacyRequest(0, TenantCompanyId, "Licencia Federal", 1, 9999), "ADMIN");
        badGroup.ErrorCode.Should().Be("NOT_FOUND");

        var att = await govSvc.SaveDocumentAttachmentTypeLegacyAsync(
            TenantCompanyId,
            new SaveDocumentAttachmentTypeLegacyRequest(0, TenantCompanyId, "Licencia Federal", 1, groupId, 30, 2, true, true, "Obligatoria"),
            "ADMIN");
        att.IsSuccess.Should().BeTrue();
        att.Value.GroupName.Should().Be("OPERADOR");

        var toggle = await govSvc.SaveDocumentAttachmentRuleStatusLegacyAsync(
            TenantCompanyId, new SaveDocumentAttachmentRuleStatusLegacyRequest(TenantCompanyId, att.Value.Id, ruleId, "VALIDATION", true), "ADMIN");
        toggle.IsSuccess.Should().BeTrue();
        toggle.Value.Habilitado.Should().BeTrue();

        var badInt = await govSvc.UpdateDocumentAttachmentRuleParameterLegacyAsync(
            TenantCompanyId, new UpdateDocumentAttachmentRuleParameterLegacyRequest(TenantCompanyId, att.Value.Id, ruleId, "VALIDATION", "ABC", "INT"), "ADMIN");
        badInt.IsSuccess.Should().BeFalse();

        var goodInt = await govSvc.UpdateDocumentAttachmentRuleParameterLegacyAsync(
            TenantCompanyId, new UpdateDocumentAttachmentRuleParameterLegacyRequest(TenantCompanyId, att.Value.Id, ruleId, "VALIDATION", "45", "INT"), "ADMIN");
        goodInt.IsSuccess.Should().BeTrue();
        goodInt.Value.ValorParametroEmpresa.Should().Be("45");

        var cashSvc = new PettyCashService(db, Mock.Of<ITenantPolicyProvider>());
        (await cashSvc.SavePettyCashMovementTypeLegacyAsync(
            TenantCompanyId, new SavePettyCashMovementTypeLegacyRequest(0, TenantCompanyId, "Cruce", 10m, "EUROS"), "ADMIN")).IsSuccess.Should().BeFalse();

        var mov = await cashSvc.SavePettyCashMovementTypeLegacyAsync(
            TenantCompanyId,
            new SavePettyCashMovementTypeLegacyRequest(0, TenantCompanyId, "Cruce Aduana", 250.50m, "DOLARES", false, true, true),
            "ADMIN");
        mov.IsSuccess.Should().BeTrue();
        mov.Value.ImportePorDefault.Should().Be(250.50m);
        mov.Value.MonedaPorDefault.Should().Be("DOLARES");

        db.ForeignTrailerInterchangeMovementRecords.Add(new ForeignTrailerInterchangeMovementRecord
        {
            CompanyId = TenantCompanyId,
            IdUnidad = 1,
            TipoMovimientoCaja = mov.Value.Id,
            ImporteMovimiento = 250.50m
        });
        await db.SaveChangesAsync();

        (await cashSvc.DeletePettyCashMovementTypeLegacyAsync(TenantCompanyId, mov.Value.Id, "ADMIN")).ErrorCode.Should().Be("CONFLICT");
    }
}
