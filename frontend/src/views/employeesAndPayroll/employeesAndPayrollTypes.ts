
export type EmployeesTabId = 'employees' | 'licenses' | 'payroll';

export interface EmployeesAndPayrollViewProps {
  companyId?: number;
}

export interface EmployeeCreateFormData {
  employeeNumber: string;
  firstName: string;
  lastName: string;
  secondLastName: string;
  rfc: string;
  curp: string;
  jobTitle: string;
  email: string;
  phone: string;
  department: string;
  dailySalary: number;
  weeklySalary: number;
  payPerKm: number;
  nss: string;
  imssSalary: number;
  fiscalPostalCode: string;
  isDriver: boolean;
  licenseNumber: string;
  licenseType: string;
  licenseExpiry: string;
  medicalExpiry: string;
  doubleArticulated: boolean;
  experienceYears: number;
}

export interface EmployeeIncidentFormData {
  type: string;
  startDate: string;
  endDate: string;
  days: number;
  amount: number;
  comments: string;
}

export interface PayrollSimFormData {
  employeeId: number;
  kilometers: number;
  isDoubleArticulated: boolean;
  absences: number;
}
