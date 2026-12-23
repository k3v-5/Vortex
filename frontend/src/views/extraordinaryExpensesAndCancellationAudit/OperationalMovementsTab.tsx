import React from 'react';
import { LookupPicker } from '../../components/modular/LookupPicker';

import { useVortexI18n } from '../../components/vortex';

interface OperationalMovementsTabProps {
  bgSubtle: string;
  borderDefault: string;
  textPrimary: string;
  textSecondary: string;
  onSelectAction: (message: string) => void;
}

export const OperationalMovementsTab: React.FC<OperationalMovementsTabProps> = ({
  bgSubtle,
  borderDefault,
  textPrimary,
  textSecondary,
  onSelectAction,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div
        className="p-4 rounded border space-y-3"
        style={{ backgroundColor: bgSubtle, borderColor: borderDefault }}
      >
        <h4 className="text-xs font-semibold" style={{ color: textPrimary }}>
          Búsqueda Universal de Movimientos de Cuenta y Estatus de Asignación
        </h4>
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: textSecondary }}>
              Selector de Movimientos de Liquidación
            </label>
            <LookupPicker
              lookupKey="pick-movimientos-liquidacion"
              onSelect={(item) => {
                if (item) {
                  onSelectAction(`Movimiento seleccionado: ${item.code || item.id} - ${item.description}`);
                }
              }}
              placeholder={t('Buscar movimiento de liquidación...')}
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: textSecondary }}>
              Consulta de Estatus en Asignación de Viajes
            </label>
            <LookupPicker
              lookupKey="pick-mod-estatus-asignacion"
              onSelect={(item) => {
                if (item) {
                  onSelectAction(`Asignación seleccionada: ${item.code || item.id} - ${item.description}`);
                }
              }}
              placeholder={t('Consultar equipo y viaje en tránsito...')}
            />
          </div>
        </div>
      </div>
    </div>
  );
};
