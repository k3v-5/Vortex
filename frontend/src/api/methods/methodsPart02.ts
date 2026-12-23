// Vortex ERP - API methodsPart02
// Clean Code & SOLID modularity (< 400 lines)

import { request, fetchWithAuth, getActiveCompanyId } from '../baseClient';
import type { AreaTrabajo, SaveScreenViewPayload, ScreenViewDto } from '../apiTypes';
import type { AddEmployeeIncidentPayload, AddInvoiceItemPayload, CalculatePayrollPayload, CancelInvoicePayload, CompanyCompliance, CompanyDetails, CompanyProvisioningResult, CompanySummary, CreateCompanyPayload, CreateEmployeePayload, CreateInvoicePayload, CreateUnitPayload, EmployeeDetails, EmployeeSummary, InsuranceAlert, InvoiceDetails, InvoiceSummary, LicenseExpiryAlert, OperatorEligibilityResult, PacStatusResult, PagedResult, PayrollCalculationResult, ProvisionCompanyPayload, TripSettlementDetails, TripSettlementSummary, UnitDetails, UnitSummary, UnitTripReadiness, UpdateCompanyPayload, UpdateEmployeePayload, UpdateUnitPayload, ValidateCompanyCsdPayload, ValidateCompanyCsdResult } from '../../types/modular-engine';

export const methodsPart02 = {
getInvoices: async (params?: {
    status?: string;
    clientRfc?: string;
    search?: string;
    page?: number;
    pageSize?: number;
  }): Promise<PagedResult<InvoiceSummary>> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.clientRfc) q.set('clientRfc', params.clientRfc);
    if (params?.search) q.set('search', params.search);
    if (params?.page) q.set('page', params.page.toString());
    if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<InvoiceSummary>>(`/billing/invoices${query}`);
  },

getInvoiceById: async (id: number): Promise<InvoiceDetails> => {
    return request<InvoiceDetails>(`/billing/invoices/${id}`);
  },

