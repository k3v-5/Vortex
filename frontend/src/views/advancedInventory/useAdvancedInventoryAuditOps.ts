import React, { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CreatePhysicalInventoryAuditRequest,
  RecordPhysicalCountItemRequest,
  CreateStockTransferRequest,
  WarehouseStockTransferDto,
  AdvancedPhysicalInventoryAuditDto,
} from '../../types/modular-engine';

interface UseAdvancedInventoryAuditOpsProps {
  selectedCompanyId: number;
  setSuccessMessage: (msg: string | null) => void;
  setErrorMessage: (msg: string | null) => void;
  loadTabData: () => Promise<void>;
  loadKpis: () => Promise<void>;
  selectedAuditForDetails: AdvancedPhysicalInventoryAuditDto | null;
  handleInspectAudit: (audit: AdvancedPhysicalInventoryAuditDto) => Promise<void>;
  setIsSubmitting: (submitting: boolean) => void;
}

export function useAdvancedInventoryAuditOps({
  selectedCompanyId,
  setSuccessMessage,
  setErrorMessage,
  loadTabData,
  loadKpis,
  selectedAuditForDetails,
  handleInspectAudit,
  setIsSubmitting,
}: UseAdvancedInventoryAuditOpsProps) {
  const { user } = useAuth();

  const [isAuditModalOpen, setIsAuditModalOpen] = useState<boolean>(false);
  const [isCountModalOpen, setIsCountModalOpen] = useState<boolean>(false);
  const [isTransferModalOpen, setIsTransferModalOpen] = useState<boolean>(false);
  const [isReceiveModalOpen, setIsReceiveModalOpen] = useState<boolean>(false);
  const [selectedTransferToReceive, setSelectedTransferToReceive] = useState<WarehouseStockTransferDto | null>(null);

  const [auditForm, setAuditForm] = useState<CreatePhysicalInventoryAuditRequest>({
    warehouseId: 0,
    warehouseName: '',
    auditType: 'TOTAL_WALL_TO_WALL',
    leadAuditorName: '',
    remarks: '',
  });

  const [countForm, setCountForm] = useState<RecordPhysicalCountItemRequest>({
    auditId: 0,
    productId: 0,
    productCode: '',
    productName: '',
    locationAisleShelf: '',
    theoreticalQuantity: 0,
    physicalCountQuantity: 0,
    unitCost: 0,
    unitOfMeasure: 'PZA',
    auditorEmployeeName: '',
    discrepancyReason: '',
  });

  const [transferForm, setTransferForm] = useState<CreateStockTransferRequest>({
    originWarehouseId: 0,
    originWarehouseName: '',
    destinationWarehouseId: 0,
    destinationWarehouseName: '',
    carrierName: '',
    shippingTrackingNumber: '',
    securitySealNumber: '',
    sentByUserName: '',
    transferReasonNotes: '',
    items: [
      {
        productId: 0,
        productCode: '',
        productName: '',
        quantityShipped: 0,
        unitOfMeasure: 'JGO',
        unitCost: 0,
      },
    ],
  });

  const [receiveQuantity, setReceiveQuantity] = useState<number>(0);

  const handleCreateAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.advancedInventory.createPhysicalAudit(auditForm, selectedCompanyId);
      setSuccessMessage('Sesión de inventario físico generada exitosamente.');
      setIsAuditModalOpen(false);
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al crear sesión de inventario.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRecordCount = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!countForm.auditId) return;
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.advancedInventory.recordPhysicalCountItem(countForm.auditId, countForm, selectedCompanyId);
      setSuccessMessage('Conteo físico registrado correctamente.');
      setIsCountModalOpen(false);
      if (selectedAuditForDetails && selectedAuditForDetails.id === countForm.auditId) {
        handleInspectAudit(selectedAuditForDetails);
      }
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar partida de conteo.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleReconcileAudit = async (auditId: number) => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.advancedInventory.reconcileAudit(
        auditId,
        { auditId, auditorNotes: 'Conciliación general de diferencias cerrada por auditor' },
        selectedCompanyId
      );
      setSuccessMessage('Sesión de inventario conciliada exitosamente.');
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al conciliar sesión.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleApplyAdjustment = async (auditId: number) => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.advancedInventory.applyAuditAdjustment(
        auditId,
        { auditId, approvedByUserName: user?.fullName || user?.username || '' },
        selectedCompanyId
      );
      setSuccessMessage('Ajuste contable aplicado y póliza generada en almacén.');
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al aplicar ajuste de inventario.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.advancedInventory.createStockTransfer(transferForm, selectedCompanyId);
      setSuccessMessage('Traspaso inter-almacén registrado y enviado en tránsito.');
      setIsTransferModalOpen(false);
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al crear traspaso.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleReceiveTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTransferToReceive) return;
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      await api.advancedInventory.receiveStockTransfer(
        selectedTransferToReceive.id,
        {
          transferId: selectedTransferToReceive.id,
          receivedByUserName: user?.fullName || user?.username || '',
          securitySealVerificationStatus: 'VERIFICADO_CONFORME',
          receivedItems: [
            {
              productId: selectedTransferToReceive.items[0]?.productId || 0,
              quantityReceived: receiveQuantity,
              itemNotes: 'Inspección de calidad y empaque intacto.',
            },
          ],
        },
        selectedCompanyId
      );
      setSuccessMessage('Recepción de traspaso confirmada e ingresada a stock.');
      setIsReceiveModalOpen(false);
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al confirmar recepción.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const openCountModalForAudit = (row: AdvancedPhysicalInventoryAuditDto) => {
    setCountForm((prev) => ({ ...prev, auditId: row.id }));
    setIsCountModalOpen(true);
  };

  const openReceiveModalForTransfer = (row: WarehouseStockTransferDto) => {
    setSelectedTransferToReceive(row);
    setReceiveQuantity(row.items[0]?.quantityShipped || row.totalItemsCount);
    setIsReceiveModalOpen(true);
  };

  return {
    isAuditModalOpen,
    setIsAuditModalOpen,
    isCountModalOpen,
    setIsCountModalOpen,
    isTransferModalOpen,
    setIsTransferModalOpen,
    isReceiveModalOpen,
    setIsReceiveModalOpen,
    selectedTransferToReceive,
    auditForm,
    setAuditForm,
    countForm,
    setCountForm,
    transferForm,
    setTransferForm,
    receiveQuantity,
    setReceiveQuantity,
    handleCreateAudit,
    handleRecordCount,
    handleReconcileAudit,
    handleApplyAdjustment,
    handleCreateTransfer,
    handleReceiveTransfer,
    openCountModalForAudit,
    openReceiveModalForTransfer,
  };
}
