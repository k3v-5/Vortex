using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0138ParityTests
{
    private static VortexDbContext CreateDb(string scope) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{scope}_{Guid.NewGuid()}")
            .Options);

    private static BeneficiaryMasterService CreateBeneficiaryService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IBeneficiaryMasterPolicy>(It.IsAny<int>()))
            .Returns(new DefaultBeneficiaryMasterPolicy());
        return new BeneficiaryMasterService(db, pp.Object);
    }

    private static SubcontractorCarrierService CreateSubcontractorService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ISubcontractorCarrierPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSubcontractorCarrierPolicy());
        return new SubcontractorCarrierService(
            db, pp.Object, NullLogger<SubcontractorCarrierService>.Instance,
            new CreateSubcontractorCarrierRequestValidator(),
            new UpdateSubcontractorCarrierRequestValidator(),
            new CreateSubcontractorBankAccountRequestValidator(),
            new AssignSubcontractorVehicleRequestValidator(),
            new CreateSubcontractorTripAgreementRequestValidator(),
            new RequestSubcontractorAdvanceRequestValidator(),
            new ReconcileTripInvoiceRequestValidator());
    }

    private static ElectronicAccountingService CreateAccountingService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IElectronicAccountingPolicy>(It.IsAny<int>()))
            .Returns(new DefaultElectronicAccountingPolicy());
        return new ElectronicAccountingService(db, pp.Object);
    }

    private static PayrollService CreatePayrollService(VortexDbContext db, int companyId)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId);
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IPayrollEnginePolicy>(It.IsAny<int>()))
            .Returns(new DefaultPayrollEnginePolicy());
        return new PayrollService(
            db, pp.Object, tc,
            new CreatePayrollEnginePeriodRequestValidator(),
            new AuthorizePayrollEnginePeriodRequestValidator(),
            new CalculatePayrollEngineReceiptRequestValidator(),
            new CreatePayrollEnginePerceptionRequestValidator(),
            new CreatePayrollEngineDeductionRequestValidator(),
            new PayrollEngineGrossNetSimulationRequestValidator());
    }

    [Fact]
    public async Task AbcCuentasBancoBeneficiario_Should_ValidateCurrencyPhone_Upsert_AndEnforceTenantIsolation()
    {
        using var db = CreateDb("D0138_BeneficiaryBank");
        var bank = new BankingInstitution { CompanyId = 2, BankCode = "012", Name = "BBVA", Status = "ACTIVO" };
        var ben = new BeneficiaryMaster { CompanyId = 2, LegalName = "TALLER NORTE SA", BeneficiaryCode = "BN01" };
        db.BankingInstitutions.Add(bank);
        db.BeneficiaryMasters.Add(ben);
        await db.SaveChangesAsync();

        var service = CreateBeneficiaryService(db);

        var catalogs = await service.GetBankAccountCatalogsLegacyAsync(2);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.Banks.Should().Contain(b => b.BankCode == "012");
        catalogs.Value.Currencies.Should().Contain(c => c.Code == "MXN" && c.Name == "PESOS");

        var zeroCurrency = await service.SaveBeneficiaryBankAccountLegacyAsync(2, new SaveBeneficiaryBankAccountLegacyRequest(
            0, 2, ben.Id, "1234567890", "012180001234567890", "0", bank.Id,
            "TALLER NORTE SA", "AV INDUSTRIAL 10", "cx@norte.mx", "8110002000", "MTY", "CENTRO", "ANA", "PRINCIPAL", "REF1", "CON1", "USR"), "USR");
        zeroCurrency.IsSuccess.Should().BeFalse();
        zeroCurrency.Error.Should().Be("Debes seleccionar el tipo de Divisa.");

        var badPhone = await service.SaveBeneficiaryBankAccountLegacyAsync(2, new SaveBeneficiaryBankAccountLegacyRequest(
            0, 2, ben.Id, "1234567890", "012180001234567890", "MXN", bank.Id,
            null, null, null, "81-1000-ABC", null, null, null, null, null, null, "USR"), "USR");
        badPhone.IsSuccess.Should().BeFalse();
        badPhone.Error.Should().Be("Formato del Telefono es Incorrecto");

        var saved = await service.SaveBeneficiaryBankAccountLegacyAsync(2, new SaveBeneficiaryBankAccountLegacyRequest(
            0, 2, ben.Id, "1234567890", "012180001234567890", "mxn", bank.Id,
            "TITULAR NORTE", "AV INDUSTRIAL 10", "cx@norte.mx", "8110002000*12", "MTY", "CENTRO", "ANA", "CTA 1", "REF-99", "PAGO PROV", "USR"), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El Registro {saved.Value.Id} Fue Guardado ");
        saved.Value.Currency.Should().Be("MXN");
        saved.Value.HolderName.Should().Be("TITULAR NORTE");
        saved.Value.Reference.Should().Be("REF-99");

        var otherTenant = await service.GetBeneficiaryBankAccountLegacyByIdAsync(3, saved.Value.Id);
        otherTenant.IsSuccess.Should().BeFalse();

        var deleted = await service.DeleteBeneficiaryBankAccountLegacyAsync(2, saved.Value.Id, "USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"Registro {saved.Value.Id} eliminado correctamente.");

        var listAfter = await service.ListBeneficiaryBankAccountsLegacyAsync(2, ben.Id);
        listAfter.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCuentasBancoBeneficiarioSucursal_Should_ManageBranchAccounts()
    {
        using var db = CreateDb("D0138_BranchBank");
        var bank = new BankingInstitution { CompanyId = 2, BankCode = "014", Name = "SANTANDER", Status = "ACTIVO" };
        var ben = new BeneficiaryMaster { CompanyId = 2, LegalName = "PROV SUR", BeneficiaryCode = "BS01" };
        db.BankingInstitutions.Add(bank);
        db.BeneficiaryMasters.Add(ben);
        await db.SaveChangesAsync();

        var branch = new BeneficiaryBranch { CompanyId = 2, BeneficiaryId = ben.Id, BranchCode = "S01", BranchName = "SUCURSAL RAMOS" };
        db.BeneficiaryBranches.Add(branch);
        await db.SaveChangesAsync();

        var service = CreateBeneficiaryService(db);

        var badCurrency = await service.SaveBeneficiaryBranchBankAccountLegacyAsync(2, new SaveBeneficiaryBranchBankAccountLegacyRequest(
            0, 2, branch.Id, "55667788", "014180005566778801", "0", bank.Id,
            null, null, null, null, null, null, null, null, "USR"), "USR");
        badCurrency.Error.Should().Be("Debes seleccionar el tipo de Divisa.");

        var created = await service.SaveBeneficiaryBranchBankAccountLegacyAsync(2, new SaveBeneficiaryBranchBankAccountLegacyRequest(
            0, 2, branch.Id, "55667788", "014180005566778801", "USD", bank.Id,
            null, "CARR SALTILLO 50", "suc@sur.mx", "8442001000*5", "SALTILLO", "SALTILLO SUR", "LUIS", "SUC DOLARES", "USR"), "USR");
        created.IsSuccess.Should().BeTrue();
        created.Value!.HolderName.Should().Be("SUCURSAL RAMOS");
        created.Value.Message.Should().Be($"El Registro {created.Value.Id} Fue Guardado ");
        created.Value.BeneficiaryBranchId.Should().Be(branch.Id);

        var updated = await service.SaveBeneficiaryBranchBankAccountLegacyAsync(2, new SaveBeneficiaryBranchBankAccountLegacyRequest(
            created.Value.Id, 2, branch.Id, "99887766", "014180009988776601", "MXN", bank.Id,
            "SUC RAMOS FISCAL", "CARR SALTILLO 51", "suc@sur.mx", "8442001000", "SALTILLO", "CENTRO", "PEDRO", "SUC PESOS", "USR2"), "USR2");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Id.Should().Be(created.Value.Id);
        updated.Value.AccountNumber.Should().Be("99887766");
        updated.Value.BankName.Should().Be("SANTANDER");

        var list = await service.ListBeneficiaryBranchBankAccountsLegacyAsync(2, branch.Id);
        list.Value.Should().ContainSingle(x => x.Id == created.Value.Id);

        var del = await service.DeleteBeneficiaryBranchBankAccountLegacyAsync(2, created.Value.Id, "USR2");
        del.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcCuentasBancoPropietario_Should_ValidateSaveAndDeleteOwnerAccounts()
    {
        using var db = CreateDb("D0138_OwnerBank");
        var bank = new BankingInstitution { CompanyId = 3, BankCode = "002", Name = "BANAMEX", Status = "ACTIVO" };
        var carrier = new SubcontractorCarrier { CompanyId = 3, Code = "PROP01", LegalName = "PERMISIONARIO DEL CENTRO", Rfc = "PCE010101AAA" };
        db.BankingInstitutions.Add(bank);
        db.SubcontractorCarriers.Add(carrier);
        await db.SaveChangesAsync();

        var service = CreateSubcontractorService(db);

        var badPhone = await service.SaveOwnerBankAccountLegacyAsync(3, new SaveOwnerBankAccountLegacyRequest(
            0, 3, carrier.Id, "700123456", "002180700123456789", "MXN", bank.Id,
            null, null, null, "TEL-INVALIDO", null, null, null, null, "USR"), "USR");
        badPhone.IsSuccess.Should().BeFalse();
        badPhone.Error.Should().Be("Formato del Telefono es Incorrecto");

        var created = await service.SaveOwnerBankAccountLegacyAsync(3, new SaveOwnerBankAccountLegacyRequest(
            0, 3, carrier.Id, "700123456", "002180700123456789", "MXN", bank.Id,
            null, "BLVD HIDALGO 88", "prop@centro.mx", "4421234567*101", "QRO", "QRO CENTRO", "CARLOS", "OPERACION QRO", "USR"), "USR");
        created.IsSuccess.Should().BeTrue();
        created.Value!.HolderName.Should().Be("PERMISIONARIO DEL CENTRO");
        created.Value.Message.Should().Be($"El Registro {created.Value.Id} Fue Guardado ");

        var list = await service.ListOwnerBankAccountsLegacyAsync(3, carrier.Id);
        list.Value.Should().ContainSingle(x => x.Id == created.Value.Id && x.ExpeditionPlace == "QRO");

        var del = await service.DeleteOwnerBankAccountLegacyAsync(3, created.Value.Id, "USR");
        del.IsSuccess.Should().BeTrue();
        (await service.ListOwnerBankAccountsLegacyAsync(3, carrier.Id)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCuentasContables_Should_EnforceAll7LegacyRules_MassUpdate_AndDeleteGuards()
    {
        using var db = CreateDb("D0138_Accounting");
        var service = CreateAccountingService(db);

        var catalogs = await service.RefreshAndGetAccountCatalogTypesAsync(2);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.Types.Should().Contain(t => t.Code == "ACTIVO");
        catalogs.Value.Natures.Should().Contain(n => n.Code == "DEUDORA");

        var badType = await service.SaveAccountingAccountLegacyAsync(2, new SaveAccountingAccountLegacyRequest(
            0, 2, null, "101-01-001", "Bancos", "0", "CIRCULANTE", 1, "DEUDORA", null, true, "NO", null, "102.01", "MXN", true, false, "USR"), "USR");
        badType.Error.Should().Be("Por favor seleccione un Tipo");

        var badChars = await service.SaveAccountingAccountLegacyAsync(2, new SaveAccountingAccountLegacyRequest(
            0, 2, null, "101-A1-001", "Bancos", "ACTIVO", "CIRCULANTE", 1, "DEUDORA", null, true, "NO", null, "102.01", "MXN", true, false, "USR"), "USR");
        badChars.Error.Should().Be("Por favor, ingrese una cuenta válida. Solo son permitidos los números del 0-9 y guion medio(-)");

        var zeroNum = await service.SaveAccountingAccountLegacyAsync(2, new SaveAccountingAccountLegacyRequest(
            0, 2, null, "000-00-000", "Cero", "ACTIVO", "CIRCULANTE", 1, "DEUDORA", null, true, "NO", null, "102.01", "MXN", true, false, "USR"), "USR");
        zeroNum.Error.Should().Be("Por favor ingrese una Cuenta válida.");

        var parent = await service.SaveAccountingAccountLegacyAsync(2, new SaveAccountingAccountLegacyRequest(
            0, 2, null, "102-00-000", "bancos nacionales", "ACTIVO", "CIRCULANTE", 1, "DEUDORA", "GENERAL", false, "SI", null, "102", "MXN", true, true, "USR"), "USR");
        parent.IsSuccess.Should().BeTrue();
        parent.Value!.Message.Should().Be("¡Cuenta registrada Correctamente!.");
        parent.Value.AccountName.Should().Be("BANCOS NACIONALES");
        parent.Value.IncludeInFiscalTrialBalance.Should().BeTrue();

        var dup = await service.SaveAccountingAccountLegacyAsync(2, new SaveAccountingAccountLegacyRequest(
            0, 2, null, "102-00-000", "DUPLICADA", "ACTIVO", "CIRCULANTE", 1, "DEUDORA", null, true, "NO", null, null, "MXN", true, false, "USR"), "USR");
        dup.Error.Should().Be("¡La cuenta ya existe en la base de datos, por favor verifique los datos e intentelo de nuevo!.");

        var child = await service.SaveAccountingAccountLegacyAsync(2, new SaveAccountingAccountLegacyRequest(
            0, 2, parent.Value.Id, "102-01-001", "bbva operativa", "ACTIVO", "CIRCULANTE", 2, "DEUDORA", "GENERAL", true, "NO", null, "102.01", "MXN", true, true, "USR"), "USR");
        child.IsSuccess.Should().BeTrue();
        child.Value!.ParentAccountNumber.Should().Be("102-00-000");

        var missingLookup = await service.GetAccountingAccountLegacyByIdOrCodeAsync(2, null, "999-99-999");
        missingLookup.IsSuccess.Should().BeFalse();
        missingLookup.Error.Should().Be("No existe ninguna Cuenta Contable con el criterio que ingresó, por favor intente otro criterio o seleccione uno desde la pick.");

        var parentDelBlocked = await service.DeleteAccountingAccountLegacyAsync(2, parent.Value.Id, "USR");
        parentDelBlocked.IsSuccess.Should().BeFalse();
        parentDelBlocked.Error.Should().Contain("subcuentas asociadas");

        var mass = await service.MassUpdateAccountingAccountsLegacyAsync(2, new AccountingAccountMassUpdateRequest(
            2, new[] { new AccountingAccountMassUpdateRowRequest(child.Value.Id, "102-01-001", "bbva mxn", "ACTIVO", "CIRCULANTE", 2, "DEUDORA", true) }, "USR"), "USR");
        mass.IsSuccess.Should().BeTrue();
        mass.Value!.UpdatedCount.Should().Be(1);

        db.JournalVoucherItems.Add(new JournalVoucherItem
        {
            JournalVoucherId = 1, LineNumber = 1, AccountId = child.Value.Id,
            AccountNumber = "102-01-001", AccountName = "BBVA MXN", MovementType = "CARGO", DebitAmount = 100m, Concept = "TEST"
        });
        await db.SaveChangesAsync();

        var voucherDelBlocked = await service.DeleteAccountingAccountLegacyAsync(2, child.Value.Id, "USR");
        voucherDelBlocked.IsSuccess.Should().BeFalse();
        voucherDelBlocked.Error.Should().Contain("pólizas contables");
    }

    [Fact]
    public async Task AbcCuentasContablesAportacionesPatronales_Should_AllowBlank000_RejectMissing_AndCrudMaps()
    {
        using var db = CreateDb("D0138_EmployerContrib");
        var debitAcc = new AccountingAccount
        {
            CompanyId = 2, AccountNumber = "601-15-001", AccountName = "IMSS PATRONAL GASTO",
            AccountType = "RESULTADOS", AccountSubtype = "GASTOS", Level = 2, Nature = "DEUDORA", Status = "ACTIVA"
        };
        db.AccountingAccounts.Add(debitAcc);
        await db.SaveChangesAsync();

        var service = CreatePayrollService(db, 2);

        var obligations = await service.GetEmployerObligationCatalogAsync(2);
        obligations.IsSuccess.Should().BeTrue();
        obligations.Value.Should().Contain(o => o.PayrollCode == "IMSS_PATRONAL");

        var blankResolve = await service.ResolveEmployerContributionAccountAsync(2, "000-00-000");
        blankResolve.IsSuccess.Should().BeTrue();
        blankResolve.Value!.AccountId.Should().Be(0);

        var badAccount = await service.ResolveEmployerContributionAccountAsync(2, "999-00-000");
        badAccount.IsSuccess.Should().BeFalse();
        badAccount.Error.Should().Be("Cuenta no Existe!. De Doble Click para buscar una cuenta contable válida");

        var noName = await service.SaveEmployerContributionAccountMapAsync(2, new SaveEmployerContributionAccountMapRequest(
            0, 2, "IMSS_PATRONAL", "", "601-15-001", "000-00-000", null, null, "USR"), "USR");
        noName.Error.Should().Be("Nombre es requerido.");

        var saved = await service.SaveEmployerContributionAccountMapAsync(2, new SaveEmployerContributionAccountMapRequest(
            0, 2, "IMSS_PATRONAL", "APORTACIÓN IMSS MENSUAL", "601-15-001", "000-00-000", null, null, "USR"), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se guardaron las cuentas contables");
        saved.Value.DebitAccountId.Should().Be(debitAcc.Id);
        saved.Value.CreditAccountId.Should().Be(0);

        var deleted = await service.DeleteEmployerContributionAccountMapAsync(2, saved.Value.Id, "USR");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminaron las cuentas contables");
        (await service.ListEmployerContributionAccountMapsAsync(2)).Value.Should().BeEmpty();
    }
}
