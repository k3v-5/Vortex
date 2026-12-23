import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  CreditDebitNoteDto,
  BillingConceptItemDto,
  SatPaymentMethodTermDto,
  ClientBillingSchedulePolicyDto,
  FiscalCancellationNoticeDto,
  InvoiceComplementAttachmentRecordDto,
  BillingAndSatKpiDto,
} from '../../types/modular-engine';

export function useBillingAndSatPaymentData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<BillingAndSatKpiDto | null>(null);
  const [notes, setNotes] = useState<CreditDebitNoteDto[]>([]);
  const [concepts, setConcepts] = useState<BillingConceptItemDto[]>([]);
  const [paymentTerms, setPaymentTerms] = useState<SatPaymentMethodTermDto[]>([]);
  const [clientPolicies, setClientPolicies] = useState<ClientBillingSchedulePolicyDto[]>([]);
  const [cancellations, setCancellations] = useState<FiscalCancellationNoticeDto[]>([]);
  const [complements, setComplements] = useState<InvoiceComplementAttachmentRecordDto[]>([]);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [kpisRes, notesRes, conceptsRes, termsRes, policiesRes, cancelRes, compRes] =
        await Promise.all([
          api.billingSat.getKpis(selectedCompanyId),
          api.billingSat.getCreditDebitNotes(selectedCompanyId),
          api.billingSat.getBillingConcepts(selectedCompanyId),
          api.billingSat.getPaymentTerms(selectedCompanyId),
          api.billingSat.getClientPolicies(selectedCompanyId),
          api.billingSat.getCancellations(selectedCompanyId),
          api.billingSat.getComplements(selectedCompanyId),
        ]);

      setKpis(kpisRes);
      setNotes(notesRes);
      setConcepts(conceptsRes);
      setPaymentTerms(termsRes);
      setClientPolicies(policiesRes);
      setCancellations(cancelRes);
      setComplements(compRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos de facturación electrónica y pagos SAT';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    error,
    setError,
    kpis,
    notes,
    concepts,
    paymentTerms,
    clientPolicies,
    cancellations,
    complements,
    searchTerm,
    setSearchTerm,
    loadData,
  };
}
