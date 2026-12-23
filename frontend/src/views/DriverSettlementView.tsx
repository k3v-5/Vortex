import React, { useEffect } from 'react';
import {
  AlertCircle,
  Banknote,
  CheckCircle,
  CreditCard,
  FileCheck,
  Fuel,
  MapPin,
  Plus,
  RefreshCw,
  Award,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import { useDriverSettlementState, DriverSettlementTabId } from './driverSettlement/useDriverSettlementState';
import { useDriverSettlementOperations } from './driverSettlement/useDriverSettlementOperations';
import { DriverSettlementSummaryCards } from './driverSettlement/DriverSettlementSummaryCards';
import { DriverSettlementTabs } from './driverSettlement/DriverSettlementTabs';
import {
  CreateSettlementModal,
  AddRouteLegModal,
  AddPerceptionModal,
  AddDeductionModal,
} from './driverSettlement/DriverSettlementFormModals';
import {
  FuelModal,
  DisburseModal,
} from './driverSettlement/DriverSettlementActionModals';

interface DriverSettlementViewProps {
  companyId?: number;
}

export const DriverSettlementView: React.FC<DriverSettlementViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const state = useDriverSettlementState(companyId);
  const operations = useDriverSettlementOperations(state, user);

  const {
    activeTab,
    setActiveTab,
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    settlements,
    selectedSettlement,
    isCreateModalOpen,
    setIsCreateModalOpen,
    isAddLegModalOpen,
    setIsAddLegModalOpen,
    isAddPerceptionModalOpen,
    setIsAddPerceptionModalOpen,
    isAddDeductionModalOpen,
    setIsAddDeductionModalOpen,
    isFuelModalOpen,
    setIsFuelModalOpen,
    isDisburseModalOpen,
    setIsDisburseModalOpen,
    newSettlement,
    setNewSettlement,
    newRouteLeg,
    setNewRouteLeg,
    newPerception,
    setNewPerception,
    newDeduction,
    setNewDeduction,
    fuelEval,
    setFuelEval,
    bankReference,
    setBankReference,
  } = state;

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    operations.loadData();
  }, [selectedCompanyId]);

  const tabsConfig = [
    {
      id: 'settlements',
      label: 'Pólizas de Liquidación',
      icon: Banknote,
      badge: settlements.length
    },
    {
      id: 'routeLegs',
      label: 'Tramos de Ruta & Kilometraje',
      icon: MapPin,
      badge: selectedSettlement?.routeLegs?.length || 0
    },
    {
      id: 'perceptions',
      label: 'Percepciones & Bonos',
      icon: Award,
      badge: selectedSettlement?.perceptions?.length || 0
    },
    {
      id: 'deductions',
      label: 'Deducciones & Viáticos',
      icon: CreditCard,
      badge: selectedSettlement?.deductions?.length || 0
    },
    {
      id: 'fuelEconomy',
      label: 'Productividad de Diésel',
      icon: Fuel
    },
    {
      id: 'stamping',
      label: 'CFDI Nómina 1.2',
      icon: FileCheck
    }
  ];

  return (
    <VortexBlockShell
      blockId="blk-driversettlement"
      code="SET-01"
      title={t('Liquidaciones de Operadores a Destajo')}
      subtitle={t('Cálculo de nómina destajo, comisiones por flete, tramos de ruta, rendimiento diésel y timbrado CFDI Nómina 1.2')}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={operations.loadData}
            loading={loading} disabled={loading}
            icon={RefreshCw}
          >
            {loading ? 'Actualizando...' : 'Actualizar'}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => setIsCreateModalOpen(true)}
            icon={Plus}
          >
            Nueva Liquidación
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <div className="bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] p-4 rounded-xl flex justify-between items-center text-[var(--vtx-semanticCritText)] text-sm">
            <div className="flex items-center gap-2">
              <AlertCircle className="h-5 w-5 text-[var(--vtx-semanticCritText)] flex-shrink-0" />
              <span>{error}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setError(null)}
              className="text-[var(--vtx-semanticCritText)] font-bold hover:underline"
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        {successMessage && (
          <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] p-4 rounded-xl flex justify-between items-center text-[var(--vtx-semanticOkText)] text-sm">
            <div className="flex items-center gap-2">
              <CheckCircle className="h-5 w-5 text-[var(--vtx-semanticOkText)] flex-shrink-0" />
              <span>{successMessage}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setSuccessMessage(null)}
              className="text-[var(--vtx-semanticOkText)] font-bold hover:underline"
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <DriverSettlementSummaryCards summary={summary} />

        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as DriverSettlementTabId)}
        />

        <DriverSettlementTabs
          activeTab={activeTab}
          settlements={settlements}
          selectedSettlement={selectedSettlement}
          onSelectSettlement={operations.handleSelectSettlement}
          onAuthorize={operations.handleAuthorize}
          onStampCfdi={operations.handleStampCfdi}
          onOpenAddLegModal={() => setIsAddLegModalOpen(true)}
          onOpenAddPerceptionModal={() => setIsAddPerceptionModalOpen(true)}
          onOpenAddDeductionModal={() => setIsAddDeductionModalOpen(true)}
          onOpenFuelModal={() => setIsFuelModalOpen(true)}
          onOpenDisburseModal={() => setIsDisburseModalOpen(true)}
        />

        <CreateSettlementModal
          isOpen={isCreateModalOpen}
          onClose={() => setIsCreateModalOpen(false)}
          newSettlement={newSettlement}
          setNewSettlement={setNewSettlement}
          onSubmit={operations.handleCreateSettlement}
        />

        <AddRouteLegModal
          isOpen={isAddLegModalOpen}
          onClose={() => setIsAddLegModalOpen(false)}
          newRouteLeg={newRouteLeg}
          setNewRouteLeg={setNewRouteLeg}
          onSubmit={operations.handleAddRouteLeg}
        />

        <AddPerceptionModal
          isOpen={isAddPerceptionModalOpen}
          onClose={() => setIsAddPerceptionModalOpen(false)}
          newPerception={newPerception}
          setNewPerception={setNewPerception}
          onSubmit={operations.handleAddPerception}
        />

        <AddDeductionModal
          isOpen={isAddDeductionModalOpen}
          onClose={() => setIsAddDeductionModalOpen(false)}
          newDeduction={newDeduction}
          setNewDeduction={setNewDeduction}
          onSubmit={operations.handleAddDeduction}
        />

        <FuelModal
          isOpen={isFuelModalOpen}
          onClose={() => setIsFuelModalOpen(false)}
          fuelEval={fuelEval}
          setFuelEval={setFuelEval}
          onSubmit={operations.handleCalculateFuel}
        />

        <DisburseModal
          isOpen={isDisburseModalOpen}
          onClose={() => setIsDisburseModalOpen(false)}
          bankReference={bankReference}
          setBankReference={setBankReference}
          onSubmit={operations.handleDisburse}
        />
      </div>
    </VortexBlockShell>
  );
};

export default DriverSettlementView;
