using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01100MasterAndRequisitionParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    [Fact]
    public async Task L482_AbcSubLineasDeNegocio_Should_ValidateForm_InsertUpdateAndSoftDelete()
    {
        using var db = CreateDb("D01100_SubLines");
        const int cid = 51;
        var shareholder = new CorporateShareholder
        {
            CompanyId = cid,
            FullName = "TRANSPORTES DEL NORTE LOGISTICA",
            Rfc = "TDN900101AAA",
            PostalCode = "64000",
            ShareholdingPercentage = 100m,
            SharesCount = 100,
            VotingPowerPercentage = 100m,
            Status = "ACTIVO"
        };
        db.CorporateShareholders.Add(shareholder);
        await db.SaveChangesAsync();

        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.SetupGet(x => x.CurrentCompanyId).Returns(cid);
        tenantCtx.SetupGet(x => x.CurrentUser).Returns("ADMIN51");
        var policyMock = new Mock<ITenantPolicyProvider>();

        var service = new TelecomMobileDeviceService(
            db,
            tenantCtx.Object,
            policyMock.Object,
            Mock.Of<IValidator<CreateOrUpdateTelecomAccountPayload>>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomDataPlanPayload>>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomMobileDevicePayload>>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomSimCardPayload>>(),
            Mock.Of<IValidator<AssignTelecomTerminalPayload>>(),
            Mock.Of<IValidator<ReturnTelecomTerminalPayload>>(),
            Mock.Of<IValidator<ConfigureTelecomMobileAppAccessPayload>>());

        var lineRes = await service.SaveBusinessLineLegacyAsync(
            cid,
            new SaveBusinessLineLegacyRequest(null, cid, shareholder.Id, "DEDICADOS", "LIN-DED", "CC-01", "ADMIN51"),
            "ADMIN51");
        lineRes.IsSuccess.Should().BeTrue();

        var validator = new SaveBusinessSubLineLegacyRequestValidator();
        var badMissing = await validator.ValidateAsync(new SaveBusinessSubLineLegacyRequest(null, cid, 0, lineRes.Value!.Id, "   ", "ADMIN51"));
        badMissing.IsValid.Should().BeFalse();
        badMissing.Errors.Should().Contain(e => e.ErrorMessage == "Llena el formulario completo!");

        var badTooLong = await validator.ValidateAsync(new SaveBusinessSubLineLegacyRequest(
            null, cid, shareholder.Id, lineRes.Value.Id, new string('X', 51), "ADMIN51"));
        badTooLong.IsValid.Should().BeFalse();

        var failMissing = await service.SaveBusinessSubLineLegacyAsync(
            cid,
            new SaveBusinessSubLineLegacyRequest(null, cid, shareholder.Id, 0, "SUBLINEA A", "ADMIN51"),
            "ADMIN51");
        failMissing.IsSuccess.Should().BeFalse();
        failMissing.Error.Should().Be("Llena el formulario completo!");

        var inserted = await service.SaveBusinessSubLineLegacyAsync(
            cid,
            new SaveBusinessSubLineLegacyRequest(null, cid, shareholder.Id, lineRes.Value.Id, "AUTOMOTRIZ JIT", "ADMIN51"),
            "ADMIN51");
        inserted.IsSuccess.Should().BeTrue();
        inserted.Value!.ActionResult.Should().Be(1);
        inserted.Value.Message.Should().Be("Sublinea Guardada exitosamente!");

        var updated = await service.SaveBusinessSubLineLegacyAsync(
            cid,
            new SaveBusinessSubLineLegacyRequest(inserted.Value.SubLine.Id, cid, shareholder.Id, lineRes.Value.Id, "AUTOMOTRIZ TIER 1", "ADMIN51"),
            "ADMIN51");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ActionResult.Should().Be(0);
        updated.Value.Message.Should().Be("Sublinea Actualizada exitosamente!");

        var catalog = await service.ListBusinessSubLinesLegacyAsync(cid);
        catalog.IsSuccess.Should().BeTrue();
        catalog.Value!.Owners.Should().ContainSingle(o => o.OwnerId == shareholder.Id);
        catalog.Value.BusinessLines.Should().ContainSingle(l => l.Id == lineRes.Value.Id);
        catalog.Value.SubLines.Should().ContainSingle(s => s.SubLineName == "AUTOMOTRIZ TIER 1");

        var deleted = await service.DeleteBusinessSubLineLegacyAsync(cid, inserted.Value.SubLine.Id, "ADMIN51");
        deleted.IsSuccess.Should().BeTrue();
        (await service.GetBusinessSubLineByIdLegacyAsync(cid, inserted.Value.SubLine.Id)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task L483_AbcSucursalesBeneficiario_Should_NormalizeMexico_GuardDuplicateAccounts_AndSupportCrud()
    {
        using var db = CreateDb("D01100_Branches");
        const int cid = 52;
        var beneficiary = new BeneficiaryMaster
        {
            CompanyId = cid,
            BeneficiaryCode = "BEN-052",
            LegalName = "REFACCIONES INDUSTRIALES SA",
            CommercialName = "REFIND",
            TaxId = "RIN920202BBB",
            Status = "ACTIVO"
        };
        var country = new CountryRecord { CompanyId = cid, Code = "MEX", Iso2Code = "MX", Name = "MÉXICO", IsActive = true };
        var acct1 = new AccountingAccount { CompanyId = cid, AccountNumber = "2101-01-001", AccountName = "PROVEEDORES NACIONALES", Currency = "MXN", Status = "ACTIVA" };
        var acct2 = new AccountingAccount { CompanyId = cid, AccountNumber = "2101-02-001", AccountName = "PROVEEDORES EXTRANJEROS", Currency = "USD", Status = "ACTIVA" };
        var acctType = new AccountingAccountCatalogTypeItem { CompanyId = cid, CatalogGroup = "BENEFICIARIO", Code = "PROV", Name = "PROVEEDOR", Status = "ACTIVO" };
        db.BeneficiaryMasters.Add(beneficiary);
        db.Countries.Add(country);
        db.AccountingAccounts.AddRange(acct1, acct2);
        db.AccountingAccountCatalogTypeItems.Add(acctType);
        await db.SaveChangesAsync();

        var service = new BeneficiaryMasterService(db, Mock.Of<ITenantPolicyProvider>());

        var catalogs = await service.GetBeneficiaryBranchCatalogsLegacyAsync(cid);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.Beneficiaries.Should().Contain(b => b.Id == beneficiary.Id);
        catalogs.Value.Countries.Should().Contain(c => c.Code == "MEX");
        catalogs.Value.Currencies.Should().NotBeEmpty();

        var savedBranch = await service.SaveBeneficiaryBranchLegacyAsync(
            cid,
            new SaveBeneficiaryBranchLegacyRequest(
                null, cid, beneficiary.Id, "MTY-01", "  sucursal apodaca ", "RIN920202BBB", "MÉXICO",
                "nuevo leon", "apodaca", "apodaca", "centro", "av concordia", "100", "A", "66600",
                "8110002000", "mt@refind.mx", true, "CAPTURA52"),
            "CAPTURA52");

        savedBranch.IsSuccess.Should().BeTrue();
        savedBranch.Value!.BranchName.Should().Be("SUCURSAL APODACA");
        savedBranch.Value.Country.Should().Be("MEXICO");

        var acctCreated = await service.SaveBranchAccountingAccountLegacyAsync(
            cid,
            new SaveBeneficiaryBranchAccountingAccountLegacyRequest(null, cid, savedBranch.Value.Id, acct1.Id, acctType.Id, null, "MXN", "CAPTURA52"),
            "CAPTURA52");
        acctCreated.IsSuccess.Should().BeTrue();
        acctCreated.Value!.ActionResult.Should().BeGreaterThan(1);

        var dupAcct = await service.SaveBranchAccountingAccountLegacyAsync(
            cid,
            new SaveBeneficiaryBranchAccountingAccountLegacyRequest(null, cid, savedBranch.Value.Id, acct2.Id, acctType.Id, null, "MXN", "CAPTURA52"),
            "CAPTURA52");
        dupAcct.IsSuccess.Should().BeFalse();
        dupAcct.Error.Should().Be("Cuenta Existente");
        dupAcct.ErrorCode.Should().Be("-2");

        var acctUpdated = await service.SaveBranchAccountingAccountLegacyAsync(
            cid,
            new SaveBeneficiaryBranchAccountingAccountLegacyRequest(acctCreated.Value.Account.Id, cid, savedBranch.Value.Id, acct2.Id, acctType.Id, null, "USD", "CAPTURA52"),
            "CAPTURA52");
        acctUpdated.IsSuccess.Should().BeTrue();
        acctUpdated.Value!.ActionResult.Should().Be(2);
        acctUpdated.Value.Account.Currency.Should().Be("USD");

        var fetched = await service.GetBeneficiaryBranchLegacyByIdAsync(cid, savedBranch.Value.Id);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.AccountingAccounts.Should().ContainSingle(a => a.Id == acctCreated.Value.Account.Id);

        (await service.DeleteBranchAccountingAccountLegacyAsync(cid, acctCreated.Value.Account.Id, "CAPTURA52")).IsSuccess.Should().BeTrue();
        (await service.DeleteBeneficiaryBranchLegacyAsync(cid, savedBranch.Value.Id, "CAPTURA52")).IsSuccess.Should().BeTrue();
        (await service.GetBeneficiaryBranchLegacyByIdAsync(cid, savedBranch.Value.Id)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task L484_AbcSurtirRequisicion_Should_EnforceStockSerialStagingAuthorizationCancelAndStatusSync()
    {
        using var db = CreateDb("D01100_RequisitionFulfillment");
        const int cid = 53;
        var wh1 = new WarehouseMaster { CompanyId = cid, WarehouseCode = "ALM-CEN", Name = "Almacen Central", IsActive = true };
        var wh2 = new WarehouseMaster { CompanyId = cid, WarehouseCode = "ALM-SUR", Name = "Almacen Sur", IsActive = true };
        db.WarehouseMasters.AddRange(wh1, wh2);
        await db.SaveChangesAsync();

        var partNormal = new WarehousePartItem
        {
            CompanyId = cid,
            WarehouseId = (int)wh2.Id,
            WarehouseCode = wh2.WarehouseCode,
            PartNumber = "FIL-001",
            Description = "FILTRO ACEITE MOTOR",
            CurrentStock = 10m,
            AverageUnitCost = 150m,
            RequiresSerialNumberTracking = false
        };
        var partSerial = new WarehousePartItem
        {
            CompanyId = cid,
            WarehouseId = (int)wh1.Id,
            WarehouseCode = wh1.WarehouseCode,
            PartNumber = "ALT-900",
            Description = "ALTERNADOR 24V",
            CurrentStock = 5m,
            AverageUnitCost = 2800m,
            RequiresSerialNumberTracking = true
        };
        db.WarehousePartItems.AddRange(partNormal, partSerial);
        await db.SaveChangesAsync();

        var req = new SupplyRequisition
        {
            CompanyId = cid,
            RequisitionFolio = "REQ-053-0001",
            RequestedByWorkerId = 1,
            RequestedByWorkerName = "MECANICO TURNO 1",
            RequiredDate = DateTime.UtcNow.AddDays(1),
            Status = "SOLICITADA",
            Justification = "MANTENIMIENTO PREVENTIVO"
        };
        db.SupplyRequisitions.Add(req);
        await db.SaveChangesAsync();

        var item1 = new SupplyRequisitionItem
        {
            CompanyId = cid,
            RequisitionId = req.Id,
            SupplyItemId = partNormal.Id,
            SupplyItemCode = partNormal.PartNumber,
            SupplyItemName = partNormal.Description,
            QuantityRequested = 4m,
            QuantityDispensed = 0m,
            EstimatedUnitPrice = 150m,
            Status = "PENDIENTE"
        };
        var item2 = new SupplyRequisitionItem
        {
            CompanyId = cid,
            RequisitionId = req.Id,
            SupplyItemId = partSerial.Id,
            SupplyItemCode = partSerial.PartNumber,
            SupplyItemName = partSerial.Description,
            QuantityRequested = 2m,
            QuantityDispensed = 0m,
            EstimatedUnitPrice = 2800m,
            Status = "PENDIENTE"
        };
        db.SupplyRequisitionItems.AddRange(item1, item2);
        await db.SaveChangesAsync();

        db.SupplyRequisitionItemLegacyExtensions.AddRange(
            new SupplyRequisitionItemLegacyExtension { CompanyId = cid, SupplyRequisitionItemId = item1.Id, WarehouseId = wh1.Id, WarehouseName = wh1.Name, UnitOfMeasureName = "PZA" },
            new SupplyRequisitionItemLegacyExtension { CompanyId = cid, SupplyRequisitionItemId = item2.Id, WarehouseId = wh1.Id, WarehouseName = wh1.Name, UnitOfMeasureName = "PZA" });
        await db.SaveChangesAsync();

        var service = new ProcurementSupplierService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<ProcurementSupplierService>.Instance);

        var authRes = await service.AuthorizeRequisitionItemFulfillmentLegacyAsync(
            cid, new AuthorizeRequisitionItemFulfillmentRequest(cid, item1.Id, "AUTORIZADO POR SUPERVISOR", "SUP53"), "SUP53");
        authRes.IsSuccess.Should().BeTrue();
        authRes.Value!.Status.Should().Be("AUTORIZADO");

        var exceedRes = await service.DispatchRequisitionItemLegacyAsync(
            cid, new DispatchRequisitionItemRequest(cid, req.Id, item1.Id, wh2.Id, 6m, null, null, null, "ALM53"), "ALM53");
        exceedRes.IsSuccess.Should().BeFalse();
        exceedRes.Error.Should().Be("La Cantidad a Surtir Excede la Cantidad Solicitada o en Existencia.");

        var partialRes = await service.DispatchRequisitionItemLegacyAsync(
            cid, new DispatchRequisitionItemRequest(cid, req.Id, item1.Id, wh2.Id, 3m, null, null, "Salida parcial", "ALM53"), "ALM53");
        partialRes.IsSuccess.Should().BeTrue();
        partialRes.Value!.RequiresSerialCapture.Should().BeFalse();
        partialRes.Value.Detail!.Status.Should().Be("PARCIALMENTE_SURTIDA");
        partialRes.Value.Detail.Items.First(i => i.Id == item1.Id).WarehouseId.Should().Be(wh2.Id);
        (await db.WarehousePartItems.AsNoTracking().FirstAsync(p => p.Id == partNormal.Id)).CurrentStock.Should().Be(7m);
        db.WarehouseStockMovements.Count(m => m.CompanyId == cid && m.PartItemId == partNormal.Id && m.MovementType == "OUT_REQUISITION").Should().Be(1);

        var blockedCancel = await service.CancelRequisitionItemFulfillmentLegacyAsync(cid, item1.Id, "Intento cancelar", "SUP53");
        blockedCancel.IsSuccess.Should().BeFalse();

        var finishItem1 = await service.DispatchRequisitionItemLegacyAsync(
            cid, new DispatchRequisitionItemRequest(cid, req.Id, item1.Id, wh2.Id, 1m, null, null, "Completa partida 1", "ALM53"), "ALM53");
        finishItem1.IsSuccess.Should().BeTrue();

        var serialPrompt = await service.DispatchRequisitionItemLegacyAsync(
            cid, new DispatchRequisitionItemRequest(cid, req.Id, item2.Id, wh1.Id, 2m, null, null, "Requiere series", "ALM53"), "ALM53");
        serialPrompt.IsSuccess.Should().BeTrue();
        serialPrompt.Value!.RequiresSerialCapture.Should().BeTrue();
        serialPrompt.Value.StagingToken.Should().NotBeNullOrWhiteSpace();

        var dispatchSerial = await service.DispatchRequisitionItemLegacyAsync(
            cid, new DispatchRequisitionItemRequest(cid, req.Id, item2.Id, wh1.Id, 2m, serialPrompt.Value.StagingToken, "SER-001,SER-002", "Entregado con series", "ALM53"), "ALM53");
        dispatchSerial.IsSuccess.Should().BeTrue();
        dispatchSerial.Value!.RequiresSerialCapture.Should().BeFalse();
        dispatchSerial.Value.Dispatch!.SerialNumbersCsv.Should().Be("SER-001,SER-002");
        dispatchSerial.Value.Detail!.Status.Should().Be("SURTIDA");
        (await db.WarehousePartItems.AsNoTracking().FirstAsync(p => p.Id == partSerial.Id)).CurrentStock.Should().Be(3m);
        (await db.RequisitionFulfillmentStagingRecords.AsNoTracking().FirstAsync(s => s.StagingToken == serialPrompt.Value.StagingToken)).IsConsumed.Should().BeTrue();
    }
}
