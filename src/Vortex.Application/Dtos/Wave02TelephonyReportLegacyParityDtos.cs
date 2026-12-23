using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record TelephonyReportItemWave02Dto(
    int AssignmentId,
    string AssignmentFolio,
    int? EmployeeId,
    string EmployeeFullName,
    string SimChipPhoneNumber,
    string DeviceModelAndImei,
    string Brand,
    string Model,
    string Imei,
    string CorporateAccountNumber,
    bool IsParentAccount,
    string CarrierName,
    DateTime AssignmentDateUtc,
    string Status);

public sealed record TelephonyReportWave02Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<TelephonyReportItemWave02Dto> Items);
