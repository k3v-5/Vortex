import { useState } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  JournalEntryDetailDto,
  AccountingPeriodDto,
  DiotLayoutResultDto,
  JournalEntryType,
  CreateJournalEntryCommand,
  CreateAccountingAccountCommand,
  UpdatePeriodStatusAndLocksCommand,
} from '../../types/modular-engine';
import type { NewEntryFormState, NewAccountFormState, ToastMessage } from './types';

interface UseGeneralLedgerOperationsProps {
  selectedCompanyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  loadData: () => Promise<void>;
}

export const useGeneralLedgerOperations = ({
  selectedCompanyId,
  fiscalYear,
  fiscalMonth,
  loadData,
}: UseGeneralLedgerOperationsProps) => {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || user?.email || 'SYSTEM';

  const [actionMessage, setActionMessage] = useState<ToastMessage | null>(null);

  const [detailEntryModal, setDetailEntryModal] = useState<JournalEntryDetailDto | null>(null);
  const [newEntryModalOpen, setNewEntryModalOpen] = useState<boolean>(false);
  const [newAccountModalOpen, setNewAccountModalOpen] = useState<boolean>(false);
  const [periodLocksModal, setPeriodLocksModal] = useState<AccountingPeriodDto | null>(null);
  const [diotResultModal, setDiotResultModal] = useState<DiotLayoutResultDto | null>(null);

  const [newEntryForm, setNewEntryForm] = useState<NewEntryFormState>({
    series: 'DR',
    entryType: 3 as JournalEntryType,
    entryDateUtc: new Date().toISOString().split('T')[0],
    concept: '',
    sourceModule: 'Contabilidad',
    beneficiaryName: '',
    bankAccount: '',
    itemAccount1: '',
    itemName1: '',
    itemDebit1: 0,
    itemCredit1: 0,
    itemRef1: '',
    itemAccount2: '',
    itemName2: '',
    itemDebit2: 0,
    itemCredit2: 0,
    itemRef2: '',
    fiscalUuid: '',
    issuerRfc: '',
    receiverRfc: '',
    voucherAmount: 0,
  });

  const [newAccountForm, setNewAccountForm] = useState<NewAccountFormState>({
    accountCode: '',
    accountName: '',
    parentAccountCode: '',
    level: 2,
    nature: 1,
    classification: 5,
    isPostable: true,
    satGroupCode: '',
    satGroupDescription: '',
  });

  const showToast = (text: string, type: 'success' | 'error' | 'info' = 'info') => {
    setActionMessage({ text, type });
    setTimeout(() => setActionMessage(null), 5000);
  };

  const handleViewEntryDetail = async (id: number) => {
    try {
      const detail = await api.getGeneralLedgerEntryById(id);
      setDetailEntryModal(detail);
    } catch {
      showToast('Error cargando detalle de la póliza.', 'error');
    }
  };

  const handleApplyEntry = async (id: number) => {
    try {
      const res = await api.applyGeneralLedgerEntry(id, {
        journalEntryId: id,
        appliedByUser: actorName,
      });
      showToast(`Póliza ${res.folio} aprobada y aplicada con éxito.`, 'success');
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error).message || 'Error al aplicar la póliza contable.', 'error');
    }
  };

  const handleCancelEntry = async (id: number) => {
    const reason = prompt('Ingrese motivo de cancelación de la póliza contable:');
    if (!reason || reason.trim().length < 5) {
      showToast('Debe ingresar un motivo válido de cancelación (al menos 5 caracteres).', 'error');
      return;
    }

    try {
      const res = await api.cancelGeneralLedgerEntry(id, {
        journalEntryId: id,
        cancellationReason: reason.trim(),
        cancelledByUser: actorName,
      });
      showToast(`Póliza ${res.folio} cancelada formalmente.`, 'info');
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error).message || 'Error al cancelar la póliza contable.', 'error');
    }
  };

  const handleCreateEntry = async (e: React.FormEvent) => {
    e.preventDefault();

    if (newEntryForm.itemDebit1 !== newEntryForm.itemCredit2) {
      showToast('Las partidas deben estar cuadradas (Cargos deben ser iguales a Abonos).', 'error');
      return;
    }

    const command: CreateJournalEntryCommand = {
      companyId: selectedCompanyId,
      series: newEntryForm.series,
      entryType: Number(newEntryForm.entryType) as JournalEntryType,
      entryDateUtc: new Date(newEntryForm.entryDateUtc).toISOString(),
      fiscalYear,
      fiscalMonth,
      concept: newEntryForm.concept,
      sourceModule: newEntryForm.sourceModule,
      beneficiaryName: newEntryForm.beneficiaryName || undefined,
      bankAccount: newEntryForm.bankAccount || undefined,
      items: [
        {
          lineNumber: 1,
          accountCode: newEntryForm.itemAccount1,
          accountName: newEntryForm.itemName1,
          costCenterCode: 'CC-MTTO-01',
          debit: Number(newEntryForm.itemDebit1),
          credit: 0,
          reference: newEntryForm.itemRef1,
          lineConcept: 'Cargo a gasto / afectación',
        },
        {
          lineNumber: 2,
          accountCode: newEntryForm.itemAccount2,
          accountName: newEntryForm.itemName2,
          costCenterCode: 'CC-MTTO-01',
          debit: 0,
          credit: Number(newEntryForm.itemCredit2),
          reference: newEntryForm.itemRef2,
          lineConcept: 'Abono contrapartida',
        },
      ],
      vouchers: newEntryForm.fiscalUuid
        ? [
            {
              fiscalUuid: newEntryForm.fiscalUuid,
              issuerRfc: newEntryForm.issuerRfc,
              receiverRfc: newEntryForm.receiverRfc,
              amount: Number(newEntryForm.voucherAmount),
              voucherDateUtc: new Date().toISOString(),
              paymentMethodSat: 'PPD',
            },
          ]
        : undefined,
    };

    try {
      const res = await api.createGeneralLedgerEntry(command);
      showToast(`Póliza ${res.summary.folio} registrada con hash ${res.summary.cryptographicHash.substring(0, 10)}...`, 'success');
      setNewEntryModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error).message || 'Error al crear póliza.', 'error');
    }
  };

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    const command: CreateAccountingAccountCommand = {
      companyId: selectedCompanyId,
      accountCode: newAccountForm.accountCode.trim(),
      accountName: newAccountForm.accountName.trim(),
      parentAccountCode: newAccountForm.parentAccountCode.trim() || undefined,
      level: Number(newAccountForm.level),
      nature: Number(newAccountForm.nature) as 1 | 2,
      classification: Number(newAccountForm.classification) as 1 | 2 | 3 | 4 | 5 | 6,
      isPostable: newAccountForm.isPostable,
      satGroupCode: newAccountForm.satGroupCode.trim(),
      satGroupDescription: newAccountForm.satGroupDescription.trim() || undefined,
    };

    try {
      const res = await api.createGeneralLedgerAccount(command);
      showToast(`Cuenta ${res.accountCode} - ${res.accountName} creada con éxito.`, 'success');
      setNewAccountModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error).message || 'Error al crear cuenta contable.', 'error');
    }
  };

  const handleUpdatePeriodLocks = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!periodLocksModal) return;

    const command: UpdatePeriodStatusAndLocksCommand = {
      companyId: periodLocksModal.companyId,
      fiscalYear: periodLocksModal.fiscalYear,
      fiscalMonth: periodLocksModal.fiscalMonth,
      status: periodLocksModal.status,
      isBankingClosed: periodLocksModal.isBankingClosed,
      isAccountsPayableClosed: periodLocksModal.isAccountsPayableClosed,
      isAccountsReceivableClosed: periodLocksModal.isAccountsReceivableClosed,
      isPayrollClosed: periodLocksModal.isPayrollClosed,
      isBillingClosed: periodLocksModal.isBillingClosed,
      updatedByUser: actorName,
    };

    try {
      const res = await api.updatePeriodStatusAndLocks(command);
      showToast(`Candados de periodo ${res.fiscalYear}-${String(res.fiscalMonth).padStart(2, '0')} actualizados.`, 'success');
      setPeriodLocksModal(null);
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error).message || 'Error al actualizar candados de periodo.', 'error');
    }
  };

  const handleGenerateDiotLayout = async () => {
    try {
      const res = await api.generateDiotLayout({
        companyId: selectedCompanyId,
        fiscalYear,
        fiscalMonth,
      });
      setDiotResultModal(res);
      showToast(`Layout DIOT generado con ${res.totalRecords} registros por $${res.totalErogaciones.toLocaleString('es-MX', { minimumFractionDigits: 2 })}.`, 'success');
      await loadData();
    } catch (err: unknown) {
      showToast((err as Error).message || 'Error al generar layout DIOT.', 'error');
    }
  };

  return {
    actionMessage,
    showToast,
    detailEntryModal,
    setDetailEntryModal,
    newEntryModalOpen,
    setNewEntryModalOpen,
    newAccountModalOpen,
    setNewAccountModalOpen,
    periodLocksModal,
    setPeriodLocksModal,
    diotResultModal,
    setDiotResultModal,
    newEntryForm,
    setNewEntryForm,
    newAccountForm,
    setNewAccountForm,
    handleViewEntryDetail,
    handleApplyEntry,
    handleCancelEntry,
    handleCreateEntry,
    handleCreateAccount,
    handleUpdatePeriodLocks,
    handleGenerateDiotLayout,
  };
};
