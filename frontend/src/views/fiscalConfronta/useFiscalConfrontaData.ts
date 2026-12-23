import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  FiscalAuditKpisDto,
  ImssConfrontaBatchDto,
  ImssConfrontaDiscrepancyDto,
  ImssDeterminationCedulaDto,
  AnnualTaxAdjustmentRecordDto,
  GenericLayoutMasterDto,
  FiscalVoucherConceptDto,
  XmlCfdiAuditRecordDto,
  FiscalTaxMasterDto,
} from '../../types/modular-engine';
import { FiscalConfrontaTabId } from './types';

export const useFiscalConfrontaData = (companyId: number, activeTab: FiscalConfrontaTabId) => {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<FiscalAuditKpisDto | null>(null);

  const [batches, setBatches] = useState<ImssConfrontaBatchDto[]>([]);
  const [discrepancies, setDiscrepancies] = useState<ImssConfrontaDiscrepancyDto[]>([]);
  const [cedulas, setCedulas] = useState<ImssDeterminationCedulaDto[]>([]);
  const [adjustments, setAdjustments] = useState<AnnualTaxAdjustmentRecordDto[]>([]);
  const [layouts, setLayouts] = useState<GenericLayoutMasterDto[]>([]);
  const [concepts, setConcepts] = useState<FiscalVoucherConceptDto[]>([]);
  const [xmlAudits, setXmlAudits] = useState<XmlCfdiAuditRecordDto[]>([]);
  const [taxes, setTaxes] = useState<FiscalTaxMasterDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const kpisRes = await api.fiscalConfronta.getKpis(companyId);
      setKpis(kpisRes);

      if (activeTab === 'confronta') {
        const [b, d] = await Promise.all([
          api.fiscalConfronta.getBatches(companyId),
          api.fiscalConfronta.getDiscrepancies(companyId),
        ]);
        setBatches(b);
        setDiscrepancies(d);
      } else if (activeTab === 'cedulas') {
        const c = await api.fiscalConfronta.getCedulas(companyId);
        setCedulas(c);
      } else if (activeTab === 'ajuste-anual') {
        const a = await api.fiscalConfronta.getAnnualAdjustments(companyId);
        setAdjustments(a);
      } else if (activeTab === 'layouts') {
        const l = await api.fiscalConfronta.getLayouts(companyId);
        setLayouts(l);
      } else if (activeTab === 'conceptos') {
        const [vc, tx] = await Promise.all([
          api.fiscalConfronta.getVoucherConcepts(companyId),
          api.fiscalConfronta.getTaxes(companyId),
        ]);
        setConcepts(vc);
        setTaxes(tx);
      } else if (activeTab === 'xml-audit') {
        const x = await api.fiscalConfronta.getXmlCfdiAudits(companyId);
        setXmlAudits(x);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de auditoría fiscal IMSS.');
    } finally {
      setLoading(false);
    }
  }, [companyId, activeTab]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    error,
    setError,
    kpis,
    batches,
    discrepancies,
    cedulas,
    adjustments,
    layouts,
    concepts,
    xmlAudits,
    taxes,
    loadData,
  };
};
