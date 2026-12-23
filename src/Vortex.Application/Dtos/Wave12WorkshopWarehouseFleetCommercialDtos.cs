using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AssignWorkshopBaseStaffWave12Request(
    int CompanyId,
    int WorkOrderId,
    int TaskId,
    int MechanicEmployeeId,
    string MechanicFullName,
    bool IsRemove = false,
    string PerformedBy = "SYSTEM");

public record DecideWarehouseRequisitionLineWave12Request(
    int CompanyId,
    int RequisitionId,
    bool Approve,
    string Observations,
    string PerformedBy = "SYSTEM");

public record RegisterWarehouseProductOrSerialWave12Request(
    long CompanyId,
    long WarehouseStoreId,
    string ProductCode,
    string Description,
    decimal InitialStock,
    IReadOnlyList<string>? SerialNumbers = null,
    string PerformedBy = "SYSTEM");

public record ConfigurePartnerAgreementUnitsWave12Request(
    int CompanyId,
    int OwnerBeneficiaryId,
    IReadOnlyList<int> UnitIds,
    decimal CommissionOrRatePercent,
    string PerformedBy = "SYSTEM");

public record ClientDistributorLookupWave12Dto(
    int Id,
    int BeneficiaryId,
    string DistributorCode,
    string CommercialZone,
    decimal CommissionRatePercent);
