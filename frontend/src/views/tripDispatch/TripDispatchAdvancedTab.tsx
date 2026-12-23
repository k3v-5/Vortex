import React from 'react';
import {
  TripDispatchAuthorizationDto,
  TripDispatchStatusEnum,
} from '../../types/modular-engine';
import { useVortexI18n } from '../../components/vortex';

interface TripDispatchAdvancedTabProps {
  dispatches: TripDispatchAuthorizationDto[];
  getStatusBadge: (status: TripDispatchStatusEnum) => React.ReactNode;
}

export const TripDispatchAdvancedTab: React.FC<TripDispatchAdvancedTabProps> = ({
  dispatches,
  getStatusBadge,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl border border-[var(--vtx-borderDefault)] p-5 shadow-sm space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-bold text-[var(--vtx-textPrimary)] text-base">
            Validación Integral Carta Porte 3.1 & Seguridad
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Comprobación de cumplimiento normativo SAT y sellos fiscales antes de permitir el arranque del motor en patio
          </p>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {dispatches.map((item) => (
          <div key={item.id} className="p-4 border rounded-xl bg-[var(--vtx-bgElevated)] space-y-3">
            <div className="flex items-center justify-between">
              <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{item.dispatchFolio}</span>
              {getStatusBadge(item.status)}
            </div>

            <div className="text-xs space-y-1">
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">{t('Operador:')}</span>
                <span className="font-medium text-[var(--vtx-textPrimary)]">{item.driverFullName}</span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">{t('Unidad:')}</span>
                <span className="font-mono text-[var(--vtx-textSecondary)]">
                  {item.tractorUnitCode} / {item.trailer1Code}
                </span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Carta Porte Timbrada:</span>
                <span
                  className={`font-bold ${
                    item.cartaPorteInvoiced ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
                  }`}
                >
                  {item.cartaPorteInvoiced ? 'Timbrada' : 'Pendiente'}
                </span>
              </div>
              <div className="flex justify-between">
                <span className="text-[var(--vtx-textMuted)]">Sello ISO 17712:</span>
                <span className="font-mono text-[var(--vtx-textSecondary)]">
                  {item.securitySealNumber1 || 'Sin Sello'}
                </span>
              </div>
            </div>

            {item.digitalSignatureSha256 && (
              <div className="pt-2 border-t border-[var(--vtx-borderDefault)]">
                <span className="text-[10px] font-semibold text-[var(--vtx-textMuted)] block uppercase">
                  Firma Digital Control
                </span>
                <span
                  className="text-[10px] font-mono text-[var(--vtx-textSecondary)] truncate block"
                  title={item.digitalSignatureSha256}
                >
                  {item.digitalSignatureSha256}
                </span>
              </div>
            )}
          </div>
        ))}
      </div>
    </div>
  );
};
