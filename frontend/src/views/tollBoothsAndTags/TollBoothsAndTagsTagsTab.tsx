import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import { ElectronicTollTagDto } from '../../types/modular-engine';

interface TollBoothsAndTagsTagsTabProps {
  tags: ElectronicTollTagDto[];
  onOpenCreateTagModal: () => void;
}

export const TollBoothsAndTagsTagsTab: React.FC<TollBoothsAndTagsTagsTabProps> = ({
  tags,
  onOpenCreateTagModal,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Inventario y Saldo de Tags RFID</h2>
        <VortexButton
          onClick={onOpenCreateTagModal}
          variant="primary"
          icon={Plus}
        >
          Nuevo Tag
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {tags.map((t) => (
          <div key={t.id} className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm space-y-3">
            <div className="flex justify-between items-start">
              <div>
                <span className="inline-block px-2.5 py-0.5 rounded text-xs font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                  {t.tagProvider}
                </span>
                <h3 className="font-mono text-base font-bold text-[var(--vtx-textPrimary)] mt-1">{t.tagNumber}</h3>
              </div>
              <VortexStatusBadge status={t.status} />
            </div>

            <div className="border-t border-[var(--vtx-borderDefault)] pt-3 space-y-1.5 text-sm">
              <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                <span>Unidad Asignada:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.assignedVehicleEconomicNumber || 'No asignado'}</span>
              </div>
              <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                <span>{vt('Operador:')}</span>
                <span className="text-[var(--vtx-textPrimary)]">{t.assignedDriverFullName || 'N/A'}</span>
              </div>
              <div className="flex justify-between text-[var(--vtx-textSecondary)]">
                <span>{vt('Saldo Disponible:')}</span>
                <span className="font-bold text-[var(--vtx-semanticOkText)]">${t.balanceAmount.toFixed(2)} MXN</span>
              </div>
              {t.lastRechargeDateUtc && (
                <div className="flex justify-between text-[var(--vtx-textMuted)] text-xs">
                  <span>Última Recarga:</span>
                  <span>{new Date(t.lastRechargeDateUtc).toLocaleDateString('es-MX')}</span>
                </div>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
