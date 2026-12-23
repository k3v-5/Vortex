import { useState } from 'react';
import { api } from '../../api/client';
import {
  CustomerSummary,
  CreateCustomerPayload,
  PendingCustomerInvoice,
  CreditAvailabilityCheckResult,
} from '../../types/modular-engine';
import { CustomerCreditState, CustomerCreditOperations } from './customerCreditTypes';

export const useCustomerCreditOperations = (
  state: CustomerCreditState
): CustomerCreditOperations => {
  const { selectedCompanyId, loadData, setErrorMsg, setSuccessMsg } = state;

  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showBlockModal, setShowBlockModal] = useState(false);
  const [selectedCustomerForBlock, setSelectedCustomerForBlock] = useState<CustomerSummary | null>(null);
  const [blockReason, setBlockReason] = useState('');

  const [showValidateModal, setShowValidateModal] = useState(false);
  const [validateCustomerId, setValidateCustomerId] = useState<number>(0);
  const [validateAmount, setValidateAmount] = useState<number>(0);
  const [validationResult, setValidationResult] = useState<CreditAvailabilityCheckResult | null>(null);

  const [newCustomer, setNewCustomer] = useState<CreateCustomerPayload>({
    companyId: selectedCompanyId,
    customerCode: '',
    legalName: '',
    tradeName: '',
    contactEmail: '',
    contactPhone: '',
    customerType: 'NACIONAL',
    creditLimit: 0,
    creditDays: 30,
    rfc: '',
    fiscalRegime: '601',
    fiscalPostalCode: '',
    defaultCfdiUsage: 'G03',
    streetAddress: '',
    city: '',
    state: '',
    country: 'MEX',
  });

  const [selectedCustomerInvoices, setSelectedCustomerInvoices] = useState<PendingCustomerInvoice[]>([]);
  const [showInvoicesModal, setShowInvoicesModal] = useState(false);
  const [selectedCustomerName, setSelectedCustomerName] = useState('');

  const [pendingInvoicesForPay, setPendingInvoicesForPay] = useState<PendingCustomerInvoice[]>([]);
  const [payCustomerId, setPayCustomerId] = useState<number>(0);
  const [payInvoiceId, setPayInvoiceId] = useState<number>(0);
  const [payAmount, setPayAmount] = useState<number>(0);
  const [payMethod, setPayMethod] = useState<string>('03');
  const [payReference, setPayReference] = useState<string>('');
  const [payNotes, setPayNotes] = useState<string>('');

  const handleCreateCustomer = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    setErrorMsg(null);
    try {
      await api.createCreditCustomer({ ...newCustomer, companyId: selectedCompanyId });
      setSuccessMsg(`Cliente comercial ${newCustomer.customerCode} registrado exitosamente.`);
      setShowCreateModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al registrar cliente.');
    }
  };

  const handleToggleBlock = async () => {
    if (!selectedCustomerForBlock) return;
    setErrorMsg(null);
    try {
      const willBlock = !selectedCustomerForBlock.creditProfile?.isCreditBlocked;
      await api.toggleCreditBlock(selectedCustomerForBlock.id, {
        isBlocked: willBlock,
        reason: willBlock
          ? (blockReason || 'Suspensión administrativa por política de cobranza')
          : 'Reactivación de crédito autorizada',
      });
      setSuccessMsg(
        `Estatus crediticio de ${selectedCustomerForBlock.legalName} actualizado: ${
          willBlock ? 'BLOQUEADO (STOP)' : 'REACTIVADO'
        }.`
      );
      setShowBlockModal(false);
      setSelectedCustomerForBlock(null);
      setBlockReason('');
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al actualizar el estado de bloqueo de crédito.');
    }
  };

  const handleValidateCredit = async () => {
    if (!validateCustomerId || validateAmount <= 0) return;
    setErrorMsg(null);
    try {
      const res = await api.validateCreditForOrder({
        companyId: selectedCompanyId,
        customerId: validateCustomerId,
        orderAmount: validateAmount,
      });
      setValidationResult(res);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al validar regla de autorización de crédito.');
    }
  };

  const handleViewCustomerInvoices = async (customerId: number, name: string) => {
    try {
      const invoices = await api.getPendingCustomerInvoices(customerId, selectedCompanyId);
      setSelectedCustomerInvoices(invoices);
      setSelectedCustomerName(name);
      setShowInvoicesModal(true);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al consultar facturas pendientes.');
    }
  };

  const handleCustomerSelectForPayment = async (cid: number) => {
    setPayCustomerId(cid);
    setPayInvoiceId(0);
    setPayAmount(0);
    if (!cid) {
      setPendingInvoicesForPay([]);
      return;
    }
    try {
      const invoices = await api.getPendingCustomerInvoices(cid, selectedCompanyId);
      setPendingInvoicesForPay(invoices);
      if (invoices.length > 0) {
        setPayInvoiceId(invoices[0].invoiceId);
        setPayAmount(invoices[0].pendingBalance);
      }
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al obtener facturas del cliente.');
    }
  };

  const handleApplyPayment = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    if (!payCustomerId || !payInvoiceId || payAmount <= 0) {
      setErrorMsg('Seleccione un cliente, una factura y capture un importe válido a aplicar.');
      return;
    }
    setErrorMsg(null);
    try {
      const res = await api.applyCustomerPayment({
        companyId: selectedCompanyId,
        customerId: payCustomerId,
        invoiceId: payInvoiceId,
        amountToApply: payAmount,
        paymentDateUtc: new Date().toISOString(),
        paymentMethodSat: payMethod,
        referenceOrTrackingKey: payReference || `PAY-${Date.now()}`,
        notes: payNotes,
      });
      setSuccessMsg(
        `Cobro aplicado exitosamente. Recibo: ${res.applicationFolio}. Saldo pendiente: $${res.remainingBalance.toLocaleString(
          'en-US',
          { minimumFractionDigits: 2 }
        )} MXN.`
      );
      setPayAmount(0);
      setPayReference('');
      setPayNotes('');
      await loadData();
      if (payCustomerId) {
        handleCustomerSelectForPayment(payCustomerId);
      }
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al aplicar pago a la factura.');
    }
  };

  return {
    showCreateModal,
    setShowCreateModal,
    newCustomer,
    setNewCustomer,
    handleCreateCustomer,

    showBlockModal,
    setShowBlockModal,
    selectedCustomerForBlock,
    setSelectedCustomerForBlock,
    blockReason,
    setBlockReason,
    handleToggleBlock,

    showValidateModal,
    setShowValidateModal,
    validateCustomerId,
    setValidateCustomerId,
    validateAmount,
    setValidateAmount,
    validationResult,
    setValidationResult,
    handleValidateCredit,

    showInvoicesModal,
    setShowInvoicesModal,
    selectedCustomerInvoices,
    selectedCustomerName,
    handleViewCustomerInvoices,

    pendingInvoicesForPay,
    payCustomerId,
    payInvoiceId,
    setPayInvoiceId,
    payAmount,
    setPayAmount,
    payMethod,
    setPayMethod,
    payReference,
    setPayReference,
    payNotes,
    setPayNotes,
    handleCustomerSelectForPayment,
    handleApplyPayment,
  };
};
