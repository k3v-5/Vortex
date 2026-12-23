using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record FleetAccessorySummaryDto(
    long Id,
    long CompanyId,
    string Code,
    string Name,
    FleetAccessoryCategory Category,
    string FamilyClassification,
    string SubClassification,
    bool IsLightOrElectrical,
    string DefaultLocation,
    int RequiredQuantityInspection,
    int InspectionOrder,
    bool IsMandatoryNom068,
    bool IsMandatoryCtpat,
    decimal EstimatedValueMxn,
    string Observations,
    FleetAccessoryStatus Status
);

public record CreateFleetAccessoryRequest(
    string Code,
    string Name,
    FleetAccessoryCategory Category,
    string FamilyClassification,
    string SubClassification,
    bool IsLightOrElectrical,
    string DefaultLocation,
    int RequiredQuantityInspection,
    int InspectionOrder,
    bool IsMandatoryNom068,
    bool IsMandatoryCtpat,
    decimal EstimatedValueMxn,
    string Observations
);

public class CreateFleetAccessoryValidator : AbstractValidator<CreateFleetAccessoryRequest>
{
    public CreateFleetAccessoryValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage("El código del accesorio es obligatorio.").MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre del accesorio es obligatorio.").MaximumLength(200);
        RuleFor(x => x.EstimatedValueMxn).GreaterThanOrEqualTo(0).WithMessage("El valor estimado debe ser mayor o igual a 0.");
        RuleFor(x => x.RequiredQuantityInspection).GreaterThanOrEqualTo(0).WithMessage("La cantidad requerida en inspección no puede ser negativa.");
    }
}

public record UpdateFleetAccessoryRequest(
    string Name,
    FleetAccessoryCategory Category,
    string FamilyClassification,
    string SubClassification,
    bool IsLightOrElectrical,
    string DefaultLocation,
    int RequiredQuantityInspection,
    int InspectionOrder,
    bool IsMandatoryNom068,
    bool IsMandatoryCtpat,
    decimal EstimatedValueMxn,
    string Observations,
    FleetAccessoryStatus Status
);

public class UpdateFleetAccessoryValidator : AbstractValidator<UpdateFleetAccessoryRequest>
{
    public UpdateFleetAccessoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre del accesorio es obligatorio.").MaximumLength(200);
        RuleFor(x => x.EstimatedValueMxn).GreaterThanOrEqualTo(0).WithMessage("El valor estimado debe ser mayor o igual a 0.");
        RuleFor(x => x.RequiredQuantityInspection).GreaterThanOrEqualTo(0).WithMessage("La cantidad requerida en inspección no puede ser negativa.");
    }
}

public record VehicleAccessoryAssignmentDto(
    long Id,
    long CompanyId,
    string Folio,
    long AccessoryId,
    string AccessoryCode,
    string AccessoryName,
    AccessoryAssignmentTargetType TargetType,
    long? VehicleUnitId,
    string VehicleEcoNumber,
    long? OperatorId,
    string OperatorName,
    long? CustodianEmployeeId,
    string CustodianEmployeeName,
    string SerialNumber,
    string BrandModel,
    DateTime MountingDateUtc,
    decimal InstalledKilometers,
    AccessoryPhysicalCondition PhysicalCondition,
    decimal AssignedQuantity,
    decimal AcquisitionCostMxn,
    DateTime? WarrantyExpirationUtc,
    AccessoryAssignmentStatus Status,
    string Notes
);

public record AssignAccessoryRequest(
    long AccessoryId,
    AccessoryAssignmentTargetType TargetType,
    long? VehicleUnitId,
    string? VehicleEcoNumber,
    long? OperatorId,
    string? OperatorName,
    long? CustodianEmployeeId,
    string? CustodianEmployeeName,
    string SerialNumber,
    string BrandModel,
    decimal InstalledKilometers,
    AccessoryPhysicalCondition PhysicalCondition,
    decimal AssignedQuantity,
    decimal AcquisitionCostMxn,
    DateTime? WarrantyExpirationUtc,
    string Notes
);

public class AssignAccessoryValidator : AbstractValidator<AssignAccessoryRequest>
{
    public AssignAccessoryValidator()
    {
        RuleFor(x => x.AccessoryId).GreaterThan(0).WithMessage("Debe seleccionar un accesorio válido.");
        RuleFor(x => x.AssignedQuantity).GreaterThan(0).WithMessage("La cantidad asignada debe ser mayor a 0.");
        RuleFor(x => x.AcquisitionCostMxn).GreaterThanOrEqualTo(0).WithMessage("El costo de adquisición no puede ser negativo.");
    }
}

public record TransferAccessoryRequest(
    long AssignmentId,
    AccessoryAssignmentTargetType NewTargetType,
    long? NewVehicleUnitId,
    string? NewVehicleEcoNumber,
    long? NewCustodianEmployeeId,
    string? NewCustodianEmployeeName,
    string Reason,
    string AuthorizedBy
);

