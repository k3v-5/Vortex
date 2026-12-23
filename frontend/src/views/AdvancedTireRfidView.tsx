import React, { useEffect, useMemo } from 'react';
import { RefreshCw, AlertTriangle, CheckCircle } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  useVortexI18n,
} from '../components/vortex';
import {
  useAdvancedTireRfidState,
  useAdvancedTireRfidOperations,
  AdvancedTireRfidSummaryCards,
  AdvancedTireRfidTabs,
  AdvancedTireRfidPairingAndScanModals,
  AdvancedTireRfidDismountModal,
  AdvancedTireRfidWearAndCasingModals,
} from './advancedTireRfid';
import type { TireRfidPairingDto } from '../types/modular-engine';

interface AdvancedTireRfidViewProps {
  companyId?: number;
}

export const AdvancedTireRfidView: React.FC<AdvancedTireRfidViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useAdvancedTireRfidState(propCompanyId);
  const ops = useAdvancedTireRfidOperations(state);

  const {
    companyId,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    rfidPairings,
    rfidFilter,
    setRfidFilter,
    showPairingModal,
    setShowPairingModal,
    showScanModal,
    setShowScanModal,
    selectedPairingForScan,
    setSelectedPairingForScan,
    pairingForm,
    setPairingForm,
    scanForm,
    setScanForm,
    dismounts,
    dismountFilter,
    setDismountFilter,
    showDismountModal,
    setShowDismountModal,
    dismountForm,
    setDismountForm,
    axleWearList,
    axleFilter,
    setAxleFilter,
    showAxleWearModal,
    setShowAxleWearModal,
    axleWearForm,
    setAxleWearForm,
    casingEvals,
    casingFilter,
    setCasingFilter,
    showCasingModal,
    setShowCasingModal,
    casingForm,
    setCasingForm,
    conditions,
    sizes,
    damageTypes,
    brands,
    catalogSubTab,
    setCatalogSubTab,
  } = state;

  useEffect(() => {
    ops.loadData();
  }, [companyId, ops.loadData]);

  const filteredRfid = useMemo(() => {
    const q = rfidFilter.toLowerCase().trim();
    if (!q) return rfidPairings;
    return rfidPairings.filter(
      (p) =>
        p.tireCode.toLowerCase().includes(q) ||
        p.rfidTagEpcHex.toLowerCase().includes(q) ||
        (p.lastScannedLocation && p.lastScannedLocation.toLowerCase().includes(q))
    );
  }, [rfidPairings, rfidFilter]);

  const filteredDismounts = useMemo(() => {
    const q = dismountFilter.toLowerCase().trim();
    if (!q) return dismounts;
    return dismounts.filter(
      (d) =>
        d.dismountFolio.toLowerCase().includes(q) ||
        d.tireCode.toLowerCase().includes(q) ||
        d.unitEconomicNumber.toLowerCase().includes(q)
    );
  }, [dismounts, dismountFilter]);

  const filteredAxleWear = useMemo(() => {
    const q = axleFilter.toLowerCase().trim();
    if (!q) return axleWearList;
    return axleWearList.filter(
      (a) =>
        a.analysisFolio.toLowerCase().includes(q) ||
        a.unitEconomicNumber.toLowerCase().includes(q) ||
        a.mechanicalDiagnostic.toLowerCase().includes(q)
    );
  }, [axleWearList, axleFilter]);

  const filteredCasings = useMemo(() => {
    const q = casingFilter.toLowerCase().trim();
    if (!q) return casingEvals;
    return casingEvals.filter(
      (c) =>
        c.evaluationFolio.toLowerCase().includes(q) ||
        c.tireCode.toLowerCase().includes(q) ||
        c.dotSerialNumber.toLowerCase().includes(q) ||
        c.evaluationVerdict.toLowerCase().includes(q)
    );
  }, [casingEvals, casingFilter]);

  const handleSimulateScan = (rfid: TireRfidPairingDto) => {
    setSelectedPairingForScan(rfid);
    setScanForm((prev) => ({ ...prev, pairingId: rfid.id }));
    setShowScanModal(true);
  };

  return (
    <VortexBlockShell
      blockId="blk-advancedtirerfid"
      code="WKS-01"
      title={t('Gestión Avanzada de Neumáticos y Sensores RFID')}
      subtitle={t('Mantenimiento y Taller · Microchips RFID Gen 2, Análisis de Desgaste por Eje TMC RP 216 y Evaluación Shearográfica de Cascos')}
      businessRulesKey="Workshop.AdvancedTireRfid"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex justify-end items-center">
          <VortexButton
            variant="secondary"
            onClick={ops.loadData}
            loading={loading} disabled={loading}
            icon={RefreshCw}
            title={t('common.refresh', 'Refrescar datos')}
          >
            {t('common.refresh', 'Refrescar')}
          </VortexButton>
        </div>

        {error && (
          <div className="p-4 bg-[color:var(--vtx-semanticCritBg)] border border-[color:var(--vtx-semanticCritBorder)] rounded-xl text-[color:var(--vtx-semanticCritText)] text-sm flex items-center justify-between">
            <div className="flex items-center gap-2">
              <AlertTriangle className="w-5 h-5 flex-shrink-0" />
              <span>{error}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setError(null)}>
              ×
            </VortexButton>
          </div>
        )}

        {successMessage && (
          <div className="p-4 bg-[color:var(--vtx-semanticOkBg)] border border-[color:var(--vtx-semanticOkBorder)] rounded-xl text-[color:var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
            <div className="flex items-center gap-2">
              <CheckCircle className="w-5 h-5 flex-shrink-0" />
              <span>{successMessage}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMessage(null)}>
              ×
            </VortexButton>
          </div>
        )}

        <AdvancedTireRfidSummaryCards summary={summary} />

        <AdvancedTireRfidTabs
          activeTab={activeTab}
          setActiveTab={setActiveTab}
          rfidFilter={rfidFilter}
          setRfidFilter={setRfidFilter}
          filteredRfid={filteredRfid}
          onOpenPairingModal={() => setShowPairingModal(true)}
          onSimulateScan={handleSimulateScan}
          dismountFilter={dismountFilter}
          setDismountFilter={setDismountFilter}
          filteredDismounts={filteredDismounts}
          onOpenDismountModal={() => setShowDismountModal(true)}
          axleFilter={axleFilter}
          setAxleFilter={setAxleFilter}
          filteredAxleWear={filteredAxleWear}
          onOpenAxleWearModal={() => setShowAxleWearModal(true)}
          casingFilter={casingFilter}
          setCasingFilter={setCasingFilter}
          filteredCasings={filteredCasings}
          onOpenCasingModal={() => setShowCasingModal(true)}
          catalogSubTab={catalogSubTab}
          setCatalogSubTab={setCatalogSubTab}
          conditions={conditions}
          sizes={sizes}
          damageTypes={damageTypes}
          brands={brands}
        />

        <AdvancedTireRfidPairingAndScanModals
          showPairingModal={showPairingModal}
          pairingForm={pairingForm}
          setPairingForm={setPairingForm}
          onPairRfid={ops.handlePairRfid}
          onClosePairingModal={() => setShowPairingModal(false)}
          showScanModal={showScanModal}
          selectedPairingForScan={selectedPairingForScan}
          scanForm={scanForm}
          setScanForm={setScanForm}
          onRecordScan={ops.handleRecordScan}
          onCloseScanModal={() => setShowScanModal(false)}
        />

        <AdvancedTireRfidDismountModal
          showDismountModal={showDismountModal}
          dismountForm={dismountForm}
          setDismountForm={setDismountForm}
          onRegisterDismount={ops.handleRegisterDismount}
          onCloseDismountModal={() => setShowDismountModal(false)}
        />

        <AdvancedTireRfidWearAndCasingModals
          showAxleWearModal={showAxleWearModal}
          axleWearForm={axleWearForm}
          setAxleWearForm={setAxleWearForm}
          onPerformAxleWear={ops.handlePerformAxleWear}
          onCloseAxleWearModal={() => setShowAxleWearModal(false)}
          showCasingModal={showCasingModal}
          casingForm={casingForm}
          setCasingForm={setCasingForm}
          onEvaluateCasing={ops.handleEvaluateCasing}
          onCloseCasingModal={() => setShowCasingModal(false)}
        />
      </div>
    </VortexBlockShell>
  );
};
