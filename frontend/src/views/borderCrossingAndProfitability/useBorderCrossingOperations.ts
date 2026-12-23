import { useState } from 'react';
import { api } from '../../api/client';
import {
  BorderCrossingTransferItem,
  CreateBorderCrossingPayload,
  CalculateTripProfitabilityPayload,
  BorderCrossingStatusMessage
} from './types';

const initialTransferPayload: CreateBorderCrossingPayload = {
  orderFolio: '',
  movementType: 'EXPORTACION',
  originLocation: '',
  destinationLocation: '',
  borderPortName: '',
  customsBrokerName: '',
  entryNumberOrPedimento: '',
  crossingCost: 0,
  currency: 'USD',
  exchangeRate: 18.5,
  tractorEconomicNumber: '',
  trailerEconomicNumber: '',
  operatorName: '',
  isInHouseTractor: true,
  transferVendorName: '',
};

const initialProfitabilityPayload: CalculateTripProfitabilityPayload = {
  assignmentOrderId: 0,
  orderFolio: '',
  customerName: '',
  routeName: '',
  totalDistanceKm: 0,
  freightRevenueMxn: 0,
  accessorialRevenueMxn: 0,
  fuelCostMxn: 0,
  tollsCostMxn: 0,
  operatorWagesMxn: 0,
  borderTransferCostMxn: 0,
  otherDirectCostsMxn: 0,
};

export const useBorderCrossingOperations = (
  selectedCompanyId: number,
  setLoading: (loading: boolean) => void,
  setStatusMessage: (msg: BorderCrossingStatusMessage | null) => void,
  loadData: () => Promise<void>
) => {
  const [showTransferModal, setShowTransferModal] = useState(false);
  const [showDryRunModal, setShowDryRunModal] = useState(false);
  const [selectedTransferForDryRun, setSelectedTransferForDryRun] = useState<BorderCrossingTransferItem | null>(null);
  const [dryRunReason, setDryRunReason] = useState('');
  const [showProfitabilityModal, setShowProfitabilityModal] = useState(false);

  const [newTransfer, setNewTransfer] = useState<CreateBorderCrossingPayload>(initialTransferPayload);
  const [newProfitability, setNewProfitability] = useState<CalculateTripProfitabilityPayload>(initialProfitabilityPayload);

  const handleUpdateTransferStatus = async (id: number, nextStatus: string) => {
    try {
      setLoading(true);
      await api.updateBorderCrossingStatus(id, nextStatus, selectedCompanyId);
      setStatusMessage({ text: `Estatus de cruce actualizado a ${nextStatus}`, type: 'success' });
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al actualizar estatus de cruce.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleConfirmDryRun = async () => {
    if (!selectedTransferForDryRun || !dryRunReason.trim()) return;
    try {
      setLoading(true);
      const res = await api.markBorderCrossingDryRun({
        transferId: selectedTransferForDryRun.id,
        reason: dryRunReason.trim()
      }, selectedCompanyId);

      setStatusMessage({
        text: `Movimiento en falso registrado: Cargo de $${res.dryRunChargeAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN aplicado.`,
        type: 'success'
      });
      setShowDryRunModal(false);
      setDryRunReason('');
      setSelectedTransferForDryRun(null);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al marcar movimiento en falso.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await api.createBorderCrossingTransfer(newTransfer, selectedCompanyId);
      setStatusMessage({ text: 'Cruce transfer programado exitosamente con tramos sincronizados.', type: 'success' });
      setShowTransferModal(false);
      setNewTransfer(initialTransferPayload);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al programar cruce transfer.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  const handleRecordProfitability = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      const rec = await api.recordTripProfitability(newProfitability, selectedCompanyId);
      setStatusMessage({
        text: `Rentabilidad registrada para orden ${rec.orderFolio}: Margen ${rec.profitMarginPercent.toFixed(1)}% (${rec.profitabilityEvaluation}).`,
        type: 'success'
      });
      setShowProfitabilityModal(false);
      setNewProfitability(initialProfitabilityPayload);
      await loadData();
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al calcular y registrar rentabilidad de viaje.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  };

  return {
    showTransferModal,
    setShowTransferModal,
    showDryRunModal,
    setShowDryRunModal,
    selectedTransferForDryRun,
    setSelectedTransferForDryRun,
    dryRunReason,
    setDryRunReason,
    showProfitabilityModal,
    setShowProfitabilityModal,
    newTransfer,
    setNewTransfer,
    newProfitability,
    setNewProfitability,
    handleUpdateTransferStatus,
    handleConfirmDryRun,
    handleCreateTransfer,
    handleRecordProfitability,
  };
};
