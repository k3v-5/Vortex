import React, { useState, useMemo } from 'react';
import { Building, RefreshCw } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import { SubcontractorCarriersViewProps, SubcontractorCarrierTabId } from './types';
import { SubcontractorCarrierSummaryCards } from './SubcontractorCarrierSummaryCards';
import {
  createCarrierColumns,
  createAgreementColumns,
  createAdvanceColumns,
  reconciliationColumns,
} from './subcontractorCarrierColumns';
import { useSubcontractorCarrierData } from './useSubcontractorCarrierData';
import { useSubcontractorCarrierOperations } from './useSubcontractorCarrierOperations';
import {
  CarrierModal,
  AgreementModal,
  AdvanceModal,
} from './SubcontractorCarrierModals';
import {
  VehicleModal,
  ReconcileModal,
} from './SubcontractorCarrierSecondaryModals';
import { SubcontractorCarrierTabsContent } from './SubcontractorCarrierTabsContent';

export const SubcontractorCarriersView: React.FC<SubcontractorCarriersViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const { tokens } = useVortexTheme();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<SubcontractorCarrierTabId>('padron');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa #${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  const {
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    kpis,
    carriers,
    agreements,
    advances,
    selectedAgreementId,
    setSelectedAgreementId,
    selectedCarrierForBank,
    setSelectedCarrierForBank,
    carrierBankAccounts,
    loadData,
    handleSelectAgreementForAdvances,
    handleSelectCarrierForBank,
  } = useSubcontractorCarrierData(selectedCompanyId);

  const {
    showCarrierModal,
    setShowCarrierModal,
    showAgreementModal,
    setShowAgreementModal,
    showAdvanceModal,
    setShowAdvanceModal,
    showVehicleModal,
    setShowVehicleModal,
    showReconcileModal,
    setShowReconcileModal,
    reconcilingAgreement,
    carrierForm,
    setCarrierForm,
    agreementForm,
    setAgreementForm,
    advanceForm,
    setAdvanceForm,
    vehicleForm,
    setVehicleForm,
    reconcileForm,
    setReconcileForm,
    handleCreateCarrier,
    handleCreateAgreement,
    handleRequestAdvance,
    handleAuthorizeAdvance,
    handleAssignVehicle,
    handleReconcileInvoice,
    openReconcileModal,
    openVehicleModal,
  } = useSubcontractorCarrierOperations({
    selectedCompanyId,
    selectedAgreementId,
    loadData,
    handleSelectAgreementForAdvances,
    setErrorMsg,
    setSuccessMsg,
  });

  const carrierColumns = useMemo(
    () =>
      createCarrierColumns(
        (id) => handleSelectCarrierForBank(id),
        (id) => openVehicleModal(id)
      ),
    [handleSelectCarrierForBank, openVehicleModal]
  );

  const agreementColumns = useMemo(
    () =>
      createAgreementColumns(
        (id) => {
          setSelectedAgreementId(id);
          handleSelectAgreementForAdvances(id);
          setActiveTab('anticipos');
        },
        (agreement) => openReconcileModal(agreement)
      ),
    [setSelectedAgreementId, handleSelectAgreementForAdvances, openReconcileModal]
  );

  const advanceColumns = useMemo(
    () => createAdvanceColumns((id) => handleAuthorizeAdvance(id)),
    [handleAuthorizeAdvance]
  );

  return (
    <VortexBlockShell
      blockId="blk-subcontractorcarriers"
      code="TRF-03"
      title="Transportistas Subcontratados y Permisionarios Terceros"
      subtitle={t('Gestión de Tráfico y Fletes · Padrón de Permisionarios, Convenios de Flete, Anticipos SPEI y Retención Fiscal 4% LIVA')}
      businessRulesKey="Traffic.SubcontractorCarriers"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(selectedCompanyId)}
                onChange={(val) => handleCompanyChange(Number(val))}
                options={companyOptions}
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
                  `Empresa #${selectedCompanyId}`}
              </span>
            </div>
          )}
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadData}
            loading={loading} disabled={loading}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {errorMsg && (
          <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] rounded-xl text-xs font-semibold flex items-start justify-between">
            <span>{errorMsg}</span>
            <VortexButton size="xs" variant="ghost" onClick={() => setErrorMsg(null)}>
              ×
            </VortexButton>
          </div>
        )}
        {successMsg && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] rounded-xl text-xs font-semibold flex items-start justify-between">
            <span>{successMsg}</span>
            <VortexButton size="xs" variant="ghost" onClick={() => setSuccessMsg(null)}>
              ×
            </VortexButton>
          </div>
        )}

        <SubcontractorCarrierSummaryCards kpis={kpis} />

        <VortexTabs
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as SubcontractorCarrierTabId)}
          tabs={[
            { id: 'padron', label: 'Padrón de Permisionarios & Terceros' },
            { id: 'asignacion', label: 'Asignación Vehicular & Operadores' },
            { id: 'convenios', label: 'Convenios & Tarifas (Retención 4% IVA)' },
            { id: 'anticipos', label: 'Depósitos & Anticipos en Ruta' },
            { id: 'conciliacion', label: 'Conciliación de Facturas SAT (UUID)' },
          ]}
        />

        <div
          className="p-6 rounded-b-2xl border min-h-[420px]"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        >
          <SubcontractorCarrierTabsContent
            activeTab={activeTab}
            carriers={carriers}
            carrierColumns={carrierColumns}
            agreements={agreements}
            agreementColumns={agreementColumns}
            advances={advances}
            advanceColumns={advanceColumns}
            reconciliationColumns={reconciliationColumns}
            selectedAgreementId={selectedAgreementId}
            selectedCarrierForBank={selectedCarrierForBank}
            carrierBankAccounts={carrierBankAccounts}
            onCloseBankPanel={() => setSelectedCarrierForBank(null)}
            onOpenCarrierModal={() => setShowCarrierModal(true)}
            onOpenAgreementModal={() => setShowAgreementModal(true)}
            onOpenAdvanceModal={() => {
              if (agreements.length > 0) {
                setAdvanceForm((prev) => ({
                  ...prev,
                  subcontractorTripAgreementId: selectedAgreementId || agreements[0].id,
                }));
              }
              setShowAdvanceModal(true);
            }}
            onOpenVehicleModal={() => openVehicleModal()}
          />
        </div>
      </div>

      <CarrierModal
        isOpen={showCarrierModal}
        onClose={() => setShowCarrierModal(false)}
        form={carrierForm}
        setForm={setCarrierForm}
        onSubmit={handleCreateCarrier}
      />

      <AgreementModal
        isOpen={showAgreementModal}
        onClose={() => setShowAgreementModal(false)}
        carriers={carriers}
        form={agreementForm}
        setForm={setAgreementForm}
        onSubmit={handleCreateAgreement}
      />

      <AdvanceModal
        isOpen={showAdvanceModal}
        onClose={() => setShowAdvanceModal(false)}
        agreements={agreements}
        form={advanceForm}
        setForm={setAdvanceForm}
        onSubmit={handleRequestAdvance}
      />

      <VehicleModal
        isOpen={showVehicleModal}
        onClose={() => setShowVehicleModal(false)}
        carriers={carriers}
        form={vehicleForm}
        setForm={setVehicleForm}
        onSubmit={handleAssignVehicle}
      />

      <ReconcileModal
        isOpen={showReconcileModal}
        onClose={() => setShowReconcileModal(false)}
        reconcilingAgreement={reconcilingAgreement}
        form={reconcileForm}
        setForm={setReconcileForm}
        onSubmit={handleReconcileInvoice}
      />
    </VortexBlockShell>
  );
};

export default SubcontractorCarriersView;
