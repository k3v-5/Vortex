import React from 'react';
import { Eye } from 'lucide-react';
import { TripDocumentPackageDto } from '../../types/modular-engine';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../../components/vortex';
import { getStatusBadge } from './podDocumentControlColumns';

interface PodDocumentControlProofValidationTabProps {
  packages: TripDocumentPackageDto[];
  onInspectPackage: (id: number) => void;
}

export const PodDocumentControlProofValidationTab: React.FC<PodDocumentControlProofValidationTabProps> = ({
  packages,
  onInspectPackage,
}) => {
  const { t } = useVortexI18n();
  const pendingPackages = packages.filter(
    (p) => p.status === 'EN_REVISION' || p.status === 'PENDIENTE'
  );

  return (
    <VortexBlockShell
      title={t('Dictamen de Evidencias Digitales de Entrega')}
      subtitle="Revisión de sellos legibles, firmas de acuse y cotejo criptográfico Control"
    >
      <div className="space-y-4">
        <p className="text-sm text-[var(--vtx-textSecondary)]">
          Seleccione un expediente para dictaminar conformidad operativa o auditar los soportes digitales vinculados.
        </p>
        {pendingPackages.length === 0 ? (
          <div className="p-8 text-center text-xs text-[var(--vtx-textMuted)] border border-dashed border-[var(--vtx-borderDefault)] rounded-lg">
            No hay expedientes pendientes de dictamen en este momento.
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {pendingPackages.map((p) => (
              <div
                key={p.id}
                className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgCanvas)] hover:border-[var(--vtx-accentPrimary)] transition-all flex flex-col justify-between"
              >
                <div>
                  <div className="flex items-center justify-between pb-2 border-b border-[var(--vtx-borderDefault)]">
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{p.tripFolio}</span>
                    {getStatusBadge(p.status)}
                  </div>
                  <div className="mt-3 space-y-1 text-xs text-[var(--vtx-textSecondary)]">
                    <div>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{t('Cliente:')}</span> {p.clientName}
                    </div>
                    <div>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{t('Operador:')}</span> {p.driverName}
                    </div>
                    <div>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">Docs Cargados:</span>{' '}
                      {p.uploadedDocumentsCount} de {p.totalRequiredDocuments}
                    </div>
                  </div>
                </div>
                <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-end gap-2">
                  <VortexButton
                    variant="secondary"
                    size="xs"
                    onClick={() => onInspectPackage(p.id)}
                    icon={Eye}
                  >
                    Inspeccionar PODs
                  </VortexButton>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </VortexBlockShell>
  );
};
