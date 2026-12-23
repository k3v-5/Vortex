using Vortex.Infrastructure.Policies;
using Vortex.Application.Features.OperationalExpenseVerification.Dtos;
using Vortex.Application.Features.OperationalExpenseVerification.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;


public static partial class OperationalExpenseVerificationCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, ITenantPolicyProvider? policyProvider = null, CancellationToken cancellationToken = default)
    {
        var hasVouchers = await dbContext.ExpenseToVerifyVouchers
            .IgnoreQueryFilters()
            .AnyAsync(v => v.CompanyId == companyId && !v.IsDeleted, cancellationToken);

        if (hasVouchers)
            return;

        var now = DateTime.UtcNow;
        var policy = policyProvider?.GetPolicy<IOperationalExpenseVerificationPolicy>(companyId)
            ?? (Vortex.Infrastructure.Tenancy.TenantPolicyProvider.ResolveIsStrictFromDb<IOperationalExpenseVerificationPolicy>(dbContext, companyId)
                ? (IOperationalExpenseVerificationPolicy)new OperationalExpenseVerificationSpecializedPolicy()
                : new OperationalExpenseVerificationStandardPolicy());
        var isSpecialized = policy.PolicyCode.Contains("SPEC");
        var prefix = isSpecialized ? "SPEC" : "STD";

        var keyword1 = new CfdiAutoKeywordRule
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            RuleCode = $"KW-{prefix}-CASETAS",
            KeywordPattern = "CAPUFE|TELEPEAJE|IAVE|PEAJE|AUTOPISTA",
            ExpenseTypeClassification = "CASETAS_Y_PEAJES_CARRETEROS",
            LedgerAccountCode = "6101-010-001",
            LedgerAccountName = "Peajes y Casetas Federales de Ruta",
            DefaultVatRatePercent = 16m,
            MaxAutoApproveAmountMxn = isSpecialized ? 4500m : 8000m,
            RequiresXmlUuidMatch = true,
            MatchedReceiptsCount = 14,
            IsActive = true,
            SystemComments = "Clasificación automática por lectura de nodos Concepto en XML CFDI 4.0",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var keyword2 = new CfdiAutoKeywordRule
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            RuleCode = $"KW-{prefix}-MANIOBRA",
            KeywordPattern = "MANIOBRA|ESTIBA|GRUA|PATIO|ENLONADO",
            ExpenseTypeClassification = "MANIOBRAS_Y_PATIOS",
            LedgerAccountCode = "6101-020-004",
            LedgerAccountName = "Maniobras de Carga, Descarga y Patio",
            DefaultVatRatePercent = 16m,
            MaxAutoApproveAmountMxn = isSpecialized ? 3000m : 6000m,
            RequiresXmlUuidMatch = true,
            MatchedReceiptsCount = 9,
            IsActive = true,
            SystemComments = "Detección automática de gastos de maniobra y movimientos de patio",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var keyword3 = new CfdiAutoKeywordRule
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            RuleCode = $"KW-{prefix}-ALIMENTOS",
            KeywordPattern = "CONSUMO|RESTAURANTE|ALIMENTOS|HOSPEDAJE|HOTEL",
            ExpenseTypeClassification = "VIATICOS_ALIMENTACION_HOSPEDAJE",
            LedgerAccountCode = "6102-015-002",
            LedgerAccountName = "Viáticos de Ruta y Hospedaje Deducible LISR",
            DefaultVatRatePercent = 16m,
            MaxAutoApproveAmountMxn = isSpecialized ? 2200m : 4000m,
            RequiresXmlUuidMatch = true,
            MatchedReceiptsCount = 6,
            IsActive = true,
            SystemComments = "Tope de deducibilidad LISR Art. 28 Fracc. V para viáticos sin viaje o en ruta",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var yardType1 = new YardMovementExpenseType
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            YardExpenseCode = $"YRD-{prefix}-001",
            ExpenseName = "Arrastre y Posicionamiento en Cortina de Patio",
            YardLocationName = isSpecialized ? "Patio HazMat Nuevo Laredo" : "Patio Central Monterrey",
            DefaultTariffAmount = isSpecialized ? 1450m : 950m,
            IsIncomeRecovery = false,
            IsChargedToDriverAccount = false,
            LedgerAccountCode = "6101-025-001",
            AccountTypeClassification = "COSTO_OPERATIVO_PATIO",
            Status = "ACTIVO",
            SystemComments = "Movimiento interno con quinta rueda / mula de patio",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var yardType2 = new YardMovementExpenseType
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            YardExpenseCode = $"YRD-{prefix}-002",
            ExpenseName = "Lavado Vaporizado y Sanitización de Caja Seca/Reefer",
            YardLocationName = isSpecialized ? "Patio Aduanal Colombia NL" : "Patio Logístico Querétaro",
            DefaultTariffAmount = isSpecialized ? 2100m : 1350m,
            IsIncomeRecovery = true,
            IsChargedToDriverAccount = false,
            LedgerAccountCode = "6101-025-008",
            AccountTypeClassification = "SERVICIO_RECUPERABLE_CLIENTE",
            Status = "ACTIVO",
            SystemComments = "Certificado de sanitización grado alimenticio / farmacéutico",
            CreatedAtUtc = now,
            CreatedBy = "SYSTEM"
        };

        var voucher1Id = Guid.NewGuid();
        var voucher1 = new ExpenseToVerifyVoucher
        {
            Id = voucher1Id,
            CompanyId = companyId,
            VoucherFolio = $"GC-{prefix}-2026-0101",
            EmployeeId = Guid.NewGuid(),
            EmployeeCode = $"OP-{prefix}-104",
            EmployeeName = isSpecialized ? "Roberto Garza Villarreal" : "Juan Carlos Mendoza Soto",
            DriverClassificationB1 = isSpecialized ? "TRANSFER_B1_FAST" : "CARRETERA_FULL",
            AssignmentOrderId = Guid.NewGuid(),
            AssignmentOrderFolio = $"OA-{prefix}-2026-0881",
            UnitId = Guid.NewGuid(),
            UnitEcoNumber = isSpecialized ? "TR-204" : "TR-108",
            SettlementReceiptFolio = $"LIQ-{prefix}-2026-0412",
            DepositReferenceFolio = $"SPEI-{prefix}-998120",
            DisbursementDateUtc = now.AddDays(-4),
            ExpenseCategory = "GASTO_CARRETERA",
            IsHighwayExpenseB1 = true,
            IsYardExpense = false,
            IsTransferB1 = isSpecialized,
            CurrencyCodeB1 = "MXN",
            PaymentMethodB1 = "SPEI_OPERADOR",
            AdvancedAmount = 8500m,
            VerifiedAmount = 5220m,
            PendingBalanceAmount = 3280m,
            RequiresFiscalCfdi = true,
            EfsInvoiceNumber = null,
            ConvertedToAgreement = false,
            AgreementFrequencyB1 = null,
            AgreementPromissoryNotesB1 = 0,
            Status = "COMPROBACION_PARCIAL",
            Observations = "Anticipo para gastos de ruta, peajes contingentes y maniobras en destino",
            CreatedAtUtc = now.AddDays(-4),
            CreatedBy = "SYSTEM"
        };

        var voucher2Id = Guid.NewGuid();
        var voucher2 = new ExpenseToVerifyVoucher
        {
            Id = voucher2Id,
            CompanyId = companyId,
            VoucherFolio = $"GC-{prefix}-2026-0102",
            EmployeeId = Guid.NewGuid(),
            EmployeeCode = $"OP-{prefix}-219",
            EmployeeName = isSpecialized ? "Héctor Daniel Cantú Lozano" : "Miguel Ángel Treviño Silva",
            DriverClassificationB1 = "PATIO_MANIOBRAS",
            AssignmentOrderId = null,
            AssignmentOrderFolio = null,
            UnitId = Guid.NewGuid(),
            UnitEcoNumber = isSpecialized ? "MULA-04" : "MULA-01",
            SettlementReceiptFolio = null,
            DepositReferenceFolio = $"DEP-PATIO-{prefix}-441",
            DisbursementDateUtc = now.AddDays(-6),
            ExpenseCategory = "GASTO_PATIO",
            IsHighwayExpenseB1 = false,
            IsYardExpense = true,
            IsTransferB1 = false,
            CurrencyCodeB1 = "MXN",
            PaymentMethodB1 = "FONDO_PATIO",
            AdvancedAmount = 4200m,
            VerifiedAmount = 1800m,
            PendingBalanceAmount = 2400m,
            RequiresFiscalCfdi = true,
            EfsInvoiceNumber = null,
            ConvertedToAgreement = true,
            AgreementFrequencyB1 = "SEMANAL",
            AgreementPromissoryNotesB1 = 4,
            Status = "EN_CONVENIO_DESCUENTO",
            Observations = "Gastos de patio y viáticos sin viaje con remanente documentado en convenio",
            CreatedAtUtc = now.AddDays(-6),
            CreatedBy = "SYSTEM"
        };

        var receipt1 = new VerifiedExpenseReceipt
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            ReceiptFolio = $"COMP-{prefix}-2026-0501",
            ExpenseToVerifyVoucherId = voucher1Id,
            VoucherFolio = voucher1.VoucherFolio,
            EmployeeId = voucher1.EmployeeId,
            EmployeeName = voucher1.EmployeeName,
            AssignmentOrderFolio = voucher1.AssignmentOrderFolio,
            UnitEcoNumber = voucher1.UnitEcoNumber,
            VendorRfc = "CAP850101AAA",
            VendorName = "Caminos y Puentes Federales de Ingresos y Servicios Conexos",
            DocumentType = "CFDI_FACTURA",
            DocumentFolio = "FAC-CAP-88210",
            CfdiUuid = isSpecialized
                ? "7B19D4E0-92A1-44F2-B812-001928374655"
                : "3A44C1B2-81F0-49E1-9921-112233445566",
            ExpenseDateUtc = now.AddDays(-3),
            SubtotalAmount = 4500m,
            VatRatePercent = 16m,
            VatAmount = 720m,
            RetainedVatAmount = 0m,
            IepsOrOtherTaxAmount = 0m,
            NetVerifiedAmount = 5220m,
            IsTaxExempt = false,
            IsFiscalDeductible = true,
            CurrencyCodeB1 = "MXN",
            GeneratedByAutoKeyword = true,
            MatchedKeywordRuleId = keyword1.Id,
            MatchedKeywordCategory = keyword1.ExpenseTypeClassification,
            TollBoothTicketNumber = "TCK-CAPUFE-99182",
            SubmittedFromMobileApp = true,
            AuthorizedByUser = "contraloria.gastos@vortex.mx",
            AuthorizedAtUtc = now.AddDays(-2),
            AuthorizationTokenHmac = $"HMAC-{prefix}-VERIF-88219A",
            Status = "AUTORIZADO_CONTABLE",
            Observations = "Conciliado automáticamente contra XML CFDI 4.0 por palabra clave CAPUFE",
            CreatedAtUtc = now.AddDays(-3),
            CreatedBy = "SYSTEM"
        };

        var agreement1 = new EmployeeExpenseBalanceAgreement
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            AgreementFolio = $"CONV-VIAT-{prefix}-001",
            ExpenseToVerifyVoucherId = voucher2Id,
            VoucherFolio = voucher2.VoucherFolio,
            EmployeeId = voucher2.EmployeeId,
            EmployeeCode = voucher2.EmployeeCode,
            EmployeeName = voucher2.EmployeeName,
            OriginalUnverifiedBalance = 2400m,
            AgreedPrincipalAmount = 2400m,
            VatAmount = 0m,
            TotalAgreementAmount = 2400m,
            RemainingBalanceAmount = 1800m,
            DeductionFrequency = "SEMANAL",
            TotalInstallmentsCount = 4,
            PaidInstallmentsCount = 1,
            InstallmentAmount = 600m,
            StartDateUtc = now.AddDays(-5),
            ChargeToDriverFlag = true,
            AuthorizedByUser = "auditoria.viaticos@vortex.mx",
            AuthorizationTokenHmac = $"HMAC-{prefix}-CONV-4410",
            Status = "VIGENTE",
            Comments = "Convenio por saldo de viáticos no comprobados dentro del plazo de ley",
            CreatedAtUtc = now.AddDays(-5),
            CreatedBy = "SYSTEM"
        };

        await dbContext.CfdiAutoKeywordRules.AddRangeAsync([keyword1, keyword2, keyword3], cancellationToken);
        await dbContext.YardMovementExpenseTypes.AddRangeAsync([yardType1, yardType2], cancellationToken);
        await dbContext.ExpenseToVerifyVouchers.AddRangeAsync([voucher1, voucher2], cancellationToken);
        await dbContext.VerifiedExpenseReceipts.AddAsync(receipt1, cancellationToken);
        await dbContext.EmployeeExpenseBalanceAgreements.AddAsync(agreement1, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

}
