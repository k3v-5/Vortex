using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FleetMaster.Dtos;

public record TollDisputeClaimRowWave07Dto(
    int ClaimId,
    string ClaimFolio,
    string TagNumber,
    string DisputeReason,
    decimal ClaimAmount,
    string ClaimStatus);

public record UpsertTollDisputeWave07Request(
    int? ClaimId,
    string TagNumber,
    string DisputeReason,
    decimal ClaimAmount,
    bool CancelDispute = false);

public record UnitDocAttachmentRowWave07Dto(
    int AttachmentId,
    int UnitId,
    string DocumentCategory,
    string FileName,
    string? FileUrl,
    bool IsActive);

public record AttachOrDeleteUnitDocWave07Request(
    int? AttachmentId,
    int UnitId,
    string DocumentCategory,
    string FileName,
    string? FileUrl,
    bool Delete = false);

public record AddLocalityPostalCodeWave07Request(
    int LocalityId,
    string PostalCode,
    int? MunicipalityId,
    string? MunicipalityName);

public record ToggleMenuOrReportAccessWave07Request(
    string TargetKind,
    int TargetId,
    bool IsActive);

public record AssignOrDismountTireWave07Request(
    int TireAssetId,
    string TireCode,
    int UnitId,
    string PositionCode,
    decimal MountTreadDepthMm,
    bool Dismount = false);

public record ToggleUnitMaintenanceRelationWave07Request(
    string RelationKind,
    int UnitId,
    int ReferenceId,
    string? Description,
    bool Unlink = false);
