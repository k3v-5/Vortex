import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  VehicleTollTagDto,
  TollCrossingTransactionDto,
} from '../../types/modular-engine';
import { getCrossingColumns } from './tollAndManeuverColumns';

interface TollAndManeuverTagsAndCrossingsTabProps {
  tags: VehicleTollTagDto[];
  crossings: TollCrossingTransactionDto[];
  onOpenNewTagModal: () => void;
  onOpenNewCrossingModal: () => void;
}

export const TollAndManeuverTagsAndCrossingsTab: React.FC<TollAndManeuverTagsAndCrossingsTabProps> = ({
  tags,
  crossings,
  onOpenNewTagModal,
  onOpenNewCrossingModal,
}) => {
  const { t: vt } = useVortexI18n();
  const crossingColumns = useMemo(() => getCrossingColumns(), []);

  return (
    <div className="space-y-6">
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
        <div className="flex justify-between items-center">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Tags de Telepeaje Vehicular Asignados</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">Tarjetas RFID activas en tractocamiones de la flota</p>
          </div>
          <VortexButton
            onClick={onOpenNewTagModal}
            variant="primary"
            size="sm"
            icon={Plus}
          >
            Asignar Tag
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {tags.map((t) => (
            <div
              key={t.id}
              className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-linear-to-br from-[var(--vtx-bgSurface)] to-[var(--vtx-bgElevated)] space-y-2"
            >
              <div className="flex justify-between items-start">
                <span className="font-mono text-sm font-bold text-[var(--vtx-semanticCryoText)]">{t.tagCardNumber}</span>
                <VortexStatusBadge status={t.status} />
              </div>
              <div className="flex justify-between text-xs text-[var(--vtx-textSecondary)]">
                <span>
                  
                  {vt('Unidad:')} <strong className="text-[var(--vtx-textPrimary)]">{t.economicNumber}</strong>
                </span>
                <span>
                  
                  {vt('Proveedor:')} <strong className="text-[var(--vtx-textPrimary)]">{t.tagProvider}</strong>
                </span>
              </div>
              <div className="flex justify-between text-xs text-[var(--vtx-textSecondary)]">
                <span>
                  Modalidad: <strong className="text-[var(--vtx-textPrimary)]">{t.tagModality}</strong>
                </span>
                <span>
                  {t.tagModality === 'PREPAGO' ? 'Saldo:' : 'Límite Crédito:'}{' '}
                  <strong className="text-[var(--vtx-textPrimary)]">
                    $
                    {(t.tagModality === 'PREPAGO'
                      ? t.currentBalanceAmount
                      : t.creditLimitAmount
                    ).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </strong>
                </span>
              </div>
              <div className="text-xs text-[var(--vtx-textMuted)] font-mono truncate">Cta: {t.accountNumber}</div>
            </div>
          ))}
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
        <div className="flex justify-between items-center">
          <div>
            <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Monitor de Transacciones & Cruces en Caseta</h3>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Auditoría en tiempo real de cargos por telepeaje vs itinerario de ruta
            </p>
          </div>
          <VortexButton
            onClick={onOpenNewCrossingModal}
            variant="primary"
            size="sm"
            icon={Plus}
          >
            Registrar Cruce Manual / Ticket
          </VortexButton>
        </div>

        <VortexDataTable<TollCrossingTransactionDto>
          columns={crossingColumns}
          data={crossings}
          emptyText="No hay cruces registrados en el periodo."
        />
      </div>
    </div>
  );
};
