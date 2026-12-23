import React, { useState } from 'react';
import {
  ShieldAlert,
  Plus,
  RefreshCw,
  Building,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useIndustrialMachineryWeighingData } from './useIndustrialMachineryWeighingData';
import { useIndustrialMachineryWeighingOperations } from './useIndustrialMachineryWeighingOperations';
import { IndustrialMachinerySummaryCards } from './IndustrialMachinerySummaryCards';
import { IndustrialMachineryTabs } from './IndustrialMachineryTabs';
import { IndustrialMachineryModals } from './IndustrialMachineryModals';
import type { IndustrialMachineryTabId, IndustrialMachineryWeighingCollectionViewProps } from './types';

export const IndustrialMachineryWeighingCollectionView: React.FC<IndustrialMachineryWeighingCollectionViewProps> = ({
  companyId: initialCompanyId,
}) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<IndustrialMachineryTabId>('ventas_bascula');

  const {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    loading,
    error,
    setError,
    kpis,
    recentTickets,
    pendingCollections,
    machineryUnits,
    ferryCrossings,
    landfillUnits,
    loadData,
  } = useIndustrialMachineryWeighingData(initialCompanyId);

  const operations = useIndustrialMachineryWeighingOperations(loadData, setError);

  return (
    <PermissionGuard screenKey="Master.WeighingscaleticketrecordBrowser">
      <VortexBlockShell
        blockId="blk-machinery-weighing"
        code="WRK-05"
        title="Ventas en Báscula, Recolecciones y Maquinaria Especializada"
        subtitle="Taller y Operaciones · Pesaje Fiscal en Báscula, Telemetría de Horómetros, Manifiestos de Recolección y Regulación Sanitaria COFEPRIS"
        businessRulesKey="Workshop.MachineryWeighing"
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
                <Building className="w-4 h-4 text-[var(--vtx-accentSecondary)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c: { value: string; label: string }) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              loading={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {activeTab === 'ventas_bascula' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setIsNewTicketModalOpen(true)}
                icon={Plus}
              >
                Nuevo Pesaje
              </VortexButton>
            )}

            {activeTab === 'pedidos_recoleccion' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setIsNewCollectionModalOpen(true)}
                icon={Plus}
              >
                Nueva Recolección
              </VortexButton>
            )}

            {activeTab === 'maquinaria_pesada' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setIsNewMachineryModalOpen(true)}
                icon={Plus}
              >
                Registrar Maquinaria
              </VortexButton>
            )}

            {activeTab === 'cruces_ferri' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setIsNewFerryModalOpen(true)}
                icon={Plus}
              >
                Reservar Ferri
              </VortexButton>
            )}

            {activeTab === 'relleno_sanitario' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setIsNewLandfillModalOpen(true)}
                icon={Plus}
              >
                Registrar Unidad
              </VortexButton>
            )}

            {activeTab === 'regulacion_cofepris' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => operations.setIsCofeprisModalOpen(true)}
                icon={ShieldAlert}
              >
                Perfil COFEPRIS
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Báscula y Maquinaria Especializada')}
              message={error}
              onRetry={loadData}
            />
          )}

          {loading && !kpis ? (
            <div className="flex flex-col items-center justify-center p-12 space-y-4">
              <VortexSpinner size="lg" />
              <span className="text-sm font-medium text-[var(--vtx-textMuted)]">
                Cargando sistema de pesajes, maquinaria y recolecciones...
              </span>
            </div>
          ) : (
            <>
              <IndustrialMachinerySummaryCards kpis={kpis} />

              <IndustrialMachineryTabs
                activeTab={activeTab}
                setActiveTab={setActiveTab}
                selectedCompanyId={selectedCompanyId}
                recentTickets={recentTickets}
                pendingCollections={pendingCollections}
                machineryUnits={machineryUnits}
                ferryCrossings={ferryCrossings}
                landfillUnits={landfillUnits}
                onOpenNewTicket={() => operations.setIsNewTicketModalOpen(true)}
                onOpenNewCollection={() => operations.setIsNewCollectionModalOpen(true)}
                onOpenNewMachinery={() => operations.setIsNewMachineryModalOpen(true)}
                onOpenNewFerry={() => operations.setIsNewFerryModalOpen(true)}
                onOpenNewLandfill={() => operations.setIsNewLandfillModalOpen(true)}
                onOpenCofepris={() => operations.setIsCofeprisModalOpen(true)}
              />
            </>
          )}
        </div>

        <IndustrialMachineryModals
          selectedCompanyId={selectedCompanyId}
          isSubmitting={operations.isSubmitting}
          modalError={operations.modalError}
          onClearError={operations.clearModalError}
          isNewTicketModalOpen={operations.isNewTicketModalOpen}
          onCloseTicketModal={() => operations.setIsNewTicketModalOpen(false)}
          ticketForm={operations.ticketForm}
          setTicketForm={operations.setTicketForm}
          handleCreateTicket={operations.handleCreateTicket}

          isNewCollectionModalOpen={operations.isNewCollectionModalOpen}
          onCloseCollectionModal={() => operations.setIsNewCollectionModalOpen(false)}
          collectionForm={operations.collectionForm}
          setCollectionForm={operations.setCollectionForm}
          handleCreateCollection={operations.handleCreateCollection}

          isNewMachineryModalOpen={operations.isNewMachineryModalOpen}
          onCloseMachineryModal={() => operations.setIsNewMachineryModalOpen(false)}
          machineryForm={operations.machineryForm}
          setMachineryForm={operations.setMachineryForm}
          handleRegisterMachinery={operations.handleRegisterMachinery}

          isNewFerryModalOpen={operations.isNewFerryModalOpen}
          onCloseFerryModal={() => operations.setIsNewFerryModalOpen(false)}
          ferryForm={operations.ferryForm}
          setFerryForm={operations.setFerryForm}
          handleRegisterFerry={operations.handleRegisterFerry}

          isNewLandfillModalOpen={operations.isNewLandfillModalOpen}
          onCloseLandfillModal={() => operations.setIsNewLandfillModalOpen(false)}
          landfillForm={operations.landfillForm}
          setLandfillForm={operations.setLandfillForm}
          handleRegisterLandfill={operations.handleRegisterLandfill}

          isCofeprisModalOpen={operations.isCofeprisModalOpen}
          onCloseCofeprisModal={() => operations.setIsCofeprisModalOpen(false)}
          cofeprisForm={operations.cofeprisForm}
          setCofeprisForm={operations.setCofeprisForm}
          handleSetCofepris={operations.handleSetCofepris}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default IndustrialMachineryWeighingCollectionView;
