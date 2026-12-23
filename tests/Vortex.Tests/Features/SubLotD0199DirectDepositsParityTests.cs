using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0199DirectDepositsParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static Mock<ITenantPolicyProvider> CreatePolicyMock(bool conceptRequired = true)
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.IsRuleActiveAsync(It.IsAny<int>(), "PAGOS_DIRECTOS_CONCEPTO_GASTO_REQUERIDO", It.IsAny<CancellationToken>()))
            .ReturnsAsync(conceptRequired);
        return mock;
    }

    [Fact]
    public async Task L476_AbcSolicitudDepositosDirectos_Should_SaveSelectUpdate_AndBlockWhenTreasuryDepositExists()
    {
        using var db = CreateDb("D0199_SimpleDeposits");
        var service = new DirectDepositReimbursementService(db, CreatePolicyMock().Object);

        var validator = new SaveSimpleDirectDepositLegacyRequestValidator();
        (await validator.ValidateAsync(new SaveSimpleDirectDepositLegacyRequest(
            0, 40, 1, "", 2, "OPERADOR", "", "123", "BBVA", null, 0m, "Anticipo", null, null, null, null, "USR")))
            .IsValid.Should().BeFalse();

        var created = await service.SaveSimpleDirectDepositLegacyAsync(new SaveSimpleDirectDepositLegacyRequest(
            0, 40, 12, "Juan Perez", 88, "OPERADOR", "Carlos Lopez", "0123456789", "BBVA", "2100-001", 2500m,
            "Anticipo de flete", 5, "TRANSFERENCIA", "LOPC800101AAA", null, "CAPTURA1"), 40, "CAPTURA1");

        created.IsSuccess.Should().BeTrue();
        var id = created.Value!.Id;
        created.Value.Status.Should().Be("SOLICITADO");
        created.Value.TreasuryDepositId.Should().BeNull();
        db.DirectDepositAuditLogs.Count(l => l.EntityId == id && l.ActionType == "CREATE").Should().Be(1);

        var updated = await service.SaveSimpleDirectDepositLegacyAsync(new SaveSimpleDirectDepositLegacyRequest(
            id, 40, 12, "Juan Perez", 88, "OPERADOR", "Carlos Lopez", "0123456789", "BBVA", "2100-001", 3100m,
            "Anticipo ajustado", 5, "TRANSFERENCIA", "LOPC800101AAA", null, "CAPTURA1"), 40, "CAPTURA1");

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Amount.Should().Be(3100m);
        db.DirectDepositAuditLogs.Count(l => l.EntityId == id && l.ActionType == "UPDATE").Should().Be(1);

        var fetched = await service.GetSimpleDirectDepositByIdLegacyAsync(id, 40);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.Amount.Should().Be(3100m);

        var unpaidSecond = await service.SaveSimpleDirectDepositLegacyAsync(new SaveSimpleDirectDepositLegacyRequest(
            0, 40, 12, "Juan Perez", 89, "PROVEEDOR", "Taller Norte", "99887766", "BANORTE", null, 800m,
            "Reparacion menor", null, "EFECTIVO", null, null, "CAPTURA1"), 40, "CAPTURA1");
        unpaidSecond.IsSuccess.Should().BeTrue();

        var delOk = await service.DeleteSimpleDirectDepositLegacyAsync(unpaidSecond.Value!.Id, 40, "CAPTURA1");
        delOk.IsSuccess.Should().BeTrue();
        (await service.GetSimpleDirectDepositByIdLegacyAsync(unpaidSecond.Value.Id, 40)).IsSuccess.Should().BeFalse();

        db.DirectDepositCompleteProfiles.Add(new DirectDepositCompleteProfile
        {
            CompanyId = 40,
            DirectDepositRequestId = id,
            TreasuryDepositId = 777,
            Status = "DISPERSADO"
        });
        await db.SaveChangesAsync();

        var blockedEdit = await service.SaveSimpleDirectDepositLegacyAsync(new SaveSimpleDirectDepositLegacyRequest(
            id, 40, 12, "Juan Perez", 88, "OPERADOR", "Carlos Lopez", "0123456789", "BBVA", null, 4000m,
            "Intento bloqueado", null, null, null, null, "CAPTURA1"), 40, "CAPTURA1");
        blockedEdit.IsSuccess.Should().BeFalse();
        blockedEdit.Error.Should().Contain("depósito aplicado");

        var blockedDel = await service.DeleteSimpleDirectDepositLegacyAsync(id, 40, "CAPTURA1");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.Error.Should().Contain("tesorería");
    }

    [Fact]
    public async Task L477_AbcSolicitudDepositosDirectosCompleto_Should_EnforceFxDynamicPolicyPeriodVoucherCxpAndEvidences()
    {
        using var db = CreateDb("D0199_CompleteDeposits");
        var now = DateTime.UtcNow;
        var openDate = new DateTime(now.Year, now.Month, Math.Min(now.Day, 15), 12, 0, 0, DateTimeKind.Utc);
        var closedDate = openDate.AddMonths(-1);

        var usdBank = new BankAccount
        {
            CompanyId = 41, BankName = "Citibank USD", AccountNumber = "USD-900", Clabe = "002180000000000900",
            Currency = "DOLARES", Alias = "Dolares", IsActive = true
        };
        var mxnNoPolicyBank = new BankAccount
        {
            CompanyId = 42, BankName = "BBVA Sin Poliza", AccountNumber = "MXN-100", Clabe = "012180000000000100",
            Currency = "PESOS", Alias = "Operativa", IsActive = true
        };
        db.BankAccounts.AddRange(usdBank, mxnNoPolicyBank);
        db.AccountingPeriods.AddRange(
            new AccountingPeriod { CompanyId = 41, FiscalYear = openDate.Year, PeriodNumber = openDate.Month, Status = "ABIERTO" },
            new AccountingPeriod { CompanyId = 41, FiscalYear = closedDate.Year, PeriodNumber = closedDate.Month, Status = "CERRADO" });
        var concept = new VendorPayableExpenseConcept
        {
            CompanyId = 41, ConceptCode = "MANIOBRAS", ConceptName = "Maniobras Patio", AccountingAccountCode = "5100-010", IsActive = true
        };
        db.VendorPayableExpenseConcepts.Add(concept);
        var agreement = new OperatorLoanAgreement
        {
            CompanyId = 41, AgreementFolio = 41001, OperatorId = 99, OperatorName = "Op Uno",
            TotalAmount = 5000m, PaidOrBackedAmount = 4200m
        };
        db.OperatorLoanAgreements.Add(agreement);
        await db.SaveChangesAsync();

        db.BankAccountTreasuryProfiles.Add(new BankAccountTreasuryProfile
        {
            CompanyId = 42, BankAccountId = mxnNoPolicyBank.Id, SkipClientDepositPolicy = true
        });
        await db.SaveChangesAsync();

        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.IsRuleActiveAsync(41, "PAGOS_DIRECTOS_CONCEPTO_GASTO_REQUERIDO", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        policyMock.Setup(p => p.IsRuleActiveAsync(42, "PAGOS_DIRECTOS_CONCEPTO_GASTO_REQUERIDO", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new DirectDepositReimbursementService(db, policyMock.Object);

        var badFx = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 41, 1, "Sol", 10, "OPERADOR", "Op USD", "9911", "CITI", null, 500m, "Pago USD", null, "TRANSFERENCIA", null,
            null, usdBank.Id, "USD", 1.0m, 101, "CHK-USD", openDate, concept.Id, "REF1", true, false, false, 0m, null, "USR"),
            41, "USR");
        badFx.IsSuccess.Should().BeFalse();
        badFx.Error.Should().Contain("dólares");

        var missingConcept = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 41, 1, "Sol", 10, "OPERADOR", "Op USD", "9911", "CITI", null, 500m, "Sin concepto", null, "TRANSFERENCIA", null,
            null, usdBank.Id, "USD", 18.50m, 101, "CHK-USD", openDate, null, "REF1", true, false, false, 0m, null, "USR"),
            41, "USR");
        missingConcept.IsSuccess.Should().BeFalse();
        missingConcept.Error.Should().Contain("concepto de gasto");

        var overAgreement = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 41, 1, "Sol", 10, "OPERADOR", "Op USD", "9911", "CITI", null, 950m, "Excede convenio", null, "TRANSFERENCIA", null,
            agreement.Id, usdBank.Id, "USD", 18.50m, 101, "CHK-USD", openDate, concept.Id, "REF1", true, false, false, 0m, null, "USR"),
            41, "USR");
        overAgreement.IsSuccess.Should().BeFalse();
        overAgreement.Error.Should().Contain("convenio");

        var closedPeriodRes = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 41, 1, "Sol", 10, "OPERADOR", "Op USD", "9911", "CITI", null, 500m, "Mes cerrado", null, "TRANSFERENCIA", null,
            null, usdBank.Id, "USD", 18.50m, 101, "CHK-USD", closedDate, concept.Id, "REF1", true, false, false, 0m, null, "USR"),
            41, "USR");
        closedPeriodRes.IsSuccess.Should().BeFalse();
        closedPeriodRes.Error.Should().StartWith("-1:");

        var saved = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 41, 1, "Sol", 10, "PROVEEDOR", "Carrier USA LLC", "9911", "CITI", "2100-USD", 500m, "Flete frontera", null,
            "TRANSFERENCIA", "XEXX010101000", null, usdBank.Id, "USD", 18.75m, 105, "CHK-USD", openDate, concept.Id,
            "REF-41", true, true, false, 0m, null, "TESORERO"),
            41, "TESORERO");

        saved.IsSuccess.Should().BeTrue();
        var dto = saved.Value!;
        dto.LinkedJournalVoucherId.Should().NotBeNull();
        dto.LinkedBankMovementId.Should().NotBeNull();
        dto.LinkedVendorPayableId.Should().NotBeNull();

        var voucher = await db.JournalVouchers.Include(v => v.Items).FirstAsync(v => v.Id == dto.LinkedJournalVoucherId!.Value);
        voucher.TotalDebits.Should().Be(9375.00m);
        voucher.TotalCredits.Should().Be(9375.00m);
        voucher.VoucherType.Should().Be("EGRESO");

        var nextCheck = await service.GetNextCheckNumberForBankAccountLegacyAsync(usdBank.Id, 41);
        nextCheck.IsSuccess.Should().BeTrue();
        nextCheck.Value!.LastCheckNumber.Should().Be(105);
        nextCheck.Value.NextCheckNumber.Should().Be(106);

        var badB64 = await service.UploadDirectDepositEvidenceLegacyAsync(new UploadDirectDepositEvidenceLegacyRequest(
            dto.Id, "ev.pdf", "application/pdf", "not-valid-base64!!!", null, "Test", "TESORERO"), 41, "TESORERO");
        badB64.IsSuccess.Should().BeFalse();

        var ev = await service.UploadDirectDepositEvidenceLegacyAsync(new UploadDirectDepositEvidenceLegacyRequest(
            dto.Id, "comprobante.pdf", "application/pdf", Convert.ToBase64String(Encoding.UTF8.GetBytes("PDF-BYTES")),
            null, "Transferencia SPEI", "TESORERO"), 41, "TESORERO");
        ev.IsSuccess.Should().BeTrue();
        (await service.ListDirectDepositEvidencesLegacyAsync(dto.Id, 41)).Value!.Should().ContainSingle();

        var lbl = await service.RecordDirectDepositLabelPrintLegacyAsync(new RecordDirectDepositLabelPrintRequest(
            dto.Id, usdBank.Id, 106, "FORMATO-CHK-V2", "Impresion original", "TESORERO"), 41, "TESORERO");
        lbl.IsSuccess.Should().BeTrue();
        (await service.ListDirectDepositLabelPrintHistoryLegacyAsync(dto.Id, 41)).Value!.Should().ContainSingle();
        (await service.GetNextCheckNumberForBankAccountLegacyAsync(usdBank.Id, 41)).Value!.NextCheckNumber.Should().Be(107);

        (await service.DeleteDirectDepositEvidenceLegacyAsync(ev.Value!.Id, 41, "TESORERO")).IsSuccess.Should().BeTrue();
        (await service.ListDirectDepositEvidencesLegacyAsync(dto.Id, 41)).Value!.Should().BeEmpty();

        var noPolicySaved = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 42, 1, "Sol42", 11, "OPERADOR", "Op Comp", "5566", "BBVA", null, 300m, "Compensacion", null,
            "TRANSFERENCIA", null, null, mxnNoPolicyBank.Id, "PESOS", 1.0m, null, null, closedDate, null,
            null, true, false, true, 300m, "Compensa saldo", "USR42"),
            42, "USR42");
        noPolicySaved.IsSuccess.Should().BeTrue();
        noPolicySaved.Value!.Status.Should().Be("COMPENSADO");
        noPolicySaved.Value.SkipPolicyByBankAccount.Should().BeTrue();
        noPolicySaved.Value.LinkedJournalVoucherId.Should().BeNull();

        var withAgreement = await service.SaveCompleteDirectDepositLegacyAsync(new SaveCompleteDirectDepositLegacyRequest(
            0, 41, 1, "Sol", 10, "OPERADOR", "Op Agr", "9911", "CITI", null, 600m, "Con convenio", null, "TRANSFERENCIA",
            null, agreement.Id, null, "PESOS", 1.0m, null, null, openDate, concept.Id, null, false, false, false, 0m, null, "TES"),
            41, "TES");
        withAgreement.IsSuccess.Should().BeTrue();

        var delWithAgreement = await service.DeleteCompleteDirectDepositLegacyAsync(withAgreement.Value!.Id, 41, "TES");
        delWithAgreement.IsSuccess.Should().BeFalse();
        delWithAgreement.Error.Should().StartWith("-2:");

        var delSaved = await service.DeleteCompleteDirectDepositLegacyAsync(dto.Id, 41, "TESORERO");
        delSaved.IsSuccess.Should().BeTrue();
        (await db.JournalVouchers.FindAsync(voucher.Id))!.Status.Should().Be("CANCELADA");
    }

    [Fact]
    public async Task L478_AbcSolicitudDepositosReembolso_Should_CaptureSubmitPick_AndLockAuthorizedStatuses()
    {
        using var db = CreateDb("D0199_ReimbursementDeposit");
        var service = new DirectDepositReimbursementService(db, CreatePolicyMock().Object);

        var created = await service.SaveReimbursementDepositRequestLegacyAsync(new SaveReimbursementDepositRequestLegacy(
            0, 43, 301, "Maria Ruiz", "TRÁFICO NORTE", "Peajes y Casetas", "GASTOS_RUTA", "Q1-NOV", 1450.50m, "MXN",
            "Reembolso casetas ruta", "MARIA.R"), 43, "MARIA.R");
        created.IsSuccess.Should().BeTrue();
        created.Value!.WorkflowStatus.Should().Be("CAPTURADA");

        var byOtherUser = await service.PickReimbursementDepositRequestsLegacyAsync(43, null, "OTRO.USER", false);
        byOtherUser.Value!.Should().BeEmpty();
        var byOwner = await service.PickReimbursementDepositRequestsLegacyAsync(43, "Peajes", "MARIA.R", false);
        byOwner.Value!.Should().ContainSingle();

        var submitted = await service.SubmitReimbursementDepositRequestLegacyAsync(created.Value.Id, 43, "MARIA.R");
        submitted.IsSuccess.Should().BeTrue();
        submitted.Value!.WorkflowStatus.Should().Be("SOLICITADO");
        submitted.Value.NotificationDispatched.Should().BeTrue();

        foreach (var lockedStatus in new[] { "AUTORIZADA", "REVISADO", "LIBERADO" })
        {
            var row = await db.DirectDepositReimbursementRequests.FirstAsync(x => x.Id == created.Value.Id);
            row.WorkflowStatus = lockedStatus;
            await db.SaveChangesAsync();

            var editBlocked = await service.SaveReimbursementDepositRequestLegacyAsync(new SaveReimbursementDepositRequestLegacy(
                created.Value.Id, 43, 301, "Maria Ruiz", "TRÁFICO NORTE", "Peajes", null, null, 2000m, "MXN", null, "MARIA.R"),
                43, "MARIA.R");
            editBlocked.IsSuccess.Should().BeFalse();
            editBlocked.Error.Should().Contain(lockedStatus);

            var submitBlocked = await service.SubmitReimbursementDepositRequestLegacyAsync(created.Value.Id, 43, "MARIA.R");
            submitBlocked.IsSuccess.Should().BeFalse();
        }
    }
}
