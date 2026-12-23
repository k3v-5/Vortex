import React, { useState, useEffect } from 'react';
import { Building, RefreshCw } from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { DashboardHero } from './DashboardHero';
import { DashboardKpiCards } from './DashboardKpiCards';
import { DashboardActiveFleetCard } from './DashboardActiveFleetCard';

export interface DashboardViewProps {
  onNavigate: (view: string) => void;
  companyId?: number;
}

export const DashboardView: React.FC<DashboardViewProps> = ({
  onNavigate,
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || 1);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Executive.ExecutiveBiDashboard">
      <VortexBlockShell
        blockId="blk-dashboard-executive"
        code="EXE-01"
        title={t('Consola Ejecutiva de Operaciones y Control de Tráfico')}
        subtitle="Plataforma empresarial de monitoreo en tiempo real, despacho de flota, liquidaciones de viaje y cumplimiento fiscal SAT."
        businessRulesKey="Executive.OperationsConsole"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2">
            {companyOptions.length > 1 ? (
              <div className="w-full sm:w-72 max-w-full">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div
                className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                  color: tokens.textPrimary,
                }}
              >
                <Building className="w-4 h-4 shrink-0" style={{ color: tokens.accentPrimary }} />
                <span className="font-semibold truncate">{activeCompanyName}</span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => setActiveCompanyId(selectedCompanyId)}
            >
              <RefreshCw className="w-3.5 h-3.5 mr-1" />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          <DashboardHero onNavigate={onNavigate} />
          <DashboardKpiCards />

          <DashboardActiveFleetCard onNavigate={onNavigate} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default DashboardView;
