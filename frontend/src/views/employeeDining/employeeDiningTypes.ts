import {
  IndustrialDiningFacilityResponseDto,
  CreateIndustrialDiningFacilityDto,
  EmployeeMealVoucherResponseDto,
  IssueMealVoucherDto,
  RedeemMealVoucherDto,
  MealConsumptionRecordResponseDto,
  CateringVendorSettlementResponseDto,
  GenerateCateringSettlementDto,
  ApproveCateringSettlementDto,
  DiningDashboardSummaryDto
} from '../../types/modular-engine';

export type DiningTabType = 'consumptions' | 'vouchers' | 'facilities' | 'settlements' | 'fraud';

export interface EmployeeDiningViewProps {
  companyId?: number;
}

export type {
  IndustrialDiningFacilityResponseDto,
  CreateIndustrialDiningFacilityDto,
  EmployeeMealVoucherResponseDto,
  IssueMealVoucherDto,
  RedeemMealVoucherDto,
  MealConsumptionRecordResponseDto,
  CateringVendorSettlementResponseDto,
  GenerateCateringSettlementDto,
  ApproveCateringSettlementDto,
  DiningDashboardSummaryDto
};
