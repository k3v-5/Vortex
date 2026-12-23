import React, { useState } from 'react';
import {
  Navigation,
  AlertTriangle,
  RefreshCw,
  Layers,
  Building,
  CheckCircle,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';

import { TelemetryTabType } from './types';
import { TelemetrySummaryCards } from './TelemetrySummaryCards';
import { TelemetryTabsContent } from './TelemetryTabsContent';
import { TelemetryGeofenceModal } from './TelemetryGeofenceModal';
import { useTelemetryData } from './useTelemetryData';
import { useTelemetryOperations } from './useTelemetryOperations';

export interface TelemetryAndGeofencingViewProps {
  companyId?: number;
}

export const TelemetryAndGeofencingView: React.FC<TelemetryAndGeofencingViewProps> = ({
  companyId: initialCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies, switchCompany } = useAuth();
  const { tokens } = useVortexTheme();
  const [activeTab, setActiveTab] = useState<TelemetryTabType>('monitor');

  const activeCompanyId = getActiveCompanyId();
  const selectedCompanyId = initialCompanyId ?? activeCompanyId;

  const {
    loading,
    setLoading,
    liveSummary,
    geofences,
    alerts,
    selectedUnit,
    setSelectedUnit,
    statusMessage,
    setStatusMessage,
    loadData,
  } = useTelemetryData(selectedCompanyId);

  const {
    showGeofenceModal,
    setShowGeofenceModal,
    newGeofence,
    setNewGeofence,
    handleSimulatePulse,
    handleAcknowledgeAlert,
    handleCreateGeofence,
  } = useTelemetryOperations({
    selectedCompanyId,
    selectedUnit,
    loadData,
    setLoading,
    setStatusMessage,
  });

  const companyOptions = (availableCompanies || []).map(c => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const handleCompanyChange = (val: string) => {
    const cid = Number(val);
    if (switchCompany) switchCompany(cid);
    setActiveCompanyId(cid);
  };

  const tabsConfig = [
    { id: 'monitor' as TelemetryTabType, label: 'Monitoreo Satelital en Vivo', icon: Navigation },
    { id: 'geocercas' as TelemetryTabType, label: `Geocercas y Puntos de Control (${geofences.length})`, icon: Layers },
    { id: 'alertas' as TelemetryTabType, label: `Centro de Alertas de Seguridad (${alerts.filter(a => !a.isAcknowledged).length})`, icon: AlertTriangle },
  ];

  return (
    <PermissionGuard screenKey="Fleet.VehicleTelemetryBrowser">
      <VortexBlockShell
        blockId="blk-telemetry"
        code="FLT-28"
        title="Telemetría Satelital, Rastreo GPS y Control de Geocercas"
        subtitle="Operaciones de Flota · Posicionamiento AVL en Tiempo Real, Monitoreo de Velocidad, Geocercas Críticas y Registro de Pánico SOS"
        businessRulesKey="Fleet.Telemetry"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {companyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={handleCompanyChange}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  
                  {t('Empresa')} {selectedCompanyId}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              icon={RefreshCw}
              loading={loading} disabled={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {statusMessage && (
            <div
              className="p-3.5 rounded-xl border flex items-center justify-between text-xs"
              style={{
                backgroundColor: statusMessage.type === 'error' ? tokens.semanticCritBg : tokens.semanticOkBg,
                borderColor: statusMessage.type === 'error' ? tokens.semanticCritBorder : tokens.semanticOkBorder,
                color: statusMessage.type === 'error' ? tokens.semanticCritText : tokens.semanticOkText,
              }}
            >
              <div className="flex items-center gap-2">
                {statusMessage.type === 'error' ? (
                  <AlertTriangle className="w-4 h-4 shrink-0" />
                ) : (
                  <CheckCircle className="w-4 h-4 shrink-0" />
                )}
                <span className="font-semibold">{statusMessage.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setStatusMessage(null)}
              >
                
                {t('Descartar')}
              </VortexButton>
            </div>
          )}

          <TelemetrySummaryCards
            liveSummary={liveSummary}
          />

          <VortexTabs
            tabs={tabsConfig}
            activeTab={activeTab}
            onChange={id => setActiveTab(id as TelemetryTabType)}
          />

          <TelemetryTabsContent
            activeTab={activeTab}
            loading={loading}
            liveSummary={liveSummary}
            geofences={geofences}
            alerts={alerts}
            selectedUnit={selectedUnit}
            onSelectUnit={setSelectedUnit}
            onOpenGeofenceModal={() => setShowGeofenceModal(true)}
            onSimulatePulse={handleSimulatePulse}
            onAcknowledgeAlert={handleAcknowledgeAlert}
          />

          <TelemetryGeofenceModal
            isOpen={showGeofenceModal}
            loading={loading}
            newGeofence={newGeofence}
            setNewGeofence={setNewGeofence}
            onClose={() => setShowGeofenceModal(false)}
            onSubmit={handleCreateGeofence}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
