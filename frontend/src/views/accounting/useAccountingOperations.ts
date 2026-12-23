import { useState, useCallback } from 'react';
import { api } from '../../api/client';
import {
  CreateAccountingVoucherPayload,
  CreateChartOfAccountPayload,
  ClosePeriodPayload,
  ReopenPeriodPayload,
  TrialBalanceDto,
} from '../../types/modular-engine';

export function useAccountingOperations(
  showMsg: (type: 'success' | 'error' | 'info', message: string) => void,
  loadData: () => Promise<void>,
  setTrialBalance: (tb: TrialBalanceDto | null) => void,
  setLoading: (l: boolean) => void,
  selectedYear: number,
  selectedMonth: number,
  balanceYear: number,
  balanceMonth: number,
  balanceType: string,
  trialBalance: TrialBalanceDto | null
) {
  // Voucher Modal State
  const [showVoucherModal, setShowVoucherModal] = useState<boolean>(false);
  const [voucherPayload, setVoucherPayload] = useState<CreateAccountingVoucherPayload>({
    voucherType: 'DIARIO',
    accountingDateUtc: new Date().toISOString().substring(0, 10),
    concept: '',
    referenceOrigin: '',
    entries: [
      {
        chartOfAccountId: 0,
        accountNumber: '',
        accountName: '',
        concept: '',
        debit: 0,
        credit: 0,
        entryOrder: 1,
        fiscalSupports: [],
      },
      {
        chartOfAccountId: 0,
        accountNumber: '',
        accountName: '',
        concept: '',
        debit: 0,
        credit: 0,
        entryOrder: 2,
        fiscalSupports: [],
      },
    ],
  });
  const [supportType, setSupportType] = useState<string>('CFDI_NACIONAL');
  const [supportUuid, setSupportUuid] = useState<string>('');
  const [supportRfc, setSupportRfc] = useState<string>('');
  const [supportAmount, setSupportAmount] = useState<number>(0);
  const [sourceBank, setSourceBank] = useState<string>('');
  const [sourceAccount, setSourceAccount] = useState<string>('');
  const [targetBank, setTargetBank] = useState<string>('');
  const [targetAccount, setTargetAccount] = useState<string>('');
  const [beneficiaryName, setBeneficiaryName] = useState<string>('');

  // Account Modal State
  const [showAccountModal, setShowAccountModal] = useState<boolean>(false);
  const [accountPayload, setAccountPayload] = useState<CreateChartOfAccountPayload>({
    accountNumber: '',
    accountName: '',
    satGroupingCode: '',
    accountLevel: 0,
    nature: 'DEUDORA',
    parentAccountNumber: '',
    isAffectable: true,
  });

  // Period Modals State
  const [showCloseModal, setShowCloseModal] = useState<boolean>(false);
  const [closePayload, setClosePayload] = useState<ClosePeriodPayload>({
    fiscalYear: 2026,
    fiscalMonth: 10,
    isDefinitiveClosure: false,
  });
  const [showReopenModal, setShowReopenModal] = useState<boolean>(false);
  const [reopenPayload, setReopenPayload] = useState<ReopenPeriodPayload>({
    fiscalYear: 2026,
    fiscalMonth: 9,
    reason: '',
  });
  const [reopenUserRole, setReopenUserRole] = useState<string>('CONTRALOR');

  const downloadXmlFile = useCallback((content: string, filename: string) => {
    const blob = new Blob([content], { type: 'application/xml;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', filename);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }, []);

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateAccountingVoucherPayload = {
        ...voucherPayload,
        entries: voucherPayload.entries.map((entry, idx) => {
          if (idx === 0 && (voucherPayload.voucherType === 'EGRESO' || voucherPayload.voucherType === 'INGRESO')) {
            return {
              ...entry,
              fiscalSupports: [
                {
                  supportType,
                  uuid: supportType === 'CFDI_NACIONAL' ? supportUuid : undefined,
                  rfc: supportRfc,
                  amount: supportAmount,
                  currency: 'MXN',
                  exchangeRate: 1.0,
                  sourceBank: supportType === 'TRANSFERENCIA_SPEI' ? sourceBank : undefined,
                  sourceAccount: supportType === 'TRANSFERENCIA_SPEI' ? sourceAccount : undefined,
                  targetBank: supportType === 'TRANSFERENCIA_SPEI' ? targetBank : undefined,
                  targetAccount: supportType === 'TRANSFERENCIA_SPEI' ? targetAccount : undefined,
                  beneficiaryName: supportType === 'TRANSFERENCIA_SPEI' ? beneficiaryName : undefined,
                },
              ],
            };
          }
          return entry;
        }),
      };

      await api.createAccountingVoucher(payload);
      showMsg('success', 'Póliza contable registrada exitosamente con soporte fiscal validado.');
      setShowVoucherModal(false);
      loadData();
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Rechazo al registrar póliza: ${e.message}`);
    }
  };

  const handleAuditVoucher = async (id: number) => {
    try {
      const res = await api.auditAccountingVoucher(id);
      if (res.isValid) {
        showMsg('success', `Póliza #${id} auditada con éxito bajo estatus ${res.status}.`);
      } else {
        showMsg('error', `Auditoría con observaciones: ${res.validationErrors.join(', ')}`);
      }
      loadData();
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al auditar póliza: ${e.message}`);
    }
  };

  const handleDownloadVouchersXml = async () => {
    try {
      const xml = await api.getSatVouchersXml(selectedYear, selectedMonth);
      downloadXmlFile(xml, `Polizas_${selectedYear}_${selectedMonth.toString().padStart(2, '0')}.xml`);
      showMsg('success', 'Archivo XML de Pólizas (Anexo 24 SAT) descargado correctamente.');
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al generar XML de pólizas: ${e.message}`);
    }
  };

  const handleGenerateTrialBalance = async () => {
    setLoading(true);
    try {
      const res = await api.generateTrialBalance({
        fiscalYear: balanceYear,
        fiscalMonth: balanceMonth,
        balanceType,
      });
      setTrialBalance(res);
      showMsg('success', `Balanza de Comprobación ${balanceYear}-${balanceMonth} generada exitosamente (${res.status}).`);
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al generar balanza: ${e.message}`);
    } finally {
      setLoading(false);
    }
  };

  const handleDownloadTrialBalanceXml = async () => {
    if (!trialBalance) return;
    try {
      const xml = await api.getSatTrialBalanceXml(trialBalance.id);
      downloadXmlFile(xml, `Balanza_${trialBalance.fiscalYear}_${trialBalance.fiscalMonth.toString().padStart(2, '0')}.xml`);
      showMsg('success', 'Archivo XML de Balanza de Comprobación (Anexo 24 SAT 1.3) descargado.');
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al descargar XML de balanza: ${e.message}`);
    }
  };

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createAccountingAccount(accountPayload);
      showMsg('success', `Cuenta contable '${accountPayload.accountNumber}' registrada.`);
      setShowAccountModal(false);
      setAccountPayload({
        accountNumber: '',
        accountName: '',
        satGroupingCode: '102.01',
        accountLevel: 3,
        nature: 'DEUDORA',
        parentAccountNumber: '102.01',
        isAffectable: true,
      });
      loadData();
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al crear cuenta: ${e.message}`);
    }
  };

  const handleDownloadAccountsCatalogXml = async () => {
    try {
      const xml = await api.getSatAccountsCatalogXml();
      downloadXmlFile(xml, `CatalogoCuentas_SAT_${new Date().getFullYear()}.xml`);
      showMsg('success', 'Catálogo de Cuentas SAT 1.3 descargado.');
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al descargar catálogo XML: ${e.message}`);
    }
  };

  const handleClosePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.closeFiscalPeriod(closePayload);
      if (res.canClose) {
        showMsg('success', `Periodo fiscal ${closePayload.fiscalYear}-${closePayload.fiscalMonth} cerrado exitosamente.`);
      } else {
        showMsg('error', `Bloqueo de cierre: ${res.blockingReasons.join(', ')}`);
      }
      setShowCloseModal(false);
      loadData();
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al cerrar periodo: ${e.message}`);
    }
  };

  const handleReopenPeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.reopenFiscalPeriod(reopenPayload, reopenUserRole);
      showMsg('success', `Periodo fiscal ${reopenPayload.fiscalYear}-${reopenPayload.fiscalMonth} reabierto con éxito.`);
      setShowReopenModal(false);
      loadData();
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Rechazo de reapertura: ${e.message}`);
    }
  };

  return {
    showVoucherModal,
    setShowVoucherModal,
    voucherPayload,
    setVoucherPayload,
    supportType,
    setSupportType,
    supportUuid,
    setSupportUuid,
    supportRfc,
    setSupportRfc,
    supportAmount,
    setSupportAmount,
    sourceBank,
    setSourceBank,
    sourceAccount,
    setSourceAccount,
    targetBank,
    setTargetBank,
    targetAccount,
    setTargetAccount,
    beneficiaryName,
    setBeneficiaryName,
    handleCreateVoucher,
    handleAuditVoucher,
    handleDownloadVouchersXml,
    handleGenerateTrialBalance,
    handleDownloadTrialBalanceXml,
    showAccountModal,
    setShowAccountModal,
    accountPayload,
    setAccountPayload,
    handleCreateAccount,
    handleDownloadAccountsCatalogXml,
    showCloseModal,
    setShowCloseModal,
    closePayload,
    setClosePayload,
    handleClosePeriod,
    showReopenModal,
    setShowReopenModal,
    reopenPayload,
    setReopenPayload,
    reopenUserRole,
    setReopenUserRole,
    handleReopenPeriod,
  };
}
