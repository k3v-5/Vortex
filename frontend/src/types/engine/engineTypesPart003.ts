// Vortex ERP - Modular Engine Types Part 3
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { EmployeeDriverProfileData, EmployeeEmploymentData, EmployeeSocialSecurityData } from './engineTypesPart002';

export interface EmployeeIncidentData {
  id: number;
  incidentType: string;
  startDate: string;
  endDate: string;
  daysCount: number;
  comments: string;
  deductionOrBonusAmount: number;
  isApproved: boolean;
  approvedBy?: string;
  approvedAtUtc?: string;
}

export interface EmployeeDetails {
  id: number;
  companyId: number;
  employeeNumber: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  secondLastName?: string;
  fullName: string;
  nickname?: string;
  rfc: string;
  curp: string;
  birthDate?: string;
  gender: string;
  email: string;
  phone: string;
  addressStreet: string;
  addressCity: string;
  addressState: string;
  addressPostalCode: string;
  jobTitle: string;
  status: string;
  photoUrl?: string;
  employment?: EmployeeEmploymentData;
  socialSecurity?: EmployeeSocialSecurityData;
  driverProfile?: EmployeeDriverProfileData;
  incidents: EmployeeIncidentData[];
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateEmployeePayload {
  companyId: number;
  employeeNumber: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  secondLastName?: string;
  rfc: string;
  curp: string;
  jobTitle: string;
  email: string;
  phone: string;
  addressStreet?: string;
  addressCity?: string;
  addressState?: string;
  addressPostalCode?: string;
  department?: string;
  position?: string;
  dailySalary?: number;
  weeklySalary?: number;
  payPerKilometerRate?: number;
  bankName?: string;
  bankAccount?: string;
  clabe?: string;
  nss?: string;
  imssSalary?: number;
  sdi?: number;
  infonavitCreditNumber?: string;
  fiscalPostalCode?: string;
  isDriver?: boolean;
  licenseNumber?: string;
  licenseType?: string;
  licenseExpiryDate?: string;
  medicalCertificateExpiry?: string;
  driverCategory?: string;
  doubleArticulatedCertified?: boolean;
  dangerousGoodsCertified?: boolean;
  yearsOfExperience?: number;
}

export interface UpdateEmployeePayload {
  firstName: string;
  middleName?: string;
  lastName: string;
  secondLastName?: string;
  jobTitle: string;
  email: string;
  phone: string;
  addressStreet: string;
  addressCity: string;
  addressState: string;
  addressPostalCode: string;
  status: string;
}

export interface AddEmployeeIncidentPayload {
  incidentType: string;
  startDate: string;
  endDate: string;
  daysCount: number;
  comments: string;
  deductionOrBonusAmount: number;
  isApproved?: boolean;
}

export interface LicenseExpiryAlert {
  employeeId: number;
  employeeNumber: string;
  fullName: string;
  jobTitle: string;
  licenseNumber?: string;
  licenseType?: string;
  licenseExpiryDate?: string;
  medicalCertificateExpiry?: string;
  daysUntilExpiry: number;
  severity: 'CRITICO_VENCIDO' | 'ALERTA_30_DIAS' | 'PRECAUCION_60_DIAS' | 'VIGENTE' | string;
}

export interface CalculatePayrollPayload {
  employeeId: number;
  kilometersTraveled: number;
  isDoubleArticulated?: boolean;
  unjustifiedAbsences?: number;
}

export interface PayrollCalculationResult {
  employeeId: number;
  employeeName: string;
  baseSalary: number;
  kilometersPay: number;
  doubleArticulatedBonus: number;
  punctualityBonus: number;
  deductions: number;
  netPay: number;
  policyApplied: string;
  notes: string;
}

export interface OperatorEligibilityResult {
  employeeId: number;
  employeeName: string;
  isEligible: boolean;
  message: string;
  daysUntilLicenseExpiry: number;
  licenseType?: string;
}

export interface UnitSummary {
  id: number;
  companyId: number;
  economicNumber: string;
  vin: string;
  plate: string;
  brand: string;
  modelYear: number;
  unitType: string;
  status: string;
  civilInsuranceCompany?: string;
  civilPolicyNumber?: string;
  civilPolicyExpiryDate?: string;
  daysUntilCivilInsuranceExpiry: number;
  currentOdometerKm: number;
  createdAtUtc: string;
}

export interface UnitSpecification {
  engineBrand: string;
  engineModel: string;
  engineSerialNumber: string;
  transmissionType: string;
  differentialRatio: string;
  suspensionType: string;
  fuelTankCapacityLiters: number;
  grossVehicleWeightKg: number;
  tireSize: string;
  sctVehicleConfiguration: string;
}

export interface UnitInsurance {
  civilInsuranceCompany: string;
  civilPolicyNumber: string;
  civilPolicyExpiryDate?: string;
  cargoInsuranceCompany: string;
  cargoPolicyNumber?: string;
  cargoPolicyExpiryDate?: string;
  environmentalInsuranceCompany: string;
  environmentalPolicyNumber?: string;
  environmentalPolicyExpiryDate?: string;
  annualInsurancePremium: number;
  isCivilValid: boolean;
  isCargoValid: boolean;
  isEnvironmentalValid: boolean;
}

export interface UnitSctInspection {
  sctPermitType: string;
  sctPermitNumber: string;
  mechanicalInspectionDate?: string;
  mechanicalInspectionExpiryDate?: string;
  environmentalInspectionDate?: string;
  environmentalInspectionExpiryDate?: string;
  circulationCardExpiryDate?: string;
  isMechanicalValid: boolean;
  isEnvironmentalValid: boolean;
}

export interface UnitTelemetry {
  gpsProvider: string;
  gpsDeviceId: string;
  currentOdometerKm: number;
  maintenanceOdometerKm: number;
  lastLatitude: number;
  lastLongitude: number;
  lastPingAtUtc?: string;
  fuelEfficiencyKmPerLiter: number;
}

export interface UnitDetails {
  id: number;
  companyId: number;
  economicNumber: string;
  vin: string;
  plate: string;
  brand: string;
  modelYear: number;
  unitType: string;
  status: string;
  specification?: UnitSpecification;
  insurance?: UnitInsurance;
  sctInspection?: UnitSctInspection;
  telemetry?: UnitTelemetry;
  createdAtUtc: string;
  createdBy: string;
}
