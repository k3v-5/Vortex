using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0140ParityTests
{
    private static VortexDbContext CreateDb(string scope) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{scope}_{Guid.NewGuid()}")
            .Options);

    private static CarHaulerService CreateCarHaulerService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new CarHaulerService(
            db,
            pp.Object,
            new Mock<IValidator<CreateCarHaulerCarrierRequest>>().Object,
            new Mock<IValidator<CreateVehicleVinMasterRequest>>().Object,
            new Mock<IValidator<UpdateVinDealershipDestinationRequest>>().Object,
            new Mock<IValidator<BatchUpdateVinDealershipRequest>>().Object,
            new Mock<IValidator<CreateCarHaulerLoadingAssignmentRequest>>().Object,
            new Mock<IValidator<StowVinInCarrierRequest>>().Object,
            new Mock<IValidator<UnstowVinFromCarrierRequest>>().Object,
            new Mock<IValidator<CreateAiagDamageClaimRequest>>().Object,
            new Mock<IValidator<ApproveDamageClaimQualityRequest>>().Object,
            new Mock<IValidator<AssessDriverDamageLiabilityRequest>>().Object,
            new Mock<IValidator<CreateVinDeliveryPreManifestRequest>>().Object,
            new Mock<IValidator<CompleteVinDeliveryRequest>>().Object);
    }

    private static PayrollCompensationService CreatePayrollService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new PayrollCompensationService(
            db,
            pp.Object,
            NullLogger<PayrollCompensationService>.Instance);
    }

    [Fact]
    public async Task AbcDanos_ValidatesAndParsesDamageCodesAndEnforcesMutualExclusionAndDuplicateCheck()
    {
        using var db = CreateDb("AbcDanos");
        var service = CreateCarHaulerService(db);

        // 1. Missing repair cost when floor repair is checked
        var reqFloorMissingCost = new AddBitacoraVinDamagesRequest(
            CompanyId: 1,
            BitacoraId: 100,
            Vin: "VIN1234567890ABCD",
            DamageCodes: "11221",
            IsFloorRepair: true,
            RepairCost: 0m
        );
        var resFloor = await service.AddBitacoraVinDamagesAsync(reqFloorMissingCost);
        resFloor.IsSuccess.Should().BeFalse();
        resFloor.Error.Should().Be("¡Es necesario especificar el Costo de reparación!");

        // 2. Mutual exclusion between CargoOperador and ViaConvenio
        var reqBothCharges = new AddBitacoraVinDamagesRequest(
            CompanyId: 1,
            BitacoraId: 100,
            Vin: "VIN1234567890ABCD",
            DamageCodes: "11221",
            IsDriverCharge: true,
            IsAgreementCharge: true,
            ChargeAmount: 500m
        );
        var resBoth = await service.AddBitacoraVinDamagesAsync(reqBothCharges);
        resBoth.IsSuccess.Should().BeFalse();
        resBoth.Error.Should().Be("¡Favor de Especificar si es Con Cargo a Operador o es Cobro Vía Convenio!");

        // 3. Successful insertion with PE/TD/SD/LD extraction
        var reqSuccess = new AddBitacoraVinDamagesRequest(
            CompanyId: 1,
            BitacoraId: 100,
            Vin: "VIN1234567890ABCD",
            DamageCodes: "11223, 223345, BAD", // 2 valid (length 5 and 6), 1 bad length
            IsDriverCharge: true,
            ChargeAmount: 750m,
            DamageOrigin: "Operativo",
            User: "SUPERVISOR"
        );
        var resSuccess = await service.AddBitacoraVinDamagesAsync(reqSuccess);
        resSuccess.IsSuccess.Should().BeTrue();
        resSuccess.Value!.SuccessfulCount.Should().Be(2);
        resSuccess.Value.ErrorCount.Should().Be(1);
        resSuccess.Value.Message.Should().Be("Daños Correctos. (2). Daños Erróneos.(1)");

        // Verify PE/TD/SD/LD
        var damages = await service.GetBitacoraVinDamagesAsync(100, "VIN1234567890ABCD", 1);
        damages.Value.Should().HaveCount(2);
        var item5 = damages.Value!.Find(d => d.DamageCode == "11223")!;
        item5.PartCode.Should().Be("11");
        item5.DamageTypeCode.Should().Be("22");
        item5.SeverityCode.Should().Be("3");
        item5.SideCode.Should().Be("0");

        var item6 = damages.Value!.Find(d => d.DamageCode == "223345")!;
        item6.PartCode.Should().Be("22");
        item6.DamageTypeCode.Should().Be("33");
        item6.SeverityCode.Should().Be("4");
        item6.SideCode.Should().Be("5");

        // 4. Duplicate validation check
        var reqDuplicate = new AddBitacoraVinDamagesRequest(
            CompanyId: 1,
            BitacoraId: 100,
            Vin: "VIN1234567890ABCD",
            DamageCodes: "11223",
            IsDriverCharge: true,
            ChargeAmount: 750m
        );
        var resDup = await service.AddBitacoraVinDamagesAsync(reqDuplicate);
        resDup.IsSuccess.Should().BeFalse();
        resDup.Error.Should().Contain("El daño ya se encuentra 1 veces, Codigo 11223 favor de validar");

        // 5. Soft delete damage
        var delRes = await service.DeleteBitacoraVinDamageAsync(item5.Id, 1, "SUPERVISOR");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("El registro fue eliminado correctamente!.");

        // 6. Delete attachment
        var att = new BitacoraVinDamageAttachment
        {
            CompanyId = 1,
            Vin = "VIN1234567890ABCD",
            FileName = "foto.jpg",
            FileExtension = "jpg",
            FileUrl = "https://s3/foto.jpg",
            Status = "ACTIVO"
        };
        db.BitacoraVinDamageAttachments.Add(att);
        await db.SaveChangesAsync();

        var delAtt = await service.DeleteBitacoraVinDamageAttachmentAsync(att.Id, 1, "SUPERVISOR");
        delAtt.IsSuccess.Should().BeTrue();
        delAtt.Value.Should().Be($"El registro {att.Id} fue eliminado!.");

        // 7. Canonical origins
        var origins = await service.GetBitacoraVinDamageOriginsAsync();
        origins.Should().Contain(new[] { "Origen", "Operativo", "Vandalismo", "Robo de vin" });
    }

    [Fact]
    public async Task AbcDeducciones_EnforcesGlobalAndPercentageValidationAndSoftDelete()
    {
        using var db = CreateDb("AbcDeducciones");
        var service = CreatePayrollService(db);

        // 1. Missing amount when global is true
        var reqGlobalMissing = new SaveLegacyDeductionRequest(
            Id: null,
            CompanyId: 1,
            Code: "DED-01",
            Concept: "Cuota Sindical",
            IsFixed: true,
            IsGlobal: true,
            IsPercentage: false,
            AmountOrRate: 0m
        );
        var resGlobal = await service.SaveLegacyDeductionAsync(reqGlobalMissing);
        resGlobal.IsSuccess.Should().BeFalse();
        resGlobal.Error.Should().Be("Falta Monto / Porcentaje");

        // 2. Percentage out of range
        var reqInvalidPct = new SaveLegacyDeductionRequest(
            Id: null,
            CompanyId: 1,
            Code: "DED-02",
            Concept: "Ahorro",
            IsFixed: false,
            IsGlobal: true,
            IsPercentage: true,
            AmountOrRate: 150m
        );
        var resPct = await service.SaveLegacyDeductionAsync(reqInvalidPct);
        resPct.IsSuccess.Should().BeFalse();
        resPct.Error.Should().Be("Porcentaje no valido.");

        // 3. Valid deduction creation
        var reqValid = new SaveLegacyDeductionRequest(
            Id: null,
            CompanyId: 1,
            Code: "DED-03",
            Concept: "Fondo de Ahorro",
            IsFixed: false,
            IsGlobal: true,
            IsPercentage: true,
            AmountOrRate: 5.0m
        );
        var resValid = await service.SaveLegacyDeductionAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.Id.Should().BeGreaterThan(0);
        resValid.Value.Concept.Should().Be("Fondo de Ahorro");

        // 4. Soft delete
        var delRes = await service.DeleteLegacyDeductionAsync(resValid.Value.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task AbcDeduccionesGrupo_EnforcesRequiredFieldsAndUppercaseGroupName()
    {
        using var db = CreateDb("AbcDeduccionesGrupo");
        var service = CreatePayrollService(db);

        // 1. Missing group name
        var reqMissingName = new SaveDeductionGroupRequest(
            Id: null,
            CompanyId: 1,
            GroupName: "",
            SortOrder: 1
        );
        var resName = await service.SaveDeductionGroupAsync(reqMissingName);
        resName.IsSuccess.Should().BeFalse();
        resName.Error.Should().Be("Concepto del Grupo Requerido");

        // 2. Valid save converts to uppercase
        var reqValid = new SaveDeductionGroupRequest(
            Id: null,
            CompanyId: 1,
            GroupName: "prestamos de caja",
            SortOrder: 10
        );
        var resValid = await service.SaveDeductionGroupAsync(reqValid);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.GroupName.Should().Be("PRESTAMOS DE CAJA");

        // 3. Delete group
        var delRes = await service.DeleteDeductionGroupAsync(resValid.Value.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($"Grupo de Deducciones Eliminado {resValid.Value.Id}");
    }

    [Fact]
    public async Task AbcDeduccionesPorcentajeGrupo_Enforces100PercentCumulativeCap()
    {
        using var db = CreateDb("AbcDeduccionesPorcentajeGrupo");
        var service = CreatePayrollService(db);

        var grp = new PayrollDeductionGroupCatalog
        {
            CompanyId = 1,
            GroupName = "PRESTAMOS",
            SortOrder = 1,
            Status = "ACTIVO"
        };
        db.PayrollDeductionGroupCatalogs.Add(grp);
        await db.SaveChangesAsync();

        // 1. Add first 60%
        var res1 = await service.SaveGroupPercentageAsync(new SaveGroupPercentageRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            Percentage: 60m,
            SortOrder: 1
        ));
        res1.IsSuccess.Should().BeTrue();

        // 2. Attempt to add 50% (exceeds 100%)
        var resExceed = await service.SaveGroupPercentageAsync(new SaveGroupPercentageRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            Percentage: 50m,
            SortOrder: 2
        ));
        resExceed.IsSuccess.Should().BeFalse();
        resExceed.Error.Should().Be("Favor de revisar el Porcentaje No Puede ser Mayor a 100% ");

        // 3. Add 40% (total 100%)
        var res2 = await service.SaveGroupPercentageAsync(new SaveGroupPercentageRequest(
            Id: null,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            Percentage: 40m,
            SortOrder: 2
        ));
        res2.IsSuccess.Should().BeTrue();

        // 4. Update second rule to 45% (exceeds 100% on update)
        var resUpdateExceed = await service.SaveGroupPercentageAsync(new SaveGroupPercentageRequest(
            Id: res2.Value!.Id,
            CompanyId: 1,
            DeductionGroupId: grp.Id,
            Percentage: 45m,
            SortOrder: 2
        ));
        resUpdateExceed.IsSuccess.Should().BeFalse();
        resUpdateExceed.Error.Should().Be("Favor de Revisar el Porcentaje Excede el 100% ");

        // 5. Delete group percentage
        var delRes = await service.DeleteGroupPercentageAsync(res2.Value.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Porcentaje de Grupo {res2.Value.Id} Eliminado.");
    }

    [Fact]
    public async Task AbcDeduccionesPorcentajeGrupoOper_EnforcesOperatorExistenceAnd100PercentCap()
    {
        using var db = CreateDb("AbcDeduccionesPorcentajeGrupoOper");
        var service = CreatePayrollService(db);

        var emp = new Employee(
            1,
            1,
            "EMP-001",
            "Juan",
            null,
            "Perez",
            null,
            "PEJU850101AA1",
            "PEJU850101HDFRBN01",
            "OPERADOR",
            "juan@test.com",
            "5551234567",
            "ACTIVO");
        db.Employees.Add(emp);

        var grp = new PayrollDeductionGroupCatalog
        {
            CompanyId = 1,
            GroupName = "DESCUENTOS OPERADOR",
            SortOrder = 1,
            Status = "ACTIVO"
        };
        db.PayrollDeductionGroupCatalogs.Add(grp);
        await db.SaveChangesAsync();

        // 1. Operator belonging to different company or non-existent
        var resBadEmp = await service.SaveOperatorGroupPercentageAsync(new SaveOperatorGroupPercentageRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: 99999,
            DeductionGroupId: grp.Id,
            Percentage: 20m
        ));
        resBadEmp.IsSuccess.Should().BeFalse();
        resBadEmp.Error.Should().Be("El operador no existe o no pertenece a la empresa especificada.");

        // 2. Add first 70%
        var res1 = await service.SaveOperatorGroupPercentageAsync(new SaveOperatorGroupPercentageRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionGroupId: grp.Id,
            Percentage: 70m
        ));
        res1.IsSuccess.Should().BeTrue();

        // 3. Attempt to add 35% (total 105% > 100%)
        var resExceed = await service.SaveOperatorGroupPercentageAsync(new SaveOperatorGroupPercentageRequest(
            Id: null,
            CompanyId: 1,
            OperatorEmployeeId: emp.Id,
            DeductionGroupId: grp.Id,
            Percentage: 35m
        ));
        resExceed.IsSuccess.Should().BeFalse();
        resExceed.Error.Should().Be("Favor de Revisar el Porcentaje Excede el 100% ");

        // 4. Multi-tenant company isolation
        var listCompany2 = await service.GetOperatorGroupPercentagesAsync(2, emp.Id);
        listCompany2.Should().BeEmpty();

        // 5. Delete operator percentage
        var delRes = await service.DeleteOperatorGroupPercentageAsync(res1.Value!.Id, 1, "ADMIN");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be($" Porcentaje de Deduccion Operador {res1.Value.Id} Eliminado.");
    }
}
