import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import {
  DriverTripSettlementDto,
  CreateDriverTripSettlementDto,
  AddRouteLegPaymentDto,
  AddPerceptionDto,
  AddDeductionDto,
  CalculateFuelEconomyDto,
  DriverSettlementDashboardSummaryDto,
} from '../../types/modular-engine';

export type DriverSettlementTabId =
  | 'settlements'
  | 'routeLegs'
  | 'perceptions'
  | 'deductions'
  | 'fuelEconomy'
  | 'stamping';

export const useDriverSettlementState = (initialCompanyId?: number) => {
  const [activeTab, setActiveTab] = useState<DriverSettlementTabId>('settlements');
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<DriverSettlementDashboardSummaryDto | null>(null);
  const [settlements, setSettlements] = useState<DriverTripSettlementDto[]>([]);
  const [selectedSettlement, setSelectedSettlement] = useState<DriverTripSettlementDto | null>(null);

  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
  const [isAddLegModalOpen, setIsAddLegModalOpen] = useState(false);
  const [isAddPerceptionModalOpen, setIsAddPerceptionModalOpen] = useState(false);
  const [isAddDeductionModalOpen, setIsAddDeductionModalOpen] = useState(false);
  const [isFuelModalOpen, setIsFuelModalOpen] = useState(false);
  const [isDisburseModalOpen, setIsDisburseModalOpen] = useState(false);

  const [newSettlement, setNewSettlement] = useState<CreateDriverTripSettlementDto>({
    operatorEmployeeId: 0,
    operatorName: '',
    operatorRfc: '',
    settlementType: 'COMISION_FLETE',
    fiscalPeriodYear: new Date().getFullYear(),
    fiscalPeriodWeekOrMonth: 1,
    periodStartDateUtc: new Date(Date.now() - 7 * 86400000).toISOString().split('T')[0],
    periodEndDateUtc: new Date().toISOString().split('T')[0],
    initialOdometerKm: 0,
    finalOdometerKm: 0,
    currency: 'MXN',
    paymentMethod: 'SPEI',
    bankAccountOrClabe: '',
    notes: ''
  });

  const [newRouteLeg, setNewRouteLeg] = useState<AddRouteLegPaymentDto>({
    driverTripSettlementId: 0,
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    routeOrigin: '',
    routeDestination: '',
    distanceKm: 0,
    isLoadedLeg: true,
    freightBilledAmount: 0
  });

  const [newPerception, setNewPerception] = useState<AddPerceptionDto>({
    driverTripSettlementId: 0,
    perceptionType: 'BONO_MANIOBRA',
    description: '',
    quantity: 0,
    unitRate: 0,
    satPerceptionCode: '',
    isFiscalExempt: false
  });

  const [newDeduction, setNewDeduction] = useState<AddDeductionDto>({
    driverTripSettlementId: 0,
    deductionType: '',
    description: '',
    amount: 0,
    satDeductionCode: '',
    isFiscalDeduction: true,
    sourceEntityId: 0,
    sourceReferenceFolio: ''
  });

  const [fuelEval, setFuelEval] = useState<CalculateFuelEconomyDto>({
    driverTripSettlementId: 0,
    totalDieselLitersReal: 0,
    fuelPricePerLiter: 0
  });

  const [bankReference, setBankReference] = useState<string>('');

  return {
    activeTab,
    setActiveTab,
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    setSummary,
    settlements,
    setSettlements,
    selectedSettlement,
    setSelectedSettlement,
    isCreateModalOpen,
    setIsCreateModalOpen,
    isAddLegModalOpen,
    setIsAddLegModalOpen,
    isAddPerceptionModalOpen,
    setIsAddPerceptionModalOpen,
    isAddDeductionModalOpen,
    setIsAddDeductionModalOpen,
    isFuelModalOpen,
    setIsFuelModalOpen,
    isDisburseModalOpen,
    setIsDisburseModalOpen,
    newSettlement,
    setNewSettlement,
    newRouteLeg,
    setNewRouteLeg,
    newPerception,
    setNewPerception,
    newDeduction,
    setNewDeduction,
    fuelEval,
    setFuelEval,
    bankReference,
    setBankReference,
  };
};
