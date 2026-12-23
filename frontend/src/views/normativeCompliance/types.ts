export type {
  NormativeComplianceSummaryDto,
  VehicleWeightAndDimensionAuditDto,
  CreateWeightDimensionAuditRequest,
  PhysicalMechanicalInspectionDto,
  CreateInspectionRequest,
  DriverElectronicLogRecordDto,
  RegisterDriverDutyStatusRequest,
  SctRegulatoryPermitDto,
  RegisterSctPermitRequest,
} from '../../types/modular-engine';

export interface NormativeComplianceViewProps {
  companyId?: number;
}
