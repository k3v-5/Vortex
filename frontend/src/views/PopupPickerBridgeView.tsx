import React, { useState } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { LookupPicker, VortexBlockShell, VortexSelect, useVortexI18n } from '../components/vortex';
import { resolveScreen } from '../routing/screenRegistry';
import { Building } from 'lucide-react';

export interface PopupPickerBridgeViewProps {
  companyId?: number;
}

export const PopupPickerBridgeView: React.FC<PopupPickerBridgeViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const dynamicCompanyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const urlParams = new URLSearchParams(window.location.search);
  const rawKey = urlParams.get('key') || urlParams.get('screen') || urlParams.get('view') || 'unidades-tracto';
  const initialCompany = propCompanyId || Number(urlParams.get('companyId') || getActiveCompanyId() || 1);
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompany);

  const currentCompanyLabel =
    dynamicCompanyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa #${selectedCompanyId}`;

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  const resolution = resolveScreen(rawKey);
  const lookupKey = resolution?.key || rawKey;

  return (
    <VortexBlockShell
      blockId="blk-popuppickerbridge"
      code="MST-18"
      title="Selector Modal Universal y Enlace de Selección"
      subtitle={t('Motor universal de búsqueda y selección para ventanas emergentes y selectores del sistema')}
      businessRulesKey="Master.PopupPickerBridge"
      showBusinessRules={true}
      headerExtra={
        isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
          <div className="w-80">
            <VortexSelect
              size="sm"
              value={String(selectedCompanyId)}
              onChange={(val) => handleCompanyChange(Number(val))}
              options={dynamicCompanyOptions}
            />
          </div>
        ) : (
          <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
            <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
            <span className="font-semibold text-[var(--vtx-textPrimary)]">{currentCompanyLabel}</span>
          </div>
        )
      }
    >
      <div className="p-4 space-y-6">
        <LookupPicker
          lookupKey={lookupKey}
          companyId={selectedCompanyId}
          isStandaloneModal={true}
          isPopupBridge={true}
          onSelect={(item) => {
            if (typeof window !== 'undefined' && window.opener) {
              try {
                const opener = window.opener as unknown as { selectId?: (id: string) => void };
                if (opener.selectId && item) {
                  opener.selectId(item.id);
                }
                window.close();
              } catch {
                // Window opener inaccessible (cross-origin or closed)
              }
            }
          }}
        />
      </div>
    </VortexBlockShell>
  );
};

export default PopupPickerBridgeView;