createInvoice: async (payload: CreateInvoicePayload): Promise<InvoiceDetails> => {
    return request<InvoiceDetails>('/billing/invoices', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addInvoiceItem: async (id: number, payload: AddInvoiceItemPayload): Promise<InvoiceDetails> => {
    return request<InvoiceDetails>(`/billing/invoices/${id}/items`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

stampInvoice: async (id: number): Promise<InvoiceDetails> => {
    return request<InvoiceDetails>(`/billing/invoices/${id}/stamp`, {
      method: 'POST',
    });
  },

cancelInvoice: async (id: number, payload: CancelInvoicePayload): Promise<InvoiceDetails> => {
    return request<InvoiceDetails>(`/billing/invoices/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getInvoiceXml: async (id: number): Promise<string> => {
    const res = await fetchWithAuth(`/billing/invoices/${id}/xml`);
    if (!res.ok) throw new Error('No se pudo obtener el XML timbrado.');
    return res.text();
  },

getInvoiceAcuse: async (id: number): Promise<string> => {
    const res = await fetchWithAuth(`/billing/invoices/${id}/acuse`);
    if (!res.ok) throw new Error('No se pudo obtener el acuse de cancelación.');
    return res.text();
  },

pacCheckStatus: async (uuid: string): Promise<PacStatusResult> => {
    return request<PacStatusResult>(`/pac-emulator/status/${uuid}`);
  },

getViewConfiguration: async (
    screenKey: string,
    companyId?: number
  ): Promise<ScreenViewDto> => {
    const params = new URLSearchParams();
    if (companyId) params.set('companyId', companyId.toString());
    const query = params.toString() ? `?${params.toString()}` : '';
    return request<ScreenViewDto>(`/views/${encodeURIComponent(screenKey)}${query}`);
  },

saveViewConfiguration: async (
    screenKey: string,
    payload: SaveScreenViewPayload
  ): Promise<number> => {
    return request<number>(`/views/${encodeURIComponent(screenKey)}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getWorkAreas: async (companyId: number = getActiveCompanyId()): Promise<AreaTrabajo[]> => {
    return request<AreaTrabajo[]>(`/areas-trabajo/empresa/${companyId}`);
  },

createWorkArea: async (payload: Omit<AreaTrabajo, 'id'>): Promise<number> => {
    return request<number>('/areas-trabajo', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateWorkArea: async (id: number, payload: AreaTrabajo): Promise<boolean> => {
    return request<boolean>(`/areas-trabajo/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getEmployees: async (params?: {
    status?: string;
    jobTitle?: string;
    onlyDrivers?: boolean;
    search?: string;
    page?: number;
    pageSize?: number;
  }): Promise<PagedResult<EmployeeSummary>> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.jobTitle) q.set('jobTitle', params.jobTitle);
    if (params?.onlyDrivers !== undefined) q.set('onlyDrivers', String(params.onlyDrivers));
    if (params?.search) q.set('search', params.search);
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<EmployeeSummary>>(`/payroll/employees${query}`);
  },

getEmployeeById: async (id: number): Promise<EmployeeDetails> => {
    return request<EmployeeDetails>(`/payroll/employees/${id}`);
  },

createEmployee: async (payload: CreateEmployeePayload): Promise<EmployeeDetails> => {
    return request<EmployeeDetails>('/payroll/employees', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateEmployee: async (id: number, payload: UpdateEmployeePayload): Promise<EmployeeDetails> => {
    return request<EmployeeDetails>(`/payroll/employees/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

addEmployeeIncident: async (
    id: number,
    payload: AddEmployeeIncidentPayload
  ): Promise<boolean> => {
    return request<boolean>(`/payroll/employees/${id}/incidents`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getLicensesExpiringSoon: async (thresholdDays: number = 60): Promise<LicenseExpiryAlert[]> => {
    return request<LicenseExpiryAlert[]>(`/payroll/licenses-expiring?thresholdDays=${thresholdDays}`);
  },

calculateDriverPayroll: async (
    payload: CalculatePayrollPayload
  ): Promise<PayrollCalculationResult> => {
    return request<PayrollCalculationResult>('/payroll/calculate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

validateDriverEligibility: async (
    employeeId: number,
    dispatchDate?: string
  ): Promise<OperatorEligibilityResult> => {
    const q = dispatchDate ? `?dispatchDate=${encodeURIComponent(dispatchDate)}` : '';
    return request<OperatorEligibilityResult>(`/payroll/drivers/${employeeId}/eligibility${q}`);
  },

getFleetUnits: async (params?: { companyId?: number; status?: string }): Promise<UnitSummary[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<UnitSummary[]>(`/fleet/units${query}`);
  },

getFleetUnitById: async (id: number): Promise<UnitDetails> => {
    return request<UnitDetails>(`/fleet/units/${id}`);
  },

createFleetUnit: async (payload: CreateUnitPayload): Promise<UnitDetails> => {
    return request<UnitDetails>('/fleet/units', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateFleetUnit: async (id: number, payload: UpdateUnitPayload): Promise<UnitDetails> => {
    return request<UnitDetails>(`/fleet/units/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

validateUnitTripReadiness: async (id: number, departureDate?: string): Promise<UnitTripReadiness> => {
    const q = departureDate ? `?departureDate=${encodeURIComponent(departureDate)}` : '';
    return request<UnitTripReadiness>(`/fleet/units/${id}/readiness${q}`);
  },

getInsuranceAlerts: async (companyId?: number): Promise<InsuranceAlert[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<InsuranceAlert[]>(`/fleet/units/insurance-alerts${q}`);
  },

getEnterpriseCompanies: async (): Promise<CompanySummary[]> => {
    return request<CompanySummary[]>('/enterprise/companies');
  },

getEnterpriseCompanyById: async (id: number): Promise<CompanyDetails> => {
    return request<CompanyDetails>(`/enterprise/companies/${id}`);
  },

createEnterpriseCompany: async (payload: CreateCompanyPayload): Promise<CompanyDetails> => {
    return request<CompanyDetails>('/enterprise/companies', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateEnterpriseCompany: async (id: number, payload: UpdateCompanyPayload): Promise<CompanyDetails> => {
    return request<CompanyDetails>(`/enterprise/companies/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

validateCompanyCompliance: async (id: number): Promise<CompanyCompliance> => {
    return request<CompanyCompliance>(`/enterprise/companies/${id}/compliance`);
  },

validateEnterpriseCompanyCsd: async (payload: ValidateCompanyCsdPayload): Promise<ValidateCompanyCsdResult> => {
    return request<ValidateCompanyCsdResult>('/enterprise/companies/validate-csd', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

provisionEnterpriseCompany: async (payload: ProvisionCompanyPayload): Promise<CompanyProvisioningResult> => {
    return request<CompanyProvisioningResult>('/enterprise/companies/provision', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripSettlements: async (params?: { companyId?: number; status?: string }): Promise<TripSettlementSummary[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', params.companyId.toString());
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TripSettlementSummary[]>(`/settlement/trips${query}`);
  },

getTripSettlementById: async (id: number): Promise<TripSettlementDetails> => {
    return request<TripSettlementDetails>(`/settlement/trips/${id}`);
  },
};
