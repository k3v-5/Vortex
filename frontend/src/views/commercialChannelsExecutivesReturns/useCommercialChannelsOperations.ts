import { useState } from 'react';
import { api } from '../../api/client';
import type {
  ChannelFormState,
  ReturnFormState,
  ExecutiveFormState,
  AgentFormState,
  RemittanceFormState,
  FuelCardFormState,
  KmFormState,
  TraineePeriodFormState,
} from './types';

export const useCommercialChannelsOperations = (
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void
) => {
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const [isNewChannelModalOpen, setIsNewChannelModalOpen] = useState<boolean>(false);
  const [isNewReturnModalOpen, setIsNewReturnModalOpen] = useState<boolean>(false);
  const [isAssignExecutiveModalOpen, setIsAssignExecutiveModalOpen] = useState<boolean>(false);
  const [isRegisterAgentModalOpen, setIsRegisterAgentModalOpen] = useState<boolean>(false);
  const [isNewRemittanceModalOpen, setIsNewRemittanceModalOpenState] = useState<boolean>(false);
  const [isAssignFuelCardModalOpen, setIsAssignFuelCardModalOpenState] = useState<boolean>(false);
  const [isLogKmModalOpen, setIsLogKmModalOpenState] = useState<boolean>(false);
  const [isNewTraineePeriodModalOpen, setIsNewTraineePeriodModalOpenState] = useState<boolean>(false);

  const setIsNewRemittanceModalOpen = (open: boolean) => {
    setModalError(null);
    setIsNewRemittanceModalOpenState(open);
  };
  const setIsAssignFuelCardModalOpen = (open: boolean) => {
    setModalError(null);
    setIsAssignFuelCardModalOpenState(open);
  };
  const setIsLogKmModalOpen = (open: boolean) => {
    setModalError(null);
    setIsLogKmModalOpenState(open);
  };
  const setIsNewTraineePeriodModalOpen = (open: boolean) => {
    setModalError(null);
    setIsNewTraineePeriodModalOpenState(open);
  };

  const [channelForm, setChannelForm] = useState<ChannelFormState>({
    channelCode: '',
    channelName: '',
    description: '',
    defaultCommissionRatePercent: '3.50',
    requiresManagerApproval: true,
  });

  const [returnForm, setReturnForm] = useState<ReturnFormState>({
    returnTypeCode: '',
    returnTypeName: '',
    category: 'MERCANCIA_DANADA',
    generatesCreditNote: true,
    requiresClaimInspection: true,
  });

  const [executiveForm, setExecutiveForm] = useState<ExecutiveFormState>({
    executiveCode: '',
    executiveName: '',
    executiveEmail: '',
    clientId: '1',
    clientBusinessName: '',
    commissionSplitPercent: '50.00',
  });

  const [agentForm, setAgentForm] = useState<AgentFormState>({
    agentCode: '',
    agentFullName: '',
    taxIdRfc: '',
    bankClabe: '',
  });

  const [remittanceForm, setRemittanceForm] = useState<RemittanceFormState>({
    remittanceFolio: '',
    originTerminalName: 'Terminal Matriz',
    destinationTerminalName: 'Terminal Bajío',
    totalAmountMxn: '25000',
    courierTrackingReference: '',
  });

  const [fuelCardForm, setFuelCardForm] = useState<FuelCardFormState>({
    cardNumberMasked: '****-****-****-1234',
    cardProviderName: 'EDENRED',
    assignedTractorPlates: '',
    assignedEconomicNumber: '',
    monthlySpendingLimitMxn: '65000',
    expirationDateUtc: new Date(Date.now() + 365 * 86400000).toISOString().split('T')[0],
  });

  const [kmForm, setKmForm] = useState<KmFormState>({
    tractorEconomicNumber: '',
    calendarWeekNumber: '42',
    calendarYear: '2026',
    startOdometerKm: '120500',
    endOdometerKm: '124100',
    litersConsumedDiesel: '1440',
    routeCorridor: 'MÉXICO - MONTERREY',
  });

  const [traineePeriodForm, setTraineePeriodForm] = useState<TraineePeriodFormState>({
    periodCode: `ESC-2026-${Date.now().toString().slice(-4)}`,
    trainingProgramType: 'TRACTOCAMION_FULL',
    startDateUtc: new Date().toISOString().split('T')[0],
    endDateUtc: new Date(Date.now() + 60 * 86400000).toISOString().split('T')[0],
    enrolledTraineesCount: '15',
    totalDisbursedPayrollMxn: '45000',
    averageGraduationGrade: '88.5',
  });

  const handleCreateChannel = async () => {
    setIsSubmitting(true);
    try {
      await api.commercialChannels.createChannel({
        channelCode: channelForm.channelCode || `CAN-${Date.now().toString().slice(-4)}`,
        channelName: channelForm.channelName,
        description: channelForm.description,
        defaultCommissionRatePercent: parseFloat(channelForm.defaultCommissionRatePercent) || 0,
        requiresManagerApproval: channelForm.requiresManagerApproval,
      });
      setIsNewChannelModalOpen(false);
      setChannelForm({
        channelCode: '',
        channelName: '',
        description: '',
        defaultCommissionRatePercent: '3.50',
        requiresManagerApproval: true,
      });
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar canal de venta';
      setError?.(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateReturn = async () => {
    setIsSubmitting(true);
    try {
      await api.commercialChannels.createReturnReason({
        returnTypeCode: returnForm.returnTypeCode || `DEV-${Date.now().toString().slice(-4)}`,
        returnTypeName: returnForm.returnTypeName,
        category: returnForm.category,
        generatesCreditNote: returnForm.generatesCreditNote,
        requiresClaimInspection: returnForm.requiresClaimInspection,
      });
      setIsNewReturnModalOpen(false);
      setReturnForm({
        returnTypeCode: '',
        returnTypeName: '',
        category: 'MERCANCIA_DANADA',
        generatesCreditNote: true,
        requiresClaimInspection: true,
      });
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar motivo de devolución';
      setError?.(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleAssignExecutive = async () => {
    setIsSubmitting(true);
    try {
      await api.commercialChannels.assignExecutive({
        executiveCode: executiveForm.executiveCode,
        executiveName: executiveForm.executiveName,
        executiveEmail: executiveForm.executiveEmail,
        clientId: parseInt(executiveForm.clientId, 10) || 1,
        clientBusinessName: executiveForm.clientBusinessName,
        commissionSplitPercent: parseFloat(executiveForm.commissionSplitPercent) || 50,
      });
      setIsAssignExecutiveModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al asignar ejecutivo';
      setError?.(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterAgent = async () => {
    setIsSubmitting(true);
    try {
      await api.commercialChannels.registerCommissionAgent({
        agentCode: agentForm.agentCode || `COM-${Date.now().toString().slice(-4)}`,
        agentFullName: agentForm.agentFullName,
        taxIdRfc: agentForm.taxIdRfc,
        bankClabe: agentForm.bankClabe,
      });
      setIsRegisterAgentModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar comisionista externo';
      setError?.(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateRemittance = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.commercialChannels.createRemittance({
        remittanceFolio: remittanceForm.remittanceFolio || `REM-${Date.now().toString().slice(-6)}`,
        originTerminalName: remittanceForm.originTerminalName,
        destinationTerminalName: remittanceForm.destinationTerminalName,
        totalAmountMxn: parseFloat(remittanceForm.totalAmountMxn) || 0,
        courierTrackingReference: remittanceForm.courierTrackingReference || `GUIA-${Date.now().toString().slice(-8)}`,
      });
      setIsNewRemittanceModalOpenState(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar remesa operativa';
      setModalError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleAssignFuelCard = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.commercialChannels.assignFuelCard({
        cardNumberMasked: fuelCardForm.cardNumberMasked,
        cardProviderName: fuelCardForm.cardProviderName,
        assignedTractorPlates: fuelCardForm.assignedTractorPlates,
        assignedEconomicNumber: fuelCardForm.assignedEconomicNumber,
        monthlySpendingLimitMxn: parseFloat(fuelCardForm.monthlySpendingLimitMxn) || 0,
        expirationDateUtc: fuelCardForm.expirationDateUtc,
      });
      setIsAssignFuelCardModalOpenState(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al asignar tarjeta de combustible';
      setModalError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleLogWeeklyKm = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.commercialChannels.logWeeklyKilometers({
        tractorEconomicNumber: kmForm.tractorEconomicNumber,
        calendarWeekNumber: parseInt(kmForm.calendarWeekNumber, 10) || 1,
        calendarYear: parseInt(kmForm.calendarYear, 10) || 2026,
        startOdometerKm: parseFloat(kmForm.startOdometerKm) || 0,
        endOdometerKm: parseFloat(kmForm.endOdometerKm) || 0,
        litersConsumedDiesel: parseFloat(kmForm.litersConsumedDiesel) || 0,
        routeCorridor: kmForm.routeCorridor,
      });
      setIsLogKmModalOpenState(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar bitácora de kilómetros';
      setModalError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateTraineePeriod = async () => {
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.commercialChannels.createTraineePayrollPeriod({
        periodCode: traineePeriodForm.periodCode,
        trainingProgramType: traineePeriodForm.trainingProgramType,
        startDateUtc: traineePeriodForm.startDateUtc,
        endDateUtc: traineePeriodForm.endDateUtc,
        enrolledTraineesCount: parseInt(traineePeriodForm.enrolledTraineesCount, 10) || 0,
        totalDisbursedPayrollMxn: parseFloat(traineePeriodForm.totalDisbursedPayrollMxn) || 0,
        averageGraduationGrade: parseFloat(traineePeriodForm.averageGraduationGrade) || 0,
      });
      setIsNewTraineePeriodModalOpenState(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar periodo de capacitación escuelita';
      setModalError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    isSubmitting,
    modalError,
    clearModalError,
    isNewChannelModalOpen,
    setIsNewChannelModalOpen,
    isNewReturnModalOpen,
    setIsNewReturnModalOpen,
    isAssignExecutiveModalOpen,
    setIsAssignExecutiveModalOpen,
    isRegisterAgentModalOpen,
    setIsRegisterAgentModalOpen,
    isNewRemittanceModalOpen,
    setIsNewRemittanceModalOpen,
    isAssignFuelCardModalOpen,
    setIsAssignFuelCardModalOpen,
    isLogKmModalOpen,
    setIsLogKmModalOpen,
    isNewTraineePeriodModalOpen,
    setIsNewTraineePeriodModalOpen,
    channelForm,
    setChannelForm,
    returnForm,
    setReturnForm,
    executiveForm,
    setExecutiveForm,
    agentForm,
    setAgentForm,
    remittanceForm,
    setRemittanceForm,
    fuelCardForm,
    setFuelCardForm,
    kmForm,
    setKmForm,
    traineePeriodForm,
    setTraineePeriodForm,
    handleCreateChannel,
    handleCreateReturn,
    handleAssignExecutive,
    handleRegisterAgent,
    handleCreateRemittance,
    handleAssignFuelCard,
    handleLogWeeklyKm,
    handleCreateTraineePeriod,
  };
};
