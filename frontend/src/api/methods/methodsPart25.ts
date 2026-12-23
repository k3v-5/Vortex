// Vortex ERP - API methodsPart25
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddTransferCheckpointDto, ApproveSalaryAdvanceDto, AssignFreightOrderToDispatchDto, AuthorizeManeuverVoucherDto, BridgeCrossingTariffDto, CancelManeuverVoucherDto, CreateBridgeCrossingTariffDto, CreateCustomsManeuverVoucherDto, CreateFreightOrderDto, CreateManeuverVoucherReconciliationDto, CreateSalaryAdvanceDto, CreateTransferCrossingDto, CustomerFreightOrderDto, CustomsManeuverVoucherDto, EmployeeSalaryAdvanceDto, ExecuteLoanSettlementDto, FreightOrderSummaryDto, InternationalDispatchSummaryDto, ManeuverVoucherReconciliationDto, PersonalLoanInstallmentDto, PersonalLoanSettlementDto, RecordInstallmentPaymentDto, RejectSalaryAdvanceDto, TransferCustomsCrossingCheckpointDto, TransferCustomsCrossingDto, UpdateFreightOrderStatusDto, UpdateTransferCrossingStatusDto } from '../../types/modular-engine';

export const methodsPart25 = {
getPersonalLoanInstallments: async (loanId: number): Promise<PersonalLoanInstallmentDto[]> => {
    return request<PersonalLoanInstallmentDto[]>(`/employee-loans/${loanId}/installments`);
  },

recordInstallmentPayment: async (dto: RecordInstallmentPaymentDto): Promise<PersonalLoanInstallmentDto> => {
    return request<PersonalLoanInstallmentDto>('/employee-loans/installments/payment', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getSalaryAdvances: async (companyId: number, status?: string, employeeId?: number): Promise<EmployeeSalaryAdvanceDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (status && status !== 'Todos') params.append('status', status);
    if (employeeId) params.append('employeeId', employeeId.toString());
    return request<EmployeeSalaryAdvanceDto[]>(`/employee-loans/advances?${params.toString()}`);
  },

createSalaryAdvance: async (dto: CreateSalaryAdvanceDto): Promise<EmployeeSalaryAdvanceDto> => {
    return request<EmployeeSalaryAdvanceDto>('/employee-loans/advances', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

approveSalaryAdvance: async (dto: ApproveSalaryAdvanceDto): Promise<EmployeeSalaryAdvanceDto> => {
    return request<EmployeeSalaryAdvanceDto>('/employee-loans/advances/approve', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

rejectSalaryAdvance: async (dto: RejectSalaryAdvanceDto): Promise<EmployeeSalaryAdvanceDto> => {
    return request<EmployeeSalaryAdvanceDto>('/employee-loans/advances/reject', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getPersonalLoanSettlements: async (companyId: number): Promise<PersonalLoanSettlementDto[]> => {
    return request<PersonalLoanSettlementDto[]>(`/employee-loans/settlements?companyId=${companyId}`);
  },

executePersonalLoanSettlement: async (dto: ExecuteLoanSettlementDto): Promise<PersonalLoanSettlementDto> => {
    return request<PersonalLoanSettlementDto>('/employee-loans/settlements', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getInternationalDispatchSummary: async (companyId: number): Promise<InternationalDispatchSummaryDto> => {
    return request<InternationalDispatchSummaryDto>(`/international-dispatch/summary?companyId=${companyId}`);
  },

getTransferCrossings: async (
    companyId: number,
    filter?: string,
    status?: string,
    startDate?: string,
    endDate?: string
  ): Promise<TransferCustomsCrossingDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (filter) params.append('filter', filter);
    if (status && status !== 'Todos') params.append('status', status);
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);
    return request<TransferCustomsCrossingDto[]>(`/international-dispatch/crossings?${params.toString()}`);
  },

getTransferCrossingById: async (id: number): Promise<TransferCustomsCrossingDto> => {
    return request<TransferCustomsCrossingDto>(`/international-dispatch/crossings/${id}`);
  },

createTransferCrossing: async (dto: CreateTransferCrossingDto): Promise<TransferCustomsCrossingDto> => {
    return request<TransferCustomsCrossingDto>('/international-dispatch/crossings', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

updateTransferCrossingStatus: async (id: number, dto: UpdateTransferCrossingStatusDto): Promise<TransferCustomsCrossingDto> => {
    return request<TransferCustomsCrossingDto>(`/international-dispatch/crossings/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify(dto),
    });
  },

addTransferCheckpoint: async (dto: AddTransferCheckpointDto): Promise<TransferCustomsCrossingCheckpointDto> => {
    return request<TransferCustomsCrossingCheckpointDto>('/international-dispatch/checkpoints', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getTransferCheckpoints: async (crossingId: number): Promise<TransferCustomsCrossingCheckpointDto[]> => {
    return request<TransferCustomsCrossingCheckpointDto[]>(`/international-dispatch/crossings/${crossingId}/checkpoints`);
  },

getBridgeTariffs: async (companyId: number, bridge?: string, serviceType?: string): Promise<BridgeCrossingTariffDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (bridge) params.append('bridge', bridge);
    if (serviceType && serviceType !== 'Todos') params.append('serviceType', serviceType);
    return request<BridgeCrossingTariffDto[]>(`/international-dispatch/tariffs?${params.toString()}`);
  },

getBridgeTariffById: async (id: number): Promise<BridgeCrossingTariffDto> => {
    return request<BridgeCrossingTariffDto>(`/international-dispatch/tariffs/${id}`);
  },

createBridgeTariff: async (dto: CreateBridgeCrossingTariffDto): Promise<BridgeCrossingTariffDto> => {
    return request<BridgeCrossingTariffDto>('/international-dispatch/tariffs', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getCustomsManeuverVouchers: async (
    companyId: number,
    filter?: string,
    status?: string,
    startDate?: string,
    endDate?: string
  ): Promise<CustomsManeuverVoucherDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (filter) params.append('filter', filter);
    if (status && status !== 'Todos') params.append('status', status);
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);
    return request<CustomsManeuverVoucherDto[]>(`/international-dispatch/vouchers?${params.toString()}`);
  },

getCustomsManeuverVoucherById: async (id: number): Promise<CustomsManeuverVoucherDto> => {
    return request<CustomsManeuverVoucherDto>(`/international-dispatch/vouchers/${id}`);
  },

createCustomsManeuverVoucher: async (dto: CreateCustomsManeuverVoucherDto): Promise<CustomsManeuverVoucherDto> => {
    return request<CustomsManeuverVoucherDto>('/international-dispatch/vouchers', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeCustomsManeuverVoucher: async (id: number, dto: AuthorizeManeuverVoucherDto): Promise<CustomsManeuverVoucherDto> => {
    return request<CustomsManeuverVoucherDto>(`/international-dispatch/vouchers/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelCustomsManeuverVoucher: async (id: number, dto: CancelManeuverVoucherDto): Promise<CustomsManeuverVoucherDto> => {
    return request<CustomsManeuverVoucherDto>(`/international-dispatch/vouchers/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getManeuverVoucherReconciliations: async (
    companyId: number,
    filter?: string,
    status?: string,
    startDate?: string,
    endDate?: string
  ): Promise<ManeuverVoucherReconciliationDto[]> => {
    const params = new URLSearchParams();
    params.append('companyId', companyId.toString());
    if (filter) params.append('filter', filter);
    if (status && status !== 'Todos') params.append('status', status);
    if (startDate) params.append('startDate', startDate);
    if (endDate) params.append('endDate', endDate);
    return request<ManeuverVoucherReconciliationDto[]>(`/international-dispatch/reconciliations?${params.toString()}`);
  },

createManeuverVoucherReconciliation: async (dto: CreateManeuverVoucherReconciliationDto): Promise<ManeuverVoucherReconciliationDto> => {
    return request<ManeuverVoucherReconciliationDto>('/international-dispatch/reconciliations', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFreightOrderSummary: async (companyId?: number): Promise<FreightOrderSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FreightOrderSummaryDto>(`/freight-orders/summary${q}`);
  },

getFreightOrders: async (params?: { companyId?: number; filter?: string; status?: string }): Promise<CustomerFreightOrderDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filter) q.set('filter', params.filter);
    if (params?.status && params.status !== 'Todos') q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CustomerFreightOrderDto[]>(`/freight-orders/orders${query}`);
  },

getFreightOrderById: async (id: number): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}`);
  },

getPendingAssignmentFreightOrders: async (companyId?: number): Promise<CustomerFreightOrderDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerFreightOrderDto[]>(`/freight-orders/orders/pending-assignment${q}`);
  },

getPendingDispatchFreightOrders: async (companyId?: number): Promise<CustomerFreightOrderDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerFreightOrderDto[]>(`/freight-orders/orders/pending-dispatch${q}`);
  },

getPendingInvoicingFreightOrders: async (companyId?: number): Promise<CustomerFreightOrderDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerFreightOrderDto[]>(`/freight-orders/orders/pending-invoicing${q}`);
  },

createFreightOrder: async (dto: CreateFreightOrderDto): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>('/freight-orders/orders', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

confirmFreightOrder: async (id: number, confirmedByUser: string): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}/confirm?confirmedByUser=${encodeURIComponent(confirmedByUser)}`, {
      method: 'POST',
    });
  },

updateFreightOrderStatus: async (id: number, dto: UpdateFreightOrderStatusDto): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify(dto),
    });
  },

assignFreightOrderToDispatch: async (id: number, dto: AssignFreightOrderToDispatchDto): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}/assign-dispatch`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },
};
