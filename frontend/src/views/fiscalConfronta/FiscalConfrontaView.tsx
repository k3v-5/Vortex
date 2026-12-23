import React, { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import {
  ShieldCheck,
  FileSpreadsheet,
  FileText,
  Calculator,
  Settings,
  Tag,
  RefreshCw,
} from 'lucide-react';
import { FiscalConfrontaTabId, FiscalConfrontaViewProps } from './types';
import { useFiscalConfrontaData } from './useFiscalConfrontaData';
import { useFiscalConfrontaOperations } from './useFiscalConfrontaOperations';
import { FiscalConfrontaSummaryCards } from './FiscalConfrontaSummaryCards';
import { FiscalConfrontaTabsContent } from './FiscalConfrontaTabsContent';
import { FiscalConfrontaModals } from './FiscalConfrontaModals';

export const FiscalConfrontaView: React.FC<FiscalConfrontaViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { activeCompanyId } = useAuth();
  const effectiveCompanyId = companyId ?? activeCompanyId ?? getActiveCompanyId();

  const [activeTab, setActiveTab] = useState<FiscalConfrontaTabId>('confronta');
  const data = useFiscalConfrontaData(effectiveCompanyId, activeTab);
  const ops = useFiscalConfrontaOperations(effectiveCompanyId, data.loadData, data.setError);

  const tabsConfig = [
    { id: 'confronta', label: 'Confronta IMSS vs SUA', icon: FileSpreadsheet },
    { id: 'cedulas', label: 'Cédulas de Determinación', icon: Calculator },
    { id: 'ajuste-anual', label: 'Ajuste Anual ISR', icon: ShieldCheck },
    { id: 'layouts', label: 'Layouts Parametrizados', icon: Settings },
    { id: 'conceptos', label: 'Conceptos & Claves SAT', icon: Tag },
    { id: 'xml-audit', label: 'Auditoría XML CFDI 4.0', icon: FileText },
  ];

  return (
    <PermissionGuard screenKey="Fleet.FiscalConfrontaManagement">
      <div className="space-y-6">
        <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4 border-b border-[var(--vtx-borderDefault)] pb-4">
          <div>
            <h1 className="text-xl font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <ShieldCheck className="w-6 h-6 text-[var(--vtx-accentPrimary)]" />
              Auditoría Fiscal & IMSS-SUA
            </h1>
            <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
              Confronta de emisiones mensuales IMSS vs SUA, Cédulas Bimestrales, Ajuste Anual de ISR y Validación XML CFDI 4.0
            </p>
          </div>
          <div className="flex items-center gap-3">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              icon={RefreshCw}
              loading={data.loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        </div>

        {data.error && (
          <VortexErrorState
            title={t('Error en Auditoría Fiscal & IMSS-SUA')}
            message={data.error}
            onRetry={data.loadData}
          />
        )}

        <FiscalConfrontaSummaryCards kpis={data.kpis} />

        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as FiscalConfrontaTabId)}
        />

        <FiscalConfrontaTabsContent
          activeTab={activeTab}
          data={data}
          ops={ops}
        />

        <FiscalConfrontaModals ops={ops} />
      </div>
    </PermissionGuard>
  );
};