public class TransferAccessoryValidator : AbstractValidator<TransferAccessoryRequest>
{
    public TransferAccessoryValidator()
    {
        RuleFor(x => x.AssignmentId).GreaterThan(0).WithMessage("El identificador de asignación es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("El motivo del traspaso es obligatorio.").MaximumLength(500);
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("El autorizador del traspaso es obligatorio.").MaximumLength(100);
    }
}

public record ReturnAccessoryRequest(
    long AssignmentId,
    string Reason,
    string ReceivedByWarehouseEmployee
);

public class ReturnAccessoryValidator : AbstractValidator<ReturnAccessoryRequest>
{
    public ReturnAccessoryValidator()
    {
        RuleFor(x => x.AssignmentId).GreaterThan(0).WithMessage("El identificador de asignación es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("El motivo de la devolución es obligatorio.");
        RuleFor(x => x.ReceivedByWarehouseEmployee).NotEmpty().WithMessage("El receptor en almacén es obligatorio.");
    }
}

public record AccessoryInspectionComplianceDto(
    long Id,
    long CompanyId,
    string InspectionFolio,
    long VehicleUnitId,
    string VehicleEcoNumber,
    string InspectionType,
    long AccessoryId,
    string AccessoryName,
    bool IsMandatory,
    bool IsPresent,
    bool IsCalibratedOrCompliant,
    bool HasDocumentationInCab,
    string DiscrepancyReason,
    long InspectorId,
    string InspectorName,
    DateTime InspectionDateUtc,
    string Status
);

public record RecordInspectionComplianceRequest(
    string InspectionFolio,
    long VehicleUnitId,
    string VehicleEcoNumber,
    string InspectionType,
    long AccessoryId,
    bool IsMandatory,
    bool IsPresent,
    bool IsCalibratedOrCompliant,
    bool HasDocumentationInCab,
    string DiscrepancyReason,
    long InspectorId,
    string InspectorName
);

public class RecordInspectionComplianceValidator : AbstractValidator<RecordInspectionComplianceRequest>
{
    public RecordInspectionComplianceValidator()
    {
        RuleFor(x => x.InspectionFolio).NotEmpty().WithMessage("El folio de inspección es obligatorio.");
        RuleFor(x => x.VehicleUnitId).GreaterThan(0).WithMessage("La unidad vehicular es obligatoria.");
        RuleFor(x => x.AccessoryId).GreaterThan(0).WithMessage("El accesorio inspeccionado es obligatorio.");
    }
}

public record AccessoryTransferLogDto(
    long Id,
    long CompanyId,
    string Folio,
    long AssignmentId,
    long AccessoryId,
    string AccessoryCode,
    AccessoryTransferType TransferType,
    AccessoryAssignmentTargetType OriginTargetType,
    string OriginIdentifier,
    AccessoryAssignmentTargetType DestinationTargetType,
    string DestinationIdentifier,
    string PreviousCustodianName,
    string NewCustodianName,
    string Reason,
    string AuthorizedBy,
    DateTime TransferDateUtc,
    string Status
);

public record AccessoryDashboardKpiDto(
    int TotalAccessoriesInCatalog,
    int ActiveAssignmentsCount,
    int InWarehouseAvailableCount,
    int DamagedOrPendingCalibrationCount,
    int Nom068NonCompliantUnitsCount,
    decimal TotalPatrimonialValueMxn
);

public record VehicleDispatchCheckResultDto(
    bool IsAllowed,
    string Reason,
    string VehicleEcoNumber,
    List<string> MissingMandatoryAccessories
);

public record EquipmentAssignmentConfigurationDto(
    long Id,
    long CompanyId,
    long AssignmentId,
    int WorkerId,
    string WorkerName,
    DateTime StartDate,
    string ScheduleType,
    string ScheduleValue,
    DateTime CreatedAtUtc
);

public record SaveEquipmentConfigurationRequest(
    long? Id,
    long AssignmentId,
    int WorkerId,
    string WorkerName,
    DateTime StartDate,
    string ScheduleType,
    string ScheduleValue
);


public record FleetAccessoryClassificationDto(
    long Id,
    long CompanyId,
    string ClassificationKind,
    string Name,
    bool IsActive,
    string Message
);

public record SaveFleetAccessoryClassificationRequest(
    long Id,
    string ClassificationKind,
    string Name,
    string? User
);

public class SaveFleetAccessoryClassificationRequestValidator : AbstractValidator<SaveFleetAccessoryClassificationRequest>
{
    public SaveFleetAccessoryClassificationRequestValidator()
    {
        RuleFor(x => x.ClassificationKind)
            .NotEmpty()
            .Must(k => k == "TIPO" || k == "SUBTIPO")
            .WithMessage("El tipo de clasificación debe ser TIPO o SUBTIPO.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("El campo Nombre es obligatorio.")
            .MaximumLength(150);
    }
}
