import { useState } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import type {
  BillingInvoiceMasterDto,
  CreateBillingInvoiceRequest,
  CancelInvoiceSatRequest,
  CreateConceptGroupRequest,
  SetClientFrequencyRequest,
  UploadVaultDocumentRequest,
} from '../../types/modular-engine';

interface UseAdvancedBillingOperationsProps {
  loadData: () => Promise<void>;
}

export const useAdvancedBillingOperations = ({ loadData }: UseAdvancedBillingOperationsProps) => {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || 'SYSTEM';

  const [actionMessage, setActionMessage] = useState<{ text: string; type: 'success' | 'error' | 'info' } | null>(null);

  const showToast = (text: string, type: 'success' | 'error' | 'info' = 'info') => {
    setActionMessage({ text, type });
    setTimeout(() => setActionMessage(null), 5000);
  };

  const [isNewInvoiceModalOpen, setIsNewInvoiceModalOpen] = useState<boolean>(false);
  const [isCancelModalOpen, setIsCancelModalOpen] = useState<boolean>(false);
  const [selectedInvoiceForCancel, setSelectedInvoiceForCancel] = useState<BillingInvoiceMasterDto | null>(null);
  const [isAddOrdersModalOpen, setIsAddOrdersModalOpen] = useState<boolean>(false);
  const [selectedInvoiceForOrders, setSelectedInvoiceForOrders] = useState<BillingInvoiceMasterDto | null>(null);
  const [isUploadVaultModalOpen, setIsUploadVaultModalOpen] = useState<boolean>(false);
  const [isNewGroupModalOpen, setIsNewGroupModalOpen] = useState<boolean>(false);
  const [isNewFrequencyModalOpen, setIsNewFrequencyModalOpen] = useState<boolean>(false);

  const [invoiceForm, setInvoiceForm] = useState<CreateBillingInvoiceRequest>({
    series: 'F',
    folio: '',
    clientId: 0,
    clientRfc: '',
    clientBusinessName: '',
    paymentMethod: 'PPD',
    paymentForm: '99',
    cfdiUse: 'G03',
    currency: 'MXN',
    exchangeRate: 1.0,
    subtotalAmount: 0,
    vatAmount: 0,
    retentionVatAmount: 0,
    retentionIsrAmount: 0,
    totalAmount: 0,
    notes: '',
    items: [
      {
        satProductCode: '',
        satUnitCode: 'E48',
        description: '',
        quantity: 0,
        unitPrice: 0,
        vatAmount: 0,
        retentionVatAmount: 0,
        retentionIsrAmount: 0,
      },
    ],
    shippingOrderIds: [],
  });

  const [cancelForm, setCancelForm] = useState<CancelInvoiceSatRequest>({
    invoiceId: 0,
    cancellationMotive: '02',
    replacementUuid: '',
    requestedBy: actorName,
    notes: '',
  });

  const [orderIdsToAdd, setOrderIdsToAdd] = useState<string>('');

  const [vaultForm, setVaultForm] = useState<UploadVaultDocumentRequest>({
    documentType: 'INGRESO',
    fiscalUuid: '',
    issuerRfc: '',
    receiverRfc: '',
    totalAmount: 0,
    fileName: '',
    storagePath: '',
    hashSha256: '',
    issueDateUtc: new Date().toISOString(),
  });

  const [groupForm, setGroupForm] = useState<CreateConceptGroupRequest>({
    groupCode: '',
    name: '',
    defaultSatProductCode: '',
    defaultSatUnitCode: '',
    appliesVatRetention4Pct: true,
    appliesIsrRetention: false,
  });

  const [frequencyForm, setFrequencyForm] = useState<SetClientFrequencyRequest>({
    clientId: 0,
    clientBusinessName: '',
    frequencyType: 'SEMANAL',
    cutoffDay: 0,
    creditDaysAllowed: 30,
    maxCreditAmount: 0,
    requiresProofOfDeliveryPod: true,
    requiresPurchaseOrderRef: true,
  });

  const handleCreateInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedBilling.createInvoice(invoiceForm);
      showToast(`Prefactura ${invoiceForm.series}-${invoiceForm.folio} generada con éxito.`, 'success');
      setIsNewInvoiceModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al generar prefactura. Verifique retenciones.', 'error');
    }
  };

  const handleStampInvoice = async (invoiceId: number) => {
    if (!(await vortexConfirm(`¿Confirmar timbrado fiscal CFDI 4.0 ante el SAT para la factura ID ${invoiceId}?`))) return;
    try {
      await api.advancedBilling.stampInvoice(invoiceId);
      showToast(`Factura ${invoiceId} timbrada exitosamente ante el SAT.`, 'success');
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error en timbrado SAT ante el PAC.', 'error');
    }
  };

  const handleOpenCancelModal = (inv: BillingInvoiceMasterDto) => {
    setSelectedInvoiceForCancel(inv);
    setCancelForm({
      invoiceId: inv.id,
      cancellationMotive: '02',
      replacementUuid: '',
      requestedBy: actorName,
      notes: '',
    });
    setIsCancelModalOpen(true);
  };

  const handleCancelInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoiceForCancel) return;
    try {
      await api.advancedBilling.cancelInvoiceSat(selectedInvoiceForCancel.id, cancelForm);
      showToast(`Comprobante fiscal ${selectedInvoiceForCancel.folio} cancelado formalmente ante el SAT.`, 'info');
      setIsCancelModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al cancelar comprobante SAT.', 'error');
    }
  };

  const handleReleaseInvoice = async (invoiceId: number) => {
    const reason = window.prompt('Motivo de autorización y liberación de retención:');
    if (!reason || reason.trim().length === 0) return;
    try {
      await api.advancedBilling.releaseRetainedInvoice(invoiceId, {
        invoiceId,
        releasedBy: actorName,
        notes: reason.trim(),
      });
      showToast(`Factura ${invoiceId} liberada con éxito.`, 'success');
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al liberar factura.', 'error');
    }
  };

  const handleOpenAddOrdersModal = (inv: BillingInvoiceMasterDto) => {
    setSelectedInvoiceForOrders(inv);
    setOrderIdsToAdd('');
    setIsAddOrdersModalOpen(true);
  };

  const handleAddOrders = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoiceForOrders) return;
    const ids = orderIdsToAdd
      .split(',')
      .map((s) => parseInt(s.trim(), 10))
      .filter((n) => !isNaN(n) && n > 0);
    try {
      await api.advancedBilling.addOrdersToInvoice(selectedInvoiceForOrders.id, {
        invoiceId: selectedInvoiceForOrders.id,
        shippingOrderIds: ids,
      });
      showToast(`${ids.length} pedidos asociados a la factura ${selectedInvoiceForOrders.folio}.`, 'success');
      setIsAddOrdersModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al asociar pedidos.', 'error');
    }
  };

  const handleUploadVault = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedBilling.uploadVaultDocument(vaultForm);
      showToast(`Documento ${vaultForm.fiscalUuid} registrado en la bóveda fiscal.`, 'success');
      setIsUploadVaultModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al registrar en bóveda fiscal.', 'error');
    }
  };

  const handleCreateGroup = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedBilling.createConceptGroup(groupForm);
      showToast(`Agrupador de conceptos ${groupForm.groupCode} creado con éxito.`, 'success');
      setIsNewGroupModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al crear agrupador.', 'error');
    }
  };

  const handleSetFrequency = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedBilling.setClientFrequency(frequencyForm);
      showToast(`Periodicidad para ${frequencyForm.clientBusinessName} actualizada.`, 'success');
      setIsNewFrequencyModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error)?.message || 'Error al actualizar periodicidad.', 'error');
    }
  };

  return {
    actionMessage,
    showToast,
    isNewInvoiceModalOpen,
    setIsNewInvoiceModalOpen,
    isCancelModalOpen,
    setIsCancelModalOpen,
    selectedInvoiceForCancel,
    isAddOrdersModalOpen,
    setIsAddOrdersModalOpen,
    selectedInvoiceForOrders,
    isUploadVaultModalOpen,
    setIsUploadVaultModalOpen,
    isNewGroupModalOpen,
    setIsNewGroupModalOpen,
    isNewFrequencyModalOpen,
    setIsNewFrequencyModalOpen,
    invoiceForm,
    setInvoiceForm,
    cancelForm,
    setCancelForm,
    orderIdsToAdd,
    setOrderIdsToAdd,
    vaultForm,
    setVaultForm,
    groupForm,
    setGroupForm,
    frequencyForm,
    setFrequencyForm,
    handleCreateInvoice,
    handleStampInvoice,
    handleOpenCancelModal,
    handleCancelInvoice,
    handleReleaseInvoice,
    handleOpenAddOrdersModal,
    handleAddOrders,
    handleUploadVault,
    handleCreateGroup,
    handleSetFrequency,
  };
};
