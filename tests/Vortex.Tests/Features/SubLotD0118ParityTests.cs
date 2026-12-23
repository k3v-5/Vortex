using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public sealed class SubLotD0118ParityTests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static (CorporateGovernanceService service, VortexDbContext db) CreateGovernanceService(string dbName, int companyId = 1)
    {
        var db = CreateInMemoryDbContext(dbName);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("operador_test");

        var policyMock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new Vortex.Infrastructure.Policies.DefaultCorporateGovernancePolicy();
        policyMock.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(It.IsAny<int>())).Returns(defaultPolicy);

        var loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<CorporateGovernanceService>>();

        var service = new CorporateGovernanceService(db, policyMock.Object, tenantMock.Object, loggerMock.Object);
        return (service, db);
    }

    private static (BankingAndReconciliationService service, VortexDbContext db) CreateBankingService(string dbName)
    {
        var db = CreateInMemoryDbContext(dbName);
        var loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<BankingAndReconciliationService>>();

        var service = new BankingAndReconciliationService(db, loggerMock.Object);
        return (service, db);
    }

    private static (FinancialStatementService service, VortexDbContext db) CreateFinancialService(string dbName)
    {
        var db = CreateInMemoryDbContext(dbName);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new Vortex.Infrastructure.Policies.FinancialStatementDefaultPolicy();
        policyMock.Setup(p => p.GetPolicy<IFinancialStatementPolicy>(It.IsAny<int>())).Returns(defaultPolicy);

        var v1 = new Mock<FluentValidation.IValidator<CreateFinancialStatementConfigurationCommand>>();
        var v2 = new Mock<FluentValidation.IValidator<UpdateCompanyAccountingParameterCommand>>();
        var v3 = new Mock<FluentValidation.IValidator<CloseAccountingPeriodCommand>>();
        var v4 = new Mock<FluentValidation.IValidator<GenerateFinancialStatementReportQuery>>();
        var v5 = new Mock<FluentValidation.IValidator<TransferPolicyDetailMovementCommand>>();

        var service = new FinancialStatementService(db, policyMock.Object, v1.Object, v2.Object, v3.Object, v4.Object, v5.Object);
        return (service, db);
    }

    // ==========================================
    // abcBalanceGeneral.aspx.cs Parity Tests
    // ==========================================

    [Fact]
    public async Task SaveGeneralBalanceItem_WhenTypeOrNameMissing_ReturnsExactLegacyError()
    {
        var (service, _) = CreateFinancialService(nameof(SaveGeneralBalanceItem_WhenTypeOrNameMissing_ReturnsExactLegacyError));

        var cmdNoName = new SaveGeneralBalanceItemCommand(
            Id: null,
            Name: "",
            Group1: "ACTIVOS",
            Group2: "Activos Circulantes",
            Group3: "",
            SumaResta: 1
        );

        var resultNoName = await service.SaveGeneralBalanceItemAsync(companyId: 1, cmdNoName, "user_test");

        resultNoName.IsSuccess.Should().BeFalse();
        resultNoName.Error.Should().Be("Es necesario guardar el Tipo y Nombre");

        var cmdNoType = new SaveGeneralBalanceItemCommand(
            Id: null,
            Name: "Bancos e Inversiones",
            Group1: "",
            Group2: "Activos Circulantes",
            Group3: "",
            SumaResta: 1
        );

        var resultNoType = await service.SaveGeneralBalanceItemAsync(companyId: 1, cmdNoType, "user_test");

        resultNoType.IsSuccess.Should().BeFalse();
        resultNoType.Error.Should().Be("Es necesario guardar el Tipo y Nombre");
    }

    [Fact]
    public async Task SaveGeneralBalanceItem_WhenValid_CreatesAndFiltersByGroup1()
    {
        var (service, db) = CreateFinancialService(nameof(SaveGeneralBalanceItem_WhenValid_CreatesAndFiltersByGroup1));

        var cmdActivo = new SaveGeneralBalanceItemCommand(
            Id: null,
            Name: "Caja y Bancos",
            Group1: "ACTIVOS",
            Group2: "Activos Circulantes",
            Group3: "Disponible",
            SumaResta: 1,
            Order: 10
        );

        var cmdPasivo = new SaveGeneralBalanceItemCommand(
            Id: null,
            Name: "Proveedores Nacionales",
            Group1: "PASIVO Y CAPITAL",
            Group2: "Pasivo",
            Group3: "Corto Plazo",
            SumaResta: -1,
            Order: 20
        );

        var resActivo = await service.SaveGeneralBalanceItemAsync(companyId: 1, cmdActivo, "contador1");
        var resPasivo = await service.SaveGeneralBalanceItemAsync(companyId: 1, cmdPasivo, "contador1");

        resActivo.IsSuccess.Should().BeTrue();
        resActivo.Value!.Name.Should().Be("Caja y Bancos");
        resActivo.Value.SumaResta.Should().Be(1);

        resPasivo.IsSuccess.Should().BeTrue();
        resPasivo.Value!.Name.Should().Be("Proveedores Nacionales");
        resPasivo.Value.SumaResta.Should().Be(-1);

        var activosOnly = await service.GetGeneralBalanceItemsAsync(companyId: 1, group1: "ACTIVOS");
        activosOnly.IsSuccess.Should().BeTrue();
        activosOnly.Value.Should().ContainSingle(x => x.Name == "Caja y Bancos");
        activosOnly.Value.Should().NotContain(x => x.Name == "Proveedores Nacionales");

        var pasivosOnly = await service.GetGeneralBalanceItemsAsync(companyId: 1, group1: "PASIVO Y CAPITAL");
        pasivosOnly.IsSuccess.Should().BeTrue();
        pasivosOnly.Value.Should().ContainSingle(x => x.Name == "Proveedores Nacionales");
    }

    [Fact]
    public async Task DeleteGeneralBalanceItem_PerformsSafeSoftDelete()
    {
        var (service, db) = CreateFinancialService(nameof(DeleteGeneralBalanceItem_PerformsSafeSoftDelete));

        var cmd = new SaveGeneralBalanceItemCommand(
            Id: null,
            Name: "Cuentas por Cobrar Clientes",
            Group1: "ACTIVOS",
            Group2: "Activos Circulantes",
            Group3: "",
            SumaResta: 1
        );

        var created = await service.SaveGeneralBalanceItemAsync(companyId: 1, cmd, "admin");
        created.IsSuccess.Should().BeTrue();

        var deleteResult = await service.DeleteGeneralBalanceItemAsync(created.Value!.Id, "admin_del");
        deleteResult.IsSuccess.Should().BeTrue();

        var entity = await db.GeneralBalanceAccountItems.IgnoreQueryFilters().FirstAsync(x => x.Id == created.Value.Id);
        entity.IsDeleted.Should().BeTrue();
        entity.DeletedBy.Should().Be("admin_del");
    }

    // ==========================================
    // abcBancos.aspx.cs Parity Tests
    // ==========================================

    [Fact]
    public async Task GetBankingInstitutionById_ReturnsCorrectInstitutionDetails()
    {
        var (service, db) = CreateBankingService(nameof(GetBankingInstitutionById_ReturnsCorrectInstitutionDetails));

        var bank = new BankingInstitution
        {
            CompanyId = 1,
            BankCode = "002",
            Name = "BANAMEX",
            BusinessName = "BANCO NACIONAL DE MEXICO S.A.",
            Rfc = "BNM840515VB1",
            TaxName = "BANAMEX INSTITUCION DE BANCA MULTIPLE",
            FiscalCodeXml = "002",
            Comments = "Banco principal de nómina y tesorería",
            Status = "ACTIVO"
        };
        db.BankingInstitutions.Add(bank);
        await db.SaveChangesAsync();

        var result = await service.GetBankingInstitutionByIdAsync(companyId: 1, bank.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("BANAMEX");
        result.Value.BankCode.Should().Be("002");
        result.Value.Rfc.Should().Be("BNM840515VB1");
    }

    [Fact]
    public async Task DeleteBankingInstitution_WhenHasActiveAccounts_RejectsWithLegacyError()
    {
        var (service, db) = CreateBankingService(nameof(DeleteBankingInstitution_WhenHasActiveAccounts_RejectsWithLegacyError));

        var bank = new BankingInstitution
        {
            CompanyId = 1,
            BankCode = "012",
            Name = "BBVA",
            BusinessName = "BBVA MEXICO S.A.",
            Rfc = "BBA830831LJ2",
            Status = "ACTIVO"
        };
        db.BankingInstitutions.Add(bank);
        await db.SaveChangesAsync();

        var account = new CompanyBankAccount
        {
            CompanyId = 1,
            BankId = bank.Id,
            AccountNumber = "0123456789",
            Clabe = "012180001234567890",
            Currency = "MXN",
            Alias = "BBVA Operativa",
            Status = "ACTIVA"
        };
        db.CompanyBankAccounts.Add(account);
        await db.SaveChangesAsync();

        var deleteResult = await service.DeleteBankingInstitutionAsync(companyId: 1, bank.Id, "admin");

        deleteResult.IsSuccess.Should().BeFalse();
        deleteResult.Error.Should().Be("No tiene permisos para modificar este registro.");

        var bankInDb = await db.BankingInstitutions.FindAsync(bank.Id);
        bankInDb!.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteBankingInstitution_WhenNoActiveAccounts_SoftDeletesCorrectly()
    {
        var (service, db) = CreateBankingService(nameof(DeleteBankingInstitution_WhenNoActiveAccounts_SoftDeletesCorrectly));

        var bank = new BankingInstitution
        {
            CompanyId = 1,
            BankCode = "014",
            Name = "SANTANDER",
            BusinessName = "BANCO SANTANDER MEXICO S.A.",
            Rfc = "BSM970519DU8",
            Status = "ACTIVO"
        };
        db.BankingInstitutions.Add(bank);
        await db.SaveChangesAsync();

        var deleteResult = await service.DeleteBankingInstitutionAsync(companyId: 1, bank.Id, "tesorero");

        deleteResult.IsSuccess.Should().BeTrue();

        var bankInDb = await db.BankingInstitutions.IgnoreQueryFilters().FirstAsync(x => x.Id == bank.Id);
        bankInDb.IsDeleted.Should().BeTrue();
        bankInDb.DeletedBy.Should().Be("tesorero");
    }

    // ==========================================
    // abcBases.aspx.cs Parity Tests
    // ==========================================

    [Fact]
    public async Task CreateOperatingBase_WithAllFields_CreatesSuccessfully()
    {
        var (service, db) = CreateGovernanceService(nameof(CreateOperatingBase_WithAllFields_CreatesSuccessfully));

        var request = new CreateOperatingBaseRequest(
            Code: "BASE-MTY",
            Name: "Terminal Monterrey Norte",
            Address: "Carretera a Laredo Km 21.5",
            LocationCity: "General Escobedo",
            State: "Nuevo León",
            RadiusKm: 50.0m,
            IsRegionalHub: true,
            AccountingPrefix: "010-MTY",
            Order: 1,
            LocalityId: 101,
            StateId: 19,
            ClientId: 500,
            ClientName: "Logística Industrial del Norte",
            Latitude: 25.7925m,
            Longitude: -100.3167m,
            CountryId: 1,
            CountryName: "México"
        );

        var result = await service.CreateOperatingBaseAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be("BASE-MTY");
        result.Value.Name.Should().Be("Terminal Monterrey Norte");
        result.Value.Order.Should().Be(1);
        result.Value.Latitude.Should().Be(25.7925m);
        result.Value.Longitude.Should().Be(-100.3167m);
        result.Value.CountryName.Should().Be("México");
    }

    [Fact]
    public async Task CreateOperatingBase_DuplicateCode_RejectsWithDuplicateMessage()
    {
        var (service, _) = CreateGovernanceService(nameof(CreateOperatingBase_DuplicateCode_RejectsWithDuplicateMessage));

        var req1 = new CreateOperatingBaseRequest(
            Code: "BASE-NLD",
            Name: "Terminal Nuevo Laredo",
            Address: "Puente III Km 8",
            LocationCity: "Nuevo Laredo",
            State: "Tamaulipas",
            RadiusKm: 25.0m,
            IsRegionalHub: false,
            AccountingPrefix: "020-NLD"
        );

        var res1 = await service.CreateOperatingBaseAsync(req1);
        res1.IsSuccess.Should().BeTrue();

        var resDuplicate = await service.CreateOperatingBaseAsync(req1);
        resDuplicate.IsSuccess.Should().BeFalse();
        resDuplicate.Error.Should().Contain("Ya existe una terminal o base operativa con el código BASE-NLD");
    }

    [Fact]
    public async Task UpdateAndDeleteOperatingBase_UpdatesAndSoftDeletesSafely()
    {
        var (service, db) = CreateGovernanceService(nameof(UpdateAndDeleteOperatingBase_UpdatesAndSoftDeletesSafely));

        var createReq = new CreateOperatingBaseRequest(
            Code: "BASE-QRO",
            Name: "Terminal Querétaro",
            Address: "Parque Industrial El Marqués",
            LocationCity: "Querétaro",
            State: "Querétaro",
            RadiusKm: 30.0m,
            IsRegionalHub: false,
            AccountingPrefix: "030-QRO"
        );

        var created = await service.CreateOperatingBaseAsync(createReq);
        created.IsSuccess.Should().BeTrue();

        var updateReq = new UpdateOperatingBaseRequest(
            Code: "BASE-QRO",
            Name: "Terminal Querétaro Hub Centro",
            Address: "Parque Industrial El Marqués Lote 4",
            LocationCity: "Querétaro",
            State: "Querétaro",
            RadiusKm: 45.0m,
            IsRegionalHub: true,
            AccountingPrefix: "030-QRO",
            Status: "ACTIVO",
            Order: 3,
            Latitude: 20.5888m,
            Longitude: -100.3899m
        );

        var updated = await service.UpdateOperatingBaseAsync(created.Value!.Id, updateReq);
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Name.Should().Be("Terminal Querétaro Hub Centro");
        updated.Value.IsRegionalHub.Should().BeTrue();
        updated.Value.Latitude.Should().Be(20.5888m);

        var deleteResult = await service.DeleteOperatingBaseAsync(created.Value.Id, "admin_bases");
        deleteResult.IsSuccess.Should().BeTrue();

        var entity = await db.OperatingBases.IgnoreQueryFilters().FirstAsync(x => x.Id == created.Value.Id);
        entity.IsDeleted.Should().BeTrue();
        entity.DeletedBy.Should().Be("admin_bases");
    }
}
