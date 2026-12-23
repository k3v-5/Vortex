import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  AdvancedBillingKpisDto,
  AdvancedBillingMasterInvoiceDto,
  XmlIngestionBatchPackageDto,
  PendingDocumentAuditAlertDto,
  PaymentReconciliationApplicationDto,
  CustomerDebitNoteItemDto,
  BillingFrequencyScheduleDto,
} from '../../types/modular-engine';

export const useBillingReconciliationData = (selectedCompanyId: number) => {
  const [kpis, setKpis] = useState<AdvancedBillingKpisDto>({
    totalMasterInvoicesCount: 0,
    totalMasterBillingAmount: 0,
    totalXmlBatchesProcessed: 0,
    pendingDocumentsAlertCount: 0,
    reconciledPaymentsAmount: 0,
    pendingDebitNotesAmount: 0,
  });

  const [masterInvoices, setMasterInvoices] = useState<AdvancedBillingMasterInvoiceDto[]>([]);
  const [xmlBatches, setXmlBatches] = useState<XmlIngestionBatchPackageDto[]>([]);
  const [pendingAlerts, setPendingAlerts] = useState<PendingDocumentAuditAlertDto[]>([]);
  const [reconciliations, setReconciliations] = useState<PaymentReconciliationApplicationDto[]>([]);
  const [debitNotes, setDebitNotes] = useState<CustomerDebitNoteItemDto[]>([]);
  const [frequencies, setFrequencies] = useState<BillingFrequencyScheduleDto[]>([]);

  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpisRes, invRes, xmlRes, alertsRes, recRes, debRes, freqRes] = await Promise.all([
        api.advancedBillingReconciliation.getKpis(),
        api.advancedBillingReconciliation.getMasterInvoices({ pageNumber: 1, pageSize: 10 }),
        api.advancedBillingReconciliation.getXmlBatches({ pageNumber: 1, pageSize: 10 }),
        api.advancedBillingReconciliation.getPendingDocumentAlerts({ pageNumber: 1, pageSize: 10 }),
        api.advancedBillingReconciliation.getPaymentReconciliations({ pageNumber: 1, pageSize: 10 }),
        api.advancedBillingReconciliation.getDebitNotes({ pageNumber: 1, pageSize: 10 }),
        api.advancedBillingReconciliation.getFrequencies(),
      ]);

      if (kpisRes) setKpis(kpisRes);
      if (invRes?.items) setMasterInvoices(invRes.items);
      if (xmlRes?.items) setXmlBatches(xmlRes.items);
      if (alertsRes?.items) setPendingAlerts(alertsRes.items);
      if (recRes?.items) setReconciliations(recRes.items);
      if (debRes?.items) setDebitNotes(debRes.items);
      if (freqRes) setFrequencies(freqRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar conciliación de facturación';
      setFeedbackMessage(msg);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, selectedCompanyId]);

  return {
    kpis,
    masterInvoices,
    xmlBatches,
    pendingAlerts,
    reconciliations,
    debitNotes,
    frequencies,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    loadData,
  };
};
