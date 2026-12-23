// Vortex ERP - Modular Engine Types Part 2
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface InvoiceSummary {
  id: number;
  folio: string;
  serie: string;
  companyId: number;
  invoiceType: 'INGRESO' | 'TRASLADO';
  status: 'BORRADOR' | 'TIMBRADO' | 'CANCELADO';
  issueDateUtc: string;
  clientRfc: string;
  clientBusinessName: string;
  subtotal: number;
  taxIvaAmount: number;
  retentionIvaAmount: number;
  total: number;
  uuid?: string;
  hasCartaPorte: boolean;
}

export interface InvoiceTotals {
  subtotal: number;
  discount: number;
  taxIvaRate: number;
  taxIvaAmount: number;
  retentionIvaRate: number;
  retentionIvaAmount: number;
  total: number;
}

export interface InvoiceItem {
  id: number;
  productServiceCode: string;
  itemCode?: string;
  description: string;
  unitCode: string;
  unit: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  taxRate: number;
  taxAmount: number;
  retentionRate: number;
  retentionAmount: number;
  total: number;
}

export interface InvoiceCartaPorte {
  version: string;
  idCcp: string;
  totalDistanceKm: number;
  originLocation: string;
  originRfc: string;
  originPostalCode: string;
  departureDateUtc: string;
  destinationLocation: string;
  destinationRfc: string;
  destinationPostalCode: string;
  arrivalDateUtc: string;
  vehiclePlate: string;
  vehicleConfig: string;
  vehicleModelYear: number;
  sctPermitType: string;
  sctPermitNumber: string;
  insuranceCompany: string;
  insurancePolicy: string;
  operatorName: string;
  operatorRfc: string;
  operatorLicense: string;
  goodsDescription: string;
  weightInKg: number;
}

export interface InvoiceTimbre {
  uuid: string;
  stampedAtUtc: string;
  satCertificateNumber: string;
  cfdiDigitalStamp: string;
  satDigitalStamp: string;
  satOriginalString: string;
  qrCode: string;
  cancellationMotive?: string;
  cancellationStatus?: string;
  cancelledAtUtc?: string;
}

export interface InvoiceDetails {
  id: number;
  folio: string;
  serie: string;
  companyId: number;
  invoiceType: string;
  status: string;
  issueDateUtc: string;
  paymentForm: string;
  paymentMethod: string;
  currency: string;
  exchangeRate: number;
  expeditionPlace: string;
  clientId: number;
  clientRfc: string;
  clientBusinessName: string;
  clientTaxRegime: string;
  clientPostalCode: string;
  cfdiUse: string;
  assignmentOrderId?: number;
  totals: InvoiceTotals;
  items: InvoiceItem[];
  cartaPorte?: InvoiceCartaPorte;
  timbre?: InvoiceTimbre;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateCartaPortePayload {
  idCcp?: string;
  totalDistanceKm: number;
  originLocation: string;
  originRfc: string;
  originPostalCode: string;
  departureDateUtc: string;
  destinationLocation: string;
  destinationRfc: string;
  destinationPostalCode: string;
  arrivalDateUtc: string;
  vehiclePlate: string;
  vehicleConfig: string;
  vehicleModelYear: number;
  sctPermitType: string;
  sctPermitNumber: string;
  insuranceCompany: string;
  insurancePolicy: string;
  operatorName: string;
  operatorRfc: string;
  operatorLicense: string;
  goodsDescription: string;
  weightInKg: number;
}

export interface CreateInvoicePayload {
  folio: string;
  serie: string;
  companyId: number;
  clientId: number;
  clientRfc: string;
  clientBusinessName: string;
  clientTaxRegime: string;
  clientPostalCode: string;
  cfdiUse: string;
  invoiceType?: string;
  paymentForm?: string;
  paymentMethod?: string;
  currency?: string;
  expeditionPlace?: string;
  assignmentOrderId?: number;
  cartaPorte?: CreateCartaPortePayload;
}

export interface AddInvoiceItemPayload {
  productServiceCode: string;
  description: string;
  unitCode: string;
  unit: string;
  quantity: number;
  unitPrice: number;
  taxRate?: number;
  retentionRate?: number;
  itemCode?: string;
}

export interface CancelInvoicePayload {
  motivoCancelacion: '01' | '02' | '03' | '04';
  folioSustitucion?: string;
}

export interface PacStatusResult {
  uuid: string;
  estadoSat: string;
  esCancelable: string;
  estatusCancelacion: string;
  fechaConsultaUtc: string;
}

export interface EmployeeSummary {
  id: number;
  companyId: number;
  employeeNumber: string;
  fullName: string;
  rfc: string;
  curp: string;
  jobTitle: string;
  department: string;
  isDriver: boolean;
  licenseNumber?: string;
  licenseType?: string;
  licenseExpiryDate?: string;
  daysUntilExpiry: number;
  status: 'ACTIVO' | 'BAJA' | 'SUSPENDIDO' | 'VETADO' | string;
  createdAtUtc: string;
}

export interface EmployeeEmploymentData {
  hireDate: string;
  terminationDate?: string;
  department: string;
  position: string;
  contractType: string;
  shiftType: string;
  paymentFrequency: string;
  dailySalary: number;
  monthlySalary: number;
  weeklySalary: number;
  payPerKilometerRate: number;
  bankName: string;
  bankAccount: string;
  clabe: string;
}

export interface EmployeeSocialSecurityData {
  nss: string;
  imssSalary: number;
  sdi: number;
  infonavitCreditNumber?: string;
  infonavitRetentionValue: number;
  taxRegime: string;
  fiscalPostalCode: string;
}

export interface EmployeeDriverProfileData {
  isDriver: boolean;
  licenseNumber?: string;
  licenseType?: string;
  licenseExpiryDate?: string;
  medicalCertificateExpiry?: string;
  assignedUnitId?: number;
  assignedUnitPlate?: string;
  driverCategory: string;
  doubleArticulatedCertified: boolean;
  dangerousGoodsCertified: boolean;
  yearsOfExperience: number;
  daysUntilExpiry: number;
  isLicenseValid: boolean;
  isMedicalValid: boolean;
}
