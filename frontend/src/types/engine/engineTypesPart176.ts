// Vortex ERP - Modular Engine Types Part 176
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ComputerAccessoryDto {
  id: number;
  companyId: number;
  accessoryType: string;
  brand: string;
  model: string;
  serialNumber: string;
  status: string;
  commercialValue: number;
  purchaseDate?: string | null;
  createdAtUtc: string;
}

export interface CreateComputerAccessoryRequest {
  accessoryType: string;
  brand: string;
  model: string;
  serialNumber: string;
  commercialValue: number;
  purchaseDate?: string | null;
}

export interface ComputerAssignmentDto {
  id: number;
  companyId: number;
  workerId: number;
  workerName: string;
  computerAssetId: number;
  assetSerialNumber: string;
  assetModel: string;
  assignmentDate: string;
  returnDate?: string | null;
  observations: string;
  isAssignedToThirdParty: boolean;
  thirdPartyName?: string | null;
  status: string;
  signedResponsibilityToken?: string | null;
  createdAtUtc: string;
}

export interface AssignComputerAssetRequest {
  workerId: number;
  workerName: string;
  computerAssetId: number;
  observations: string;
  isAssignedToThirdParty: boolean;
  thirdPartyName?: string | null;
  signedResponsibilityToken?: string | null;
}

export interface ReturnComputerAssetRequest {
  returnConditionNotes: string;
  assetStatusAfterReturn: string;
}

export interface ComputerTypeDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateComputerTypeRequest {
  code: string;
  description: string;
}

export interface VehicleTechAccessoryDto {
  id: number;
  companyId: number;
  unitId: number;
  unitCode: string;
  accessoryType: string;
  serialNumber: string;
  imeiOrMacAddress: string;
  installationDate: string;
  status: string;
  createdAtUtc: string;
}

export interface InstallVehicleTechAccessoryRequest {
  unitId: number;
  unitCode: string;
  accessoryType: string;
  serialNumber: string;
  imeiOrMacAddress: string;
}

export interface AssetInvoiceRecordDto {
  id: number;
  companyId: number;
  invoiceFolio: string;
  satCfdiUuid: string;
  vendorRfc: string;
  vendorName: string;
  totalAmountMxn: number;
  depreciationYears: number;
  acquisitionDate: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateAssetInvoiceRecordRequest {
  invoiceFolio: string;
  satCfdiUuid: string;
  vendorRfc: string;
  vendorName: string;
  totalAmountMxn: number;
  depreciationYears: number;
  acquisitionDate: string;
}

export interface DigitalFileVaultItemDto {
  id: number;
  companyId: number;
  originalFileName: string;
  fileExtension: string;
  mimeType: string;
  fileSizeBytes: number;
  sha256Checksum: string;
  documentPurpose: string;
  storagePathOrKey: string;
  uploadedBy: string;
  status: string;
  createdAtUtc: string;
}

export interface RegisterVaultFileRequest {
  originalFileName: string;
  fileExtension: string;
  mimeType: string;
  fileSizeBytes: number;
  sha256Checksum: string;
  documentPurpose: string;
  storagePathOrKey: string;
}

export interface SystemSecurityTokenDto {
  id: number;
  companyId: number;
  tokenKey: string;
  workerId: number;
  purpose: string;
  issuedAtUtc: string;
  expiresAtUtc: string;
  isRevoked: boolean;
  isExpired: boolean;
  hmacSignature: string;
  createdAtUtc: string;
}

export interface GenerateSecurityTokenRequest {
  workerId: number;
  purpose: string;
  expirationMinutesOverride?: number | null;
}

export interface ValidateSecurityTokenRequest {
  tokenKey: string;
  purpose: string;
}

export interface WorkforceAttendanceKpisDto {
  totalPendingOvertimeRequests: number;
  totalPendingOvertimeHours: number;
  activeHomeOfficeWorkersToday: number;
  workersOnTimeOffToday: number;
  totalBiometricPunchesToday: number;
  openOperationalIncidents: number;
  currentGeneralMinimumWageMxn: number;
  currentNorthernBorderWageMxn: number;
}

export interface OvertimeWorkDto {
  id: number;
  folio: string;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  shiftDate: string;
  hoursRequested: number;
  overtimeType: string;
  hourlyRateMxn: number;
  totalAmountMxn: number;
  reason: string;
  approvalStatus: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  rejectionReason?: string;
}

export interface CreateOvertimeRequest {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  shiftDate: string;
  hoursRequested: number;
  overtimeType: string;
  hourlyRateMxn: number;
  reason: string;
}

export interface AuthorizeOvertimeRequest {
  id: number;
  approvedBy: string;
  approved: boolean;
  rejectionReason?: string;
}

export interface TeleworkHomeOfficeDto {
  id: number;
  folio: string;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  workDate: string;
  reason: string;
  approvalStatus: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  ipAddress: string;
  hasSignedAgreement: boolean;
  deliverablesSummary?: string;
}

export interface CreateHomeOfficeRequest {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  workDate: string;
  reason: string;
  ipAddress: string;
  hasSignedAgreement: boolean;
  deliverablesSummary?: string;
}

export interface AuthorizeHomeOfficeRequest {
  id: number;
  approvedBy: string;
  approved: boolean;
}
