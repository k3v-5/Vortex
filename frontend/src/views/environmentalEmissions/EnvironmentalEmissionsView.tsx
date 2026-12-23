import React, { useState } from 'react';
import {
  Wind,
  CheckCircle,
  AlertTriangle,
  Award,
  Flame,
  Globe,
  RefreshCw,
  Gauge,
} from 'lucide-react';
import { getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
  VortexKpiCard,
 useVortexI18n, } from '../../components/vortex';
import { EnvironmentalEmissionsViewProps, EnvironmentalActiveTab } from './types';
import { useEnvironmentalEmissionsForms } from './useEnvironmentalEmissionsForms';
import { useEnvironmentalEmissionsOperations } from './useEnvironmentalEmissionsOperations';
import { verificationsColumns, carbonColumns } from './environmentalEmissionsColumns';
import { VerificationsTab } from './VerificationsTab';
import { SmartWayTab } from './SmartWayTab';
import { CarbonFootprintTab } from './CarbonFootprintTab';
import { HologramsTab } from './HologramsTab';
import { OffsetsTab } from './OffsetsTab';
import { EnvironmentalEmissionsModals } from './EnvironmentalEmissionsModals';

export const EnvironmentalEmissionsView: React.FC<EnvironmentalEmissionsViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies, switchCompany } = useAuth();
  const companyId = propCompanyId || getActiveCompanyId();

  const [activeTab, setActiveTab] = useState<EnvironmentalActiveTab>('verifications');
  const [verifFilter, setVerifFilter] = useState<string>('');
  const [verifStatusFilter, setVerifStatusFilter] = useState<string>('TODOS');
  const [smartWayFilter, setSmartWayFilter] = useState<string>('');
  const [carbonFilter, setCarbonFilter] = useState<string>('');

  const forms = useEnvironmentalEmissionsForms();
  const operations = useEnvironmentalEmissionsOperations(companyId, forms);

  const handleCompanyChange = async (val: string) => {
    const id = parseInt(val, 10);
    if (!isNaN(id) && switchCompany) {
      await switchCompany(id);
    }
  };

  return (
    <PermissionGuard screenKey="Executive.EnvironmentalEmissionsManagement">
      <VortexBlockShell
        blockId="blk-environmentalemissions"
        code="EXE-01"
        title={t('Gestión de Emisiones, Verificación Vehicular y Huella de Carbono')}
        subtitle={t('Inteligencia Ejecutiva y Sustentabilidad · NOM-045-SEMARNAT (Opacidad Diésel), Hologramas CAMe/SEDEMA, SmartWay y GEI CO2e')}
        businessRulesKey="Executive.EnvironmentalEmissions"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {availableCompanies && availableCompanies.length > 1 && (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={handleCompanyChange}
                  options={availableCompanies.map((c) => ({
                    value: String(c.id),
                    label: c.name || `Empresa ${c.id}`,
                  }))}
                />
              </div>
            )}
            <VortexButton
              variant="secondary"
              onClick={operations.loadData}
              icon={RefreshCw}
              loading={operations.loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {operations.error && (
            <div className="flex items-center justify-between p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] rounded-xl text-sm">
              <div className="flex items-center gap-3">
                <AlertTriangle className="w-5 h-5 flex-shrink-0" />
                <span>{operations.error}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => operations.setError(null)}>
                ×
              </VortexButton>
            </div>
          )}
          {operations.successMessage && (
            <div className="flex items-center justify-between p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] rounded-xl text-sm">
              <div className="flex items-center gap-3">
                <CheckCircle className="w-5 h-5 flex-shrink-0" />
                <span>{operations.successMessage}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => operations.setSuccessMessage(null)}>
                ×
              </VortexButton>
            </div>
          )}

          <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-6 gap-4">
            <VortexKpiCard
              code="KPI-EMI-01"
              title="Verificaciones"
              value={operations.summary?.totalVerifications ?? 0}
              delta="Registradas"
              deltaStatus="cryo"
            />
            <VortexKpiCard
              code="KPI-EMI-02"
              title="Vigentes Aprobadas"
              value={operations.summary?.activeValidVerifications ?? 0}
              delta="Activas en regla"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-EMI-03"
              title="Opacidad Promedio"
              value={`${operations.summary?.averageOpacityK.toFixed(2) ?? '0.00'} m⁻¹`}
              delta="NOM-045 (k ≤ 1.00)"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-EMI-04"
              title="SmartWay / T.L."
              value={operations.summary?.smartWayCertifiedVehicles ?? 0}
              delta="Flota galardonada"
              deltaStatus="ok"
            />
            <VortexKpiCard
              code="KPI-EMI-05"
              title={t('Emisiones CO2e')}
              value={`${operations.summary?.totalFleetCo2eEmissionsTons.toFixed(1) ?? '0.0'} Ton`}
              delta="2.68 kg CO2e / L"
              deltaStatus="warn"
            />
            <VortexKpiCard
              code="KPI-EMI-06"
              title={t('Bonos Compensados')}
              value={`${operations.summary?.totalCarbonCreditsOffsetTons.toFixed(0) ?? '0'} Ton`}
              delta="Créditos VCS/Reforest"
              deltaStatus="ok"
            />
          </div>

          <div className="border-b border-[var(--vtx-borderDefault)] pb-2">
            <VortexTabs
              activeTab={activeTab}
              onChangeTab={(id) => setActiveTab(id as EnvironmentalActiveTab)}
              tabs={[
                { id: 'verifications', label: 'Verificaciones Ambientales & Opacidad NOM-045', icon: Wind, badge: operations.verifications.length },
                { id: 'smartway', label: 'Transporte Limpio & EPA SmartWay', icon: Award, badge: operations.smartWayList.length },
                { id: 'carbon', label: 'Huella de Carbono & GEI por Viaje', icon: Flame, badge: operations.carbonTrips.length },
                { id: 'holograms', label: 'Padrón de Hologramas CAMe', icon: Gauge },
                { id: 'offsets', label: 'Pólizas Ecológicas & Bonos de Carbono', icon: Globe, badge: operations.offsets.length },
              ]}
            />
          </div>

          {activeTab === 'verifications' && (
            <VerificationsTab
              verifications={operations.verifications}
              columns={verificationsColumns}
              filter={verifFilter}
              setFilter={setVerifFilter}
              statusFilter={verifStatusFilter}
              setStatusFilter={setVerifStatusFilter}
              onOpenModal={() => forms.setShowCreateVerifModal(true)}
            />
          )}

          {activeTab === 'smartway' && (
            <SmartWayTab
              smartWayList={operations.smartWayList}
              filter={smartWayFilter}
              setFilter={setSmartWayFilter}
              onOpenModal={() => forms.setShowCreateSmartWayModal(true)}
            />
          )}

          {activeTab === 'carbon' && (
            <CarbonFootprintTab
              carbonTrips={operations.carbonTrips}
              columns={carbonColumns}
              filter={carbonFilter}
              setFilter={setCarbonFilter}
              onOpenModal={() => forms.setShowCarbonModal(true)}
            />
          )}

          {activeTab === 'holograms' && (
            <HologramsTab verifications={operations.verifications} />
          )}

          {activeTab === 'offsets' && (
            <OffsetsTab
              offsets={operations.offsets}
              onOpenModal={() => forms.setShowOffsetModal(true)}
            />
          )}

          <EnvironmentalEmissionsModals
            showCreateVerifModal={forms.showCreateVerifModal}
            onCloseVerifModal={() => forms.setShowCreateVerifModal(false)}
            verifForm={forms.verifForm}
            setVerifForm={forms.setVerifForm}
            onSubmitVerif={operations.handleCreateVerification}
            showCreateSmartWayModal={forms.showCreateSmartWayModal}
            onCloseSmartWayModal={() => forms.setShowCreateSmartWayModal(false)}
            smartWayForm={forms.smartWayForm}
            setSmartWayForm={forms.setSmartWayForm}
            onSubmitSmartWay={operations.handleCreateSmartWay}
            showCarbonModal={forms.showCarbonModal}
            onCloseCarbonModal={() => forms.setShowCarbonModal(false)}
            carbonForm={forms.carbonForm}
            setCarbonForm={forms.setCarbonForm}
            onSubmitCarbon={operations.handleCalculateCarbon}
            showOffsetModal={forms.showOffsetModal}
            onCloseOffsetModal={() => forms.setShowOffsetModal(false)}
            offsetForm={forms.offsetForm}
            setOffsetForm={forms.setOffsetForm}
            onSubmitOffset={operations.handleCreateOffset}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default EnvironmentalEmissionsView;
