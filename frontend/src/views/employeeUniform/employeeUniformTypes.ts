import type {
  UniformPpeItemDto,
  CreateUniformPpeItemRequest,
  UpdateUniformPpeItemRequest,
  EmployeeUniformProfileDto,
  SaveEmployeeUniformProfileRequest,
  UniformIssuanceOrderDto,
  CreateUniformIssuanceOrderRequest,
  UniformReturnRecordDto,
  CreateUniformReturnRecordRequest,
  UniformInventoryItemDto,
  UniformPayrollChargeReportDto,
  UniformMetricsSummaryDto,
} from '../../types/modular-engine';

export type {
  UniformPpeItemDto,
  CreateUniformPpeItemRequest,
  UpdateUniformPpeItemRequest,
  EmployeeUniformProfileDto,
  SaveEmployeeUniformProfileRequest,
  UniformIssuanceOrderDto,
  CreateUniformIssuanceOrderRequest,
  UniformReturnRecordDto,
  CreateUniformReturnRecordRequest,
  UniformInventoryItemDto,
  UniformPayrollChargeReportDto,
  UniformMetricsSummaryDto,
};

export type UniformTabType = 'orders' | 'catalog' | 'profiles' | 'inventory' | 'returns';

export interface EmployeeUniformViewProps {
  companyId?: number;
}

export interface OrderItemFormState {
  uniformPpeItemId: number;
  size: string;
  quantity: number;
  serialOrLotNumber: string;
}

export interface OrderFormState {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  issuanceType: string;
  deliveryYard: string;
  deliveredByUserId: string;
  remarks: string;
  items: OrderItemFormState[];
}

export interface ReturnFormState {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  reason: string;
  totalItemsExpected: number;
  totalItemsReturned: number;
  totalItemsMissingOrDamaged: number;
  missingItemsCost: number;
  isPayrollDeductionAuthorized: boolean;
  inspectorUserId: string;
  securityDisposition: string;
  remarks: string;
}
