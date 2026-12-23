import { useState } from 'react';
import { api } from '../../api/client';
import type {
  BeneficiaryMasterDto,
  BeneficiaryDisbursementAccountDto,
  CreateBeneficiaryMasterRequest,
  CreateBeneficiaryBankAccountRequest,
  CreateBeneficiaryContactRequest,
  CreateBeneficiaryDocumentRequest,
} from '../../types/modular-engine';

export function useBeneficiaryMasterOperations(
  selectedCompanyId: number,
  onBeneficiariesChanged: () => void,
  onRefreshSelectedBeneficiary: (id: number) => Promise<BeneficiaryMasterDto | null>
) {
  const [isNewBeneficiaryModalOpen, setIsNewBeneficiaryModalOpen] = useState(false);
  const [isDetailModalOpen, setIsDetailModalOpen] = useState(false);
  const [isAddBankModalOpen, setIsAddBankModalOpen] = useState(false);
  const [isVerifyBankModalOpen, setIsVerifyBankModalOpen] = useState(false);
  const [isAddContactModalOpen, setIsAddContactModalOpen] = useState(false);
  const [isAddDocModalOpen, setIsAddDocModalOpen] = useState(false);

  const [selectedBeneficiary, setSelectedBeneficiary] = useState<BeneficiaryMasterDto | null>(null);
  const [selectedAccount, setSelectedAccount] = useState<BeneficiaryDisbursementAccountDto | null>(null);
  const [actionLoading, setActionLoading] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);

  const [newBeneficiary, setNewBeneficiary] = useState<CreateBeneficiaryMasterRequest>({
    beneficiaryCode: '',
    legalName: '',
    commercialName: '',
    taxId: '',
    postalCode: '',
    creditDays: 30,
    creditLimitAmount: 0,
    isVendor: true,
    isCarrierPartner: false,
    initialBankName: '',
    initialBankCodeSat: '',
    initialClabeNumber: '',
    companyId: selectedCompanyId,
  });

  const [newBankAccount, setNewBankAccount] = useState<CreateBeneficiaryBankAccountRequest>({
    beneficiaryId: 0,
    bankName: '',
    bankCodeSat: '',
    clabeNumber: '',
    accountNumber: '',
    currency: 'MXN',
    isDefault: true,
    accountHolderName: '',
    companyId: selectedCompanyId,
  });

  const [verifyDecision, setVerifyDecision] = useState<'VERIFICADA' | 'RECHAZADA'>('VERIFICADA');
  const [verifyReason, setVerifyReason] = useState('');

  const [newContact, setNewContact] = useState<CreateBeneficiaryContactRequest>({
    beneficiaryId: 0,
    fullName: '',
    jobTitle: '',
    email: '',
    phone: '',
    department: 'PAGOS',
    isLegalRepresentative: false,
    receivesPaymentNotifications: true,
    companyId: selectedCompanyId,
  });

  const [newDocument, setNewDocument] = useState<CreateBeneficiaryDocumentRequest>({
    beneficiaryId: 0,
    documentType: 'SAT_CONSTANCIA',
    documentFolio: '',
    fileName: '',
    filePath: '',
    companyId: selectedCompanyId,
  });

  const handleCreateBeneficiary = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionLoading(true);
    try {
      const res = await api.beneficiaries.create(newBeneficiary);
      if (res && res.id) {
        setIsNewBeneficiaryModalOpen(false);
        onBeneficiariesChanged();
        setNewBeneficiary({
          beneficiaryCode: '',
          legalName: '',
          commercialName: '',
          taxId: '',
          postalCode: '64000',
          creditDays: 30,
          creditLimitAmount: 100000,
          isVendor: true,
          isCarrierPartner: false,
          initialBankName: '',
          initialBankCodeSat: '012',
          initialClabeNumber: '',
          companyId: selectedCompanyId,
        });
      }
    } catch (err: any) {
      setActionError(`Error al registrar beneficiario: ${err.message || err}`);
    } finally {
      setActionLoading(false);
    }
  };

  const handleAddBankAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBeneficiary) return;
    setActionLoading(true);
    setActionError(null);
    try {
      await api.beneficiaries.addBankAccount({
        ...newBankAccount,
        beneficiaryId: selectedBeneficiary.id,
      });
      setIsAddBankModalOpen(false);
      const updated = await onRefreshSelectedBeneficiary(selectedBeneficiary.id);
      if (updated) setSelectedBeneficiary(updated);
      onBeneficiariesChanged();
    } catch (err: any) {
      setActionError(`Error al agregar cuenta: ${err.message || err}`);
    } finally {
      setActionLoading(false);
    }
  };

  const handleVerifyBankAccount = async () => {
    if (!selectedAccount) return;
    setActionLoading(true);
    setActionError(null);
    try {
      await api.beneficiaries.verifyBankAccount({
        accountId: selectedAccount.id,
        decision: verifyDecision,
        rejectionReason: verifyDecision === 'RECHAZADA' ? verifyReason : undefined,
        authorizedByUserId: 1,
        companyId: selectedCompanyId,
      });
      setIsVerifyBankModalOpen(false);
      onBeneficiariesChanged();
      if (selectedBeneficiary) {
        const updated = await onRefreshSelectedBeneficiary(selectedBeneficiary.id);
        if (updated) setSelectedBeneficiary(updated);
      }
    } catch (err: any) {
      setActionError(`Error al dictaminar cuenta: ${err.message || err}`);
    } finally {
      setActionLoading(false);
    }
  };

  const handleAddContact = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBeneficiary) return;
    setActionLoading(true);
    setActionError(null);
    try {
      await api.beneficiaries.addContact({
        ...newContact,
        beneficiaryId: selectedBeneficiary.id,
      });
      setIsAddContactModalOpen(false);
      const updated = await onRefreshSelectedBeneficiary(selectedBeneficiary.id);
      if (updated) setSelectedBeneficiary(updated);
      onBeneficiariesChanged();
    } catch (err: any) {
      setActionError(`Error al registrar contacto: ${err.message || err}`);
    } finally {
      setActionLoading(false);
    }
  };

  const handleAddDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBeneficiary) return;
    setActionLoading(true);
    setActionError(null);
    try {
      await api.beneficiaries.addDocument({
        ...newDocument,
        beneficiaryId: selectedBeneficiary.id,
      });
      setIsAddDocModalOpen(false);
      const updated = await onRefreshSelectedBeneficiary(selectedBeneficiary.id);
      if (updated) setSelectedBeneficiary(updated);
      onBeneficiariesChanged();
    } catch (err: any) {
      setActionError(`Error al cargar documento: ${err.message || err}`);
    } finally {
      setActionLoading(false);
    }
  };

  return {
    isNewBeneficiaryModalOpen,
    setIsNewBeneficiaryModalOpen,
    isDetailModalOpen,
    setIsDetailModalOpen,
    isAddBankModalOpen,
    setIsAddBankModalOpen,
    isVerifyBankModalOpen,
    setIsVerifyBankModalOpen,
    isAddContactModalOpen,
    setIsAddContactModalOpen,
    isAddDocModalOpen,
    setIsAddDocModalOpen,
    selectedBeneficiary,
    setSelectedBeneficiary,
    selectedAccount,
    setSelectedAccount,
    actionLoading,
    actionError,
    setActionError,
    newBeneficiary,
    setNewBeneficiary,
    newBankAccount,
    setNewBankAccount,
    verifyDecision,
    setVerifyDecision,
    verifyReason,
    setVerifyReason,
    newContact,
    setNewContact,
    newDocument,
    setNewDocument,
    handleCreateBeneficiary,
    handleAddBankAccount,
    handleVerifyBankAccount,
    handleAddContact,
    handleAddDocument,
  };
}
