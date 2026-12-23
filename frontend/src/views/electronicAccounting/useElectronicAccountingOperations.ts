import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateElectronicAccountPayload,
  CreateElectronicJournalVoucherPayload,
  GenerateElectronicSatXmlPayload,
  ElectronicJournalVoucherDto,
  VoucherFormState,
} from './types';

export const useElectronicAccountingOperations = (
  companyId: number,
  fiscalYear: number,
  periodNumber: number,
  onSuccess: () => Promise<void>
) => {
  const [isAccountModalOpen, setIsAccountModalOpen] = useState(false);
  const [isVoucherModalOpen, setIsVoucherModalOpen] = useState(false);
  const [isXmlModalOpen, setIsXmlModalOpen] = useState(false);
  const [selectedVoucherDetail, setSelectedVoucherDetail] = useState<ElectronicJournalVoucherDto | null>(null);

  const [accountForm, setAccountForm] = useState<CreateElectronicAccountPayload>({
    accountNumber: '',
    accountName: '',
    accountType: 'ACTIVO',
    accountSubtype: 'CIRCULANTE',
    level: 2,
    nature: 'DEUDORA',
    isAffectable: true,
    satGroupingCode: '102.01',
    currency: 'MXN',
  });

  const [voucherForm, setVoucherForm] = useState<VoucherFormState>({
    voucherType: 'DIARIO',
    series: 'PLZ',
    folio: 1001,
    concept: '',
    beneficiary: '',
    beneficiaryType: 'PROVEEDOR',
    items: [
      { lineNumber: 1, accountId: 0, accountNumber: '', accountName: '', movementType: 'CARGO', amount: 0, concept: '', reference: '', fiscalUuid: '' },
      { lineNumber: 2, accountId: 0, accountNumber: '', accountName: '', movementType: 'ABONO', amount: 0, concept: '', reference: '', fiscalUuid: '' },
    ],
  });

  const [xmlForm, setXmlForm] = useState<GenerateElectronicSatXmlPayload>({
    fiscalYear,
    periodNumber,
    xmlType: 'BALANZA_COMPROBACION',
    rfc: '',
  });
  const [operationError, setOperationError] = useState<string | null>(null);

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.electronicAccounting.createAccount(
        {
          ...accountForm,
          companyId,
        },
        companyId
      );
      setIsAccountModalOpen(false);
      setAccountForm({
        accountNumber: '',
        accountName: '',
        accountType: 'ACTIVO',
        accountSubtype: 'CIRCULANTE',
        level: 2,
        nature: 'DEUDORA',
        isAffectable: true,
        satGroupingCode: '102.01',
        currency: 'MXN',
      });
      await onSuccess();
    } catch (err: any) {
      setOperationError(err.message || 'Error al registrar cuenta contable');
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    setOperationError(null);
    try {
      const itemsPayload = voucherForm.items.map((it, idx) => ({
        lineNumber: idx + 1,
        accountId: it.accountId,
        accountNumber: it.accountNumber,
        accountName: it.accountName,
        movementType: it.movementType,
        debitAmount: it.movementType === 'CARGO' ? it.amount : 0,
        creditAmount: it.movementType === 'ABONO' ? it.amount : 0,
        concept: it.concept || voucherForm.concept,
        reference: it.reference,
        fiscalUuid: it.fiscalUuid,
        costCenter: undefined,
      }));

      const payload: CreateElectronicJournalVoucherPayload = {
        companyId,
        fiscalYear,
        periodNumber,
        voucherType: voucherForm.voucherType,
        series: voucherForm.series,
        folio: voucherForm.folio,
        concept: voucherForm.concept,
        voucherDateUtc: new Date().toISOString(),
        beneficiary: voucherForm.beneficiary || undefined,
        beneficiaryType: voucherForm.beneficiaryType || undefined,
        sourceModule: 'MANUAL',
        items: itemsPayload,
      };

      await api.electronicAccounting.createJournalVoucher(payload, companyId);
      setIsVoucherModalOpen(false);
      setVoucherForm({
        voucherType: 'DIARIO',
        series: 'PLZ',
        folio: voucherForm.folio + 1,
        concept: '',
        beneficiary: '',
        beneficiaryType: 'PROVEEDOR',
        items: [
          { lineNumber: 1, accountId: 0, accountNumber: '', accountName: '', movementType: 'CARGO', amount: 0, concept: '', reference: '', fiscalUuid: '' },
          { lineNumber: 2, accountId: 0, accountNumber: '', accountName: '', movementType: 'ABONO', amount: 0, concept: '', reference: '', fiscalUuid: '' },
        ],
      });
      await onSuccess();
    } catch (err: any) {
      setOperationError(err.message || 'Error al registrar póliza contable');
    }
  };

  const handleChangePeriodStatus = async (targetStatus: string, pNumber: number) => {
    setOperationError(null);
    try {
      await api.electronicAccounting.changePeriodStatus(
        {
          companyId,
          fiscalYear,
          periodNumber: pNumber,
          targetStatus,
          user: 'CONTADOR_CERTIFICADO',
        },
        companyId
      );
      await onSuccess();
    } catch (err: any) {
      setOperationError(err.message || 'Error al actualizar estatus de periodo');
    }
  };

  const handleGenerateSatXml = async (e: React.FormEvent) => {
    e.preventDefault();
    setOperationError(null);
    try {
      await api.electronicAccounting.generateSatXml(
        {
          ...xmlForm,
          companyId,
          fiscalYear,
          periodNumber,
        },
        companyId
      );
      setIsXmlModalOpen(false);
      await onSuccess();
    } catch (err: any) {
      setOperationError(err.message || 'Error al generar XML SAT Anexo 24');
    }
  };

  const downloadXmlContent = (xmlContent: string, fileName: string) => {
    const blob = new Blob([xmlContent], { type: 'application/xml' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
  };

  return {
    isAccountModalOpen,
    setIsAccountModalOpen,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    isXmlModalOpen,
    setIsXmlModalOpen,
    selectedVoucherDetail,
    setSelectedVoucherDetail,
    accountForm,
    setAccountForm,
    voucherForm,
    setVoucherForm,
    xmlForm,
    setXmlForm,
    operationError,
    setOperationError,
    handleCreateAccount,
    handleCreateVoucher,
    handleChangePeriodStatus,
    handleGenerateSatXml,
    downloadXmlContent,
  };
};
