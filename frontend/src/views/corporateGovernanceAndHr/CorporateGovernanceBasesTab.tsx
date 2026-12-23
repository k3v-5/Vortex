import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import { Plus, MapPin } from 'lucide-react';
import { OperatingBaseDto } from '../../types/modular-engine';

interface CorporateGovernanceBasesTabProps {
  operatingBases: OperatingBaseDto[];
  onOpenBaseModal: () => void;
}

export const CorporateGovernanceBasesTab: React.FC<CorporateGovernanceBasesTabProps> = ({
  operatingBases,
  onOpenBaseModal,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexBlockShell
      title="Terminales, Patios y Bases Operativas"
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenBaseModal}
        >
          <Plus className="w-4 h-4 mr-1.5" />
          Nueva Terminal
        </VortexButton>
      }
    >
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {operatingBases.map((b) => (
          <div
            key={b.id}
            className="p-5 rounded-lg border space-y-3"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <div className="flex items-center justify-between">
              <span className="font-mono text-sm font-bold flex items-center gap-1" style={{ color: tokens.accentPrimary }}>
                <MapPin className="w-4 h-4" />
                {b.code}
              </span>
              <VortexStatusBadge status={b.status === 'ACTIVO' ? 'OK' : 'CRIT'} labelOverride={b.status} />
            </div>
            <h3 className="font-bold text-base" style={{ color: tokens.textPrimary }}>{b.name}</h3>
            <p className="text-xs" style={{ color: tokens.textMuted }}>{b.address}</p>
            <div
              className="text-xs pt-2 border-t space-y-1"
              style={{ borderColor: tokens.borderDefault, color: tokens.textSecondary }}
            >
              <div>{t('Ubicación:')} <strong>{b.locationCity}, {b.state}</strong></div>
              <div>Radio Operativo: <strong>{b.radiusKm} KM</strong></div>
              <div>Hub Regional: <strong>{b.isRegionalHub ? 'Sí (Matriz)' : 'No'}</strong></div>
              <div>Prefijo Contable: <strong className="font-mono">{b.accountingPrefix}</strong></div>
            </div>
          </div>
        ))}
      </div>
    </VortexBlockShell>
  );
};
